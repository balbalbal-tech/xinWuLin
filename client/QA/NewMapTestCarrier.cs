using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Standalone scene: no Main, autoload, business connection, character, AI or save owner.
public partial class NewMapTestCarrier : Node3D
{
    private MapLoader? _map;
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
            AddChild(new Camera3D { Name = "NewLocalMapTestCamera", Projection = Camera3D.ProjectionType.Orthogonal,
                Size = 7, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0),
                Position = new(prepared.X, prepared.GroundY + 14.001f, -prepared.Z), Current = true });
            GD.Print("NEW_LOCAL_MAP105 loaded; navigation projection and ground sampler only; original_gs_pairing=false; runtime_acceptance=false");
        }
        catch (Exception error)
        {
            _map?.UnloadMap(); GD.PushError("NEW_LOCAL_MAP105_FAILED " + error); GetTree().Quit(1);
        }
    }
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
