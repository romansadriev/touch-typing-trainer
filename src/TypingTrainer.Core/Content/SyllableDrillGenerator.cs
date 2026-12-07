namespace TypingTrainer.Core.Content;

/// <summary>
/// Генератор слоговых тренировок (Раздел V книги, Упр. 12-17): например для согласной "р" и
/// гласных [а,о,и,е] тип "10" даёт единицу "раропире", которая печатается многократно подряд
/// ("рарорире рарорире рарорире..."). Используется в Уроках 11-15 (Тема 3, формирование
/// пакетного письма): слоговые строки генерируются по правилу книги, а не переписываются из скана,
/// где OCR местами искажает буквы внутри одинаковых единиц ("лаяолиле", "иажожиже").
/// </summary>
public static class SyllableDrillGenerator
{
    /// <summary>
    /// Строит одну "единицу" двухбуквенного слога для заданной согласной по всем гласным:
    /// тип 10 (согласная-гласная) даёт "ра"+"ро"+"ри"+... ; тип 01 (гласная-согласная) — "ар"+"ор"+"ир"+...
    /// </summary>
    public static string BuildTwoLetterUnit(char consonant, SyllableType type, IReadOnlyList<char> vowels)
    {
        ValidateTwoLetterType(type);
        if (vowels.Count == 0)
        {
            throw new ArgumentException("Нужна хотя бы одна гласная.", nameof(vowels));
        }

        return string.Concat(vowels.Select(vowel => type == SyllableType.TwoLetter10
            ? $"{consonant}{vowel}"
            : $"{vowel}{consonant}"));
    }

    /// <summary>Строка упражнения: единица, повторённая <paramref name="repeatCount"/> раз через пробел.</summary>
    public static string GenerateDrillLine(char consonant, SyllableType type, IReadOnlyList<char> vowels, int repeatCount = 7)
    {
        if (repeatCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(repeatCount), "Число повторов должно быть положительным.");
        }

        var unit = BuildTwoLetterUnit(consonant, type, vowels);
        return string.Join(' ', Enumerable.Repeat(unit, repeatCount));
    }

    /// <summary>
    /// Единица трёхбуквенного слога по всем гласным: тип 101 для "рв" даёт "рав"+"ров"+"рив"+...
    /// (Упр. 15), тип 110 для "пр" — "пра"+"про"+"при"+... (Упр. 17).
    /// </summary>
    public static string BuildThreeLetterUnit(string consonants, SyllableType type, IReadOnlyList<char> vowels)
    {
        if (type is not (SyllableType.ThreeLetter101 or SyllableType.ThreeLetter110))
        {
            throw new ArgumentException(
                $"{nameof(BuildThreeLetterUnit)} поддерживает только трёхбуквенные типы слогов (ThreeLetter101/ThreeLetter110).",
                nameof(type));
        }

        if (consonants.Length != 2)
        {
            throw new ArgumentException("Для трёхбуквенного слога нужны ровно две согласные.", nameof(consonants));
        }

        if (vowels.Count == 0)
        {
            throw new ArgumentException("Нужна хотя бы одна гласная.", nameof(vowels));
        }

        return string.Concat(vowels.Select(vowel => type == SyllableType.ThreeLetter101
            ? $"{consonants[0]}{vowel}{consonants[1]}"
            : $"{consonants}{vowel}"));
    }

    /// <summary>Строка упражнения из трёхбуквенных слогов (в книге по 5 единиц в строке).</summary>
    public static string GenerateThreeLetterDrillLine(string consonants, SyllableType type, IReadOnlyList<char> vowels, int repeatCount = 5)
    {
        if (repeatCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(repeatCount), "Число повторов должно быть положительным.");
        }

        var unit = BuildThreeLetterUnit(consonants, type, vowels);
        return string.Join(' ', Enumerable.Repeat(unit, repeatCount));
    }

    /// <summary>
    /// Строка одних гласных ("аоиеаоие аоиеаоие..."), с которой в книге начинаются упр. 12, 13
    /// и 17: сначала пальцы проходят гласные, потом те же гласные в слогах.
    /// </summary>
    public static string GenerateVowelLine(IReadOnlyList<char> vowels, int vowelRepeats, int unitRepeats)
    {
        var unit = string.Concat(Enumerable.Repeat(string.Concat(vowels), vowelRepeats));
        return string.Join(' ', Enumerable.Repeat(unit, unitRepeats));
    }

    /// <summary>Строки двухбуквенных слогов для каждой согласной по порядку, по <paramref name="linesPerConsonant"/> строки на согласную.</summary>
    public static IReadOnlyList<string> GenerateDrillLines(IEnumerable<char> consonants, SyllableType type, IReadOnlyList<char> vowels, int linesPerConsonant = 2) =>
        consonants.SelectMany(c => Enumerable.Repeat(GenerateDrillLine(c, type, vowels), linesPerConsonant)).ToList();

    /// <summary>То же для трёхбуквенных слогов (<see cref="GenerateThreeLetterDrillLine"/>).</summary>
    public static IReadOnlyList<string> GenerateThreeLetterDrillLines(IEnumerable<string> consonants, SyllableType type, IReadOnlyList<char> vowels, int linesPerConsonant = 2) =>
        consonants.SelectMany(c => Enumerable.Repeat(GenerateThreeLetterDrillLine(c, type, vowels), linesPerConsonant)).ToList();

    /// <summary>
    /// Единица четырёхбуквенного слога по всем гласным: тип 1101 для "трк" даёт "трак"+"трок"+...
    /// (упр. 26), тип 1011 для "прл" — "парл"+"порл"+... (упр. 24).
    /// </summary>
    public static string BuildFourLetterUnit(string consonants, SyllableType type, IReadOnlyList<char> vowels)
    {
        if (type is not (SyllableType.FourLetter1101 or SyllableType.FourLetter1011))
        {
            throw new ArgumentException(
                $"{nameof(BuildFourLetterUnit)} поддерживает только четырёхбуквенные типы слогов (FourLetter1101/FourLetter1011).",
                nameof(type));
        }

        if (consonants.Length != 3)
        {
            throw new ArgumentException("Для четырёхбуквенного слога нужны ровно три согласные.", nameof(consonants));
        }

        if (vowels.Count == 0)
        {
            throw new ArgumentException("Нужна хотя бы одна гласная.", nameof(vowels));
        }

        return string.Concat(vowels.Select(vowel => type == SyllableType.FourLetter1101
            ? $"{consonants[..2]}{vowel}{consonants[2]}"
            : $"{consonants[0]}{vowel}{consonants[1..]}"));
    }

    /// <summary>Строки четырёхбуквенных слогов (в книге по 3 единицы в строке) для каждого набора согласных по порядку.</summary>
    public static IReadOnlyList<string> GenerateFourLetterDrillLines(IEnumerable<string> consonants, SyllableType type, IReadOnlyList<char> vowels, int linesPerConsonant = 2, int repeatCount = 3) =>
        consonants
            .SelectMany(c => Enumerable.Repeat(string.Join(' ', Enumerable.Repeat(BuildFourLetterUnit(c, type, vowels), repeatCount)), linesPerConsonant))
            .ToList();

    /// <summary>
    /// Группа строк упражнений на окончания (упр. 25 и 27): сначала строка из "опорных" букв,
    /// дополненных до длины единицы ("тлсн" → "тлснтлсн"), затем строки самих окончаний
    /// ("тьльсьнь тьльсьнь ..."). Опорная строка — те же движения без гласных-связок, как в книге.
    /// </summary>
    public static IReadOnlyList<string> GenerateEndingsLines(string letters, string endingsUnit, int unitsPerLine, int endingsLineCount)
    {
        if (letters.Length == 0 || endingsUnit.Length % letters.Length != 0)
        {
            throw new ArgumentException("Длина единицы окончаний должна быть кратна числу опорных букв.", nameof(endingsUnit));
        }

        var lettersUnit = string.Concat(Enumerable.Repeat(letters, endingsUnit.Length / letters.Length));
        return
        [
            string.Join(' ', Enumerable.Repeat(lettersUnit, unitsPerLine)),
            .. Enumerable.Repeat(string.Join(' ', Enumerable.Repeat(endingsUnit, unitsPerLine)), endingsLineCount),
        ];
    }

    private static void ValidateTwoLetterType(SyllableType type)
    {
        if (type is not (SyllableType.TwoLetter10 or SyllableType.TwoLetter01))
        {
            throw new ArgumentException(
                $"{nameof(BuildTwoLetterUnit)} поддерживает только двухбуквенные типы слогов (TwoLetter10/TwoLetter01).",
                nameof(type));
        }
    }
}
