using System;
using Gtk;
using System.IO;
using System.Data.SQLite;
using MusicDatabase.miner;
using SongData;
using SongData.performer;
using System.Reflection;
using System.Collections.Generic;
using System.Threading;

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

    bool filter;

    public Controller()
    {
        _mainWindow = new MainWindow();
        try
        {
            _mainWindow.GetSongInfoBox().UpdateArtWork(GetIconPath(), _mainWindow.GetWidth()/5);
        }catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró la imagen en los recursos.");
        }

        _directoryManager = new DirectoryManager();

        _currentPage = 1;
        _limit = 30;
        _totalPages = 1;

        _mainWindow.ChangeDirectoryClicked += OnChangeDirectory;
        _mainWindow.MineDirectoryClicked += OnMineDirectory;
        _mainWindow.SearchRequestClicked += OnSearchRequest;
        _mainWindow.RechargeRequestClicked += OnRechargeRequest;
        _mainWindow.NextPageClicked += OnNextPage;
        _mainWindow.SearchPageKeyPress += OnSearchPage;
        _mainWindow.PreviousPageClicked += OnPreviousPage;
        _mainWindow.GetSongListView().RowActivatedEvent += OnRowActivatedEvent;
        _mainWindow.GetSongDataBox().entryChanged1 += OnEntryChanged1;
        _mainWindow.GetSongDataBox().entryChanged2 += OnEntryChanged2;
        _mainWindow.GetSongDataBox().entryChanged3 += OnEntryChanged3;
        _mainWindow.GetSongDataBox().entryChanged4 += OnEntryChanged4;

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
        Thread mining = new Thread(new ThreadStart(MinerMining));
        mining.Start();
    }

    private void MinerMining()
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        Miner miner = new Miner(dbm);
        miner.Mine(_directoryManager.GetDirectoryPath());


        RechargeSongListView();
    }

    /// ------------------------- Song List View ------------------------- ///

    private void OnRowActivatedEvent(object sender, RowActivatedArgs args)
    {
        try{
            TreeIter iter;
            TreeView tv = _mainWindow.GetSongListView().GetTreeView();
            ImageManager im = new ImageManager(_directoryManager.GetAppSettingsPath());

            if(tv.Model.GetIter(out iter, args.Path))
            {
                int id = (int)tv.Model.GetValue(iter, 0);
                _currentSong = new DatabaseManager(_directoryManager.GetAppSettingsPath()).GetSongByIdRola(id);
                _currentPerformer = _currentSong.Performer;

                try
                {
                    im.UpdateImage(_currentSong.SongPath);
                }
                catch(ArgumentNullException)
                {
                    try
                    {
                        im.UpdateImage(GetIconPath(), true);
                    }   
                    catch(ArgumentNullException)
                    {
                        _mainWindow.Advice("No se encontró la imagen en los recursos.");
                    }
                }

                string imagePath = im.GetPath();

                if(File.Exists(imagePath))
                    _mainWindow.GetSongInfoBox().UpdateArtWork(imagePath, _mainWindow.GetWidth()/5); 
            }
            UpdateSongDataEntry();
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
    }

    public static string GetIconPath()
    {
        string appPath = AppDomain.CurrentDomain.BaseDirectory;
        return Path.Combine(appPath, "resources", "icon.png");
    }

    private void UpdateSongDataEntry()
    {
        _mainWindow.GetSongDataBox().UpdateEntry1(_currentSong.Title);
        _mainWindow.GetSongDataBox().UpdateEntry2($"{_currentSong.Year}");
        _mainWindow.GetSongDataBox().UpdateEntry3(_currentSong.Genre);
        _mainWindow.GetSongDataBox().UpdateEntry4($"{_currentSong.Track}");
        _mainWindow.GetSongDataBox().UpdateAlbumButton(_currentSong.Album.Name);
    }

    private void OnEntryChanged1(object sender, string title)
    {
        try
        {
            Mp3Labels.SetTitle(_currentSong.SongPath, title);
            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewTitleByIdRola(_currentSong.Id_Rola, title);
            _currentSong.Title = title;
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
        catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró el archivo");
        }
    }

    private void OnEntryChanged2(object sender, string year)
    {
        try
        {
            int y = int.Parse(year);
            if(y <= DateTime.Now.Year)
            {
                Mp3Labels.SetYear(_currentSong.SongPath, (uint)y);

                DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
                dbm.SetNewYearByIdRola(_currentSong.Id_Rola, y);

                _currentSong.Year = y;
            }
            else
                _mainWindow.Advice("Ingrese un año válido");
        }
        catch(FormatException)
        {
            _mainWindow.Advice("Ingrese un número para especificar el año");
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
        catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró el archivo");
        }
        catch(OverflowException)
        {
            _mainWindow.Advice("Ingrese un número válido");
        }
    }

    private void OnEntryChanged3(object sender, string genre)
    {
        
        try
        {
            Mp3Labels.SetGenre(_currentSong.SongPath, genre);

            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewGenreByIdRola(_currentSong.Id_Rola, genre);
            _currentSong.Genre = genre;
        }
        catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró el archivo");
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
    }

    private void OnEntryChanged4(object sender, string track)
    {
        try
        {
            int t = int.Parse(track);
            if(t >= 0)
            {
                Mp3Labels.SetTrack(_currentSong.SongPath, (uint)t);

                DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
                dbm.SetNewTrackByIdRola(_currentSong.Id_Rola, t);

                _currentSong.Track = t;
            }
            else
                _mainWindow.Advice("Ingrese un año válido");
        }
        catch(FormatException)
        {
            _mainWindow.Advice("Ingrese un número para especificar el año");
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
        catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró el archivo");
        }
        catch(OverflowException)
        {
            _mainWindow.Advice("Ingrese un número válido");
        }
    }

    private void OnSearchRequest(object sender, string searchRequest)
    {
        if(string.IsNullOrEmpty(searchRequest))
        {
            filter = false;
            RechargeSongListView();
        }
        else
        {
            filter = true;
            RechargeSongListView(searchRequest);
        }
    }

    private void OnRechargeRequest(object sender, EventArgs e)
    {
        RechargeSongListView();
    }

    private void RechargeSongListView(string queryEntry = "")
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        try
        {
            double lenght = (double)dbm.GetRolasCount(); 

            _totalPages = (uint)Math.Ceiling(lenght/_limit);
            _mainWindow.UpdateTotalPages($"{_totalPages}");

            if(_currentPage > _totalPages)
            {
                _currentPage = _totalPages;
            }
            _mainWindow.UpdatePage($"{_currentPage}");


            List<int> idList = new List<int>();
            if(!filter)
                idList = dbm.GetIdRolasList(_limit, (_currentPage-1)*_limit);
            else
                idList = dbm.GetIdRolasList(_limit, (_currentPage-1)*_limit, dbm.QueryByOrder());
            
            _mainWindow.GetSongListView().Clear();

            foreach(int id in idList)
            {
                SimpleSong ss = new SimpleSong(id, dbm);
                _mainWindow.GetSongListView().AddRow(ss.Id_Rola, ss.Title, ss.Performer, ss.Album);
            }
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde");
            else
                _mainWindow.Advice(sqle.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }


    private void OnPreviousPage(object sender, EventArgs e)
    {
        if(_currentPage > 1)
        {
            _currentPage--;
            if(_currentPage > _totalPages)
                _currentPage = _totalPages;
            _mainWindow.UpdatePage($"{_currentPage}");
            RechargeSongListView();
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
                _currentPage = newPage;
                _mainWindow.UpdatePage($"{_currentPage}");
                RechargeSongListView();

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
            _currentPage++;
            _mainWindow.UpdatePage($"{_currentPage}");
            RechargeSongListView();
        }
        else
        {
            _mainWindow.Advice("No puedes avanzar de esta página");
        }
    }

    
}