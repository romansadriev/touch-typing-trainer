namespace TypingTrainer.Core.Layouts;

/// <summary>
/// Физический ряд клавиатуры (независимо от раскладки/языка).
/// </summary>
public enum KeyRow
{
    /// <summary>Цифровой ряд (Раздел IV, Урок 9 книги).</summary>
    Digits,

    /// <summary>Верхний буквенный ряд (ЙЦУКЕНГШЩЗХЪ на русской раскладке).</summary>
    Upper,

    /// <summary>Средний ряд = основная позиция пальцев (ФЫВАПРОЛДЖЭ).</summary>
    Home,

    /// <summary>Нижний буквенный ряд (ЯЧСМИТЬБЮ на русской раскладке).</summary>
    Lower,
}
