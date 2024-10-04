using System;
using Gtk;
using System.IO;
using MusicDatabase.miner;

namespace MusicDatabase.ui;

public class MainWindow
{
    private Window mainWindow;
    private Box mainBox;

    public MainWindow(){}

    public void ShowWindow()
    {
        mainWindow = new Window("Mus1c_Dat4base");
        mainWindow.SetDefaultSize(500, 350);

        mainBox = new Box(Orientation.Horizontal, 0);
        sections();

        mainWindow.Add(mainBox);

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

    private void sections()
    {
        leftSection();
        middleSection();
        rightSection();
    }

    private void leftSection()
    {
        Box leftBox = new Box(Orientation.Vertical, 5);

        Button directoryButton = new Button("Seleccionar directorio");
        directoryButton.SetSizeRequest (100, 30); 

        directoryButton.Clicked += (sender, e) =>
        {
                DirectorySelectDialog();    
        };
        leftBox.PackStart(directoryButton, false , true, 4);

        Button minerButton = new Button("Minar directorio");
        minerButton.SetSizeRequest (100, 30); 

        minerButton.Clicked += (sender, e) =>
        {
                LaunchMiner();    
        };
        leftBox.PackStart(minerButton, false , true, 4);

        Label text = new Label("Aquí va un texto");
        leftBox.PackStart(text, true, false, 2);
        text.Selectable = true;
    

        mainBox.PackStart(leftBox, true, false, 2);
    }

    private void middleSection()
    {
        Box middleBox = new Box(Orientation.Vertical, 5);
        Box mu_Box = new Box(Orientation.Vertical, 3);
        Box mb_Box = new Box(Orientation.Vertical, 5);

        middleUpSection(mu_Box);
        middleButtomSection(mb_Box);

        middleBox.PackStart(mu_Box, false, false, 2);
        middleBox.PackStart(mb_Box, true, true, 2);
        mainBox.PackStart(middleBox, true, false, 2);

    }

    private void middleUpSection(Box mu_Box)
    {
        Entry searchBox = new Entry();
        searchBox.PlaceholderText = "Ingrese el titulo de una canción..."; 
        searchBox.SetSizeRequest (-1, 30); 

        mu_Box.PackStart(searchBox, true, true, 2);     
    }

    private void middleButtomSection(Box mb_Box)
    {
        Label musicList = new Label("Aquí van las canciones en la base de datos");
        musicList.Selectable = true;
        mb_Box.PackStart(musicList, true, true, 5);
    }

    private void rightSection()
    {
        Box rightBox = new Box(Orientation.Vertical, 5);

        string coverPath = Directory.GetCurrentDirectory() + "/coverArt.png";

        Gdk.Pixbuf imagen = null;
        Image coverArt;

        if(File.Exists(coverPath))
        {
            imagen = new Gdk.Pixbuf(coverPath);
            Gdk.Pixbuf imagenRenderizadaOriginal = imagen.ScaleSimple(150, 150, Gdk.InterpType.Bilinear);
            coverArt = new Image(imagenRenderizadaOriginal);
        }else{
            coverArt = new Image();
            coverArt.SetSizeRequest(150,150);
        }

        rightBox.PackStart(coverArt, true, true, 10);

        mainWindow.SizeAllocated += (object o, SizeAllocatedArgs args) =>
        {
            if(File.Exists(coverPath) && imagen != null)
            {
                int size = args.Allocation.Width/3;
                Gdk.Pixbuf imagenRenderizada = imagen.ScaleSimple(size, size, Gdk.InterpType.Bilinear);
                coverArt.Pixbuf = imagenRenderizada;
            }
            
        };

        Label musicList = new Label(Directory.GetCurrentDirectory() + "/coverArt.png");
        rightBox.PackStart(musicList, true, true, 2);

        
        mainBox.PackStart(rightBox, true, false, 0);
    }

    private void LaunchMiner()
    {
        PrepareMiner.PrepareAndMine();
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
                    {
                        directoryManager.setDirectoryPath(newPath);
                        notification(null, "Se cambió el directorio con éxito");

                    }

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