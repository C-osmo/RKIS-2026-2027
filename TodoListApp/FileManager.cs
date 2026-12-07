using System;
using System.IO;

public static class FileManager
{
    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
            Directory.CreateDirectory(dirPath);
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        
        string content = $"{profile.FirstName};{profile.LastName};{profile.BirthYear}";
        File.WriteAllText(filePath, content);
    }

    public static Profile LoadProfile(string filePath)
    {
        if (!File.Exists(filePath)) return null;

        string content = File.ReadAllText(filePath);
        string[] parts = content.Split(';');

        if (parts.Length == 3)
        {
            return new Profile(parts[0], parts[1], int.Parse(parts[2]));
        }
        return null;
    }
}