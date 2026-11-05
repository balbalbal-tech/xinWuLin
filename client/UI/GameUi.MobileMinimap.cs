using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.OrdinaryObjects;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private Control? _mobileMinimapGroup;
    private Control? _mobileMinimapMonsterLayer;
    private Texture2D? _mobileMinimapMonsterIcon;
    private readonly Dictionary<object,(object Death,TextureRect Dot)> _mobileMinimapMonsters = [];
    private TextureRect? _mobileMinimapMarker;
    private Label? _mobileMinimapCaption;
    private AtlasTexture? _mobileMinimapCrop;
    private MobileMapPresentation? _mobileMinimapMap;
    private const string MobileMinimapHint = "原小地图（NEW只读接线）。位置来自当前本机移动呈现预测，并非额外服务器确认；圆点只表示位置，不表示朝向。点击不会寻路或传送。怪物点仅显示地图8当前已接收的存活1183对象，位置沿现有本机呈现；不显示NPC、玩家或队伍关系。";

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
            _mobileMinimapMonsterLayer = new Control { Name = "MobileMinimapMonsters", MouseFilter = MouseFilterEnum.Ignore };
            clip.AddChild(_mobileMinimapMonsterLayer); Ui.Fill(_mobileMinimapMonsterLayer);
            _mobileMinimapMonsterIcon = SourceIcons.Get("icon_guaiwu");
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

    private void ObserveMobileMinimap(MobileBootstrapSnapshot snapshot, MobileMotionPresentation? motion, bool motionCurrent, New_OrdinaryRenderScope? minimapScope = null)
    {
        if (_mobileMinimapGroup is not { } group || !GodotObject.IsInstanceValid(group)) return;
        group.Visible = false;
        foreach(var item in _mobileMinimapMonsters.Values) if(GodotObject.IsInstanceValid(item.Dot))item.Dot.Visible=false;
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
        ObserveMobileMinimapMonsters(MobileMinimapMonsterProjection.Project(snapshot,map,minimapScope,view));
        caption.Text = view.Caption; group.Visible = true;
    }

    private void ObserveMobileMinimapMonsters(IReadOnlyList<MobileMinimapMonsterMarker> values)
    {
        if(_mobileMinimapMonsterLayer is not{} layer||!GodotObject.IsInstanceValid(layer)||
            _mobileMinimapMonsterIcon is not{} icon||icon.GetWidth()<=0||icon.GetHeight()<=0)return;
        var current=values.Select(x=>x.CreationIdentity).ToHashSet();
        foreach(var key in _mobileMinimapMonsters.Keys.Where(key=>!current.Contains(key)).ToArray())
        {var old=_mobileMinimapMonsters[key].Dot;if(GodotObject.IsInstanceValid(old)){old.Visible=false;old.QueueFree();}_mobileMinimapMonsters.Remove(key);}
        foreach(var value in values)
        {
            if(_mobileMinimapMonsters.TryGetValue(value.CreationIdentity,out var prior)&&
                (!ReferenceEquals(prior.Death,value.DeathIdentity)||!GodotObject.IsInstanceValid(prior.Dot)))
            {if(GodotObject.IsInstanceValid(prior.Dot)){prior.Dot.Visible=false;prior.Dot.QueueFree();}_mobileMinimapMonsters.Remove(value.CreationIdentity);}
            if(!_mobileMinimapMonsters.TryGetValue(value.CreationIdentity,out var entry))
            {
                var dot=new TextureRect {Name="MobileMinimapMonster_"+value.Guid.Uid,Texture=icon,Size=new(6,6),
                    ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter=MouseFilterEnum.Ignore};
                layer.AddChild(dot);entry=(value.DeathIdentity,dot);_mobileMinimapMonsters.Add(value.CreationIdentity,entry);
            }
            entry.Dot.Position=new Vector2((float)value.X,(float)value.Y)-entry.Dot.Size/2;
            entry.Dot.Visible=true;
        }
    }

    private void ResetMobileMinimap()
    {
        if (_mobileMinimapGroup is { } group && GodotObject.IsInstanceValid(group)) { group.Visible = false; group.QueueFree(); }
        _mobileMinimapMonsters.Clear(); _mobileMinimapMonsterLayer=null; _mobileMinimapMonsterIcon=null;
        _mobileMinimapGroup = null; _mobileMinimapMarker = null; _mobileMinimapCaption = null;
        _mobileMinimapCrop = null; _mobileMinimapMap = null;
    }
}
