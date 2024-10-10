using System;
using System.IO; //Entrada y salida de archivos
using System.Text;
using System.Data.SQLite; //Para manejar la base de datos.
using System.Collections.Generic;


namespace MusicDatabase.miner;

public class DatabaseManager{
    private string _dbPath;
    private string _connectionStr;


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
            connection.Close();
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
                end_date      TEXT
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

/// ------------------------------ Database Info ------------------------------ ///

    public uint GetRolasCount(string query = "SELECT COUNT(*) FROM rolas;")
    {
        DatabaseCheck();
        uint rolasCount = 0;
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                var result = command.ExecuteScalar();
                rolasCount = result != null ? (uint)Convert.ToInt32(result) : 0;     
            }
            connection.Close();
        }
        return rolasCount;
    }

    public string QueryByTitle(string title = "")
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("SELECT rolas.id_rola FROM rolas ");
        sb.Append("JOIN performers ON rolas.id_performer = performers.id_performer ");
        sb.Append("JOIN albums ON rolas.id_album = albums.id_album ");
        if(!string.IsNullOrEmpty(title))
            sb.Append($"WHERE rolas.title LIKE \'%{title}%\' ");
        sb.Append("ORDER BY rolas.title ASC, performers.name ASC, albums.year ASC, albums.name ASC");
        return sb.ToString();
    }

    public string QueryByOrder()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("SELECT rolas.id_rola FROM rolas ");
        sb.Append("JOIN performers ON rolas.id_performer = performers.id_performer ");
        sb.Append("JOIN albums ON rolas.id_album = albums.id_album ");
        sb.Append("ORDER BY performers.name ASC, albums.year ASC, albums.name ASC");
        return sb.ToString();
    }

    public List<int> GetIdRolasList(uint limit, uint offset, string query = "SELECT rolas.id_rola FROM rolas ORDER BY title ASC")
    {
        List<int> idList = new List<int>();
        DatabaseCheck();
        using(var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            
            query = query + " LIMIT @limit OFFSET @offset;";
            using(var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@limit", limit);
                command.Parameters.AddWithValue("@offset", offset);

                using(var reader = command.ExecuteReader())
                {
                    while(reader.Read())
                        idList.Add(reader.GetInt32(0));
                }
            }
            connection.Close();
        }
        return idList;
    }

    public void RolasClear()
    {
        DatabaseCheck();
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string Query = "DELETE FROM rolas;";

            using (SQLiteCommand command = new SQLiteCommand(Query, connection))
            {
                command.ExecuteNonQuery();
            }
            connection.Close();
        }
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
            connection.Close();
        }
    } 

    private int GetPerformerID(string name)
    {
        if(!File.Exists(_dbPath))
            return -1;

        int resultId;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_performer FROM performers WHERE name = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                var result = command.ExecuteScalar();
                resultId = result != null ? Convert.ToInt32(result) : -1;
            }
            connection.Close();
        }

        return resultId;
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
            connection.Close();
        }
        
    }

    private int GetAlbumID(string path)
    {
        if(!File.Exists(_dbPath))
            return -1;
        
        int resultId;

        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_album FROM albums WHERE path = @path LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                var result = command.ExecuteScalar();
                resultId = result != null ? Convert.ToInt32(result) : -1;
                connection.Close();
            }
        }

        return resultId;
    }

/// ------------------------------ Song  ------------------------------ ///

    public void AddSong(string performer, string album, string path, string title, int track, int year, string genre)
    {
        DatabaseCheck();

        string albumPath = Path.GetDirectoryName(path);
        
        int id_performer = GetPerformerID(performer);
        int id_album = GetAlbumID(albumPath);
        int id_group = GetGroupID(performer);
        
        bool performerFound = id_performer != -1; 
        bool albumFound = id_album != -1; 
        bool groupFound = id_group != -1; 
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

        if(!groupFound)
        {
            AddGroup(performer);
            id_group = GetGroupID(performer);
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
                }
                connection.Close();
            }
        }
    }

    private int GetSongID(string path)
    {
        if(!File.Exists(_dbPath))
            return -1;

        int resultId = -1;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_rola FROM rolas WHERE path = @path LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@path", path);
                var result = command.ExecuteScalar();
                resultId = result != null ? Convert.ToInt32(result) : -1;
            }
            connection.Close();
        }

        return resultId;
    }

    /// ------------------------------ Group ------------------------------ ///

    public void AddGroup(string name){
        DatabaseCheck();
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string iQuery = "INSERT INTO groups (name, start_date, end_date) VALUES (@name, NULL, NULL);";

            using (SQLiteCommand command = new SQLiteCommand(iQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
            connection.Close();
        }
    } 

    private int GetGroupID(string name)
    {
        if(!File.Exists(_dbPath))
            return -1;

        int resultId = -1;
        
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = "SELECT id_group FROM groups WHERE name = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue("@name", name);
                var result = command.ExecuteScalar();
                resultId = result != null ? Convert.ToInt32(result) : -1;
            }
            connection.Close();
        }

        return resultId;
    }

    /// ------------------------------ Query  ------------------------------ ///

    private int DatabaseGetIntQuerybyId(int id, string idType, string queryType, string table)
    {
        int resultId = -1;
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = $"SELECT {queryType} FROM {table} WHERE {idType} = @{idType} LIMIT 1;";
            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue($"@{idType}", id);
                var result = command.ExecuteScalar();
                resultId = result != null ?  Convert.ToInt32(result) : -1;
            }
            connection.Close();
        }
        
        return resultId;
    }

    private string DatabaseGetStringQuerybyId(int id, string idType, string queryType, string table)
    {
        string resultString = "";
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = $"SELECT {queryType} FROM {table} WHERE {idType} = @{idType} LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue($"@{idType}", id);
                var result = command.ExecuteScalar();
                resultString  = result != null ? result.ToString() : "";
                connection.Close();
            }
        }
        return resultString;
    }

    /// ------------------------------ Query from Song data ------------------------------ ///

    private string GetStringByIdRola(int id_rola, string queryType)
    {
        return DatabaseGetStringQuerybyId(id_rola, "id_rola", queryType, "rolas");
    }

    private int GetIntByIdRola(int id_rola, string queryType)
    {
        return DatabaseGetIntQuerybyId(id_rola, "id_rola", queryType, "rolas");
    }

    public string GetAlbumNameByIdRola(int id_rola)
    {
        return GetStringByIdAlbum(GetAlbumIdByIdRola(id_rola), "name");
    }

    public string GetPerformerNameByIdRola(int id_rola)
    {
        return GetStringByIdPerformer(GetPerformerIdByIdRola(id_rola), "name");
    }

    public string GetPathByIdRola(int id_rola)
    {
        return GetStringByIdRola(id_rola, "path");
    }

    public string GetTitleByIdRola(int id_rola)
    {
        return GetStringByIdRola(id_rola, "title");
    }

    public int GetTrackByIdRola(int id_rola)
    {
        return GetIntByIdRola(id_rola, "track");
    }

    public int GetYearByIdRola(int id_rola)
    {
        return GetIntByIdRola(id_rola, "year");
    }

    public string GetGenreByIdRola(int id_rola)
    {
        return GetStringByIdRola(id_rola, "genre");
    }

    /// ------------------------------ Query from Album data ------------------------------ ///

    private string GetStringByIdAlbum(int id_album, string queryType)
    {
        return DatabaseGetStringQuerybyId(id_album, "id_album", queryType, "albums");
    }

    private int GetIntByIdAlbum(int id_album, string queryType)
    {
        return DatabaseGetIntQuerybyId(id_album, "id_album", queryType, "albums");
    }

    public string GetAlbumPathByIdAlbum(int id_album)
    {
        return GetStringByIdAlbum(id_album, "path");
    }

    public string GetAlbumNameByIdAlbum(int id_album)
    {
        return GetStringByIdAlbum(id_album, "name");
    } 

    public int GetAlbumYearByIdAlbum(int id_album)
    {
        return GetIntByIdAlbum(id_album, "year");
    } 

    /// ------------------------------ PerformerType Query ------------------------------ ///

    private string GetStringByIdPerformer(int id_performer, string queryType)
    {
        return DatabaseGetStringQuerybyId(id_performer, "id_performer", queryType, "performers");
    }

    private int GetIntByIdPerformer(int id_performer, string queryType)
    {
        return DatabaseGetIntQuerybyId(id_performer, "id_performer", queryType, "performers");
    }

    public string GetPopularNameByIdPerformer(int id_performer)
    {
        return GetStringByIdPerformer(id_performer, "name");
    }

    public int GetIdTypeByIdPerformer(int id_performer)
    {
        return GetIntByIdPerformer(id_performer, "id_type");
    }
    
    
    /// ------------------------------  Query from Person data ------------------------------ ///

    private string GetStringByIdPerson(int id_person, string queryType)
    {
        return DatabaseGetStringQuerybyId(id_person, "id_person", queryType, "persons");
    }

    public string GetStageNameByIdPerson(int id_person)
    {
        return GetStringByIdPerson(id_person, "stage_name");
    }

    public string GetRealNameByIdPerson(int id_person)
    {
        return GetStringByIdPerson(id_person, "real_name");
    }

    public string GetBirthDateByIdPerson(int id_person)
    {
        return GetStringByIdPerson(id_person, "birth_date");
    }

    public string GetDeathDateByIdPerson(int id_person)
    {
        return GetStringByIdPerson(id_person, "death_date");
    }

    /// ------------------------------  Query from Group data ------------------------------ ///

    private string GetStringByIdGroup(int id_group, string queryType)
    {
        return DatabaseGetStringQuerybyId(id_group, "id_group", queryType, "groups");
    }

    public string GetGroupNameByIdGroup(int id_group)
    {
        return GetStringByIdGroup(id_group, "name");
    }

    public string GetStartDateByIdGroup(int id_group)
    {
        return GetStringByIdGroup(id_group, "start_date");
    }

    public string GetEndDateByIdGroup(int id_group)
    {
        return GetStringByIdGroup(id_group, "end_date");
    }

    /// ------------------------------  Query from In Group data ------------------------------ ///
    
    private List<int> InGroupTableGetIdsById(int id, string idType, string idQuery)
    {
        List<int> groupIds = new List<int>();

        using (SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            string query = $"SELECT {idQuery} FROM in_group WHERE {idType} = @{idType};";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@{idType}", id);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groupIds.Add(Convert.ToInt32(reader["id_group"]));
                    }
                }
            }
            connection.Close();
        }

        return groupIds;
    }

    public List<string> GetGroupNamesByIdPerson(int id_person)
    {
        List<int> groupIds = InGroupTableGetIdsById(id_person, "id_person", "id_group");
        List<string> groupNames = new List<string>();

        foreach(int id_group in groupIds)
            groupNames.Add(GetGroupNameByIdGroup(id_group));
        
        return groupNames;
    }

    public List<string> GetPersonNamesByIdGroup(int id_group)
    {
        List<int> personsIds = InGroupTableGetIdsById(id_group, "id_group", "id_person");
        List<string> personNames = new List<string>();
        foreach(int id_person in personsIds)
            personNames.Add(GetStageNameByIdPerson(id_person));
        
        return personNames;
    }


    /// ------------------------------ Auxiliar Query ------------------------------ ///

    public int GetAlbumIdByIdRola(int id_rola)
    {
       return DatabaseGetIntQuerybyId(id_rola ,"id_rola", "id_album", "rolas");
    }

    public int GetPerformerIdByIdRola(int id_rola)
    {        
       return DatabaseGetIntQuerybyId(id_rola, "id_rola", "id_performer", "rolas");
    }

    private int  GetSpecialIdByPerformerName(string performerName,  string queryType, string table) 
    {
        int resultInt = -1;
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string sQuery = $"SELECT {queryType} FROM {table} WHERE name = @name LIMIT 1;";

            using (SQLiteCommand command = new SQLiteCommand(sQuery, connection))
            {
                command.Parameters.AddWithValue($"@name", performerName);
                var result = command.ExecuteScalar();
                resultInt  = result != null ? Convert.ToInt32(result) : -1;
                connection.Close();
            }
        }
        return resultInt;
    }

    public int GetIdPersonByPerformerName(string performerName)
    {
        return GetSpecialIdByPerformerName(performerName, "id_person", "persons");
    }

    public int GetIdGroupByPerformerName(string performerName)
    {
        return GetSpecialIdByPerformerName(performerName, "id_group", "groups");
    }
}
