namespace Roots.Tests;

public sealed class EigenParityTests
{
    [Fact]
    public void PublicMatrixAndEigenHelpersMatchRustModuleSurface()
    {
        var h = new Roots.Matrix(2);
        h[0, 0] = 3d;
        h[0, 1] = 2.5d;
        h[1, 1] = 4d;
        Assert.Equal(2.5d, h[0, 1]);
        Assert.Equal("{3.000 0.000 \n2.500 4.000 \n}", h.ToString());

        var vectors = new Roots.Matrix(2);
        var real = new double[2];
        var imaginary = new double[2];
        Roots.V0_0_6.Numerical.Hqr2(2, h, vectors, real, imaginary);
        Assert.Equal(new[] { 3d, 4d }, real);
        Assert.Equal(new[] { 0d, 0d }, imaginary);

        var source = new Roots.Matrix(3);
        var reduced = new Roots.Matrix(3);
        var transform = new Roots.Matrix(3);
        source[0, 0] = reduced[0, 0] = 1d;
        source[0, 1] = reduced[0, 1] = 2d;
        source[1, 1] = reduced[1, 1] = 4d;
        source[2, 2] = reduced[2, 2] = 5d;
        Roots.V0_0_8.Numerical.Orthes(source, reduced, transform);
        Assert.Equal(1d, transform[0, 0]);
        Assert.Equal(1d, transform[1, 1]);
        Assert.Equal(1d, transform[2, 2]);
    }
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
