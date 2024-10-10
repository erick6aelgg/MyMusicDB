using System;
using Gtk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class MainWindow : Window
{
    private Box mainBox;
    private CssProvider cssProvider;
    private SongListView songListView;
    private Entry searchText;
    private Entry pageSearch;
    private Label totalPages;

    public event EventHandler<EventArgs> ChangeDirectoryClicked;
    public event EventHandler<EventArgs> MineDirectoryClicked;
    public event EventHandler<string> SearchRequestClicked;
    public event EventHandler<EventArgs> RechargeRequestClicked;
    public event EventHandler<EventArgs> PreviousPageClicked;
    public event EventHandler<string> SearchPageKeyPress;
    public event EventHandler<EventArgs> NextPageClicked;

    public SongListView GetSongListView(){ return songListView; }
    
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

    /// ------------------------- Advice ------------------------- ///

    public void Advice(string message, string advice = "Aviso")
    {
        Dialog adviceDialog = new Dialog(advice, null, DialogFlags.Modal);
        adviceDialog.SetSizeRequest(150, 100);

        Label dialogLabel = new Label(message);
        adviceDialog.ContentArea.PackStart(dialogLabel, true, false, 1);
        dialogLabel.Show();
        adviceDialog.AddButton("Salir", ResponseType.Close);

        adviceDialog.Response += (o, args) =>
        {
            adviceDialog.Hide();
            adviceDialog.Dispose();
        };

        adviceDialog.ShowAll();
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
        Box upBox = new Box(Orientation.Horizontal, 0);

        searchText = new Entry();
        searchText.PlaceholderText = "Ingrese el titulo de una canción..."; 
        searchText.Activated += OnSearchRequestClicked;

        Button searchRequest = new Button("Buscar");
        searchRequest.Clicked += OnSearchRequestClicked;

        Button rechargeRequest = new Button("Recargar");
        rechargeRequest.Clicked += OnRechargeRequestClicked;

        upBox.PackStart(searchText, true, true, 0);
        upBox.PackStart(searchRequest, false, false, 0);
        upBox.PackStart(rechargeRequest, false, false, 0);
        middleBox.PackStart(upBox, false, false,0);
    }

    private void MiddleBottomSection(Box middleBox)
    {
        Box bottomBox = new Box(Orientation.Vertical, 0);

        songListView = new SongListView();

        Box bottomBottomBox = new Box(Orientation.Horizontal, 0);
        Button previousPage = new Button("Anterior");
        previousPage.Clicked += OnPreviousPageClicked;

        pageSearch = new Entry();
        pageSearch.PlaceholderText = "1";
        pageSearch.Activated += OnSearchPageKeyPress;

        totalPages = new Label("1");

        Button nextPage = new Button("Siguiente");
        nextPage.Clicked += OnNextPageClicked;

        bottomBottomBox.PackStart(previousPage, true, true, 0);
        bottomBottomBox.PackStart(pageSearch, false, false, 0);
        bottomBottomBox.PackStart(totalPages, false, true, 30);
        bottomBottomBox.PackStart(nextPage, true, true, 0);

        middleBox.PackStart(songListView, true, true, 0);

        middleBox.PackStart(bottomBottomBox, false, false, 0);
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

    /// ------------------------- Song List View ------------------------- ///

    public void UpdatePage(uint newPage)
    {
        pageSearch.PlaceholderText = $"{newPage}";
    }

    public void UpdateTotalPages(uint newTotal)
    {
        totalPages.Text = $"/ {newTotal}";
    }

    private void OnSearchKeyPress(object sender, EventArgs e)
    {
        OnSearchRequestClicked(sender, e);
    }

    private void OnSearchRequestClicked(object sender, EventArgs e)
    {
        string search = searchText.Text;
        SearchRequestClicked?.Invoke(this, search);
    }

    private void OnRechargeRequestClicked(object sender, EventArgs e)
    {
        RechargeRequestClicked?.Invoke(sender, e);
    }

    private void OnPreviousPageClicked(object sender, EventArgs e)
    {
        PreviousPageClicked?.Invoke(sender, e);
    }

    private void OnSearchPageKeyPress(object sender, EventArgs e)
    {
        string newPage = pageSearch.Text;
        SearchPageKeyPress?.Invoke(this, newPage);
    }

    private void OnNextPageClicked(object sender, EventArgs e)
    {
        NextPageClicked?.Invoke(sender, e);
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