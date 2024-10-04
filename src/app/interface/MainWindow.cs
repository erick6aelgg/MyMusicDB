using System;
using Gtk;
using System.IO;

namespace MusicDatabase.ui;

public class MainWindow
{
    private Window mainWindow;

    public MainWindow(){}

    public void ShowWindow()
    {
        mainWindow = new Window("Mus1c_Dat4base");
        mainWindow.SetDefaultSize(500, 350);

        Button directoryButton = new Button("Seleccionar directorio");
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
        Dialog notificationDialog = new Dialog(advice, parentDialog, DialogFlags.Modal);
        notificationDialog.SetSizeRequest(225, 200);

        Label dialogLabel = new Label(message);
        notificationDialog.ContentArea.PackStart(dialogLabel, true, false, 1);
        dialogLabel.Show();
        notificationDialog.AddButton("Salir", ResponseType.Close);


        notificationDialog.Response += (o, args) =>
        {
            notificationDialog.Hide();
            notificationDialog.Dispose();
        };

        notificationDialog.ShowAll();
    }

    private void DirectorySelectDialog()
    {
        DirectoryManager directoryManager = new DirectoryManager();
        Dialog directoryDialog = new Dialog("Directorio de música", mainWindow, DialogFlags.Modal);
        directoryDialog.SetSizeRequest(225, 200);
        directoryDialog.SetSizeRequest(225, 200);

        Label dialogLabel = new Label("Selecciona un directorio");
        directoryDialog.ContentArea.PackStart(dialogLabel, true, true, 0);
        dialogLabel.Show();

        string currentPath = directoryManager.getDirectoryPath();

        Label dialogCurrent = new Label("El directorio actual es:");
        directoryDialog.ContentArea.PackStart(dialogCurrent, true, true, 0);
        dialogCurrent.Show();
        Label dialogPath = new Label(currentPath);
        directoryDialog.ContentArea.PackStart(dialogPath, true, true, 2);
        dialogPath.Selectable = true;
        dialogPath.Show();

        Entry textEntry = new Entry();
        textEntry.PlaceholderText = "Ingrese un directorio..."; 
        directoryDialog.ContentArea.PackStart(textEntry, true, true, 2);
        textEntry.Show();

        directoryDialog.AddButton("Guardar", ResponseType.Ok);
        directoryDialog.AddButton("Cancelar", ResponseType.Close);

        

        directoryDialog.Response += (o, args) =>
        {   if(args.ResponseId == ResponseType.Ok)
            {
                try
                {
                    string newPath = textEntry.Text;
                    if(newPath.Equals(currentPath))
                        notification(null, "El directorio es el mismo.");
                    else
                        directoryManager.setDirectoryPath(newPath);

                    directoryDialog.Hide();
                    directoryDialog.Dispose();
                }
                catch(DirectoryNotFoundException dnfe)
                {
                    notification(directoryDialog, dnfe.Message);
                }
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