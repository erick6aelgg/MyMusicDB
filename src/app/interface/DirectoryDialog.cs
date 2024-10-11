using System;
using Gtk;
using System.IO;

namespace MusicDatabase.ui;

public class DirectoryDialog : Dialog
{

    private Label pathLabel;
    private Entry pathEntry;

    public event EventHandler<string> ChangeDirectoryRequestClicked;

    public DirectoryDialog(Window parent, string currentPath) : base ("Seleccionar directorio", parent, DialogFlags.Modal)
    {
        SetSizeRequest(225, 200);

        Label currentLabel = new Label($"El directorio actual es:");
        ContentArea.PackStart(currentLabel, false, true, 2);
        currentLabel.Show();

        pathLabel = new Label(currentPath);
        ContentArea.PackStart(pathLabel, false, true, 2);
        pathLabel.Selectable = true;
        pathLabel.Show();

        Label dialogLabel = new Label("Ingresa un directorio para minar");
        ContentArea.PackStart(dialogLabel, false, true, 2);
        dialogLabel.Show();

        pathEntry = new Entry(currentPath);
        pathEntry.PlaceholderText = "Ingrese un directorio..."; 
        pathEntry.Activated += OnSaveButtonCliked;
        ContentArea.PackStart(pathEntry, false, false, 2);
        pathEntry.Show();

        Button saveButton = new Button("Guardar");
        ContentArea.PackStart(saveButton, true, false, 2);
        saveButton.Show();

        saveButton.Clicked += OnSaveButtonCliked;
        
        Button exitButton = new Button("Salir");
        ContentArea.PackStart(exitButton, true, false, 2);
        exitButton.Clicked += (sender, args) =>
        {
            Hide();
            Dispose();
        };
        exitButton.Show();

        ShowAll();
    }

    private void OnSaveButtonCliked(object sender, EventArgs e)
    {
        string newPath = pathEntry.Text;
        ChangeDirectoryRequestClicked?.Invoke(this, newPath);
    }

    public void UpdateCurrentPath(string newPath)
    {
        pathLabel.Text = newPath;
    }
}