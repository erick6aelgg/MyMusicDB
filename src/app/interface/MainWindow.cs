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

    private void notification(Dialog parentDialog, string message, string advice = "Aviso")
    {
        Dialog directoryDialog = new Dialog(advice, parentDialog, DialogFlags.Modal);
        directoryDialog.SetSizeRequest(225, 200);

        Label dialogLabel = new Label(message);
        directoryDialog.ContentArea.PackStart(dialogLabel, true, false, 1);
        dialogLabel.Show();
        directoryDialog.AddButton("Salir", ResponseType.Close);


        directoryDialog.Response += (o, args) =>
        {
            directoryDialog.Hide();
            directoryDialog.Dispose();
        };

        directoryDialog.ShowAll();
    }

    private void DirectorySelectDialog()
    {
        Dialog directoryDialog = new Dialog("Dialogo de prueba", mainWindow, DialogFlags.Modal);
        directoryDialog.SetSizeRequest(225, 200);

        Label dialogLabel = new Label("Este es un dialogo de prueba");
        directoryDialog.ContentArea.PackStart(dialogLabel, true, true, 0);
        dialogLabel.Show(); 

        directoryDialog.AddButton("Guardar", ResponseType.Ok);
        directoryDialog.AddButton("Cancelar", ResponseType.Close);

        directoryDialog.Response += (o, args) =>
        {   if(args.ResponseId == ResponseType.Ok)
            {
                notification(directoryDialog, "No hay nada que guardar.");
            }
            else
            {
                directoryDialog.Hide();
                directoryDialog.Dispose();
            }
        };

        directoryDialog.ShowAll();
    }
}