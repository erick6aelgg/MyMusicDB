using System;
using Gtk;
using System.IO;
using MusicDatabase.miner;

namespace MusicDatabase.ui;

public class Controller
{   
    private MainWindow _mainWindow;
    private DirectoryManager _directoryManager;

    public Controller()
    {
        _mainWindow = new MainWindow();
        _directoryManager = new DirectoryManager();

        _mainWindow.ChangeDirectoryClicked += OnChangeDirectory;
        _mainWindow.MineDirectoryClicked += OnMineDirectory;
    }

    /// ------------------------- Directory Select ------------------------- ///
    
    private void OnChangeDirectory(object sender, EventArgs e)
    {
        string currentPath = _directoryManager.GetDirectoryPath();
        
        DirectoryDialog directoryDialog = new DirectoryDialog(_mainWindow, currentPath);

        directoryDialog.ChangeDirectoryRequestClicked += OnChangeDirectoryRequest;
        
    }
    
    public void OnChangeDirectoryRequest (object sender, string newPath)
    {
        try
        {
            if(string.IsNullOrEmpty(newPath))
            {
                _mainWindow.Advice("No se ingresó ningún directorio.");
            }
            else if(Directory.Exists(newPath))
            {
                if(newPath.Equals(_directoryManager.GetDirectoryPath()))
                {
                    _mainWindow.Advice("El directorio  ingresado es el mismo.");
                }
                else
                {
                    _directoryManager.SetDirectoryPath(newPath);
                    _mainWindow.Advice("El directorio se cambió correctamente.");
                    DirectoryDialog directoryDialog = sender as DirectoryDialog;
                    directoryDialog.UpdateCurrentPath(newPath);
                }
            }
            else
            {
                _mainWindow.Advice("El directorio no existe\nSin cambios realizados.");
            }
        } 
        catch (Exception e)
        {
            _mainWindow.Advice(e.Message, "Error inesperado");
        }
        
    }

    /// ------------------------- Directory Mining ------------------------- ///

    public void OnMineDirectory(object sender, EventArgs e)
    {
        DatabaseManager dbm = new DatabaseManager(_directoryManager.GetAppSettingsPath());
        Miner miner = new Miner(dbm);

        miner.Mine(_directoryManager.GetDirectoryPath());
    }

}