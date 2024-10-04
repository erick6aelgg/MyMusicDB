using System;
using Gtk;

namespace MusicDatabase.ui;

public class MainWindow
{

    private Window directoryWindow;

    public MainWindow(){}

    public void ShowWindow()
    {
        Window mainWindow = new Window("Mus1c_Dat4base");
        mainWindow.SetDefaultSize(500, 350);

        Button directoryButton = new Button("Ventana de prueba");
        directoryButton.Clicked += (sender, e) =>
        {
            if(directoryWindow == null)
                DirectorySelectWindow();
            else
                directoryWindow.Present();
        };
        mainWindow.Add(directoryButton);

        mainWindow.DeleteEvent += delegate { Application.Quit(); };
        mainWindow.ShowAll();
    }

    private void DirectorySelectWindow()
    {
        directoryWindow = new Window("Ventana de prueba");
        directoryWindow.Resize(300,175);

        Label message = new Label("Esta es una ventana de prueba");
        directoryWindow.Add(message);

        directoryWindow.ShowAll();
    }
}