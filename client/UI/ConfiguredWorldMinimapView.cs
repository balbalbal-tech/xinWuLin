using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

// NEW read-only wiring of the existing original minimap projection and artwork
// into the independent configured explorer. No navigation callback or protocol.
public partial class ConfiguredWorldMinimapView : Control
{
    private (uint Map,long Epoch,ulong Actor)? owner;
    private AtlasTexture? crop;
    private ImageTexture? texture;
    private TextureRect? picture,marker;
    private Label? caption;
    private Node2D? facing;
    private const string Hint="原小地图 · NEW只读接线\n本机呈现位置，非额外服务器确认\n点击、拖动、滚轮不寻路或传送\n仅自身位置与实际呈现朝向；其他角色未接入";
    public override void _Ready()
    {
        Name="ConfiguredExplorerMinimap";Theme=Ui.MakeTheme();Visible=false;MouseFilter=MouseFilterEnum.Stop;MouseForcePassScrollEvents=false;
        Ui.Anchor(this,LayoutPreset.TopRight,new(-380,120),new(246,254));
        var clip=new Control{Name="ExplorerMinimapClip",Size=new(246,206),ClipContents=true,MouseFilter=MouseFilterEnum.Stop,MouseForcePassScrollEvents=false,TooltipText=Hint};AddChild(clip);
        picture=new TextureRect{Name="ExplorerMinimapImage",ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode=TextureRect.StretchModeEnum.Scale,MouseFilter=MouseFilterEnum.Ignore};clip.AddChild(picture);Ui.Fill(picture);
        marker=new TextureRect{Name="ExplorerMinimapSelf",Size=new(16,16),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,MouseFilter=MouseFilterEnum.Ignore};clip.AddChild(marker);
        // NEW indicator geometry, not a claimed recovery of an original arrow sprite.
        facing=new Node2D{Name="ExplorerMinimapFacing",Position=marker.Size/2,Visible=false};
        facing.AddChild(new Line2D{Name="FacingStem",Points=[new(0,-4),new(0,-12)],Width=2,DefaultColor=Ui.Jade,Antialiased=true});
        facing.AddChild(new Polygon2D{Name="FacingTip",Polygon=[new(0,-17),new(-4,-9),new(4,-9)],Color=Ui.Jade});
        marker.AddChild(facing);
        caption=new Label{Name="ExplorerMinimapCaption",Position=new(0,210),Size=new(246,44),MouseFilter=MouseFilterEnum.Stop,
            MouseForcePassScrollEvents=false,TooltipText=Hint,ClipText=true,HorizontalAlignment=HorizontalAlignment.Center};AddChild(caption);
        caption.AddThemeFontSizeOverride("font_size",18);caption.AddThemeColorOverride("font_outline_color",Colors.Black);caption.AddThemeConstantOverride("outline_size",3);
    }
    public void BindOwner(uint map,long epoch,ulong actor)
    {
        RetireOwner();
        if(actor==0||picture is null||marker is null||ConfiguredWorldMinimapMap.Resolve(map) is not{} entry||
            !Godot.FileAccess.FileExists(entry.TexturePath)||!Godot.FileAccess.FileExists("res://assets/ui/source_icons.png"))return;
        try
        {
            using var image=new Image();
            if(image.LoadPngFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),entry.TexturePath[6..],CancellationToken.None))!=Error.Ok||image.IsEmpty())return;
            var icon=SourceIcons.Get("icon_zishen");
            if(icon is not AtlasTexture{Atlas:{} atlas}||atlas.GetWidth()<=0||atlas.GetHeight()<=0)return;
            texture=ImageTexture.CreateFromImage(image);crop=new AtlasTexture{Atlas=texture,FilterClip=true};picture.Texture=crop;marker.Texture=icon;
            owner=(map,epoch,actor);
        }
        catch(Exception e)when(e is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        {RetireOwner();}
    }
    public void Present(uint map,long epoch,ulong actor,double x,double z) => Present(map,epoch,actor,x,z,null);
    public void Present(uint map,long epoch,ulong actor,double x,double z,float? renderedYaw)
    {
        if(owner is not{} current||current!=(map,epoch,actor))return;
        Visible=false;
        if(crop is null||texture is null||marker is null||caption is null||
            ConfiguredWorldMinimapProjection.Project(map,x,z,true) is not{} view)return;
        var scale=texture.GetSize()/new Vector2(view.Map.Width,view.Map.Height);
        crop.Region=new Rect2(new Vector2((float)view.CropX,(float)view.CropY)*scale,new Vector2(246,206)*scale);
        marker.Position=new Vector2((float)view.MarkerX,(float)view.MarkerY)-marker.Size/2;
        if(facing is not null)
        {
            facing.Visible=ConfiguredMinimapFacing.TryProject(renderedYaw,out float rotation);
            if(facing.Visible)facing.Rotation=rotation;
        }
        caption.Text=view.Caption;Visible=true;
    }
    public void RetireOwner()
    {
        Visible=false;owner=null;
        if(facing is not null)facing.Visible=false;
        if(picture is not null)picture.Texture=null;
        if(marker is not null)marker.Texture=null;
        if(crop is not null){crop.Atlas=null;crop.Dispose();crop=null;}
        texture?.Dispose();texture=null;
    }
    public override void _ExitTree()=>RetireOwner();
}
