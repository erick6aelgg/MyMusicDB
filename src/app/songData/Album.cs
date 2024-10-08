using System;
using SongData.performer;
using MusicDatabase.miner;

namespace SongData;

public class Album
{
    private int _id_album;
    private string _albumPath;
    private string _name;
    private int _year;

    public Album()
    {
        //Se crea por defecto
        _id_album = -1;
        _albumPath = "";
        _name = "";
        _year = -1;
    }

    public Album(int id_album, DatabaseManager dbm)
    {
        //Usar un dbm para obtener los datos segun el Id
        _id_album = id_album;
        _albumPath = "";
        _name = "";
        _year = 0;
    }
}