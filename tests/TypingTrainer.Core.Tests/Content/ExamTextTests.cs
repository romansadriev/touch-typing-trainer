using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;

namespace TypingTrainer.Core.Tests.Content;

public class ExamTextTests
{
    [Fact]
    public void RussianExamText_HasLines()
    {
        Assert.NotEmpty(RussianExamText.Lines);
        Assert.All(RussianExamText.Lines, line => Assert.False(string.IsNullOrWhiteSpace(line)));
    }

    [Fact]
    public void EnglishExamText_HasLines()
    {
        Assert.NotEmpty(EnglishExamText.Lines);
        Assert.All(EnglishExamText.Lines, line => Assert.False(string.IsNullOrWhiteSpace(line)));
    }

    // Пробел в раскладке отдельной клавишей не описан (его бьют большие пальцы, см. FingerHintControl).
    private static readonly HashSet<char> TypableExtras = [' '];

    [Theory]
    [InlineData("ru")]
    [InlineData("en")]
    public void ExamText_UsesOnlyKeysCoveredByThatLayout(string language)
    {
        var (lines, layout) = language == "ru"
            ? ((IReadOnlyList<string>)RussianExamText.Lines, RussianKeyboardLayout.Create())
            : (EnglishExamText.Lines, EnglishKeyboardLayout.Create());

        var layoutChars = layout.AllKeys.Select(k => k.Character).ToHashSet();

        // Текст экзамена — это замер скорости и точности по тем клавишам, которым учит курс.
        // Символ вне раскладки либо не набирается вообще (типографское тире "—"), либо набирается,
        // но гасит подсветку клавиши и пальца ("ё") — и то и другое в замере недопустимо.
        var uncovered = lines
            .SelectMany(line => line)
            .Where(c => !TypableExtras.Contains(c)
                && !layoutChars.Contains(c)
                && !layoutChars.Contains(char.ToLowerInvariant(c)))
            .Distinct()
            .ToList();

        Assert.Empty(uncovered);
    }
}
