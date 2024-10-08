using System;
using MusicDatabase.miner;

namespace SongData.performer;

public abstract class PerformerType
{
    private int _idPerformerType;
    private string _popularName;
    private int _initialDate;  
    private int _finalDate;  

    public PerformerType()
    {
        //Se crea por defecto
        _idPerformerType = -1;
        _popularName = "";
        _initialDate = -1;
        _finalDate = -1;
    }

    public PerformerType(int idPerformerType, DatabaseManager dbm)
    {
        //Usar un dbm para obtener los datos segun el Id
        _idPerformerType = idPerformerType;
        _popularName = "";
        _initialDate = 0;
        _finalDate = 0;
    }
}