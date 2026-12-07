using TypingTrainer.Core.Content;

namespace TypingTrainer.Content.Ru;

/// <summary>
/// Аналог Таблицы 1 книги (стр. 23): для каждой из 16 пар клавиш, изучаемых на Разделе IV, —
/// корректирующая криптограмма именно на эту пару. Сами пары взяты дословно из книги
/// (см. <see cref="RussianKeyboardLayout"/>); тексты криптограмм генерируются
/// (<see cref="CryptogramGenerator"/>) с фиксированным seed по правилам книги (группы по 5 знаков,
/// не более двух одинаковых подряд) — так надёжнее, чем распознавать сильно "зашумлённый" OCR
/// оригинальной таблицы посимвольно.
/// </summary>
public static class RussianErrorTable
{
    public static ErrorTable Create()
    {
        var layout = RussianKeyboardLayout.Create();
        var entries = new List<ErrorTableEntry>();

        var seed = 1;
        foreach (var pair in layout.KeyPairsInLearningOrder)
        {
            var line = CryptogramGenerator.GeneratePairLine(pair.First.Character, pair.Second.Character, seed);
            entries.Add(new ErrorTableEntry(pair.First.Character, pair.Second.Character, line));
            seed++;
        }

        return new ErrorTable(entries);
    }
}
