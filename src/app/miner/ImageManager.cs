using System; 
using System.IO; //Entrada y salida de archivos
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Formats.Png;

namespace MusicDatabase.miner;

public class ImageManager
{
    private string _directoryPath;
    private string _path;

    public ImageManager(string directoryPath)
    {
        _directoryPath = directoryPath;
        _path = $"{_directoryPath}/artWork.png";
    }

    public string GetPath()
    {
        return _path;
    }

    private void SaveImage(byte[] imageBytes)
    {
        using (Image<Rgba32> image = Image.Load<Rgba32>(imageBytes))
        {
            image.Save(_path, new PngEncoder());
        }
    }

    private byte[] GetArkWorkBytes(string mp3FilePath)
    {
        TagLib.File mp3File = TagLib.File.Create(mp3FilePath);
        var artWork = mp3File.Tag.Pictures;
        if(artWork.Length > 0)
            return artWork[0].Data.Data;
        
        return null;
    }

    private byte[] ImageToBytes(string path)
    {
        return File.ReadAllBytes(path);
    }

    public void UpdateImage(string path, bool preloadImage = false)
    {
        byte[] imageBytes = null;
        if(preloadImage)
            imageBytes = ImageToBytes(path);
        else
            imageBytes = GetArkWorkBytes(path);
        SaveImage(imageBytes);
    }

} 