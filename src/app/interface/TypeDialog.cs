using System;
using Gtk;
using System.IO;

namespace MusicDatabase.ui;

public class TypeDialog : Dialog
{ 
    public event EventHandler<EventArgs> TypeChanged;

    public TypeDialog(Window parent, bool isGroup) : base("Editar álbum", parent, DialogFlags.Modal)
    {
        SetSizeRequest(225, 200);
        

        Label label1 = new Label("Este interprete es un");
        
        Label label2 = new Label(isGroup? "Grupo" : "Persona");

        string change = isGroup? "Person" : "Group";
        Label label3 = new Label($"¿Deseas cambiarlo a: { change }? ");
        

        ContentArea.PackStart(label1, true, true, 0);
        ContentArea.PackStart(label2, true, true, 0);
        ContentArea.PackStart(label3, true, true, 0);
        
        Box b = new Box(Orientation.Horizontal, 0);

        Button save = new Button("Confirmar");
        save.Clicked += Save;
        b.PackStart(save, true, true, 0);

        Button cancel = new Button("Cancelar");
        cancel.Clicked += Exit;
        b.PackStart(cancel, true, true, 0);


        ContentArea.PackStart(b, true, true, 0);
        ShowAll();
    }

    private void Save(object sender, EventArgs e)
    {
        TypeChanged?.Invoke(sender, e);
        Exit(sender, e);
    }

    private void Exit(object sender, EventArgs e)
    {
        Hide();
        //Dispose();
    }

    
}