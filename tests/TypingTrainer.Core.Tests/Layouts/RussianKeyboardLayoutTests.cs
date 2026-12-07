using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Tests.Layouts;

public class RussianKeyboardLayoutTests
{
    private static readonly KeyboardLayout Layout = RussianKeyboardLayout.Create();

    [Fact]
    public void HomePositionKeys_OrderedByFinger_SpellFyvaOldzh()
    {
        // Книга: "...достаточно освоить письмо не на всём среднем ряду, а только на восьми
        // клавишах основной позиции — ФЫВАОЛДЖ." Порядок пальцев (мизинец..мизинец) должен
        // ровно воспроизводить эту строку.
        var homeKeysByFinger = Layout.PairsForStage(LearningStage.HomePosition)
            .SelectMany(p => p.Keys)
            .OrderBy(k => k.Finger)
            .Select(k => k.Character)
            .ToArray();

        Assert.Equal("фываолдж", new string(homeKeysByFinger));
    }

    [Fact]
    public void KeyPairs_MatchBookExerciseOrderExactly()
    {
        var actual = Layout.KeyPairsInLearningOrder
            .Select(p => $"{p.First.Character}{p.Second.Character}")
            .ToArray();

        var expected = new[]
        {
            "ол", "ва", "дж", "фы", // Урок 1, упр. 1
            "пр", "ке", "нг", "ми", "ть", // Урок 2, упр. 2
            "цу", "шщ", "чс", "бю", // Урок 3, упр. 3
            "йя", "зх", "ъэ", // Урок 4, упр. 4
            ".,", ":\"", "?!", "-/", // Урок 7, упр. 7 (знаки препинания)
            "67", "45", "23", "89", "10", // Урок 9, упр. 9 (цифровой ряд)
        };

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void AllKeys_Cover32LettersAnd10DigitsAnd8PunctuationMarks_NoDuplicates()
    {
        Assert.Equal(50, Layout.AllKeys.Count);
        Assert.Equal(50, Layout.AllKeys.Select(k => k.Character).Distinct().Count());
    }

    [Theory]
    [InlineData('.', Finger.RightPinky, KeyRow.Lower, false)]
    [InlineData(',', Finger.RightPinky, KeyRow.Lower, true)]
    [InlineData(':', Finger.RightIndex, KeyRow.Digits, true)]
    [InlineData('"', Finger.LeftRing, KeyRow.Digits, true)]
    [InlineData('?', Finger.RightIndex, KeyRow.Digits, true)]
    [InlineData('!', Finger.LeftPinky, KeyRow.Digits, true)]
    [InlineData('-', Finger.RightPinky, KeyRow.Digits, false)]
    [InlineData('/', Finger.RightPinky, KeyRow.Upper, true)]
    public void PunctuationKeys_MatchModernRussianPcLayout(char character, Finger expectedFinger, KeyRow expectedRow, bool expectedShift)
    {
        var key = Layout.TryGetKey(character);

        Assert.NotNull(key);
        Assert.Equal(expectedFinger, key!.Finger);
        Assert.Equal(expectedRow, key.Row);
        Assert.Equal(expectedShift, key.RequiresShift);
    }

    [Fact]
    public void PunctuationOfLesson7_IsFullyCoveredByLayout()
    {
        // Урок 7 — урок про НОВЫЕ клавиши: если хоть один его знак отсутствует в раскладке,
        // визуальная клавиатура и подсказка пальца на нём молча гаснут.
        var lesson7 = RussianLessons.All().Single(l => l.Number == 7);

        var missing = lesson7.Exercises
            .SelectMany(e => e.Lines)
            .SelectMany(line => line)
            .Where(c => c != ' ' && Layout.TryGetKey(c) is null && Layout.TryGetKey(char.ToLowerInvariant(c)) is null)
            .Distinct()
            .ToList();

        Assert.Empty(missing);
    }

    [Theory]
    [InlineData('к', Finger.LeftIndex, KeyRow.Upper)]
    [InlineData('н', Finger.RightIndex, KeyRow.Upper)]
    [InlineData('ф', Finger.LeftPinky, KeyRow.Home)]
    [InlineData('я', Finger.LeftPinky, KeyRow.Lower)]
    [InlineData('э', Finger.RightPinky, KeyRow.Home)]
    public void TryGetKey_ReturnsExpectedFingerAndRow(char character, Finger expectedFinger, KeyRow expectedRow)
    {
        var key = Layout.TryGetKey(character);

        Assert.NotNull(key);
        Assert.Equal(expectedFinger, key!.Finger);
        Assert.Equal(expectedRow, key.Row);
    }

    [Fact]
    public void StagesHaveExpectedPairCounts()
    {
        Assert.Equal(4, Layout.PairsForStage(LearningStage.HomePosition).Count());
        Assert.Equal(5, Layout.PairsForStage(LearningStage.IndexZone).Count());
        Assert.Equal(4, Layout.PairsForStage(LearningStage.MiddleRingZone).Count());
        Assert.Equal(3, Layout.PairsForStage(LearningStage.PinkyZone).Count());
        Assert.Equal(4, Layout.PairsForStage(LearningStage.Punctuation).Count());
        Assert.Equal(5, Layout.PairsForStage(LearningStage.Digits).Count());
    }

    [Theory]
    [InlineData('6', Finger.RightIndex)]
    [InlineData('7', Finger.RightIndex)]
    [InlineData('4', Finger.LeftIndex)]
    [InlineData('5', Finger.LeftIndex)]
    [InlineData('1', Finger.LeftPinky)]
    [InlineData('0', Finger.RightPinky)]
    public void DigitKeys_HaveExpectedFinger(char digit, Finger expectedFinger)
    {
        var key = Layout.TryGetKey(digit);

        Assert.NotNull(key);
        Assert.Equal(expectedFinger, key!.Finger);
        Assert.Equal(KeyRow.Digits, key.Row);
    }

    [Fact]
    public void HomeRowKeys_OrderedByColumn_MatchPhysicalKeyboardLeftToRight()
    {
        // Тот же класс регрессии, что нашли в английской раскладке (см.
        // EnglishKeyboardLayoutTests): физический порядок в ряду не обязан совпадать с порядком
        // изучения пар. "о" изучается в Уроке 1, "р" — в Уроке 2, но физически "р" (col6) стоит
        // ЛЕВЕЕ "о" (col7).
        var homeRowChars = Layout.AllKeys
            .Where(k => k.Row == KeyRow.Home)
            .OrderBy(k => k.Column)
            .Select(k => k.Character)
            .ToArray();

        // Столбец 1..11 слева направо: ф,ы,в,а,п,р,о,л,д,ж,э (см. col: в RussianKeyboardLayout.Create).
        char[] expected = ['ф', 'ы', 'в', 'а', 'п', 'р', 'о', 'л', 'д', 'ж', 'э'];
        Assert.Equal(expected, homeRowChars);
    }

    [Fact]
    public void KeyPairsInLearningOrder_StagesNeverGoBackwards()
    {
        // KeyboardLayout.KeyPairsInLearningOrder документирован как "строго в порядке изучения
        // по методике (равно порядку упражнений в книге)" — стадии в списке не должны идти назад
        // относительно порядка LearningStage (который сам совпадает с порядком номеров уроков).
        var stageSequence = Layout.KeyPairsInLearningOrder.Select(p => (int)p.Stage).ToArray();
        var sorted = stageSequence.OrderBy(s => s).ToArray();

        Assert.Equal(sorted, stageSequence);
    }
}
