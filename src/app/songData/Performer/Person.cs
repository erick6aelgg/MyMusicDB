using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Person : PerformerType
{
    public string RealName { get; set; }
    public List<string> Groups { get; set; }

    public Person() : base()
    {
        RealName = "";
        Groups = new List<string>();
    }

    public Person(int idType, int idPerformer, DatabaseManager dbm) : base(idType, idPerformer, dbm)
    {
        RealName = dbm.GetRealNameByIdPerson(Id_PerformerType);
        Groups = dbm.GetGroupNamesByIdPerson(Id_PerformerType);
    }

    public override string GetSpecialName()
    {
        return RealName;
    }
}