using System.Numerics;
using Roots;

namespace Roots.V0_0_6 {


/// <summary>Analytical real-root solvers matching roots 0.0.6.</summary>
public static class Analytical
{
    public static global::Roots.Roots<T> FindRootsLinear<T>(T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.Linear(a1, a0);
    public static global::Roots.Roots<T> FindRootsQuadratic<T>(T a2, T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.Quadratic(a2, a1, a0);
    public static global::Roots.Roots<T> FindRootsCubicDepressed<T>(T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.CubicDepressed(a1, a0);
    public static global::Roots.Roots<T> FindRootsCubicNormalized<T>(T a2, T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.CubicNormalized(a2, a1, a0);
    public static global::Roots.Roots<T> FindRootsCubic<T>(T a3, T a2, T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.Cubic(a3, a2, a1, a0);
    public static global::Roots.Roots<T> FindRootsBiquadratic<T>(T a4, T a2, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.Biquadratic(a4, a2, a0);
    public static global::Roots.Roots<T> FindRootsQuarticDepressed<T>(T a2, T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.QuarticDepressed(a2, a1, a0);
    public static global::Roots.Roots<T> FindRootsQuartic<T>(T a4, T a3, T a2, T a1, T a0) where T : IFloatingPointIeee754<T> => AnalyticalCore<T>.Quartic06(a4, a3, a2, a1, a0);
}


}
