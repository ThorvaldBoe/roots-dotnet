namespace Roots.Tests;

public sealed class PolynomialHelperParityTests
{
    [Fact]
    public void PolynomialValueAndDerivativeMatchPinnedRustFixtures()
    {
        var polynomial = new[] { 1d, -2d, 1d };
        Assert.Equal(1d, Roots.SturmCore<double>.Evaluate(polynomial, 0d));
        Assert.Equal(1d, Roots.SturmCore<double>.Evaluate(polynomial, 1d));
        Assert.Equal(3d, Roots.SturmCore<double>.Evaluate(polynomial, -1d));

        var atZero = Roots.SturmCore<double>.EvaluateWithDerivative(polynomial, 0d);
        Assert.Equal((1d, -2d), atZero);
        var atOne = Roots.SturmCore<double>.EvaluateWithDerivative(polynomial, 1d);
        Assert.Equal((1d, 3d), atOne);
        var atMinusOne = Roots.SturmCore<double>.EvaluateWithDerivative(polynomial, -1d);
        Assert.Equal((3d, -1d), atMinusOne);
    }

    [Fact]
    public void NormalizedPolynomialDerivativeCoefficientsMatchPinnedFixtures()
    {
        var degreeThree = Roots.SturmCore<double>.DerivativeCoefficients(new[] { 1d, -2d, 1d });
        Assert.InRange(Math.Abs(degreeThree[0] - 2d / 3d), 0d, 1e-15);
        Assert.InRange(Math.Abs(degreeThree[1] + 2d / 3d), 0d, 1e-15);

        var degreeFive = Roots.SturmCore<double>.DerivativeCoefficients(new[] { -2d, -3d, 4d, 0d, 0d });
        var expected = new[] { -8d / 5d, -9d / 5d, 8d / 5d, 0d };
        Assert.Equal(expected.Length, degreeFive.Length);
        for (var i = 0; i < expected.Length; i++)
            Assert.InRange(Math.Abs(degreeFive[i] - expected[i]), 0d, 1e-15);
    }
}
