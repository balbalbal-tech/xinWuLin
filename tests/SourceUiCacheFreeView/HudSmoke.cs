using Godot;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class HudSmoke : Node
{
 private readonly List<string> checks=[];
 private NewConfiguredSourceHudView hud=null!;private SourcePrefabView source=null!;
 private SubViewport viewport=null!;
 private readonly List<object> geometry=[];
 private int worldClicks,mapClicks,upgradeClicks;
 private string directory="";
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static Rect2 Rect(Control c)=>c.GetGlobalTransform()*new Rect2(Vector2.Zero,c.Size);
 private async Task Click(Vector2 p)
 {
  viewport.PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();
  viewport.PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=p,GlobalPosition=p},true);await Frames();
  viewport.PushInput(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=p,GlobalPosition=p},true);await Frames();
 }
 public override async void _Ready()
 {
  try
  {
   directory=OS.GetEnvironment("HUD_SMOKE_OUTPUT");if(string.IsNullOrEmpty(directory))throw new InvalidDataException("output_required");
   viewport=new SubViewport{Size=new Vector2I(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);
   var canvas=new CanvasLayer();viewport.AddChild(canvas);var world=new ColorRect{Color=new Color(.08f,.12f,.16f),MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(world);world.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
   world.GuiInput+=e=>{if(e is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})worldClicks++;};
   Check(!System.IO.Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported"))||!System.IO.Directory.EnumerateFiles(ProjectSettings.GlobalizePath("res://.godot/imported"),"*.ctex",SearchOption.AllDirectories).Any(),"source_ui_imported_cache_absent_before_load");
   hud=new();canvas.AddChild(hud);hud.Configure(()=>mapClicks++,()=>upgradeClicks++);source=hud.GetChildren().OfType<SourcePrefabView>().Single();
   Check(typeof(NewConfiguredSourceHudView).Assembly.ManifestModule.ModuleVersionId.ToString()=="f2ce353a-bd01-491b-8454-7202d26c330b","actual_client_mvid");
   Check(typeof(NewManualLevelState).Assembly.ManifestModule.ModuleVersionId.ToString()=="be2b56b4-dd05-4ff0-9dbf-817b81b53eed","actual_shared_mvid");
   Check(source.SourcePath=="Assets/Resources/MainWindow.prefab"&&source.SourceNodeCount==1085,"source_original_ngui_1085");
   Check(source.Object("$myHpSlider")!.GetMeta("unity_file_id").AsString()=="1651535779410876","source_hp_file_id");
   var textures=(Dictionary<string,Texture2D>)typeof(SourcePrefabView).GetField("_textures",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(source)!;
   Check(textures.Count>0&&textures.All(pair=>{var bytes=Godot.FileAccess.GetFileAsBytes(pair.Key);return pair.Value is ImageTexture&&bytes.Length>=24&&pair.Value.GetWidth()==System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16,4))&&pair.Value.GetHeight()==System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20,4));}),"source_ui_textures_are_actual_raw_image_textures");
   foreach(var size in new[]{new Vector2I(1440,900),new Vector2I(1280,720),new Vector2I(1920,1080)})
   {
    string tag=$"{size.X}x{size.Y}";viewport.Size=size;await Frames(6);Check(viewport.GetVisibleRect().Size==new Vector2(size.X,size.Y),tag+"_headless_viewport_geometry_exact");
    hud.Present(false,null,null,false,false);await Frames();Check(!hud.IsVisibleInTree(),tag+"_no_owner_hidden");
    hud.Present(true,null,null,true,false);await Frames();
    Check(source.Component<Label>("$hpLbl")!.Text=="未同步"&&!source.At<SourcePrefabImage>("$myHpSlider/fg")!.Visible,tag+"_hp_unknown_not_zero");
    Check(source.Component<Label>("$mpLbl")!.Text=="未接入"&&!source.At<SourcePrefabImage>("$myMpSlider/fg")!.Visible,tag+"_mp_not_fabricated");
    Check(source.Component<Label>("$HeroLevel")!.Text=="—"&&source.Component<Label>("$lblexp")!.Text=="经验未同步",tag+"_ledger_unknown_not_template");
    Check(!source.Object("$myJlSlider")!.Visible&&!source.Object("$myJYSlider")!.Visible,tag+"_unknown_energy_hidden");
    var map=source.Component<Button>("$WorldMapBtn")!;var menu=source.Component<Button>("$menuBtn")!;var upgrade=source.Component<Button>("$Manuallevelup")!;var bag=source.Component<Button>("$bagBtn")!;
    Check(!Rect(map).Intersects(Rect(menu)),tag+"_map_menu_nonoverlap");
    Check(!source.Object("$menuGo")!.Visible,tag+"_menu_initially_closed");
    int w=worldClicks,unavailableUpgrade=upgradeClicks;await Click(Rect(menu).GetCenter());Check(source.Object("$menuGo")!.Visible&&worldClicks==w,tag+"_headless_gui_menu_click_opens_no_world");
    await Click(Rect(menu).GetCenter());Check(!source.Object("$menuGo")!.Visible&&worldClicks==w,tag+"_headless_gui_menu_click_closes_no_world");
    Check(bag.Disabled&&bag.MouseFilter==Control.MouseFilterEnum.Stop,tag+"_unavailable_bag_disabled_stop");await Click(Rect(bag).GetCenter());Check(worldClicks==w,tag+"_disabled_bag_no_clickthrough");
    await Click(Rect(upgrade).GetCenter());Check(upgradeClicks==unavailableUpgrade&&worldClicks==w,tag+"_unknown_ledger_upgrade_no_action");
    await Click(new Vector2(size.X*.2f,size.Y*.5f));Check(worldClicks==w+1,tag+"_outside_hud_world_click");
    var hp=new NewPlayerHealthState(new(101,39,1000039,1,new string('a',32)),1,1,1,37,100,"Alive","");
    var ledger=new NewManualLevelState(new("fixture-owner",101,39,1,1,4,new string('a',64)),5,NewConfiguredManualLevelProtocol.StorageProfile,NewConfiguredManualLevelProtocol.UiContractId,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,2,70,10,60,20);
    hud.Present(true,hp,ledger,true,true);await Frames();
    Check(source.Component<Label>("$hpLbl")!.Text=="37/100"&&Math.Abs(source.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill-.37)<.0001,tag+"_fixture_hp_updates_original_fill");
    Check(source.Component<Label>("$HeroLevel")!.Text=="2"&&source.Component<Label>("$lblexp")!.Text=="可用 60"&&!source.At<SourcePrefabImage>("$expSlider/Foreground")!.Visible,tag+"_fixture_available60_not_earned70");
    int oldMap=mapClicks;await Click(Rect(map).GetCenter());Check(mapClicks==oldMap+1&&worldClicks==w+1,tag+"_headless_gui_map_callback_once");
    int oldUpgrade=upgradeClicks;await Click(Rect(upgrade).GetCenter());Check(upgradeClicks==oldUpgrade+1&&worldClicks==w+1,tag+"_headless_gui_upgrade_callback_once");
    var viewportBounds=new Rect2(Vector2.Zero,new Vector2(size.X,size.Y));
    foreach(string name in new[]{"$hpLbl","$mpLbl","$HeroLevel","$lblexp","$playerName"})
    {var label=source.Component<Label>(name)!;Check(viewportBounds.Encloses(Rect(label)),tag+"_bounds_"+name);var font=label.GetThemeFont("font");Check(label.Text.EnumerateRunes().All(r=>font.HasChar(r.Value)),tag+"_glyphs_"+name);}
    geometry.Add(new{viewport=tag,labels=new[]{"$hpLbl","$mpLbl","$HeroLevel","$lblexp","$playerName"}.Select(name=>{var label=source.Component<Label>(name)!;var rect=Rect(label);return new{name,text=label.Text,x=rect.Position.X,y=rect.Position.Y,width=rect.Size.X,height=rect.Size.Y,fontSize=label.GetThemeFontSize("font_size")};}).ToArray()});
    hud.Present(true,hp with{Hp=0,Phase="Dead",DeathNonce=new string('b',32)},ledger,false,false);await Frames();Check(source.Component<Label>("$hpLbl")!.Text=="0/100"&&source.At<SourcePrefabImage>("$myHpSlider/fg")!.Visible&&source.At<SourcePrefabImage>("$myHpSlider/fg")!.Fill==0,tag+"_fixture_zero_distinct_unknown");
    await Click(Rect(menu).GetCenter());hud.Present(false,null,null,false,false);hud.Present(true,null,null,true,false);await Frames();Check(!source.Object("$menuGo")!.Visible&&source.Component<Label>("$hpLbl")!.Text=="未同步",tag+"_hide_reopen_no_stale_menu_or_hp");

   }
   Check(!System.IO.Directory.Exists(ProjectSettings.GlobalizePath("res://.godot/imported"))||!System.IO.Directory.EnumerateFiles(ProjectSettings.GlobalizePath("res://.godot/imported"),"*.ctex",SearchOption.AllDirectories).Any(),"source_ui_imported_cache_absent_after_checks");
   System.IO.File.WriteAllText(System.IO.Path.Combine(directory,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,geometry,scope="actual HEADLESS source View/GUI routing with fixture values; NO raster/screenshots/OS display/Main/Host/Windows"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(directory!="")System.IO.File.WriteAllText(System.IO.Path.Combine(directory,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
