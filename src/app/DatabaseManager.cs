using System;
using System.IO; //Entrada y salida de archivos
using System.Data.SQLite; //Para manejar la base de datos.

namespace MusicDatabase.app;


public class DatabaseManager{
    private string _dbPath;
    private string _connectionStr;

    public DatabaseManager()
    {
        _dbPath = $"{Directory.GetCurrentDirectory()}/MusicCollection.db";
        _connectionStr = $"Data Source={_dbPath}; Version=3;";
        InitialDatabaseCheck();
    }

    private void InitialDatabaseCheck()
    {
        if(!File.Exists(_dbPath))
        {
            MakeDatabase();
            Console.WriteLine("Se creó la base de datos en \"{_dbPath}\"");
        }
        else
            Console.WriteLine($"La base de datos se encontró: \"{_dbPath}\"");
    }

    private void DatabaseCheck()
    {
        if(!File.Exists(_dbPath))
        {
            MakeDatabase();
            Console.WriteLine("Se creó la base de datos en \"{_dbPath}\"");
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
                FOREIGN KEY   (id_performer) REFERENCES performers(id_performer)
                FOREIGN KEY   (id_album) REFERENCES albums(id_album)
            );";
    } 

/// ------------------------------ Performer ------------------------------ ///

    public void AddPerformer(string name, int idType = 1){
        DatabaseCheck();

        if(!PerformerCheck(name))
        {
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
    }

    private bool PerformerCheck(string name)
    {   
        if(!File.Exists(_dbPath))
            return false;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT 1 FROM performers WHERE name = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                return command.ExecuteScalar() != null;
            }
        }
    }

/// ------------------------------ Album  ------------------------------ ///
    public void AddAlbum(string path, string name, int year){
        DatabaseCheck();

        if(!PathCheck(path) && !AlbumCheck(name))
        {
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
    }

    private bool PathCheck(string path)
    {   
        if(!File.Exists(_dbPath))
            return false;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT 1 FROM albums WHERE path = @path LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                return command.ExecuteScalar() != null;
            }
        }
    }

    private bool AlbumCheck(string name)
    {   
        if(!File.Exists(_dbPath))
            return false;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT 1 FROM albums WHERE path = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                return command.ExecuteScalar() != null;
            }
        }
    }



}
