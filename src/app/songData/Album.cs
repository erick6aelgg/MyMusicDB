using System;
using SongData.performer;
using MusicDatabase.miner;

namespace SongData;

public class Album
{
    public int IdAlbum { get; set; }
    public string AlbumPath { get; set; }
    public string Name { get; set; }
    public int Year { get; set; }

    public Album()
    {
        IdAlbum = -1;
        AlbumPath = "";
        Name = "";
        Year = -1;
    }

    public Album(int idAlbum, DatabaseManager dbm)
    {
        IdAlbum = idAlbum;
        AlbumPath = dbm.GetAlbumPathByIdAlbum(IdAlbum);
        Name = dbm.GetAlbumNameByIdAlbum(IdAlbum);
        Year = dbm.GetAlbumYearByIdAlbum(IdAlbum);
    }
}