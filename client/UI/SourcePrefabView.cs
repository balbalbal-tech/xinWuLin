using Godot;
using System.Text.Json;
namespace Jianxia2.Client.UI;

/// <summary>Renders retained serialized source widgets. No synthesized frame,
/// icon or layout fallback. NGUI forms are explicitly server-side adapters.</summary>
public partial class SourcePrefabView : Control
{
    private JsonDocument? _document;
    private bool _legacy;
    private int _legacyLayerOffset;
    private Control _canvas=null!;
    private readonly Dictionary<string,Control> _objects=[],_components=[];
    private readonly Dictionary<string,List<Control>> _names=[];
    private readonly Dictionary<string,JsonElement> _data=[],_byTransform=[];
    private readonly Dictionary<string,Texture2D> _textures=[];
    // Opt-in only for independent panels that never export graphics/resources.
    // Default views retain their existing cross-view HUD ownership behavior.
    private bool _exclusiveTextureLifetime,_ownedTexturesReleased;
    private readonly HashSet<ImageTexture> _ownedFallbackTextures=[];
    private readonly HashSet<AtlasTexture> _ownedAtlasTextures=[];
    private readonly HashSet<SourcePrefabImage> _ownedTextureGraphics=[];
    private readonly Dictionary<int,ButtonGroup> _toggleGroups=[];
    internal readonly List<SourceDepthButton> HitButtons=[];
    public string SourcePath {get;private set;}="";
    public int SourceNodeCount=>_objects.Count;
    public static SourcePrefabView Create(Node parent,string form,bool exclusiveTextureLifetime=false)
    =>CreateCore(parent,form,null,exclusiveTextureLifetime);
    // NPC-only retained text already bounded/parsed; existing generic Create ABI/behavior is unchanged.
    internal static SourcePrefabView CreateFromJson(Node parent,string form,string json,bool exclusiveTextureLifetime=false)
    =>CreateCore(parent,form,json,exclusiveTextureLifetime);
    public override void _Ready(){MouseFilter=MouseFilterEnum.Ignore;Resized+=ResizeCanvas;}
    public override void _ExitTree(){foreach(var button in HitButtons)if(GodotObject.IsInstanceValid(button))button.SourceView=null;HitButtons.Clear();_document?.Dispose();_document=null;ReleaseExclusiveTextureReferences();}
    public override void _Notification(int what)
    {if(what==NotificationPredelete)ReleaseExclusiveTextureReferences();}
    private void ReleaseExclusiveTextureReferences()
    {
        if(!_exclusiveTextureLifetime||_ownedTexturesReleased)return;
        _ownedTexturesReleased=true;
        foreach(var graphic in _ownedTextureGraphics)
            if(GodotObject.IsInstanceValid(graphic)&&
                (graphic.Texture is AtlasTexture atlas&&_ownedAtlasTextures.Contains(atlas)||
                 graphic.Texture is ImageTexture fallback&&_ownedFallbackTextures.Contains(fallback)))graphic.Texture=null;
        // AtlasTexture has a native Ref to its base. Break only the wrappers
        // created by this exclusive view (including clones), then release them.
        // GD.Load bases are shared and are never added to the fallback set.
        foreach(var atlas in _ownedAtlasTextures)if(GodotObject.IsInstanceValid(atlas)){atlas.Atlas=null;atlas.Dispose();}
        foreach(var texture in _ownedFallbackTextures)if(GodotObject.IsInstanceValid(texture))texture.Dispose();
        _ownedTextureGraphics.Clear();_ownedAtlasTextures.Clear();_ownedFallbackTextures.Clear();_textures.Clear();
    }
    private static float F(JsonElement e,string k,float d=0)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.Number?v.GetSingle():d;
    private static int I(JsonElement e,string k,int d=0)=>(int)F(e,k,d);
    private static string S(JsonElement e,string k,string d="")=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty(k,out var v)?v.ValueKind==JsonValueKind.String?v.GetString()??d:v.ToString():d;
    private static bool B(JsonElement e,string k,bool d=false)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty(k,out var v)?v.ValueKind==JsonValueKind.True||v.ValueKind==JsonValueKind.Number&&v.GetInt32()!=0:d;
    private static JsonElement J(JsonElement e,string k)=>e.ValueKind==JsonValueKind.Object&&e.TryGetProperty(k,out var v)?v:default;
    private static Vector2 V(JsonElement e)=>new(F(e,"x"),F(e,"y"));
    private static string Ref(JsonElement e)=>S(e,"fileID","0");
    private static Color ColorOf(JsonElement e)=>e.ValueKind==JsonValueKind.Array?new(e[0].GetSingle(),e[1].GetSingle(),e[2].GetSingle(),e[3].GetSingle()):e.ValueKind==JsonValueKind.Object?new(F(e,"r",1),F(e,"g",1),F(e,"b",1),F(e,"a",1)):Colors.White;
    private void Load(string form,string? suppliedJson=null)
    {
        _document=JsonDocument.Parse(suppliedJson??SourceUiResourceAssets.ReadJson("res://assets/ui/source/"+form+".json"));var root=_document.RootElement;_legacy=S(root,"runtime")!="UGUI";SourcePath=S(root,"source");
        _canvas=ConstructionNode(new Control());_canvas.Name="SourceCanvas";_canvas.MouseFilter=MouseFilterEnum.Ignore;AddChild(_canvas);ResizeCanvas();
        foreach(var n in root.GetProperty("nodes").EnumerateArray())
        {
            string id=S(n,"id"),name=S(n,"name");var c=ConstructionNode(new Control());c.Name=name;c.Visible=B(n,"active",true);c.MouseFilter=MouseFilterEnum.Ignore;c.SetMeta("unity_file_id",id);c.SetMeta("unity_name",name);c.SetMeta("unity_source_line",I(n,"line"));
            _objects[id]=c;_data[id]=n;_byTransform[S(n.GetProperty("transform"),"_fileId")]=n;if(!_names.ContainsKey(name))_names[name]=[];_names[name].Add(c);
        }
        void Attach(string id)
        {
            var c=_objects[id];if(c.GetParent()!=null)return;var n=_data[id];var t=n.GetProperty("transform");
            if(_byTransform.TryGetValue(Ref(J(t,"m_Father")),out var pn)){string p=S(pn,"id");Attach(p);_objects[p].AddChild(c);}else _canvas.AddChild(c);
            ApplyTransform(c,t);foreach(var e in n.GetProperty("components").EnumerateArray())AddVisual(c,e);
        }
        foreach(string id in _objects.Keys)Attach(id);
        foreach(var n in _data.Values)
        {
            var parent=_objects[S(n,"id")];int order=parent.GetChildren().OfType<Control>().Count(c=>!c.HasMeta("unity_file_id"));
            foreach(var child in n.GetProperty("transform").GetProperty("m_Children").EnumerateArray())
                if(_byTransform.TryGetValue(Ref(child),out var cn))parent.MoveChild(_objects[S(cn,"id")],order++);
        }
        foreach(var n in _data.Values)foreach(var e in n.GetProperty("components").EnumerateArray())AddInteraction(_objects[S(n,"id")],e);
        ResizeCanvas();
    }
    private void ApplyTransform(Control c,JsonElement t)
    {
        c.Scale=V(J(t,"m_LocalScale"));c.RotationDegrees=-F(J(t,"m_LocalEulerAnglesHint"),"z");
        if(_legacy)
        {
            var p=V(J(t,"m_LocalPosition"));c.Position=new Vector2(p.X,-p.Y);c.Size=Vector2.Zero;
            if(Ref(J(t,"m_Father"))=="0"){c.SetAnchorsPreset(LayoutPreset.Center);c.Position=_canvas.Size/2+c.Position;}
            return;
        }
        var min=V(J(t,"m_AnchorMin"));var max=V(J(t,"m_AnchorMax"));var pivot=V(J(t,"m_Pivot"));var pos=V(J(t,"m_AnchoredPosition"));var size=V(J(t,"m_SizeDelta"));
        c.AnchorLeft=min.X;c.AnchorRight=max.X;c.AnchorTop=1-max.Y;c.AnchorBottom=1-min.Y;c.OffsetLeft=pos.X-size.X*pivot.X;c.OffsetRight=pos.X+size.X*(1-pivot.X);c.OffsetTop=-pos.Y-size.Y*(1-pivot.Y);c.OffsetBottom=-pos.Y+size.Y*pivot.Y;c.PivotOffset=new Vector2(c.Size.X*pivot.X,c.Size.Y*(1-pivot.Y));
    }
    private void ApplyLegacyWidget(Control c,JsonElement e)
    {
        var r=J(e,"rect");if(r.ValueKind!=JsonValueKind.Array)return;c.Position=new Vector2(r[0].GetSingle(),r[1].GetSingle());c.Size=new Vector2(r[2].GetSingle(),r[3].GetSingle());int depth=0;
        for(Node? n=c.GetParent();n!=null;n=n.GetParent())
        {
            if(n is not Control p||!p.HasMeta("unity_file_id"))continue;
            var panel=SerializedNode(p).GetProperty("components").EnumerateArray().Select(x=>x.GetProperty("serialized")).FirstOrDefault(x=>x.TryGetProperty("mClipping",out _));
            if(panel.ValueKind!=JsonValueKind.Undefined){depth=I(panel,"mDepth");break;}
        }
        // Source collider hit depth follows the widget on its GameObject. A
        // full-window close collider must not cover authored foreground buttons.
        int widgetDepth=I(e,"depth",30);
        if(!e.TryGetProperty("depth",out _)&&c.GetParent()is Control owner&&owner.HasMeta("unity_file_id"))
            foreach(var component in SerializedNode(owner).GetProperty("components").EnumerateArray())
                if(component.TryGetProperty("depth",out var sourceDepth)){widgetDepth=sourceDepth.GetInt32();break;}
        int z=Math.Clamp(Math.Clamp(depth,-30,30)*100+widgetDepth,-4000,4000);c.SetMeta("unity_widget_z",z);c.ZIndex=Math.Clamp(z+_legacyLayerOffset,-4000,4000);c.ZAsRelative=false;
    }
    private Texture2D? Texture(string path)
    {
        if(path=="")return null;if(_textures.TryGetValue(path,out var cached))return cached;
        SourceUiPngInput.RequirePath(path);
        // The normal launcher deliberately does not import the complete asset
        // library. A tracked .import sidecar is NOT proof its .ctex cache exists.
        // Load the original PNG directly, without ResourceLoader/GD.Load/remaps.
        using var file=Godot.FileAccess.Open(path,Godot.FileAccess.ModeFlags.Read);
        if(file is null)throw new InvalidDataException("source_ui_png_missing:"+path);
        ulong length=file.GetLength();if(length<33||length>SourceUiPngInput.MaximumBytes)throw new InvalidDataException("source_ui_png_byte_budget:"+path);
        byte[] bytes=file.GetBuffer((long)length);
        if((ulong)bytes.Length!=length||file.GetLength()!=length)throw new InvalidDataException("source_ui_png_changed_during_read:"+path);
        var dimensions=SourceUiPngInput.RequireHeader(bytes);
        using var image=new Image();
        if(image.LoadPngFromBuffer(bytes)!=Error.Ok||image.IsEmpty()||image.GetWidth()!=dimensions.Width||image.GetHeight()!=dimensions.Height)
            throw new InvalidDataException("source_ui_png_decode:"+path);
        var texture=ConstructionResource(ImageTexture.CreateFromImage(image)??throw new InvalidDataException("source_ui_png_texture_creation:"+path));
        if(_exclusiveTextureLifetime)_ownedFallbackTextures.Add(texture);
        _textures.Add(path,texture);return texture;
    }
    private void AddVisual(Control parent,JsonElement e)
    {
        Control? visual=null;string kind=S(e,"kind");
        if(kind is "image" or "rawImage")
        {
            var image=ConstructionNode(new SourcePrefabImage());image.Name="Graphic";image.Tint=ColorOf(J(e,"color"));image.ImageType=I(e,"imageType");image.Fill=F(e,"fill",1);image.FillMethod=I(e,"fillMethod");image.FillOrigin=I(e,"fillOrigin");image.PreserveAspect=B(e,"preserveAspect");image.DrawWhiteWithoutSprite=kind=="image"&&!_legacy;image.Flip=I(e,"flip");var sprite=J(e,"sprite");
            if(sprite.ValueKind==JsonValueKind.Object)
            {var r=sprite.GetProperty("rect");var ownedAtlas=ConstructionResource(new AtlasTexture());ownedAtlas.Atlas=Texture(S(sprite,"texture"));ownedAtlas.Region=new Rect2(r[0].GetSingle(),r[1].GetSingle(),r[2].GetSingle(),r[3].GetSingle());ownedAtlas.FilterClip=true;image.Texture=ownedAtlas;if(_exclusiveTextureLifetime)_ownedAtlasTextures.Add(ownedAtlas);var b=sprite.GetProperty("border");image.Borders=new Vector4(b[0].GetSingle(),b[1].GetSingle(),b[2].GetSingle(),b[3].GetSingle());}
            else image.Texture=Texture(S(e,"texture"));
            if(_exclusiveTextureLifetime)_ownedTextureGraphics.Add(image);
            visual=image;
        }
        else if(kind=="text")
        {
            var label=ConstructionNode(new Label());label.Name="Text";label.Text=S(e,"text");label.HorizontalAlignment=I(e,"align")==2?HorizontalAlignment.Center:I(e,"align")==4?HorizontalAlignment.Right:HorizontalAlignment.Left;label.VerticalAlignment=I(e,"vertical")==256?VerticalAlignment.Top:I(e,"vertical")==1024?VerticalAlignment.Bottom:VerticalAlignment.Center;label.AutowrapMode=B(e,"wrap")?TextServer.AutowrapMode.WordSmart:TextServer.AutowrapMode.Off;label.ClipText=I(e,"overflow")!=0;
            label.AddThemeFontSizeOverride("font_size",I(e,"fontSize",30));label.AddThemeColorOverride("font_color",ColorOf(J(e,"color")));label.AddThemeColorOverride("font_shadow_color",Colors.Transparent);label.AddThemeConstantOverride("outline_size",0);
            if(S(e,"font") is string path&&path!=""){var font=SourceFonts.Load(path);label.AddThemeFontOverride("font",font);}visual=label;
        }
        if(visual==null)return;parent.AddChild(visual);visual.MouseFilter=MouseFilterEnum.Ignore;if(_legacy)ApplyLegacyWidget(visual,e);else Ui.Fill(visual);_components[S(e,"id")]=visual;
        if(_legacy&&visual is Label legacyLabel)
        {
            legacyLabel.ClipText=I(e,"overflow") is not (2 or 3);
            if(I(e,"overflow")==2)
            {
                int pivot=I(J(e,"serialized"),"mPivot",4);var fraction=new Vector2(pivot%3*.5f,pivot/3*.5f);var anchor=legacyLabel.Position+legacyLabel.Size*fraction;bool resizing=false;
                void ResizeText(){if(resizing||!GodotObject.IsInstanceValid(legacyLabel)||legacyLabel.IsQueuedForDeletion()||legacyLabel.HasMeta("unity_fixed_layout"))return;resizing=true;var font=legacyLabel.GetThemeFont("font");var size=font.GetMultilineStringSize(legacyLabel.Text,HorizontalAlignment.Left,-1,legacyLabel.GetThemeFontSize("font_size"));size=new Vector2(Math.Max(1,size.X),Math.Max(1,size.Y));if(legacyLabel.Size!=size)legacyLabel.Size=size;legacyLabel.Position=anchor-size*fraction;resizing=false;}
                legacyLabel.MinimumSizeChanged+=ResizeText;ResizeText();
            }
            if(I(e,"overflow")==3){legacyLabel.SetMeta("unity_resize_height",true);legacyLabel.SetMeta("unity_minimum_source_height",legacyLabel.Size.Y);legacyLabel.VerticalAlignment=VerticalAlignment.Top;}
            if(I(e,"outline")>0){legacyLabel.AddThemeConstantOverride("outline_size",2);legacyLabel.AddThemeColorOverride("font_outline_color",ColorOf(J(e,"outlineColor")));}
            if(I(e,"overflow")==0)
            {
                int originalSize=I(e,"fontSize",30);Vector2 rect=legacyLabel.Size;bool fitting=false;
                void Fit(){if(fitting||!GodotObject.IsInstanceValid(legacyLabel)||legacyLabel.IsQueuedForDeletion())return;fitting=true;if(legacyLabel.HasMeta("unity_bound_text_rect"))rect=legacyLabel.GetMeta("unity_bound_text_rect").AsVector2();var font=legacyLabel.GetThemeFont("font");int size=originalSize;while(size>1){var measured=legacyLabel.AutowrapMode==TextServer.AutowrapMode.Off?font.GetStringSize(legacyLabel.Text,HorizontalAlignment.Left,-1,size):font.GetMultilineStringSize(legacyLabel.Text,HorizontalAlignment.Left,rect.X,size);if(measured.X<=rect.X+.1f&&measured.Y<=rect.Y+.1f)break;size--;}if(legacyLabel.GetThemeFontSize("font_size")!=size)legacyLabel.AddThemeFontSizeOverride("font_size",size);if(legacyLabel.Size!=rect)legacyLabel.Size=rect;fitting=false;}
                legacyLabel.MinimumSizeChanged+=Fit;Fit();
            }
        }
    }
    private static void EmptyStyle(Button button)
    {foreach(string state in new[]{"normal","hover","pressed","disabled","focus","hover_pressed"}){using var style=new StyleBoxEmpty();button.AddThemeStyleboxOverride(state,style);}}
    private void AddInteraction(Control parent,JsonElement e)
    {
        string kind=S(e,"kind");
        if(kind is "button" or "toggle")
        {
            var button=_legacy?parent.GetChildren().OfType<Button>().FirstOrDefault():null;
            if(button==null){var ownedButton=ConstructionNode(new SourceDepthButton());ownedButton.SourceView=_legacy?this:null;ownedButton.Name="Button";ownedButton.Flat=true;ownedButton.MouseFilter=_legacy?MouseFilterEnum.Ignore:MouseFilterEnum.Stop;ownedButton.FocusMode=FocusModeEnum.None;ownedButton.MouseDefaultCursorShape=CursorShape.PointingHand;ownedButton.Disabled=!B(e,"interactable",true);button=ownedButton;EmptyStyle(button);parent.AddChild(button);if(button is SourceDepthButton hit&&_legacy)HitButtons.Add(hit);if(_legacy)ApplyLegacyWidget(button,e);else Ui.Fill(button);}
            _components[S(e,"id")]=button;
            if(kind=="toggle")
            {
                button.ToggleMode=true;button.ButtonPressed=B(e,"isOn");int group=I(e,"group");if(_legacy&&group>0){if(!_toggleGroups.TryGetValue(group,out var buttons)){buttons=ConstructionResource(new ButtonGroup());_toggleGroups[group]=buttons;}button.ButtonGroup=buttons;}
                if(_components.TryGetValue(S(e,"graphic"),out var graphic)){graphic.Visible=button.ButtonPressed;button.Toggled+=v=>graphic.Visible=v;}
                if(_components.TryGetValue(S(e,"hideGraphic"),out var hidden)){hidden.Visible=!button.ButtonPressed;button.Toggled+=v=>hidden.Visible=!v;}
            }
            else if(I(e,"transition")==1&&_components.TryGetValue(S(e,"target"),out var target))
            {
                // Pointer-up can arrive in the same dispatch that closes the
                // form. Copy value colors before the source document is freed.
                var colors=J(e,"colors");var normal=ColorOf(J(colors,"m_NormalColor"));var highlighted=ColorOf(J(colors,"m_HighlightedColor"));var pressed=ColorOf(J(colors,"m_PressedColor"));var disabled=ColorOf(J(colors,"m_DisabledColor"));
                button.MouseEntered+=()=>target.Modulate=button.Disabled?disabled:highlighted;button.MouseExited+=()=>target.Modulate=button.Disabled?disabled:normal;button.ButtonDown+=()=>target.Modulate=pressed;button.ButtonUp+=()=>target.Modulate=normal;
            }
        }
        else if(kind=="input")
        {
            var input=ConstructionNode(new LineEdit());input.Name="Input";input.PlaceholderText=S(e,"placeholder");input.Secret=B(e,"secret");input.MaxLength=I(e,"maxLength",128);input.ExpandToTextLength=false;
            foreach(string state in new[]{"normal","focus","read_only"}){using var style=new StyleBoxEmpty();input.AddThemeStyleboxOverride(state,style);}input.AddThemeFontSizeOverride("font_size",I(e,"fontSize",30));input.AddThemeColorOverride("font_color",Colors.White);input.AddThemeColorOverride("font_placeholder_color",new Color(1,1,1,.4f));if(S(e,"font") is string font&&font!="")input.AddThemeFontOverride("font",SourceFonts.Load(font));parent.AddChild(input);
            if(_legacy)
            {
                ApplyLegacyWidget(input,e);
                if(_components.TryGetValue(S(e,"textComponent"),out var original)&&original is Label label)
                {
                    var ancestors=new Dictionary<Node,Transform2D>();var t=label.GetTransform();for(Node? n=label.GetParent();n!=null;n=n.GetParent()){ancestors[n]=t;if(n is CanvasItem item)t=item.GetTransform()*t;}
                    var p=Transform2D.Identity;Node? common=parent;while(common!=null&&!ancestors.ContainsKey(common)){if(common is CanvasItem item)p=item.GetTransform()*p;common=common.GetParent();}
                    if(common!=null&&Math.Abs(p.Determinant())>.000001f){var local=p.AffineInverse()*ancestors[common];input.Position=local.Origin;input.Scale=local.Scale;input.Rotation=local.Rotation;}input.Size=label.Size;input.AddThemeFontOverride("font",label.GetThemeFont("font"));label.Visible=false;
                }
            }
            else Ui.Fill(input);
            foreach(string field in new[]{"textComponent","placeholderComponent"})if(_components.TryGetValue(S(e,field),out var hidden))hidden.Visible=false;_components[S(e,"id")]=input;
        }
    }
    private void ResizeCanvas(){if(_canvas==null)return;float scale=Mathf.Min(Size.X/1920,Size.Y/1080);if(scale<=0)return;_canvas.Scale=Vector2.One*scale;_canvas.Size=Size/scale;}
    public Control? Object(string name)=>_names.TryGetValue(name,out var list)?list.FirstOrDefault():null;
    public IReadOnlyList<Control> Objects(string name)=>_names.TryGetValue(name,out var list)?list:[];
    public T? Component<T>(string name)where T:Control=>Object(name)?.GetChildren().OfType<T>().FirstOrDefault();
    public T? At<T>(string path)where T:Control
    {var names=path.Split('/');var node=Object(names[0]);for(int i=1;i<names.Length&&node!=null;i++)node=node.GetChildren().OfType<Control>().FirstOrDefault(n=>n.HasMeta("unity_name")&&n.GetMeta("unity_name").AsString()==names[i]);return node?.GetChildren().OfType<T>().FirstOrDefault();}
    public static IEnumerable<Control> Descendants(Control root){foreach(var c in root.GetChildren().OfType<Control>()){yield return c;foreach(var d in Descendants(c))yield return d;}}
    public static Control? ChildNamed(Control root,string name)=>Descendants(root).FirstOrDefault(c=>c.HasMeta("unity_name")&&c.GetMeta("unity_name").AsString()==name);
    public static T? ChildComponent<T>(Control root,string name)where T:Control=>ChildNamed(root,name)?.GetChildren().OfType<T>().FirstOrDefault();
    public JsonElement SerializedNode(Control node)=>_data[node.GetMeta("unity_file_id").AsString()];
    public void RetainOnlySubtree(string name)=>RetainOnlySubtrees(name);
    public void RetainOnlySubtrees(params string[] names)
    {
        var roots=names.Select(name=>Object(name)??throw new InvalidDataException("source_subtree_missing:"+name)).ToArray();
        var retained=roots.SelectMany(root=>Descendants(root).Append(root)).ToHashSet();
        foreach(var root in roots)for(Node? n=root.GetParent();n is Control c;n=n.GetParent())retained.Add(c);
        foreach(var obj in _objects.Values)if(!retained.Contains(obj))obj.Visible=false;
        foreach(var root in roots)for(Node? n=root;n is Control c&&n!=this;n=n.GetParent())c.Visible=true;
    }
    public void ShowRoot(){foreach(var c in _objects.Values)if(c.GetParent()==_canvas)c.Visible=true;}
    public void SetVisible(string name,bool visible){if(Object(name)is {} c)c.Visible=visible;}
    public void SetText(string name,string value){if(Component<Label>(name)is {} label)SetSourceText(label,value);}
    public static void SetSourceText(Label label,string value){label.Text=value;if(label.HasMeta("unity_resize_height")){label.ClipText=false;label.Size=new Vector2(label.Size.X,Math.Max(label.GetMeta("unity_minimum_source_height").AsSingle(),label.GetMinimumSize().Y));}}
    public void SetFill(string path,double value){if(At<SourcePrefabImage>(path)is {} image){image.Fill=(float)Math.Clamp(value,0,1);image.QueueRedraw();}}
    public Button? Bind(string name,Action action,string? qaName=null){var button=Component<Button>(name);if(button==null)return null;button.MouseFilter=MouseFilterEnum.Stop;button.Pressed+=action;if(qaName!=null)button.Name=qaName;return button;}
    public IEnumerable<(string Name,Button Button)> Buttons()=>_names.SelectMany(pair=>pair.Value.SelectMany(c=>c.GetChildren().OfType<Button>().Select(b=>(pair.Key,b))));
    public void SetLegacyLayerOffset(int offset){_legacyLayerOffset=offset;foreach(var c in Descendants(this).Where(c=>c.HasMeta("unity_widget_z")))c.ZIndex=Math.Clamp(c.GetMeta("unity_widget_z").AsInt32()+offset,-4000,4000);}
    public Vector2 GridCell(Control grid){foreach(var c in SerializedNode(grid).GetProperty("components").EnumerateArray()){var s=c.GetProperty("serialized");if(s.TryGetProperty("cellWidth",out _))return new(F(s,"cellWidth"),F(s,"cellHeight"));}return Vector2.Zero;}
    public Control? GridTemplate(Control grid){foreach(var c in SerializedNode(grid).GetProperty("components").EnumerateArray()){var s=c.GetProperty("serialized");if(s.TryGetProperty("m_template",out var t)&&_objects.TryGetValue(Ref(t),out var template))return template;}return null;}
    public Control CloneSubtree(Control template,Control? parent=null)
    {
        Control Build(JsonElement n,Control owner){string name=S(n,"name");var c=new Control{Name=name,Visible=B(n,"active",true),MouseFilter=MouseFilterEnum.Ignore};c.SetMeta("unity_name",name);c.SetMeta("unity_file_id",S(n,"id"));owner.AddChild(c);ApplyTransform(c,n.GetProperty("transform"));foreach(var e in n.GetProperty("components").EnumerateArray())AddVisual(c,e);foreach(var child in n.GetProperty("transform").GetProperty("m_Children").EnumerateArray())if(_byTransform.TryGetValue(Ref(child),out var cn))Build(cn,c);foreach(var e in n.GetProperty("components").EnumerateArray())AddInteraction(c,e);return c;}
        var result=Build(SerializedNode(template),parent??(Control)template.GetParent());result.Visible=true;return result;
    }
    public Rect2? PanelClip(Control panel){foreach(var c in SerializedNode(panel).GetProperty("components").EnumerateArray()){var s=c.GetProperty("serialized");if(s.TryGetProperty("mClipRange",out var r)&&I(s,"mClipping")!=0){var o=V(J(s,"mClipOffset"));return new Rect2(F(r,"x")+o.X-F(r,"z")/2,-F(r,"y")-o.Y-F(r,"w")/2,F(r,"z"),F(r,"w"));}}return null;}
    public Control ClipPanel(Control panel,bool scroll=false)
    {
        if(PanelClip(panel)is not Rect2 r)return panel;var children=panel.GetChildren().OfType<Control>().Where(c=>c.HasMeta("unity_file_id")).ToArray();var clip=new Control{Name="SourcePanelClip",Position=r.Position,Size=r.Size,ClipContents=true,MouseFilter=scroll?MouseFilterEnum.Stop:MouseFilterEnum.Ignore};panel.AddChild(clip);var content=new Control{Name="SourcePanelContent",Position=-r.Position,MouseFilter=MouseFilterEnum.Ignore};clip.AddChild(content);foreach(var c in children){var p=c.Position;c.Reparent(content,false);c.Position=p;}
        if(scroll)clip.GuiInput+=e=>{if(e is InputEventMouseButton {Pressed:true}m&&m.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown){content.Position+=new Vector2(0,m.ButtonIndex==MouseButton.WheelDown?-90:90);clip.AcceptEvent();}};return content;
    }
}

public partial class SourcePrefabImage : Control
{
    public Texture2D? Texture;public Color Tint=Colors.White;public int ImageType,FillMethod,FillOrigin,Flip;public float Fill=1;public Vector4 Borders;public bool PreserveAspect,DrawWhiteWithoutSprite;
    public override void _Ready(){Resized+=QueueRedraw;MouseFilter=MouseFilterEnum.Ignore;}
    public override void _Draw()
    {
        if(Texture==null){if(DrawWhiteWithoutSprite)DrawRect(new Rect2(Vector2.Zero,Size),Tint);return;}var rect=new Rect2(Vector2.Zero,Size);var source=new Rect2(Vector2.Zero,Texture.GetSize());
        if(PreserveAspect&&source.Size.X>0&&source.Size.Y>0){float s=Mathf.Min(Size.X/source.Size.X,Size.Y/source.Size.Y);rect=new Rect2((Size-source.Size*s)/2,source.Size*s);}
        if(ImageType==1){using var style=new StyleBoxTexture{Texture=Texture,ModulateColor=Tint,TextureMarginLeft=Borders.X,TextureMarginTop=Borders.Y,TextureMarginRight=Borders.Z,TextureMarginBottom=Borders.W};DrawStyleBox(style,rect);return;}
        if(ImageType==3){float f=Mathf.Clamp(Fill,0,1);if(FillMethod==1){float h=rect.Size.Y*f;float sh=source.Size.Y*f;bool top=FillOrigin==1;rect.Position+=new Vector2(0,top?0:rect.Size.Y-h);source.Position+=new Vector2(0,top?0:source.Size.Y-sh);rect.Size=new Vector2(rect.Size.X,h);source.Size=new Vector2(source.Size.X,sh);}else{float w=rect.Size.X*f;float sw=source.Size.X*f;rect.Position+=new Vector2(FillOrigin==1?rect.Size.X-w:0,0);source.Position+=new Vector2(FillOrigin==1?source.Size.X-sw:0,0);rect.Size=new Vector2(w,rect.Size.Y);source.Size=new Vector2(sw,source.Size.Y);}DrawTextureRectRegion(Texture,rect,source,Tint);return;}
        if(Flip is 1 or 3){rect.Position+=new Vector2(rect.Size.X,0);rect.Size=new Vector2(-rect.Size.X,rect.Size.Y);}if(Flip is 2 or 3){rect.Position+=new Vector2(0,rect.Size.Y);rect.Size=new Vector2(rect.Size.X,-rect.Size.Y);}DrawTextureRect(Texture,rect,ImageType==2,Tint);
    }
}
