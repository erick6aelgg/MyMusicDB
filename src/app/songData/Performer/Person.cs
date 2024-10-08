using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Person : PerformerType
{
    private string _realName;
    private List<string> _groups;

    public Person() : base ()
    {
        //Se crea por defecto.
        _realName = "";
        _groups = new List<string>();
    }

    public Person(int idPerformerType, DatabaseManager dbm) : base (idPerformerType,  dbm)
    {
        //Usar un dbm para obtener los datos segun el Id.
        _realName = ""; 
        _groups = new List<string>(); //El dbm nos da esta información.
    }
}