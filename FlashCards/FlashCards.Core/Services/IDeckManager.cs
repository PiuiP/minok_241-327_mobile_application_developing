using System.Collections.ObjectModel;

namespace FlashCards.Core;

/// <summary>Управление колодами и карточками, сохранение и загрузка состояния.</summary>
public interface IDeckManager
{
    ObservableCollection<Deck> Decks { get; }

    /// <summary>Есть ли изменения, не записанные в файл.</summary>
    bool IsDirty { get; }

    /// <summary>Срабатывает при любом изменении данных.</summary>
    event EventHandler? Changed;

    Deck AddDeck(string name);
    void RemoveDeck(Deck deck);

    Card AddCard(Deck deck, string question, string answer, string? imagePath = null);
    void UpdateCard(Card card, string question, string answer, string? imagePath);
    void RemoveCard(Deck deck, Card card);

    /// <summary>Отметить, что данные изменились (например, после тренировки обновилась статистика).</summary>
    void MarkChanged();

    void Save(string path);
    void Load(string path);
}
