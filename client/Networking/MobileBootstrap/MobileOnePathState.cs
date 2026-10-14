using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.Text.Json;
using Packet = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed record MobileMotionPresentation(Vector3f Position, Vector3f Direction, bool Moving);

/// <summary>NEW Godot one-clear-segment prediction, never server authority. One47 per selection.</summary>
public sealed class MobileOnePathState
{
    public ObjGuid HeroGuid { get; }
    public MobileSpeedSettings? Settings { get; private set; }
    public bool Ready { get; private set; }
    public bool Used { get; private set; }
    public bool Finished { get; private set; }
    public bool StopRequested { get; private set; }
    public MobileMotionPresentation Motion => new(new((float)_x, 0, (float)_z), _direction, _predicting);
    private double _x, _z, _time;
    private Vector3f _target, _direction;
    private bool _predicting, _retired;
    private NavigationMesh? _navigation;
    public MobileOnePathState(ObjGuid hero, Vector3f position, Vector3f direction)
    {
        if (hero.TypeId != 11 || !Domain(position) || !Direction(direction)) throw new InvalidDataException("mobile_motion_initial");
        HeroGuid = hero; _x = position.X; _z = position.Z; _direction = direction;
    }
    public static NavigationMesh LoadNavigation(string path)
    {
        using var doc = JsonDocument.Parse(NavigationMesh.ReadPayload(path));
        var root = doc.RootElement; var nav = root.GetProperty("navigation");
        if (root.GetProperty("schemaVersion").GetInt32() != 1 || nav.GetProperty("kind").GetString() != "unity-native-navmesh-v16" ||
            nav.GetProperty("source").GetProperty("scene").GetString() != "Assets/AssetUse/Scene/10025_quanzhou.unity")
            throw new InvalidDataException("mobile_navigation_identity");
        return NavigationMesh.FromJson(nav);
    }
    public void SetNavigation(NavigationMesh navigation)
    {
        if (_retired || Used || !navigation.IsNative || !navigation.Contains((float)_x, (float)_z))
            throw new InvalidOperationException("mobile_navigation_state");
        _navigation = navigation;
    }
    public Packet Install(MobileSpeedSettings settings)
    {
        if (_retired || Settings is not null || settings.Speed != 4f) throw new InvalidDataException("mobile_speed_policy");
        Settings = settings; // install speed before constructing/queuing57
        return MobileWorldCodec.EncodeSpeedAcknowledgment(new(settings.SpeedEpoch, settings.AckKey));
    }
    public void AcknowledgmentQueued()
    { if (_retired || Settings is null) throw new InvalidOperationException("mobile_speed_ack_state"); Ready = true; }
    public bool CanClick => Ready && !_retired && !Used && _navigation is not null;
    public Packet? TryWalk(Vector3f target)
    {
        if (!CanClick || !Domain(target)) return null;
        var origin = Motion.Position;
        double dx = target.X - _x, dz = target.Z - _z, length = Math.Sqrt(dx * dx + dz * dz);
        if (length > 256 || !_navigation!.ContainsSegment(new(origin.X, 0, origin.Z), new(target.X, 0, target.Z))) return null;
        var packet = MobileWorldCodec.EncodeWalkRequest(new(Settings!.SpeedEpoch, origin, _direction, target, 0, 0, new[] { target }));
        Used = true; _target = target; _predicting = length > 0; _time = 0;
        if (length > 0) _direction = new((float)(dx / length), 0, (float)(dz / length));
        return packet;
    }
    public Packet? RequestStop()
    {
        if (_retired || !Used || Finished || StopRequested) return null;
        StopRequested = true; _predicting = false;
        return MobileWorldCodec.EncodeStopRequest(new(Settings!.SpeedEpoch, Motion.Position, _direction, false));
    }
    public void ApplyStop(MobileStopNotification stop)
    {
        if (_retired || Settings is null || stop.HeroGuid != HeroGuid || stop.SpeedEpoch != Settings.SpeedEpoch || !Used ||
            !Domain(stop.Position) || !Direction(stop.Direction)) throw new InvalidDataException("mobile_stop_scope");
        if (Finished) return; // duplicate terminal does not reopen or echo49
        _x = stop.Position.X; _z = stop.Position.Z; _direction = stop.Direction;
        _predicting = false; Finished = true; _time = 0;
    }
    public void Advance(double seconds)
    {
        if (_retired || !_predicting || !double.IsFinite(seconds) || seconds < 0) return;
        // Rendering clock predicts NEW 18 callbacks/sec. It cannot drive server callbacks.
        _time += Math.Min(seconds, 1); int steps = (int)Math.Floor(_time * 18); _time -= steps / 18d;
        for (int i = 0; i < steps && _predicting; i++)
        {
            double dx = _target.X - _x, dz = _target.Z - _z, distance = Math.Sqrt(dx * dx + dz * dz), budget = Settings!.Speed / 18d;
            if (distance <= budget) { _x = _target.X; _z = _target.Z; _predicting = false; }
            else { _x += dx / distance * budget; _z += dz / distance * budget; }
        }
        // Local arrival never sends49 and never permits another path.
    }
    public void Retire() { _retired = true; Ready = false; _predicting = false; _navigation = null; }
    private static bool Domain(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Z) && p.Y == 0 && p.X >= 0 && p.Z >= 0 && p.X <= 100000 && p.Z <= 100000;
    private static bool Direction(Vector3f p) => float.IsFinite(p.X) && float.IsFinite(p.Z) && p.Y == 0 && Math.Abs(p.X) <= 1.001 && Math.Abs(p.Z) <= 1.001;
}
