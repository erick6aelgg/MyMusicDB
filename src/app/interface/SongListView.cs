using System;
using Gtk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class SongListView : ScrolledWindow
{
    private ListStore _listStore;
    private TreeView _treeView;

    public event EventHandler<RowActivatedArgs> RowActivatedEvent;

    public TreeView GetTreeView(){ return _treeView; }

    public SongListView() : base()
    {
        _listStore = new ListStore(typeof(int), typeof(string), typeof(string), typeof(string));
        _treeView = new TreeView();

        TreeViewColumn pathColumn = new TreeViewColumn("Path", new CellRendererText(), "text", 0);

        TreeViewColumn titleColumn = new TreeViewColumn("Título", new CellRendererText(), "text", 1);
        titleColumn.Resizable = true;
        _treeView.AppendColumn(titleColumn);

        TreeViewColumn performerColumn = new TreeViewColumn("Interprete", new CellRendererText(), "text", 2);
        performerColumn.Resizable = true;
        _treeView.AppendColumn(performerColumn);

        TreeViewColumn albumColumn = new TreeViewColumn("Álbum", new CellRendererText(), "text", 3);
        albumColumn.Resizable = true;
        _treeView.AppendColumn(albumColumn);

        _treeView.RowActivated += (sender, args) => RowActivatedEvent?.Invoke(this, args);

        _treeView.Model = _listStore;

        AddRow(1,"Rola","Performer", "Álbum");
        AddRow(2,"Rola","Performer", "Álbum");


        Add(_treeView);

        ShowAll();
    }

    public void AddRow(int path, string title, string performer, string album)
    {
        _listStore.AppendValues(path, title, performer, album);
    }


}