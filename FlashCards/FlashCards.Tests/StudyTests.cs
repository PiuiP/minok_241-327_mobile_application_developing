using FlashCards.Core;
using Xunit;

namespace FlashCards.Tests;

public class StudyTests
{
    private static Deck MakeDeck(int count)
    {
        var manager = new DeckManager();
        var deck = manager.AddDeck("Test");
        for (var i = 1; i <= count; i++) manager.AddCard(deck, $"q{i}", $"a{i}");
        return deck;
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 0, 100)]
    [InlineData(1, 1, 50)]
    [InlineData(1, 2, 33.3)]
    public void Statistics_percent(int correct, int wrong, double expected)
    {
        var s = new Statistics { Correct = correct, Wrong = wrong };

        Assert.Equal(correct + wrong, s.Total);
        Assert.Equal(expected, s.Percent, 1);
    }

    [Fact]
    public void View_mode_walks_forward_and_back_without_statistics()
    {
        var deck = MakeDeck(3);
        var session = new StudySession(deck, StudyMode.View);

        Assert.Equal("q1", session.Current!.Question);
        Assert.True(session.MoveNext());
        Assert.True(session.MoveNext());
        Assert.False(session.MoveNext());              // дальше последней карточки не идём
        Assert.Equal("q3", session.Current!.Question);
        Assert.True(session.MovePrevious());
        Assert.Equal(0, session.Result.Total);
        Assert.Throws<InvalidOperationException>(() => session.Answer(true));
    }

    [Fact]
    public void Training_counts_answers_and_updates_deck_statistics()
    {
        var deck = MakeDeck(3);
        var session = new StudySession(deck, StudyMode.Training, new Random(1));

        Assert.Equal(3, session.Count);
        session.Answer(true);
        session.Answer(false);
        session.Answer(true);

        Assert.True(session.IsFinished);
        Assert.Null(session.Current);
        Assert.Equal(2, session.Result.Correct);
        Assert.Equal(1, session.Result.Wrong);
        Assert.Equal(2, deck.Statistics.Correct);
        Assert.Throws<InvalidOperationException>(() => session.Answer(true));
    }

    [Fact]
    public void Training_shows_every_card_exactly_once()
    {
        var deck = MakeDeck(10);
        var session = new StudySession(deck, StudyMode.Training, new Random(7));

        var seen = new List<string>();
        while (!session.IsFinished)
        {
            seen.Add(session.Current!.Question);
            session.Answer(true);
        }

        Assert.Equal(10, seen.Distinct().Count());
    }
}
