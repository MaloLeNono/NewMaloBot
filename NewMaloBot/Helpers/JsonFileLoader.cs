using Newtonsoft.Json;

namespace NewMaloBot.Helpers;

public static class JsonFileLoader
{
    private static readonly string JsonDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "newmalobot");
    
    public static bool LoadFile<T>(string fileName, out T? obj)
    {
        string filePath = Path.Combine(JsonDirectory, fileName);
        
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        
        if (!File.Exists(filePath))
        {
            obj = default;
            return false;
        }

        string json = File.ReadAllText(filePath);
        obj = JsonConvert.DeserializeObject<T>(json);
        return true;
    }

    public static void SaveFile(string fileName, object? obj)
    {
        string filePath = Path.Combine(JsonDirectory, fileName);
        
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        
        string json = JsonConvert.SerializeObject(obj, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }
}