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
            Console.WriteLine("Número de archivos: " + Directory.GetFiles(directoryPath,"*",SearchOption.AllDirectories).Length);

            string[] filesMp3 = Directory.GetFiles(directoryPath, "*.mp3", SearchOption.AllDirectories);
            
            Console.WriteLine("Número de archivos mp3: " + filesMp3.Length);
            if(filesMp3.Length > 0)
            {
                Console.WriteLine("Se encontraron los siguientes archivos mp3:");
                foreach(string file in filesMp3)
                    Console.WriteLine(file);
            }
        }
        else
        {
            Console.WriteLine("No se encontró el directorio: " + directoryPath);
        }
    }
}