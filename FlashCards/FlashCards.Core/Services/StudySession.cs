namespace FlashCards.Core;

/// <summary>Режим изучения колоды.</summary>
public enum StudyMode
{
    /// <summary>Просмотр: листаем карточки вперёд и назад, статистика не ведётся.</summary>
    View,

    /// <summary>Тренировка: карточки в случайном порядке, на каждую отвечаем «верно» или «неверно».</summary>
    Training
}

/// <summary>Один проход по колоде. Логика не зависит от окна, поэтому её можно проверить тестами.</summary>
public class StudySession
{
    private readonly Deck _deck;
    private readonly List<Card> _cards;

    public StudySession(Deck deck, StudyMode mode, Random? random = null)
    {
        _deck = deck;
        Mode = mode;
        _cards = deck.Cards.ToList();
        if (mode == StudyMode.Training)
        {
            var rnd = random ?? Random.Shared;
            _cards = _cards.OrderBy(_ => rnd.Next()).ToList();
        }
    }

    public StudyMode Mode { get; }

    public int Count => _cards.Count;

    /// <summary>Номер текущей карточки, начиная с нуля.</summary>
    public int Index { get; private set; }

    /// <summary>Статистика только этого прохода.</summary>
    public Statistics Result { get; } = new();

    public bool IsFinished => Index >= _cards.Count;

    public Card? Current => IsFinished ? null : _cards[Index];

    /// <summary>Перейти к следующей карточке (режим просмотра). На последней карточке остаёмся на месте.</summary>
    public bool MoveNext()
    {
        if (Index + 1 >= _cards.Count) return false;
        Index++;
        return true;
    }

    public bool MovePrevious()
    {
        if (Index == 0) return false;
        Index--;
        return true;
    }

    /// <summary>Записать ответ (режим тренировки) и перейти к следующей карточке.</summary>
    public void Answer(bool isCorrect)
    {
        if (Mode != StudyMode.Training) throw new InvalidOperationException("Answers are recorded only in training mode.");
        if (IsFinished) throw new InvalidOperationException("The session is already finished.");

        Result.Record(isCorrect);
        _deck.Statistics.Record(isCorrect);
        Index++;
    }
}
