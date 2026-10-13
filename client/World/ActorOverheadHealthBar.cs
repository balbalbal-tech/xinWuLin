using Godot;
using System.Security.Cryptography;

namespace Jianxia2.Client.World;

// UnitIcon2D/$baseObj/$playerHp, shared by original players and creatures.
// Retains source atlas pixels, 100x5 dimensions, nine-slice background and
// green/yellow/red thresholds. NEW only: current Godot camera/name projection.
internal partial class ActorOverheadHealthBar : Control
{
    internal const string TexturePath = "res://assets/ui/source/UI_BG_9edae7ec1a.png";
    internal const string TextureSha256 = "9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec";
    internal const float SourcePixelSize = .007f;
    internal static readonly Vector3 BarAnchor = new(0, .08f, -1.12f);
    internal static readonly Vector3 NameAnchor = BarAnchor + new Vector3(0, 0, -.07f);
    private static Texture2D? _atlas;
    private static StyleBoxTexture? _background;
    private static bool _resourceAttempted;
    private ActorView? _actor;
    internal OverheadHealthState? State { get; private set; }
    internal int ChangedDraws { get; private set; }
    internal static string ResourceDiagnostic { get; private set; } = "not_loaded";
    internal Rect2 ScreenBounds { get; private set; }

    internal void Bind(ActorView actor, int generation)
    {
        if (_actor is not null) throw new InvalidOperationException("overhead_owner_already_bound");
        _actor = actor; State = new(actor.EntityId, generation);
        Name = "SourceOverheadHealth"; MouseFilter = MouseFilterEnum.Ignore;
        // Actor interpolation runs at 0 and AdventureView's camera at 100.
        ProcessPriority = 110; ZIndex = 0; Visible = false;
        LoadSourceOnce();
    }
    private static void LoadSourceOnce()
    {
        if (_resourceAttempted) return;
        _resourceAttempted = true;
        try
        {
            // Verify the reused source PNG, including raw-file fallback without
            // an editor/import pass. No fabricated rectangle if source is absent.
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), TexturePath[6..], default, 4 * 1024 * 1024);
            if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != TextureSha256)
                throw new InvalidDataException("overhead_original_atlas_hash_mismatch");
            using var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.GetWidth() != 2048 || image.GetHeight() != 2048)
                throw new InvalidDataException("overhead_original_atlas_invalid");
            _atlas = ImageTexture.CreateFromImage(image);
            var region = new AtlasTexture { Atlas = _atlas, Region = new(1292, 945, 114, 15), FilterClip = true };
            _background = new StyleBoxTexture { Texture = region, TextureMarginLeft = 10, TextureMarginRight = 10,
                TextureMarginTop = 1, TextureMarginBottom = 1, ModulateColor = new(.4339623f, .4339623f, .4339623f, 1) };
            ResourceDiagnostic = "original_bg_0033_bg_0038_ready";
        }
        catch (Exception error)
        {
            ResourceDiagnostic = error.Message;
            GD.PushWarning("OVERHEAD_HEALTH_SOURCE_UNAVAILABLE " + error.GetType().Name + ": " + error.Message);
        }
    }
    internal bool Apply(uint entity, int generation, long revision, int hp, int maxHp)
    {
        if (State is not { } state) return false;
        bool changed = !state.HasValue || state.Hp != hp || state.MaxHp != maxHp;
        if (!state.TryApply(entity, generation, revision, hp, maxHp)) return false;
        if (changed) { ChangedDraws++; QueueRedraw(); }
        return true;
    }
    public override void _Process(double delta)
    {
        if (_actor is not { } actor || !GodotObject.IsInstanceValid(actor) || actor.IsQueuedForDeletion() ||
            State is not { } state || _background is null || GetViewport().GetCamera3D() is not { } camera)
        { Visible = false; return; }
        Vector3 world = actor.GlobalPosition + BarAnchor;
        if (!actor.IsVisibleInTree() || actor.Dead || camera.IsPositionBehind(world)) { Visible = false; return; }
        Vector2 point = camera.UnprojectPosition(world);
        Vector2 unit = camera.UnprojectPosition(world + camera.GlobalBasis.X.Normalized() * SourcePixelSize);
        float scale = point.DistanceTo(unit);
        if (!point.IsFinite() || !float.IsFinite(scale) || scale <= 0) { Visible = false; return; }
        ScreenBounds = new(point - new Vector2(50, 2.5f) * scale, new Vector2(100, 5) * scale);
        bool inViewport = GetViewportRect().Intersects(ScreenBounds, true);
        Visible = state.Show(actor.IsVisibleInTree(), actor.Dead, inViewport);
        if (!Visible) return;
        Position = point; Scale = Vector2.One * scale;
    }
    public override void _Draw()
    {
        if (_background is null || _atlas is null || State is not { HasValue: true } state) return;
        DrawStyleBox(_background, new Rect2(-50, -2.5f, 100, 5));
        float fraction = state.Fraction;
        if (fraction <= 0) return;
        Color color = state.ColorName == "green" ? new(0, 1, 0) : state.ColorName == "yellow" ? new(1, 1, 0) : new(1, 0, 0);
        // Foreground is source Simple sprite, clipped left-to-right by UISlider.
        DrawTextureRectRegion(_atlas, new Rect2(-50, -2.5f, 100 * fraction, 5),
            new Rect2(210, 1078, 32 * fraction, 32), color);
    }
}
