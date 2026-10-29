using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class OrdinaryLifeUiProbe:Node
{
 private readonly List<string> checks=[];private string output="";private SubViewport viewport=null!;
 private void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);GD.Print("PASS "+name);}
 private async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 private static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Nodes(c))yield return d;}
 private async Task Click(Button b){var at=(b.GetGlobalTransform()*new Rect2(Vector2.Zero,b.Size)).GetCenter();if(!new Rect2(Vector2.Zero,new Vector2(1440,900)).HasPoint(at))throw new Exception("button_not_in_viewport");viewport.PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=true,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();viewport.PushInput(new InputEventMouseButton{Pressed=false,ButtonIndex=MouseButton.Left,Position=at,GlobalPosition=at},true);await Frames();}
 public override async void _Ready()
 {
  try
  {
   output=OS.GetEnvironment("ORDINARY_LIFE_UI_OUTPUT");if(output=="")throw new InvalidDataException("output_required");
   Check(typeof(NewConfiguredOrdinaryLifeView).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("ORDINARY_LIFE_UI_CLIENT_MVID"),"actual_client_mvid");
   Check(typeof(NewOrdinaryPlayerLifeState).Assembly.ManifestModule.ModuleVersionId.ToString()==OS.GetEnvironment("ORDINARY_LIFE_UI_SHARED_MVID"),"actual_shared_mvid");
   viewport=new SubViewport{Size=new(1440,900),Disable3D=true,GuiDisableInput=false,HandleInputLocally=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Always};AddChild(viewport);var canvas=new CanvasLayer();viewport.AddChild(canvas);
   var hud=new NewConfiguredSourceHudView();canvas.AddChild(hud);hud.Configure(()=>{},()=>{},()=>{});hud.Present(true,null,null,false,false,false);hud.PresentOrdinaryHealth(null);
   var hudSource=hud.GetChildren().OfType<SourcePrefabView>().Single();var hp=hudSource.Component<Label>("$hpLbl")!;var gauge=hudSource.At<SourcePrefabImage>("$myHpSlider/fg")!;
   NewOrdinaryLifeUiSnapshot? shown=null;int requests=0;var life=new NewConfiguredOrdinaryLifeView();canvas.AddChild(life);life.Configure(()=>shown,()=>{requests++;shown=shown! with{RevivePending=true,CanRevive=false};return true;});await Frames();
   Check(hp.Text=="未同步"&&!gauge.Visible&&!life.Visible,"unknown_life_has_no_hp_or_revive_claim");
   var scope=new NewOrdinaryPlayerLifeScope("controlled-ui-character",1,25,1000025,7,new string('a',32));
   var state=new NewOrdinaryPlayerLifeState(scope,9,2,new string('b',64),3,4,125,200,"Alive","");NewConfiguredOrdinaryPlayerLifeProtocol.Validate(state);
   var transport=new object();shown=new(transport,1,state,false,false,false);hud.PresentOrdinaryHealth(state);await Frames();
   Check(hp.Text=="125/200"&&gauge.Visible&&Math.Abs(gauge.Fill-.625f)<.00001&&!life.Visible,"accepted_hp_uses_real_maximum_not_fixed_100");
   state=state with{Hp=0,Phase="Dead",DeathNonce=new string('c',64),HealthRevision=5};NewConfiguredOrdinaryPlayerLifeProtocol.Validate(state);shown=shown! with{State=state,CanRevive=true};hud.PresentOrdinaryHealth(state);await Frames();
   var form=life.GetChildren().OfType<SourcePrefabView>().Single();var button=form.Component<Button>("$relife_Btn")!;
   Check(life.Visible&&button.IsVisibleInTree()&&!button.Disabled&&!form.Object("$costReviveObj")!.Visible&&hp.Text=="0/200","accepted_death_opens_original_default_only");
   await Click(button);Check(requests==1&&button.Disabled,"explicit_native_click_requests_once_then_pending");await Click(button);Check(requests==1,"pending_native_click_cannot_repeat_request");
   shown=shown! with{CanRevive=true,RevivePending=false,ReviveUnconfirmed=true};await Frames();button.EmitSignal(BaseButton.SignalName.Pressed);Check(button.Disabled&&requests==1,"unconfirmed_result_cannot_retry_even_inconsistent_canrevive");
   shown=shown! with{Transport=new object(),LocalGeneration=2,CanRevive=true,ReviveUnconfirmed=false};button.EmitSignal(BaseButton.SignalName.Pressed);Check(requests==1,"old_transport_button_rechecks_owner_before_next_render");await Frames();
   state=state with{Scope=scope with{MapEpoch=8,InstanceId=new string('d',32)},WorldRevision=10,StoreRevision=3,AggregateSha256=new string('e',64),Hp=200,Phase="Alive",DeathNonce="",LifeSequence=4,HealthRevision=6};NewConfiguredOrdinaryPlayerLifeProtocol.Validate(state);shown=shown! with{State=state,CanRevive=false};hud.PresentOrdinaryHealth(state);await Frames();Check(!life.Visible&&life.GetChildCount()==0&&hp.Text=="200/200","new_alive_life_retires_original_death_window");
   shown=null;hud.PresentOrdinaryHealth(null);await Frames();Check(!life.Visible&&hp.Text=="未同步"&&!gauge.Visible,"owner_retirement_clears_confirmed_hp_presentation");
   int reconnects=0;bool reconnectObservedDead=false;
   life.Configure(()=>shown,()=>{requests++;return true;},()=>{reconnects++;reconnectObservedDead=shown is{State.Hp:0,State.Phase:"Dead"};shown=null;});
   state=state with{Hp=0,Phase="Dead",DeathNonce=new string('f',64),HealthRevision=7};NewConfiguredOrdinaryPlayerLifeProtocol.Validate(state);
   shown=new(new object(),3,state,false,true,false);await Frames();
   var recoveryForm=life.GetChildren().OfType<SourcePrefabView>().Single();var recoveryButton=recoveryForm.Component<Button>("$relife_Btn")!;
   await Click(recoveryButton);Check(recoveryButton.Disabled&&reconnects==0&&requests==1,"reconnect_callback_does_not_enable_pending_button");
   shown=shown! with{ReviveUnconfirmed=true};await Frames();var stale=recoveryButton;
   shown=shown! with{Transport=new object(),LocalGeneration=4};stale.EmitSignal(BaseButton.SignalName.Pressed);
   Check(reconnects==0&&requests==1,"unconfirmed_old_window_cannot_reconnect_replacement_owner");await Frames();
   recoveryForm=life.GetChildren().OfType<SourcePrefabView>().Single();recoveryButton=recoveryForm.Component<Button>("$relife_Btn")!;
   await Click(recoveryButton);await Frames();
   Check(reconnects==1&&requests==1&&reconnectObservedDead&&shown is null&&!life.Visible&&life.GetChildCount()==0,"original_unconfirmed_button_reconnects_only_and_retires_without_heal");
   life.QueueFree();hud.QueueFree();await Frames();File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Controlled accepted display snapshots and actual original UI recovery callback; no Main network timeout/server grant/Windows/raster"}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);if(output!="")File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="FAIL",checks,error=e.ToString()}));GetTree().Quit(1);}
 }
}
