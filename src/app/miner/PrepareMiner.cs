using System;
using System.IO;

namespace MusicDatabase.miner;

public class PrepareMiner
{
    public static void PrepareAndMine()
    {
        string configDirectory = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/.config";
        
        if(!Directory.Exists(configDirectory))
            Directory.CreateDirectory(configDirectory);

        string appDirectory = Path.Combine(configDirectory, "musicDatabaseApp_myp2"); 
        if(!Directory.Exists(appDirectory))
            Directory.CreateDirectory(appDirectory);

        DatabaseManager dbm = new DatabaseManager(appDirectory);

        string configFile = Path.Combine(appDirectory, "config");

        if(!File.Exists(configFile))
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(configFile, false))
                {
                    writer.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Sin acceso: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error de IO: {ex.Message}");
            }
        }

        try
        {
            Miner m = new Miner(dbm);
            using(StreamReader reader = new StreamReader(configFile))
            {
                m.Mine(reader.ReadLine());
            }
        }
        catch(IOException ioe)
        {
            Console.WriteLine($"Ocurrió un error al leer el archivo: {ioe.Message}");
        }
        catch(Exception e)
        {
            Console.WriteLine($"Ocurrió un error al minar los archivos: {e.Message}");
        }
    }
}
