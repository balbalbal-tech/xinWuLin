using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
// Instantiated only by the future reviewed identity bootstrap, after deployment admission.
public partial class ManualHudProbe : Node
{
 int assertions,cases; readonly List<NewManualLevelRequest> sent=[];
 NewConfiguredManualLevelClient? component; Label? hud; Button? entry; Node[] children=[];
 bool enabled=true,canIssue=true; NewManualClientContext context=new(1,11,25,21,31);
 void A(bool value,string why){assertions++;if(!value)throw new InvalidDataException(why);}
 async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 void Case(string name){cases++;GD.Print("CASE "+name+" PASS");}
 NewManualLevelReply Reply(NewManualLevelRequest q)=>new(q.RequestId,true,"state",new(new("manual-owner",11,q.MapId,q.MapEpoch,q.WorldRevision,7,new string('c',64)),14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.LedgerUiContract,NewConfiguredManualLevelProtocol.Policy,NewConfiguredManualLevelProtocol.TableSha256,1,1,100,0,100,10));
 public async Task RunVerified()
 {
  Exception? failure=null;
  try
  {
   component=new(){Name="WholeManualControl"};component.SetProcess(false);AddChild(component);component.SetProcess(false);
   hud=component.GetNode<Label>("NewManualLevelHud");entry=component.GetNode<Button>("NewManualLevelOpen");
   component.Configure(()=>context,q=>{sent.Add(q);return Task.CompletedTask;},()=>enabled,()=>true,()=>{},_=>{},s=>throw new InvalidDataException("fatal:"+s),()=>canIssue);
   component.AuthenticateTrainingEquipment(context);
   component.RequestRefresh();component.RequestRefresh();component.RequestRefresh();await Frames();
   A(sent.Count==0,"disabled process must not issue");component.SetProcess(true);await Frames();
   A(sent.Count==1&&sent[0].Operation==NewManualLevelOperation.Read,"real SceneTree must issue one coalesced read");
   A(hud.IsVisibleInTree()&&entry.IsVisibleInTree(),"actual Controls visible");
   component.Receive(NewConfiguredManualLevelProtocol.State,Reply(sent[0]));await Frames();
   A(hud.Text=="当前等级 1 · 累计获得100 / 已花费0 / 可用100","real Label text");
   A(hud.GetMeta("manual_derived_level").AsInt64()==1&&hud.GetMeta("manual_creation_seed_level").AsInt64()==1,"level metadata");
   A(hud.GetMeta("manual_available").AsInt64()==100&&hud.GetMeta("manual_store_revision").AsInt64()==7&&hud.GetMeta("manual_aggregate_sha256").AsString()==new string('c',64),"authority metadata");
   var font=hud.GetThemeFont("font");
   A(font is FontFile ff&&!ff.AllowSystemFallback,"real source FontFile without system fallback");
   A(font.GetMeta("source_font_path").AsString()=="res://assets/fonts/simhei.ttf"&&font.GetMeta("source_font_sha256").AsString()=="aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8","font identity");
   Case("real_process_to_hud");
   enabled=false;component.RequestRefresh();await Frames();A(sent.Count==1&&!hud.Visible&&!entry.Visible,"disabled hides actual HUD and defers");
   enabled=true;canIssue=false;await Frames();A(sent.Count==1&&hud.Visible&&entry.Disabled,"issue callback gates actual frame");
   canIssue=true;await Frames();A(sent.Count==2,"release issues pending flag");component.Receive(NewConfiguredManualLevelProtocol.State,Reply(sent[1]));await Frames();
   A(!entry.Disabled&&component.DisplayState is not null,"correlated state enables actual button");Case("actual_control_gates");
   component.Invalidate();await Frames();A(entry.Disabled&&component.DisplayState is null,"invalidated actual entry");
   A(hud.Text=="当前等级/经验：等待服务端存档","invalidated text");
   A(new[]{"manual_derived_level","manual_creation_seed_level","manual_available","manual_store_revision","manual_aggregate_sha256"}.All(k=>!hud.HasMeta(k)),"all authority metadata cleared");Case("actual_metadata_invalidation");
  }
  catch(Exception e){failure=e;}
  finally
  {
   if(component is not null&&GodotObject.IsInstanceValid(component)){children=component.GetChildren().ToArray();component.QueueFree();await Frames();}
  }
  if(failure is not null)throw failure;
  A(component is not null&&!GodotObject.IsInstanceValid(component),"component actually freed");
  A(children.Length>=4&&children.All(n=>!GodotObject.IsInstanceValid(n)),"view and actual controls freed");Case("actual_scene_cleanup");
  GD.Print($"PASS whole Manual Control HUD: {cases} cases, {assertions} assertions; real SceneTree/Label, callback and reply doubles; no form/GPU/fullMain proof.");
 }
}
