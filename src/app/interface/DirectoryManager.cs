using System;
using System.IO;

public class DirectoryManager
{
    private string _configAppPath;
    private string _filePath;

    public DirectoryManager()
    {
        _configAppPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config/musicDatabaseApp_myp2");
        _filePath = Path.Combine(_configAppPath, "config");
    }

    private void checkPath()
    {
        if(!Directory.Exists(_configAppPath))
            Directory.CreateDirectory(_configAppPath);
        
        if(!File.Exists(_filePath))
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false))
                writer.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)); 
        }   
    }

    public string getConfigAppPath()
    {
        checkPath();
        return _configAppPath;
    }

    public string getFilePath()
    {
        checkPath();
        return _filePath;
    }

    public string getDirectoryPath()
    {
        checkPath();
        string directoryPath = "";
        using (StreamReader reader = new StreamReader(_filePath))
        {
            directoryPath = reader.ReadLine();
        }
        return directoryPath;
    }

    public void setDirectoryPath(string newPath)
    {
        checkPath();
        if(!Directory.Exists(newPath))
            throw new DirectoryNotFoundException("El directorio ingresado no es válido");

        using (StreamWriter writer = new StreamWriter(_filePath, false))
        {
            writer.WriteLine(newPath);
        }
    }
}