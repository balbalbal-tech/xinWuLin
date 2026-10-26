using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Standalone scene: no Main, autoload, business connection, character, AI or save owner.
public partial class NewMapTestCarrier : Node3D
{
    private MapLoader? _map;
    private Camera3D? _diagnosticCamera;
    private NewMapNavigationProbe? _probe;
    private MeshInstance3D? _marker;
    private SphereMesh? _markerMesh;
    private StandardMaterial3D? _markerMaterial;
    private Label? _status;
    private bool _closed;
    public override void _Ready()
    {
        try
        {
            var args = OS.GetCmdlineUserArgs();
            // Refuse before reading any asset when invoked without the exact explicit opt-in.
            if (args.Length != 1 || args[0] != NewMapTestCarrierContract.Argument)
                throw new InvalidDataException("local_map_explicit_opt_in_required");
            var config = NewMapTestCarrierContract.Authorize(ReadBounded(NewMapTestCarrierContract.ConfigurationPath,
                NewMapTestCarrierContract.MaximumConfigurationBytes, false), args);
            var prepared = NewMapTestCarrierContract.Verify(config, (path, size) => ReadBounded(path, size, true));
            _map = new MapLoader { Name = "NewLocalMap105Geometry" }; AddChild(_map);
            // MapLoader revalidates the actual decoded snapshots it consumes. Pin preflight above
            // is not an atomic filesystem snapshot or protection against concurrent external writes.
            _map.LoadMap(prepared.MapPath);
            if (_map.MapId != 10105 || !_map.IsWalkable(_map.SourceSpawn) ||
                !_map.TrySampleActorGround(new Vec3(prepared.X, 0, prepared.Z), out float y) || y != prepared.GroundY)
                throw new InvalidDataException("local_map_loaded_geometry");
            AddChild(new WorldEnvironment { Environment = new Godot.Environment {
                BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"),
                AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            _diagnosticCamera = new Camera3D { Name = "NewLocalMapTestCamera", Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0),
                Position = new(prepared.X, prepared.GroundY + 14.001f, -prepared.Z), Current = true };
            AddChild(_diagnosticCamera);
            _probe = new(new Vec3(prepared.X, prepared.GroundY, prepared.Z));
            _markerMesh = new SphereMesh { Radius = .12f, Height = .24f };
            _markerMaterial = new StandardMaterial3D { AlbedoColor = Colors.Yellow,
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded };
            _marker = new MeshInstance3D { Name = "DiagnosticCursor_NotPlayer", Mesh = _markerMesh,
                MaterialOverride = _markerMaterial, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
                Position = new(prepared.X, prepared.GroundY + .15f, -prepared.Z) };
            AddChild(_marker);
            var ui = new CanvasLayer { Name = "DiagnosticOnlyInstructions" }; AddChild(ui);
            _status = new Label { Text = "NEW local diagnostic: click to test native segment + source ground. Yellow marker is NOT a character. Esc exits.",
                Position = new(12, 12), MouseFilter = Control.MouseFilterEnum.Ignore };
            ui.AddChild(_status);
            GD.Print("NEW_LOCAL_MAP105 loaded; navigation projection and ground sampler only; original_gs_pairing=false; runtime_acceptance=false");
        }
        catch (Exception error)
        {
            CloseDiagnostic(); _map?.UnloadMap(); GD.PushError("NEW_LOCAL_MAP105_FAILED " + error); GetTree().Quit(1);
        }
    }
    public override void _UnhandledInput(InputEvent input)
    {
        if (_closed) return;
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        { CloseDiagnostic(); GetTree().Quit(); GetViewport().SetInputAsHandled(); return; }
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click ||
            _map is null || _probe is null || _diagnosticCamera is null || _marker is null) return;
        var origin = _diagnosticCamera.ProjectRayOrigin(click.Position);
        var direction = _diagnosticCamera.ProjectRayNormal(click.Position);
        bool Ground(Vec3 source, out float y)
        {
            bool hit = _map.TryRaycastSourceDown(source, 64, SourceGroundSampler.GroundMask, out var p);
            y = p.Y; return hit;
        }
        var result = _probe.Click(new(origin.X, origin.Y, origin.Z), new(direction.X, direction.Y, direction.Z),
            p => _map.IsWalkable(new(p.X, p.Z)),
            (a, b) => _map.IsWalkableSegment(new(a.X, a.Z), new(b.X, b.Z)), Ground);
        if (result.Changed && result.Position is { } next) _marker.Position = new(next.X, next.Y + .15f, -next.Z);
        if (_status is not null) _status.Text = "NEW diagnostic only (not player movement): " + result.Status +
            (result.Position is { } at ? $" source=({at.X:F3}, {at.Y:F3}, {at.Z:F3})" : "") + ". Esc exits.";
        GD.Print("NEW_LOCAL_MAP105_PROBE " + result.Status);
        GetViewport().SetInputAsHandled();
    }
    private void CloseDiagnostic()
    {
        if (_closed) return;
        _closed = true; _probe?.Close(); _probe = null;
        if (_marker is not null && GodotObject.IsInstanceValid(_marker))
        { _marker.Mesh = null; _marker.MaterialOverride = null; _marker.Visible = false; }
        _marker = null; _diagnosticCamera = null; _status = null;
        _markerMesh?.Dispose(); _markerMesh = null; _markerMaterial?.Dispose(); _markerMaterial = null;
    }
    public override void _ExitTree() => CloseDiagnostic();
    private static byte[] ReadBounded(string path, int size, bool exact)
    {
        using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
        if (file is null) throw new FileNotFoundException("Local test asset missing", path);
        ulong length = file.GetLength();
        if (length == 0 || length > (ulong)size || exact && length != (ulong)size) throw new InvalidDataException("local_map_read_budget");
        byte[] bytes = file.GetBuffer((long)length);
        if ((ulong)bytes.Length != length || file.GetLength() != length) throw new InvalidDataException("local_map_read_changed");
        return bytes;
    }
}
