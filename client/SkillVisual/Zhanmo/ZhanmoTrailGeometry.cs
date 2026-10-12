using System.Numerics;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

/// <summary>Bounded port of the recovered XftWeapon 1.4.3 algorithm, configured by
/// sfx_sl_ty_dg. Coordinates are already in the caller's world space.</summary>
public sealed class ZhanmoTrailGeometry
{
    public const int MaximumFrames = 15, Granularity = 30, VertexCount = 90, IndexCount = 348;
    public const float FramesPerSecond = 60f;
    private readonly record struct Element(Vector3 Start, Vector3 End)
    {
        public Vector3 Position => (Start + End) / 2f;
        public Vector3 Normal => End - Start;
    }
    public sealed record State(Vector3[] Vertices, Vector2[] Uvs, Vector4[] Colors, int[] Indices,
        Vector3[] ControlPositions, Vector3[] ControlNormals, float[] SegmentDistances,
        int SnapshotCount, int RecordedSamples, float ElapsedSinceSample, float TrailWidth, float FadeT, bool Active);
    private readonly List<Element> _snapshots = new(MaximumFrames);
    private readonly Vector3[] _positions = new Vector3[MaximumFrames], _normals = new Vector3[MaximumFrames];
    private readonly float[] _distances = new float[MaximumFrames - 1];
    private readonly Vector3[] _vertices = new Vector3[VertexCount];
    private readonly Vector2[] _uvs = new Vector2[VertexCount];
    private readonly Vector4[] _colors = new Vector4[VertexCount];
    private readonly int[] _indices = new int[IndexCount];
    private float _elapsed, _width, _fade = 1f, _fadeElapsed, _fadeTime = 1f;
    private bool _initialized, _fading;
    public bool Active { get; private set; }
    public int RecordedSamples { get; private set; }

    public void Activate(Vector3 start, Vector3 end)
    {
        RequireFinite(start, end);
        if (Active) return;
        if (!_initialized)
        {
            _width = (start - end).Length();
            if (!float.IsFinite(_width) || _width <= 0f) throw new InvalidDataException("zhanmo_trail_width");
            _snapshots.Add(new(start, end)); _snapshots.Add(new(start, end));
            // Original InitSpline creates all MaxFrame points, even with only two snapshots.
            Array.Fill(_positions, (start + end) / 2f); Array.Fill(_normals, start - end);
            for (var i = 0; i < Granularity - 1; i++)
            {
                var a = i * 3; var b = (i + 1) * 3; var n = i * 12;
                int[] cell = [b, b + 1, a, b + 1, a + 1, a, b + 1, b + 2, a + 1, b + 2, a + 2, a + 1];
                Array.Copy(cell, 0, _indices, n, cell.Length);
            }
            for (var i = 0; i < Granularity; i++)
            {
                var t = (float)i / Granularity;
                _uvs[i * 3] = new(0f, t); _uvs[i * 3 + 1] = new(.5f, t); _uvs[i * 3 + 2] = new(1f, t);
            }
            Array.Fill(_colors, Vector4.One); _initialized = true;
        }
        Active = true; _fade = 1f; _fading = false; _fadeTime = 1f; _fadeElapsed = 0f; _elapsed = 0f;
        for (var i = 0; i < _snapshots.Count; i++) _snapshots[i] = new(start, end);
        Refresh(); UpdateVertices();
    }
    public void Deactivate() => Active = false;
    public void StopSmoothly(float seconds)
    {
        if (!float.IsFinite(seconds) || seconds <= 0f) throw new ArgumentOutOfRangeException(nameof(seconds));
        _fading = true; _fadeTime = seconds;
    }
    public void Advance(float delta, Vector3 start, Vector3 end)
    {
        if (!float.IsFinite(delta) || delta < 0f) throw new ArgumentOutOfRangeException(nameof(delta));
        RequireFinite(start, end);
        if (!Active) return;
        _snapshots[0] = new(start, end); _elapsed += delta;
        if (!float.IsFinite(_elapsed)) throw new InvalidDataException("zhanmo_trail_elapsed");
        // Deliberately strict >, one insertion, zero remainder. No fixed-step catch-up.
        if (_elapsed > 1f / FramesPerSecond)
        {
            _elapsed = 0f;
            if (_snapshots.Count == MaximumFrames) _snapshots.RemoveAt(_snapshots.Count - 1);
            _snapshots.Insert(1, new(start, end)); RecordedSamples = checked(RecordedSamples + 1);
        }
        Refresh();
        if (_fading)
        {
            _fadeElapsed += delta; _fade = 1f - _fadeElapsed / _fadeTime;
            if (!float.IsFinite(_fade)) throw new InvalidDataException("zhanmo_trail_fade");
            if (_fade < 0f) Active = false; // Original boundary is strictly below zero.
        }
        UpdateVertices();
    }
    public State Snapshot() => new((Vector3[])_vertices.Clone(), (Vector2[])_uvs.Clone(), (Vector4[])_colors.Clone(),
        (int[])_indices.Clone(), (Vector3[])_positions.Clone(), (Vector3[])_normals.Clone(),
        (float[])_distances.Clone(), _snapshots.Count, RecordedSamples, _elapsed, _width, _fade, Active);
    private void Refresh()
    {
        for (var i = 0; i < _snapshots.Count; i++) { _positions[i] = _snapshots[i].Position; _normals[i] = _snapshots[i].Normal; }
        // Last control point has no NextControlPoint, so original mSegments excludes it.
        _distances[0] = 0f;
        for (var i = 1; i < _distances.Length; i++) _distances[i] = _distances[i - 1] + (_positions[i] - _positions[i - 1]).Length();
    }
    private void UpdateVertices()
    {
        for (var i = 0; i < Granularity; i++)
        {
            var t = (float)i / Granularity * _fade; var index = Segment(t, out var f);
            var position = Interpolate(_positions, index, f); var normal = Interpolate(_normals, index, f);
            // Unity Vector3.normalized returns zero below its original 1e-5 magnitude guard.
            var length = normal.Length(); var unit = length > .00001f ? normal / length : Vector3.Zero;
            var half = unit * _width * .5f;
            _vertices[i * 3] = position + half; _vertices[i * 3 + 1] = position; _vertices[i * 3 + 2] = position - half;
        }
        if (_vertices.Any(v => !Finite(v))) throw new InvalidDataException("zhanmo_trail_nonfinite_mesh");
    }
    private int Segment(float t, out float local)
    {
        t = Math.Clamp(t, 0f, 1f); var distance = t * _distances[^1]; var selected = 0;
        while (selected < _distances.Length && _distances[selected] < distance) selected++;
        if (selected == 0) { local = 0f; return 0; }
        if (selected == _distances.Length) throw new InvalidDataException("zhanmo_trail_distance");
        var previous = selected - 1; local = (distance - _distances[previous]) / (_distances[selected] - _distances[previous]);
        return previous;
    }
    private static Vector3 Interpolate(Vector3[] points, int index, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return CatmulRom(points[Math.Max(0, index - 1)], points[index], points[Math.Min(MaximumFrames - 1, index + 1)], points[Math.Min(MaximumFrames - 1, index + 2)], t);
    }
    public static Vector3 CatmulRom(Vector3 previous, Vector3 start, Vector3 end, Vector3 next, float t) => new(
        Coordinate(previous.X, start.X, end.X, next.X, t), Coordinate(previous.Y, start.Y, end.Y, next.Y, t), Coordinate(previous.Z, start.Z, end.Z, next.Z, t));
    private static float Coordinate(float previous, float start, float end, float next, float t)
    {
        double a = -.5 * previous + 1.5 * start + -1.5 * end + .5 * next;
        double b = (double)previous + -2.5 * start + 2.0 * end + -.5 * next;
        double c = -.5 * previous + .5 * end;
        return (float)(((a * t + b) * t + c) * t + start);
    }
    private static bool Finite(Vector3 p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z);
    private static void RequireFinite(Vector3 start, Vector3 end)
    { if (!Finite(start) || !Finite(end)) throw new InvalidDataException("zhanmo_trail_endpoint_finite"); }
}
