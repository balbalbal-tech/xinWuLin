using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private Control? _mobileMinimapGroup;
    private TextureRect? _mobileMinimapMarker;
    private Label? _mobileMinimapCaption;
    private AtlasTexture? _mobileMinimapCrop;
    private MobileMapPresentation? _mobileMinimapMap;
    private const string MobileMinimapHint = "原小地图（NEW只读接线）。位置来自当前本机移动呈现预测，并非额外服务器确认；圆点只表示位置，不表示朝向。点击不会寻路或传送。";

    private void BindMobileMinimap(Control regions)
    {
        ResetMobileMinimap();
        _mobileMinimapMap = _mobileHudMap;
        if (_mobileHudMap is not { } owner || MobileMinimapMap.Resolve(owner.InstanceGuid.MapId) is not { } map) return;
        // One bounded load per HUD/map. Unknown/missing images stay hidden; no
        // generated map, old-map texture or file lookup based on server text.
        if (!Godot.FileAccess.FileExists(map.TexturePath) || !Godot.FileAccess.FileExists("res://assets/ui/source_icons.png")) return;
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), map.TexturePath[6..], CancellationToken.None);
            using var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok || image.IsEmpty()) return;
            var marker = SourceIcons.Get("icon_zishen"); // Existing original self-dot adapter; no guessed facing arrow.
            if (marker is not AtlasTexture { Atlas: { } atlas } || atlas.GetWidth() <= 0 || atlas.GetHeight() <= 0) return;
            _mobileMinimapCrop = new AtlasTexture { Atlas = ImageTexture.CreateFromImage(image), FilterClip = true };
            var group = new Control { Name = "MobileMinimap", Visible = false, MouseFilter = MouseFilterEnum.Ignore };
            regions.AddChild(group); Ui.Anchor(group, LayoutPreset.TopRight, new(-270, 112), new(246, 254));
            _mobileMinimapGroup = group;
            var clip = new Control { Name = "MobileMinimapClip", Size = new(246, 206), ClipContents = true,
                MouseFilter = MouseFilterEnum.Stop, TooltipText = MobileMinimapHint };
            group.AddChild(clip);
            var picture = new TextureRect { Name = "OriginalMobileMinimap", Texture = _mobileMinimapCrop,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.Scale,
                MouseFilter = MouseFilterEnum.Ignore };
            clip.AddChild(picture); Ui.Fill(picture);
            _mobileMinimapMarker = new TextureRect { Name = "OriginalSelfPositionDot", Texture = marker, Size = new(16, 16),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore };
            clip.AddChild(_mobileMinimapMarker);
            _mobileMinimapCaption = new Label { Name = "MobileMinimapLocation", Position = new(0, 210), Size = new(246, 44),
                MouseFilter = MouseFilterEnum.Pass, TooltipText = MobileMinimapHint, ClipText = true,
                AutowrapMode = TextServer.AutowrapMode.Off, HorizontalAlignment = HorizontalAlignment.Center };
            if (_adventureHud?.Component<Label>("$playerName") is { } source)
                _mobileMinimapCaption.AddThemeFontOverride("font", source.GetThemeFont("font"));
            _mobileMinimapCaption.AddThemeFontSizeOverride("font_size", 18);
            _mobileMinimapCaption.AddThemeColorOverride("font_outline_color", Colors.Black);
            _mobileMinimapCaption.AddThemeConstantOverride("outline_size", 3);
            group.AddChild(_mobileMinimapCaption);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        { GD.PushWarning("mobile_minimap_unavailable:" + error.GetType().Name); ResetMobileMinimap(); }
    }

    private void ObserveMobileMinimap(MobileBootstrapSnapshot snapshot, MobileMotionPresentation? motion, bool motionCurrent)
    {
        if (_mobileMinimapGroup is not { } group || !GodotObject.IsInstanceValid(group)) return;
        group.Visible = false;
        if (_mobileMinimapCrop is not { Atlas: { } image } crop || _mobileMinimapMarker is not { } marker ||
            _mobileMinimapCaption is not { } caption || Page != "adventure" || !snapshot.Entered ||
            snapshot.Map is not { } map || snapshot.Hero is not { } hero ||
            !ReferenceEquals(map, _mobileHudMap) || !ReferenceEquals(map, _mobileMinimapMap) ||
            hero.Guid != map.HeroGuid || hero.InstanceGuid != map.InstanceGuid ||
            !snapshot.ContainsCreation(hero.Guid, hero) || motion is null ||
            MobileMinimapProjection.Project(map.InstanceGuid.MapId, motion.Position.X, motion.Position.Z, motionCurrent) is not { } view)
            return;
        var scale = image.GetSize() / new Vector2(view.Map.Width, view.Map.Height);
        crop.Region = new Rect2(new Vector2((float)view.CropX, (float)view.CropY) * scale,
            new Vector2(MobileMinimapProjection.ViewWidth, MobileMinimapProjection.ViewHeight) * scale);
        marker.Position = new Vector2((float)view.MarkerX, (float)view.MarkerY) - marker.Size / 2;
        caption.Text = view.Caption; group.Visible = true;
    }

    private void ResetMobileMinimap()
    {
        if (_mobileMinimapGroup is { } group && GodotObject.IsInstanceValid(group)) { group.Visible = false; group.QueueFree(); }
        _mobileMinimapGroup = null; _mobileMinimapMarker = null; _mobileMinimapCaption = null;
        _mobileMinimapCrop = null; _mobileMinimapMap = null;
    }
}
