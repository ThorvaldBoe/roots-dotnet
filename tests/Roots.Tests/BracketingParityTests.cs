namespace Roots.Tests;

public sealed class BracketingParityTests
{
    [Fact]
    public void BrentAndInverseQuadraticFindBracketedRoots()
    {
        Func<double, double> f = x => x * x - 1d;
        var brent = Roots.V0_0_6.Numerical.FindRootBrent(10d, 0d, f, new Roots.SimpleConvergency<double>(1e-15, 30));
        var inverse = Roots.V0_0_8.Numerical.FindRootInverseQuadratic(-10d, 0d, f, new Roots.SimpleConvergency<double>(1e-15, 30));
        Assert.True(brent.IsSuccess);
        Assert.True(inverse.IsSuccess);
        Assert.InRange(Math.Abs(brent.Value! - 1d), 0d, 1e-15);
        Assert.InRange(Math.Abs(inverse.Value! + 1d), 0d, 1e-15);
    }

    [Fact]
    public void BracketingMethodsRejectIntervalsWithoutSignChange()
    {
        Func<double, double> f = x => x * x + 1d;
        var brent = Roots.V0_0_8.Numerical.FindRootBrent(-1d, 1d, f, new Roots.SimpleConvergency<double>(1e-12, 30));
        var inverse = Roots.V0_0_6.Numerical.FindRootInverseQuadratic(-1d, 1d, f, new Roots.SimpleConvergency<double>(1e-12, 30));
        Assert.Equal(Roots.SearchError.NoBracketing, brent.Error);
        Assert.Equal(Roots.SearchError.NoBracketing, inverse.Error);
    }

    [Fact]
    public void ParabolaReconstructionMatchesQuadraticFixture()
    {
        var parabola = Roots.Parabola<double>.FromThreePoints(new(-10d, 99d), new(-2d, 3d), new(0d, -1d));
        Assert.Equal(1d, parabola.A);
        Assert.Equal(0d, parabola.B);
        Assert.Equal(-1d, parabola.C);

        var reversed = Roots.Parabola<double>.FromThreePoints(new(10d, 99d), new(2d, 3d), new(0d, -1d));
        Assert.Equal(1d, reversed.A);
        Assert.Equal(0d, reversed.B);
        Assert.Equal(-1d, reversed.C);

        var mixed = Roots.Parabola<double>.FromThreePoints(new(-3d, 8d), new(2d, 3d), new(0d, -1d));
        Assert.Equal(1d, mixed.A);
        Assert.Equal(0d, mixed.B);
        Assert.Equal(-1d, mixed.C);
    }
    [Fact]
    public void DebugConvergencyMatchesPinnedIterationCounts()
    {
        Func<double,double> f = x => x*x-1d;
        Func<double,double> derivative = x => 2d*x;
        var log = new StringWriter();
        var secant = new Roots.DebugConvergency<double>(1e-15,30,log);
        Roots.V0_0_6.Numerical.FindRootSecant(10d,0d,f,secant);
        Assert.Equal(12,secant.IterationCount);
        var newton = new Roots.DebugConvergency<double>(1e-15,30,log);
        Roots.V0_0_8.Numerical.FindRootNewtonRaphson(10d,f,derivative,newton);
        Assert.Equal(8,newton.IterationCount);
        var brent = new Roots.DebugConvergency<double>(1e-15,30,log);
        Roots.V0_0_8.Numerical.FindRootBrent(10d,0d,f,brent);
        Assert.Equal(10,brent.IterationCount);
    }

    [Fact]
    public void RemainingIterationCountsMatchBothSignsAndRegulaFalsi()
    {
        Func<double,double> f=x=>x*x-1d;
        Func<double,double> derivative=x=>2d*x;
        var log=new StringWriter();
        var brent=new Roots.DebugConvergency<double>(1e-15,30,log);
        var left=Roots.V0_0_6.Numerical.FindRootBrent(-10d,0d,f,brent);
        Assert.True(left.IsSuccess);
        Assert.Equal(10,brent.IterationCount);
        var newton=new Roots.DebugConvergency<double>(1e-15,30,log);
        Assert.True(Roots.V0_0_8.Numerical.FindRootNewtonRaphson(-10d,f,derivative,newton).IsSuccess);
        Assert.Equal(8,newton.IterationCount);
        var regula=new Roots.DebugConvergency<double>(1e-15,30,log);
        Assert.True(Roots.V0_0_6.Numerical.FindRootRegulaFalsi(10d,0d,f,regula).IsSuccess);
        Assert.Equal(11,regula.IterationCount);
        var inverse=new Roots.DebugConvergency<double>(1e-15,30,log);
        Assert.True(Roots.V0_0_8.Numerical.FindRootInverseQuadratic(10d,0d,f,inverse).IsSuccess);
        Assert.Equal(0,inverse.IterationCount);
    }
}
