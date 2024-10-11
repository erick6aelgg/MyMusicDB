using System;
using MusicDatabase.miner;

namespace SongData.performer;

public class Performer
{
    public int Id_Performer { get; set; }
    public int Id_Type { get; set; }
    public string Name { get; set; }
    public PerformerType PerformerType { get; set; }

    public Performer()
    {
        Id_Performer = -1;
        Id_Type = 3;
        Name = "";
        PerformerType = null;
    }

    public Performer(int idPerformer, DatabaseManager dbm)
    {
        Id_Performer = idPerformer;
        Id_Type = dbm.GetIdTypeByIdPerformer(idPerformer);
        
        if (Id_Type == 0)
        {
            PerformerType = new Person(Id_Type, Id_Performer, dbm);
            Name = dbm.GetStageNameByIdPerson(PerformerType.Id_PerformerType);
        }
        else
        {
            PerformerType = new Group(Id_Type, Id_Performer, dbm);
            Name = dbm.GetGroupNameByIdGroup(PerformerType.Id_PerformerType);
        }
    }
}