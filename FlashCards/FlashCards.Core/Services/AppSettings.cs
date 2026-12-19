using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlashCards.Core;

public enum AppTheme { Light, Dark }

/// <summary>Пользовательские настройки приложения.</summary>
public class AppSettings
{
    public AppTheme Theme { get; set; } = AppTheme.Light;

    /// <summary>Файл с данными, который открывался последним.</summary>
    public string? LastFile { get; set; }
}

/// <summary>Хранение настроек в JSON: %AppData%\FlashCards\settings.json.</summary>
public class SettingsService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public SettingsService(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(AppFolder, "settings.json");
    }

    /// <summary>Папка приложения в профиле пользователя.</summary>
    public static string AppFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlashCards");

    /// <summary>Файл данных по умолчанию.</summary>
    public static string DefaultDataFile => Path.Combine(AppFolder, "data.json");

    public string FilePath { get; }

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), Options) ?? new AppSettings();
        }
        catch
        {
            // повреждённый файл настроек не должен мешать запуску — берём значения по умолчанию
        }
        return new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, Options));
    }
}
