using FlashCards.Core;

namespace FlashCards.App;

/// <summary>Окно просмотра и тренировки. Логика прохода по карточкам — в классе StudySession (Core).</summary>
public partial class TrainingForm : Form
{
    private readonly Deck _deck;
    private readonly StudySession _session;
    private bool _answerShown;

    public TrainingForm(Deck deck, StudyMode mode)
    {
        InitializeComponent();
        _deck = deck;
        _session = new StudySession(deck, mode);

        var training = mode == StudyMode.Training;
        Text = (training ? "Тренировка — " : "Просмотр — ") + deck.Name;

        // В режиме просмотра — кнопки «Назад/Далее», в режиме тренировки — «Верно/Неверно»
        btnPrev.Visible = btnNext.Visible = !training;
        btnCorrect.Visible = btnWrong.Visible = training;
        lblStats.Visible = training;

        ThemeHelper.Apply(this);
    }

    private void TrainingForm_Load(object? sender, EventArgs e) => ShowCard();

    private void ShowCard()
    {
        var card = _session.Current;
        if (card is null) return;

        _answerShown = false;
        lblProgress.Text = $"Карточка {_session.Index + 1} из {_session.Count}";
        lblQuestion.Text = card.Question;
        lblAnswer.Text = "";

        pbImage.Image?.Dispose();
        pbImage.Image = ImageHelper.Load(card.ImagePath);

        btnShow.Enabled = true;
        btnCorrect.Enabled = btnWrong.Enabled = false;
        btnPrev.Enabled = _session.Index > 0;
        btnNext.Enabled = _session.Index + 1 < _session.Count;
        UpdateStats();
    }

    private void UpdateStats()
        => lblStats.Text = $"Верно: {_session.Result.Correct}   Неверно: {_session.Result.Wrong}";

    private void btnShow_Click(object? sender, EventArgs e)
    {
        if (_session.Current is not { } card) return;

        _answerShown = true;
        lblAnswer.Text = card.Answer;
        btnShow.Enabled = false;
        btnCorrect.Enabled = btnWrong.Enabled = _answerShown;
    }

    private void btnPrev_Click(object? sender, EventArgs e)
    {
        if (_session.MovePrevious()) ShowCard();
    }

    private void btnNext_Click(object? sender, EventArgs e)
    {
        if (_session.MoveNext()) ShowCard();
    }

    private void btnCorrect_Click(object? sender, EventArgs e) => Answer(true);

    private void btnWrong_Click(object? sender, EventArgs e) => Answer(false);

    private void Answer(bool isCorrect)
    {
        _session.Answer(isCorrect);
        UpdateStats();

        if (_session.IsFinished)
        {
            var r = _session.Result;
            MessageBox.Show(this,
                $"Тренировка завершена.\nВерно: {r.Correct} из {r.Total} ({r.Percent}%).",
                _deck.Name, MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
            return;
        }
        ShowCard();
    }
}
