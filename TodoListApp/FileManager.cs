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
    public static void SaveTodos(TodoList todos, string filePath)
    {
        string[] lines = new string[todos.Count];

        for (int i = 1; i <= todos.Count; i++)
        {
            var item = todos.GetItem(i);

          
            string safeText = item.Text.Replace("\r", "").Replace("\n", "\\n");
            string isDoneStr = item.IsDone ? "true" : "false";
            string dateStr = item.LastUpdate.ToString("yyyy-MM-ddTHH:mm:ss");

            lines[i - 1] = $"{i - 1};\"{safeText}\";{isDoneStr};{dateStr}";
        }

        File.WriteAllLines(filePath, lines);
    }

    public static TodoList LoadTodos(string filePath)
    {
        TodoList list = new TodoList();
        if (!File.Exists(filePath)) return list;

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

         
            string[] parts = line.Split(';');

            if (parts.Length >= 4)
            {
                
                string textPart = string.Join(";", parts[1..^2]);
                string cleanText = textPart.Trim('"').Replace("\\n", "\n");

                bool isDone = bool.Parse(parts[^2]);
                DateTime lastUpdate = DateTime.Parse(parts[^1]);

                TodoItem item = new TodoItem(cleanText);
                item.IsDone = isDone;
                item.LastUpdate = lastUpdate;

                list.Add(item);
            }
        }
        return list;
    }
}