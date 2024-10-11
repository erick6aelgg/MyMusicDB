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
        SetAsGroup();
        performerData.Halign = Align.Center;
        PackStart(performerData, true, true, 5);

        performerList = new PerformerTypeListView();
        PackStart (performerList, true, true, 0);
    }

    public DataBox GetPerformerDataBox()
    {
        return performerData;
    }

    public void SetAsPerson()
    {
        performerData = new DataBox("Nombre: ", "Nombre real: " ,"Fecha de nacimiento: ", "Fecha de muerte: ", "Editar tipo");
    }

    public void SetAsGroup()
    {
        performerData = new DataBox("Nombre: ", "Nombre del grupo: " ,"Fecha de inicio: ", "Fecha de fin: ", "Editar tipo");
    }


}