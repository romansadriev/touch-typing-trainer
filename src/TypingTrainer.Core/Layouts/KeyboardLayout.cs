namespace TypingTrainer.Core.Layouts;

/// <summary>
/// Раскладка клавиатуры, описанная в терминах методики: не просто "какой символ на какой
/// клавише", а порядок пар клавиш, в котором их положено осваивать (см. <see cref="LearningStage"/>).
/// Раскладка языко-независима — конкретные данные для русской раскладки лежат в
/// TypingTrainer.Content.Ru, для английской — в будущем аналогичном проекте.
/// </summary>
public sealed class KeyboardLayout
{
    private readonly Dictionary<char, KeySpec> _byChar;

    public KeyboardLayout(string id, string displayName, IReadOnlyList<KeyPair> keyPairsInLearningOrder)
    {
        if (keyPairsInLearningOrder.Count == 0)
        {
            throw new ArgumentException("Раскладка должна содержать хотя бы одну пару клавиш.", nameof(keyPairsInLearningOrder));
        }

        Id = id;
        DisplayName = displayName;
        KeyPairsInLearningOrder = keyPairsInLearningOrder;

        _byChar = new Dictionary<char, KeySpec>();
        foreach (var pair in keyPairsInLearningOrder)
        {
            foreach (var key in pair.Keys)
            {
                if (!_byChar.TryAdd(key.Character, key))
                {
                    throw new ArgumentException(
                        $"Символ '{key.Character}' встречается в раскладке '{id}' более одного раза.",
                        nameof(keyPairsInLearningOrder));
                }
            }
        }
    }

    public string Id { get; }

    public string DisplayName { get; }

    /// <summary>Пары клавиш строго в порядке изучения по методике (равно порядку упражнений в книге).</summary>
    public IReadOnlyList<KeyPair> KeyPairsInLearningOrder { get; }

    public IReadOnlyCollection<KeySpec> AllKeys => _byChar.Values;

    public KeySpec? TryGetKey(char character) =>
        _byChar.TryGetValue(character, out var key) ? key : null;

    public IEnumerable<KeyPair> PairsForStage(LearningStage stage) =>
        KeyPairsInLearningOrder.Where(p => p.Stage == stage);

    /// <summary>
    /// Клавиши, которые учащийся уже должен знать к моменту, когда дана пара <paramref name="pair"/>
    /// включительно (все пары раскладки вплоть до неё в порядке изучения).
    /// Используется генератором контента (M3), чтобы не подсовывать в упражнение ещё не пройденные буквы.
    /// </summary>
    public IReadOnlyList<KeySpec> KeysLearnedUpTo(KeyPair pair)
    {
        var result = new List<KeySpec>();
        foreach (var p in KeyPairsInLearningOrder)
        {
            result.AddRange(p.Keys);
            if (p == pair)
            {
                break;
            }
        }

        return result;
    }
}
