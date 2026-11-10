using Godot;
using System.Text;
using System.Text.RegularExpressions;
namespace Jianxia2.Client.UI;

public partial class SourcePrefabView
{
    // Adapts NGUI's color encoding to Godot shaping without changing source
    // font, authored origin, width, point size, depth or frame artwork.
    public RichTextLabel? SetRichText(string name,string sourceText,string npcName="",string playerName="")
        => SetRichTextLabel(Component<Label>(name),sourceText,npcName,playerName);
    public RichTextLabel? SetRichTextWithin(Control root,string name,string sourceText)
        => SetRichTextLabel(ChildComponent<Label>(root,name),sourceText,"","");
    private static RichTextLabel? SetRichTextLabel(Label? original,string sourceText,string npcName,string playerName)
    {
        if(original==null)return null;
        var owner=(Control)original.GetParent();var rich=Descendants(owner).OfType<RichTextLabel>().FirstOrDefault();
        if(rich==null)
        {
            rich=new RichTextLabel{Name="SourceRichText",Position=original.Position,Size=original.Size,MouseFilter=MouseFilterEnum.Ignore,ScrollActive=false,FitContent=true,BbcodeEnabled=true,ZIndex=original.ZIndex,ZAsRelative=original.ZAsRelative};
            foreach(string kind in new[]{"normal_font","bold_font","italics_font","bold_italics_font","mono_font"})rich.AddThemeFontOverride(kind,original.GetThemeFont("font"));
            rich.AddThemeFontSizeOverride("normal_font_size",original.GetThemeFontSize("font_size"));rich.AddThemeColorOverride("default_color",original.GetThemeColor("font_color"));rich.AddThemeColorOverride("font_outline_color",original.GetThemeColor("font_outline_color"));rich.AddThemeConstantOverride("outline_size",original.GetThemeConstant("outline_size"));owner.AddChild(rich);original.Visible=false;
        }
        rich.SetMeta("unity_source_text",sourceText);rich.Text=NguiText(sourceText,npcName,playerName);var plain=PlainSourceText(sourceText,npcName,playerName);original.Text=plain;
        var font=original.GetThemeFont("font");float height=font.GetMultilineStringSize(plain,HorizontalAlignment.Left,original.Size.X,original.GetThemeFontSize("font_size")).Y;
        float minimum=original.HasMeta("unity_minimum_source_height")?original.GetMeta("unity_minimum_source_height").AsSingle():original.Size.Y;rich.Size=new Vector2(original.Size.X,Math.Max(minimum,height));return rich;
    }
    private static readonly Regex NguiTag=new(@"\[(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8}|-|/?[bius])\]",RegexOptions.Compiled);
    public static string PlainSourceText(string value,string npc="",string player="")=>NguiTag.Replace(value,"").Replace("NpcName",npc).Replace("PlayerName",player);
    private static string EscapeBb(string value)=>value.Replace("[","[lb]");
    private static string NguiText(string value,string npc,string player)
    {
        var text=new StringBuilder();int cursor=0,colors=0;
        string Literal(string s)=>EscapeBb(s).Replace("NpcName",EscapeBb(npc)).Replace("PlayerName",EscapeBb(player));
        foreach(Match match in NguiTag.Matches(value))
        {
            text.Append(Literal(value[cursor..match.Index]));string tag=match.Value[1..^1];
            if(tag=="-"){if(colors>0){text.Append("[/color]");colors--;}}
            else if(tag.Length is 6 or 8){text.Append("[color=#").Append(tag).Append(']');colors++;}
            else text.Append('[').Append(tag).Append(']');cursor=match.Index+match.Length;
        }
        text.Append(Literal(value[cursor..]));while(colors-->0)text.Append("[/color]");return text.ToString();
    }
    public static Rect2 BoundsIn(Control item,Control ancestor)
    {
        var transform=Transform2D.Identity;for(Node? n=item;n!=null&&n!=ancestor;n=n.GetParent())if(n is Control c)transform=c.GetTransform()*transform;
        return transform*new Rect2(Vector2.Zero,item.Size);
    }
    public static Rect2 VisibleWidgetBounds(Control root)
    {
        bool first=true;Rect2 result=default;
        foreach(var c in new[]{root}.Concat(Descendants(root)).Where(c=>c.Visible&&c.Size.X>0&&c.Size.Y>0&&c is Label or RichTextLabel or SourcePrefabImage or Button))
        {
            bool active=true;for(Node? n=c;n!=null&&n!=root;n=n.GetParent())if(n is Control p&&!p.Visible){active=false;break;}if(!active)continue;
            var r=BoundsIn(c,root);result=first?r:result.Merge(r);first=false;
        }
        return result;
    }
    public SourceScrollRegion MakeScroll(Control parent,Rect2 rect,Control content,string qaName="SourceScroll")
    {
        var p=content.Position;var region=new SourceScrollRegion{Name=qaName,Position=rect.Position,Size=rect.Size,ClipContents=true,MouseFilter=MouseFilterEnum.Stop};parent.AddChild(region);content.Reparent(region,false);content.Position=p-rect.Position;region.SetContent(content);return region;
    }
    public SourceScrollRegion? MakePanelScroll(Control panel,string qaName="SourceScroll",bool resetFromSource=false)
    {
        if(PanelClip(panel)is not Rect2 bounds)return null;
        var children=panel.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray();var content=new Control{Name="SourcePanelContent",MouseFilter=MouseFilterEnum.Ignore};panel.AddChild(content);
        foreach(var child in children){var pos=child.Position;child.Reparent(content,false);child.Position=pos;}
        var region=MakeScroll(panel,bounds,content,qaName);
        if(resetFromSource)
        {
            var scroll=SerializedNode(panel).GetProperty("components").EnumerateArray().Select(c=>c.GetProperty("serialized")).FirstOrDefault(c=>c.TryGetProperty("relativePositionOnReset",out _));
            if(scroll.ValueKind==System.Text.Json.JsonValueKind.Object&&I(scroll,"movement")==1)
            {
                var position=V(J(scroll,"relativePositionOnReset"));int pivot=I(scroll,"contentPivot");region.SetMeta("unity_scroll_reset_position",position);region.SetMeta("unity_scroll_content_pivot",pivot);
                // NEW binding of the preserved reset parameters. The pinned
                // project has neither QuestListForm nor UIScrollView consumer.
                region.ResetVertical(position.Y);region.SetMeta("unity_scroll_reset_binding","source-parameters-new-binding");
            }
        }
        return region;
    }
    public void ReflowSourceTable(Control table)
    {
        var config=SerializedNode(table).GetProperty("components").EnumerateArray().Select(c=>c.GetProperty("serialized")).FirstOrDefault(c=>c.TryGetProperty("columns",out _));
        if(config.ValueKind!=System.Text.Json.JsonValueKind.Object||I(config,"columns")!=1)return;
        var children=table.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")&&c.Visible).ToArray();if(children.Length==0)return;
        if(I(config,"sorting")==1)children=children.OrderBy(c=>c.Name.ToString(),StringComparer.Ordinal).ToArray();else if(I(config,"sorting")==3)children=children.OrderBy(c=>c.Position.Y).ToArray();
        float padding=F(J(config,"padding"),"y"),cursor=children[0].Position.Y+VisibleWidgetBounds(children[0]).Position.Y;
        foreach(var child in children){var bounds=VisibleWidgetBounds(child);child.Position=new Vector2(child.Position.X,cursor-bounds.Position.Y);cursor+=bounds.Size.Y+padding*2;}
    }
}

/// <summary>Invisible adapter for the original clipping rectangle and wheel/drag
/// host. It adds no art or replacement scrollbar and cannot scroll beyond text.</summary>
public partial class SourceScrollRegion : Control
{
    private Control? _content;private Vector2 _origin;private bool _dragging;private float _dragStart,_offsetStart;
    public float Offset {get;private set;} public float Maximum {get;private set;} public bool AtBottom=>Offset>=Maximum-.5f;
    public event Action? Changed;public event Action? Activated;
    public void SetContent(Control content){_content=content;_origin=content.Position;RefreshBounds();}
    public void ResetVertical(float normalizedPosition)
    {
        if(_content==null)return;var bounds=SourcePrefabView.VisibleWidgetBounds(_content);float value=Math.Clamp(normalizedPosition,0,1);_origin.Y=-bounds.Position.Y+Math.Max(0,Size.Y-bounds.Size.Y)*value;Maximum=Math.Max(0,bounds.Size.Y-Size.Y);SetOffset(Maximum*value);
    }
    public void RefreshBounds(){if(_content==null)return;Maximum=Math.Max(0,_origin.Y+SourcePrefabView.VisibleWidgetBounds(_content).End.Y-Size.Y);SetOffset(Offset);}
    public void SetOffset(float value){Offset=Math.Clamp(value,0,Maximum);if(_content!=null)_content.Position=_origin-new Vector2(0,Offset);Changed?.Invoke();}
    // NEW wheel granularity: never jump across a small serialized viewport.
    // Large regions retain the existing 90 local-unit notch; drag/factor handling is unchanged.
    private static float WheelDistance(float viewportHeight)=>float.IsFinite(viewportHeight)&&viewportHeight>0?Math.Min(90f,viewportHeight*.5f):0f;
    public override void _GuiInput(InputEvent e)
    {
        if(e is InputEventMouseButton m)
        {
            if(m.Pressed&&m.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp){RefreshBounds();float step=WheelDistance(Size.Y);SetOffset(Offset+(m.ButtonIndex==MouseButton.WheelDown?step:-step));AcceptEvent();}
            if(m.ButtonIndex==MouseButton.Left){if(!m.Pressed&&_dragging&&Math.Abs(m.Position.Y-_dragStart)<6)Activated?.Invoke();_dragging=m.Pressed;if(m.Pressed){_dragStart=m.Position.Y;_offsetStart=Offset;}}
        }
        if(e is InputEventMouseMotion motion&&_dragging){SetOffset(_offsetStart+_dragStart-motion.Position.Y);AcceptEvent();}
    }
}

/// <summary>Godot GUI hit testing uses tree order rather than CanvasItem z.
/// Honor the serialized NGUI panel/widget depth before accepting a collider.</summary>
public partial class SourceDepthButton : Button
{
    public SourcePrefabView? SourceView;
    private bool ContainsCanvasPoint(Vector2 point)
    {
        if(!IsVisibleInTree()||MouseFilter==MouseFilterEnum.Ignore||IsQueuedForDeletion())return false;
        if(!new Rect2(Vector2.Zero,Size).HasPoint(GetGlobalTransform().AffineInverse()*point))return false;
        for(Node? n=GetParent();n!=null;n=n.GetParent())if(n is Control c&&c.ClipContents&&!new Rect2(Vector2.Zero,c.Size).HasPoint(c.GetGlobalTransform().AffineInverse()*point))return false;
        return true;
    }
    public override bool _HasPoint(Vector2 point)
    {
        if(!new Rect2(Vector2.Zero,Size).HasPoint(point))return false;
        if(SourceView==null)return true;var canvasPoint=GetGlobalTransform()*point;
        foreach(var other in SourceView.HitButtons)
            if(other!=this&&GodotObject.IsInstanceValid(other)&&other.ZIndex>ZIndex&&other.ContainsCanvasPoint(canvasPoint))return false;
        return true;
    }
}
