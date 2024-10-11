using System;
using Gtk;
using Gdk;

namespace MusicDatabase.ui;

public class SongDataBox : Box
{
    private Entry entry1;
    private Entry entry2;
    private Entry entry3;
    private Entry entry4;
    private Button albumButton;

    public event EventHandler<string> entryChanged1;
    public event EventHandler<string> entryChanged2;
    public event EventHandler<string> entryChanged3;
    public event EventHandler<string> entryChanged4;
    public event EventHandler<EventArgs> buttonPress;

    public SongDataBox(string AlbumName = "Editar album") : base(Orientation.Vertical, 15)
    {

        Grid grid = new Grid();
        grid.ColumnSpacing = 3;
        grid.RowSpacing = 0;

        Label label1 = new Label("Titulo");
        entry1 = new Entry();
        entry1.Activated += OnEntryChanged1;
        entry1.Vexpand = true;
        grid.Attach(label1, 0, 0, 1, 1);
        grid.Attach(entry1, 1, 0, 1, 1);

        Label label2 = new Label("Año");
        entry2 = new Entry();
        entry2.Activated += OnEntryChanged2;
        entry2.Vexpand = true;
        grid.Attach(label2, 0, 1, 1, 1);
        grid.Attach(entry2, 1, 1, 1, 1);

        Label label3 = new Label("Genero");
        entry3 = new Entry();
        entry3.Activated += OnEntryChanged3;
        entry3.Vexpand = true;  
        grid.Attach(label3, 0, 2, 1, 1);
        grid.Attach(entry3, 1, 2, 1, 1);

        Label label4 = new Label("Track");
        entry4 = new Entry();
        entry4.Activated += OnEntryChanged4;
        entry4.Vexpand = true;  
        grid.Attach(label4, 0, 3, 1, 1);
        grid.Attach(entry4, 1, 3, 1, 1);

        Label label5 = new Label("Albúm");
        albumButton = new Button(AlbumName);
        albumButton.Clicked += OnButtonClicked;  
        albumButton.Vexpand = true;  
        grid.Attach(label5, 0, 4, 1, 1);
        grid.Attach(albumButton, 1, 4, 1, 1);

        Add(grid);

        ShowAll();
    }

    public void UpdateEntry1(string title = "")
    {
        entry1.Text = title;
        entry1.PlaceholderText = title;
    }

    public void UpdateEntry2(string year = "")
    {
        entry2.Text = year;
        entry2.PlaceholderText = year; 
    }

    public void UpdateEntry3(string genre = "")
    {
        entry3.Text = genre;
        entry3.PlaceholderText = genre;  
    }

    public void UpdateEntry4(string track = "")
    {
        entry4.Text = track; 
        entry4.PlaceholderText = track;
    }

    public void UpdateAlbumButton(string albumName = "")
    {
        albumButton.Label = albumName; 
    }

    private void OnButtonClicked(object sender, EventArgs e)
    {
        buttonPress?.Invoke(sender, e);
    }

    private void OnEntryChanged1(object sender, EventArgs args)
    {
        Entry entry = sender as Entry;
        if (entry != null)
        {
            entryChanged1?.Invoke(sender, entry.Text);
        }
    }

    private void OnEntryChanged2(object sender, EventArgs args)
    {
        Entry entry = sender as Entry;
        if (entry != null)
        {
            entryChanged2?.Invoke(sender, entry.Text);
        }
    }

    private void OnEntryChanged3(object sender, EventArgs args)
    {
        Entry entry = sender as Entry;
        if (entry != null)
        {
            entryChanged3?.Invoke(sender, entry.Text);
        }
    }

    private void OnEntryChanged4(object sender, EventArgs args)
    {
        Entry entry = sender as Entry;
        if (entry != null)
        {
            entryChanged4?.Invoke(sender, entry.Text);
        }
    }
}