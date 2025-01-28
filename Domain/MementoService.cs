using System;
using System.IO;
using System.Threading.Tasks;

namespace Domain;

public class MementoService<T>
    where T : class, new()
{
    public async Task<T> Get()
    {
        var path = GetDefaultMementoFilePath();

        if (File.Exists(path))
        {
            var text = await File.ReadAllTextAsync(path);

            var obj = System.Text.Json.JsonSerializer.Deserialize<T>(text);
            if (obj != null)
                return obj;
        }

        return new T();
    }

    private static string GetDefaultMementoFilePath()
    {
        var basePath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(basePath, Constants.AppName, typeof(T).Name);
    }

    public async Task Change(Action<T> action)
    {
        var obj = await Get();

        action(obj);

        var path = GetDefaultMementoFilePath();
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var serializedValue = System.Text.Json.JsonSerializer.Serialize(obj);

        await File.WriteAllTextAsync(path, serializedValue);
    }
}