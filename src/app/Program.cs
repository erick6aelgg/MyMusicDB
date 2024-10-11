using System;
using Gtk;

namespace MusicDatabase.ui;

public class Program
{
    static void Main(string[] args)
    {
        Application.Init();

        new Controller();

        Application.Run();
    }
}