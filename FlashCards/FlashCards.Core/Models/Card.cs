using System.Text.Json.Serialization;

namespace FlashCards.Core;

/// <summary>Карточка: вопрос, ответ и (необязательно) путь к картинке.</summary>
public class Card : ObservableObject
{
    private string _question = "";
    private string _answer = "";
    private string? _imagePath;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Question
    {
        get => _question;
        set => SetField(ref _question, value);
    }

    public string Answer
    {
        get => _answer;
        set => SetField(ref _answer, value);
    }

    /// <summary>Путь к файлу картинки или null, если картинки нет.</summary>
    public string? ImagePath
    {
        get => _imagePath;
        set => SetField(ref _imagePath, value);
    }

    [JsonIgnore]
    public bool HasImage => !string.IsNullOrWhiteSpace(ImagePath);

    public override string ToString() => Question;
}
