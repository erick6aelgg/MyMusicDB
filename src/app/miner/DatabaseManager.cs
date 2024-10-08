using System;
using System.IO; //Entrada y salida de archivos
using System.Data.SQLite; //Para manejar la base de datos.

namespace MusicDatabase.miner;

public class DatabaseAddSuccessEventArgs : EventArgs
{
    public int ItemId { get; }

    public DatabaseAddSuccessEventArgs(int itemId)
    {
        ItemId = itemId;
        Console.WriteLine("Sucedió el evento 2");

    }
}

public class DatabaseManager{
    private string _dbPath;
    private string _connectionStr;

    public event EventHandler<DatabaseAddSuccessEventArgs> DatabaseAddSuccess;

    public DatabaseManager(string appDirectory)
    {
        _dbPath = Path.Combine(appDirectory, "MusicDatabase.db");
        _connectionStr = $"Data Source={_dbPath}; Version=3;";
        DatabaseCheck();
    }

    private void DatabaseCheck()
    {
        if(!File.Exists(_dbPath))
        {
            MakeDatabase();
            Console.WriteLine($"Se creó la base de datos en \"{_dbPath}\"");
        }
    }

    public void MakeDatabase(){
        using (SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            using (SQLiteCommand command = new SQLiteCommand(DatabaseSchema(), connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    private string DatabaseSchema()
    {
        return 
            @"CREATE TABLE types (
                id_type       INTEGER PRIMARY KEY,
                description   TEXT
            );
            
            INSERT INTO types VALUES(0,'Person');
            INSERT INTO types VALUES(1,'Group');
            INSERT INTO types VALUES(2,'Unknown');
            
            CREATE TABLE performers (
                id_performer  INTEGER PRIMARY KEY,
                id_type       INTEGER,
                name          TEXT,
                FOREIGN KEY   (id_type) REFERENCES types(id_type)
            );
            
            CREATE TABLE persons (
                id_person     INTEGER PRIMARY KEY,
                stage_name    TEXT,
                real_name     TEXT,
                birth_date    TEXT,
                death_date    TEXT
            );
            
            CREATE TABLE groups (
                id_group      INTEGER PRIMARY KEY,
                name          TEXT,
                start_date    TEXT,
            w    end_date      TEXT
            );
            
            CREATE TABLE in_group (
                id_person     INTEGER,
                id_group      INTEGER,
                PRIMARY KEY   (id_person, id_group),
                FOREIGN KEY   (id_person) REFERENCES persons(id_person)
                FOREIGN KEY   (id_group) REFERENCES groups(id_group)
            );
            
            CREATE TABLE albums (
                id_album      INTEGER PRIMARY KEY,
                path          TEXT,
                name          TEXT,
                year          INTEGER
            );
            
            CREATE TABLE rolas (
                id_rola       INTEGER PRIMARY KEY,
                id_performer  INTEGER,
                id_album      INTEGER,
                path          TEXT,
                title         TEXT,
                track         INTEGER,
                year          INTEGER,
                genre         TEXT,
                FOREIGN KEY   (id_performer) REFERENCES performers(id_performer),
                FOREIGN KEY   (id_album) REFERENCES albums(id_album)
            );";
    } 

/// ------------------------------ Performer ------------------------------ ///

    public void AddPerformer(string name, int idType = 1){
        DatabaseCheck();
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string iQuery = "INSERT INTO performers (id_type, name) VALUES (@id_type, @name);";

            using (SQLiteCommand command = new SQLiteCommand(iQuery, connection))
            {
                command.Parameters.AddWithValue("@id_type", idType);
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
        }
    } 

    private int GetPerformerID(string name)
    {
        if(!File.Exists(_dbPath))
            return -1;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_performer FROM performers WHERE name = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }

/// ------------------------------ Album  ------------------------------ ///
    public void AddAlbum(string path, string name, int year){
        DatabaseCheck();
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string iQuery = "INSERT INTO albums (path, name, year) VALUES (@path, @name, @year);";

            using (SQLiteCommand command = new SQLiteCommand(iQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@year", year);
                command.ExecuteNonQuery();
            }
        }
        
    }

    private int GetAlbumID(string path)
    {
        if(!File.Exists(_dbPath))
            return -1;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_album FROM albums WHERE path = @path LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }

/// ------------------------------ Song  ------------------------------ ///

    public void AddSong(string performer, string album, string path, string title, int track, int year, string genre)
    {
        DatabaseCheck();

        string albumPath = Path.GetDirectoryName(path);
        
        int id_performer = GetPerformerID(performer);
        int id_album = GetAlbumID(albumPath);
        
        bool performerFound = id_performer != -1; 
        bool albumFound = id_album != -1; 
        bool songFound = GetSongID(path) != -1; // true si son distintos (no lo encuentra)
        
        if(!performerFound)
        {
            AddPerformer(performer);
            id_performer = GetPerformerID(performer);
        }

        if(!albumFound)
        {
            AddAlbum(Path.GetDirectoryName(path), album ,year);
            id_album = GetAlbumID(albumPath);
        }    

        if(!songFound)
        {
            using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
            {
                connection.Open();
                string iQuery = "INSERT INTO rolas (id_performer, id_album, path, title, track, year, genre) VALUES (@id_performer, @id_album, @path, @title, @track, @year, @genre);";

                using (SQLiteCommand command = new SQLiteCommand(iQuery, connection))
                {
                    command.Parameters.AddWithValue("@id_performer", id_performer);
                    command.Parameters.AddWithValue("@id_album", id_album);
                    command.Parameters.AddWithValue("@path", path);
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@track", track);
                    command.Parameters.AddWithValue("@year", year);
                    command.Parameters.AddWithValue("@genre", genre);
                    command.ExecuteNonQuery();
                    OnDatabaseAddSuccess(GetSongID(path));
                }
            }
        }
    }

    private int GetSongID(string path)
    {
        if(!File.Exists(_dbPath))
            return -1;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_rola FROM rolas WHERE path = @path LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                var result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
    }

    protected virtual void OnDatabaseAddSuccess(int newId)
    {
        Console.WriteLine("Evento convocado");
        DatabaseAddSuccess?.Invoke(this, new DatabaseAddSuccessEventArgs(newId));
    }

/// ------------------------------ Query  ------------------------------ ///

    public int GetAlbumIdByRolaId(int id_rola)
    {
        return id_rola;
    }

    public int GetPerformerIdByRolaId(int id_rola)
    {
        return id_rola;
    }

}
