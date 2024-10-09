using System;
using Gtk;
using System.IO;
using MusicDatabase.miner;
using SongData;
using SongData.performer;

namespace MusicDatabase.ui;

public class Controller
{   
    private MainWindow _mainWindow;
    private DirectoryManager _directoryManager;
    private DatabaseManager _databaseManager;
    private Song _currentSong;
    private Performer _currentPerformer;

    public Controller()
    {
        _mainWindow = new MainWindow();
        _directoryManager = new DirectoryManager();
        _databaseManager = new DatabaseManager(_directoryManager.GetAppSettingsPath());

        _mainWindow.ChangeDirectoryClicked += OnChangeDirectory;
        _mainWindow.MineDirectoryClicked += OnMineDirectory;
        _mainWindow.GetSongListView().RowActivatedEvent += OnRowActivatedEvent;

        _databaseManager.DatabaseAddSuccess += OnDatabaseAddSuccess;
    }

    /// ------------------------- Database ------------------------- ///

    private void InitialDatabaseRead()
    {
        _mainWindow.GetSongListView().AddRow(006, "NUEVA ROLA", "ARTISTA(S)", "ÁLBUM");
    }

    private void OnDatabaseAddSuccess(object sender, DatabaseAddSuccessEventArgs e)
    {
        int newId = e.ItemId;
        string title = _databaseManager.GetTitleByIdRola(newId);
        string performer = _databaseManager.GetPerformerNameByIdRola(newId);
        string album = _databaseManager.GetAlbumNameByIdRola(newId);
        _mainWindow.GetSongListView().AddRow(newId, title, performer, album);
    }

    /// ------------------------- Directory Select ------------------------- ///
    
    private void OnChangeDirectory(object sender, EventArgs e)
    {
        string currentPath = _directoryManager.GetDirectoryPath();
        
        DirectoryDialog directoryDialog = new DirectoryDialog(_mainWindow, currentPath);

        directoryDialog.ChangeDirectoryRequestClicked += OnChangeDirectoryRequest;
        
    }
    
    public void OnChangeDirectoryRequest (object sender, string newPath)
    {
        try
        {
            if(string.IsNullOrEmpty(newPath))
            {
                _mainWindow.Advice("No se ingresó ningún directorio.");
            }
            else if(Directory.Exists(newPath))
            {
                if(newPath.Equals(_directoryManager.GetDirectoryPath()))
                {
                    _mainWindow.Advice("El directorio  ingresado es el mismo.");
                }
                else
                {
                    _directoryManager.SetDirectoryPath(newPath);
                    _mainWindow.Advice("El directorio se cambió correctamente.");
                    DirectoryDialog directoryDialog = sender as DirectoryDialog;
                    directoryDialog.UpdateCurrentPath(newPath);
                }
            }
            else
            {
                _mainWindow.Advice("El directorio no existe\nSin cambios realizados.");
            }
        } 
        catch (Exception e)
        {
            _mainWindow.Advice(e.Message, "Error inesperado");
        }
        
    }

    /// ------------------------- Directory Mining ------------------------- ///

    public void OnMineDirectory(object sender, EventArgs e)
    {
        Miner miner = new Miner(_databaseManager);

        miner.Mine(_directoryManager.GetDirectoryPath());
    }

    /// ------------------------- Song List View ------------------------- ///

    public void OnRowActivatedEvent(object sender, RowActivatedArgs args)
    {
        TreeIter iter;
        TreeView tv = _mainWindow.GetSongListView().GetTreeView();

        if(tv.Model.GetIter(out iter, args.Path))
        {
            int id = (int)tv.Model.GetValue(iter, 0);
            _currentSong = new Song(id, new DatabaseManager(_directoryManager.GetAppSettingsPath()));
            _currentPerformer = _currentSong.Performer;
            _mainWindow.Advice(_currentSong.ToString());
        }
    }
}