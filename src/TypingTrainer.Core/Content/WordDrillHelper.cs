namespace TypingTrainer.Core.Content;

/// <summary>
/// Вспомогательные функции для словарных тренировок (Упр. 5, 6 и аналогичные): книга печатает
/// одно и то же слово подряд несколько раз в строке ("лето лето лето...") либо раскладывает
/// список слов по строкам фиксированной ширины ("лето рота мина сено... по 12 слов в строке").
/// Само расположение по строкам механическое — содержательная часть это подбор слов, который
/// остаётся за источником данных (напр. TypingTrainer.Content.Ru), а не за этим генератором.
/// </summary>
public static class WordDrillHelper
{
    /// <summary>Одна строка: слово, повторённое <paramref name="times"/> раз через пробел (как Упр. 5 книги).</summary>
    public static string RepeatWordLine(string word, int times)
    {
        if (times <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(times), "Число повторов должно быть положительным.");
        }

        return string.Join(' ', Enumerable.Repeat(word, times));
    }

    /// <summary>Разбивает список слов на строки по <paramref name="wordsPerLine"/> слов (как Упр. 6 книги).</summary>
    public static IReadOnlyList<string> ChunkIntoLines(IReadOnlyList<string> words, int wordsPerLine)
    {
        if (wordsPerLine <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(wordsPerLine), "Число слов в строке должно быть положительным.");
        }

        var lines = new List<string>();
        for (var i = 0; i < words.Count; i += wordsPerLine)
        {
            var chunk = words.Skip(i).Take(wordsPerLine);
            lines.Add(string.Join(' ', chunk));
        }

        return lines;
    }

    /// <summary>
    /// Разбивает связный текст на строки не длиннее <paramref name="maxLineLength"/> знаков по
    /// границам слов (слово длиннее строки остаётся целым на своей строке) — строки такой же ширины,
    /// как в остальных упражнениях.
    /// </summary>
    public static IReadOnlyList<string> WrapText(string text, int maxLineLength = 60)
    {
        if (maxLineLength <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLineLength), "Длина строки должна быть положительной.");
        }

        var lines = new List<string>();
        var current = new System.Text.StringBuilder();
        foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (current.Length > 0 && current.Length + 1 + word.Length > maxLineLength)
            {
                lines.Add(current.ToString());
                current.Clear();
            }

            if (current.Length > 0)
            {
                current.Append(' ');
            }

            current.Append(word);
        }

        if (current.Length > 0)
        {
            lines.Add(current.ToString());
        }

        return lines;
    }

    /// <summary>
    /// "Каждое слово по строке" (Урок 16 книги) для всех разных слов из <paramref name="lines"/>:
    /// слово повторяется так, чтобы строка была около <paramref name="targetWidth"/> знаков, но не
    /// реже <paramref name="minRepeats"/> раз. Ширина меньше книжной: словник таких упражнений —
    /// полторы сотни слов, и полными строками один этот пункт занимал бы больше двух часов.
    /// </summary>
    public static IReadOnlyList<string> EachWordOnItsOwnLine(IEnumerable<string> lines, int targetWidth = 30, int minRepeats = 3)
    {
        if (minRepeats <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minRepeats), "Число повторов должно быть положительным.");
        }

        return lines
            .SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Distinct()
            .Select(word => RepeatWordLine(word, Math.Max(minRepeats, targetWidth / (word.Length + 1))))
            .ToList();
    }

    /// <summary>
    /// Словник, разложенный по строкам несколько раз подряд: первый проход в исходном порядке,
    /// следующие — перемешанными (детерминированно по seed), как повторы слов в упр. 14 книги.
    /// Перемешивание не даёт выучить порядок слов наизусть и печатать по памяти, а не по тексту.
    /// </summary>
    public static IReadOnlyList<string> ShuffledRounds(IReadOnlyList<string> words, int wordsPerLine, int rounds, int seed)
    {
        if (rounds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rounds), "Число проходов должно быть положительным.");
        }

        var random = new Random(seed);
        var lines = new List<string>(ChunkIntoLines(words, wordsPerLine));
        for (var round = 1; round < rounds; round++)
        {
            lines.AddRange(ChunkIntoLines(words.OrderBy(_ => random.Next()).ToList(), wordsPerLine));
        }

        return lines;
    }
}
