using System.Collections.ObjectModel;

namespace FlashCards.Core;

/// <summary>Колода: название, набор карточек и накопленная статистика тренировок.</summary>
public class Deck : ObservableObject
{
    private string _name = "";

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public ObservableCollection<Card> Cards { get; set; } = new();

    public Statistics Statistics { get; set; } = new();

    public override string ToString() => $"{Name} ({Cards.Count})";
}
