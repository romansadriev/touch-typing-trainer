using TypingTrainer.Core.Content;

namespace TypingTrainer.Content.En;

/// <summary>
/// Аналог Таблицы 1 книги для английской раскладки: по одной корректирующей криптограмме на
/// каждую пару клавиш из <see cref="EnglishKeyboardLayout"/>, сгенерированной по тому же правилу
/// (группы по 5 знаков, не более двух одинаковых подряд), что и для русской раскладки —
/// см. <see cref="Content.Ru.RussianErrorTable"/>.
/// </summary>
public static class EnglishErrorTable
{
    public static ErrorTable Create()
    {
        var layout = EnglishKeyboardLayout.Create();
        var entries = new List<ErrorTableEntry>();

        var seed = 1001;
        foreach (var pair in layout.KeyPairsInLearningOrder)
        {
            var line = CryptogramGenerator.GeneratePairLine(pair.First.Character, pair.Second.Character, seed);
            entries.Add(new ErrorTableEntry(pair.First.Character, pair.Second.Character, line));
            seed++;
        }

        return new ErrorTable(entries);
    }
}
