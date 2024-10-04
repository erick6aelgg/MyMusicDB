using System;
using Gtk;

namespace MusicDatabase.ui;

public class Program
{
    static void Main(string[] args)
    {
        Application.Init();

        MainWindow window = new MainWindow();
        window.ShowWindow();

        Application.Run();
    }
}