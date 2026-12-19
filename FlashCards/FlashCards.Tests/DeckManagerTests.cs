using FlashCards.Core;
using Xunit;

namespace FlashCards.Tests;

public sealed class DeckManagerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "flashcards_tests_" + Guid.NewGuid().ToString("N"));

    public DeckManagerTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { /* не критично */ }
    }

    [Fact]
    public void Add_and_remove_deck()
    {
        var manager = new DeckManager();
        var deck = manager.AddDeck("English");

        Assert.Single(manager.Decks);
        Assert.True(manager.IsDirty);

        manager.RemoveDeck(deck);
        Assert.Empty(manager.Decks);
    }

    [Fact]
    public void Deck_name_must_be_unique_and_not_empty()
    {
        var manager = new DeckManager();
        manager.AddDeck("English");

        Assert.Throws<ArgumentException>(() => manager.AddDeck("english"));
        Assert.Throws<ArgumentException>(() => manager.AddDeck("   "));
    }

    [Fact]
    public void Add_edit_and_remove_card()
    {
        var manager = new DeckManager();
        var deck = manager.AddDeck("English");

        var card = manager.AddCard(deck, " apple ", "яблоко");
        Assert.Equal("apple", card.Question);          // пробелы по краям обрезаются
        Assert.False(card.HasImage);

        manager.UpdateCard(card, "pear", "груша", "pear.png");
        Assert.Equal("pear", card.Question);
        Assert.True(card.HasImage);

        manager.RemoveCard(deck, card);
        Assert.Empty(deck.Cards);
    }

    [Fact]
    public void Card_requires_question_and_answer()
    {
        var manager = new DeckManager();
        var deck = manager.AddDeck("English");

        Assert.Throws<ArgumentException>(() => manager.AddCard(deck, "", "x"));
        Assert.Throws<ArgumentException>(() => manager.AddCard(deck, "x", " "));
        Assert.Empty(deck.Cards);
    }

    [Fact]
    public void Save_and_load_keep_decks_cards_images_and_statistics()
    {
        var manager = new DeckManager();
        var deck = manager.AddDeck("English");
        manager.AddCard(deck, "apple", "яблоко", "apple.png");
        manager.AddCard(deck, "cat", "кошка");
        deck.Statistics.Record(true);
        deck.Statistics.Record(false);

        var path = Path.Combine(_dir, "data.json");
        manager.Save(path);
        Assert.False(manager.IsDirty);

        var loaded = new DeckManager();
        loaded.Load(path);

        var d = Assert.Single(loaded.Decks);
        Assert.Equal("English", d.Name);
        Assert.Equal(2, d.Cards.Count);
        Assert.Equal("яблоко", d.Cards[0].Answer);
        Assert.Equal("apple.png", d.Cards[0].ImagePath);
        Assert.Null(d.Cards[1].ImagePath);
        Assert.Equal(1, d.Statistics.Correct);
        Assert.Equal(1, d.Statistics.Wrong);
        Assert.False(loaded.IsDirty);
    }

    [Fact]
    public void Broken_file_does_not_destroy_current_data()
    {
        var manager = new DeckManager();
        manager.AddDeck("English");

        var path = Path.Combine(_dir, "broken.json");
        File.WriteAllText(path, "{ this is not json");

        Assert.ThrowsAny<Exception>(() => manager.Load(path));
        Assert.Single(manager.Decks);
    }

    [Fact]
    public void Settings_are_saved_and_loaded()
    {
        var service = new SettingsService(Path.Combine(_dir, "settings.json"));
        service.Save(new AppSettings { Theme = AppTheme.Dark, LastFile = "x.json" });

        var loaded = service.Load();
        Assert.Equal(AppTheme.Dark, loaded.Theme);
        Assert.Equal("x.json", loaded.LastFile);

        File.WriteAllText(service.FilePath, "garbage");
        Assert.Equal(AppTheme.Light, service.Load().Theme);   // битый файл — значения по умолчанию
    }
}
