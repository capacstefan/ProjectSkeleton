using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheAdventure.Game;

public sealed class SaveData
{
    public int HighScore { get; set; }
    public int SkinIndex { get; set; }
    public int ThemeIndex { get; set; }

    [JsonIgnore]    /// nu stiam
    public string FilePath { get; set; } = string.Empty;

    private static JsonSerializerOptions Options = new() ////// nu stiam optiunea
    {
        WriteIndented = true,
    };

    public static SaveData Load( string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new SaveData{ FilePath = filePath };
        }

        try
        {
            var json = File.ReadAllText(filePath);
            var data= JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData(); ///////////////////////////////////// verificare null dara if
            data.FilePath = filePath;
            return data ;
        }
        catch
        {
            return new SaveData { FilePath = filePath };
        }
    }

    public void Save(){
        if (FilePath is null) return;
        var dir = Path.GetDirectoryName(FilePath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir!);   /////////garantare ca nu e null
        }
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, Options));
    }
}
