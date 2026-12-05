namespace Roots.Tests;

public sealed class AnalyticalEdgeParityTests
{
    [Fact]
    public void LargeDiscriminantCubicFixturesMatchRustFloat64Results()
    {
        var divisor=-0.000000000000000040410628481035d;
        var cubic=Roots.V0_0_6.Analytical.FindRootsCubic(divisor,0.0126298310280606d,-0.100896606408756d,0.0689539597036461d);
        AssertRoots(cubic,new[]{0.7583841816097057d,7.233267996296344d,312537357195212.9d},1e-8);
        var normalized=Roots.V0_0_8.Analytical.FindRootsCubicNormalized(0.0126298310280606d/divisor,-0.100896606408756d/divisor,0.0689539597036461d/divisor);
        AssertRoots(normalized,new[]{312537357195212.4625d},1e-8);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsCubicNormalized(0d,-1d,0d),new[]{-1d,0d,1d},1e-15);
    }

    [Fact]
    public void QuadraticSmallLeadingCoefficientsRetainStableRoots()
    {
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(1e-20f,-1f,-1e-30f),new[]{-1e-30f,1e20f},0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(1e-20f,-1f,1f),new[]{1f,1e20f},0f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(1f,-1e15f,-1f),new[]{-1e-15f,1e15f},0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(-1e-20f,1f,1e-30f),new[]{-1e-30f,1e20f},0f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(1e-20f,-1f,1f),new[]{1f,1e20f},0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(-1f,1e15f,1f),new[]{-1e-15f,1e15f},0f);
    }

    [Fact]
    public void DepressedQuarticFourRootFixtureMatchesRust()
    {
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuarticDepressed(-10d,5d,1d),new[]{-3.3754294311910698d,-0.1531811728532153d,0.67861075799846644d,2.84999984604581877d},1e-15);
    }

    [Fact]
    public void QuadraticAndCubicDegenerateCasesMatchBothRustBaselines()
    {
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(-1e-20f,1f,1e-30f),new[]{-1e-30f,1e20f},0f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(-1e-20f,1f,1f),new[]{-1f,1e20f},0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsQuadratic(-1e-20f,1f,-1f),new[]{1f,1e20f},0f);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsQuadratic(-1f,1e15f,1f),new[]{-1e-15f,1e15f},0f);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsCubicDepressed(-2d,2d),new[]{-1.769292354238631415d},1e-15);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsCubicDepressed(-3d,2d),new[]{-2d,1d},1e-15);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsCubicDepressed(-2d,1d),new[]{(-1d-Math.Sqrt(5d))/2d,(-1d+Math.Sqrt(5d))/2d,1d},1e-15);
        AssertRoots(Roots.V0_0_6.Analytical.FindRootsCubicNormalized(1d,-2d,2d),new[]{-2.2695308420811428d},1e-15);
        AssertRoots(Roots.V0_0_8.Analytical.FindRootsCubicNormalized(-2d,-3d,2d),new[]{-1.3429230827771702d,0.5293165801288394d,2.813606502648331d},1e-15);
    }
    private static void AssertRoots<T>(Roots.Roots<T> actual,T[] expected,T tolerance) where T:System.Numerics.IFloatingPointIeee754<T>
    {
        Assert.Equal(expected.Length,actual.Count);
        for(var i=0;i<expected.Length;i++) Assert.InRange(T.Abs(actual[i]-expected[i]),T.Zero,tolerance);
    }
}
