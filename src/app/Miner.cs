using System; 
using System.IO; //Entrada y salida de archivos
using System.Text; //Para StringBuilder
using System.Collections.Generic; //Lista

namespace MusicDatabase.app;

public class Miner
{
    private DatabaseManager _dbm;
    public Miner(DatabaseManager dbm)
    {
        _dbm = dbm;
    }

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

    private void ReadLabels(string file){
        try
        {
            string directoryPath = Path.GetDirectoryName(file);
            TagLib.File mp3File = TagLib.File.Create(file);
            
            string performer = ReadPerformer(mp3File);
            string title = ReadTitle(mp3File);
            string album = ReadAlbum(mp3File);
            int year = (int)ReadRecordingTime(mp3File);
            string genre = ReadGenre(mp3File);

            _dbm.AddPerformer(performer);
            _dbm.AddAlbum(directoryPath, album ,year);

            StringBuilder mp3Info = new StringBuilder();
            mp3Info.AppendLine($"Intérprete: {performer}");
            mp3Info.AppendLine($"Título: {title}");
            mp3Info.AppendLine($"Álbum: {album}");
            mp3Info.AppendLine($"Año de grabación: {year}");
            mp3Info.AppendLine($"Género: {genre}");
            mp3Info.AppendLine($"Número de pista: {ReadTrackNumber(mp3File)}");
            Console.WriteLine(mp3Info.ToString());

        }
        catch(UnauthorizedAccessException ex)
        {
            Console.WriteLine($"No se pudo acceder al archivo \"{file}\", {ex.Message} ");
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Se pordujo un error en la lectura de archivos: {ex.Message}");
        }
    }

    ///TPE1 - Lead performer(s)/Soloist(s).
    private string ReadPerformer(TagLib.File mp3File)
    {
        return mp3File.Tag.Performers.Length > 0 ? mp3File.Tag.Performers[0] : "Unknown"; 
    }

    ///TIT2 - Title/songname/content.
    private string ReadTitle(TagLib.File mp3File)
    {
        return mp3File.Tag.Title ?? "Unknown";
    }

    ///TALB - Album/Movie/Show title.
    private string ReadAlbum(TagLib.File mp3File)
    {
        return mp3File.Tag.Album ?? "Unknown";
    }

    ///TDRC - Recording time.
    private uint ReadRecordingTime(TagLib.File mp3File)
    {
        return mp3File.Tag.Year != 0 ? mp3File.Tag.Year : (uint)DateTime.Now.Year;
    }

    ///TCON - Content type - genre.
    private string ReadGenre(TagLib.File mp3File)
    {
        return mp3File.Tag.FirstGenre ?? "Unknown";
    }

    ///TRCK - Track number/Position in set.
    private string ReadTrackNumber(TagLib.File mp3File)
    {   
        uint track = TrackNumber(mp3File);
        uint total = TotalTracks(mp3File);
        return total > 0 ? $"{track}/{total}" : $"{track}";
    }

    //Track number
    private uint TrackNumber(TagLib.File mp3File)
    {
        return mp3File.Tag.Track;
    }

    ///Position in set.
    private uint TotalTracks(TagLib.File mp3File)
    {
        return mp3File.Tag.TrackCount;
    }
}