using System; 
using System.IO; //Entrada y salida de archivos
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
                        Console.WriteLine(new string('-', 40));
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Se pordujo un error en la lectura de archivos: {ex.Message}");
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
            Console.WriteLine(mp3File);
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

}