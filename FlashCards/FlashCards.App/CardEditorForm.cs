using FlashCards.Core;

namespace FlashCards.App;

/// <summary>Окно создания и редактирования карточки. Разметка — в CardEditorForm.Designer.cs.</summary>
public partial class CardEditorForm : Form
{
    private string? _imagePath;

    public CardEditorForm(Card? card = null)
    {
        InitializeComponent();
        ThemeHelper.Apply(this);

        if (card is not null)
        {
            Text = "Изменить карточку";
            tbQuestion.Text = card.Question;
            tbAnswer.Text = card.Answer;
            _imagePath = card.ImagePath;
        }
        else
        {
            Text = "Новая карточка";
        }
        ShowImage();
    }

    public string QuestionText => tbQuestion.Text.Trim();

    public string AnswerText => tbAnswer.Text.Trim();

    public string? ImagePath => _imagePath;

    private void ShowImage()
    {
        pbImage.Image?.Dispose();
        pbImage.Image = ImageHelper.Load(_imagePath);
        lblImagePath.Text = string.IsNullOrEmpty(_imagePath) ? "нет" : _imagePath;
    }

    private void btnImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = ImageHelper.FileFilter };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        _imagePath = dialog.FileName;
        ShowImage();
    }

    private void btnClearImage_Click(object? sender, EventArgs e)
    {
        _imagePath = null;
        ShowImage();
    }

    private void btnOk_Click(object? sender, EventArgs e)
    {
        if (QuestionText.Length == 0 || AnswerText.Length == 0)
        {
            MessageBox.Show(this, "Заполните вопрос и ответ.", "Карточка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
