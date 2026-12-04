using System.Numerics;

namespace Roots {

public enum SearchError
{
    NoConvergency,
    NoBracketing,
    ZeroDerivative
}

public readonly struct SearchResult<T>
{
    private readonly T _value;
    private SearchResult(T value, SearchError? error) { _value = value; Error = error; }
    public bool IsSuccess => Error is null;
    public SearchError? Error { get; }
    public T Value => IsSuccess ? _value : throw new InvalidOperationException($"No value is available for failed result {Error}.");
    public static SearchResult<T> Success(T value) => new(value, null);
    public static SearchResult<T> Failure(SearchError error) => new(default!, error);
}

public static class SearchErrorExtensions
{
    public static string ToDisplayString(this SearchError error) => error switch
    {
        SearchError.NoConvergency => "Convergency Error",
        SearchError.NoBracketing => "Bracketing Error",
        SearchError.ZeroDerivative => "Zero Derivative Error",
        _ => throw new ArgumentOutOfRangeException(nameof(error))
    };
}

public interface Convergency<T> where T : IFloatingPointIeee754<T>
{
    bool IsRootFound(T y);
    bool IsConverged(T x1, T x2);
    bool IsIterationLimitReached(int iteration);
}

public sealed class SimpleConvergency<T>(T eps, int maxIterations) : Convergency<T>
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
    public bool IsConverged(Convergency<T> convergence) => convergence.IsConverged(Begin.X, End.X);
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

public sealed class Parabola<T>(T a, T b, T c) where T : IFloatingPointIeee754<T>
{
    public T A { get; } = a;
    public T B { get; } = b;
    public T C { get; } = c;

    public static Parabola<T> FromThreePoints(Sample<T> p1, Sample<T> p2, Sample<T> p3)
    {
        var denominator = (p1.X - p2.X) * (p1.X - p3.X) * (p2.X - p3.X);
        var qa = (p3.X * (p2.Y - p1.Y) + p2.X * (p1.Y - p3.Y) + p1.X * (p3.Y - p2.Y)) / denominator;
        var qb = (p1.X * p1.X * (p2.Y - p3.Y) + p3.X * p3.X * (p1.Y - p2.Y) + p2.X * p2.X * (p3.Y - p1.Y)) / denominator;
        var qc = (p2.X * p2.X * (p3.X * p1.Y - p1.X * p3.Y)
            + p2.X * (p1.X * p1.X * p3.Y - p3.X * p3.X * p1.Y)
            + p1.X * p3.X * (p3.X - p1.X) * p2.Y) / denominator;
        return new(qa, qb, qc);
    }
}

public sealed class DebugConvergency<T>(T epsilon, int maxIterations, TextWriter? writer = null) : Convergency<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly TextWriter _writer = writer ?? Console.Out;
    private int _iteration;
    public int IterationCount => _iteration;
    public void Reset() => _iteration = 0;
    public bool IsRootFound(T y) { _writer.WriteLine($"#{_iteration} check root {y:E15}"); return T.Abs(y) < T.Abs(epsilon); }
    public bool IsConverged(T x1, T x2) { _writer.WriteLine($"#{_iteration} check convergency {x1:E15}-{x2:E15}"); return T.Abs(x1 - x2) < T.Abs(epsilon); }
    public bool IsIterationLimitReached(int iteration) { _writer.WriteLine($"#{_iteration} check iteration limit {iteration}"); _iteration = iteration; return iteration >= maxIterations; }
}
internal static class NumericalCore<T> where T : IFloatingPointIeee754<T>
{
    internal static SearchResult<T> Secant(T first, T second, Func<T,T> f, Convergency<T> convergence)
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

    internal static SearchResult<T> NewtonRaphson(T start, Func<T,T> f, Func<T,T> derivative, Convergency<T> convergence)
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


    // Algorithm adapted from roots v0.0.8 src/numerical/brent.rs; see THIRD_PARTY_NOTICES.md for its upstream header discrepancy.
    internal static SearchResult<T> Brent(T first, T second, Func<T,T> f, Convergency<T> convergence)
    {
        var (a, ya, b, yb) = Arrange(first, f(first), second, f(second));
        if (ya * yb > T.Zero) return SearchResult<T>.Failure(SearchError.NoBracketing);
        var c = a; var yc = ya; var d = a; var useBisection = true; var iteration = 0;
        var two = T.CreateChecked(2); var three = T.CreateChecked(3); var four = T.CreateChecked(4);
        while (true)
        {
            if (convergence.IsRootFound(ya)) return SearchResult<T>.Success(a);
            if (convergence.IsRootFound(yb)) return SearchResult<T>.Success(b);
            if (convergence.IsConverged(a, b)) return SearchResult<T>.Success(c);
            var s = ya != yc && yb != yc
                ? a * yb * yc / ((ya-yb)*(ya-yc)) + b * ya * yc / ((yb-ya)*(yb-yc)) + c * ya * yb / ((yc-ya)*(yc-yb))
                : b - yb * (b-a) / (yb-ya);
            var cond1 = (s-b)*(s-(three*a+b)/four) > T.Zero;
            var cond2 = useBisection && T.Abs(s-b) >= T.Abs(b-c)/two;
            var cond3 = !useBisection && T.Abs(s-b) >= T.Abs(c-d)/two;
            var cond4 = useBisection && convergence.IsConverged(b,c);
            var cond5 = !useBisection && convergence.IsConverged(c,d);
            if (cond1 || cond2 || cond3 || cond4 || cond5) { s=(a+b)/two; useBisection=true; }
            else useBisection=false;
            var ys=f(s); d=c; c=b; yc=yb;
            if (ya*ys < T.Zero)
            {
                (a,ya,b,yb)=Arrange(a,f(a),s,ys);
            }
            else
            {
                (a,ya,b,yb)=Arrange(s,ys,b,f(b));
            }
            if (convergence.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }

    private static (T X, T Y, T U, T V) Arrange(T x,T y,T u,T v) => T.Abs(y)>T.Abs(v) ? (x,y,u,v) : (u,v,x,y);

    internal static SearchResult<T> InverseQuadratic(T a, T b, Func<T,T> f, Convergency<T> convergence)
    {
        var (x1,x2)=a>b?(b,a):(a,b);
        var first=new Sample<T>(x1,f(x1));
        if(convergence.IsRootFound(first.Y)) return SearchResult<T>.Success(first.X);
        var second=new Sample<T>(x2,f(x2));
        if(convergence.IsRootFound(second.Y)) return SearchResult<T>.Success(second.X);
        if(!first.IsBracketedWith(second)) return SearchResult<T>.Failure(SearchError.NoBracketing);
        var interval=new Interval<T>(first,second);
        var x3=interval.Middle();
        if(interval.IsConverged(convergence)) return SearchResult<T>.Success(x3);
        var sample3=new Sample<T>(x3,f(x3));
        if(convergence.IsRootFound(sample3.Y)) return SearchResult<T>.Success(sample3.X);
        var iteration=0;
        while(true)
        {
            var parabola=Parabola<T>.FromThreePoints(interval.Begin,interval.End,sample3);
            var roots=AnalyticalCore<T>.Quadratic(parabola.A,parabola.B,parabola.C);
            var found=false;
            foreach(var candidate in roots.Values) if(interval.Contains(candidate)){x3=candidate;found=true;break;}
            if(!found)x3=interval.Middle();
            sample3=new Sample<T>(x3,f(x3));
            if(convergence.IsRootFound(sample3.Y)) return SearchResult<T>.Success(sample3.X);
            if(sample3.IsBracketedWith(interval.Begin)) interval.End=sample3; else interval.Begin=sample3;
            if(interval.IsConverged(convergence)) return SearchResult<T>.Success(interval.Middle());
            if(convergence.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }
    internal static SearchResult<T> RegulaFalsi(T a, T b, Func<T,T> f, Convergency<T> convergence)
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
