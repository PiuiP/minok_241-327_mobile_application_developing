namespace FlashCards.App;

internal static class ImageHelper
{
    /// <summary>Загрузить картинку, не блокируя файл. Если файла нет или он повреждён — вернуть null.</summary>
    public static Image? Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using var source = Image.FromStream(stream);
            return new Bitmap(source);
        }
        catch
        {
            return null;
        }
    }

    public const string FileFilter = "Картинки|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы|*.*";
}
