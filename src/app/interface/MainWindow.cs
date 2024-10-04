using System;
using Gtk;

namespace MusicDatabase.ui;

public class MainWindow
{
    private Window mainWindow;
    public MainWindow(){}

    public void ShowWindow()
    {
        mainWindow = new Window("Mus1c_Dat4base");
        mainWindow.SetDefaultSize(500, 350);

        Button directoryButton = new Button("Dialogo de prueba");
        directoryButton.Clicked += (sender, e) =>
        {
                DirectorySelectDialog();    
        };
        mainWindow.Add(directoryButton);

        mainWindow.ShowAll();
        mainWindow.DeleteEvent += delegate { Application.Quit(); };
    }

    private void DirectorySelectDialog()
    {
        Dialog directoryDialog = new Dialog("Dialogo de prueba", mainWindow, DialogFlags.Modal);
        directoryDialog.SetSizeRequest(300, 275);

        Label dialogLabel = new Label("Este es un dialogo de prueba");
        directoryDialog.ContentArea.PackStart(dialogLabel, true, true, 0);
        dialogLabel.Show(); 

        directoryDialog.Response += (o, args) =>
        {
            directoryDialog.Hide();
            directoryDialog.Dispose();
        };

        directoryDialog.ShowAll();
    }
}