using System;
using MusicDatabase.miner;

namespace SongData.performer;

public class Performer
{
    public int IdPerformer { get; set; }
    public int IdType { get; set; }
    public string Name { get; set; }
    public PerformerType PerformerType { get; set; }

    public Performer()
    {
        IdPerformer = -1;
        IdType = 3;
        Name = "";
        PerformerType = null;
    }

    public Performer(int idPerformer, DatabaseManager dbm)
    {
        IdPerformer = idPerformer;
        IdType = dbm.GetIdTypeByIdPerformer(idPerformer);
        
        if (IdType == 0)
        {
            PerformerType = new Person(IdType, IdPerformer, dbm);
            Name = dbm.GetStageNameByIdPerson(PerformerType.GetSpecialId());
        }
        else
        {
            PerformerType = new Group(IdType, IdPerformer, dbm);
            Name = dbm.GetGroupNameByIdGroup(PerformerType.GetSpecialId());
        }
    }
}