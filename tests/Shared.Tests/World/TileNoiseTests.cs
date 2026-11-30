using Ravenscape.Shared.World;

namespace Ravenscape.Shared.Tests.World;

public sealed class TileNoiseTests
{
    [Fact]
    public void Max_IsBelowOne_SoItIsASafeIndex()
    {
        Assert.True(TileNoise.Max < 1f);
        Assert.Equal(3, (int)(TileNoise.Max * 4));
    }

    [Fact]
    public void At_StaysInZeroToOne_OverAWholeRegion()
    {
        for (int z = 0; z < 256; z++)
        {
            for (int x = 0; x < 256; x++)
            {
                float value = TileNoise.At(x, z, 1);
                Assert.InRange(value, 0f, TileNoise.Max);
            }
        }
    }

    [Fact]
    public void At_IsTheSameEveryCall()
    {
        Assert.Equal(TileNoise.At(12, 34, 5), TileNoise.At(new TilePosition(12, 34), 5));
    }

    [Fact]
    public void At_ChangesWithTheSalt()
    {
        Assert.NotEqual(TileNoise.At(12, 34, 1), TileNoise.At(12, 34, 2));
    }
}
