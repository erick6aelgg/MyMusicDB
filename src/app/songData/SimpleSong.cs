using System;

using MusicDatabase.miner;

public class SimpleSong
{
    public int Id_Rola { get; set; }
    public string Performer { get; set; }
    public string Album { get; set; }
    public string Title { get; set; }

    public SimpleSong(int id_rola, DatabaseManager dbm)
    {
        Id_Rola = id_rola;
        Title = dbm.GetTitleByIdRola(Id_Rola);
        Performer =  dbm.GetPerformerNameByIdRola(Id_Rola);
        Album = dbm.GetAlbumNameByIdRola(Id_Rola);
    }
    public SimpleSong(int id_rola, string title, string performer, string album)
    {
        Id_Rola = id_rola;
        Title = title;
        Performer =  performer;
        Album = album;
    }
}