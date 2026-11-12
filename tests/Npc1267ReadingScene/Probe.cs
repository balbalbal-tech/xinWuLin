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
    await ReadingAndConfirmation(size.X);await NonMutationClose(size.X);await FocusUnknown(size.X);await ClockBoundary(size.X);
   }
   Need(cases.Count==8,"eight_scenario_groups_complete");
   Record(new{kind="NPC1267_SCENE_PASS",cases=cases.ToArray(),assertions,sourcePages=4,
    actualControls=true,viewportPointerInput=true,injectedNativeFocusNotification=true,
    syntheticClockAndReplies=true,HostStoreMainNetwork=false,osPointerFocus=false,pixelRendering=false});
   GetTree().Quit(0);
  }
  catch(Exception ex)
  {GD.PrintErr(JsonSerializer.Serialize(new{kind="NPC1267_SCENE_FAIL",error=ex.GetType().Name,message=ex.Message,completed=cases.ToArray(),assertions}));GetTree().Quit(1);}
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
  internal void Open(bool publisher=true)
  {probe.Need(State.Open(publisher?probe.source.PublisherEntity:probe.source.VerifierEntity,publisher),"synthetic_scope_open");Send("Inspect");Deliver("Snapshot",phase:publisher?"NotAccepted":"Ready");}
  internal void Deliver(string status,int page=-1,int remaining=10000,string phase="NotAccepted")
  {
   var q=Last;NewDefault1267Page? p=null;
   if(page>=0){var s=probe.source.Pages[page];p=new(page,4,probe.source.GroupId,s.DialogueId,s.Text,s.Sha256,H('d'));}
   bool committed=status=="Committed";
   var r=new NewDefault1267Reply(1,N.Mode,1267,N.ManifestIdentity,N.BindingIdentity,N.CharacterId,N.ConnectionGeneration,N.MapEpoch,
    q.RequestId,status,"synthetic_scene_reply",q.RootRevision+(committed?1:0),committed?H('e'):q.RootSha256,phase,phase is "Ready" or "Completed"?1:0,
    70,phase=="Completed"?H('f'):"",committed,status=="Capability"?H('f'):"",status=="Capability"?remaining:0,p);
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
 async Task Begin(Harness h)
 {h.Open();await Frames();Need(h.Confirm.Text=="阅读接取对白"&&!h.Confirm.Disabled,"snapshot_button");await Click(h.Confirm);Need(h.Last.Operation=="BeginAccept"&&h.State.Pending is{Mutation:true},"button_sent_begin");
  // The real State retains Snapshot while Begin is pending. The View must
  // present the active reading wait, not stale eligibility instructions.
  Need(h.State.IsReading&&h.State.LocalRemainingMilliseconds==120000&&h.Body.Text.Contains("等待来源对白")&&
   h.Body.Text.Contains("本地剩余上界约120秒")&&h.Body.Text.Contains("写入请求在途")&&h.Confirm.Disabled,"pending_begin_state_and_visible_clock");
  Need(h.State.Display?.Status=="Snapshot"&&!h.Body.Text.Contains("到访原landmark8"),"retained_snapshot_does_not_mask_reading_wait");
  h.Now+=1001;h.View.Refresh();await Frames();
  Need(h.Body.Text.Contains("本地剩余上界约119秒")&&h.Confirm.Disabled,"first_page_wait_live_countdown");
  int sent=h.Sent.Count;await Click(h.Confirm,false);
  Need(h.Sent.Count==sent&&h.State.Pending?.Request.Operation=="BeginAccept","first_page_wait_pointer_cannot_duplicate_begin");
  Layout(h,"first_page_wait");
  Record(new{kind="pending_begin",text=h.Body.Text,localRemaining=h.State.LocalRemainingMilliseconds,retainedSnapshot=h.State.Display?.Status=="Snapshot"});
  h.Deliver("Page",0);await Frames();}
 async Task ThroughPages(Harness h,bool requireLayout)
 {
  await Begin(h);
  for(int i=0;i<4;i++)
  {
   string plain=SourcePrefabView.PlainSourceText(source.Pages[i].Text,"NpcName","PlayerName");
   Need(h.Body.Text.Contains(plain)&&h.Body.Text.Contains($"来源对白 {i+1}/4")&&!h.Body.Text.Contains("[00fc00]"),"actual_page_text:"+i);
   Need(h.Body.Text.Contains("本地阅读剩余上界")&&h.Body.Text.Contains("第4页确认后还需单独确认接取"),"reading_disclaimer:"+i);
   Need(h.Confirm.Text=="确认本页"&&!h.Confirm.Disabled,"page_button:"+i);if(requireLayout)Layout(h,"page_"+i);
   await Click(h.Confirm);Need(h.Last.Operation=="Acknowledge"&&h.Last.PageIndex==i&&h.Confirm.Disabled,"real_page_button_sent_once:"+i);
   int sent=h.Sent.Count;await Click(h.Confirm,false);Need(h.Sent.Count==sent,"pending_button_no_duplicate:"+i);
   Need(h.Body.Text.Contains("核验请求在途；关闭不取消"),"pending_nonmutation_message");
   if(i<3)h.Deliver("Page",i+1);else h.Deliver("Capability");await Frames();
  }
 }
 async Task ReadingAndConfirmation(int width)
 {
  var h=new Harness(this);await ThroughPages(h,true);Layout(h,"confirmation");
  Need(h.Sent.Count==6&&h.State.Pending is null&&h.Confirm.Text=="确认接取"&&h.Body.Text.Contains("本地确认剩余上界约10秒"),"four_ACKs_are_not_accept");
  h.Now+=9001;h.View.Refresh();await Frames();Need(h.Body.Text.Contains("本地确认剩余上界约1秒")&&!h.Confirm.Disabled,"confirmation_ceil_999ms");
  await Click(h.Confirm);Need(h.Last.Operation=="ExecuteAccept"&&h.State.Pending is{Mutation:true},"explicit_accept_only_from_button");
  await Click(h.Dismiss);Need(!h.View.Visible&&h.State.Pending is{Mutation:true}&&h.Closes==1,"close_preserves_sent_mutation");
  h.Deliver("Committed",phase:"Active");Need(!h.View.Visible&&!h.State.IsOpen&&h.RefreshRequests==1,"late_commit_refresh_only_no_reopen");
  await h.Remove();Done("reading_four_pages_explicit_confirmation_close_"+width);
 }
 async Task NonMutationClose(int width)
 {
  var h=new Harness(this);await Begin(h);await Click(h.Confirm);Need(h.State.Pending is{Mutation:false},"pending_ACK");
  await Click(h.Dismiss);Need(!h.State.Open(source.PublisherEntity,true)&&h.State.Pending is not null,"reopen_blocked_by_old_ACK");
  h.Deliver("Page",1);Need(!h.View.Visible&&h.State.Pending is null,"dismissed_page_no_reopen");
  h.Open();await Frames();Need(h.State.LocalRemainingMilliseconds==0&&h.Confirm.Text=="阅读接取对白","reopen_does_not_restore_old_reading");
  await Click(h.Confirm);Need(h.State.LocalRemainingMilliseconds==120000,"new_explicit_begin_only_new_window");
  h.State.SendFailed(h.Last);h.View.Refresh();Need(!h.View.Visible&&h.State.OutcomeUnknown,"failed_begin_not_auto_retry");
  await h.Remove();
  // Initial Begin retains Snapshot, but closing it cannot erase its sent mutation.
  h=new Harness(this);h.Open();await Frames();
  Need(h.Body.Text.Contains("到访原landmark8")&&!h.Body.Text.Contains("等待来源对白"),"initial_snapshot_keeps_instructions");
  await Click(h.Confirm);await Click(h.Dismiss);
  Need(!h.State.Open(source.PublisherEntity,true)&&h.State.Pending is{Mutation:true},"first_page_close_keeps_pending_begin");
  h.Deliver("Page",0);Need(!h.View.Visible&&h.State.Display is null,"late_first_page_does_not_reopen");
  h.Open();await Frames();Need(h.State.LocalRemainingMilliseconds==0&&!h.Body.Text.Contains("等待来源对白"),"reinspect_has_no_stale_wait_or_page");
  await Click(h.Confirm);Need(h.State.LocalRemainingMilliseconds==120000&&h.Body.Text.Contains("等待来源对白"),"new_explicit_begin_restarts_fresh_wait");
  h.Now+=10000;h.State.Expire();h.View.Refresh();
  Need(h.State.OutcomeUnknown&&!h.View.Visible&&h.State.LocalRemainingMilliseconds==0,"first_page_transport_timeout_at10s");
  h.Deliver("Page",0);Need(h.State.OutcomeUnknown&&!h.View.Visible&&h.State.Display is null,"late_first_page_cannot_clear_unknown");
  await h.Remove();
  // Submit is a separate 10-second confirmation path, never a source-page read.
  h=new Harness(this);h.Open(false);await Frames();
  Need(h.Confirm.Text=="核验提交"&&!h.Body.Text.Contains("等待来源对白"),"submit_snapshot_unchanged");
  await Click(h.Confirm);Need(h.Last.Operation=="BeginSubmit"&&!h.State.IsReading&&h.State.LocalRemainingMilliseconds==10000&&
   !h.Body.Text.Contains("等待来源对白")&&h.Body.Text.Contains("到访原landmark8")&&h.Confirm.Disabled,"pending_submit_not_reading_wait");
  await Click(h.Dismiss);h.Deliver("Capability",phase:"Ready");Need(!h.View.Visible,"late_submit_capability_no_reopen");
  await h.Remove();Done("pending_close_reopen_send_failure_"+width);
 }
 async Task FocusUnknown(int width)
 {
  var h=new Harness(this);await ThroughPages(h,false);await Click(h.Confirm);var sent=h.Last;
  // Native notification dispatch is real; the focus event is injected, not an OS window focus test.
  h.View.Notification(checked((int)NotificationApplicationFocusOut));await Frames();
  Need(!h.View.Visible&&h.Closes==1&&ReferenceEquals(h.State.Pending?.Request,sent),"focus_notification_closes_keeps_flight");
  h.Now+=10000;h.State.Expire();h.View.Refresh();Need(h.State.OutcomeUnknown&&!h.State.Open(source.PublisherEntity,true),"focus_then_timeout_unknown_lock");
  h.Deliver("Committed",phase:"Active");Need(h.State.OutcomeUnknown&&!h.View.Visible&&h.RefreshRequests==1,"late_commit_does_not_clear_unknown");
  await h.Remove();Done("native_focus_notification_unknown_"+width);
 }
 async Task ClockBoundary(int width)
 {
  var h=new Harness(this);await Begin(h);
  for(int i=1;i<=3;i++){await Click(h.Confirm);h.Deliver("Page",i);await Frames();}
  h.Now=h.BeginAt+119900;h.View.Refresh();await Frames();Need(h.Body.Text.Contains("本地阅读剩余上界约1秒"),"reading_ceil_100ms");
  await Click(h.Confirm);h.Now=h.BeginAt+120000;h.Deliver("Capability");await Frames();
  Need(!h.View.Visible&&h.State.Request("ExecuteAccept") is null,"cap_arrives_at120s_no_execute");await h.Remove();
  h=new Harness(this);await ThroughPages(h,false);h.Now+=10000;h.View.Refresh();await Frames();
  Need(h.Body.Text.Contains("本地确认剩余上界约0秒")&&h.Confirm.Disabled,"view_disables_exact_deadline_before_tick");
  int sent=h.Sent.Count;await Click(h.Confirm,false);Need(h.Sent.Count==sent,"zero_remaining_disabled_pointer_no_request");
  h.State.Expire();h.View.Refresh();Need(!h.View.Visible,"expiry_tick_hides_modal");await h.Remove();
  Done("actual_view_clock_boundaries_"+width);
 }
}
