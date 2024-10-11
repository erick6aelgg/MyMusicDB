using System;
using Gtk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class PerformerTypeListView : ScrolledWindow
{
    private ListStore _listStore;
    private TreeView _treeView;

    public event EventHandler<RowActivatedArgs> RowActivatedEvent;

    public TreeView GetTreeView(){ return _treeView; }

    public PerformerTypeListView() : base()
    {
        SetSizeRequest(100, 200);
        _listStore = new ListStore(typeof(string));
        _treeView = new TreeView();

        TreeViewColumn titleColumn = new TreeViewColumn("Nombre", new CellRendererText(), "text", 0);
        titleColumn.Resizable = true;
        _treeView.AppendColumn(titleColumn);

        _treeView.RowActivated += (sender, args) => RowActivatedEvent?.Invoke(this, args);

        _treeView.Model = _listStore;

        Add(_treeView);

        ShowAll();
    }

    public void AddRow(string name)
    {
        _listStore.AppendValues(name);
    }

    public void Clear()
    {
        _listStore.Clear();
    }
    
}