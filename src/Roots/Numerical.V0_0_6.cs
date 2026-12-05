using System.Numerics;
using Roots;
namespace Roots.V0_0_6 {


public static class Numerical
{
    public static IReadOnlyList<double> FindRootsEigen(IReadOnlyList<double> coefficients) => EigenCore.FindRoots(coefficients);
    public static void Hqr2(int size, global::Roots.Matrix h, global::Roots.Matrix v, double[] real, double[] imaginary) => EigenCore.Hqr2(size, h, v, real, imaginary);
    public static void Orthes(global::Roots.Matrix source, global::Roots.Matrix h, global::Roots.Matrix v) => EigenCore.Orthes(source, h, v);
    public static IReadOnlyList<SearchResult<T>> FindRootsSturm<T>(IReadOnlyList<T> coefficients, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => SturmCore<T>.Find(coefficients, convergence);
    public static SearchResult<T> FindRootSecant<T>(T first, T second, Func<T,T> f, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.Secant(first, second, f, convergence);
    public static SearchResult<T> FindRootNewtonRaphson<T>(T start, Func<T,T> f, Func<T,T> derivative, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.NewtonRaphson(start, f, derivative, convergence);
    public static SearchResult<T> FindRootBrent<T>(T a, T b, Func<T,T> f, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => BrentCore<T>.FindRoot(a, b, f, convergence);
    public static SearchResult<T> FindRootInverseQuadratic<T>(T a, T b, Func<T,T> f, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.InverseQuadratic(a, b, f, convergence);
    public static SearchResult<T> FindRootRegulaFalsi<T>(T a, T b, Func<T,T> f, Convergency<T> convergence) where T : IFloatingPointIeee754<T> => NumericalCore<T>.RegulaFalsi(a, b, f, convergence);
}


}
