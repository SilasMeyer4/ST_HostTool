using System.IO;
using System.Text.Json;

namespace ST_HostTool.Source.Services;

public class JsonFileService
{
    public T? Load<T>(string path)
    {
        return JsonSerializer.Deserialize<T>(File.ReadAllText(path));
    }

    public void Save<T>(string path, T value)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(value));
    }
}