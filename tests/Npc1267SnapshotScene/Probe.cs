using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Actual Godot Controls and viewport-local pointer events. Synthetic admission,
// clock and transport only: no Host, Store, Main, TCP, OS input or reward claim.
public partial class Probe : Node
{
 internal sealed record SourcePage(uint DialogueId,string Text,string Sha256);
 internal sealed record PagesData(long PublisherEntity,long VerifierEntity,uint GroupId,SourcePage[] Pages,string SourcePointer);
 PagesData source=null!;int assertions,logBytes;readonly List<string> cases=[];
 static string H(char c)=>new(c,64);
 void Need(bool ok,string name){if(!ok)throw new InvalidOperationException(name);assertions++;}
 void Record(object value)
 {string text=JsonSerializer.Serialize(value);logBytes=checked(logBytes+Encoding.UTF8.GetByteCount(text)+1);Need(logBytes<=65536,"fixture_log_64KiB");GD.Print(text);}
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 static T Field<T>(object owner,string name)=>
  (T)(owner.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(owner)??throw new InvalidDataException("actual_field_missing:"+name));
 void Done(string name){Need(!cases.Contains(name),"unique_case");cases.Add(name);Record(new{kind="scene_case",name,assertions});}
 public override async void _Ready()
 {
  try
  {
   using(var input=Godot.FileAccess.Open("res://fixture-data/SourcePages.json",Godot.FileAccess.ModeFlags.Read))
   {
    Need(input is not null&&input.GetLength()<=16384,"bounded_pinned_source_pages");
    source=JsonSerializer.Deserialize<PagesData>(input!.GetBuffer((long)input.GetLength()))??throw new InvalidDataException("source_pages_null");
   }
   Need(source.PublisherEntity==100013548&&source.GroupId==1267100&&source.Pages.Length==4,"publisher_actual_source_selection");
   for(int i=0;i<4;i++)Need(source.Pages[i].DialogueId==1267100+i&&
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source.Pages[i].Text))).ToLowerInvariant()==source.Pages[i].Sha256,"actual_page_identity:"+i);
   // No Text or Size mutation of the production modal is used to make it fit.
   foreach(var size in new[]{new Vector2I(960,540),new Vector2I(1280,720)})
   {
    GetTree().Root.Size=size;await Frames();
    Need(GetViewport().GetVisibleRect().Size==new Vector2(size.X,size.Y),"actual_viewport_size");
    foreach(string phase in new[]{"NotAccepted","Active","Ready","Completed"})
     foreach(bool publisher in new[]{true,false})await SnapshotCase(size.X,phase,publisher);
   }
   Need(cases.Count==16,"sixteen_snapshot_groups_complete");
   Record(new{kind="NPC1267_SNAPSHOT_SCENE_PASS",cases=cases.ToArray(),assertions,sourcePages=4,
    actualControls=true,viewportPointerInput=true,injectedNativeFocusNotification=false,
    syntheticClockAndReplies=true,HostStoreMainNetwork=false,osPointerFocus=false,pixelRendering=false});
   GetTree().Quit(0);
  }
  catch(Exception ex)
  {GD.PrintErr(JsonSerializer.Serialize(new{kind="NPC1267_SNAPSHOT_SCENE_FAIL",error=ex.GetType().Name,message=ex.Message,completed=cases.ToArray(),assertions}));GetTree().Quit(1);}
 }
 sealed class Harness
 {
  internal readonly NewDefault1267View View=new();internal readonly NewDefault1267ClientState State;
  internal readonly NewDefault1267Negotiation N=new(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,H('a'),H('b'),"synthetic-scene-owner",11,21);
  internal readonly List<NewDefault1267Request> Sent=[];internal long Now=1000,BeginAt;internal int Closes,RefreshRequests;
  readonly Probe probe;
  internal Harness(Probe probe)
  {
   this.probe=probe;State=new(()=>Now);
   State.Admit(new(1,N.Mode,22,N.Profile,N.ManifestIdentity,N.BindingIdentity),new(N,"AwaitingRosterAck",null,null));
   State.Observe(new(N,"Ready",7,H('c')));View.Configure(State,Send,Close);probe.AddChild(View);
  }
  internal Label Body=>Field<Label>(View,"body");internal Button Confirm=>Field<Button>(View,"confirm");internal Button Dismiss=>Field<Button>(View,"dismiss");
  internal PanelContainer Panel=>Field<PanelContainer>(View,"panel");
  internal void Send(string operation)
  {var q=State.Request(operation)??throw new InvalidOperationException("actual_state_refused_action:"+operation);Sent.Add(q);if(operation=="BeginAccept")BeginAt=Now;View.Refresh();}
  internal void Close(){Closes++;State.Close();View.Refresh();}
  internal NewDefault1267Request Last=>Sent[^1];
  internal void Open(bool publisher=true,string? phase=null)
  {probe.Need(State.Open(publisher?probe.source.PublisherEntity:probe.source.VerifierEntity,publisher),"synthetic_scope_open");Send("Inspect");Deliver("Snapshot",phase:phase??(publisher?"NotAccepted":"Ready"),totalExperience:phase=="Completed"?812:71);}
  internal void Deliver(string status,int page=-1,int remaining=10000,string phase="NotAccepted",long totalExperience=70)
  {
   var q=Last;NewDefault1267Page? p=null;
   if(page>=0){var s=probe.source.Pages[page];p=new(page,4,probe.source.GroupId,s.DialogueId,s.Text,s.Sha256,H('d'));}
   bool committed=status=="Committed";
   var r=new NewDefault1267Reply(1,N.Mode,1267,N.ManifestIdentity,N.BindingIdentity,N.CharacterId,N.ConnectionGeneration,N.MapEpoch,
    q.RequestId,status,"synthetic_scene_reply",q.RootRevision+(committed?1:0),committed?H('e'):q.RootSha256,phase,phase is "Ready" or "Completed"?1:0,
    totalExperience,phase=="Completed"?H('f'):"",committed,status=="Capability"?H('f'):"",status=="Capability"?remaining:0,p);
   if(State.Receive(NewDefault1267ReplyCodec.Encode(r,N,q.RequestId)))RefreshRequests++;View.Refresh();
  }
  internal async Task Remove(){probe.RemoveChild(View);View.QueueFree();await probe.Frames();probe.Need(!GodotObject.IsInstanceValid(View),"view_freed");}
 }
 async Task Click(Button button,bool enabled=true)
 {
  var viewport=GetViewport().GetVisibleRect();var rect=button.GetGlobalRect();
  Record(new{kind="pointer",target=button.Text,bounds=Box(rect),viewport=Box(viewport),button.Disabled});
  Need(button.IsVisibleInTree()&&rect.Size.X>0&&rect.Size.Y>0&&viewport.Grow(.5f).Encloses(rect),"actual_button_fully_inside_viewport:"+button.Text);
  Need(button.Disabled!=enabled,"button_enabled_state:"+button.Text);
  var at=rect.GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=at,GlobalPosition=at},true);await Frames();
  if(enabled)Need(ReferenceEquals(GetViewport().GuiGetHoveredControl(),button),"actual_button_owns_hover:"+button.Text);
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=at,GlobalPosition=at,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
 static float[] Box(Rect2 rect)=>[rect.Position.X,rect.Position.Y,rect.Size.X,rect.Size.Y];
 void Layout(Harness h,string stage)
 {
  var viewport=GetViewport().GetVisibleRect();var body=h.Body.GetGlobalRect();var panel=h.Panel.GetGlobalRect();
  var confirm=h.Confirm.GetGlobalRect();var dismiss=h.Dismiss.GetGlobalRect();int lines=h.Body.GetLineCount(),visible=h.Body.GetVisibleLineCount();
  var font=h.Body.GetThemeFont("font") as FontFile;
  Record(new{kind="layout",stage,text=h.Body.Text,body=Box(body),panel=Box(panel),confirm=Box(confirm),dismiss=Box(dismiss),viewport=Box(viewport),lines,visible,
   fontSize=h.Body.GetThemeFontSize("font_size"),minimum=new[]{h.Body.GetMinimumSize().X,h.Body.GetMinimumSize().Y}});
  Need(font is not null&&!font.AllowSystemFallback&&font.GetMeta("source_font_sha256").AsString()==SourceFonts.CjkSourceSha256,"actual_pinned_cjk_font_no_system_fallback");
  Need(h.Body.Text.Where(c=>!char.IsWhiteSpace(c)).All(c=>font!.HasChar(c)),"all_display_characters_have_source_glyphs");
  Need(lines>0&&visible==lines,"no_hidden_text_lines:"+stage);
  Need(viewport.Grow(.5f).Encloses(panel)&&viewport.Grow(.5f).Encloses(body)&&viewport.Grow(.5f).Encloses(confirm)&&viewport.Grow(.5f).Encloses(dismiss),"all_controls_inside_viewport:"+stage);
  Need(panel.Grow(.5f).Encloses(body)&&panel.Grow(.5f).Encloses(confirm)&&panel.Grow(.5f).Encloses(dismiss),"controls_inside_actual_panel:"+stage);
  Need(!body.Intersects(confirm)&&!body.Intersects(dismiss)&&!confirm.Intersects(dismiss),"no_text_button_overlap:"+stage);
 }
 async Task SnapshotCase(int width,string phase,bool publisher)
 {
  var h=new Harness(this);h.Open(publisher,phase);await Frames();
  string label=phase switch{"NotAccepted"=>publisher?"阅读接取对白":"前往发布NPC","Active"=>"进行中","Ready"=>publisher?"前往核验NPC":"核验提交","Completed"=>"已完成",_=>throw new Exception()};
  bool enabled=phase=="NotAccepted"&&publisher||phase=="Ready"&&!publisher;
  string stage=phase switch{"NotAccepted"=>"当前状态：未接取","Active"=>"当前状态：进行中","Ready"=>"当前状态：到访已记录，尚未提交","Completed"=>"当前状态：服务端记录已完成",_=>throw new Exception()};
  Need(h.State.Display?.Status=="Snapshot"&&h.State.Display.Phase==phase,"real_correlated_snapshot");
  Need(h.Body.Text.Contains(stage)&&h.Body.Text.Contains("不是完整任务历史")&&!h.Body.Text.Contains("synthetic_scene_reply")&&!h.Body.Text.Contains("650"),"snapshot_status_scope_not_reward_claim");
  Need(h.Body.Text.Contains("累计经验 "+(phase=="Completed"?812:71)),"server_total_only");
  Need(h.Confirm.Text==label&&h.Confirm.Disabled!=enabled,"phase_role_label_action_gate");
  if(phase=="Active"||phase=="NotAccepted")Need(h.Body.Text.Contains("landmark8（地图1）"),"source_goal_visible");
  if(phase=="Completed")Need(h.Body.Text.Contains("无需再次提交")&&h.Body.Text.Contains("本次查看不会发放奖励"),"completed_not_new_commit");
  Layout(h,"snapshot_"+phase+"_"+(publisher?"publisher":"verifier"));
  Need(h.Sent.Count==1&&h.RefreshRequests==0,"inspect_only_no_ledger_commit_signal");
  await Click(h.Confirm,enabled);
  if(enabled)
  {
   Need(h.Sent.Count==2&&h.State.Pending?.Request.Operation==(publisher?"BeginAccept":"BeginSubmit"),"only_explicit_begin");
   Need(h.Confirm.Disabled,"pending_disabled");await Click(h.Confirm,false);Need(h.Sent.Count==2,"pending_no_replay");
   if(publisher)Need(h.Body.Text.Contains("等待来源对白")&&!h.Body.Text.Contains("当前状态：未接取"),"pending_reading_priority_preserved");
  }
  else{await Click(h.Confirm,false);Need(h.Sent.Count==1&&h.State.Pending is null,"disabled_phase_no_request");}
  int sent=h.Sent.Count;await Click(h.Dismiss);Need(!h.View.Visible&&h.Sent.Count==sent,"close_no_new_request");
  Done("snapshot_"+phase+"_"+(publisher?"publisher":"verifier")+"_"+width);await h.Remove();
 }
}
