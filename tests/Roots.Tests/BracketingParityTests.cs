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

        var secantPositive=new Roots.DebugConvergency<double>(1e-15,30,log);
        var positiveSecant=Roots.V0_0_6.Numerical.FindRootSecant(10d,0d,f,secantPositive);
        Assert.True(positiveSecant.IsSuccess);
        Assert.InRange(Math.Abs(positiveSecant.Value!-1d),0d,1e-15);
        Assert.Equal(12,secantPositive.IterationCount);

        var secantNegative=new Roots.DebugConvergency<double>(1e-15,30,log);
        var negativeSecant=Roots.V0_0_8.Numerical.FindRootSecant(-10d,0d,f,secantNegative);
        Assert.True(negativeSecant.IsSuccess);
        Assert.InRange(Math.Abs(negativeSecant.Value!+1d),0d,1e-15);
        Assert.Equal(12,secantNegative.IterationCount);

        var secantFlat=new Roots.DebugConvergency<double>(1e-15,30,log);
        var flatSecant=Roots.V0_0_6.Numerical.FindRootSecant(10d,-10d,f,secantFlat);
        Assert.Equal(Roots.SearchError.ZeroDerivative,flatSecant.Error);
        Assert.Equal(0,secantFlat.IterationCount);

        var regulaNegative=new Roots.DebugConvergency<double>(1e-15,30,log);
        var negativeRegula=Roots.V0_0_8.Numerical.FindRootRegulaFalsi(-10d,0d,f,regulaNegative);
        Assert.True(negativeRegula.IsSuccess);
        Assert.InRange(Math.Abs(negativeRegula.Value!+1d),0d,1e-15);
        Assert.Equal(11,regulaNegative.IterationCount);

        var regulaUnbracketed=new Roots.DebugConvergency<double>(1e-15,30,log);
        var failedRegula=Roots.V0_0_6.Numerical.FindRootRegulaFalsi(10d,20d,f,regulaUnbracketed);
        Assert.Equal(Roots.SearchError.NoBracketing,failedRegula.Error);
        Assert.Equal("Bracketing Error",failedRegula.Error!.Value.ToDisplayString());
        Assert.Equal(0,regulaUnbracketed.IterationCount);
    }
}
