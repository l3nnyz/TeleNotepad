using System.IO;
using System.Text.Json;

namespace TeleNotepad;

public class ChannelNotes
{
    public const int ChannelCount = 6;

    private readonly string notesPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "TeleNotepad",
        "notes.json");

    private string LastChannelPath => Path.Combine(Path.GetDirectoryName(notesPath)!, "channel.txt");

    public int LoadLastChannel()
    {
        if (File.Exists(LastChannelPath))
        {
            return int.Parse(File.ReadAllText(LastChannelPath));
        }
        return 0;
    }

    public void SaveLastChannel(int channel)
    {
        File.WriteAllText(LastChannelPath, (channel + 1).ToString());
    }

    private string[] texts = Enumerable.Repeat("", ChannelCount).ToArray();

    public void Load()
    {
        if (File.Exists(notesPath))
        {
            texts = JsonSerializer.Deserialize<string[]>(File.ReadAllText(notesPath))!;
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(notesPath)!);
        File.WriteAllText(notesPath, JsonSerializer.Serialize(texts));
    }

    public string Read(int channel)
    {
        return texts[channel];
    }

    public void Write(int channel, string text)
    {
        texts[channel] = text;
    }
}
