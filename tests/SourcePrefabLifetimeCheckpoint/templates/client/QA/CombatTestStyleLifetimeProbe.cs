using Godot;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Native ownership semantics and actual production base._Draw; render-only
// source pixels are separately labelled. Never obtain a disposed StyleBox via C#.
public partial class CombatTestStyleLifetimeProbe : Node
{
    public override async void _Ready()
    {
        try{await Run();GetTree().Quit(0);}
        catch(Exception error){GD.PrintErr("COMBAT_TEST_STYLE_LIFETIME_FAIL "+error);GetTree().Quit(1);}
    }
    private async Task Run()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_INTERACTION_OUTPUT");if(output.Length==0)throw new InvalidOperationException("style_output_required");
        Directory.CreateDirectory(output);var checks=new List<string>();using var ids=new NativeObjectIdProbe();
        var producer=CombatTestRuntimeProducer.Capture(typeof(SourcePrefabView).Assembly);
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS COMBAT_TEST_STYLE_LIFETIME "+name);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(){await Frame();await Frame();}
        Check(producer.Mvid==producer.DiskMvid,"actual_runtime_module_matches_disk_producer");
        var parent=new Control{Size=new Vector2(220,100)};AddChild(parent);
        var button=new Button{Size=new Vector2(80,30),Text="原式空样式"};var input=new LineEdit{Position=new Vector2(0,40),Size=new Vector2(100,30),Text="原式输入"};parent.AddChild(button);parent.AddChild(input);
        var styleIds=new List<ulong>();var wrappers=new List<StyleBoxEmpty>();
        foreach(var control in new Control[]{button,input})
            foreach(string state in control is Button?new[]{"normal","hover","pressed","disabled","focus","hover_pressed"}:new[]{"normal","focus","read_only"})
            {
                ulong id;
                using(var style=new StyleBoxEmpty()){id=style.GetInstanceId();wrappers.Add(style);control.AddThemeStyleboxOverride(state,style);}
                styleIds.Add(id);
                Check(wrappers[^1].NativeInstance==IntPtr.Zero,"temporary_wrapper_disposed_"+control.GetClass()+"_"+state);
                Check(ids.Alive(id)&&ids.EmptyThemeStyleId(control,state)==id,"native_theme_owner_preserves_empty_style_"+control.GetClass()+"_"+state);
            }
        button.ToggleMode=true;button.ButtonPressed=true;button.Disabled=true;input.Editable=false;await Frames();
        Check(styleIds.All(ids.Alive),"theme_refs_survive_disabled_pressed_read_only_state_changes");
        parent.QueueFree();await Frames();
        Check(styleIds.All(id=>!ids.Alive(id)),"all_nine_native_theme_styles_retire_with_controls_after_two_frames");
        Check(wrappers.All(w=>w.NativeInstance==IntPtr.Zero),"retained_managed_wrappers_stay_disposed_without_gc");

        // Multiple Controls may own one native style. Disposing a temporary
        // wrapper never destroys a style which another native owner still uses.
        var one=new Button();var two=new Button();AddChild(one);AddChild(two);ulong sharedId;
        using(var shared=new StyleBoxEmpty()){sharedId=shared.GetInstanceId();one.AddThemeStyleboxOverride("normal",shared);two.AddThemeStyleboxOverride("normal",shared);}
        one.QueueFree();await Frames();Check(ids.Alive(sharedId)&&ids.EmptyThemeStyleId(two,"normal")==sharedId,"second_native_owner_survives_first_control_retirement");
        two.QueueFree();await Frames();Check(!ids.Alive(sharedId),"shared_style_retires_after_last_native_owner");

        using var document=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assets/ui/source/LegacySkillForm.json"));
        var source=document.RootElement.GetProperty("nodes").EnumerateArray().SelectMany(n=>n.GetProperty("components").EnumerateArray()).First(e=>
            e.TryGetProperty("imageType",out var type)&&type.GetInt32()==1&&e.TryGetProperty("sprite",out var spriteElement)&&spriteElement.ValueKind==JsonValueKind.Object&&spriteElement.GetProperty("border").EnumerateArray().Any(v=>v.GetSingle()>0));
        var sprite=source.GetProperty("sprite");string path=sprite.GetProperty("texture").GetString()!;var r=sprite.GetProperty("rect");var b=sprite.GetProperty("border");
        using var original=Image.LoadFromFile(ProjectSettings.GlobalizePath(path));using var texture=ImageTexture.CreateFromImage(original);
        using var atlas=new AtlasTexture{Atlas=texture,Region=new Rect2(r[0].GetSingle(),r[1].GetSingle(),r[2].GetSingle(),r[3].GetSingle()),FilterClip=true};
        ulong textureId=texture.GetInstanceId(),atlasId=atlas.GetInstanceId();var borders=new Vector4(b[0].GetSingle(),b[1].GetSingle(),b[2].GetSingle(),b[3].GetSingle());
        var viewport=new SubViewport{Size=new Vector2I(224,112),TransparentBg=true,Disable3D=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);
        var actual=new ObservedProductionStyleImage{Position=new Vector2(16,16),Size=new Vector2(80,80),Texture=atlas,ImageType=1,Borders=borders};
        var reference=new ReferenceStyleImage{Position=new Vector2(128,16),Size=new Vector2(80,80),Texture=atlas,Borders=borders,Ids=ids};viewport.AddChild(actual);viewport.AddChild(reference);
        for(int i=0;i<8;i++){actual.QueueRedraw();reference.QueueRedraw();await Frames();}
        Check(actual.Draws>=8&&reference.Draws>=8,"actual_production_nine_patch_and_reference_each_draw_eight_times");
        Check(actual.MaximumObjectDelta==0,"production_base_draw_leaves_no_temporary_style_object");
        Check(reference.AllTemporaryStylesGone,"synchronous_reference_draw_style_retires_immediately");
        Check(ids.Alive(textureId)&&ids.Alive(atlasId)&&texture.NativeInstance!=IntPtr.Zero&&atlas.NativeInstance!=IntPtr.Zero,"temporary_draw_style_disposal_preserves_shared_original_texture_and_atlas");
        bool rendered=DisplayServer.GetName()!="headless";
        if(rendered)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var pixels=viewport.GetTexture().GetImage();using var a=pixels.GetRegion(new Rect2I(16,16,80,80));using var c=pixels.GetRegion(new Rect2I(128,16,80,80));
            Check(a.GetData().SequenceEqual(c.GetData()),"gles_original_production_nine_patch_pixels_match_same_parameter_reference");
            bool visible=false;for(int y=0;y<80&&!visible;y++)for(int x=0;x<80;x++)if(a.GetPixel(x,y).A>0){visible=true;break;}
            Check(visible,"gles_nine_patch_pixel_positive_control_is_not_blank");
            Check(pixels.SavePng(Path.Combine(output,"original-nine-patch-production-reference.png"))==Error.Ok,"gles_full_subviewport_png_saved_without_resizing");
        }
        viewport.QueueFree();await Frames();Check(ids.Alive(textureId)&&ids.Alive(atlasId),"retiring_draw_controls_does_not_dispose_external_original_texture");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,checks=checks.Count,phase="style-lifetime",independentPhase=true,claimsContinuousFullSuite=false,
            runtimeAssemblyPath=producer.Path,runtimeAssemblySha256=producer.Sha256,runtimeAssemblyMvid=producer.Mvid,diskAssemblyMvid=producer.DiskMvid,runtimeAssemblyLoadKind=producer.LoadKind,
            display=DisplayServer.GetName(),actualPixels=rendered,liveHost=false,syntheticWire=false,forcedGC=false,sourceTexture=path,sourceRegion=atlas.Region.ToString(),sourceBorders=borders.ToString(),actualDrawCount=actual.Draws,referenceDrawCount=reference.Draws,assertions=checks},new JsonSerializerOptions{WriteIndented=true}));
        GD.Print("COMBAT_TEST_STYLE_LIFETIME_PASS "+checks.Count);
    }
}

public partial class ObservedProductionStyleImage : SourcePrefabImage
{
    internal int Draws;
    internal long MaximumObjectDelta;
    public override void _Draw()
    {
        long before=checked((long)Performance.GetMonitor(Performance.Monitor.ObjectCount));base._Draw();
        long after=checked((long)Performance.GetMonitor(Performance.Monitor.ObjectCount));MaximumObjectDelta=Math.Max(MaximumObjectDelta,after-before);Draws++;
    }
}
public partial class ReferenceStyleImage : Control
{
    internal Texture2D Texture=null!;
    internal Vector4 Borders;
    internal NativeObjectIdProbe Ids=null!;
    internal int Draws;
    internal bool AllTemporaryStylesGone=true;
    public override void _Draw()
    {
        ulong id;
        using(var style=new StyleBoxTexture{Texture=Texture,ModulateColor=Colors.White,TextureMarginLeft=Borders.X,TextureMarginTop=Borders.Y,TextureMarginRight=Borders.Z,TextureMarginBottom=Borders.W})
        {id=style.GetInstanceId();DrawStyleBox(style,new Rect2(Vector2.Zero,Size));}
        AllTemporaryStylesGone&=!Ids.Alive(id);Draws++;
    }
}
