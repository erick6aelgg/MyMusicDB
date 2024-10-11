using System;
using Gtk;
using System.IO;

namespace MusicDatabase.ui;

public class AlbumDialog : Dialog
{
    private Grid grid; 
    private Entry nameEntry; 
    private Entry yearEntry; 

    public event EventHandler<string> NameChanged;
    public event EventHandler<string> YearChanged;

    public AlbumDialog(Window parent) : base("Editar álbum", parent, DialogFlags.Modal)
    {
        SetSizeRequest(225, 200);
        grid = new Grid();
        grid.ColumnSpacing = 3;
        grid.RowSpacing = 0;

        Label label1 = new Label("Nombre: ");
        nameEntry = new Entry();
        nameEntry.Activated += OnNameChanged;
        nameEntry.Hexpand = true;
        nameEntry.Vexpand = true;
        grid.Attach(label1, 0, 0, 1, 1);
        grid.Attach(nameEntry, 1, 0, 1, 1);

        Label label2 = new Label("Año: ");
        yearEntry = new Entry();
        yearEntry.Activated += OnYearChanged; 
        yearEntry.Hexpand = true;
        yearEntry.Vexpand = true;
        grid.Attach(label2, 0, 1, 1, 1);
        grid.Attach(yearEntry, 1, 1, 1, 1);

        ContentArea.PackStart(grid, true, true, 0);
        
        Button button = new Button("Guardar cambios");
        button.Clicked += SaveChanges;
        button.Show();

        ContentArea.PackStart(button, true, true, 0);
        ShowAll();
    }

    public void UpdateNameEntry(string name)
    {
        nameEntry.Text = name;
        nameEntry.PlaceholderText = name;
    }

    public void UpdateYearEntry(string year)
    {
        yearEntry.Text = year;
        yearEntry.PlaceholderText = year;
    }

    private void OnNameChanged (object sender,  EventArgs args)
    {
        string text = nameEntry.Text;
        NameChanged?.Invoke(sender, text);
    }

    private void OnYearChanged (object sender,  EventArgs args)
    {
        string text = yearEntry.Text;
        YearChanged?.Invoke(sender, text);
    }

    private void SaveChanges(object sender,  EventArgs args)
    {
        OnNameChanged(sender, args);
        OnYearChanged(sender, args);
    }
}