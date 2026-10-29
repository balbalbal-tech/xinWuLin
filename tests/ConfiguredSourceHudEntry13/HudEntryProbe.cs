using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
// Isolated input adapter: does not initialize a world, transport, authority or network.
// Inherits the actual product _Input unchanged; only unrelated startup/frame paths are suppressed.
public partial class InputOnlyMain:NewConfiguredWorldMain
{
 public int UnhandledEscapes;
 public override void _Ready(){}
 public override void _Process(double delta){}
 public override void _Notification(int what){}
 public override void _UnhandledInput(InputEvent e){if(e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})UnhandledEscapes++;}
 public override void _ExitTree(){((IDisposable)typeof(NewConfiguredWorldMain).GetField("connection",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(this)!).Dispose();}
}
public partial class HudEntryProbe:Node
{
 private readonly List<string> checks=[];private string output="";private SubViewport viewport=null!;
 private const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
 private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private async Task Key(bool echo=false){viewport.PushInput(new InputEventKey{Pressed=true,Echo=echo,Keycode=Godot.Key.Escape},true);await Frames();viewport.PushInput(new InputEventKey{Pressed=false,Keycode=Godot.Key.Escape},true);await Frames();}
 private async Task Click(Control button){var at=(button.GetGlobalTransform()*new Rect2(Vector2.Zero,button.Size)).GetCenter();viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=false,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("HUD_ENTRY_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredSourceHudView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("HUD_ENTRY_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewConfiguredEntity).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("HUD_ENTRY_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);
   var main=new InputOnlyMain();viewport.AddChild(main);var canvas=new CanvasLayer();main.AddChild(canvas);
   int sends=0;var manual=new NewConfiguredManualLevelClient();canvas.AddChild(manual);manual.Configure(()=>null,q=>{sends++;return Task.CompletedTask;},()=>true,()=>true,()=>{},_=>{},_=>{});await Frames();
   var debug=manual.GetNode<Button>("NewManualLevelOpen");var oldLabel=manual.GetNode<Label>("NewManualLevelHud");Check(debug.Visible&&oldLabel.Visible,"standalone_manual_fallback_retained");
   var hud=new NewConfiguredSourceHudView();canvas.AddChild(hud);hud.Configure(()=>{},manual.OpenFromSourceHud,()=>{});hud.Present(true,null,null,false,false,false);manual.UseSourceHudEntry();await Frames();
   Check(!debug.Visible&&!oldLabel.Visible&&manual.DisplayState is null,"source_hud_hides_duplicate_debug_without_fake_state");
   var source=hud.GetChildren().OfType<SourcePrefabView>().Single();var menu=source.Object("$menuGo")!;var button=source.Component<Button>("$menuBtn")!;
   Check(source.Component<Button>("$Manuallevelup")!.Name=="SourceHudManualUpgrade"&&source.Component<Button>("$WorldMapBtn")!.Name=="SourceHudWorldMap"&&source.Component<Button>("$bagBtn")!.Name=="SourceHudInventory","existing_original_entries_retained");
   // Test-only UI reference attachment. No position, health, roster, receiver or server authority is supplied.
   typeof(NewConfiguredWorldMain).GetField("sourceHud",Hidden)!.SetValue(main,hud);
   await Click(button);Check(menu.IsVisibleInTree(),"real_menu_button_opens_source_menu");
   var intent=typeof(NewConfiguredWorldMain).GetField("clickAttack",Hidden)!.GetValue(main)!;var type=intent.GetType();var ownerType=type.Assembly.GetType("Jianxia2.Client.Business.NewClickAttackOwner",true)!;
   var owner=Activator.CreateInstance(ownerType,Hidden,null,new object[]{new object(),1,1,(uint)1,(long)1,new string('a',32)},null)!;
   type.GetMethod("Begin",Hidden)!.Invoke(intent,new object[]{owner,(uint)100013186,(long)1,(long)1});type.GetMethod("Issued",Hidden)!.Invoke(intent,new object[]{(long)7,(long)9});type.GetMethod("Result",Hidden)!.Invoke(intent,new object[]{(long)7,true});
   object Value(string key)=>type.GetProperty(key,Hidden)!.GetValue(intent)!;
   await Key();Check(!menu.Visible&&(bool)Value("Active")&&(long)Value("PendingSequence")==7&&(bool)Value("Committed"),"menu_escape_preserves_controlled_pending_intent_receipt");
   Check(main.UnhandledEscapes==0,"menu_escape_consumed_before_world_fallback");
   await Key();Check(!(bool)Value("Active")&&(long)Value("PendingSequence")==0&&main.UnhandledEscapes==1,"second_escape_uses_original_cancel_path");
   await Click(button);await Key(true);Check(menu.Visible,"echo_escape_not_consumed_as_menu_dismissal");
   hud.Present(false,null,null,false,false,false);Check(!menu.Visible,"hidden_world_retires_expanded_menu");
   hud.Present(true,null,null,false,false,false);await Frames();Check(!menu.Visible&&!debug.Visible&&!oldLabel.Visible,"reshown_hud_stays_closed_without_debug_entry");
   manual.OpenFromSourceHud();Check(sends==0&&!manual.IsOpen&&manual.DisplayState is null,"unauthenticated_source_upgrade_cannot_issue_or_fabricate");
   main.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Actual HUD and Manual native controls plus isolated actual Main._Input; controlled pure intent only, no TCP/world authority/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
