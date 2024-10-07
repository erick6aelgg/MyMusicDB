using System;
using Gtk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class SongListView : ScrolledWindow
{
    private ListStore _listStore;
    private TreeView _treeView;

    public SongListView() : base()
    {
        _listStore = new ListStore(typeof(int), typeof(string), typeof(string));
        _treeView = new TreeView();

        _treeView.AppendColumn("#", new CellRendererText(), "text", 0);
        _treeView.AppendColumn("Título", new CellRendererText(), "text", 1);
        _treeView.AppendColumn("Descripción", new CellRendererText(), "text", 2);

        _treeView.Model = _listStore;
        for(uint i = 1; i <= 30; i++)
            AddRow(i,"Rola", "Mas cosas");

        Add(_treeView);

        ShowAll();
    }

    public void AddRow(uint index, string title, string description)
    {
        _listStore.AppendValues(index, title, description);
    }


}