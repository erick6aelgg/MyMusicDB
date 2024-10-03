using System;

namespace MusicDatabase.app;

class Program
{
    static void Main(string[] args)
    {
        DatabaseManager dbm = new DatabaseManager();
        Miner m = new Miner(dbm);
        Console.WriteLine("Minero instanciado");
        
        if(args.Length > 0)
            m.Mine(args[0]);
        else
            m.Mine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
    }
}
