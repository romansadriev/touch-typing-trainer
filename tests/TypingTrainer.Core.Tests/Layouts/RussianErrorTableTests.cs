using TypingTrainer.Content.Ru;

namespace TypingTrainer.Core.Tests.Layouts;

public class RussianErrorTableTests
{
    [Fact]
    public void Create_HasCorrectiveLineForEveryBookPair()
    {
        var layout = RussianKeyboardLayout.Create();
        var errorTable = RussianErrorTable.Create();

        foreach (var pair in layout.KeyPairsInLearningOrder)
        {
            var line = errorTable.FindCorrective(pair.First.Character, pair.Second.Character);

            Assert.False(string.IsNullOrWhiteSpace(line));
        }
    }

    [Fact]
    public void Create_HasNoLineForPairsFromDifferentBookPairs()
    {
        var errorTable = RussianErrorTable.Create();

        // 'ф' (пара ФЫ) и 'к' (пара КЕ) никогда не путаются по методике книги — их нет в Табл. 1 вместе.
        Assert.Null(errorTable.FindCorrective('ф', 'к'));
    }
}
