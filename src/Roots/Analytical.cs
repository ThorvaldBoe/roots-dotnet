using System.Numerics;

namespace Roots {

/// <summary>Sorted, exact-unique real roots returned by an analytical solver.</summary>
public sealed class RootSet<T> where T : IFloatingPointIeee754<T>
{
    private readonly T[] _values;

    internal RootSet(IEnumerable<T> values)
    {
        _values = values.Distinct().Order().Take(4).ToArray();
    }

    public IReadOnlyList<T> Values => _values;
    public int Count => _values.Length;
    public T this[int index] => _values[index];

    internal RootSet<T> Add(T value) => new(_values.Append(value));
}

internal static class AnalyticalCore<T> where T : IFloatingPointIeee754<T>
{
    private static T C(int value) => T.CreateChecked(value);
    private static RootSet<T> Set(params T[] values) => new(values);

    internal static RootSet<T> Linear(T a1, T a0) =>
        a1 == T.Zero ? (a0 == T.Zero ? Set(T.Zero) : Set()) : Set(-a0 / a1);

    internal static RootSet<T> Quadratic(T a2, T a1, T a0)
    {
        if (a2 == T.Zero) return Linear(a1, a0);
        var discriminant = a1 * a1 - C(4) * a2 * a0;
        if (discriminant < T.Zero) return Set();
        var twiceA = C(2) * a2;
        if (discriminant == T.Zero) return Set(-a1 / twiceA);
        var squareRoot = T.Sqrt(discriminant);
        var sameSign = a1 < T.Zero ? -a1 + squareRoot : -a1 - squareRoot;
        var differentSign = a1 < T.Zero ? -a1 - squareRoot : -a1 + squareRoot;
        T x1, x2;
        if (T.Abs(sameSign) > T.Abs(twiceA))
        {
            var twiceA0 = C(2) * a0;
            if (T.Abs(differentSign) > T.Abs(twiceA))
                (x1, x2) = (twiceA0 / sameSign, twiceA0 / differentSign);
            else
                (x1, x2) = (twiceA0 / sameSign, sameSign / twiceA);
        }
        else
            (x1, x2) = (differentSign / twiceA, sameSign / twiceA);
        return Set(x1, x2);
    }

    internal static RootSet<T> CubicDepressed(T a1, T a0)
    {
        if (a1 == T.Zero) return Set(-T.Cbrt(a0));
        if (a0 == T.Zero) return Quadratic(T.One, T.Zero, a1).Add(T.Zero);
        var d = a0 * a0 / C(4) + a1 * a1 * a1 / C(27);
        if (d < T.Zero)
        {
            var a = T.Sqrt(-C(4) * a1 / C(3));
            var phi = T.Acos(-C(4) * a0 / (a * a * a)) / C(3);
            var offset = C(2) * T.Pi / C(3);
            return Set(a * T.Cos(phi), a * T.Cos(phi + offset), a * T.Cos(phi - offset));
        }
        var sqrtD = T.Sqrt(d);
        var halfA0 = a0 / C(2);
        var root = T.Cbrt(sqrtD - halfA0) - T.Cbrt(sqrtD + halfA0);
        return d == T.Zero ? Set(root, halfA0) : Set(root);
    }

    internal static RootSet<T> CubicNormalized(T a2, T a1, T a0)
    {
        var q = (C(3) * a1 - a2 * a2) / C(9);
        var r = (C(9) * a2 * a1 - C(27) * a0 - C(2) * a2 * a2 * a2) / C(54);
        var q3 = q * q * q;
        var d = q3 + r * r;
        var shift = a2 / C(3);
        if (d < T.Zero)
        {
            var phi = T.Acos(r / T.Sqrt(-q3)) / C(3);
            var factor = C(2) * T.Sqrt(-q);
            var offset = C(2) * T.Pi / C(3);
            return Set(factor * T.Cos(phi) - shift,
                factor * T.Cos(phi - offset) - shift,
                factor * T.Cos(phi + offset) - shift);
        }
        var sqrtD = T.Sqrt(d);
        var s = T.Cbrt(r + sqrtD);
        var t = T.Cbrt(r - sqrtD);
        if (s == t)
        {
            var pair = s + t;
            return pair == T.Zero ? Set(pair - shift) : Set(pair - shift, -pair / C(2) - shift);
        }
        return Set(s + t - shift);
    }

    internal static RootSet<T> Cubic(T a3, T a2, T a1, T a0)
    {
        if (a3 == T.Zero) return Quadratic(a2, a1, a0);
        if (a2 == T.Zero) return CubicDepressed(a1 / a3, a0 / a3);
        if (a3 == T.One) return CubicNormalized(a2, a1, a0);
        var b = a2 / a3;
        var c = a1 / a3;
        var d = a0 / a3;
        var p = c - b * b / C(3);
        var q = C(2) * b * b * b / C(27) - b * c / C(3) + d;
        return new RootSet<T>(CubicDepressed(p, q).Values.Select(x => x - b / C(3)));
    }

    internal static RootSet<T> Biquadratic(T a4, T a2, T a0)
    {
        if (a4 == T.Zero) return Quadratic(a2, T.Zero, a0);
        if (a0 == T.Zero) return Quadratic(a4, T.Zero, a2).Add(T.Zero);
        var roots = new List<T>();
        foreach (var x in Quadratic(a4, a2, a0).Values)
        {
            if (x > T.Zero) { var sq = T.Sqrt(x); roots.Add(-sq); roots.Add(sq); }
            else if (x == T.Zero) roots.Add(T.Zero);
        }
        return new RootSet<T>(roots);
    }

    internal static RootSet<T> QuarticDepressed(T a2, T a1, T a0)
    {
        if (a1 == T.Zero) return Biquadratic(T.One, a2, a0);
        if (a0 == T.Zero) return CubicNormalized(T.Zero, a2, a1).Add(T.Zero);
        var halfA1 = a1 / C(2);
        var resolvent = CubicNormalized(C(5) * a2 / C(2), C(2) * a2 * a2 - a0,
            (a2 * a2 * a2 - a2 * a0 - halfA1 * halfA1) / C(2));
        if (resolvent.Count == 0) return Set();
        var y = resolvent[resolvent.Count - 1];
        var a2Plus2y = a2 + C(2) * y;
        if (a2Plus2y <= T.Zero) return Set();
        var sq = T.Sqrt(a2Plus2y);
        var roots = Quadratic(T.One, sq, a2 + y - halfA1 / sq).Values
            .Concat(Quadratic(T.One, -sq, a2 + y + halfA1 / sq).Values);
        return new RootSet<T>(roots);
    }

    internal static RootSet<T> Quartic(T a4, T a3, T a2, T a1, T a0)
    {
        if (a4 == T.Zero) return Cubic(a3, a2, a1, a0);
        var b = a3 / a4; var c = a2 / a4; var d = a1 / a4; var e = a0 / a4;
        var b2 = b * b;
        var p = c - C(3) * b2 / C(8);
        var q = d - b * c / C(2) + b2 * b / C(8);
        var r = e - b2 * b2 * C(3) / C(256) + b2 * c / C(16) - b * d / C(4);
        return new RootSet<T>(QuarticDepressed(p, q, r).Values.Select(x => x - b / C(4)));
    }
}


}



