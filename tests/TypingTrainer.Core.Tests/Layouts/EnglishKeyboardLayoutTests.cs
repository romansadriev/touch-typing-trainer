using TypingTrainer.Content.En;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Tests.Layouts;

public class EnglishKeyboardLayoutTests
{
    private static readonly KeyboardLayout Layout = EnglishKeyboardLayout.Create();

    [Fact]
    public void HomePositionKeys_OrderedByFinger_SpellAsdfJkl()
    {
        // Тот же принцип, что и для русской раскладки (см. RussianKeyboardLayoutTests): порядок
        // пальцев (мизинец..мизинец) должен воспроизводить каноничную для английского языка
        // строку "asdf jkl;" — общепринятое обучение основной позиции QWERTY.
        var homeKeysByFinger = Layout.PairsForStage(LearningStage.HomePosition)
            .SelectMany(p => p.Keys)
            .OrderBy(k => k.Finger)
            .Select(k => k.Character)
            .ToArray();

        Assert.Equal("asdfjkl;", new string(homeKeysByFinger));
    }

    [Fact]
    public void AllKeys_CoverAllTwentySixLetters_NoDuplicates()
    {
        var letters = Layout.AllKeys.Select(k => k.Character).Where(char.IsLetter).ToList();

        Assert.Equal(26, letters.Count);
        Assert.Equal(26, letters.Distinct().Count());
        for (var c = 'a'; c <= 'z'; c++)
        {
            Assert.Contains(c, letters);
        }
    }

    [Fact]
    public void AllKeys_HaveNoDuplicateCharactersAtAll()
    {
        var all = Layout.AllKeys.Select(k => k.Character).ToList();

        Assert.Equal(all.Count, all.Distinct().Count());
    }

    [Fact]
    public void StagesHaveExpectedPairCounts()
    {
        // Меньше, чем в русской раскладке (см. EnglishKeyboardLayout — 26 букв распределены
        // по клавиатуре не так плотно, как ~32 в русской).
        Assert.Equal(4, Layout.PairsForStage(LearningStage.HomePosition).Count());
        Assert.Equal(5, Layout.PairsForStage(LearningStage.IndexZone).Count());
        Assert.Equal(3, Layout.PairsForStage(LearningStage.MiddleRingZone).Count());
        Assert.Equal(2, Layout.PairsForStage(LearningStage.PinkyZone).Count());
        Assert.Equal(5, Layout.PairsForStage(LearningStage.Digits).Count());
        Assert.Equal(4, Layout.PairsForStage(LearningStage.Punctuation).Count());
    }

    [Theory]
    [InlineData('j', Finger.RightIndex, KeyRow.Home)]
    [InlineData('a', Finger.LeftPinky, KeyRow.Home)]
    [InlineData('q', Finger.LeftPinky, KeyRow.Upper)]
    [InlineData('z', Finger.LeftPinky, KeyRow.Lower)]
    [InlineData('6', Finger.RightIndex, KeyRow.Digits)]
    // "-" физически стоит на цифровом ряду (справа от "0"), а не на верхнем буквенном ряду
    // рядом с "p" — регрессия для бага, где "-" был ошибочно помечен KeyRow.Upper.
    [InlineData('-', Finger.RightPinky, KeyRow.Digits)]
    public void TryGetKey_ReturnsExpectedFingerAndRow(char character, Finger expectedFinger, KeyRow expectedRow)
    {
        var key = Layout.TryGetKey(character);

        Assert.NotNull(key);
        Assert.Equal(expectedFinger, key!.Finger);
        Assert.Equal(expectedRow, key.Row);
    }

    [Fact]
    public void HomeRowKeys_OrderedByColumn_MatchPhysicalKeyboardLeftToRight()
    {
        // Регрессия: H и J визуально менялись местами, потому что визуальная клавиатура раньше
        // сортировала клавиши внутри ряда по Finger (с добиранием порядка по порядку объявления
        // пар — то есть по порядку ИЗУЧЕНИЯ, а не по физическому расположению). H изучается в
        // Уроке 2, а J — в Уроке 1, хотя физически H (col6) стоит ЛЕВЕЕ J (col7). Правильный
        // физический порядок домашнего ряда: a s d f g h j k l ; '.
        var homeRowChars = Layout.AllKeys
            .Where(k => k.Row == KeyRow.Home && !k.RequiresShift)
            .OrderBy(k => k.Column)
            .Select(k => k.Character)
            .ToArray();

        Assert.Equal("asdfghjkl;'".ToCharArray(), homeRowChars);
    }

    [Fact]
    public void DigitRowKeys_OrderedByColumn_MatchPhysicalKeyboardLeftToRight()
    {
        // Тот же класс регрессии, что и для домашнего ряда: "-" (Урок 4, PinkyZone) стоит
        // физически ПРАВЕЕ "0" (Урок 9, Digits), но изучается раньше.
        var digitRowChars = Layout.AllKeys
            .Where(k => k.Row == KeyRow.Digits && !k.RequiresShift)
            .OrderBy(k => k.Column)
            .Select(k => k.Character)
            .ToArray();

        Assert.Equal("1234567890-".ToCharArray(), digitRowChars);
    }

    [Fact]
    public void KeyPairsInLearningOrder_StagesNeverGoBackwards()
    {
        // Регрессия: раньше Digits (Урок 9) был объявлен ПЕРЕД Punctuation (Урок 7), хотя
        // KeyboardLayout.KeyPairsInLearningOrder документирован как "строго в порядке изучения
        // по методике (равно порядку упражнений в книге)". Стадии в списке не должны идти назад
        // относительно порядка LearningStage (который сам совпадает с порядком номеров уроков).
        var stageSequence = Layout.KeyPairsInLearningOrder.Select(p => (int)p.Stage).ToArray();
        var sorted = stageSequence.OrderBy(s => s).ToArray();

        Assert.Equal(sorted, stageSequence);
    }
}
