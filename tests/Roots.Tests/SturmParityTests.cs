namespace Roots.Tests;

public sealed class SturmParityTests
{
    [Fact]
    public void SturmMatchesPinnedSeventhDegreeFixture()
    {
        var roots = Roots.V0_0_6.Numerical.FindRootsSturm(new[] { 4d, 0d, -4d, 2d, 1d, 6d, -3d }, new Roots.SimpleConvergency<double>(1e-8, 100));
        var values = roots.Where(root => root.IsSuccess).Select(root => root.Value!).ToArray();
        Assert.Equal(3, values.Length);
        Assert.InRange(Math.Abs(values[0] + 3.6547d), 0d, 1e-5);
        Assert.InRange(Math.Abs(values[1] + 1.67175d), 0d, 1e-5);
        Assert.InRange(Math.Abs(values[2] - 0.455904d), 0d, 1e-5);
    }

    [Fact]
    public void SturmPreservesPinnedQuarticFailureAndLowDegreeShortcuts()
    {
        var convergence = new Roots.SimpleConvergency<double>(1e-8, 100);
        var quartic = new[] { -3.75d / -14.0625d, 29.75d / -14.0625d, 4d / -14.0625d, -16d / -14.0625d };
        Assert.DoesNotContain(Roots.V0_0_8.Numerical.FindRootsSturm(quartic, convergence), root => root.IsSuccess);
        var quadratic = Roots.V0_0_8.Numerical.FindRootsSturm(new[] { 0d, -1d }, convergence);
        Assert.Equal(new[] { -1d, 1d }, quadratic.Select(root => root.Value!));

        // Pinned Rust test: x^2 - 2x + 1 has one unique real root.
        var pinnedQuadratic = Roots.V0_0_8.Numerical.FindRootsSturm(new[] { -2d, 1d }, convergence);
        Assert.Equal(new[] { 1d }, pinnedQuadratic.Select(root => root.Value!));

        var linear = Roots.V0_0_6.Numerical.FindRootsSturm(new[] { 2d }, convergence);
        Assert.Equal(new[] { -2d }, linear.Select(root => root.Value!));
        var cubic = Roots.V0_0_8.Numerical.FindRootsSturm(new[] { 0d, -1d, 0d }, convergence);
        Assert.Equal(new[] { -1d, 0d, 1d }, cubic.Select(root => root.Value!));
    }
}
