using System;
using SongData.performer;
using MusicDatabase.miner;

namespace SongData;

public class Song
{
    private int _id_rola;
    private Performer _performer;
    private Album _album;
    private string _songPath;
    private string _title;
    private int _track;
    private int _year;
    private string _genre;

    public Song()
    {
        //Se crea por defecto
        _id_rola = -1;
        _performer = null;
        _album = null;
        _songPath = "";
        _title = "";
        _year = -1;
        _genre = "";
    }

    public Song(int id_rola, DatabaseManager dbm)
    {
        //Usar un dbm para obtener los datos segun el Id
        _id_rola = id_rola;
        _performer = new Performer(dbm.GetPerformerIdByRolaId(id_rola) , dbm);    
        _album = new Album(dbm.GetAlbumIdByRolaId(id_rola) , dbm);
        _songPath = "";
        _title = "";
        _year = -1;
        _genre = "";
    }
}