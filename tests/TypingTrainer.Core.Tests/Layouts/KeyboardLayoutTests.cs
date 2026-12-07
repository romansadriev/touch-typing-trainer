using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Tests.Layouts;

public class KeyboardLayoutTests
{
    private static KeyPair MakePair(char a, char b, LearningStage stage = LearningStage.HomePosition) =>
        new(new KeySpec(a, Finger.LeftIndex, KeyRow.Home), new KeySpec(b, Finger.RightIndex, KeyRow.Home), stage);

    [Fact]
    public void Constructor_WithEmptyPairs_Throws()
    {
        Assert.Throws<ArgumentException>(() => new KeyboardLayout("x", "X", Array.Empty<KeyPair>()));
    }

    [Fact]
    public void Constructor_WithDuplicateCharacter_Throws()
    {
        var pairs = new[] { MakePair('a', 'b'), MakePair('a', 'c') };

        Assert.Throws<ArgumentException>(() => new KeyboardLayout("x", "X", pairs));
    }

    [Fact]
    public void TryGetKey_ReturnsSpecForKnownChar_AndNullForUnknown()
    {
        var layout = new KeyboardLayout("x", "X", new[] { MakePair('a', 'b') });

        Assert.Equal('a', layout.TryGetKey('a')?.Character);
        Assert.Null(layout.TryGetKey('z'));
    }

    [Fact]
    public void PairsForStage_FiltersByStage()
    {
        var pairs = new[]
        {
            MakePair('a', 'b', LearningStage.HomePosition),
            MakePair('c', 'd', LearningStage.IndexZone),
        };
        var layout = new KeyboardLayout("x", "X", pairs);

        var indexZonePairs = layout.PairsForStage(LearningStage.IndexZone).ToList();

        Assert.Single(indexZonePairs);
        Assert.Equal('c', indexZonePairs[0].First.Character);
    }

    [Fact]
    public void KeysLearnedUpTo_ReturnsOnlyKeysUpToAndIncludingGivenPair()
    {
        var pair1 = MakePair('a', 'b');
        var pair2 = MakePair('c', 'd');
        var pair3 = MakePair('e', 'f');
        var layout = new KeyboardLayout("x", "X", new[] { pair1, pair2, pair3 });

        var learned = layout.KeysLearnedUpTo(pair2).Select(k => k.Character).ToList();

        Assert.Equal(new[] { 'a', 'b', 'c', 'd' }, learned);
    }
}
