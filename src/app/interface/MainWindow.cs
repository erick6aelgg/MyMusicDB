using System;
using Gtk;
using System.IO;
using System.Text;
using MusicDatabase.miner;

namespace MusicDatabase.ui;

public class MainWindow : Window
{
    private Box mainBox;
    private CssProvider cssProvider;

    public event EventHandler<EventArgs> ChangeDirectoryClicked;
    public event EventHandler<EventArgs> MineDirectoryClicked;
    
    public MainWindow() : base("Mus1c_Dat4base")
    {
        SetDefaultSize(500, 300);
        SetPosition(WindowPosition.Center);

        ChargeColors();
        MainBoxSetup();
        Add(mainBox);

        DeleteEvent += delegate { Application.Quit(); };
        ShowAll();
    }

    /// ------------------------- Color setup ------------------------- ///

    private void ChargeColors()
    {
        cssProvider = new CssProvider();
        StringBuilder cssData = new StringBuilder();

        cssData.AppendLine(BackgroundColor());

        cssProvider.LoadFromData(cssData.ToString());
        StyleContext.AddProviderForScreen(Gdk.Screen.Default, cssProvider, uint.MaxValue);
    }

    private string BackgroundColor()
    {
        return @"
            window {
                background-color: darkGrey; 
            }
        ";
    }

    /// ------------------------- Notification ------------------------- ///

    public void Notification(string message, string advice = "Aviso")
    {
        Dialog notificationDialog = new Dialog(advice, null, DialogFlags.Modal);
        notificationDialog.SetSizeRequest(150, 100);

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

    /// ------------------------- Boxes ------------------------- ///

    private void MainBoxSetup() 
    {
        mainBox = new Box(Orientation.Horizontal, 2);

        LeftSection();
        MiddleSection();
        RightSection();
    }

    private void LeftSection()
    {
        Box leftBox = new Box(Orientation.Vertical, 1);
        leftBox.SetSizeRequest(250, -1);

        Button minerButton = new Button("Minar directorio");
        minerButton.SetSizeRequest (100, 30); 

        minerButton.Clicked += OnMineDirectoryClicked;
        leftBox.PackStart(minerButton, false , false, 0);
        

        Label text = new Label("Aquí va info del artista");
        leftBox.PackStart(text, true, false, 2);
        text.Selectable = true;
    

        mainBox.PackStart(leftBox, true, true, 3);
    }

    private void MiddleSection()
    {
        Box middleBox = new Box(Orientation.Vertical, 2);
        middleBox.SetSizeRequest(400, -1);

        MiddleUpSection(middleBox);
        MiddleBottomSection(middleBox);
        mainBox.PackStart(middleBox, true, true, 3);
    }

    private void MiddleUpSection(Box middleBox)
    {
        Box upBox = new Box(Orientation.Vertical, 0);

        Entry searchBox = new Entry();
        searchBox.PlaceholderText = "Ingrese el titulo de una canción..."; 

        upBox.PackStart(searchBox, true, true, 0);
        middleBox.PackStart(upBox, false, false,0);
    }

    private void MiddleBottomSection(Box middleBox)
    {
        Box bottomBox = new Box(Orientation.Vertical, 0);

        Label text = new Label("Aquí va un list view para las canciones");
        middleBox.PackStart(text, true, false, 0);

        middleBox.PackStart(bottomBox, true, true, 0);
    }

    private void RightSection()
    {
        Box rightBox = new Box(Orientation.Vertical, 0);
        rightBox.SetSizeRequest(250, -1);

        Button directoryButton = new Button("Seleccionar directorio");
        directoryButton.SetSizeRequest (100, 30); 
        directoryButton.Clicked += OnChangeDirectoryClicked;    
        rightBox.PackStart(directoryButton, false , false, 1);
        
        CoverArt(rightBox);
        
        Label text = new Label("Aquí van botones para\nreproducir la música");
        rightBox.PackStart(text, true, false, 5);

        mainBox.PackStart(rightBox, true, true, 3);
    }

    /// ------------------------- Directory Select ------------------------- ///

    private void OnChangeDirectoryClicked(object sender, EventArgs e)
    {
        ChangeDirectoryClicked?.Invoke(sender, e);
    }

    /// ------------------------- Miner Directory ------------------------- ///

    private void OnMineDirectoryClicked(object sender, EventArgs e)
    {
        MineDirectoryClicked?.Invoke(sender, e);
    }    

    /// ------------------------- CoverArt ------------------------- ///

    //Falta refactorizar
    private void CoverArt(Box box)
    {   
        Image img = null;
        Gdk.Pixbuf coverArt = null;
        string coverArtPath = Directory.GetCurrentDirectory() + "/resources/icon.png";

        if(File.Exists(coverArtPath))
        {
            coverArt = new Gdk.Pixbuf(coverArtPath);
            img = new Image(coverArtPath); 
        }
        else
        {
            img = new Image("");
            img.SetSizeRequest(100,100);
        }

        SizeAllocated += (object o, SizeAllocatedArgs args) =>
        {
            int size = args.Allocation.Width/5;
            if(File.Exists(coverArtPath) && img != null)
            {
                Gdk.Pixbuf coverArtR = coverArt.ScaleSimple(size, size, Gdk.InterpType.Bilinear);
                img.Pixbuf = coverArtR;
            }
        };


        box.PackStart(img, false, false, 30);
    }
}