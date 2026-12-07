using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Tests.Content;

public class WordDrillHelperTests
{
    [Fact]
    public void RepeatWordLine_RepeatsWordGivenTimesSeparatedBySpaces()
    {
        var line = WordDrillHelper.RepeatWordLine("лето", 3);

        Assert.Equal("лето лето лето", line);
    }

    [Fact]
    public void EachWordOnItsOwnLine_OneLinePerDistinctWord_AboutTargetWidth()
    {
        var lines = WordDrillHelper.EachWordOnItsOwnLine(["cat stop cat", "planet"], targetWidth: 20, minRepeats: 2);

        Assert.Equal(["cat cat cat cat cat", "stop stop stop stop", "planet planet"], lines);
    }

    [Fact]
    public void ShuffledRounds_FirstRoundKeepsOrder_LaterRoundsReuseTheSameWords()
    {
        string[] words = ["a", "b", "c", "d", "e", "f"];

        var lines = WordDrillHelper.ShuffledRounds(words, wordsPerLine: 3, rounds: 3, seed: 5);

        Assert.Equal(6, lines.Count);
        Assert.Equal(["a b c", "d e f"], lines.Take(2));
        Assert.Equal(words, string.Join(' ', lines.Skip(2).Take(2)).Split(' ').Order());
        Assert.Equal(words, string.Join(' ', lines.Skip(4)).Split(' ').Order());
    }

    [Fact]
    public void RepeatWordLine_WithNonPositiveTimes_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WordDrillHelper.RepeatWordLine("лето", 0));
    }

    [Fact]
    public void ChunkIntoLines_SplitsIntoLinesOfGivenSize()
    {
        var words = new[] { "а", "б", "в", "г", "д" };

        var lines = WordDrillHelper.ChunkIntoLines(words, wordsPerLine: 2);

        Assert.Equal(["а б", "в г", "д"], lines);
    }

    [Fact]
    public void ChunkIntoLines_WithNonPositiveSize_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WordDrillHelper.ChunkIntoLines(["а"], wordsPerLine: 0));
    }
}
