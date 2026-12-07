using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Tests.Content;

public class ErrorTableTests
{
    [Fact]
    public void FindCorrective_ReturnsLine_RegardlessOfArgumentOrder()
    {
        var table = new ErrorTable(new[] { new ErrorTableEntry('к', 'е', "кекеек") });

        Assert.Equal("кекеек", table.FindCorrective('к', 'е'));
        Assert.Equal("кекеек", table.FindCorrective('е', 'к'));
    }

    [Fact]
    public void FindCorrective_ReturnsNull_WhenExpectedEqualsTyped()
    {
        var table = new ErrorTable(new[] { new ErrorTableEntry('к', 'е', "кекеек") });

        Assert.Null(table.FindCorrective('к', 'к'));
    }

    [Fact]
    public void FindCorrective_ReturnsNull_ForUnknownPair()
    {
        var table = new ErrorTable(new[] { new ErrorTableEntry('к', 'е', "кекеек") });

        Assert.Null(table.FindCorrective('ф', 'ы'));
    }

    [Fact]
    public void Constructor_WithDuplicatePair_Throws()
    {
        var entries = new[]
        {
            new ErrorTableEntry('к', 'е', "кекеек"),
            new ErrorTableEntry('е', 'к', "екекек"), // тот же символьный набор, другой порядок
        };

        Assert.Throws<ArgumentException>(() => new ErrorTable(entries));
    }
}
