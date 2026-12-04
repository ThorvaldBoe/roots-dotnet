using System.Numerics;

namespace Roots {

public enum SearchError
{
    NoConvergency,
    NoBracketing,
    ZeroDerivative
}

public readonly record struct SearchResult<T>(T? Value, SearchError? Error)
{
    public bool IsSuccess => Error is null;
    public static SearchResult<T> Success(T value) => new(value, null);
    public static SearchResult<T> Failure(SearchError error) => new(default, error);
}

public interface IConvergency<T> where T : IFloatingPointIeee754<T>
{
    bool IsRootFound(T y);
    bool IsConverged(T x1, T x2);
    bool IsIterationLimitReached(int iteration);
}

public sealed class SimpleConvergency<T>(T eps, int maxIterations) : IConvergency<T>
    where T : IFloatingPointIeee754<T>
{
    public T Epsilon { get; set; } = eps;
    public int MaxIterations { get; set; } = maxIterations;
    public bool IsRootFound(T y) => T.Abs(y) < T.Abs(Epsilon);
    public bool IsConverged(T x1, T x2) => T.Abs(x1 - x2) < T.Abs(Epsilon);
    public bool IsIterationLimitReached(int iteration) => iteration >= MaxIterations;
}

public sealed class Sample<T>(T x, T y) where T : IFloatingPointIeee754<T>
{
    public T X { get; } = x;
    public T Y { get; } = y;
    public bool IsBracketedWith(Sample<T> other) => Y * other.Y <= T.Zero;
}

public sealed class Interval<T>(Sample<T> begin, Sample<T> end) where T : IFloatingPointIeee754<T>
{
    public Sample<T> Begin { get; set; } = begin;
    public Sample<T> End { get; set; } = end;
    public bool IsBracketed => Begin.IsBracketedWith(End);
    public bool Contains(T x) => x >= Begin.X && x <= End.X;
    public T Middle()
    {
        var width = End.X - Begin.X;
        if (IsBracketed && Begin.Y != End.Y)
        {
            var shift = -Begin.Y * width / (End.Y - Begin.Y);
            shift = T.Max(width / T.CreateChecked(27), T.Min(shift, width * T.CreateChecked(26) / T.CreateChecked(27)));
            return Begin.X + shift;
        }
        return (Begin.X + End.X) / T.CreateChecked(2);
    }
}

internal static class NumericalCore<T> where T : IFloatingPointIeee754<T>
{
    internal static SearchResult<T> Secant(T first, T second, Func<T,T> f, IConvergency<T> convergence)
    {
        var x1 = first; var y1 = f(x1);
        if (convergence.IsRootFound(y1)) return SearchResult<T>.Success(x1);
        var x2 = second; var y2 = f(x2);
        if (convergence.IsRootFound(y2)) return SearchResult<T>.Success(x2);
        var iteration = 0;
        while (true)
        {
            if (convergence.IsRootFound(y1 - y2)) return SearchResult<T>.Failure(SearchError.ZeroDerivative);
            var x = x2 - y2 * (x2 - x1) / (y2 - y1);
            if (convergence.IsConverged(x, x2)) return SearchResult<T>.Success(x);
            var y = f(x);
            if (convergence.IsRootFound(y)) return SearchResult<T>.Success(x);
            (x1, y1, x2, y2) = (x2, y2, x, y);
            if (convergence.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }

    internal static SearchResult<T> NewtonRaphson(T start, Func<T,T> f, Func<T,T> derivative, IConvergency<T> convergence)
    {
        var x = start; var iteration = 0;
        while (true)
        {
            var y = f(x); var d = derivative(x);
            if (convergence.IsRootFound(y)) return SearchResult<T>.Success(x);
            if (convergence.IsRootFound(d))
            {
                if (iteration == 0) { x += T.One; iteration++; continue; }
                return SearchResult<T>.Failure(SearchError.ZeroDerivative);
            }
            var next = x - y / d;
            if (convergence.IsConverged(x, next)) return SearchResult<T>.Success(next);
            x = next;
            if (convergence.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }

    internal static SearchResult<T> RegulaFalsi(T a, T b, Func<T,T> f, IConvergency<T> convergence)
    {
        var (x1Initial, x2Initial) = a > b ? (b, a) : (a, b);
        var x1 = x1Initial; var x2 = x2Initial;
        var y1 = f(x1); if (convergence.IsRootFound(y1)) return SearchResult<T>.Success(x1);
        var y2 = f(x2); if (convergence.IsRootFound(y2)) return SearchResult<T>.Success(x2);
        if (y1 * y2 > T.Zero) return SearchResult<T>.Failure(SearchError.NoBracketing);
        var edge = 0; var iteration = 0;
        while (true)
        {
            var x = (x1 * y2 - x2 * y1) / (y2 - y1);
            if (convergence.IsConverged(x1, x2)) return SearchResult<T>.Success(x);
            var y = f(x);
            if (convergence.IsRootFound(y)) return SearchResult<T>.Success(x);
            if (y * y1 > T.Zero)
            {
                x1 = x; y1 = y;
                if (edge == 1) y2 /= T.CreateChecked(2);
                edge = 1;
            }
            else if (y * y2 > T.Zero)
            {
                x2 = x; y2 = y;
                if (edge == 2) y1 /= T.CreateChecked(2);
                edge = 2;
            }
            else return SearchResult<T>.Success(x);
            if (convergence.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }
}


}

