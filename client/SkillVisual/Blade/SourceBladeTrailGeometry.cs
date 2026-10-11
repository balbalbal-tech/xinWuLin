using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Blade;

/// <summary>Bounded port of the fixed original XWeaponTrail/Spline geometry.
/// Unity-world coordinates in and out. No actor, weapon, skill, damage or hit.
/// Owner/finiteness guards are NEW integration boundaries, not original gameplay.</summary>
internal sealed class SourceBladeTrailGeometry
{
    internal const int MaxFrame = 15, Granularity = 30, VertexCount = 90, IndexCount = 348;
    internal const float Fps = 60f, UpdateInterval = 1f / Fps;
    private readonly Vector3[] _starts = new Vector3[MaxFrame], _ends = new Vector3[MaxFrame];
    private readonly Vector3[] _positions = new Vector3[MaxFrame], _normals = new Vector3[MaxFrame];
    // Original Spline.IsValid omits the last control point from its segment list.
    private readonly float[] _distances = new float[MaxFrame - 1];
    private readonly Vector3[] _vertices = new Vector3[VertexCount];
    private readonly Vector2[] _uvs = new Vector2[VertexCount];
    private readonly int[] _indices = new int[IndexCount];
    private long _lastOwner;
    private int _snapshots;
    private float _elapsed, _width, _fade = 1f, _fadeTime = 1f, _fadeElapsed;
    private bool _fading;
    internal long Owner { get; private set; }
    internal bool Active { get; private set; }
    internal int SnapshotCount => _snapshots;
    internal int RecordedSamples { get; private set; }
    internal float Width => _width;
    internal float Fade => _fade;
    internal ReadOnlySpan<Vector3> Vertices => _vertices;
    internal ReadOnlySpan<Vector2> Uvs => _uvs;
    internal ReadOnlySpan<int> Indices => _indices;

    internal SourceBladeTrailGeometry()
    {
        for (int i = 0; i < Granularity; i++)
        {
            float v = (float)i / Granularity;
            _uvs[i * 3] = new(0, v); _uvs[i * 3 + 1] = new(.5f, v); _uvs[i * 3 + 2] = new(1, v);
        }
        for (int i = 0; i < Granularity - 1; i++)
        {
            int a = i * 3, b = (i + 1) * 3, k = i * 12;
            _indices[k] = b; _indices[k + 1] = b + 1; _indices[k + 2] = a;
            _indices[k + 3] = b + 1; _indices[k + 4] = a + 1; _indices[k + 5] = a;
            _indices[k + 6] = b + 1; _indices[k + 7] = b + 2; _indices[k + 8] = a + 1;
            _indices[k + 9] = b + 2; _indices[k + 10] = a + 2; _indices[k + 11] = a + 1;
        }
    }

    internal static bool Finite(Vector3 v) => float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
    // NEW bounded numerical domain avoids overflowing a source float distance.
    private static bool ValidPoint(Vector3 v) => Finite(v) && MathF.Max(MathF.Max(MathF.Abs(v.X), MathF.Abs(v.Y)), MathF.Abs(v.Z)) <= 1_000_000f;
    internal bool Begin(long owner, Vector3 unityStart, Vector3 unityEnd)
    {
        if (owner <= _lastOwner || !ValidPoint(unityStart) || !ValidPoint(unityEnd)) return false;
        // A new owner fully replaces history; an old callback cannot resume it.
        _lastOwner = Owner = owner; Active = true; RecordedSamples = 0; _snapshots = 2;
        _elapsed = _fadeElapsed = 0; _fade = _fadeTime = 1; _fading = false;
        _width = Vector3.Distance(unityStart, unityEnd);
        Array.Fill(_starts, unityStart); Array.Fill(_ends, unityEnd);
        Array.Fill(_positions, (unityStart + unityEnd) / 2f);
        // Preserve source InitSpline's Start-End sign for not-yet-filled controls.
        // RefreshSpline overwrites only the two initial snapshots with End-Start.
        Array.Fill(_normals, unityStart - unityEnd);
        RefreshSpline(); UpdateVertices(); return true;
    }
    internal bool Advance(long owner, float delta, Vector3 unityStart, Vector3 unityEnd)
    {
        if (!Active || Owner != owner || !float.IsFinite(delta) || delta < 0 || delta > 60 ||
            !ValidPoint(unityStart) || !ValidPoint(unityEnd)) return false;
        _starts[0] = unityStart; _ends[0] = unityEnd;
        _elapsed += delta;
        // Exact original rule: strict >, reset to zero, at most ONE history sample
        // per camera update. Do not invent catch-up samples or retain a remainder.
        if (_elapsed > UpdateInterval)
        {
            _elapsed = 0;
            for (int i = Math.Min(_snapshots, MaxFrame - 1); i > 1; i--)
            { _starts[i] = _starts[i - 1]; _ends[i] = _ends[i - 1]; }
            _starts[1] = unityStart; _ends[1] = unityEnd;
            _snapshots = Math.Min(MaxFrame, _snapshots + 1); RecordedSamples++;
        }
        RefreshSpline();
        if (_fading)
        {
            _fadeElapsed += delta; _fade = 1f - _fadeElapsed / _fadeTime;
            // Exact source boundary: zero is still active; below zero deactivates.
            if (_fade < 0) { Active = false; Array.Clear(_vertices); return true; }
        }
        UpdateVertices(); return true;
    }
    internal bool StopSmoothly(long owner, float seconds)
    {
        if (!Active || Owner != owner || !float.IsFinite(seconds) || seconds <= 0 || seconds > 60) return false;
        _fading = true; _fadeTime = seconds; return true;
    }
    internal bool Retire(long owner)
    {
        if (!Active || Owner != owner) return false;
        Active = false; Array.Clear(_vertices); return true;
    }
    private void RefreshSpline()
    {
        for (int i = 0; i < _snapshots; i++)
        { _positions[i] = (_starts[i] + _ends[i]) / 2f; _normals[i] = _ends[i] - _starts[i]; }
        _distances[0] = 0;
        for (int i = 1; i < _distances.Length; i++)
            _distances[i] = _distances[i - 1] + Vector3.Distance(_positions[i], _positions[i - 1]);
    }
    private void LengthToSegment(float t, out int segment, out float local)
    {
        t = Math.Clamp(t, 0, 1); float wanted = t * _distances[^1];
        int i = 0;
        while (i < _distances.Length - 1 && _distances[i] < wanted) i++;
        if (i == 0) { segment = 0; local = 0; return; }
        segment = i - 1; local = (wanted - _distances[i - 1]) / (_distances[i] - _distances[i - 1]);
    }
    private static Vector3 NormalizeLikeUnity(Vector3 value)
    {
        float magnitude = value.Length(); return magnitude > 0.00001f ? value / magnitude : Vector3.Zero;
    }
    private Vector3 Interpolate(Vector3[] values, int index, float f) => CatmullRom(
        values[Math.Max(index - 1, 0)], values[index], values[Math.Min(index + 1, MaxFrame - 1)],
        values[Math.Min(index + 2, MaxFrame - 1)], Math.Clamp(f, 0, 1));
    internal static Vector3 CatmullRom(Vector3 t0, Vector3 p0, Vector3 p1, Vector3 t1, float f)
    {
        // Original Spline uses DOUBLE polynomial coefficients then casts to float.
        static float C(float a, float b, float c, float d, float f)
        {
            double x = -.5 * a + 1.5 * b - 1.5 * c + .5 * d;
            double y = a - 2.5 * b + 2 * c - .5 * d;
            double z = -.5 * a + .5 * c;
            return (float)(((x * f + y) * f + z) * f + b);
        }
        return new(C(t0.X,p0.X,p1.X,t1.X,f),C(t0.Y,p0.Y,p1.Y,t1.Y,f),C(t0.Z,p0.Z,p1.Z,t1.Z,f));
    }
    private void UpdateVertices()
    {
        for (int i = 0; i < Granularity; i++)
        {
            float u = (float)i / Granularity; LengthToSegment(u * _fade, out int segment, out float local);
            Vector3 center = Interpolate(_positions, segment, local);
            Vector3 edge = NormalizeLikeUnity(Interpolate(_normals, segment, local)) * _width * .5f;
            _vertices[i * 3] = center + edge; _vertices[i * 3 + 1] = center; _vertices[i * 3 + 2] = center - edge;
        }
    }
}
