using System;
using System.Text.Json;

namespace fnote.data;

public class SaveManager
{
    private static readonly string saveFilePath = AppDomain.CurrentDomain.BaseDirectory;
    public static void Save<T>(T data) where T : IData
    {
        string json = JsonSerializer.Serialize(data, Program.JsonOption);
        File.WriteAllText(Path.Combine(saveFilePath, T.FileName), json);
    }

    public static T Load<T>() where T : IData, new()
    {
        if(!File.Exists(Path.Combine(saveFilePath, T.FileName)))
        {
            return new T();
        }
        string json = File.ReadAllText(Path.Combine(saveFilePath, T.FileName));
        return JsonSerializer.Deserialize<T>(json, Program.JsonOption)??new T();
    }
}
