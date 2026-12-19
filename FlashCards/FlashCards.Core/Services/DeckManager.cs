using System.Collections.ObjectModel;

namespace FlashCards.Core;

/// <summary>Реализация IDeckManager: операции над колодами и карточками + сохранение/загрузка в JSON.</summary>
public class DeckManager : IDeckManager
{
    public ObservableCollection<Deck> Decks { get; } = new();

    public bool IsDirty { get; private set; }

    public event EventHandler? Changed;

    // ---------------------------------------------------------------- колоды

    public Deck AddDeck(string name)
    {
        name = name.Trim();
        if (name.Length == 0) throw new ArgumentException("Deck name must not be empty.");
        if (Find(name) is not null) throw new ArgumentException($"Deck '{name}' already exists.");

        var deck = new Deck { Name = name };
        Decks.Add(deck);
        MarkChanged();
        return deck;
    }

    public void RemoveDeck(Deck deck)
    {
        if (Decks.Remove(deck)) MarkChanged();
    }

    /// <summary>Найти колоду по названию (без учёта регистра).</summary>
    public Deck? Find(string name)
        => Decks.FirstOrDefault(d => string.Equals(d.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

    // ---------------------------------------------------------------- карточки

    public Card AddCard(Deck deck, string question, string answer, string? imagePath = null)
    {
        var card = new Card();
        Fill(card, question, answer, imagePath);
        deck.Cards.Add(card);
        MarkChanged();
        return card;
    }

    public void UpdateCard(Card card, string question, string answer, string? imagePath)
    {
        Fill(card, question, answer, imagePath);
        MarkChanged();
    }

    public void RemoveCard(Deck deck, Card card)
    {
        if (deck.Cards.Remove(card)) MarkChanged();
    }

    private static void Fill(Card card, string question, string answer, string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(question)) throw new ArgumentException("Question must not be empty.");
        if (string.IsNullOrWhiteSpace(answer)) throw new ArgumentException("Answer must not be empty.");

        card.Question = question.Trim();
        card.Answer = answer.Trim();
        card.ImagePath = string.IsNullOrWhiteSpace(imagePath) ? null : imagePath;
    }

    // ---------------------------------------------------------------- сохранение и загрузка

    public void MarkChanged()
    {
        IsDirty = true;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Save(string path)
    {
        var data = new AppData { Decks = Decks.ToList() };
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        File.WriteAllText(path, data.Serialize());
        IsDirty = false;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Load(string path)
    {
        var data = new AppData();
        data.Deserialize(File.ReadAllText(path)); // если файл повреждён — будет исключение, текущие данные не тронуты

        Decks.Clear();
        foreach (var deck in data.Decks) Decks.Add(deck);

        IsDirty = false;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
