using System;
using System.Collections.Generic;
using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Weituo;

/// <summary>
/// Pure GS38 hit observation clock, driven by the eight source definitions in prefab order.
/// This is NEW compatibility behavior, not a Unity ParticleSystem/PRNG equivalence claim.
/// Burst is at Delay; rate events are Delay + k / Rate (k >= 1), excluding Duration's
/// right endpoint. Expiration precedes emission; a full capacity-one slot drops its event.
/// BirthOrdinal is the scheduled event ordinal (burst 0, rate k), including dropped events.
/// A 1e-12 second comparison tolerance absorbs binary boundary/partition roundoff.
/// </summary>
public sealed class WeituoHitTimeline
{
    public const int LayerCount = 8;
    public const double RootDuration = 1.5;
    public const double MaximumDelta = 60;
    public const int MaximumRateEventsPerLayer = 4096;
    public const double TimeTolerance = 1e-12;
    public const string RandomPolicy = "NEW-preview-hash-annulus-v1";

    public sealed record Definition(
        double Delay, double Duration, double Lifetime, int Capacity, double Rate,
        int BurstCount, Vector3 StartRotationRadians, Vector3 AngularVelocityRadians,
        uint SourceSeed, bool AutoRandomSeed, double Radius, double RadiusThickness,
        int ArcMode);

    public readonly record struct Sample(
        int Layer, bool Visible, int BirthOrdinal, double BirthTime, double ParticleAge,
        Vector3 ShapePosition, Vector3 RotationRadians);

    private long _highWater;
    private bool _exited;
    private uint _previewSeed;
    private double _ageCompensation;
    private Definition[] _definitions = Array.Empty<Definition>();
    private IReadOnlyList<Sample> _samples = Array.AsReadOnly(Array.Empty<Sample>());

    public long Owner { get; private set; }
    public double Age { get; private set; }
    public bool Active { get; private set; }
    public IReadOnlyList<Sample> Samples => _samples;

    /// <summary>
    /// Takes an immutable snapshot. Invalid/stale input leaves the current owner untouched.
    /// Exactly eight layers are supported: a zero-capacity root and seven capacity-one layers.
    /// At most nine input elements are read, so an unbounded enumerable cannot hang Begin.
    /// </summary>
    public bool Begin(long owner, IEnumerable<Definition>? definitions, uint previewSeed)
    {
        if (_exited || owner <= _highWater || definitions is null)
            return false;
        var copy = new List<Definition>(LayerCount);
        foreach (var definition in definitions)
        {
            if (copy.Count == LayerCount || !Valid(definition, copy.Count))
                return false;
            copy.Add(definition);
        }
        if (copy.Count != LayerCount)
            return false;

        _definitions = copy.ToArray();
        _previewSeed = previewSeed;
        _highWater = owner;
        Owner = owner;
        Age = 0;
        _ageCompensation = 0;
        Active = true;
        Resample();
        return true;
    }

    public bool Advance(long owner, double delta)
    {
        if (_exited || !Active || owner != Owner || !double.IsFinite(delta) ||
            delta < 0 || delta > MaximumDelta)
            return false;
        // Compensated addition reduces accumulated frame partition error. All particle
        // decisions and rotations are recomputed from absolute age, never frame-integrated.
        double corrected = delta - _ageCompensation;
        double next = Age + corrected;
        _ageCompensation = (next - Age) - corrected;
        if (AtOrBefore(RootDuration, next))
        {
            Age = RootDuration;
            _ageCompensation = 0;
            Active = false;
        }
        else
            Age = next;
        Resample();
        return true;
    }

    public bool Retire(long owner)
    {
        if (_exited || !Active || owner != Owner)
            return false;
        Active = false;
        Resample();
        return true;
    }

    public void Exit()
    {
        _exited = true;
        Active = false;
        Resample();
    }

    private static bool Valid(Definition? d, int layer)
    {
        if (d is null || !FiniteNonnegative(d.Delay) || d.Delay > MaximumDelta ||
            !double.IsFinite(d.Duration) || d.Duration <= 0 || d.Duration > MaximumDelta ||
            !double.IsFinite(d.Lifetime) || d.Lifetime <= 0 || d.Lifetime > MaximumDelta ||
            d.Capacity != (layer == 0 ? 0 : 1) ||
            !FiniteNonnegative(d.Rate) || d.BurstCount is < 0 or > 1 ||
            (layer == 0 && d.BurstCount != 0) ||
            !FiniteVector(d.StartRotationRadians) || !FiniteVector(d.AngularVelocityRadians) ||
            !FiniteNonnegative(d.Radius) || d.Radius > float.MaxValue / 4.0 ||
            !double.IsFinite(d.RadiusThickness) || d.RadiusThickness < 0 || d.RadiusThickness > 1 ||
            d.ArcMode is not (0 or 3))
            return false;
        // Explicit resource bound, independent of supplied IEnumerable size or a large delta.
        double horizon = Math.Max(0, Math.Min(d.Duration, RootDuration - d.Delay));
        double events = horizon * d.Rate;
        if (!double.IsFinite(events) || Math.Ceiling(events) > MaximumRateEventsPerLayer)
            return false;
        return FiniteRotation(d, RootDuration);
    }

    private static bool FiniteNonnegative(double value) => double.IsFinite(value) && value >= 0;
    private static bool FiniteVector(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
    private static bool FiniteRotation(Definition d, double age) =>
        FiniteFloat((double)d.StartRotationRadians.X + d.AngularVelocityRadians.X * age) &&
        FiniteFloat((double)d.StartRotationRadians.Y + d.AngularVelocityRadians.Y * age) &&
        FiniteFloat((double)d.StartRotationRadians.Z + d.AngularVelocityRadians.Z * age);
    private static bool FiniteFloat(double value) => double.IsFinite(value) && Math.Abs(value) <= float.MaxValue;
    private static bool AtOrBefore(double a, double b) => a <= b + TimeTolerance;
    private static bool StrictlyBefore(double a, double b) => a < b - TimeTolerance;
    private static Sample Hidden(int layer) => new(layer, false, -1, 0, 0, Vector3.Zero, Vector3.Zero);

    private void Resample()
    {
        var samples = new Sample[_definitions.Length];
        for (int layer = 0; layer < samples.Length; layer++)
        {
            samples[layer] = Hidden(layer);
            var d = _definitions[layer];
            if (!Active || d.Capacity == 0 || !AtOrBefore(d.Delay, Age))
                continue;

            double birth = 0;
            int ordinal = -1;
            if (d.BurstCount == 1)
            {
                birth = d.Delay;
                ordinal = 0;
            }
            if (d.Rate > 0)
            {
                for (int k = 1; k <= MaximumRateEventsPerLayer; k++)
                {
                    double relativeTime = k / d.Rate;
                    double eventTime = d.Delay + relativeTime;
                    if (!StrictlyBefore(relativeTime, d.Duration) || !AtOrBefore(eventTime, Age))
                        break;
                    if (ordinal < 0 || AtOrBefore(birth + d.Lifetime, eventTime))
                    {
                        birth = eventTime;
                        ordinal = k;
                    }
                    // Full slot: drop the scheduled event; do not defer it to another frame.
                }
            }
            if (ordinal < 0 || !StrictlyBefore(Age, birth + d.Lifetime))
                continue;
            double particleAge = Math.Max(0, Age - birth);
            var rotation = new Vector3(
                (float)((double)d.StartRotationRadians.X + d.AngularVelocityRadians.X * particleAge),
                (float)((double)d.StartRotationRadians.Y + d.AngularVelocityRadians.Y * particleAge),
                (float)((double)d.StartRotationRadians.Z + d.AngularVelocityRadians.Z * particleAge));
            samples[layer] = new Sample(layer, true, ordinal, birth, particleAge,
                ShapePosition(d, layer, ordinal, _previewSeed), rotation);
        }
        // Never expose a mutable backing array or mutate previously returned snapshots.
        _samples = Array.AsReadOnly(samples);
    }

    private static Vector3 ShapePosition(Definition d, int layer, int ordinal, uint previewSeed)
    {
        // NEW compatibility distribution in shape-local XY (z=0). The caller applies source
        // shape TRS. Radius and radiusThickness define the source annulus bounds. Auto-seeded
        // systems use explicit previewSeed; fixed-seeded systems retain SourceSeed. Layer and
        // scheduled ordinal isolate streams. No owner/frame/time/environment RNG is consulted.
        // ArcMode is preserved/validated provenance: source BurstSpread(3) and Random(0) both
        // use this declared NEW uniform angle policy, not Unity's PRNG or BurstSpread mapping.
        uint seed = d.AutoRandomSeed ? previewSeed : d.SourceSeed;
        uint key = unchecked(seed ^ ((uint)(layer + 1) * 0x9E3779B9u) ^ ((uint)(ordinal + 1) * 0x85EBCA6Bu));
        double u = (Mix(key ^ 0xA341316Cu) + 0.5) / 4294967296.0;
        double v = (Mix(key ^ 0xC8013EA4u) + 0.5) / 4294967296.0;
        double inner = d.Radius * (1 - d.RadiusThickness);
        double radius = Math.Sqrt(inner * inner + u * (d.Radius * d.Radius - inner * inner));
        double angle = Math.Tau * v;
        return new Vector3((float)(radius * Math.Cos(angle)), (float)(radius * Math.Sin(angle)), 0);
    }

    private static uint Mix(uint value)
    {
        unchecked
        {
            value ^= value >> 16;
            value *= 0x7FEB352Du;
            value ^= value >> 15;
            value *= 0x846CA68Bu;
            return value ^ (value >> 16);
        }
    }
}
