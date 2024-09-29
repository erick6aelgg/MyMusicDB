using System;

namespace MusicalDataBase.app;

class Program
{
    static void Main(string[] args)
    {
        Miner m = new Miner();
        Console.WriteLine("Minero instanciado");
        if(args.Length > 0)
            m.Mine(args[0]);
        else
            m.Mine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
    }
}
