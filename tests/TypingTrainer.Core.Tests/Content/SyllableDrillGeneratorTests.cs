using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Tests.Content;

public class SyllableDrillGeneratorTests
{
    [Fact]
    public void BuildTwoLetterUnit_Type10_ConcatenatesConsonantThenEachVowel()
    {
        var unit = SyllableDrillGenerator.BuildTwoLetterUnit('р', SyllableType.TwoLetter10, ['а', 'о', 'и', 'е']);

        Assert.Equal("рарорире", unit);
    }

    [Fact]
    public void BuildTwoLetterUnit_Type01_ConcatenatesEachVowelThenConsonant()
    {
        var unit = SyllableDrillGenerator.BuildTwoLetterUnit('р', SyllableType.TwoLetter01, ['а', 'о', 'и', 'е']);

        Assert.Equal("арорирер", unit);
    }

    [Theory]
    [InlineData(SyllableType.ThreeLetter101)]
    [InlineData(SyllableType.FourLetter1101)]
    public void BuildTwoLetterUnit_WithNonTwoLetterType_Throws(SyllableType type)
    {
        Assert.Throws<ArgumentException>(() => SyllableDrillGenerator.BuildTwoLetterUnit('р', type, ['а']));
    }

    [Fact]
    public void BuildTwoLetterUnit_WithNoVowels_Throws()
    {
        Assert.Throws<ArgumentException>(() => SyllableDrillGenerator.BuildTwoLetterUnit('р', SyllableType.TwoLetter10, []));
    }

    [Fact]
    public void GenerateDrillLine_RepeatsUnitSeparatedBySpaces()
    {
        var line = SyllableDrillGenerator.GenerateDrillLine('л', SyllableType.TwoLetter10, ['а', 'о'], repeatCount: 3);

        Assert.Equal("лало лало лало", line);
    }

    [Fact]
    public void GenerateDrillLine_WithNonPositiveRepeatCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SyllableDrillGenerator.GenerateDrillLine('л', SyllableType.TwoLetter10, ['а'], repeatCount: 0));
    }

    [Fact]
    public void BuildThreeLetterUnit_Type101_PutsVowelBetweenConsonants()
    {
        var unit = SyllableDrillGenerator.BuildThreeLetterUnit("рв", SyllableType.ThreeLetter101, ['а', 'о', 'и', 'е']);

        Assert.Equal("равровриврев", unit);
    }

    [Fact]
    public void BuildThreeLetterUnit_Type110_PutsVowelAfterConsonants()
    {
        var unit = SyllableDrillGenerator.BuildThreeLetterUnit("пр", SyllableType.ThreeLetter110, ['а', 'о', 'и', 'е']);

        Assert.Equal("прапроприпре", unit);
    }

    [Theory]
    [InlineData(SyllableType.TwoLetter10)]
    [InlineData(SyllableType.FourLetter1011)]
    public void BuildThreeLetterUnit_WithNonThreeLetterType_Throws(SyllableType type)
    {
        Assert.Throws<ArgumentException>(() => SyllableDrillGenerator.BuildThreeLetterUnit("рв", type, ['а']));
    }

    [Theory]
    [InlineData("р")]
    [InlineData("прв")]
    public void BuildThreeLetterUnit_WithWrongConsonantCount_Throws(string consonants)
    {
        Assert.Throws<ArgumentException>(() =>
            SyllableDrillGenerator.BuildThreeLetterUnit(consonants, SyllableType.ThreeLetter101, ['а']));
    }

    [Fact]
    public void GenerateVowelLine_RepeatsVowelsInsideUnitAndUnitsInsideLine()
    {
        var line = SyllableDrillGenerator.GenerateVowelLine(['a', 'o'], vowelRepeats: 2, unitRepeats: 3);

        Assert.Equal("aoao aoao aoao", line);
    }

    [Fact]
    public void GenerateDrillLines_GivesLinesPerConsonantInOrder()
    {
        var lines = SyllableDrillGenerator.GenerateDrillLines(['r', 't'], SyllableType.TwoLetter10, ['a', 'o'], linesPerConsonant: 2);

        Assert.Equal(4, lines.Count);
        Assert.StartsWith("raro ", lines[0]);
        Assert.StartsWith("raro ", lines[1]);
        Assert.StartsWith("tato ", lines[2]);
    }

    [Fact]
    public void GenerateThreeLetterDrillLine_RepeatsUnitFiveTimesByDefault()
    {
        var line = SyllableDrillGenerator.GenerateThreeLetterDrillLine("кл", SyllableType.ThreeLetter110, ['а', 'о']);

        Assert.Equal("клакло клакло клакло клакло клакло", line);
    }
}
