using System.Runtime.InteropServices;

namespace FlashCards.App;

internal static class Program
{
    private const string Usage = """
        FlashCards - flashcards application (GUI)

        Usage:
          FlashCards.App.exe [--file <path>] [--help]

        Options:
          --file <path>   load the given JSON file at startup (it is created on first save if it does not exist)
          --help          show this text and exit

        Hotkeys: F1 help, Ctrl+S save, Ctrl+O open, Ctrl+N new deck, F5 view, F6 training, Esc leave training.
        """;

    // Приложение оконное, поэтому для вывода справки подключаемся к консоли, из которой оно запущено.
    [DllImport("kernel32.dll")]
    private static extern bool AttachConsole(int processId);

    /// <summary>
    /// Параметры командной строки:
    ///   --file путь   загрузить указанный файл и запустить окно
    ///   --help        вывести справку в консоль и выйти
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Any(a => a is "--help" or "-h" or "/?"))
        {
            AttachConsole(-1);
            Console.WriteLine(Usage);
            return;
        }

        string? file = null;
        var index = Array.FindIndex(args, a => a.Equals("--file", StringComparison.OrdinalIgnoreCase));
        if (index >= 0 && index + 1 < args.Length) file = args[index + 1];

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(file));
    }
}
