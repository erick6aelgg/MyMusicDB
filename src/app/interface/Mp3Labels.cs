using System;

namespace MusicDatabase.miner;

public class Mp3Labels
{
    public static void SetTitle(string filePath, string newTitle)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Title = newTitle;
        mp3File.Save();
    }

    public static void SetAlbum(string filePath, string newAlbum)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Album = newAlbum;
        mp3File.Save();
    }

    public static void SetPerformer(string filePath, string newPerformer)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Performers = new String[] {newPerformer};
        mp3File.Save();
    }

    public static void SetGenre(string filePath, string newGenre)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Genres = null;
        mp3File.Tag.Genres = new String[] { newGenre };
        mp3File.Save();
    }

    public static void SetYear(string filePath, uint newYear)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Year = newYear;
        mp3File.Save();
    }

    public static void SetTrack(string filePath, uint newTrack)
    {
        var mp3File = TagLib.File.Create(filePath);
        mp3File.Tag.Track = newTrack;
        mp3File.Save();
    }


}