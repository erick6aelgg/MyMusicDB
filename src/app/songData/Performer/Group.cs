using System;
using System.Collections.Generic;
using MusicDatabase.miner;

namespace SongData.performer;

public class Group : PerformerType
{
    public int IdGroup { get; set; }
    public List<string> Members { get; set; }

    public Group() : base()
    {
        IdGroup = -1;
        Members = new List<string>();
    }

    public Group(int idType, int idPerformer, DatabaseManager dbm) : base(idType, idPerformer, dbm)
    {
        IdGroup = dbm.GetIdGroupByPerformerName(dbm.GetPopularNameByIdPerformer(idPerformer));
        Members = dbm.GetPersonNamesByIdGroup(IdGroup);
    }

    public override int GetSpecialId()
    {
        return IdGroup;
    }

}