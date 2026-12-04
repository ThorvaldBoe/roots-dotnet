using System.Numerics;
using Roots;
namespace Roots.V0_0_6 {


public static class Numerical
{
    public static SearchResult<T> FindRootSecant<T>(T first, T second, Func<T,T> f, IConvergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.Secant(first, second, f, convergence);
    public static SearchResult<T> FindRootNewtonRaphson<T>(T start, Func<T,T> f, Func<T,T> derivative, IConvergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.NewtonRaphson(start, f, derivative, convergence);
    public static SearchResult<T> FindRootRegulaFalsi<T>(T a, T b, Func<T,T> f, IConvergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.RegulaFalsi(a, b, f, convergence);
}


}

