using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Person : PerformerType
{
    public int IdPerson { get; set; }
    public string RealName { get; set; }
    public List<string> Groups { get; set; }

    public Person() : base()
    {
        RealName = "";
        Groups = new List<string>();
    }

    public Person(int idType, int idPerformer, DatabaseManager dbm) : base(idType, idPerformer, dbm)
    {
        IdPerson = dbm.GetIdPersonByPerformerName(dbm.GetPopularNameByIdPerformer(idPerformer));
        RealName = dbm.GetRealNameByIdPerson(IdPerson);
        Groups = dbm.GetGroupNamesByIdPerson(IdPerson);
    }


    public override int GetSpecialId()
    {
        return IdPerson;
    }
}