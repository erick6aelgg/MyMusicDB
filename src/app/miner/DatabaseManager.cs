using System;
using System.IO; //Entrada y salida de archivos
using System.Text;
using System.Data.SQLite; //Para manejar la base de datos.
using System.Collections.Generic;
using SongData.performer;
using SongData;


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

    public uint GetRolasCount(string query = "SELECT COUNT(*) FROM rolas")
    {
        DatabaseCheck();
        uint rolasCount = 0;
        query = query + ";";
        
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

            using(SQLiteCommand command = new SQLiteCommand(query, connection))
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

    /// ------------------------------ Song Data By ID  ------------------------------ ///

    private Person GetPersonByPerformerName(string name)
    {
        Person person = new Person();

        using (var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

             string query = @"
                SELECT 
                    p.id_person,
                    p.stage_name,
                    p.real_name,
                    p.birth_date,
                    p.death_date
                FROM 
                    persons p
                WHERE 
                    p.stage_name = @stage_name;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@stage_name", name);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        person.Id_PerformerType = reader.GetInt32(0);
                        person.PopularName = reader.GetString(1);
                        person.RealName = reader.GetString(2);
                        person.InitialDate = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        person.FinalDate = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    }
                }
            }
        }

        return person;
    }

    private Group GetGroupByPerformerName(string name)
    {
        Group group = new Group();

        using (var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            string query = @"
                SELECT 
                    g.id_group,
                    g.name,
                    g.start_date,
                    g.end_date
                FROM 
                    groups g
                WHERE 
                    g.name = @name;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@name", name);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        group.Id_PerformerType = reader.GetInt32(0);
                        group.PopularName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        group.InitialDate = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        group.FinalDate = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    }
                }
            }
        }
        group.Members = GetPersonNamesByIdGroup(group.Id_PerformerType);
        return group;
    }

    private Performer GetPerformerByIdRola(int id_rola)
    {
        Performer performer = new Performer();

        using (var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            string query = @"
                SELECT 
                    p.id_performer,
                    p.id_type,
                    p.name
                FROM 
                    rolas r
                JOIN 
                    performers p ON r.id_performer = p.id_performer
                WHERE 
                    r.id_rola = @id_rola;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id_rola", id_rola);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        performer.Id_Performer = reader.GetInt32(0);
                        performer.Id_Type = reader.GetInt32(1);
                        performer.Name = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    }
                }
            }
        }


        if(performer.Id_Type == 0)
            performer.PerformerType = GetPersonByPerformerName(performer.Name);
        else
            performer.PerformerType = GetGroupByPerformerName(performer.Name);
        return performer;
    }

    private Album GetAlbumByIdRola(int id_rola)
    {
        Album album = new Album();

        using (var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            string query = @"
                SELECT 
                    a.id_album,
                    a.path,
                    a.name,
                    a.year
                FROM 
                    rolas r
                JOIN 
                    albums a ON r.id_album = a.id_album
                WHERE 
                    r.id_rola = @id_rola;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id_rola", id_rola);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        album.Id_Album = reader.GetInt32(0);
                        album.AlbumPath = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        album.Name = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        album.Year = reader.GetInt32(3);
                    }
                }
            }
        }

        return album;
    }

    public Song GetSongByIdRola(int id_rola)
    {

        Song songById = new Song();

        songById.Performer = GetPerformerByIdRola(id_rola);

        songById.Album = GetAlbumByIdRola(id_rola); 

        using (var connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();

            string query = @"
                SELECT 
                    r.id_rola,
                    r.title,
                    r.path,
                    r.track,
                    r.year,
                    r.genre
                FROM 
                    rolas r
                JOIN 
                    albums a ON r.id_album = a.id_album
                JOIN 
                    performers p ON r.id_performer = p.id_performer
                JOIN 
                    types t ON p.id_type = t.id_type
                WHERE 
                    r.id_rola = @id_rola;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@id_rola", id_rola);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        songById.Id_Rola = reader.GetInt32(0);
                        songById.Title = reader.IsDBNull(1) ? "" : reader.GetString(1);
                        songById.SongPath = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        songById.Track = reader.GetInt32(3);
                        songById.Year = reader.GetInt32(4);
                        songById.Genre = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    }
                }
            }
        }

        return songById;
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
            }
                connection.Close();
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


    /// ---------------------------------------- Edit ---------------------------------------- ///

    private void EditFromTableStringByIdRola(int id_rola, string newValue, string updateType, string table) 
    {
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string query = $"UPDATE {table} SET {updateType} = @new_value WHERE id_rola = @id_rola;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@id_rola", id_rola);
                command.Parameters.AddWithValue($"@new_value", newValue);
                var result = command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }

    private void EditFromTableIntByIdRola(int id_rola, int newValue, string updateType, string table) 
    {
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string query = $"UPDATE {table} SET {updateType} = @new_value WHERE id_rola = @id_rola;";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@id_rola", id_rola);
                command.Parameters.AddWithValue($"@new_value", newValue);
                var result = command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }


    public void SetNewTitleByIdRola(int id_rola, string title)
    {
        EditFromTableStringByIdRola(id_rola, title, "title", "rolas");
    }

    public void SetNewYearByIdRola(int id_rola, int year)
    {
        EditFromTableIntByIdRola(id_rola, year, "year", "rolas");
    }

    public void SetNewGenreByIdRola(int id_rola, string genre)
    {
        EditFromTableStringByIdRola(id_rola, genre, "genre", "rolas");
    }

    public void SetNewTrackByIdRola(int id_rola, int track)
    {
        EditFromTableIntByIdRola(id_rola, track, "track", "rolas");
    }

    private void EditFromTableStringByIdAlbum(int id_album, string newValue, string updateType, string table) 
    {
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string query = $"UPDATE {table} SET {updateType} = @new_value WHERE id_album = @id_album;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@id_album", id_album);
                command.Parameters.AddWithValue($"@new_value", newValue);
                var result = command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }

    private void EditFromTableIntByIdAlbum(int id_album, int newValue, string updateType, string table) 
    {
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string query = $"UPDATE {table} SET {updateType} = @new_value WHERE id_album = @id_album;";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@id_album", id_album);
                command.Parameters.AddWithValue($"@new_value", newValue);
                var result = command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }

    public void SetNewAlbumNameByIdAlbum(int id_album, string name)
    {
        EditFromTableStringByIdAlbum(id_album, name, "name", "albums");
    }

    public void SetNewAlbumYearByIdAlbum(int id_album, int year)
    {
        EditFromTableIntByIdAlbum(id_album, year, "year", "albums");
    }

    private void EditFromTableStringByIdPerformer(int id_performer, string newValue, string updateType, string table) 
    {
        using(SQLiteConnection connection = new SQLiteConnection(_connectionStr))
        {
            connection.Open();
            string query = $"UPDATE {table} SET {updateType} = @new_value WHERE id_performer = @id_performer;";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue($"@id_performer", id_performer);
                command.Parameters.AddWithValue($"@new_value", newValue);
                var result = command.ExecuteNonQuery();
            }
            connection.Close();
        }
    }

    public void SetNewNameByIdPerformer(int id_performer, string name)
    {
        EditFromTableStringByIdPerformer(id_performer, name, "name", "performers");
    }

}
