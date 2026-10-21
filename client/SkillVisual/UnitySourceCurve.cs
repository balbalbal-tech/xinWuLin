using System.Text.Json;

namespace Jianxia2.Client.SkillVisual;

/// <summary>Unity scalar keyframes, including weighted tangents and the time integral
/// needed by rotation-over-lifetime (an angular velocity, not an angle).</summary>
public sealed class UnitySourceCurve
{
    public sealed record Key(double Time, double Value, double InSlope, double OutSlope,
        int WeightedMode = 0, double InWeight = 1.0 / 3, double OutWeight = 1.0 / 3);
    private readonly Key[] _keys;
    public double Multiplier { get; }
    public UnitySourceCurve(IEnumerable<Key> keys, double multiplier = 1, double maximumKeyTime = 1.00001, int maximumKeys = 128)
    {
        _keys = keys.ToArray(); Multiplier = multiplier;
        // Normalized effect curves keep the historical default. Exact source-second
        // animation profiles may explicitly supply their verified, bounded extent.
        if (maximumKeys is < 1 or > 256 || _keys.Length < 1 || _keys.Length > maximumKeys || !double.IsFinite(multiplier) ||
            !double.IsFinite(maximumKeyTime) || maximumKeyTime is <= 0 or > 60) throw new InvalidDataException("source_curve_bounds");
        for (int i = 0; i < _keys.Length; i++)
        {
            var k = _keys[i];
            if (!new[] { k.Time, k.Value, k.InSlope, k.OutSlope, k.InWeight, k.OutWeight }.All(double.IsFinite)
                || k.Time < 0 || k.Time > maximumKeyTime || (i > 0 && k.Time <= _keys[i - 1].Time)
                || k.WeightedMode is < 0 or > 3 || k.InWeight is < 0 or > 1 || k.OutWeight is < 0 or > 1)
                throw new InvalidDataException("source_curve_key");
        }
    }
    internal static UnitySourceCurve Read(JsonElement value) => new(value.GetProperty("Keys").EnumerateArray()
        .Select(k => new Key(k[0].GetDouble(), k[1].GetDouble(), k[2].GetDouble(), k[3].GetDouble(), k[4].GetInt32(), k[5].GetDouble(), k[6].GetDouble())), value.GetProperty("Multiplier").GetDouble());
    public double Sample(double time)
    {
        if (!double.IsFinite(time)) throw new ArgumentOutOfRangeException(nameof(time));
        if (time <= _keys[0].Time) return Multiplier * _keys[0].Value;
        for (int i = 1; i < _keys.Length; i++)
            if (time < _keys[i].Time) { var (x, y) = Segment(_keys[i - 1], _keys[i]); return Multiplier * Polynomial(y, Parameter(x, (time - _keys[i - 1].Time) / (_keys[i].Time - _keys[i - 1].Time))); }
        return Multiplier * _keys[^1].Value;
    }
    /// <summary>Integral from normalized lifetime 0 to time; caller multiplies actual lifetime seconds.</summary>
    public double Integral(double time)
    {
        if (!double.IsFinite(time) || time < 0) throw new ArgumentOutOfRangeException(nameof(time));
        double result = Math.Min(time, _keys[0].Time) * _keys[0].Value;
        for (int i = 1; i < _keys.Length && time > _keys[i - 1].Time; i++)
        {
            var a = _keys[i - 1]; var b = _keys[i]; double dt = b.Time - a.Time;
            var (x, y) = Segment(a, b); double u = Parameter(x, Math.Min(1, (time - a.Time) / dt));
            double[] product = new double[6];
            for (int j = 0; j < 4; j++) for (int k = 1; k < 4; k++) product[j + k - 1] += y[j] * k * x[k];
            double area = 0; for (int k = 0; k < product.Length; k++) area += product[k] * Math.Pow(u, k + 1) / (k + 1);
            result += dt * area;
        }
        if (time > _keys[^1].Time) result += (time - _keys[^1].Time) * _keys[^1].Value;
        return result * Multiplier;
    }
    private static (double[] X, double[] Y) Segment(Key a, Key b)
    {
        double dt = b.Time - a.Time;
        double wo = (a.WeightedMode & 2) != 0 ? a.OutWeight : 1.0 / 3;
        double wi = (b.WeightedMode & 1) != 0 ? b.InWeight : 1.0 / 3;
        return (Cubic(0, wo, 1 - wi, 1), Cubic(a.Value, a.Value + a.OutSlope * dt * wo, b.Value - b.InSlope * dt * wi, b.Value));
    }
    private static double[] Cubic(double a, double b, double c, double d) => new[] { a, 3 * (b - a), 3 * (a - 2 * b + c), -a + 3 * b - 3 * c + d };
    private static double Polynomial(double[] c, double u) => ((c[3] * u + c[2]) * u + c[1]) * u + c[0];
    private static double Parameter(double[] x, double time)
    {
        if (time <= 0) return 0; if (time >= 1) return 1;
        double lo = 0, hi = 1;
        for (int i = 0; i < 44; i++) { double u = (lo + hi) / 2; if (Polynomial(x, u) < time) lo = u; else hi = u; }
        return (lo + hi) / 2;
    }
}
