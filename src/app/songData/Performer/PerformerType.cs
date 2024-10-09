using System;
using MusicDatabase.miner;

namespace SongData.performer;

public abstract class PerformerType
{
    protected int IdPerformerType { get; set; }
    protected string PopularName { get; set; }
    protected string InitialDate { get; set; }
    protected string FinalDate { get; set; }

    public PerformerType()
    {
        IdPerformerType = -1;
        PopularName = "";
        InitialDate = "";
        FinalDate = "";
    }

    public PerformerType(int idType, int idPerformer, DatabaseManager dbm)
    {
        if (idType == 0)
        {   
            string name = dbm.GetPopularNameByIdPerformer(idPerformer);
            IdPerformerType = dbm.GetIdPersonByPerformerName(name);
            PopularName = dbm.GetStageNameByIdPerson(IdPerformerType);
            InitialDate = dbm.GetBirthDateByIdPerson(IdPerformerType);
            FinalDate = dbm.GetDeathDateByIdPerson(IdPerformerType);
        }
        else
        {
            IdPerformerType = dbm.GetIdGroupByPerformerName(dbm.GetPopularNameByIdPerformer(idPerformer));
            PopularName = dbm.GetGroupNameByIdGroup(IdPerformerType);
            InitialDate = dbm.GetStartDateByIdGroup(IdPerformerType);
            FinalDate = dbm.GetEndDateByIdGroup(IdPerformerType);
        }
    }

    public abstract int GetSpecialId();

}