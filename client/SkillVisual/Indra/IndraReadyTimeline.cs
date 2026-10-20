using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Indra;

/// <summary>Source-parameter particle port, not Unity native integrator/PRNG parity.
/// Four burst-only systems, two samples each. Local simulation follows the self root;
/// world force stays world-aligned. No rates, extra emitters or gameplay callbacks.</summary>
public sealed class IndraReadyTimeline
{
    public const string RandomPolicy = "NEW-indra-ready-hash-annulus-burstspread-cone-v1";
    public readonly record struct Sample(int Layer, int Ordinal, bool Visible, Vector3 Position,
        Quaternion Rotation, Vector3 Size, Vector3 ShapePosition, Vector3 InitialVelocity);
    private long _highWater;
    private bool _exited;
    private double _compensation;
    private uint _seed;
    private IndraReadySourceData? _data;
    public long Owner { get; private set; }
    public double Age { get; private set; }
    public bool Active { get; private set; }
    public IReadOnlyList<Sample> Samples { get; private set; } = Array.AsReadOnly(Array.Empty<Sample>());
    public bool Begin(long owner, IndraReadySourceData data, uint presentationSeed)
    {
        if (_exited || owner <= _highWater || data is null || data.Layers.Count != 4) return false;
        _highWater = owner; Owner = owner; _data = data; _seed = presentationSeed;
        Age = 0; _compensation = 0; Active = true; Resample(); return true;
    }
    public bool Advance(long owner, double delta)
    {
        if (_exited || !Active || owner != Owner || !double.IsFinite(delta) || delta < 0 || delta > 60) return false;
        double adjusted = delta - _compensation, next = Age + adjusted;
        _compensation = (next - Age) - adjusted;
        if (next >= IndraReadySourceData.RootDuration - 1e-12)
        { Age = IndraReadySourceData.RootDuration; _compensation = 0; Active = false; }
        else Age = next;
        Resample(); return true;
    }
    public bool Retire(long owner)
    {
        if (_exited || !Active || owner != Owner) return false;
        Active = false; Resample(); return true;
    }
    public void Exit() { _exited = true; Active = false; Resample(); }
    private void Resample()
    {
        if (_data is null) return;
        var result = new Sample[8]; double t = Math.Min(Age, 1);
        for (int i = 0; i < 4; i++) for (int ordinal = 0; ordinal < 2; ordinal++)
        {
            var layer = _data.Layers[i];
            // AutoRandomSeed has no captured native seed. Use a named, bounded NEW
            // reproducible annulus draw; never actor/cast/time/environment randomness.
            uint key = unchecked(_seed ^ (uint)(i + 1) * 0x9E3779B9u ^ (uint)(ordinal + 1) * 0x85EBCA6Bu);
            double u = (Mix(key) + .5) / 4294967296.0;
            double inner = layer.Radius * (1 - layer.RadiusThickness);
            double radius = Math.Sqrt(inner * inner + u * (layer.Radius * layer.Radius - inner * inner));
            // Authored BurstSpread 360 degrees and count2: opposite base rays,
            // not eight clumped duplicates and not randomized arc mode.
            double angle = Math.PI * ordinal;
            var shape = new Vector3((float)(radius * Math.Cos(angle)), (float)(radius * Math.Sin(angle)), 0);
            double slope = Math.Tan(layer.ConeAngleDegrees * Math.PI / 180) * radius / layer.Radius;
            var cone = Vector3.Normalize(new Vector3((float)(slope * Math.Cos(angle)), (float)(slope * Math.Sin(angle)), 1));
            Quaternion shapeToWorld = Quaternion.Normalize(layer.UnityEmitterRotation * layer.UnityShapeRotation);
            Vector3 start = Vector3.Transform(shape, shapeToWorld);
            Vector3 velocity = Vector3.Transform(cone * layer.StartSpeed, shapeToWorld);
            Vector3 position = start + velocity * (float)t + layer.WorldForce * (float)(.5 * t * t);
            Vector3 radians = layer.StartRotationRadians + layer.AngularVelocityRadians * (float)t;
            Quaternion rotation = Quaternion.Normalize(layer.UnityEmitterRotation * IndraReadySourceData.Euler(radians));
            Vector3 size = layer.StartSize * (float)layer.SizeCurve.Sample(t);
            result[i * 2 + ordinal] = new(i, ordinal, Active && Age < 1 - 1e-12,
                IndraReadySourceData.Reflect(position), IndraReadySourceData.Reflect(rotation), size, shape,
                IndraReadySourceData.Reflect(velocity));
        }
        Samples = Array.AsReadOnly(result);
    }
    private static uint Mix(uint x)
    {
        unchecked { x ^= x >> 16; x *= 0x7FEB352Du; x ^= x >> 15; x *= 0x846CA68Bu; return x ^ (x >> 16); }
    }
}
