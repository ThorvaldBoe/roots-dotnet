using Roots.V0_0_6;
using Roots.V0_0_8;

namespace Roots.Tests;

public sealed class AnalyticalParityTests
{
    [Fact]
    public void LinearAndQuadraticMatchBothBaselines()
    {
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsLinear(2d, 1d), -0.5d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsLinear(0f, 0f), 0f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(1d, 0d, -1d), -1d, 1d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(1f, 0f, 1f));
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(1e-20f, -1f, -1e-30f), -1e-30f, 1e20f);
    }

    [Fact]
    public void CubicMethodsReturnSortedDistinctRealRoots()
    {
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsCubicDepressed(-1d, 0d), -1d, 0d, 1d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsCubicNormalized(0d, -3d, 2d), -2d, 1d);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsCubic(1d, 0d, -1d, 0d), -1d, 0d, 1d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsCubic(1d, 0d, 0d, 1d), -1d);
    }

    [Fact]
    public void QuarticMethodsCoverBiquadraticAndDepressedCases()
    {
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsBiquadratic(1d, -5d, 4d), -2d, -1d, 1d, 2d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuarticDepressed(1d, 1d, -1d), new[] { -1d, 0.5698402909980533d }, 2e-14);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(1d, 0d, -2d, 0d, 1d), -1d, 1d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(3d, 5d, -5d, -5d, 2d), new[] { -2d, -1d, 1d / 3d, 1d }, 2e-14);
    }

    private static void AssertRoots<T>(Roots.RootSet<T> actual, params T[] expected)
        where T : System.Numerics.IFloatingPointIeee754<T> => AssertRoots(actual, expected, T.CreateChecked(1e-12));

    private static void AssertRoots<T>(Roots.RootSet<T> actual, T[] expected, T tolerance)
        where T : System.Numerics.IFloatingPointIeee754<T>
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var i = 0; i < expected.Length; i++)
            Assert.True(T.Abs(actual[i] - expected[i]) <= tolerance,
                $"root[{i}] expected {expected[i]}, actual {actual[i]}, tolerance {tolerance}");
    }
}

