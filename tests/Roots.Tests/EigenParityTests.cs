namespace Roots.Tests;

public sealed class EigenParityTests
{
    [Fact]
    public void EigenSolverMatchesPinnedCubicOrder()
    {
        var roots = Roots.V0_0_6.Numerical.FindRootsEigen(new[] { 0d, -1d, 0d });
        Assert.Equal(3, roots.Count);
        Assert.Equal(0d, roots[0]);
        Assert.InRange(Math.Abs(roots[1] - 0.9999999999999999d), 0d, 1e-15);
        Assert.InRange(Math.Abs(roots[2] + 0.9999999999999999d), 0d, 1e-15);
    }

    [Fact]
    public void EigenSolverRetainsKnownHugeDiscriminantBehavior()
    {
        var divisor = -0.000000000000000040410628481035d;
        var roots = Roots.V0_0_8.Numerical.FindRootsEigen(new[]
        {
            0.0126298310280606d / divisor,
            -0.100896606408756d / divisor,
            0.0689539597036461d / divisor
        });
        Assert.Equal(3, roots.Count);
        Assert.Equal(0d, roots[0]);
        Assert.Equal(1.5d, roots[1]);
        Assert.Equal(1706332276816893d, roots[2]);
    }

    [Fact]
    public void EigenSolverMatchesPinnedDifficultQuarticFixture()
    {
        var roots = Roots.V0_0_8.Numerical.FindRootsEigen(new[]
        {
            -3.75d / -14.0625d,
            29.75d / -14.0625d,
            4d / -14.0625d,
            -16d / -14.0625d
        });
        Assert.Equal(2, roots.Count);
        Assert.InRange(Math.Abs(roots[0] - 0.9990584398692597d), 0d, 1e-12);
        Assert.InRange(Math.Abs(roots[1] - 0.12511486301943303d), 0d, 1e-12);
    }
}
