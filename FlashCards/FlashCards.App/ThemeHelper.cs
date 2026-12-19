namespace FlashCards.App;

/// <summary>Светлая и тёмная тема: рекурсивно перекрашивает все элементы формы.</summary>
internal static class ThemeHelper
{
    /// <summary>Текущая тема (общая для всех окон программы).</summary>
    public static bool Dark { get; set; }

    public static void Apply(Control root)
    {
        var back = Dark ? Color.FromArgb(32, 34, 38) : SystemColors.Control;
        var fore = Dark ? Color.Gainsboro : SystemColors.ControlText;
        var field = Dark ? Color.FromArgb(45, 48, 54) : SystemColors.Window;
        Recolor(root, back, fore, field);
    }

    private static void Recolor(Control c, Color back, Color fore, Color field)
    {
        // у надписи с ответом свой цвет — его не трогаем
        var keepFore = c.Name == "lblAnswer";

        c.BackColor = c is TextBox or ListBox or ListView ? field : back;
        if (!keepFore) c.ForeColor = fore;

        if (c is Button button)
        {
            button.FlatStyle = Dark ? FlatStyle.Flat : FlatStyle.Standard;
            button.UseVisualStyleBackColor = !Dark;
        }
        if (c is ToolStrip strip)
            foreach (ToolStripItem item in strip.Items) RecolorItem(item, back, fore);

        foreach (Control child in c.Controls) Recolor(child, back, fore, field);
    }

    private static void RecolorItem(ToolStripItem item, Color back, Color fore)
    {
        item.BackColor = back;
        item.ForeColor = fore;
        if (item is ToolStripDropDownItem dropDown)
            foreach (ToolStripItem sub in dropDown.DropDownItems) RecolorItem(sub, back, fore);
    }
}
