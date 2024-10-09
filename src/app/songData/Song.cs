using System;
using System.Text;
using SongData.performer;
using MusicDatabase.miner;

namespace SongData;

public class Song
{
    public int Id_Rola { get; set; }
    public Performer Performer { get; set; }
    public Album Album { get; set; }
    public string SongPath { get; set; }
    public string Title { get; set; }
    public int Track { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; }

    public Song()
    {
        //Se crea por defecto.
        Id_Rola = -1;
        Performer = null;
        Album = null;
        SongPath = "";
        Title = "";
        Year = -1;
        Genre = "";
    }

    public Song(int id_rola, DatabaseManager dbm)
    {
        //Usar un dbm para obtener los datos segun el Id.
        Id_Rola = id_rola;
        Performer = new Performer(dbm.GetPerformerIdByIdRola(Id_Rola), dbm);    
        Album = new Album(dbm.GetAlbumIdByIdRola(Id_Rola), dbm);
        SongPath = dbm.GetPathByIdRola(Id_Rola);
        Title = dbm.GetTitleByIdRola(Id_Rola);
        Track = dbm.GetTrackByIdRola(Id_Rola);
        Year = dbm.GetYearByIdRola(Id_Rola);
        Genre = dbm.GetGenreByIdRola(Id_Rola);
    }

    public override string ToString()
    {
        StringBuilder info = new StringBuilder();
        info.AppendLine($"Intérprete: {Performer.Name}");
        info.AppendLine($"Título: {Title}");
        info.AppendLine($"Álbum: {Album.Name}");
        info.AppendLine($"Año de grabación: {Year}");
        info.AppendLine($"Género: {Genre}");
        info.AppendLine($"Número de pista: {Track}"); 
        return info.ToString();
    }

}