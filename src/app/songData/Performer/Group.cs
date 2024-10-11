using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Group : PerformerType
{
    public int Id_Group { get; set; }
    public List<string> Members { get; set; }

    public Group() : base()
    {
        Members = new List<string>();
    }

    public Group(int idType, int idPerformer, DatabaseManager dbm) : base(idType, idPerformer, dbm)
    {
        Members = dbm.GetPersonNamesByIdGroup(Id_Group);
    }
}