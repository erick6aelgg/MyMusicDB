using System; 
using System.IO; //Entrada y salida de archivos
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Formats.Png;

namespace MusicDatabase.miner;

public class ImageManager
{

    public static byte[] GetArkWorkBytes(string mp3FilePath)
    {
        TagLib.File mp3File = TagLib.File.Create(mp3FilePath);
        var artWork = mp3File.Tag.Pictures;
        if(artWork.Length > 0)
            return artWork[0].Data.Data;
        
        return null;
    }

    public static byte[] ImageToBytes(string filePath)
    {
        return File.ReadAllBytes(filePath);
    }

} 