namespace TypingTrainer.Core.Content;

/// <summary>
/// Таблица 1 из книги (стр. 23): вместо многократного перепечатывания слова целиком при опечатке
/// (что методика прямо признаёт малоэффективным, гл. III.2), учащемуся даётся криптограмма именно
/// на перепутанную пару клавиш. Реализуется движком урока (M2: LessonRunner) при обнаружении ошибки.
/// </summary>
public sealed class ErrorTable
{
    private readonly Dictionary<(char, char), string> _lookup;

    public ErrorTable(IEnumerable<ErrorTableEntry> entries)
    {
        _lookup = new Dictionary<(char, char), string>();
        foreach (var entry in entries)
        {
            var key = NormalizeKey(entry.First, entry.Second);
            if (!_lookup.TryAdd(key, entry.CorrectiveCryptogramLine))
            {
                throw new ArgumentException(
                    $"Пара '{entry.First}'-'{entry.Second}' уже есть в таблице ошибок.", nameof(entries));
            }
        }
    }

    /// <summary>
    /// Учащийся напечатал <paramref name="typed"/> вместо <paramref name="expected"/> — вернуть
    /// корректирующую криптограмму именно для этой пары клавиш, если она есть в таблице.
    /// </summary>
    public string? FindCorrective(char expected, char typed)
    {
        if (expected == typed)
        {
            return null;
        }

        return _lookup.TryGetValue(NormalizeKey(expected, typed), out var line) ? line : null;
    }

    private static (char, char) NormalizeKey(char a, char b) => a <= b ? (a, b) : (b, a);
}
