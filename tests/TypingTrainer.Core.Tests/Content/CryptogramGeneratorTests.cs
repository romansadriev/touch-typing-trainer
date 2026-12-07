using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Tests.Content;

public class CryptogramGeneratorTests
{
    [Fact]
    public void GeneratePairLine_SameSeed_IsDeterministic()
    {
        var first = CryptogramGenerator.GeneratePairLine('о', 'л', seed: 42);
        var second = CryptogramGenerator.GeneratePairLine('о', 'л', seed: 42);

        Assert.Equal(first, second);
    }

    [Fact]
    public void GeneratePairLine_DifferentSeeds_TypicallyDiffer()
    {
        var first = CryptogramGenerator.GeneratePairLine('о', 'л', seed: 1);
        var second = CryptogramGenerator.GeneratePairLine('о', 'л', seed: 2);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void GeneratePairLine_ContainsOnlyTheTwoGivenCharactersAndSpaces()
    {
        var line = CryptogramGenerator.GeneratePairLine('ф', 'ы', seed: 7);

        Assert.All(line, c => Assert.True(c is 'ф' or 'ы' or ' '));
    }

    [Fact]
    public void GeneratePairLine_HasExpectedLength_TenGroupsOfFive()
    {
        var line = CryptogramGenerator.GeneratePairLine('ф', 'ы', seed: 7);

        // 10 групп по 5 знаков + 9 пробелов между группами = 59 символов.
        Assert.Equal(59, line.Length);
    }

    [Fact]
    public void GeneratePairLine_NeverRepeatsSameCharacterThreeTimesInARow()
    {
        var line = CryptogramGenerator.GeneratePairLine('ф', 'ы', seed: 123).Replace(" ", string.Empty);

        for (var i = 0; i < line.Length - 2; i++)
        {
            Assert.False(line[i] == line[i + 1] && line[i + 1] == line[i + 2],
                $"Три одинаковых знака подряд начиная с позиции {i}: {line}");
        }
    }

    [Fact]
    public void GeneratePairLine_SameCharacterTwice_Throws()
    {
        Assert.Throws<ArgumentException>(() => CryptogramGenerator.GeneratePairLine('ф', 'ф', seed: 1));
    }

    [Fact]
    public void GenerateMixedLine_GroupsHaveNoRepeatedCharacters_AndUseOnlyTheAlphabet()
    {
        var alphabet = "аоиеуыюя".ToCharArray();

        var line = CryptogramGenerator.GenerateMixedLine(alphabet, seed: 11);
        var groups = line.Split(' ');

        Assert.Equal(10, groups.Length);
        Assert.All(groups, group =>
        {
            Assert.Equal(5, group.Length);
            Assert.Equal(5, group.Distinct().Count());
            Assert.All(group, c => Assert.Contains(c, alphabet));
        });
    }

    [Fact]
    public void GenerateMixedLine_SameSeed_IsDeterministic()
    {
        var alphabet = "фываолдж".ToCharArray();

        Assert.Equal(
            CryptogramGenerator.GenerateMixedLine(alphabet, seed: 3),
            CryptogramGenerator.GenerateMixedLine(alphabet, seed: 3));
    }

    [Fact]
    public void GenerateMixedLine_WithTooFewCharactersForAGroup_Throws()
    {
        Assert.Throws<ArgumentException>(() => CryptogramGenerator.GenerateMixedLine(['а', 'о', 'и'], seed: 1));
    }

    [Fact]
    public void GenerateMixedLine_WithDuplicateCharacters_Throws()
    {
        Assert.Throws<ArgumentException>(() => CryptogramGenerator.GenerateMixedLine(['а', 'о', 'и', 'е', 'а'], seed: 1));
    }
}
