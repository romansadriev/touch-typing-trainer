namespace TypingTrainer.Core.Content;

public enum ExerciseKind
{
    /// <summary>Псевдослучайная последовательность знаков без смысла — против подглядывания/угадывания.</summary>
    Cryptogram,

    /// <summary>Отработка слов, составленных из уже пройденных букв/слогов.</summary>
    WordDrill,

    /// <summary>Отработка фраз возрастающей длины.</summary>
    PhraseDrill,

    /// <summary>Печать связного текста (используется для замеров скорости).</summary>
    TextTyping,
}
