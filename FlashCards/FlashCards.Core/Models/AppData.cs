using System.Text.Json;

namespace FlashCards.Core;

/// <summary>Всё состояние приложения: список колод. Сохраняется в один JSON-файл.</summary>
public class AppData : ISerializable
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public List<Deck> Decks { get; set; } = new();

    public string Serialize() => JsonSerializer.Serialize(this, Options);

    public void Deserialize(string json)
    {
        var loaded = JsonSerializer.Deserialize<AppData>(json, Options)
                     ?? throw new InvalidDataException("The file is empty or has a wrong format.");
        Decks = loaded.Decks ?? new List<Deck>();
    }
}
