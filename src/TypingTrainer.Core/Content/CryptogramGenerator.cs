using System.Text;

namespace TypingTrainer.Core.Content;

/// <summary>
/// Генератор криптограмм (псевдослучайных последовательностей знаков без смысла), как в
/// упражнениях книги: группы по 5 знаков, без трёх одинаковых подряд, детерминированно по seed
/// (чтобы упражнения были воспроизводимы и тестируемы). Полноценный генератор слогов/пакетов
/// добавляется в M3 — здесь только базовый механизм, нужный уже для Таблицы 1 (ErrorTable) в M1.
/// </summary>
public static class CryptogramGenerator
{
    public static string GeneratePairLine(char first, char second, int seed, int groupLength = 5, int groupCount = 10)
    {
        if (first == second)
        {
            throw new ArgumentException("Пара для криптограммы должна состоять из двух разных знаков.");
        }

        var random = new Random(seed);
        var totalChars = groupLength * groupCount;
        var chars = new char[totalChars];

        char prev1 = '\0';
        char prev2 = '\0';
        for (var i = 0; i < totalChars; i++)
        {
            var next = random.Next(2) == 0 ? first : second;
            if (prev1 == next && prev2 == next)
            {
                // не даём знаку повториться три раза подряд — как в примерах книги.
                next = next == first ? second : first;
            }

            chars[i] = next;
            prev2 = prev1;
            prev1 = next;
        }

        var sb = new StringBuilder(totalChars + groupCount);
        for (var i = 0; i < chars.Length; i++)
        {
            if (i > 0 && i % groupLength == 0)
            {
                sb.Append(' ');
            }

            sb.Append(chars[i]);
        }

        return sb.ToString();
    }

    /// <summary>
    /// Криптограмма на группу букв сразу (Упр. 11 — гласные, Упр. 19 — вся основная позиция):
    /// в каждой группе знаки не повторяются, как в примерах книги ("оуиюа еыяую яеоыу...").
    /// </summary>
    public static string GenerateMixedLine(IReadOnlyList<char> alphabet, int seed, int groupLength = 5, int groupCount = 10)
    {
        if (alphabet.Distinct().Count() != alphabet.Count)
        {
            throw new ArgumentException("Знаки криптограммы не должны повторяться.", nameof(alphabet));
        }

        if (alphabet.Count < groupLength)
        {
            throw new ArgumentException("Знаков должно хватать на группу без повторов.", nameof(alphabet));
        }

        var random = new Random(seed);
        var groups = new string[groupCount];
        for (var i = 0; i < groupCount; i++)
        {
            groups[i] = new string(alphabet.OrderBy(_ => random.Next()).Take(groupLength).ToArray());
        }

        return string.Join(' ', groups);
    }

    /// <summary>Несколько строк <see cref="GenerateMixedLine"/> подряд, seed каждой строки — firstSeed, firstSeed + 1, ...</summary>
    public static IReadOnlyList<string> GenerateMixedLines(IReadOnlyList<char> alphabet, int lineCount, int firstSeed) =>
        Enumerable.Range(firstSeed, lineCount).Select(seed => GenerateMixedLine(alphabet, seed)).ToList();
}
