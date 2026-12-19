using System.Globalization;
using FlashCards.Core;

namespace FlashCards.CLI;

/// <summary>
/// Консольный клиент. Весь вывод — только на английском (консоль не поддерживает русский).
/// Вся логика живёт в библиотеке FlashCards.Core, здесь только разбор аргументов и печать.
/// </summary>
internal static class Program
{
    private const string Usage = """
        FlashCards - flashcards stored in a JSON file

        Usage:
          FlashCards.CLI <command> [arguments]

        Commands:
          demo <file>
              Create a file with sample decks and cards.
          list <file>
              Print decks with the number of cards and training statistics.
          show <file> <deck>
              Print all cards of one deck.
          add <file> <deck> <question> <answer> [--image <path>]
              Add a card to a deck (the deck is created if it does not exist).
          help
              Show this text.

        Examples:
          FlashCards.CLI demo data.json
          FlashCards.CLI list data.json
          FlashCards.CLI show data.json English
          FlashCards.CLI add data.json English "cat" "кошка"
        """;

    private static int Main(string[] args)
    {
        // Сообщения системных исключений тоже должны быть на английском.
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

        if (args.Length == 0)
        {
            Console.WriteLine(Usage);
            return 2;
        }

        if (args[0] is "help" or "--help" or "-h" or "/?")
        {
            Console.WriteLine(Usage);
            return 0;
        }

        try
        {
            var rest = args.Skip(1).ToList();
            switch (args[0].ToLowerInvariant())
            {
                case "demo": return DemoCommand(rest);
                case "list": return ListCommand(rest);
                case "show": return ShowCommand(rest);
                case "add": return AddCommand(rest);
                default:
                    Console.Error.WriteLine($"Unknown command: {args[0]}");
                    Console.Error.WriteLine("Run 'FlashCards.CLI help' for usage.");
                    return 2;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
            return 1;
        }
    }

    // ------------------------------------------------------------------ commands

    private static int DemoCommand(List<string> a)
    {
        var path = Arg(a, 0, "file");
        var manager = new DeckManager();
        SampleData.Fill(manager);
        manager.Save(path);
        Console.WriteLine($"Created: {Path.GetFullPath(path)} ({manager.Decks.Count} decks)");
        return 0;
    }

    private static int ListCommand(List<string> a)
    {
        var manager = Open(Arg(a, 0, "file"));
        Console.WriteLine($"{"Deck",-24} {"Cards",6} {"Correct",8} {"Wrong",6} {"Percent",8}");
        foreach (var d in manager.Decks)
            Console.WriteLine($"{d.Name,-24} {d.Cards.Count,6} {d.Statistics.Correct,8} {d.Statistics.Wrong,6} {d.Statistics.Percent.ToString("F1", CultureInfo.InvariantCulture),8}");
        Console.WriteLine($"Total: {manager.Decks.Count} deck(s)");
        return 0;
    }

    private static int ShowCommand(List<string> a)
    {
        var manager = Open(Arg(a, 0, "file"));
        var name = Arg(a, 1, "deck");
        var deck = manager.Find(name) ?? throw new ArgumentException($"Deck '{name}' not found.");

        Console.WriteLine($"Deck: {deck.Name}");
        var n = 1;
        foreach (var c in deck.Cards)
            Console.WriteLine($"{n++,3}. {c.Question}  ->  {c.Answer}{(c.HasImage ? "  [image: " + c.ImagePath + "]" : "")}");
        Console.WriteLine($"Total: {deck.Cards.Count} card(s)");
        return 0;
    }

    private static int AddCommand(List<string> a)
    {
        // необязательный параметр --image <путь>
        string? image = null;
        var imageIndex = a.FindIndex(x => x.Equals("--image", StringComparison.OrdinalIgnoreCase));
        if (imageIndex >= 0)
        {
            image = imageIndex + 1 < a.Count ? a[imageIndex + 1] : throw new ArgumentException("Option --image requires a path.");
            a.RemoveRange(imageIndex, 2);
        }

        var path = Arg(a, 0, "file");
        var deckName = Arg(a, 1, "deck");
        var question = Arg(a, 2, "question");
        var answer = Arg(a, 3, "answer");

        var manager = File.Exists(path) ? Open(path) : new DeckManager();
        var deck = manager.Find(deckName) ?? manager.AddDeck(deckName);
        manager.AddCard(deck, question, answer, image);
        manager.Save(path);

        Console.WriteLine($"Card added to '{deck.Name}'. Cards in deck: {deck.Cards.Count}");
        return 0;
    }

    // ------------------------------------------------------------------ helpers

    private static string Arg(List<string> args, int index, string description)
        => index < args.Count ? args[index] : throw new ArgumentException($"Missing argument: {description}.");

    private static DeckManager Open(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException($"File not found: {path}");
        var manager = new DeckManager();
        manager.Load(path);
        return manager;
    }
}
