namespace FlashCards.Core;

/// <summary>Демонстрационные данные для показа программы.</summary>
public static class SampleData
{
    public static void Fill(IDeckManager manager)
    {
        var english = manager.AddDeck("English");
        manager.AddCard(english, "apple", "яблоко");
        manager.AddCard(english, "to run", "бежать");
        manager.AddCard(english, "library", "библиотека");
        manager.AddCard(english, "knowledge", "знание");

        var csharp = manager.AddDeck("C# basics");
        manager.AddCard(csharp, "Что такое интерфейс?", "Контракт: набор членов, которые обязан реализовать класс.");
        manager.AddCard(csharp, "Чем struct отличается от class?", "struct — значимый тип, class — ссылочный.");
        manager.AddCard(csharp, "Для чего нужно ключевое слово async?", "Позволяет писать асинхронный код с await.");
    }
}
