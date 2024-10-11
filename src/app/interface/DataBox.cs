using System;
using Gtk;
using Gdk;

namespace MusicDatabase.ui;

public class DataBox : Box
{
    protected Grid grid;
    protected Entry entry1;
    protected Entry entry2;
    protected Entry entry3;
    protected Entry entry4;
    protected Button button;

    public event EventHandler<string> entryChanged1;
    public event EventHandler<string> entryChanged2;
    public event EventHandler<string> entryChanged3;
    public event EventHandler<string> entryChanged4;
    public event EventHandler<EventArgs> buttonPress;

    public DataBox(string row1, string row2, string row3, string row4, string buttonInfo, string row5 = "") : base(Orientation.Vertical, 15)
    {
        grid = new Grid();
        grid.ColumnSpacing = 3;
        grid.RowSpacing = 0;

        Label label1 = new Label(row1);
        entry1 = new Entry();
        entry1.Activated += OnEntryChanged1;
        entry1.Hexpand = true;
        entry1.Vexpand = true;
        grid.Attach(label1, 0, 0, 1, 1);
        grid.Attach(entry1, 1, 0, 1, 1);

        Label label2 = new Label(row2);
        entry2 = new Entry();
        entry2.Activated += OnEntryChanged2;
        entry2.Hexpand = true;
        entry2.Vexpand = true;
        grid.Attach(label2, 0, 1, 1, 1);
        grid.Attach(entry2, 1, 1, 1, 1);

        Label label3 = new Label(row3);
        entry3 = new Entry();
        entry3.Activated += OnEntryChanged3;
        entry3.Hexpand = true;
        entry3.Vexpand = true;  
        grid.Attach(label3, 0, 2, 1, 1);
        grid.Attach(entry3, 1, 2, 1, 1);

        Label label4 = new Label(row4);
        entry4 = new Entry();
        entry4.Activated += OnEntryChanged4;
        entry4.Hexpand = true;
        entry4.Vexpand = true;  
        grid.Attach(label4, 0, 3, 1, 1);
        grid.Attach(entry4, 1, 3, 1, 1);

        Label label5 = new Label(row5);
        button = new Button(buttonInfo);
        button.Clicked += OnButtonClicked;  
        button.Hexpand = true;
        button.Vexpand = true;  
        grid.Attach(label5, 0, 4, 1, 1);
        grid.Attach(button, 1, 4, 1, 1);

        Add(grid);
    }

    public void UpdateEntry1(string entry1Info = "")
    {
        entry1.Text = entry1Info;
        entry1.PlaceholderText = entry1Info;
    }

    public void UpdateEntry2(string entry2Info = "")
    {
        entry2.Text = entry2Info;
        entry2.PlaceholderText = entry2Info; 
    }

    public void UpdateEntry3(string entry3Info = "")
    {
        entry3.Text = entry3Info;
        entry3.PlaceholderText = entry3Info;  
    }

    public void UpdateEntry4(string entry4Info = "")
    {
        entry4.Text = entry4Info; 
        entry4.PlaceholderText = entry4Info;
    }

    public void UpdateButton(string buttonInfo = "")
    {
        button.Label = buttonInfo; 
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