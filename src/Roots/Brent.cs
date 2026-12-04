using System.Numerics;

namespace Roots;

// SPDX-License-Identifier: MIT
// Adapted from roots v0.0.8 src/numerical/brent.rs, Copyright 2015 Mikhail Vorotilov.
// That upstream file explicitly offers Apache-2.0 or MIT; this file follows the MIT option.
internal static class BrentCore<T> where T : IFloatingPointIeee754<T>
{    // Algorithm adapted from roots v0.0.8 src/numerical/brent.rs; see THIRD_PARTY_NOTICES.md for its upstream header discrepancy.
    internal static SearchResult<T> FindRoot(T first, T second, Func<T,T> f, Convergency<T> convergence)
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

}
