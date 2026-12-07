namespace TypingTrainer.Core.Training;

/// <summary>
/// Показатель табеля достижений (Приложение 1 книги) — то, что замеряется и тренируется на этапе
/// развития пакетного письма. Порядок — как строки табеля в книге.
/// </summary>
public enum TrainingIndicator
{
    /// <summary>Скорость письма связного текста (в табеле — отдельные строки для замеров 1, 3 и 5 минут, см. TrainingMeasurement.DurationSeconds).</summary>
    Text,

    /// <summary>Криптограмма гласных букв (упр. 11).</summary>
    VowelCryptogram,

    /// <summary>Криптограмма основной позиции (упр. 19).</summary>
    HomeRowCryptogram,

    /// <summary>Криптограмма всей клавиатуры (упр. 23).</summary>
    FullKeyboardCryptogram,

    /// <summary>Криптограмма двух соседних клавиш под указательным и средним пальцами правой руки: О-Л в русской раскладке (упр. 22), J-K в английской.</summary>
    AnchorPairCryptogram,

    /// <summary>Слоги типа 10: согласная + гласная (упр. 12).</summary>
    Syllables10,

    /// <summary>Слоги типа 01: гласная + согласная (упр. 13).</summary>
    Syllables01,

    /// <summary>Слоги типа 101 (упр. 15).</summary>
    Syllables101,

    /// <summary>Слоги типа 110 (упр. 17).</summary>
    Syllables110,

    /// <summary>Слоги типа 1101: две согласные + гласная + согласная (упр. 26).</summary>
    Syllables1101,

    /// <summary>Слоги типа 1011: согласная + гласная + две согласные (упр. 24).</summary>
    Syllables1011,

    /// <summary>Частые двухбуквенные окончания слов (упр. 25).</summary>
    Endings2,

    /// <summary>Частые трёхбуквенные окончания слов (упр. 27).</summary>
    Endings3,
}
