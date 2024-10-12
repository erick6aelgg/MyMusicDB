using System;
using MusicDatabase.miner;

namespace SongData.performer;

public abstract class PerformerType
{
    public int Id_PerformerType { get; set; }
    public string PopularName { get; set; }
    public string InitialDate { get; set; }
    public string FinalDate { get; set; }

    public PerformerType()
    {
        Id_PerformerType = -1;
        PopularName = "";
        InitialDate = "";
        FinalDate = "";
    }

    public PerformerType(int idType, int idPerformer, DatabaseManager dbm)
    {
        if (idType == 0)
        {   
            string name = dbm.GetPopularNameByIdPerformer(idPerformer);
            Id_PerformerType = dbm.GetIdPersonByPerformerName(name);
            PopularName = dbm.GetStageNameByIdPerson(Id_PerformerType);
            InitialDate = dbm.GetBirthDateByIdPerson(Id_PerformerType);
            FinalDate = dbm.GetDeathDateByIdPerson(Id_PerformerType);
        }
        else
        {
            Id_PerformerType = dbm.GetIdGroupByPerformerName(dbm.GetPopularNameByIdPerformer(idPerformer));
            PopularName = dbm.GetGroupNameByIdGroup(Id_PerformerType);
            InitialDate = dbm.GetStartDateByIdGroup(Id_PerformerType);
            FinalDate = dbm.GetEndDateByIdGroup(Id_PerformerType);
        }
    }

    public abstract string GetSpecialName();

}