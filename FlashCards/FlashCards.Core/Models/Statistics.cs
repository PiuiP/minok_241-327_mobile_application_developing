using System.Text.Json.Serialization;

namespace FlashCards.Core;

/// <summary>Счётчики ответов: сколько раз ответили верно и неверно.</summary>
public class Statistics
{
    public int Correct { get; set; }

    public int Wrong { get; set; }

    [JsonIgnore]
    public int Total => Correct + Wrong;

    /// <summary>Доля верных ответов в процентах (0, если ответов ещё не было).</summary>
    [JsonIgnore]
    public double Percent => Total == 0 ? 0 : Math.Round(100.0 * Correct / Total, 1);

    public void Record(bool isCorrect)
    {
        if (isCorrect) Correct++;
        else Wrong++;
    }
}
