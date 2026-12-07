namespace TypingTrainer.Core.Engine;

/// <summary>
/// Накопитель событий нажатий клавиш для одного отрезка печати (обычно — одна строка упражнения)
/// и базовые метрики по нему. Хранит полную историю событий с таймингами, а не только агрегаты —
/// это задел под Раздел V/v2 (модель пакетного письма: средняя длина/скорость пакета, среднее
/// время между пакетами), которая считается по той же истории без переделки движка.
/// </summary>
public sealed class TypingSession
{
    private readonly List<KeystrokeEvent> _events = [];

    public IReadOnlyList<KeystrokeEvent> Events => _events;

    public void Record(char expected, char typed, long timestampTicks) =>
        _events.Add(new KeystrokeEvent(expected, typed, timestampTicks));

    public int TotalKeystrokes => _events.Count;

    public int CorrectKeystrokes => _events.Count(e => e.IsCorrect);

    public int IncorrectKeystrokes => TotalKeystrokes - CorrectKeystrokes;

    public double ErrorRate => TotalKeystrokes == 0 ? 0 : (double)IncorrectKeystrokes / TotalKeystrokes;

    /// <summary>
    /// Скорость в ударах в минуту (уд/мин), посчитанная по фактически прошедшему времени между
    /// первым и последним нажатием в этой сессии. 0, если нажатий меньше двух.
    /// </summary>
    public double SpeedStrokesPerMinute
    {
        get
        {
            if (_events.Count < 2)
            {
                return 0;
            }

            var elapsed = TimeSpan.FromTicks(_events[^1].TimestampTicks - _events[0].TimestampTicks);
            return elapsed.TotalMinutes <= 0 ? 0 : TotalKeystrokes / elapsed.TotalMinutes;
        }
    }
}
