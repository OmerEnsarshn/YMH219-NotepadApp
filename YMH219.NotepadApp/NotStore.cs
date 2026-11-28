using System.Text.Json;

namespace YMH219.NotepadApp;

public sealed class NotStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    public string FilePath { get; } = Path.Combine(AppContext.BaseDirectory, "Data", "notes.json");

    public List<Not> Load()
    {
        if (!File.Exists(FilePath)) return [];

        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Not>>(json, SerializerOptions) ?? [];
    }

    public void Save(IReadOnlyCollection<Not> notes)
    {
        var directory = Path.GetDirectoryName(FilePath);
        if (string.IsNullOrWhiteSpace(directory)) throw new IOException("Not klasörü bulunamadı.");

        Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(notes, SerializerOptions);
        var temporaryPath = FilePath + ".tmp";
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, FilePath, true);
    }
}
