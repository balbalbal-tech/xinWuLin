using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Local source-art inspection only. No GameConnection, account, player state,
// movement or GS coordinate conversion is created by this scene.
public partial class QuanzhouVisualAudit : Node3D
{
    private MapLoader? _map;
    private ActorView? _npc;
    private Camera3D? _camera;
    private Label? _caption;
    private bool _ready, _overview;
    private readonly Vec3 _clientCandidate = new(125.55599975585938f, 0, 52.40060043334961f);
    private const string ModelPath = "res://assets/characters/npc_10088.gltf";
    public override async void _Ready()
    {
        try
        {
            AddChild(new WorldEnvironment { Environment = new Godot.Environment
            { BackgroundMode = Godot.Environment.BGMode.Color, BackgroundColor = new Color("203c3c"), AmbientLightSource = Godot.Environment.AmbientSource.Color, AmbientLightColor = Colors.White, AmbientLightEnergy = 1 } });
            _camera = new Camera3D { Name = "OriginalProjectionCamera", Projection = Camera3D.ProjectionType.Orthogonal, Near = .001f, Far = 20.001f, RotationDegrees = new(-90, 0, 0), Current = true }; AddChild(_camera);
            _map = new MapLoader(); AddChild(_map); _map.LoadMap("res://assets/maps/10025_quanzhou/map.json");
            if (_map.MapId != 10025 || _map.SourceSpriteCount != 5475 || _map.SourceTileCellCount != 113321 || _map.BatchCount <= 0 || _map.LoadedTilemapBatchCount <= 0)
                throw new InvalidDataException("quanzhou_source_scope_mismatch");
            // Client export spawn24860/entry1449 is a presentation candidate.
            // Its worlddb-derived position/radius is never a GS gameplay rule.
            _npc = new ActorView(); AddChild(_npc); _npc.Initialize(24860, "李丰收（客户端展示候选）", ModelPath, Colors.LightGreen, nativePresentation: true);
            Vector3 point = _map.RenderActorPosition(_clientCandidate);
            _npc.UpdateState(point, false, false, snap: true); _npc.SetSourceScale(1); _npc.SetSourceHeading(270);
            var name = new Label3D { Text = "李丰收（展示候选）", Font = SourceFonts.Load("res://assets/fonts/simhei.ttf"), FontSize = 36, PixelSize = .007f, Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true, Modulate = Colors.LightGreen, OutlineSize = 8, Position = new(0, .08f, -1.12f) }; _npc.AddChild(name);
            var canvas = new CanvasLayer(); AddChild(canvas);
            var shade = new ColorRect { Color = new Color(0, 0, 0, .78f), Position = new(14, 14), Size = new(1170, 112), MouseFilter = Control.MouseFilterEnum.Ignore }; canvas.AddChild(shade);
            _caption = new Label { Position = new(28, 24), Size = new(1142, 104), MouseFilter = Control.MouseFilterEnum.Ignore };
            _caption.AddThemeFontOverride("font", SourceFonts.Load("res://assets/fonts/simhei.ttf")); _caption.AddThemeFontSizeOverride("font_size", 18); canvas.AddChild(_caption);
            SetView(false);
            for (int i = 0; i < 3; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            _ready = true;
            var report = new
            {
                scope = "independent source-art inspection; no game server connection", map = _map.MapId, sourceSprites = _map.SourceSpriteCount, sourceTileCells = _map.SourceTileCellCount,
                batches = _map.BatchCount, tilemapBatches = _map.LoadedTilemapBatchCount, npcModel = ModelPath, sourceHeading = _npc.SourceHeadingDegrees, sourceScale = _npc.SourceModelScale,
                clientPresentationCandidate = new { x = _clientCandidate.X, y = _clientCandidate.Y, z = _clientCandidate.Z, derivedFrom = "existing client worlddb export; not GS authority" },
                resolvedGodotPoint = new { x = point.X, y = point.Y, z = point.Z }, groundSampled = _map.TrySampleActorGround(_clientCandidate, out _),
                gsCanonicalAnchor = new { map = 100, x = 1607, y = 2970, transformApplied = false },
                loaded = true, realPixelScreenshotVerified = false, unknown = "general GS transform, server interaction distance, GS collision and playable scene integration"
            };
            string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            string folder = OS.GetEnvironment("QUANZHOU_VISUAL_OUTPUT");
            if (Directory.Exists(folder)) File.WriteAllText(Path.Combine(folder, "loaded.json"), json + "\n");
            GD.Print(json);
        }
        catch (Exception ex) { GD.PrintErr("QUANZHOU_VISUAL_AUDIT_FAILED: " + ex.Message); GetTree().Quit(1); }
    }
    private void SetView(bool overview)
    {
        _overview = overview;
        if (_camera is null || _map is null || _caption is null) return;
        if (overview) { var center = _map.SourceBounds.GetCenter(); _camera.Position = new(center.X, 14.001f, -center.Y); _camera.Size = 102; }
        else { var p = _map.RenderActorPosition(_clientCandidate); _camera.Position = new(p.X, p.Y + 14.001f, p.Z); _camera.Size = 7; }
        _caption.Text = "泉州原素材校验 · 客户端场景10025 · " + (overview ? "全景" : "李丰收展示候选") + "\n" +
            "原场景、887张纹理与原模型；尚未连接游戏服务器\n" +
            "GS100/(1607,2970)仍是独立规范位置；没有套用世界坐标变换或客户端交互半径\n" +
            "O：全景  N：NPC近景  F12：保存真实视口  Esc：关闭";
    }
    public override void _UnhandledInput(InputEvent e)
    {
        if (!_ready || e is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.Keycode == Key.O) SetView(true);
        else if (key.Keycode == Key.N) SetView(false);
        else if (key.Keycode == Key.Escape) GetTree().Quit();
        else if (key.Keycode == Key.F12)
        {
            string folder = OS.GetEnvironment("QUANZHOU_VISUAL_OUTPUT");
            if (Directory.Exists(folder))
            {
                using var picture = GetViewport().GetTexture().GetImage();
                if (picture.SavePng(Path.Combine(folder, "quanzhou-" + (_overview ? "overview-" : "npc-") + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff") + ".png")) != Error.Ok) GD.PushError("Screenshot save failed");
            }
        }
        else return;
        GetViewport().SetInputAsHandled();
    }
    public override void _ExitTree() { SourceModelLoader.Clear(); }
}
