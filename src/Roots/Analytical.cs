using System.Numerics;

namespace Roots {

public enum RootCount { No, One, Two, Three, Four }

/// <summary>Sorted, exact-unique real roots returned by an analytical solver.</summary>
public sealed class Roots<T> where T : IFloatingPointIeee754<T>
{
    private readonly T[] _values;

    internal Roots(IEnumerable<T> values)
    {
        _values = values.Distinct().Order().Take(4).ToArray();
    }

    public IReadOnlyList<T> Values => _values;
    public int Count => _values.Length;
    public RootCount Kind => Count switch { 0 => RootCount.No, 1 => RootCount.One, 2 => RootCount.Two, 3 => RootCount.Three, _ => RootCount.Four };
    public static Roots<T> Empty => new(Array.Empty<T>());
    public static Roots<T> Single(T value) => new(new[] { value });
    public T this[int index] => _values[index];

    public Roots<T> AddNewRoot(T value)
    {
        if (_values.Contains(value)) return this;
        if (_values.Length == 4) throw new InvalidOperationException("Cannot add root");
        return new(_values.Append(value));
    }
}

internal static class AnalyticalCore<T> where T : IFloatingPointIeee754<T>
{
    private static T C(int value) => T.CreateChecked(value);
    private static T Cbrt(T value) => value < T.Zero ? -T.Pow(-value, T.One / C(3)) : T.Pow(value, T.One / C(3));
    private static Roots<T> Set(params T[] values) => new(values);

    internal static Roots<T> Linear(T a1, T a0) =>
        a1 == T.Zero ? (a0 == T.Zero ? Set(T.Zero) : Set()) : Set(-a0 / a1);

    internal static Roots<T> Quadratic(T a2, T a1, T a0)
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

    internal static Roots<T> CubicDepressed(T a1, T a0)
    {
        if (a1 == T.Zero) return Set(-Cbrt(a0));
        if (a0 == T.Zero) return Quadratic(T.One, T.Zero, a1).AddNewRoot(T.Zero);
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
        var root = Cbrt(sqrtD - halfA0) - Cbrt(sqrtD + halfA0);
        return d == T.Zero ? Set(root, halfA0) : Set(root);
    }

    internal static Roots<T> CubicNormalized(T a2, T a1, T a0)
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
        var s = Cbrt(r + sqrtD);
        var t = Cbrt(r - sqrtD);
        if (s == t)
        {
            var pair = s + t;
            return pair == T.Zero ? Set(pair - shift) : Set(pair - shift, -pair / C(2) - shift);
        }
        return Set(s + t - shift);
    }

    internal static Roots<T> Cubic(T a3,T a2,T a1,T a0)
    {
        if(a3==T.Zero) return Quadratic(a2,a1,a0);
        if(a2==T.Zero) return CubicDepressed(a1/a3,a0/a3);
        if(a3==T.One) return CubicNormalized(a2,a1,a0);
        var c2=C(2); var c3=C(3); var c4=C(4); var c9=C(9); var c18=C(18); var c27=C(27);
        var d=c18*a3*a2*a1*a0-c4*a2*a2*a2*a0+a2*a2*a1*a1-c4*a3*a1*a1*a1-c27*a3*a3*a0*a0;
        var d0=a2*a2-c3*a3*a1;
        var d1=c2*a2*a2*a2-c9*a3*a2*a1+c27*a3*a3*a0;
        if(d<T.Zero)
        {
            var squareRoot=T.Sqrt(-c27*a3*a3*d);
            var cube=Cbrt((d1<T.Zero?d1-squareRoot:d1+squareRoot)/c2);
            return Set(-(a2+cube+d0/cube)/(c3*a3));
        }
        if(d==T.Zero)
        {
            if(d0==T.Zero) return Set(-a2/(a3*c3));
            return Set((c9*a3*a0-a2*a1)/(d0*c2),(c4*a3*a2*a1-c9*a3*a3*a0-a2*a2*a2)/(a3*d0));
        }
        var c3Imag=T.Sqrt(c27*a3*a3*d)/c2;
        var c3Real=d1/c2;
        var c3Module=T.Sqrt(c3Imag*c3Imag+c3Real*c3Real);
        var c3Phase=c2*T.Atan(c3Imag/(c3Real+c3Module));
        var cModule=Cbrt(c3Module);
        var cPhase=c3Phase/c3;
        var cReal=cModule*T.Cos(cPhase);
        var cImag=cModule*T.Sin(cPhase);
        var x0=-(a2+cReal+(d0*cReal)/(cModule*cModule))/(c3*a3);
        var eReal=-T.One/c2;
        var eImag=T.Sqrt(c3)/c2;
        var c1Real=cReal*eReal-cImag*eImag;
        var c1Imag=cReal*eImag+cImag*eReal;
        var x1=-(a2+c1Real+(d0*c1Real)/(c1Real*c1Real+c1Imag*c1Imag))/(c3*a3);
        var c2Real=c1Real*eReal-c1Imag*eImag;
        var c2Imag=c1Real*eImag+c1Imag*eReal;
        var x2=-(a2+c2Real+(d0*c2Real)/(c2Real*c2Real+c2Imag*c2Imag))/(c3*a3);
        return Set(x0,x1,x2);
    }
    internal static Roots<T> Biquadratic(T a4, T a2, T a0)
    {
        if (a4 == T.Zero) return Quadratic(a2, T.Zero, a0);
        if (a0 == T.Zero) return Quadratic(a4, T.Zero, a2).AddNewRoot(T.Zero);
        var roots = new List<T>();
        foreach (var x in Quadratic(a4, a2, a0).Values)
        {
            if (x > T.Zero) { var sq = T.Sqrt(x); roots.Add(-sq); roots.Add(sq); }
            else if (x == T.Zero) roots.Add(T.Zero);
        }
        return new Roots<T>(roots);
    }

    internal static Roots<T> QuarticDepressed(T a2, T a1, T a0)
    {
        if (a1 == T.Zero) return Biquadratic(T.One, a2, a0);
        if (a0 == T.Zero) return CubicNormalized(T.Zero, a2, a1).AddNewRoot(T.Zero);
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
        return new Roots<T>(roots);
    }

    internal static Roots<T> Quartic06(T a4,T a3,T a2,T a1,T a0) => QuarticByBaseline(a4,a3,a2,a1,a0,false);
    internal static Roots<T> Quartic08(T a4,T a3,T a2,T a1,T a0) => QuarticByBaseline(a4,a3,a2,a1,a0,true);

    private static Roots<T> QuarticByBaseline(T a4,T a3,T a2,T a1,T a0,bool baseline08)
    {
        if(a4==T.Zero) return Cubic(a3,a2,a1,a0);
        if(a0==T.Zero) return Cubic(a4,a3,a2,a1).AddNewRoot(T.Zero);
        if(a1==T.Zero && a3==T.Zero) return Biquadratic(a4,a2,a0);
        var c3=C(3); var c4=C(4); var c6=C(6); var c8=C(8); var c9=C(9); var c10=C(10); var c12=C(12); var c16=C(16); var c18=C(18); var c27=C(27); var c64=C(64); var c72=C(72); var c80=C(80); var c128=C(128); var c144=C(144); var c192=C(192); var c256=C(256);
        var discriminant = a4*a0*a4*(c256*a4*a0*a0+a1*(c144*a2*a1-c192*a3*a0))
            + a4*a0*a2*a2*(c16*a2*a2-c80*a3*a1-c128*a4*a0)
            + a3*a3*(a4*a0*(c144*a2*a0-c6*a1*a1)+(a0*(c18*a3*a2*a1-c27*a3*a3*a0-c4*a2*a2*a2)+a1*a1*(a2*a2-c4*a3*a1)))
            + a4*a1*a1*(c18*a3*a2*a1-c27*a4*a1*a1-c4*a2*a2*a2);
        var pp=c8*a4*a2-c3*a3*a3;
        var rr=a3*a3*a3+c8*a4*a4*a1-c4*a4*a3*a2;
        var delta0=a2*a2-c3*a3*a1+c12*a4*a0;
        var dd=c64*a4*a4*a4*a0-c16*a4*a4*a2*a2+c16*a4*a3*a3*a2-c16*a4*a4*a3*a1-c3*a3*a3*a3*a3;
        if(discriminant==T.Zero)
        {
            var triple=delta0==T.Zero; var quadruple=triple&&dd==T.Zero;
            var noRoots=dd==T.Zero&&pp>T.Zero&&rr==T.Zero;
            if(quadruple) return new Roots<T>(new[]{-a3/(c4*a4)});
            if(triple)
            {
                var x0=(-c72*a4*a4*a0+c10*a4*a2*a2-c3*a3*a3*a2)/(c9*(c8*a4*a4*a1-c4*a4*a3*a2+a3*a3*a3));
                return new Roots<T>(new[]{x0,-(a3/a4+c3*x0)});
            }
            if(noRoots) return new Roots<T>(Array.Empty<T>());
            return QuarticViaDepressed(a4,a3,a2,a1,a0,pp,rr,dd);
        }
        var noRealRoots=baseline08 ? discriminant>T.Zero&&(pp>T.Zero||dd>T.Zero) : pp>T.Zero||dd>T.Zero;
        return noRealRoots ? new Roots<T>(Array.Empty<T>()) : QuarticViaDepressed(a4,a3,a2,a1,a0,pp,rr,dd);
    }

    private static Roots<T> QuarticViaDepressed(T a4,T a3,T a2,T a1,T a0,T pp,T rr,T dd)
    {
        var c3=C(3); var c4=C(4); var c8=C(8); var c12=C(12); var c16=C(16); var c256=C(256);
        var a4sq=a4*a4; var a4cube=a4sq*a4; var a4fourth=a4sq*a4sq;
        var p=pp/(c8*a4sq);
        var q=rr/(c8*a4cube);
        var r=(dd+c16*a4sq*(c12*a0*a4-c3*a1*a3+a2*a2))/(c256*a4fourth);
        var shift=a3/(c4*a4);
        return new Roots<T>(QuarticDepressed(p,q,r).Values.Select(y=>y-shift));
    }
    internal static Roots<T> Quartic(T a4, T a3, T a2, T a1, T a0)
    {
        if (a4 == T.Zero) return Cubic(a3, a2, a1, a0);
        var b = a3 / a4; var c = a2 / a4; var d = a1 / a4; var e = a0 / a4;
        var b2 = b * b;
        var p = c - C(3) * b2 / C(8);
        var q = d - b * c / C(2) + b2 * b / C(8);
        var r = e - b2 * b2 * C(3) / C(256) + b2 * c / C(16) - b * d / C(4);
        return new Roots<T>(QuarticDepressed(p, q, r).Values.Select(x => x - b / C(4)));
    }
}


}
