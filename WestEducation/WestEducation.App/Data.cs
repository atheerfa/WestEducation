using System.Text.Json;
using System.Text.Json.Serialization;
using WestEducation.Domain;

namespace WestEducation.App;

public static class Data
{
    public static void SparaKurser(string path, IEnumerable<Kurs> kurser)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        File.WriteAllText(path, JsonSerializer.Serialize(kurser, options));
    }

    public static List<Kurs> LasaKurser(string path)
    {
        if (!File.Exists(path)) return new();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<Kurs>>(File.ReadAllText(path), options) ?? new();
    }
}
