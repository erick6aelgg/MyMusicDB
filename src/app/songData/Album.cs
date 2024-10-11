using System;
using SongData.performer;
using MusicDatabase.miner;

namespace SongData;

public class Album
{
    public int Id_Album { get; set; }
    public string AlbumPath { get; set; }
    public string Name { get; set; }
    public int Year { get; set; }

    public Album()
    {
        Id_Album = -1;
        AlbumPath = "";
        Name = "";
        Year = -1;
    }

    public Album(int idAlbum, DatabaseManager dbm)
    {
        Id_Album = idAlbum;
        AlbumPath = dbm.GetAlbumPathByIdAlbum(Id_Album);
        Name = dbm.GetAlbumNameByIdAlbum(Id_Album);
        Year = dbm.GetAlbumYearByIdAlbum(Id_Album);
    }
}