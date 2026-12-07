using CommunityToolkit.Mvvm.ComponentModel;

namespace TypingTrainer.App.Controls;

public enum CharStatus
{
    Untyped,
    Correct,

    /// <summary>Символ уже набран, но на этой позиции была ошибка — место, где учащийся споткнулся.</summary>
    Incorrect,

    /// <summary>Текущая позиция: ждём этот символ.</summary>
    Cursor,

    /// <summary>Текущая позиция после неверного нажатия: символ не принят, ждём правильную клавишу.</summary>
    CursorError,
}

/// <summary>
/// Один символ текущей строки упражнения для подсветки в UI урока. ObservableObject, а не
/// неизменяемая запись: на каждое нажатие меняется статус лишь одного-двух символов, и менять
/// его на месте дешевле, чем пересобирать всю коллекцию строки заново (см. LessonViewModel).
/// </summary>
public sealed partial class CharDisplayItem : ObservableObject
{
    public required char Character { get; init; }

    [ObservableProperty]
    private CharStatus status;

    /// <summary>
    /// Группирует символы строки по словам (пробел остаётся в конце своего слова), чтобы строка
    /// переносилась между словами, а не посреди слова: посимвольный перенос разрывал слово или
    /// слоговую единицу ("равровриврев") на две строки экрана — а в слоговых уроках слог как раз
    /// и должен читаться и печататься целым пакетом.
    /// </summary>
    public static List<IReadOnlyList<CharDisplayItem>> GroupIntoWords(IEnumerable<CharDisplayItem> chars)
    {
        var words = new List<IReadOnlyList<CharDisplayItem>>();
        var current = new List<CharDisplayItem>();
        foreach (var item in chars)
        {
            if (item.Character != ' ' && current.Count > 0 && current[^1].Character == ' ')
            {
                words.Add(current);
                current = [];
            }

            current.Add(item);
        }

        if (current.Count > 0)
        {
            words.Add(current);
        }

        return words;
    }
}
