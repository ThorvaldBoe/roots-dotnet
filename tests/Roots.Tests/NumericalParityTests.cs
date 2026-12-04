namespace Roots.Tests;

public sealed class NumericalParityTests
{
    [Fact]
    public void SecantAndNewtonConvergeForBothBaselines()
    {
        Func<double, double> squareMinusOne = x => x * x - 1d;
        Func<double, double> derivative = x => 2d * x;
        var secant = Roots.V0_0_6.Numerical.FindRootSecant(10d, 0d, squareMinusOne, new Roots.SimpleConvergency<double>(1e-15, 30));
        var newton = Roots.V0_0_8.Numerical.FindRootNewtonRaphson(-10d, squareMinusOne, derivative, new Roots.SimpleConvergency<double>(1e-15, 30));
        Assert.True(secant.IsSuccess);
        Assert.True(newton.IsSuccess);
        Assert.InRange(Math.Abs(secant.Value! - 1d), 0d, 1e-15);
        Assert.InRange(Math.Abs(newton.Value! + 1d), 0d, 1e-15);
    }

    [Fact]
    public void IterativeMethodsPreserveFailureKinds()
    {
        Func<double, double> squarePlusOne = x => x * x + 1d;
        var noBracket = Roots.V0_0_8.Numerical.FindRootRegulaFalsi(-1d, 1d, squarePlusOne, new Roots.SimpleConvergency<double>(1e-12, 30));
        var flatSecant = Roots.V0_0_6.Numerical.FindRootSecant(-1d, 1d, x => x * x, new Roots.SimpleConvergency<double>(1e-12, 30));
        Assert.Equal(Roots.SearchError.NoBracketing, noBracket.Error);
        Assert.Equal(Roots.SearchError.ZeroDerivative, flatSecant.Error);
    }

    [Fact]
    public void IntervalUsesBracketedSecantOrBisectionMiddle()
    {
        var bracketed = new Roots.Interval<double>(new(0d, 1d), new(2d, -3d));
        var flat = new Roots.Interval<double>(new(-1d, 0d), new(1d, 0d));
        Assert.Equal(0.5d, bracketed.Middle());
        Assert.Equal(0d, flat.Middle());
        Assert.True(bracketed.Contains(1d));
        Assert.False(bracketed.Contains(3d));
    }
    [Fact]
    public void SearchErrorsRetainRustDisplayTextAndGuardMissingValues()
    {
        var result = Roots.SearchResult<double>.Failure(Roots.SearchError.NoBracketing);
        Assert.Equal("Bracketing Error", result.Error!.Value.ToDisplayString());
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }}
