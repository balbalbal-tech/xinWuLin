using Godot;
namespace Jianxia2.Client.UI;

public static class Ui
{
    public static readonly Color Ink = new("101d24");
    public static readonly Color Gold = new("d5b778");
    public static readonly Color TextColor = new("eee7d5");
    public static readonly Color Muted = new("a2b7b5");
    public static readonly Color Jade = new("78b8aa");
    public static Theme MakeTheme()
    {
        var t = new Theme { DefaultFont = SourceFonts.Load("res://assets/fonts/simhei.ttf"), DefaultFontSize = 20 };
        t.SetColor("font_color", "Label", TextColor);
        t.SetColor("font_color", "Button", TextColor);
        t.SetColor("font_hover_color", "Button", Colors.White);
        t.SetColor("font_disabled_color", "Button", new Color("687c80"));
        t.SetStylebox("normal", "Button", Box(new Color("192e36"), new Color("687368"), 1, 5));
        t.SetStylebox("hover", "Button", Box(new Color("29424a"), Gold, 1, 5));
        t.SetStylebox("pressed", "Button", Box(new Color("466052"), Gold, 2, 5));
        t.SetStylebox("disabled", "Button", Box(new Color("17242a"), new Color("33474b"), 1, 5));
        t.SetStylebox("focus", "Button", Box(new Color(0,0,0,0), Jade, 2, 5));
        t.SetStylebox("normal", "LineEdit", Box(new Color("101c24"), new Color("536f71"), 1, 4));
        t.SetStylebox("focus", "LineEdit", Box(new Color("14282e"), Gold, 1, 4));
        t.SetColor("font_color", "LineEdit", TextColor);
        t.SetColor("font_placeholder_color", "LineEdit", new Color("7d989c"));
        t.SetConstant("minimum_character_width", "LineEdit", 5);
        t.SetStylebox("panel", "PanelContainer", Box(new Color(.045f,.083f,.105f,.94f), new Color(.59f,.54f,.37f,.9f),1,6));
        t.SetStylebox("panel", "PopupMenu", Box(new Color("152a2d"), Gold,1,4));
        t.SetStylebox("normal", "OptionButton", Box(new Color("192e36"), new Color("687368"),1,5));
        t.SetStylebox("hover", "OptionButton", Box(new Color("29424a"), Gold,1,5));
        t.SetColor("font_color", "OptionButton", TextColor);
        t.SetStylebox("scroll", "VScrollBar", Box(new Color("15262d"),Colors.Transparent,0,2));
        t.SetStylebox("grabber", "VScrollBar", Box(new Color("637c70"),Colors.Transparent,0,3));
        t.SetStylebox("grabber_highlight", "VScrollBar", Box(Gold,Colors.Transparent,0,3));
        t.SetStylebox("background", "ProgressBar", Box(new Color("15262d"),new Color("536363"),1,3));
        t.SetStylebox("fill", "ProgressBar", Box(new Color("ab5146"),Colors.Transparent,0,3));
        t.SetConstant("separation", "VBoxContainer", 12);
        t.SetConstant("separation", "HBoxContainer", 12);
        return t;
    }
    public static StyleBoxFlat Box(Color fill, Color border, int width=1, int radius=4)
    {
        return new StyleBoxFlat { BgColor=fill, BorderColor=border, BorderWidthLeft=width,BorderWidthRight=width,BorderWidthTop=width,BorderWidthBottom=width,
          CornerRadiusTopLeft=radius,CornerRadiusTopRight=radius,CornerRadiusBottomLeft=radius,CornerRadiusBottomRight=radius,
          ContentMarginLeft=14,ContentMarginRight=14,ContentMarginTop=10,ContentMarginBottom=10 };
    }
    public static void Fill(Control c)
    {
        c.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
    }
    public static void Anchor(Control c,Control.LayoutPreset preset,Vector2 offset,Vector2 size)
    {
        c.SetAnchorsPreset(preset);
        c.OffsetLeft=offset.X;c.OffsetTop=offset.Y;c.OffsetRight=offset.X+size.X;c.OffsetBottom=offset.Y+size.Y;
    }
    public static Label Label(string text, int size=20, Color? color=null)
    {
        var l=new Label {Text=text,MouseFilter=Control.MouseFilterEnum.Ignore};
        l.AddThemeFontSizeOverride("font_size",size);
        l.AddThemeColorOverride("font_color",color??TextColor);
        return l;
    }
    public static Label Wrap(string text,int size=18,Color? color=null)
    {
        var l=Label(text,size,color);l.AutowrapMode=TextServer.AutowrapMode.WordSmart;l.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;return l;
    }
    public static Button Button(string text,Action action,Vector2? min=null)
    {
        var b=new Button { Text=text, CustomMinimumSize=min??new Vector2(0,46),MouseDefaultCursorShape=Control.CursorShape.PointingHand };
        b.Pressed+=action;return b;
    }
    public static Button IconButton(string text,string icon,Action action,Vector2? min=null)
    {
        var b=Button(text,action,min);b.Icon=SourceIcons.Get(icon);b.ExpandIcon=true;
        b.AddThemeConstantOverride("icon_max_width",28);return b;
    }
    public static PanelContainer Card(Node parent,Color? border=null)
    {
        var p=new PanelContainer{SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
        p.AddThemeStyleboxOverride("panel",Box(new Color("15272b"),border??new Color("405951"),1,5));parent.AddChild(p);return p;
    }
    public static HSeparator Divider(Node parent)
    {
        var line=new HSeparator();var style=Box(new Color("53604d"),Colors.Transparent,0,0);style.ContentMarginTop=0;style.ContentMarginBottom=1;line.AddThemeStyleboxOverride("separator",style);line.CustomMinimumSize=new Vector2(0,1);parent.AddChild(line);return line;
    }
    public static LineEdit Input(string placeholder,bool secret=false)
    {
        return new LineEdit {PlaceholderText=placeholder,Secret=secret,CustomMinimumSize=new Vector2(0,48),MaxLength=secret?128:32,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
    }
    public static PanelContainer Panel(Node parent,Vector2 position,Vector2 size)
    {
        var p=new PanelContainer {Position=position,Size=size,CustomMinimumSize=size,MouseFilter=Control.MouseFilterEnum.Stop};parent.AddChild(p);return p;
    }
    public static VBoxContainer Column(Node parent,int margin=12)
    {
        var m=new MarginContainer();m.AddThemeConstantOverride("margin_left",margin);m.AddThemeConstantOverride("margin_right",margin);m.AddThemeConstantOverride("margin_top",margin);m.AddThemeConstantOverride("margin_bottom",margin);parent.AddChild(m);
        var box=new VBoxContainer();m.AddChild(box);return box;
    }
    public static HBoxContainer Row(Node parent)
    {var r=new HBoxContainer();parent.AddChild(r);return r;}
    public static Control Spacer(Node parent,float minHeight=0)
    {var c=new Control{SizeFlagsVertical=Control.SizeFlags.ExpandFill,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,CustomMinimumSize=new Vector2(0,minHeight),MouseFilter=Control.MouseFilterEnum.Ignore};parent.AddChild(c);return c;}
    public static void Clear(Node parent)
    {foreach(var child in parent.GetChildren()){parent.RemoveChild(child);child.QueueFree();}}
    public static ProgressBar Bar(Color color,int height=14)
    {
        var b=new ProgressBar{ShowPercentage=false,CustomMinimumSize=new Vector2(0,height),SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,MouseFilter=Control.MouseFilterEnum.Ignore};
        var fill=Box(color,Colors.Transparent,0,2);fill.ContentMarginTop=0;fill.ContentMarginBottom=0;fill.ContentMarginLeft=0;fill.ContentMarginRight=0;
        var background=Box(new Color("15262d"),new Color("536363"),1,2);background.ContentMarginTop=0;background.ContentMarginBottom=0;background.ContentMarginLeft=0;background.ContentMarginRight=0;
        b.AddThemeStyleboxOverride("fill",fill);b.AddThemeStyleboxOverride("background",background);return b;
    }
}
