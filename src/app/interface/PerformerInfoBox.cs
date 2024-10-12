using System;
using Gtk;
using Gdk;
using System.IO;
using System.Text;

namespace MusicDatabase.ui;

public class PerformerInfoBox : Box
{
    private DataBox performerData;
    private PerformerTypeListView performerList; 

    public PerformerInfoBox(int space = 0) : base(Orientation.Vertical, space)
    {
        performerData = new DataBox("Nombre popular: ", "Nombre: " ,"Fecha inicial: ", "Fecha final: ", "Grupo", "Tipo");
        performerData.Halign = Align.Center;
        PackStart(performerData, true, true, 5);

        performerList = new PerformerTypeListView();
        PackStart (performerList, true, true, 0);
    }

    public DataBox GetPerformerDataBox()
    {
        return performerData;
    }
}