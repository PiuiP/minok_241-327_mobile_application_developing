namespace FlashCards.App;

/// <summary>Окно справки (F1). Разметка — в HelpForm.Designer.cs.</summary>
public partial class HelpForm : Form
{
    public HelpForm()
    {
        InitializeComponent();
        tbHelp.Text = HelpText.Full.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        ThemeHelper.Apply(this);
    }

    private void HelpForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Escape or Keys.F1) Close();
    }

    private void HelpForm_Shown(object? sender, EventArgs e) => tbHelp.Select(0, 0);
}
