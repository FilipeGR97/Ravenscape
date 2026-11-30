using Ravenscape.Shared.Protocol;

namespace Ravenscape.Shared.Tests.Protocol;

public sealed class CharacterAppearanceTests
{
    [Fact]
    public void Default_IsValid()
    {
        Assert.True(CharacterAppearance.Default.IsValid);
    }

    [Fact]
    public void Varied_IsStableForTheSameSeed()
    {
        Assert.Equal(CharacterAppearance.Varied(42), CharacterAppearance.Varied(42));
    }

    [Fact]
    public void Varied_StaysInsideThePalettes()
    {
        Assert.All(Enumerable.Range(-50, 500).Select(CharacterAppearance.Varied), look => Assert.True(look.IsValid, look.ToString()));
    }

    [Fact]
    public void Varied_GivesACrowdVariety()
    {
        var crowd = Enumerable.Range(1, 40).Select(CharacterAppearance.Varied).ToList();

        Assert.True(crowd.Distinct().Count() >= 38, "Neighbouring ids should rarely look identical.");
        Assert.True(crowd.Select(look => look.TorsoColor).Distinct().Count() >= 4);
        Assert.True(crowd.Select(look => look.Hair).Distinct().Count() == 3);
        Assert.True(crowd.Select(look => look.SkinColor).Distinct().Count() >= 4);
    }

    [Fact]
    public void OutOfRangeIndices_AreInvalid()
    {
        Assert.False((CharacterAppearance.Default with { TorsoColor = CharacterAppearance.TorsoColorCount }).IsValid);
        Assert.False((CharacterAppearance.Default with { SkinColor = -1 }).IsValid);
        Assert.False((CharacterAppearance.Default with { Hair = (HairStyle)9 }).IsValid);
    }
}
