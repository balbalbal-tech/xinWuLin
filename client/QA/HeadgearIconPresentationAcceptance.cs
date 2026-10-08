using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Text.Json;
using System.Reflection;
namespace Jianxia2.Client.QA;

// SYNTHETIC PRESENTATION ONLY. No account, TCP, server, save, grant, or earned-item claim.
public partial class HeadgearIconPresentationAcceptance : Node
{
    private const string CapHash="d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439";
    private GameUi _ui=null!;
    private readonly List<string> _checks=[];
    private readonly List<object> _bounds=[];
    private string _output="";
    private int _equipmentIntents,_useIntents;
    private static IEnumerable<Node> Walk(Node node)
    { if(node.IsQueuedForDeletion())yield break;yield return node;foreach(var child in node.GetChildren())foreach(var n in Walk(child))yield return n; }
    private void Check(bool value,string label)
    { if(!value)throw new InvalidDataException(label);_checks.Add(label);GD.Print("HEADGEAR_ICON_CHECK "+label); }
    private async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private SourcePrefabView View(string source)=>Walk(_ui).OfType<SourcePrefabView>().Single(v=>v.SourcePath.EndsWith(source,StringComparison.Ordinal));
    private Button ItemButton(long id)=>Walk(_ui).OfType<Button>().Single(b=>b.Name=="StarterBagItem_"+id);
    private static StarterStoryItemState Item(int particular,string name)=>new(700+particular,1,0,103,particular,name,1,0,0,5,8,CapHash);
    private static string? Resolve(StarterStoryItemState item)=>(string?)typeof(GameUi).GetMethod("StarterVerifiedIcon",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,[item]);
    private async Task Pointer(Button button,MouseButton mouse=MouseButton.Left)
    {
        var point=button.GetGlobalTransformWithCanvas()*(button.Size/2);
        Check(button.IsVisibleInTree()&&!button.Disabled&&GetViewport().GetVisibleRect().HasPoint(point),"actual_retained_item_pointer_target");
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=mouse,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=mouse,Pressed=false},true);await Frames();
    }
    private async Task Capture(string name)
    {
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var image=GetViewport().GetTexture().GetImage();
        Check(image.SavePng(Path.Combine(_output,name+".png"))==Error.Ok,"capture_"+name);
    }
    private async Task NativePixels(string name,AtlasTexture icon,Rect2 region,Rect2 margin)
    {
        Check(icon.Region==region&&icon.Margin==margin&&icon.FilterClip,"exact_source_rectangle_and_padding_"+name);
        Check(icon.GetSize()==new Vector2(120,120),"logical120x120_"+name);
        using var raw=Image.LoadFromFile(ProjectSettings.GlobalizePath("res://assets/ui/source/UI_Item_d6c2b728b1.png"));
        using(var originalTrim=raw.GetRegion(new Rect2I((int)region.Position.X,(int)region.Position.Y,(int)region.Size.X,(int)region.Size.Y)))
            Check(originalTrim.SavePng(Path.Combine(_output,name+"-original-trim.png"))==Error.Ok,"save_unmodified_source_trim_"+name);
        string import=System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://assets/ui/source/UI_Item_d6c2b728b1.png.import"));
        Check(import.Contains("process/fix_alpha_border=true")&&import.Contains("process/premult_alpha=false")&&import.Contains("compress/mode=0"),"unchanged_existing_lossless_import_alpha_edge_fix_"+name);
        raw.FixAlphaEdges(); // Match the existing atlas import setting; never rewrite the source PNG.
        using var pixels=icon.GetImage();int opaque=0;
        // Godot AtlasTexture.GetImage() returns the stored trim, while GetSize()/drawing apply Margin.
        Check(pixels.GetWidth()==region.Size.X&&pixels.GetHeight()==region.Size.Y,"atlas_image_is_original_trim_"+name);
        for(int y=0;y<pixels.GetHeight();y++)for(int x=0;x<pixels.GetWidth();x++)
        {
            int sx=x,sy=y;
            var actual=pixels.GetPixel(x,y);
            if(sx<0||sy<0||sx>=region.Size.X||sy>=region.Size.Y){CheckPixel(actual.A==0,"padding_pixel_"+name);continue;}
            var expected=raw.GetPixel((int)region.Position.X+sx,(int)region.Position.Y+sy);
            CheckPixel(Math.Abs(actual.A-expected.A)<.005f,"alpha_pixel_"+name);
            if(expected.A>.01f){opaque++;CheckPixel(Math.Abs(actual.R-expected.R)<.005f&&Math.Abs(actual.G-expected.G)<.005f&&Math.Abs(actual.B-expected.B)<.005f,"rgb_pixel_"+name);}
        }
        Check(opaque>200,"all_imported_pixels_match_existing_alpha_edge_pipeline_"+name);
        Check(pixels.SavePng(Path.Combine(_output,name+"-imported-trim.png"))==Error.Ok,"save_existing_import_trim_pixels_"+name);
        var viewport=new SubViewport{Size=new(120,120),TransparentBg=true,Disable3D=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);
        viewport.AddChild(new SourcePrefabImage{Texture=icon,Size=new(120,120),TextureFilter=CanvasItem.TextureFilterEnum.Nearest});await Frames();
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var rendered=viewport.GetTexture().GetImage();var used=rendered.GetUsedRect();
        Check(used.Size.X>10&&used.Size.Y>10&&used.Position.X>=margin.Position.X&&used.Position.Y>=margin.Position.Y&&used.End.X<=margin.Position.X+region.Size.X&&used.End.Y<=margin.Position.Y+region.Size.Y,"rendered1to1_pixels_inside_original_trim_"+name);
        Check(rendered.SavePng(Path.Combine(_output,name+"-rendered120.png"))==Error.Ok,"save_rendered1to1_"+name);
        viewport.QueueFree();await Frames();
    }
    private static void CheckPixel(bool value,string label){if(!value)throw new InvalidDataException(label);}
    public override async void _Ready()
    {
        try
        {
            _output=OS.GetEnvironment("HEADGEAR_ICON_OUTPUT");
            if(_output.Length==0||DisplayServer.GetName()=="headless")throw new InvalidOperationException("actual_display_and_output_required");
            Directory.CreateDirectory(_output);
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
            _ui=new GameUi{BusinessUiEnabled=true,AdventureUiEnabled=true};AddChild(_ui);await Frames();
            _ui.StarterStoryEquipmentRequested+=(_,_,_)=>_equipmentIntents++;
            _ui.StarterHeadgearRequested+=(_,_)=>_useIntents++;
            foreach(var entry in new[]{(2,"风雨巾","male",1011u,"man1_cap_002a0",new Rect2(1882,1553,68,48),new Rect2(27,33,52,72)),(38,"彩木发簪","female",10212u,"fm1_cap_002a0",new Rect2(1496,444,104,104),new Rect2(8,11,16,16))})
            {
                var (particular,name,gender,appearance,sprite,region,margin)=entry;var item=Item(particular,name);string key="UI_Item:"+sprite;
                Check(Resolve(item)==key,"exact_tuple_source_binding_"+gender);
                Check(Resolve(item with{SourceCatalogSha256=new string('0',64)}) is null,"wrong_source_hash_rejected_"+gender);
                Check(Resolve(item with{Particular=20}) is null&&Resolve(item with{Genre=1}) is null&&Resolve(item with{Detail=102}) is null,"wrong_tuple_rejected_"+gender);
                Check(Resolve(item with{Name="名称不是图标身份"})==key,"name_never_selects_icon_"+gender);
                var icon=SourceIcons.Get(key) as AtlasTexture??throw new InvalidDataException("missing_native_icon_"+gender);
                await NativePixels(gender,icon,region,margin);
                var identity=new AdventurePlayerSummary{CharacterId=(uint)item.InstanceId,CharacterGeneration=1,AppearanceId=appearance,Gender=gender,Revision=1,Hp=100,MaxHp=100};
                _ui.ShowAdventureWorld(new BusinessActorState{CharacterId=identity.CharacterId,Generation=1,Name="图标展示测试（合成状态）",Level=8,Adventure=identity});
                var state=new StarterStoryState(identity.CharacterId,1,20,8,146,850,63,5,1000,16,0,[],[item],1,"synthetic-presentation-only","synthetic-presentation-only");
                byte[] before=WireJson.Encode(state);
                for(int repeat=0;repeat<3;repeat++)
                {
                    _ui.ShowStarterInventory(state,new StarterStoryInventoryContext("synthetic-"+gender+repeat,identity.CharacterId,1,20,long.MaxValue));await Frames();
                    var bag=View("RoleBagForm.prefab");var button=ItemButton(item.InstanceId);
                    var image=SourcePrefabView.ChildComponent<SourcePrefabImage>((Control)button.GetParent(),"$icon")!;
                    Check(image.IsVisibleInTree()&&ReferenceEquals(image.Texture,icon),"original_bag_uses_exact_icon_"+gender+repeat);
                    Check(!button.GetNode<Label>("StarterOwnedItemName").Visible,"no_text_over_icon_"+gender+repeat);
                    Check(SourceRolePreview.LivePreviews==1,"single_inert_original_preview_"+gender+repeat);
                    var actor=Walk(_ui).OfType<ActorView>().Single();string model=actor.ModelPath;
                    Check(model==AdventureAvatarAssets.Model(appearance,gender),"unchanged_original_character_preview_"+gender+repeat);
                    if(repeat==0){_bounds.Add(new{gender,view="bag",bounds=image.GetGlobalRect().ToString()});await Capture(gender+"-bag");}
                    await Pointer(button,MouseButton.Right);Check(_equipmentIntents==0,"headgear_right_click_does_not_equip_"+gender+repeat);
                    await Pointer(button);var tip=View("ItemTips.prefab");var tipImage=tip.Component<SourcePrefabImage>("$itemIcon")!;
                    Check(tipImage.IsVisibleInTree()&&ReferenceEquals(tipImage.Texture,icon),"original_tooltip_uses_exact_icon_"+gender+repeat);
                    Check(!Walk(tip).OfType<Button>().Any(b=>b.IsVisibleInTree()&&!b.Disabled&&(b.Name.ToString().StartsWith("StarterEquipItem_")||b.Name.ToString().StartsWith("StarterUseHeadgear_"))),"no_cap_equip_or_use_control_"+gender+repeat);
                    Check(actor.ModelPath==model&&_equipmentIntents==0&&_useIntents==0&&before.SequenceEqual(WireJson.Encode(state)),"presentation_does_not_mutate_fixture_or_emit_gameplay_"+gender+repeat);
                    if(repeat==0){_bounds.Add(new{gender,view="tooltip",bounds=tipImage.GetGlobalRect().ToString()});await Capture(gender+"-tooltip");}
                    _ui.CloseModal();await Frames();Check(SourceRolePreview.LivePreviews==0,"close_releases_preview_"+gender+repeat);
                }
                _ui.ShowLogin();await Frames();
            }
            _ui.QueueFree();await Frames();GC.Collect();GC.WaitForPendingFinalizers();await Frames();
            Report(true);GD.Print("HEADGEAR_ICON_PRESENTATION_PASS checks="+_checks.Count);GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);Report(false,e.Message);GetTree().Quit(1);}
    }
    private void Report(bool passed,string? error=null)
    {
        if(_output.Length>0)File.WriteAllText(Path.Combine(_output,"report.json"),JsonSerializer.Serialize(new{passed,error,
            scope="Synthetic presentation-only fixture through unchanged production original bag/tooltip/atlas renderer; no earned-item, TCP, save, server, or gameplay claim",checks=_checks,bounds=_bounds,
            equipmentIntents=_equipmentIntents,useIntents=_useIntents,display=DisplayServer.GetName()},new JsonSerializerOptions{WriteIndented=true}));
    }
}
