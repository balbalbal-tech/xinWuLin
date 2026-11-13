using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static int groups;
 static void Need(bool b,string why){if(!b)throw new Exception(why);}
 static void Group(string name,Action run){run();groups++;Console.WriteLine("CHECK "+name);}
 static string H(char c)=>new(c,64);
 static NewRecordedQuestLogRow Row(uint id,string category)=>new(id,id is 1205 or 1208?"Kill":id is 1206 or 1209?"Guide":"Talk",category,category=="UnsupportedOrUnknown"?-1:category=="Accepted"?0:id is 1205 or 1208?3:1,id is 1205 or 1208?3:1,H('a'),category=="Completed","synthetic recorded fact");
 static InputEventKey Clear(bool echo=false)=>new(){Pressed=true,CtrlPressed=true,Keycode=Key.Backspace,Echo=echo};
 static void Main()
 {
  Group("before_no_shortcut_candidate_clears_both_filters",()=>{
   foreach(int clicks in new[]{1,2})
   {
    var b=new Fixture(true);b.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));for(int i=0;i<clicks;i++)b.Filter.EmitPressed();
    b.Filter.GrabFocus();string text=b.Filter.Text;int h=b.Handled;b.Key(Clear());Need(b.Filter.Text==text&&b.Handled==h,"before rejects modified shortcut");b.Close();
    var f=new Fixture();var snapshot=f.Confirm(Row(1204,"Accepted"),Row(1205,"AwaitingSubmit"));for(int i=0;i<clicks;i++)f.Filter.EmitPressed();
    f.Filter.GrabFocus();h=f.Handled;f.Key(Clear());Need(f.Filter.Text=="全部记录"&&f.Ids.SequenceEqual(new uint[]{1205,1204})&&f.Handled==h+1,"candidate one chord returns all");
    Need(ReferenceEquals(snapshot,f.State.Display(f.Context))&&f.NoActions,"same confirmed data, no side effects");f.Close();
   }
  });
  Group("empty_match_restore_overview_and_selection_contract",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"),Row(1206,"Completed"));f.Filter.EmitPressed();f.Filter.EmitPressed();
   Need(f.Ids.Length==0&&f.Detail.Contains("上次确认 2 条，当前列表 0 条。"),"filtered empty");
   f.Filter.GrabFocus();f.Key(Clear());Need(f.Ids.SequenceEqual(new uint[]{1204,1206})&&f.Name=="task1204"&&f.Detail.Contains("上次确认 2 条，当前列表 2 条。"),"all restore existing fallback");
   f.Button("SourceQuestJournalRow1206").EmitPressed();f.Filter.EmitPressed();Need(f.Name=="task1204","existing excluded-selection fallback");
   f.Filter.GrabFocus();f.Key(Clear());Need(f.Name=="task1204"&&f.NoActions,"do not resurrect excluded selection");f.Close();
  });
  Group("repeat_echo_release_and_modifier_fences",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"));f.Filter.GrabFocus();var row=f.Button("SourceQuestJournalRow1204");int h=f.Handled;
   f.Key(Clear());f.Key(Clear());Need(f.Handled==h+2&&ReferenceEquals(row,f.Button("SourceQuestJournalRow1204")),"all-mode handled idempotently without rebuilding");
   f.Filter.EmitPressed();h=f.Handled;
   var variants=new[]{Clear(true),new InputEventKey{Pressed=false,CtrlPressed=true,Keycode=Key.Backspace},new InputEventKey{Pressed=true,Keycode=Key.Backspace},
    new InputEventKey{Pressed=true,CtrlPressed=true,ShiftPressed=true,Keycode=Key.Backspace},
    new InputEventKey{Pressed=true,CtrlPressed=true,AltPressed=true,Keycode=Key.Backspace},
    new InputEventKey{Pressed=true,CtrlPressed=true,MetaPressed=true,Keycode=Key.Backspace}};
   foreach(var key in variants){f.Key(key);Need(f.Filter.Text=="未完成记录"&&f.Handled==h,"invalid chord not consumed");}
   Need(f.NoActions,"no refresh/navigation/dismiss");f.Close();
  });
  Group("pending_owner_close_reopen_and_old_callbacks",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"));f.Filter.EmitPressed();f.Filter.GrabFocus();int h=f.Handled;
   f.BeginRead();f.Key(Clear());Need(f.Filter.Text=="未完成记录"&&f.Handled==h&&f.State.Pending,"pending not modified");
   f.State.Failed(f.State.PendingRequestId!.Value);f.Present();f.Key(Clear());Need(f.Handled==h&&f.Filter.Disabled,"unavailable no confirmed rows");
   f.Confirm(Row(1204,"Accepted"));var old=f.Filter;f.Context=f.Context with{ReceiveGeneration=2};f.Key(Clear());Need(f.Handled==h&&!f.State.HasContext,"old owner not consumed");f.Present();
   f.Open();f.Confirm(Row(1204,"Accepted"));f.Filter.EmitPressed();f.Filter.GrabFocus();old.EmitPressed();Need(f.Filter.Text=="未完成记录","old callback no new owner mutation");
   f.Key(Clear());Need(f.Filter.Text=="全部记录","current owner clear");
   var closed=f.Filter;f.Close();h=f.Handled;f.Key(Clear());Need(f.Handled==h,"closed no consumption");f.Open();f.Confirm();closed.EmitPressed();Need(f.Filter.Text=="全部记录"&&f.Ids.Length==0&&f.NoActions,"reopen default and stale callback");f.Close();
  });
  Group("focus_foreign_hidden_and_queued_controls_not_consumed",()=>{
   var f=new Fixture();f.Confirm(Row(1204,"Accepted"));f.Filter.EmitPressed();int h=f.Handled;
   var foreign=new Button{Name="OtherPanel"};foreign.GrabFocus();f.Key(Clear());Need(f.Filter.Text=="未完成记录"&&f.Handled==h,"foreign focus preserved");
   f.Filter.GrabFocus();f.View.Hide();f.Key(Clear());Need(f.Handled==h,"hidden journal");f.View.Show();
   f.Filter.Hide();f.Key(Clear());Need(f.Handled==h,"hidden filter");f.Filter.Show();
   f.Filter.QueueFree();f.Key(Clear());Need(f.Handled==h&&f.NoActions,"queued filter");f.Close();
   var g=new Fixture();g.Confirm(Row(1204,"Accepted"));g.Filter.EmitPressed();var queued=g.Button("SourceQuestJournalRow1204");queued.GrabFocus();queued.QueueFree();h=g.Handled;g.Key(Clear());Need(g.Handled==h&&g.Filter.Text=="未完成记录","queued focused child");g.Close();
  });
  Group("existing_page_navigation_and_tooltip_preserved",()=>{
   foreach(bool baseline in new[]{true,false})
   {
    var f=new Fixture(baseline);f.Confirm(Row(1204,"Accepted"));f.Filter.GrabFocus();int h=f.Handled;
    f.Key(new(){Pressed=true,Keycode=Key.End});Need(f.Scroll.Offset==f.Scroll.Maximum&&f.Handled==h+1,"End");
    f.Key(new(){Pressed=true,Keycode=Key.Home});Need(f.Scroll.Offset==0&&f.Handled==h+2,"Home");
    f.Key(new(){Pressed=true,Echo=true,Keycode=Key.Pagedown});Need(f.Scroll.Offset==32&&f.Handled==h+3,"existing repeat paging");
    f.Key(new(){Pressed=true,CtrlPressed=true,Keycode=Key.Pagedown});Need(f.Scroll.Offset==32&&f.Handled==h+3,"modified paging still rejected");
    Need(f.NoActions,"scroll never acts");if(!baseline)Need(f.Filter.TooltipText.Contains("Ctrl+Backspace")&&f.Filter.TooltipText.Contains("不刷新服务器"),"shortcut explained as local");f.Close();
   }
  });
  Console.WriteLine("PASS 6 controlled journal filter-reset groups; whole before/candidate View with managed facade; no native/Main/network");
 }
 sealed class Fixture
 {
  readonly NewRecordedQuestJournalView? candidate;readonly Before.NewRecordedQuestJournalView? baseline;
  internal Control View=>candidate is null?baseline!:candidate;
  internal readonly NewRecordedQuestJournalClientState State=new();
  internal NewRecordedQuestJournalContext Context=new(new object(),1,1,new("synthetic-character",1,1,1,1,1));
  internal int Reads,Navigations,Dismissals;long revision;NewRecordedQuestLogRequest? pending;
  internal Fixture(bool before=false){if(before)baseline=new();else candidate=new();View._Ready();Open();}
  internal int Handled=>View.GetViewport().Handled;
  internal bool NoActions=>Reads==0&&Navigations==0&&Dismissals==0;
  internal SourcePrefabView Panel=>View.GetChildren().OfType<SourcePrefabView>().Single();
  internal Button Button(string name)=>SourcePrefabView.Descendants(View).OfType<Button>().Single(x=>x.Name==name);
  internal Button Filter=>Button("SourceQuestJournalFilter");
  internal SourceScrollRegion Scroll=>SourcePrefabView.Descendants(View).OfType<SourceScrollRegion>().Single(x=>x.Name=="SourceQuestJournalDetailScroll");
  internal uint[] Ids=>SourcePrefabView.Descendants(View).OfType<Button>().Where(x=>x.Name.StartsWith("SourceQuestJournalRow")).Select(x=>uint.Parse(x.Name["SourceQuestJournalRow".Length..])).ToArray();
  internal string Name=>Panel.TextAt("$questName");internal string Detail=>Panel.TextAt("$questDesc");
  internal void Key(InputEventKey key)=>View._UnhandledKeyInput(key);
  internal void Open(){
   State.Activate(Context,NewRecordedQuestLogProtocol.Mode,H('d'),Enumerable.Range(1204,6).Select(id=>new NewRecordedQuestJournalDefinition((uint)id,"task"+id,H('a'))));
   long own=State.ViewGeneration;Func<bool> current=()=>State.IsOpen&&State.ViewGeneration==own&&State.Observe(Context);
   if(candidate is not null)candidate.Open(current,State.Title,()=>Reads++,()=>{Dismissals++;Close();},(_,_)=>false,(_,_)=>Navigations++);
   else baseline!.Open(current,State.Title,()=>Reads++,()=>{Dismissals++;Close();},(_,_)=>false,(_,_)=>Navigations++);
  }
  internal void Close(){State.Close();if(candidate is not null)candidate.Retire();else baseline!.Retire();}
  internal void Present(){if(candidate is not null)candidate.Present(State.Status,State.Display(Context),!State.Pending);else baseline!.Present(State.Status,State.Display(Context),!State.Pending);}
  internal void BeginRead(){pending=State.Read(Context)??throw new Exception("read");Present();}
  internal NewRecordedQuestLogReply Confirm(params NewRecordedQuestLogRow[] rows){
   BeginRead();var q=pending!;revision++;
   var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,q.RequestId,q.ViewGeneration,true,"observed-recorded-quests",new(Context.Owner,revision,revision.ToString("x64"),H('d')),rows.OrderBy(x=>x.QuestId).ToArray());
   Need(State.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,NewRecordedQuestLogProtocol.EncodeReply(reply)),"synthetic confirmed reply");
   Present();pending=null;return State.Display(Context)!;
  }
 }
}
