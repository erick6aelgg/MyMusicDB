using System; 
using System.IO; //Entrada y salida de archivos
using System.Text; //Para StringBuilder
using System.Collections.Generic; //Lista

namespace MusicalDataBase.app;

public class Miner
{
    public Miner(){}

    public void Mine(string directoryPath)
    {
        if(Directory.Exists(directoryPath))
        {
            try
            {  
                Console.WriteLine("Número de archivos: " + Directory.GetFiles(directoryPath,"*",SearchOption.AllDirectories).Length);

                string[] filesMp3 = Directory.GetFiles(directoryPath, "*.mp3", SearchOption.AllDirectories);

                Console.WriteLine("Número de archivos mp3: " + filesMp3.Length);
                if(filesMp3.Length > 0)
                {
                    Console.WriteLine("Se encontraron los siguientes archivos mp3:");
                    foreach(string file in filesMp3)
                    {
                        Console.WriteLine(new string('-', 40));
                        ReadLabels(file);
                    }
                }
                Console.WriteLine("Se minaron los archivos correctamente");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Se pordujo un error en la lectura de archivos: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("El minero terminó de minar.");
            }
        }
        else
        {
            Console.WriteLine("No se encontró el directorio: " + directoryPath);
        }
    }

    private void ReadLabels(string mp3File){
        try
        {
            TagLib.File file = TagLib.File.Create(mp3File);
            StringBuilder mp3Info = new StringBuilder();

            mp3Info.AppendLine($"Intérprete: {ReadPerformer(file)}");
            mp3Info.AppendLine($"Título: {ReadTitle(file)}");
            mp3Info.AppendLine($"Álbum: {ReadAlbum(file)}");
            mp3Info.AppendLine($"Año de grabación: {ReadRecordingTime(file)}");
            mp3Info.AppendLine($"Género: {ReadGenre(file)}");
            mp3Info.AppendLine($"Número de pista: {ReadTrackNumber(file)}");

            Console.WriteLine(mp3Info.ToString());
        }
        catch(UnauthorizedAccessException ex)
        {
            Console.WriteLine($"No se pudo acceder al archivo \"{mp3File}\", {ex.Message} ");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Se pordujo un error en la lectura de archivos: {ex.Message}");
        }
    }

    ///TPE1 - Lead performer(s)/Soloist(s).
    private string ReadPerformer(TagLib.File file)
    {
        return file.Tag.Performers.Length > 0 ? file.Tag.Performers[0] : "UNKNOWN"; 
    }

    ///TIT2 - Title/songname/content.
    private string ReadTitle(TagLib.File file)
    {
        return file.Tag.Title ?? "UNKNOWN";
    }

    ///TALB - Album/Movie/Show title.
    private string ReadAlbum(TagLib.File file)
    {
        return file.Tag.Album ?? "UNKNOWN";
    }

    ///TDRC - Recording time.
    private uint ReadRecordingTime(TagLib.File file)
    {
        return file.Tag.Year;
    }

    ///TCON - Content type - genre.
    private string ReadGenre(TagLib.File file)
    {
        return file.Tag.FirstGenre ?? "UNKNOWN";
    }

    ///TRCK - Track number/Position in set.
    private string ReadTrackNumber(TagLib.File file)
    {   
        uint track = TrackNumber(file);
        uint total = TotalTracks(file);
        return total > 0 ? $"{track}/{total}" : $"{track}";
    }

    //Track number
    private uint TrackNumber(TagLib.File file)
    {
        return file.Tag.Track;
    }

    ///Position in set.
    private uint TotalTracks(TagLib.File file)
    {
        return file.Tag.TrackCount;
    }

}