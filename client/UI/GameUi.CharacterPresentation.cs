using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public bool MobileBootstrapUiEnabled { get; init; }
    private SourceRolePreview? _sourceRolePreview;

    // Retain the NGUI label and source font. ResizeFreely still measures the
    // string; this last handler constrains its displayed size to a real cell.
    private static void BoundCharacterLabel(Label? label, Rect2 cell, bool ellipsize = false)
    {
        if (label is null) return;
        // A bounded single-line cell does not use NGUI's wrapped shrink-to-fit
        // pass. Leaving wrapping enabled can collapse short source headings.
        label.AutowrapMode = TextServer.AutowrapMode.Off;
        label.AddThemeFontSizeOverride("font_size", 30);
        label.ClipText = ellipsize;
        if (ellipsize)
        {
            label.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            label.SetMeta("character_ellipsized_name", true);
        }
        label.SetMeta("character_text_cell", cell);
        bool fitting = false;
        void Fit()
        {
            if (fitting || !GodotObject.IsInstanceValid(label) || label.IsQueuedForDeletion()) return;
            fitting = true;
            try
            {
                // A wrapped Label can retain its initial tall minimum size even
                // after wrapping is disabled. Measure the current source glyphs
                // instead of shrinking against that stale control rectangle.
                var measured = label.GetThemeFont("font").GetStringSize(label.Text, HorizontalAlignment.Left, -1, label.GetThemeFontSize("font_size"));
                float heightScale = Math.Min(1, cell.Size.Y / Math.Max(1, measured.Y));
                float scale = ellipsize ? heightScale : Math.Min(heightScale, cell.Size.X / Math.Max(1, measured.X));
                // Long selector names retain the source glyph height. Godot
                // renders the overflow as an ellipsis; the full name stays in
                // Text, the source row tooltip and the selected detail field.
                label.Size = new Vector2(ellipsize ? Math.Min(Math.Max(1, measured.X), cell.Size.X / scale) : Math.Max(1, measured.X), Math.Max(1, measured.Y));
                label.Scale = Vector2.One * scale;
                label.Position = cell.Position + new Vector2(0, (cell.Size.Y - label.Size.Y * scale) / 2);
                label.TooltipText = label.Text;
            }
            finally { fitting = false; }
        }
        label.MinimumSizeChanged += Fit;
        label.Resized += Fit;
        Fit();
    }
    private static void PlaceCharacterLabel(SourcePrefabView p, string name, Vector2 center, Vector2 size)
    {
        if (p.Object(name) is not { } owner || p.Component<Label>(name) is not { } label) return;
        owner.Position = center;
        BoundCharacterLabel(label, new Rect2(-size / 2, size));
    }
    private static void ArrangeCharacterSlot(Control slot)
    {
        BoundCharacterLabel(SourcePrefabView.ChildComponent<Label>(slot, "$roleName"), new Rect2(0, -18, 235, 36), ellipsize: true);
        BoundCharacterLabel(SourcePrefabView.ChildComponent<Label>(slot, "$clsName"), new Rect2(0, -18, 270, 36));
        BoundCharacterLabel(SourcePrefabView.ChildComponent<Label>(slot, "$lv"), new Rect2(-42, -18, 42, 36));
    }
    private static void ArrangeCharacterDetails(SourcePrefabView p)
    {
        if (p.Object("Info") is not { } info) return;
        info.Position = new Vector2(0, 236);
        // Source 426x166 Info panel has six 24px rows for 30px text. Give those
        // same fields six 42px rows, within the free area above EnterGameBtn.
        foreach (var graphic in info.GetChildren().OfType<Control>().Where(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "Sprite").SelectMany(c => c.GetChildren().OfType<SourcePrefabImage>()))
        { graphic.Position = new Vector2(-302, -137); graphic.Size = new Vector2(604, 274); }
        if (SourcePrefabView.ChildNamed(info, "Title") is { } title)
        {
            title.Position = Vector2.Zero;
            var fields = new[] { ("Name", -110f), ("Career", -68f), ("Exp", -26f), ("Map", 16f), ("Time", 58f), ("IP", 100f) };
            foreach (var (name, y) in fields)
                if (SourcePrefabView.ChildNamed(title, name) is { } owner && SourcePrefabView.ChildComponent<Label>(title, name) is { } label)
                { owner.Position = new Vector2(-280, y); BoundCharacterLabel(label, new Rect2(0, -18, 130, 36)); }
            if (SourcePrefabView.ChildNamed(title, "Level") is { } level)
            { level.Position = new Vector2(160, -68); BoundCharacterLabel(SourcePrefabView.ChildComponent<Label>(title, "Level"), new Rect2(0, -18, 60, 36)); }
        }
        foreach (var (name, y) in new[] { ("$RoleName", -110f), ("$RoleCareer", -68f), ("$RoleMap", 16f), ("$time", 58f), ("$ip", 100f) })
        {
            if (p.Object(name) is { } owner) owner.Position = new Vector2(-136, y);
            BoundCharacterLabel(p.Component<Label>(name), new Rect2(0, -18, name == "$RoleCareer" ? 270 : 418, 36));
        }
        if (p.Object("$RoleLevel") is { } value) value.Position = new Vector2(235, -68);
        BoundCharacterLabel(p.Component<Label>("$RoleLevel"), new Rect2(0, -18, 48, 36));
        if (p.Object("exp_bar") is { } exp) exp.Position = new Vector2(-136, -26);
        if (p.Object("$expLbl") is { } expText) expText.Position = Vector2.Zero;
        BoundCharacterLabel(p.Component<Label>("$expLbl"), new Rect2(0, -18, 418, 36));
        // No selector experience fraction is authenticated. Preserve its controls
        // but suppress the unbound fill, instead of displaying a full bar.
        p.SetFill("$Slider/Foreground", 0);
        p.SetVisible("$StewardSlider", false);
        // Move the retained age notice out of the model viewport, unchanged art.
        if (p.Object("$18Sprite") is { } age) age.Position = new Vector2(-754, -470);
    }
    private static void ArrangeAdventureCreator(SourcePrefabView p)
    {
        // Align text to its retained title sprite after both source parents have
        // applied their offsets, including aspect-ratio changes.
        foreach (var (name, frame) in new[] { ("SelectMenPai", "Sprite"), ("SelectCareer", "Sprite (1)"), ("SelectTiXing", "Sprite (2)"), ("MenPaiMiaoSu", "Sprite (3)") })
        {
            if (p.Object(name) is not { } owner || p.Component<Label>(name) is not { } headingLabel || p.Component<SourcePrefabImage>(frame) is not { } graphic || owner.GetParent() is not Control parent) continue;
            BoundCharacterLabel(headingLabel, new Rect2(-140, -18, 280, 36));
            void Align() { if (GodotObject.IsInstanceValid(owner)) owner.Position = parent.GetGlobalTransform().AffineInverse() * graphic.GetGlobalRect().GetCenter(); }
            p.Resized += Align; Align();
        }
        if (p.Object("RotationRole") is { } rotation && rotation.GetParent() is Control rotationParent && p.Component<Button>("$LeftRotation") is { } left && p.Component<Button>("$RightRotation") is { } right)
        {
            BoundCharacterLabel(p.Component<Label>("RotationRole"), new Rect2(-90, -18, 180, 36));
            void Align() { if (GodotObject.IsInstanceValid(rotation)) rotation.Position = rotationParent.GetGlobalTransform().AffineInverse() * ((left.GetGlobalTransform() * (left.Size / 2) + right.GetGlobalTransform() * (right.Size / 2)) / 2); }
            p.Resized += Align; Align();
        }
        // Description starts below the retained heading, inside its source frame.
        if (p.Object("$miaosu") is { } text) text.Position = new Vector2(525, -80);
        if (p.Component<Label>("$miaosu") is { } label) label.VerticalAlignment = VerticalAlignment.Top;
    }
    private void ClearCharacterPreview()
    {
        if (_sourceRolePreview is not null && GodotObject.IsInstanceValid(_sourceRolePreview))
        { _sourceRolePreview.GetParent()?.RemoveChild(_sourceRolePreview); _sourceRolePreview.QueueFree(); }
        _sourceRolePreview = null;
    }
    private bool ShowCharacterPreview(SourcePrefabView p, uint appearance, string gender, bool creator)
    {
        ClearCharacterPreview();
        if (p.Object("$RoleModel") is not { } model) return false;
        var button = p.Component<Button>("$RoleModel");
        if (button is not null) { button.Disabled = true; button.TooltipText = "此角色外观预览尚未开放"; }
        if (MobileBootstrapUiEnabled && (appearance != 1011 || gender != "male"))
        {
            const string notice = "静态引导仅提供男侠1011预览；此角色仍保留，进入资格由服务器确认";
            if (button is not null) button.TooltipText = notice;
            SetStatus(notice);
            return false;
        }
        if (!AdventureAvatarAssets.Supports(appearance,gender)) return false;
        // Keep the original model interaction node. Its authored 3D quaternion
        // is not a 2D rotation: place the viewport in the same parent canvas.
        model.Rotation = 0; model.Scale = Vector2.One;
        model.Position = creator ? new Vector2(60, -210) : new Vector2(0, -426);
        var preview = new SourceRolePreview { Name = gender == "female" ? "OriginalFemale10212Preview" : "OriginalMale1011Preview", Position = model.Position, Size = creator ? new Vector2(450, 480) : new Vector2(420, 486) };
        preview.Position -= new Vector2(preview.Size.X / 2, 0);
        model.GetParent().AddChild(preview); _sourceRolePreview = preview;
        bool loaded = preview.LoadOriginal(appearance,gender);
        if (button is not null)
        {
            button.Position = new Vector2(-preview.Size.X / 2, 0); button.Size = preview.Size;
            button.Disabled = !loaded; button.TooltipText = loaded ? "点击旋转角色外观" : "原角色资源加载失败";
            button.MouseFilter = MouseFilterEnum.Stop;
            if (!button.HasMeta("original_preview_rotation"))
            { button.SetMeta("original_preview_rotation", true); button.Pressed += () => { if (_sourceCharacterView == p) _sourceRolePreview?.Rotate(30); }; }
        }
        foreach (var (name, degrees) in new[] { ("$LeftRotation", -30f), ("$RightRotation", 30f) })
            if (p.Component<Button>(name) is { } rotate)
            {
                if (!rotate.HasMeta("original_preview_rotation"))
                {
                    rotate.SetMeta("original_preview_rotation", true);
                    p.Bind(name, () => { if (_sourceCharacterView == p) _sourceRolePreview?.Rotate(degrees); }, name == "$LeftRotation" ? "CharacterRotateLeft" : "CharacterRotateRight");
                }
                rotate.Disabled = !loaded; rotate.TooltipText = loaded ? "旋转角色外观" : "原角色资源加载失败";
            }
        return loaded;
    }
}

/// <summary>Finite, presentation-only original 1011 viewport. Owns its model
/// cache; leaving the source form synchronously removes actor ordering entries.</summary>
internal partial class SourceRolePreview : Control
{
    private readonly SourceModelLoader _loader = new(1, 4 * 1024 * 1024);
    private SubViewport? _viewport;
    private TextureRect? _texture;
    private ActorView? _actor;
    private Camera3D? _camera;
    private float _heading = 180;
    internal static int LivePreviews { get; private set; }
    internal static int LiveCachedModels { get; private set; }
    internal float Heading => _heading;
    internal bool IsPreviewReady => _actor is not null;
    internal Vector2I RenderSize => _viewport?.Size ?? Vector2I.Zero;
    public override void _Process(double delta)
    {
        if (_released || _viewport is null) return;
        var displayed = Size * GetGlobalTransform().Scale.Abs();
        float scale = Math.Min(1, 1024 / Math.Max(1, Math.Max(displayed.X, displayed.Y)));
        var pixels = new Vector2I(Math.Max(1, Mathf.RoundToInt(displayed.X * scale)), Math.Max(1, Mathf.RoundToInt(displayed.Y * scale)));
        if (_viewport.Size != pixels) _viewport.Size = pixels;
        _viewport.RenderTargetUpdateMode = IsVisibleInTree() ? SubViewport.UpdateMode.Always : SubViewport.UpdateMode.Disabled;
    }
    private bool _counted, _released;
    internal bool LoadOriginal(uint appearance=1011, string gender="male")
    {
        MouseFilter = MouseFilterEnum.Ignore; ZIndex = 9; ZAsRelative = false;
        try
        {
            AdventureAvatarAssets.Verify(ProjectSettings.GlobalizePath("res://"),appearance,gender,CancellationToken.None);
            _viewport = new SubViewport { Name = "OriginalRoleViewport", OwnWorld3D = true, TransparentBg = true, Size = new Vector2I(512, Mathf.CeilToInt(512 * Size.Y / Size.X)), RenderTargetUpdateMode = SubViewport.UpdateMode.Always, HandleInputLocally = false };
            AddChild(_viewport);
            _texture = new TextureRect { Name = "OriginalRoleTexture", MouseFilter = MouseFilterEnum.Ignore, Texture = _viewport.GetTexture(), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale };
            AddChild(_texture); Ui.Fill(_texture);
            _actor = new ActorView(); _viewport.AddChild(_actor);
            _actor.Initialize(0, "", AdventureAvatarAssets.Model(appearance,gender), Colors.White, true, _loader);
            if (!Descendants(_actor).OfType<Node3D>().Any(model => AdventureAvatarAssets.IsExactLoadedAvatar(model,appearance,gender))) throw new InvalidDataException("preview_source_mismatch");
            _actor.SetSourceHeading(_heading);
            _camera = new Camera3D { Name = "OriginalRoleCamera", Projection = Camera3D.ProjectionType.Orthogonal, Near = .001f, Far = 30, RotationDegrees = new Vector3(-90, 0, 0), Position = new Vector3(0, 10, -.5f), Size = 1.7f, Current = true };
            _viewport.AddChild(_camera); _viewport.AddChild(new SourceRenderOrder());
            LivePreviews++; LiveCachedModels += _loader.Count; _counted = true;
            return true;
        }
        catch (Exception error)
        {
            GD.Print("ORIGINAL_ROLE_PREVIEW_FAILED " + error.GetType().Name + " " + error.Message);
            Release(); Visible = false; return false;
        }
    }
    internal void Rotate(float degrees)
    { if (_released || _actor is null) return; _heading = Mathf.PosMod(_heading + degrees, 360); _actor.SetSourceHeading(_heading); }
    // The source camera's orthographic half-height is .85. Keep that framing
    // around the projected 1011 standing pose. Mesh.GetAabb describes the bind
    // geometry rather than the skinned pose, so centering on it clips the actor.
    private static IEnumerable<Node> Descendants(Node root)
    { foreach (var child in root.GetChildren()) { yield return child; foreach (var node in Descendants(child)) yield return node; } }
    private void Release()
    {
        if (_released) return; _released = true;
        if (_texture is not null && GodotObject.IsInstanceValid(_texture)) _texture.Texture = null;
        if (_actor is not null && GodotObject.IsInstanceValid(_actor))
        { foreach (var mesh in Descendants(_actor).OfType<MeshInstance3D>()) SourceRenderOrder.Forget(mesh); _actor.GetParent()?.RemoveChild(_actor); _actor.QueueFree(); }
        _actor = null;
        if (_counted) { LivePreviews--; LiveCachedModels -= _loader.Count; _counted = false; }
        _loader.Dispose();
        if (_viewport is not null && GodotObject.IsInstanceValid(_viewport)) _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
    }
    public override void _ExitTree() => Release();
}
