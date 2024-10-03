using System;
using Gtk;

namespace MusicDatabase.app;

class Program
{
    static void Main(string[] args)
    {
        Application.Init();

        Window window = new Window("Mus1c_Dat4base");
        window.SetDefaultSize(400, 300);
        window.DeleteEvent += delegate { Application.Quit(); };

        Label label = new Label("¡Hola Mundo!");
        window.Add(label);

        window.ShowAll();

        Application.Run();
    }
}