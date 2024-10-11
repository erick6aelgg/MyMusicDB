using System;
using System.IO;

namespace MusicDatabase.miner;

public class DirectoryManager
{
    private string _appSettingsPath;
    private string _filePath;

    public DirectoryManager()
    {
        _appSettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local/share/musicDatabaseApp_myp2");
        _filePath = Path.Combine(_appSettingsPath, "config");
    }

    private void CheckPath()
    {
        if(!Directory.Exists(_appSettingsPath))
            Directory.CreateDirectory(_appSettingsPath);
        
        if(!File.Exists(_filePath))
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false))
                writer.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)); 
        }   
    }

    public string GetAppSettingsPath()
    {
        CheckPath();
        return _appSettingsPath;
    }

    public string GetFilePath()
    {
        CheckPath();
        return _filePath;
    }
    

    public string GetDirectoryPath()
    {
        CheckPath();
        string directoryPath = "";
        using (StreamReader reader = new StreamReader(_filePath))
        {
            directoryPath = reader.ReadLine();
        }
        return directoryPath;
    }

    public void SetDirectoryPath(string newPath)
    {
        CheckPath();
        using (StreamWriter writer = new StreamWriter(_filePath, false))
        {
            writer.WriteLine(newPath);
        }
    }

}