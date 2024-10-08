using System;
using MusicDatabase.miner;

namespace SongData.performer;

public class Performer
{
    private int _id_performer;
    private int _type;
    private string _name;
    private PerformerType _performerType;

    public Performer()
    {
        //Se crea por defecto
        _id_performer = -1;
        _type = 3;
        _name = "";
        _performerType = null;
    }

    public Performer(int id_performer, DatabaseManager dbm)
    {
        //Usar un dbm para obtener los datos segun el Id
        _id_performer = id_performer;
        _type = 2;
        _name = "";
        if(_type == 0)
            _performerType = new Person();
        else
            _performerType = new Group();
    }
}