namespace Roots.Tests;

public sealed class QuarticBaselineParityTests
{
    [Fact]
    public void QuarticMatchesPinnedOrdinaryAndMultipleRootFixtures()
    {
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(1d,0d,0d,0d,0d), 0d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(1f,0f,0f,0f,0f),0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(1d,0d,0d,0d,-1d), -1d,1d);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(1d,-10d,35d,-50d,24d), 1d,2d,3d,4d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(3d,5d,-5d,-5d,2d), new[]{-2d,-1d,1d/3d,1d},2e-14);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(3f,5f,-5f,-5f,2f),new[]{-2f,-1f,1f/3f,1f},2e-6f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(27d,54d,-72d,26d,-3d), -3d,1d/3d);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(2401d,2744d,1176d,224d,16d), -2d/7d);
    }

    [Fact]
    public void QuarticMatchesDifficultAndSinglePrecisionFixtures()
    {
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(1.1248467624839498d,-4.8721513473605924d,7.9323705711747614d,-5.7774307699949397d,1.5971379368787519d), new[]{1.225913506454221d,1.257275575390252d},2e-14);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(-14.0625d,-3.75d,29.75d,4d,-16d), new[]{-1.1016116464173349d,0.9682783130840016d},2e-14);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(-14.0625f,-3.75f,29.75f,4f,-16f));
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuartic(1f,-3.75f/-14.0625f,29.75f/-14.0625f,4f/-14.0625f,-16f/-14.0625f));
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(27f,54f,-72f,26f,-3f), -3f,1f/3f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuartic(2401f,2744f,1176f,224f,16f), new[]{-2f/7f}, 2e-6f);
    }

    [Fact]
    public void QuarticBaselinesRetainTheirClassificationDifference()
    {
        var older=Roots.V0_0_6.Analytical.FindRootsQuartic(1d,0d,1d,0.1d,-1d);
        var newer=Roots.V0_0_8.Analytical.FindRootsQuartic(1d,0d,1d,0.1d,-1d);
        Assert.Empty(older.Values);
        Assert.Equal(2,newer.Count);
    }

    private static void AssertRoots<T>(Roots.Roots<T> actual,params T[] expected) where T:System.Numerics.IFloatingPointIeee754<T> => AssertRoots(actual,expected,T.CreateChecked(1e-12));
    private static void AssertRoots<T>(Roots.Roots<T> actual,T[] expected,T tolerance) where T:System.Numerics.IFloatingPointIeee754<T>
    {
        Assert.Equal(expected.Length,actual.Count);
        for(var i=0;i<expected.Length;i++) Assert.InRange(T.Abs(actual[i]-expected[i]),T.Zero,tolerance);
    }
}
