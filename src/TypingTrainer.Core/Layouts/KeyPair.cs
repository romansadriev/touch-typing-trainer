namespace TypingTrainer.Core.Layouts;

/// <summary>
/// Пара клавиш, которая осваивается совместно — по методике книги пары подобраны не по
/// алфавиту и не по раскладке, а по реальным ошибкам запоминания учащихся (см. Таблицу 1
/// и гл. III/IV: "к-е, н-г, т-ь, м-и, з-х..."). Порядок пар внутри <see cref="KeyboardLayout"/>
/// и есть порядок прохождения уроков.
/// </summary>
public sealed record KeyPair(KeySpec First, KeySpec Second, LearningStage Stage)
{
    public IEnumerable<KeySpec> Keys
    {
        get
        {
            yield return First;
            yield return Second;
        }
    }
}
