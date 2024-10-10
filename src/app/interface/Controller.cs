using System;
using Gtk;
using System.IO;
using MusicDatabase.miner;
using SongData;
using SongData.performer;
using System.Collections.Generic;

namespace MusicDatabase.ui;

public class Controller
{   
    private MainWindow _mainWindow;
    private DirectoryManager _directoryManager;
    private Song _currentSong;
    private Performer _currentPerformer;
    private uint _currentPage;
    private uint _limit;
    private uint _totalPages;

    public Controller()
    {
        _mainWindow = new MainWindow();
        _directoryManager = new DirectoryManager();

        _currentPage = 1;
        _limit = 4;
        _totalPages = 1;

        _mainWindow.ChangeDirectoryClicked += OnChangeDirectory;
        _mainWindow.MineDirectoryClicked += OnMineDirectory;
        _mainWindow.SearchRequestClicked += OnSearchRequest;
        _mainWindow.RechargeRequestClicked += OnRechargeRequest;
        _mainWindow.NextPageClicked += OnNextPage;
        _mainWindow.SearchPageKeyPress += OnSearchPage;
        _mainWindow.PreviousPageClicked += OnPreviousPage;
        _mainWindow.GetSongListView().RowActivatedEvent += OnRowActivatedEvent;

    }

    /// ------------------------- Directory Select ------------------------- ///
    
    private void OnChangeDirectory(object sender, EventArgs e)
    {
        string currentPath = _directoryManager.GetDirectoryPath();
        
        DirectoryDialog directoryDialog = new DirectoryDialog(_mainWindow, currentPath);

        directoryDialog.ChangeDirectoryRequestClicked += OnChangeDirectoryRequest;
        
    }
    
    private void OnChangeDirectoryRequest (object sender, string newPath)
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

    private void OnMineDirectory(object sender, EventArgs e)
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        Miner miner = new Miner(dbm);

        miner.Mine(_directoryManager.GetDirectoryPath());

        RechargeSongListView();
    }

    /// ------------------------- Song List View ------------------------- ///

    private void OnRowActivatedEvent(object sender, RowActivatedArgs args)
    {
        TreeIter iter;
        TreeView tv = _mainWindow.GetSongListView().GetTreeView();

        if(tv.Model.GetIter(out iter, args.Path))
        {
            int id = (int)tv.Model.GetValue(iter, 0);
            _currentSong = new Song(id, new DatabaseManager(_directoryManager.GetAppSettingsPath()));
            _currentPerformer = _currentSong.Performer;
            _mainWindow.Advice(_currentSong.ToString(),  "Info de la Rola:");
        }
    }

    private void OnSearchRequest(object sender, string searchRequest)
    {
        string message = "No se ingresó ningun filtro.";
        if(!string.IsNullOrEmpty(searchRequest))
            message = $"Se ingresó: {searchRequest}";
        _mainWindow.Advice(message);
    }

    private void OnRechargeRequest(object sender, EventArgs e)
    {
        RechargeSongListView();
    }

    private void RechargeSongListView()
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        _totalPages = (uint)Math.Ceiling((double)dbm.GetRolasCount()/_limit);
        _mainWindow.UpdateTotalPages(_totalPages);

        List<int> idList = dbm.GetIdRolasList(_limit, (_currentPage-1)*_limit);
        _mainWindow.GetSongListView().Clear();
        foreach(int id in idList)
        {
            SimpleSong ss = new SimpleSong(id, dbm);
            _mainWindow.GetSongListView().AddRow(ss.Id_Rola, ss.Title, ss.Performer, ss.Album);
        }
        
    }


    private void OnPreviousPage(object sender, EventArgs e)
    {
        if(_currentPage > 1)
        {
            RechargeSongListView();
            _currentPage--;
            if(_currentPage > _totalPages)
                _currentPage = _totalPages;
            _mainWindow.UpdatePage(_currentPage);
        }
        else
        {
            _mainWindow.Advice("No puedes retroceder de página");
        }
    }

    private void OnSearchPage(object sender, string stringPage)
    {
        try
        {
            uint newPage = uint.Parse(stringPage);
            if((int)newPage < 1)
                _mainWindow.Advice("Ingrese un número mayor a 0");
            else if(newPage > _totalPages)
                _mainWindow.Advice("Ingrese un número menor al total de páginas");
            else
            {
                RechargeSongListView();
                _currentPage = newPage;
                _mainWindow.UpdatePage(_currentPage);
            }
        }
        catch(FormatException)
        {
                _mainWindow.Advice("Asegurese de ingresar un número");
        }
        catch(OverflowException)
        {
                _mainWindow.Advice("Ingrese un número no muy grande");
        }
        catch(Exception e)
        {
                _mainWindow.Advice($"Ocurrió un error: {e.Message}");
        }
    }

    private void OnNextPage(object sender, EventArgs e)
    {
        if(_currentPage < _totalPages)
        {   
            RechargeSongListView();
            _currentPage++;
            _mainWindow.UpdatePage(_currentPage);
        }
        else
        {
            _mainWindow.Advice("No puedes avanzar de esta página");
        }
    }

    
}