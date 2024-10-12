using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Group : PerformerType
{
    public string GroupName { get; set; }
    public List<string> Members { get; set; }

    public Group() : base()
    {
        GroupName = "";
        Members = new List<string>();
    }

    public Group(int idType, int idPerformer, DatabaseManager dbm) : base(idType, idPerformer, dbm)
    {
        GroupName = dbm.GetGroupNameByIdGroup(Id_PerformerType);
        Members = dbm.GetPersonNamesByIdGroup(Id_PerformerType);
    }

    public override string GetSpecialName()
    {
        return GroupName;
    }
}