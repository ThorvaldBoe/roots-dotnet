using System.Numerics;

namespace Roots;

internal static class SturmCore<T> where T : IFloatingPointIeee754<T>
{
    private abstract record SearchRegion;
    private sealed record WholeRegion : SearchRegion;
    private sealed record FirstRegion(Sample<T> End) : SearchRegion;
    private sealed record LastRegion(Sample<T> Begin) : SearchRegion;
    private sealed record MiddleRegion(Interval<T> Range) : SearchRegion;
    private enum Direction { Positive, Negative }

    internal static IReadOnlyList<SearchResult<T>> Find(IReadOnlyList<T> coefficients, Convergency<T> convergence)
    {
        return coefficients.Count switch
        {
            0 => Array.Empty<SearchResult<T>>(),
            1 => AnalyticalCore<T>.Linear(T.One, coefficients[0]).Values.Select(SearchResult<T>.Success).ToArray(),
            2 => AnalyticalCore<T>.Quadratic(T.One, coefficients[0], coefficients[1]).Values.Select(SearchResult<T>.Success).ToArray(),
            3 => AnalyticalCore<T>.Cubic(T.One, coefficients[0], coefficients[1], coefficients[2]).Values.Select(SearchResult<T>.Success).ToArray(),
            _ => FindHigher(coefficients, convergence)
        };
    }

    private static IReadOnlyList<SearchResult<T>> FindHigher(IReadOnlyList<T> p, Convergency<T> conv)
    {
        var derivative = DerivativeCoefficients(p);
        var regions = FindRootRegions(p, derivative, conv);
        if (regions.Error is SearchError regionError) return [SearchResult<T>.Failure(regionError)];
        var roots = new List<SearchResult<T>>();
        foreach (var region in regions.Regions!)
        {
            var narrowed = Narrow(region, p, derivative, conv);
            if (narrowed.IsSuccess)
                roots.Add(FindInBracket(p, narrowed.Value!, conv));
        }
        return roots;
    }

    internal static T Evaluate(IReadOnlyList<T> coefficients, T x)
    {
        var result = T.Zero;
        var power = T.One;
        for (var i = coefficients.Count - 1; i >= 0; i--)
        {
            result += coefficients[i] * power;
            power *= x;
        }
        return result + power;
    }

    internal static (T Value, T Derivative) EvaluateWithDerivative(IReadOnlyList<T> coefficients, T x)
    {
        var value = T.Zero; var derivative = T.Zero; var power = T.One; var derivativePower = T.Zero; var degree = T.Zero;
        for (var i = coefficients.Count - 1; i >= 0; i--)
        {
            value += coefficients[i] * power;
            derivative += coefficients[i] * degree * derivativePower;
            derivativePower = power;
            power *= x;
            degree += T.One;
        }
        return (value + power, derivative + degree * derivativePower);
    }

    internal static T[] DerivativeCoefficients(IReadOnlyList<T> p)
    {
        var result = p.Take(p.Count - 1).ToArray();
        var n = T.CreateChecked(p.Count); var multiplier = T.One;
        for (var i = result.Length - 1; i >= 0; i--)
        {
            result[i] = result[i] * multiplier / n;
            multiplier += T.One;
        }
        return result;
    }

    private static SearchResult<T> FindInBracket(IReadOnlyList<T> p, Interval<T> interval, Convergency<T> conv)
    {
        if (!interval.IsBracketed) return SearchResult<T>.Failure(SearchError.NoBracketing);
        var iteration = 0;
        while (true)
        {
            if (conv.IsRootFound(interval.Begin.Y)) return SearchResult<T>.Success(interval.Begin.X);
            if (conv.IsRootFound(interval.End.Y)) return SearchResult<T>.Success(interval.End.X);
            if (interval.IsConverged(conv)) return SearchResult<T>.Success(interval.Middle());
            var (value, derivative) = EvaluateWithDerivative(p, interval.Middle());
            var sample = new Sample<T>(interval.Middle(), value);
            if (derivative != T.Zero)
            {
                var candidate = sample.X - sample.Y / derivative;
                if (candidate >= interval.Begin.X && candidate <= interval.End.X)
                {
                    var candidateValue = Evaluate(p, candidate);
                    if (T.Abs(candidateValue) < T.Abs(sample.Y)) sample = new(candidate, candidateValue);
                }
            }
            if (interval.Begin.IsBracketedWith(sample)) interval.End = sample;
            else interval.Begin = sample;
            if (conv.IsIterationLimitReached(++iteration)) return SearchResult<T>.Failure(SearchError.NoConvergency);
        }
    }

    private static SearchResult<Interval<T>> InitialBracket(Sample<T> initial, Direction direction, IReadOnlyList<T> p, IReadOnlyList<T> derivative, Convergency<T> conv)
    {
        var positive = direction == Direction.Positive;
        var step = positive ? T.One : -T.One;
        var nextX = initial.X + step;
        var iteration = 0;
        while (true)
        {
            var next = new Sample<T>(nextX, Evaluate(p, nextX));
            if (next.IsBracketedWith(initial)) return SearchResult<Interval<T>>.Success(positive ? new(initial, next) : new(next, initial));
            var derivativeValue = Evaluate(derivative, nextX);
            if (derivativeValue > T.Zero)
            {
                nextX -= next.Y / derivativeValue;
                next = new Sample<T>(nextX, Evaluate(p, nextX));
                if (next.IsBracketedWith(initial)) return SearchResult<Interval<T>>.Success(positive ? new(initial, next) : new(next, initial));
            }
            step *= T.CreateChecked(2);
            nextX += step;
            if (conv.IsIterationLimitReached(++iteration)) return SearchResult<Interval<T>>.Failure(SearchError.NoConvergency);
        }
    }

    private static SearchResult<Interval<T>> Narrow(SearchRegion region, IReadOnlyList<T> p, IReadOnlyList<T> derivative, Convergency<T> conv)
    {
        switch (region)
        {
            case WholeRegion:
            {
                var zero = new Sample<T>(T.Zero, Evaluate(p, T.Zero));
                return Narrow(zero.Y > T.Zero ? new FirstRegion(zero) : new LastRegion(zero), p, derivative, conv);
            }
            case FirstRegion first:
                return InitialBracket(first.End, Direction.Negative, p, derivative, conv);
            case LastRegion last:
                return InitialBracket(last.Begin, Direction.Positive, p, derivative, conv);
            case MiddleRegion middle:
            {
                var interval = middle.Range;
                if (!interval.IsBracketed) return SearchResult<Interval<T>>.Failure(SearchError.NoBracketing);
                var x = interval.Begin.Y == interval.End.Y
                    ? (interval.Begin.X + interval.End.X) / T.CreateChecked(2)
                    : interval.Begin.X - interval.Begin.Y * (interval.End.X - interval.Begin.X) / (interval.End.Y - interval.Begin.Y);
                var sample = new Sample<T>(x, Evaluate(p, x));
                var slope = Evaluate(derivative, x);
                if (slope != T.Zero)
                {
                    var candidate = sample.X - sample.Y / slope;
                    if (candidate >= interval.Begin.X && candidate <= interval.End.X)
                        sample = new(candidate, Evaluate(p, candidate));
                }
                return interval.Begin.IsBracketedWith(sample)
                    ? SearchResult<Interval<T>>.Success(new(interval.Begin, sample))
                    : SearchResult<Interval<T>>.Success(new(sample, interval.End));
            }
            default: throw new InvalidOperationException("Unknown search region.");
        }
    }

    private static (List<SearchRegion>? Regions, SearchError? Error) FindRootRegions(IReadOnlyList<T> p, IReadOnlyList<T> derivative, Convergency<T> conv)
    {
        var result = new List<SearchRegion>();
        var criticalPoints = Find(derivative, conv).Where(r => r.IsSuccess).Select(r => r.Value!).ToArray();
        var symmetric = p.Count % 2 == 0;
        var expectPositive = !symmetric;
        SearchRegion previous = new WholeRegion();
        foreach (var x in criticalPoints)
        {
            var sample = new Sample<T>(x, Evaluate(p, x));
            if ((expectPositive && sample.Y >= T.Zero) || (!expectPositive && sample.Y < T.Zero))
            {
                if (previous is WholeRegion) result.Add(new FirstRegion(sample));
                else if (previous is FirstRegion first) result.Add(new MiddleRegion(new(first.End, sample)));
                else return (null, SearchError.NoBracketing);
                expectPositive = !expectPositive;
            }
            previous = new FirstRegion(sample);
        }
        if (previous is WholeRegion)
        {
            if (!symmetric) result.Add(new WholeRegion());
        }
        else if (previous is FirstRegion last && last.End.X < T.Zero) result.Add(new LastRegion(last.End));
        else if (previous is not FirstRegion) return (null, SearchError.NoBracketing);
        return (result, null);
    }
}
