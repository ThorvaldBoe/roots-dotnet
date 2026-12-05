namespace Roots;

// JAMA-derived companion-matrix eigenvalue method. See THIRD_PARTY_NOTICES.md for provenance.
public sealed class Matrix(int size)
{
    internal int Size { get; } = size;
    private readonly double[,] _data = new double[size, size];
    public double this[int row, int column] { get => _data[row, column]; set => _data[row, column] = value; }

    public override string ToString()
    {
        var text = new System.Text.StringBuilder("{");
        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < Size; column++)
                text.Append(this[column, row].ToString("F3", System.Globalization.CultureInfo.InvariantCulture)).Append(' ');
            text.Append('\n');
        }
        return text.Append('}').ToString();
    }
}

internal static class EigenCore
{
    private static (double Real, double Imaginary) ComplexDivide(double xr, double xi, double yr, double yi)
    {
        double ratio, denominator;
        if (Math.Abs(yr) > Math.Abs(yi))
        {
            ratio = yi / yr; denominator = yr + ratio * yi;
            return ((xr + ratio * xi) / denominator, (xi - ratio * xr) / denominator);
        }
        ratio = yr / yi; denominator = yi + ratio * yr;
        return ((ratio * xr + xi) / denominator, (ratio * xi - xr) / denominator);
    }

    internal static IReadOnlyList<double> FindRoots(IReadOnlyList<double> coefficients)
    {
        var n = coefficients.Count;
        if (n == 0) return Array.Empty<double>();
        var matrix = new Matrix(n);
        for (var i = 0; i < n - 1; i++) matrix[i + 1, i] = 1d;
        for (var i = 0; i < n; i++) matrix[i, n - 1] = -coefficients[i];
        var h = new Matrix(n); var v = new Matrix(n);
        var real = new double[n]; var imaginary = new double[n];
        for (var i = 0; i < n; i++) for (var j = 0; j < n; j++) h[i, j] = matrix[i, j];
        Orthes(matrix, h, v);
        Hqr2(n, h, v, real, imaginary);
        var roots = new List<double>();
        for (var i = 0; i < n; i++) if (imaginary[i] * imaginary[i] == 0d) roots.Add(real[i]);
        return roots;
    }

    internal static void Hqr2(int nInput, Matrix h, Matrix v, double[] d, double[] e)
    {
        var nn = nInput; var n = nn - 1; const int low = 0; var high = nn - 1;
        var eps = Math.Pow(2d, -52d); var exshift = 0d;
        var p = 0d; var q = 0d; var r = 0d; var s = 0d; var z = 0d;
        double t, w, x, y;
        var norm = 0d;
        for (var i = 0; i < nn; i++)
        {
            if (i < low || i > high) { d[i] = h[i, i]; e[i] = 0d; }
            for (var j = Math.Max(i - 1, 0); j < nn; j++) norm += Math.Abs(h[i, j]);
        }
        var iteration = 0;
        while (n >= low)
        {
            var l = n;
            while (l > low)
            {
                s = Math.Abs(h[l - 1, l - 1]) + Math.Abs(h[l, l]);
                if (s == 0d) s = norm;
                if (Math.Abs(h[l, l - 1]) < eps * s) break;
                l--;
            }
            if (l == n)
            {
                h[n, n] += exshift; d[n] = h[n, n]; e[n] = 0d; n--; iteration = 0;
            }
            else if (l == n - 1)
            {
                w = h[n, n - 1] * h[n - 1, n];
                p = (h[n - 1, n - 1] - h[n, n]) / 2d;
                q = p * p + w; z = Math.Sqrt(Math.Abs(q));
                h[n, n] += exshift; h[n - 1, n - 1] += exshift; x = h[n, n];
                if (q >= 0d)
                {
                    z = p >= 0d ? p + z : p - z;
                    d[n - 1] = x + z; d[n] = d[n - 1];
                    if (z != 0d) d[n] = x - w / z;
                    e[n - 1] = 0d; e[n] = 0d;
                    x = h[n, n - 1]; s = Math.Abs(x) + Math.Abs(z); p = x / s; q = z / s;
                    r = Math.Sqrt(p * p + q * q); p /= r; q /= r;
                    for (var j = n - 1; j < nn; j++)
                    {
                        z = h[n - 1, j]; h[n - 1, j] = q * z + p * h[n, j]; h[n, j] = q * h[n, j] - p * z;
                    }
                    for (var i = 0; i <= n; i++)
                    {
                        z = h[i, n - 1]; h[i, n - 1] = q * z + p * h[i, n]; h[i, n] = q * h[i, n] - p * z;
                    }
                    for (var i = low; i <= high; i++)
                    {
                        z = v[i, n - 1]; v[i, n - 1] = q * z + p * v[i, n]; v[i, n] = q * v[i, n] - p * z;
                    }
                }
                else
                {
                    d[n - 1] = x + p; d[n] = x + p; e[n - 1] = z; e[n] = -z;
                }
                n -= 2; iteration = 0;
            }
            else
            {
                x = h[n, n]; y = 0d; w = 0d;
                if (l < n) { y = h[n - 1, n - 1]; w = h[n, n - 1] * h[n - 1, n]; }
                if (iteration == 10)
                {
                    exshift += x;
                    for (var i = low; i <= n; i++) h[i, i] -= x;
                    s = Math.Abs(h[n, n - 1]) + Math.Abs(h[n - 1, n - 2]);
                    y = .75d * s; x = y; w = -.4375d * s * s;
                }
                if (iteration == 30)
                {
                    s = (y - x) / 2d; s = s * s + w;
                    if (s > 0d)
                    {
                        s = Math.Sqrt(s); if (y < x) s = -s;
                        s = x - w / ((y - x) / 2d + s);
                        for (var i = low; i <= n; i++) h[i, i] -= s;
                        exshift += s; x = .964d; y = x; w = y;
                    }
                }
                iteration++;
                var m = n - 2;
                while (m >= l)
                {
                    z = h[m, m]; r = x - z; s = y - z;
                    p = (r * s - w) / h[m + 1, m] + h[m, m + 1];
                    q = h[m + 1, m + 1] - z - r - s; r = h[m + 2, m + 1];
                    s = Math.Abs(p) + Math.Abs(q) + Math.Abs(r); p /= s; q /= s; r /= s;
                    if (m == l) break;
                    if (Math.Abs(h[m, m - 1]) * (Math.Abs(q) + Math.Abs(r)) < eps * Math.Abs(p) * (Math.Abs(h[m - 1, m - 1]) + Math.Abs(z) + Math.Abs(h[m + 1, m + 1]))) break;
                    m--;
                }
                for (var i = m + 2; i <= n; i++) { h[i, i - 2] = 0d; if (i > m + 2) h[i, i - 3] = 0d; }
                for (var k = m; k <= n - 1; k++)
                {
                    var notLast = k != n - 1;
                    if (k != m)
                    {
                        p = h[k, k - 1]; q = h[k + 1, k - 1]; r = notLast ? h[k + 2, k - 1] : 0d;
                        x = Math.Abs(p) + Math.Abs(q) + Math.Abs(r);
                        if (x == 0d) continue;
                        p /= x; q /= x; r /= x;
                    }
                    s = Math.Sqrt(p * p + q * q + r * r); if (p < 0d) s = -s;
                    if (s != 0d)
                    {
                        if (k != m) h[k, k - 1] = -s * x;
                        else if (l != m) h[k, k - 1] = -h[k, k - 1];
                        p += s; x = p / s; y = q / s; z = r / s; q /= p; r /= p;
                        for (var j = k; j < nn; j++)
                        {
                            p = h[k, j] + q * h[k + 1, j];
                            if (notLast) { p += r * h[k + 2, j]; h[k + 2, j] -= p * z; }
                            h[k, j] -= p * x; h[k + 1, j] -= p * y;
                        }
                        for (var i = 0; i <= Math.Min(n, k + 3); i++)
                        {
                            p = x * h[i, k] + y * h[i, k + 1];
                            if (notLast) { p += z * h[i, k + 2]; h[i, k + 2] -= p * r; }
                            h[i, k] -= p; h[i, k + 1] -= p * q;
                        }
                        for (var i = low; i <= high; i++)
                        {
                            p = x * v[i, k] + y * v[i, k + 1];
                            if (notLast) { p += z * v[i, k + 2]; v[i, k + 2] -= p * r; }
                            v[i, k] -= p; v[i, k + 1] -= p * q;
                        }
                    }
                }
            }
        }

        if (norm == 0d) return;
        n = nn - 1;
        while (n >= 0)
        {
            p = d[n]; q = e[n];
            if (q == 0d)
            {
                var l = n; h[n, n] = 1d;
                for (var i = n - 1; i >= 0; i--)
                {
                    w = h[i, i] - p; r = 0d;
                    for (var j = l; j <= n; j++) r += h[i, j] * h[j, n];
                    if (e[i] < 0d) { z = w; s = r; }
                    else
                    {
                        l = i;
                        if (e[i] == 0d)
                        {
                            h[i, n] = w != 0d ? -r / w : -r / (eps * norm);
                        }
                        else
                        {
                            x = h[i, i + 1]; y = h[i + 1, i];
                            q = (d[i] - p) * (d[i] - p) + e[i] * e[i]; t = (x * s - z * r) / q;
                            h[i, n] = t;
                            h[i + 1, n] = Math.Abs(x) > Math.Abs(z) ? (-r - w * t) / x : (-s - y * t) / z;
                        }
                        t = h[i, n];
                        if (Math.Abs(eps * t) * t > 1d) for (var j = i; j <= n; j++) h[j, n] /= t;
                    }
                }
            }
            else if (q < 0d)
            {
                var l = n - 1;
                if (Math.Abs(h[n, n - 1]) > Math.Abs(h[n - 1, n]))
                {
                    h[n - 1, n - 1] = q / h[n, n - 1]; h[n - 1, n] = -(h[n, n] - p) / h[n, n - 1];
                }
                else
                {
                    var div = ComplexDivide(0d, -h[n - 1, n], h[n - 1, n - 1] - p, q);
                    h[n - 1, n - 1] = div.Real; h[n - 1, n] = div.Imaginary;
                }
                h[n, n - 1] = 0d; h[n, n] = 1d;
                for (var i = n - 2; i >= 0; i--)
                {
                    var ra = 0d; var sa = 0d;
                    for (var j = l; j <= n; j++) { ra += h[i, j] * h[j, n - 1]; sa += h[i, j] * h[j, n]; }
                    w = h[i, i] - p;
                    if (e[i] < 0d) { z = w; r = ra; s = sa; }
                    else
                    {
                        l = i;
                        if (e[i] == 0d)
                        {
                            var div = ComplexDivide(-ra, -sa, w, q); h[i, n - 1] = div.Real; h[i, n] = div.Imaginary;
                        }
                        else
                        {
                            x = h[i, i + 1]; y = h[i + 1, i];
                            var vr = (d[i] - p) * (d[i] - p) + e[i] * e[i] - q * q;
                            var vi = (d[i] - p) * 2d * q;
                            if (vr == 0d && vi == 0d) vr = eps * norm * Math.Abs(Math.Abs(w) + Math.Abs(q) + Math.Abs(x) + Math.Abs(y) + Math.Abs(z));
                            var div = ComplexDivide(x * r - z * ra + q * sa, x * s - z * sa - q * ra, vr, vi);
                            h[i, n - 1] = div.Real; h[i, n] = div.Imaginary;
                            if (Math.Abs(x) > Math.Abs(z) + Math.Abs(q))
                            {
                                h[i + 1, n - 1] = (-ra - w * h[i, n - 1] + q * h[i, n]) / x;
                                h[i + 1, n] = (-sa - w * h[i, n] - q * h[i, n - 1]) / x;
                            }
                            else
                            {
                                div = ComplexDivide(-r - y * h[i, n - 1], -s - y * h[i, n], z, q);
                                h[i + 1, n - 1] = div.Real; h[i + 1, n] = div.Imaginary;
                            }
                        }
                        t = Math.Max(Math.Abs(h[i, n - 1]), Math.Abs(h[i, n]));
                        if ((eps * t) * t > 1d)
                        {
                            for (var j = i; j <= n; j++) { j++; h[j, n - 1] /= t; h[j, n] /= t; }
                        }
                    }
                }
            }
            n--;
        }
        for (var i = 0; i < nn; i++) if (i < low || i > high) for (var j = i; j < nn; j++) v[i, j] = h[i, j];
        for (var j = nn - 1; j >= low; j--)
        {
            for (var i = low; i <= high; i++)
            {
                z = 0d; for (var k = low; k <= Math.Min(j, high); k++) z += v[i, k] * h[k, j];
                v[i, j] = z;
            }
        }
    }

    internal static void Orthes(Matrix source, Matrix h, Matrix v)
    {
        var n = source.Size; const int low = 0; var high = n - 1;
        var m = low + 1; var ort = new double[n];
        while (m < high - 1)
        {
            var scale = 0d; for (var i = m; i <= high; i++) scale += Math.Abs(h[i, m - 1]);
            if (scale != 0d)
            {
                var householder = 0d;
                for (var i = high; i >= m; i--) { ort[i] = h[i, m - 1] / scale; householder += ort[i] * ort[i]; }
                var g = Math.Sqrt(householder); if (ort[m] > 0d) g = -g;
                householder -= ort[m] * g; ort[m] -= g;
                for (var j = m; j < n; j++)
                {
                    var f = 0d; for (var i = high; i >= m; i--) f += ort[i] * h[i, j];
                    f /= householder; for (var i = m; i <= high; i++) h[i, j] -= f * ort[i];
                }
                for (var i = 0; i <= high; i++)
                {
                    var f = 0d; for (var j = high; j >= m; j--) f += ort[j] * h[i, j];
                    f /= householder; for (var j = m; j <= high; j++) h[i, j] -= f * ort[j];
                }
                ort[m] *= scale; h[m, m - 1] = scale * g;
            }
            m++;
        }
        for (var i = 0; i < n; i++) for (var j = 0; j < n; j++) v[i, j] = i == j ? 1d : 0d;
        m = high - 1;
        while (m >= low + 1)
        {
            if (h[m, m - 1] != 0d)
            {
                for (var i = m + 1; i <= high; i++) ort[i] = h[i, m - 1];
                for (var j = m; j <= high; j++)
                {
                    var g = 0d; for (var i = m; i <= high; i++) g += ort[i] * v[i, j];
                    g = (g / ort[m]) / h[m, m - 1];
                    for (var i = m; i <= high; i++) v[i, j] += g * ort[i];
                }
            }
            m--;
        }
    }
}
