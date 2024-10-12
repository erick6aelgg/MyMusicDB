using System;
using Gtk;
using System.IO;
using System.Data.SQLite;
using MusicDatabase.miner;
using SongData;
using SongData.performer;
using MusicDatabase.compilator;
using MusicDatabase.musicPlayer;
using System.Reflection;
using System.Collections.Generic;
using System.Threading;

namespace MusicDatabase.ui;

public class Controller
{   
    private MainWindow _mainWindow;
    private DirectoryManager _directoryManager;
    private Song _currentSong;
    string _currentQuery;
    private uint _currentPage;
    private uint _limit;
    private uint _totalPages;
    private MusicPlayer _musicPlayer;

    public Controller()
    {
        _directoryManager = new DirectoryManager();

        _currentPage = 1;
        _limit = 30;
        _totalPages = 1;
        _currentQuery = "";

        _mainWindow = new MainWindow();
        try
        {
            _mainWindow.GetSongInfoBox().UpdateArtWork(ImageManager.ImageToBytes(GetIconPath()), _mainWindow.GetWidth()/5);
        }catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró la imagen en los recursos.");
        }

        _mainWindow.DeleteEvent_ += StopMusic;
        _mainWindow.ChangeDirectoryClicked += OnChangeDirectory;
        _mainWindow.MineDirectoryClicked += OnMineDirectory;
        _mainWindow.SearchRequestClicked += OnSearchRequest;
        _mainWindow.RechargeRequestClicked += OnRechargeRequest;
        _mainWindow.NextPageClicked += OnNextPage;
        _mainWindow.SearchPageKeyPress += OnSearchPage;
        _mainWindow.PreviousPageClicked += OnPreviousPage;
        _mainWindow.GetSongListView().RowActivatedEvent += OnRowActivatedEvent;

        _mainWindow.GetSongDataBox().entryChanged1 += OnEntryChanged1Song;
        _mainWindow.GetSongDataBox().entryChanged2 += OnEntryChanged2Song;
        _mainWindow.GetSongDataBox().entryChanged3 += OnEntryChanged3Song;
        _mainWindow.GetSongDataBox().entryChanged4 += OnEntryChanged4Song;
        _mainWindow.GetSongDataBox().buttonPress += OnButtonSongData;

        _mainWindow.GetPerformerDataBox().entryChanged1 += OnEntryChanged1Performer;
        _mainWindow.GetPerformerDataBox().entryChanged2 += OnEntryChanged2Performer;
        _mainWindow.GetPerformerDataBox().entryChanged3 += OnEntryChanged3Performer;
        _mainWindow.GetPerformerDataBox().entryChanged4 += OnEntryChanged4Performer;
        _mainWindow.GetPerformerDataBox().buttonPress += OnButtonPerformerData;
        
        _mainWindow.GetSongInfoBox().GetSongPlayBox().PlayPauseButtonClicked += PlayMusic;
        _mainWindow.GetSongInfoBox().GetSongPlayBox().StopButtonClicked += StopMusic;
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

            if(tv.Model.GetIter(out iter, args.Path))
            {
                int id = (int)tv.Model.GetValue(iter, 0);
                _currentSong = new DatabaseManager(_directoryManager.GetAppSettingsPath()).GetSongByIdRola(id);

                if(File.Exists(_currentSong.SongPath))
                {
                    byte[] imageBytes = ImageManager.GetArkWorkBytes(_currentSong.SongPath);
                    if(imageBytes != null)
                        _mainWindow.GetSongInfoBox().UpdateArtWork(imageBytes, _mainWindow.GetWidth()/5);
                    else
                    {
                        try
                        {
                            _mainWindow.GetSongInfoBox().UpdateArtWork(ImageManager.ImageToBytes(GetIconPath()), _mainWindow.GetWidth()/5);
                        }
                        catch(FileNotFoundException)
                        {
                            _mainWindow.Advice("No se encontró la imagen en recursos");
                        }
                    }
                }
                
            }
            UpdateSongDataEntry();
            UpdatePerformerDataEntry();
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
        _mainWindow.GetSongDataBox().UpdateButton(_currentSong.Album.Name);
    }

    private void UpdatePerformerDataEntry()
    {
        _mainWindow.GetPerformerDataBox().UpdateEntry1(_currentSong.Performer.PerformerType.PopularName);
        _mainWindow.GetPerformerDataBox().UpdateEntry2(_currentSong.Performer.PerformerType.GetSpecialName());
        _mainWindow.GetPerformerDataBox().UpdateEntry3(_currentSong.Performer.PerformerType.InitialDate);
        _mainWindow.GetPerformerDataBox().UpdateEntry4(_currentSong.Performer.PerformerType.FinalDate);
        if(_currentSong.Performer.PerformerType is Person)
            _mainWindow.GetPerformerDataBox().UpdateButton("Persona");
        else
            _mainWindow.GetPerformerDataBox().UpdateButton("Grupo");
    }

    private void OnEntryChanged1Song(object sender, string title)
    {
        if(string.IsNullOrEmpty(title))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
        try
        {
            Mp3Labels.SetTitle(_currentSong.SongPath, title);
            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewTitleByIdRola(_currentSong.Id_Rola, title);
            _currentSong.Title = title;
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnEntryChanged2Song(object sender, string year)
    {
        if(string.IsNullOrEmpty(year))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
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
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnEntryChanged3Song(object sender, string genre)
    {
        if(string.IsNullOrEmpty(genre))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
        try
        {
            Mp3Labels.SetGenre(_currentSong.SongPath, genre);

            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewGenreByIdRola(_currentSong.Id_Rola, genre);
            _currentSong.Genre = genre;
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnEntryChanged4Song(object sender, string track)
    {
        if(string.IsNullOrEmpty(track))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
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
                _mainWindow.Advice("Ingrese un track válido");
        }
        catch(FormatException)
        {
            _mainWindow.Advice("Ingrese un número para especificar el track");
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnButtonSongData (object sender, EventArgs e) 
    {
        AlbumDialog ad = new AlbumDialog(null);

        UpdateAlbumDialog(ad);
        
        ad.NameChanged += OnAlbumNameChanged;
        ad.YearChanged += OnAlbumYearChanged;
    }

    private void UpdateAlbumDialog(AlbumDialog ad)
    {
        ad.UpdateNameEntry(_currentSong != null && _currentSong.Album != null ? _currentSong.Album.Name : "" );
        ad.UpdateYearEntry(_currentSong != null && _currentSong.Album != null ? $"{_currentSong.Album.Year}"  : "");
    }

    private void OnAlbumNameChanged(object sender, string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
        try
        {
            Mp3Labels.SetAlbum(_currentSong.SongPath, name);
            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewAlbumNameByIdAlbum(_currentSong.Album.Id_Album, name);
            _currentSong.Album.Name = name;
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnAlbumYearChanged(object sender, string year)
    {
        if(string.IsNullOrEmpty(year))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
        try
        {
            int y = int.Parse(year);
            if(y <= DateTime.Now.Year)
            {
                DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
                dbm.SetNewAlbumYearByIdAlbum(_currentSong.Album.Id_Album, y);

                _currentSong.Album.Year = y;
            }
            else
                _mainWindow.Advice("Ingrese un año válido");
        }
        catch(FormatException)
        {
            _mainWindow.Advice("Ingrese un número para especificar el año");
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
        }
        catch(SQLiteException sqle)
        {
            if(sqle.ErrorCode == (int)SQLiteErrorCode.Busy)
                _mainWindow.Advice("No se pudo ingresar a la base de datos\nIntentelo más tarde.");
            else
                _mainWindow.Advice(sqle.Message);
        }
        catch(OverflowException)
        {
            _mainWindow.Advice("Ingrese un número válido");
        }
    }

    private void OnEntryChanged1Performer(object sender, string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            _mainWindow.Advice("No puedes ingresar un espacio en blanco");
            return;
        }
        try
        {
            Mp3Labels.SetPerformer(_currentSong.SongPath, name);
            DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
            dbm.SetNewNameByIdPerformer(_currentSong.Performer.Id_Performer, name);
            _currentSong.Performer.Name = name;
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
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

    private void OnEntryChanged2Performer(object sender, string name)
    {
        
    }

    private void OnEntryChanged3Performer(object sender, string name)
    {
        
    }

    private void OnEntryChanged4Performer(object sender, string name)
    {
        
    }

    private void OnButtonPerformerData (object sender, EventArgs e) 
    {
        if(_currentSong == null || _currentSong.Performer == null)
        {
            _mainWindow.Advice("No se ha seleccionado una canción");
            return;
        }
        TypeDialog typeDialog = new TypeDialog(null, (_currentSong.Performer.PerformerType is Person) ? false : true );

        typeDialog.TypeChanged += ChangeType;
    }

    private void ChangeType(object sender, EventArgs e)
    {
        try
        {
            if(_currentSong.Performer.PerformerType is Group)
            {
                Person person = new Person();
                person.PopularName = _currentSong.Performer.PerformerType.PopularName;
                person.RealName = _currentSong.Performer.PerformerType.GetSpecialName();
                person.InitialDate = _currentSong.Performer.PerformerType.InitialDate;
                person.FinalDate = _currentSong.Performer.PerformerType.FinalDate;
                _currentSong.Performer.PerformerType = person;
            }
            else
            {
                Group group = new Group();
                group.PopularName = _currentSong.Performer.PerformerType.PopularName;
                group.GroupName = _currentSong.Performer.PerformerType.GetSpecialName();
                group.InitialDate = _currentSong.Performer.PerformerType.InitialDate;
                group.FinalDate = _currentSong.Performer.PerformerType.FinalDate;
                _currentSong.Performer.PerformerType = group;
            }
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
        }
    }

    private void OnSearchRequest(object sender, string searchRequest)
    {
        _currentQuery = searchRequest;
        RechargeSongListView();
    }

    private void OnRechargeRequest(object sender, EventArgs e)
    {
        RechargeSongListView();
    }

    private void RechargeSongListView()
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        try
        {   
            QueryTranslator qt = new QueryTranslator();
            double lenght = (double)dbm.GetRolasCount(qt.ToQuery(_currentQuery, true)); 

            _totalPages = (uint)Math.Ceiling(lenght/_limit);
            _mainWindow.UpdateTotalPages($"{_totalPages}");

            if(_currentPage > _totalPages)
            {
                _currentPage = _totalPages;
            }
            _mainWindow.UpdatePage($"{_currentPage}");


            List<int> idList = new List<int>();
            if(string.IsNullOrEmpty(_currentQuery))
                idList = dbm.GetIdRolasList(_limit, (_currentPage-1)*_limit);
            else
                idList = dbm.GetIdRolasList(_limit, (_currentPage-1)*_limit, qt.ToQuery(_currentQuery));
            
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

    private void PlayMusic(object sender, EventArgs e)
    {   
        try
        {
            string mp3path = _currentSong.SongPath;
            if(_musicPlayer != null)
                StopMusic(sender, e);

            _musicPlayer = new MusicPlayer();
            _musicPlayer.Play(mp3path);
            
        }
        catch(NullReferenceException)
        {
            _mainWindow.Advice("No se seleccionó una canción");
        }
        catch(FileNotFoundException)
        {
            _mainWindow.Advice("No se encontró el archivo");
        }
        catch(Exception)
        {
            _mainWindow.Advice("Ocurrió un error");
        }
    }

    private void StopMusic(object sender, EventArgs e)
    {
        if(_musicPlayer != null)
        {
        _musicPlayer.Stop();
        _musicPlayer = null;
        }
    }

    
}