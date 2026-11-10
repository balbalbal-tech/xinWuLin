using Godot;
using System.Reflection.Metadata;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

public partial class JournalProgressHarness:Node
{
 int checks;
 void Check(bool value,string label){if(!value)throw new Exception(label);GD.Print($"PASS {++checks}: {label}");}
 sealed class Clock:TimeProvider {public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 void Identity()
 {
  var assembly=GetType().Assembly;
  foreach(var t in new[]{typeof(NewConfiguredWorldMain),typeof(NewRecordedQuestJournalClientState),typeof(NewRecordedQuestJournalView),typeof(NewRecordedQuestJournalPresentation),typeof(NewRecordedQuestJournalSelection)})Check(t.Assembly==assembly,"actual source type in fixture: "+t.Name);
  using var m=System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(System.Environment.GetEnvironmentVariable("JOURNAL_MANIFEST")!));
  foreach(var loaded in new[]{assembly,typeof(NewRecordedQuestLogReply).Assembly})
  {
   var entry=m.RootElement.GetProperty("runtime_assemblies").GetProperty(loaded.GetName().Name!);string file=entry.GetProperty("file").GetString()!;
   using var pe=new System.Reflection.PortableExecutable.PEReader(System.IO.File.OpenRead(file));var md=pe.GetMetadataReader();
   Check(loaded.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid)&&loaded.FullName==System.Reflection.AssemblyName.GetAssemblyName(file).FullName,"loaded PE identity "+loaded.GetName().Name);
   if(entry.TryGetProperty("sha256",out var hash))Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.IO.File.ReadAllBytes(file))).ToLowerInvariant()==hash.GetString(),"fixed dependency SHA");
   using var provider=MetadataReaderProvider.FromPortablePdbStream(System.IO.File.OpenRead(System.IO.Path.ChangeExtension(file,".pdb")));var pdb=provider.GetMetadataReader();var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);var id=pdb.DebugMetadataHeader!.Id;
   Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&cvEntry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"complete PDB identity "+loaded.GetName().Name);
   var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.PdbChecksum));var bytes=System.IO.File.ReadAllBytes(System.IO.Path.ChangeExtension(file,".pdb"));bytes.AsSpan(pdb.DebugMetadataHeader.IdStartOffset,20).Clear();Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(System.Security.Cryptography.SHA256.HashData(bytes)),"normalized PDB checksum "+loaded.GetName().Name);
   if(loaded==assembly)foreach(var source in m.RootElement.GetProperty("sources").EnumerateObject()){var doc=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==source.Name);Check(Convert.ToHexString(pdb.GetBlobBytes(doc.Hash)).ToLowerInvariant()==source.Value.GetString(),"actual compiled source "+System.IO.Path.GetFileName(source.Name));}
  }
 }
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.Size=new(1280,720);Identity();var clock=new Clock();var host=new NewConfiguredWorldMain();AddChild(host);host.FixtureSetup(clock);
   var first=host.FixtureOpenRead();Check(host.State.IsOpen&&host.State.Pending&&host.View.IsOpen&&host.Requests.Count==1,"fixture admitted readonly flight reaches actual Refresh and native view");
   clock.Now=9999;host.FixtureRefresh();Check(host.State.IsOpen&&host.State.Pending&&host.View.IsOpen&&host.CancelCalls==0,"real Refresh before deadline preserves existing loading policy");
   clock.Now=10000;host.FixtureRefresh();Check(!host.State.IsOpen&&!host.State.Pending&&!host.View.IsOpen,"actual Refresh timeout invokes real Close and retires view/state");
   Check(host.Notice.Contains("读取超时")&&!host.Notice.Contains("读取未确认"),"real Main notice distinguishes timeout");
   Check(host.Notice.Contains("不代表没有任务")&&host.Notice.Contains("已关闭本页")&&host.Notice.Contains("显式重开")&&host.Notice.EndsWith("read_timeout"),"timeout notice preserves close/reopen and uncertainty with original code");
   Check(host.CancelCalls==1&&host.Requests.Count==1,"actual Close cancels navigation once and timeout does not request");
   var timeoutNotice=host.Notice;host.FixtureRefresh();Check(host.Notice==timeoutNotice&&host.CancelCalls==1&&host.Requests.Count==1,"repeated closed Refresh neither retries nor clears status");
   var second=host.FixtureOpenRead();Check(second.RequestId>first.RequestId&&host.State.Pending&&host.View.IsOpen&&host.Requests.Count==2,"explicit fixture reopen creates new flight, not Refresh auto-retry");
   host.State.Failed(first.RequestId);host.FixtureRefresh();Check(host.State.Pending&&host.View.IsOpen&&host.CancelCalls==1,"late failure cannot close new request");
   host.State.Failed(second.RequestId);host.FixtureRefresh();Check(!host.State.IsOpen&&!host.View.IsOpen&&host.CancelCalls==2,"actual Refresh failed flight closes using unchanged real method");
   Check(host.Notice.Contains("读取未确认")&&!host.Notice.Contains("读取超时")&&host.Notice.Contains("不代表没有任务")&&host.Notice.EndsWith("read_not_confirmed"),"send failure gets neutral unconfirmed visible notice");
   Check(host.Requests.Count==2,"failure notice sends no automatic request");
   var third=host.FixtureOpenRead();var negative=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,third.RequestId,third.ViewGeneration,false,"source_busy",null,[]);
   Check(host.FixtureReceive(negative),"real codec and state admit negative response");host.FixtureRefresh();
   Check(!host.State.IsOpen&&!host.View.IsOpen&&host.Notice.Contains("读取未确认")&&host.Notice.EndsWith("source_busy")&&host.CancelCalls==3&&host.Requests.Count==3,"negative observation closes without inferred empty or retry");
   var fourth=host.FixtureOpenRead();var positive=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,fourth.RequestId,fourth.ViewGeneration,true,"observed-recorded-quests",new(host.Context.Owner,8,new string('c',64),new string('b',64)),[]);
   Check(host.FixtureReceive(positive),"real codec and state admit confirmed empty snapshot");host.FixtureRefresh();
   Check(host.State.Status=="Confirmed"&&host.State.IsOpen&&host.View.IsOpen&&host.CancelCalls==3&&host.Requests.Count==4,"actual Main Confirmed falls through to real View.Present without close");
   Check(Nodes(host.View).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text.Contains("当前没有已记录任务")),"only confirmed empty reaches actual journal empty display");
   host.FixtureClose(false);Check(!host.State.IsOpen&&!host.View.IsOpen&&host.CancelCalls==3,"moved real Close(false) retains navigation cancellation option");
   host.FixtureOpenRead();host.Context=host.Context with{ReceiveGeneration=5};host.FixtureRefresh();
   Check(!host.State.IsOpen&&!host.View.IsOpen&&host.Requests.Count==5&&host.CancelCalls==3,"owner retirement still takes existing early retire path without fabricated notice/retry");
   RemoveChild(host);host.QueueFree();await Frames();await FilterCases();await ProgressCases();
   GD.Print($"PASS TOTAL {checks}: actual owner/filter regression plus recorded list progress override; synthetic owner, no Main/network acceptance");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button button)
 {
  var point=button.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();
  GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
 }
 async Task Key(Key key){GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventKey{Keycode=key,PhysicalKeycode=key,Pressed=false},true);await Frames();}
 async Task FilterCases()
 {
  var host=new NewConfiguredWorldMain();AddChild(host);host.FixtureSetup(new Clock());
  Button B(string name)=>Nodes(host.View).OfType<Button>().Single(b=>b.Name==name);
  string Text()=>string.Join("\n",Nodes(host.View).OfType<Label>().Where(l=>l.IsVisibleInTree()).Select(l=>l.Text));
  uint[] Ids()=>Nodes(host.View).OfType<Button>().Where(b=>b.Name.ToString().StartsWith("SourceQuestJournalRow")).Select(b=>uint.Parse(b.Name.ToString()[21..])).Order().ToArray();
  NewRecordedQuestLogRow Row(uint id,string category)=>new(id,id is 1205 or 1208?"Kill":id is 1206 or 1209?"Guide":"Talk",category,category=="UnsupportedOrUnknown"?-1:category is "Completed" or "AwaitingSubmit"?(id is 1205 or 1208?3:1):0,id is 1205 or 1208?3:1,new string('a',64),category=="Completed","fixture");
  void Confirm(NewRecordedQuestLogRequest request,long revision,char hash,params NewRecordedQuestLogRow[] rows)
  {Check(host.FixtureReceive(new(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(host.Context.Owner,revision,new string(hash,64),new string('b',64)),rows)),"real codec/state admits filter snapshot "+revision);host.FixtureRefresh();}
  var request=host.FixtureOpenRead();await Frames();var filter=B("SourceQuestJournalFilter");
  Check(filter.Disabled&&filter.Text=="全部记录","pending first read disables local filter and starts all");filter.EmitSignal(Button.SignalName.Pressed);Check(filter.Text=="全部记录"&&host.Requests.Count==1,"disabled pending filter callback has no effect or request");
  Confirm(request,9,'d',Row(1204,"Accepted"),Row(1205,"Completed"),Row(1206,"AwaitingSubmit"),Row(1207,"UnsupportedOrUnknown"));await Frames();
  Check(Ids().SequenceEqual(new uint[]{1204,1205,1206,1207})&&!filter.Disabled,"default all contains every confirmed category");
  Check(filter.GetGlobalRect().Size.X>0&&filter.GetGlobalRect().Size.Y>0&&GetViewport().GetVisibleRect().Encloses(filter.GetGlobalRect()),"filter has real visible viewport geometry");
  var staleCompleted=B("SourceQuestJournalRow1205");var staleRowCallback=staleCompleted.GetSignalConnectionList(Button.SignalName.Pressed).Last()["callable"].AsCallable();staleCompleted.EmitSignal(Button.SignalName.Pressed);Check(Text().Contains("任务 1205 ·"),"completed row can be explicitly selected before filtering");
  await Click(filter);Check(filter.Text=="未完成记录"&&Ids().SequenceEqual(new uint[]{1204,1206,1207}),"physical filter hides only confirmed Completed, retains unknown and pending-submit");
  Check(!Text().Contains("任务 1205 ·")&&Text().Contains("任务 1206 ·"),"hidden selected record falls back to current sorted visible selection");
  staleRowCallback.Call();Check(!Text().Contains("任务 1205 ·")&&host.Requests.Count==1,"retired old row callback cannot select hidden task or issue request");
  Check(host.State.Status=="Confirmed"&&host.State.Display(host.Context)!.Rows.Length==4&&host.CancelCalls==0,"local filter does not mutate owner snapshot or trigger cancellation");
  filter.GrabFocus();await Key(Godot.Key.Enter);Check(filter.Text=="全部记录"&&Ids().Length==4&&host.Requests.Count==1,"keyboard confirmation uses same local filter without network");
  await Click(filter);request=host.FixtureStartRead();await Frames();Check(filter.Disabled&&Ids().Length==0,"pending refresh clears stale rows and disables existing filter");
  filter.EmitSignal(Button.SignalName.Pressed);Check(filter.Text=="未完成记录"&&host.Requests.Count==2,"pending callback cannot change saved filter or duplicate read");
  Confirm(request,10,'e',Row(1204,"Completed"),Row(1205,"Completed"));await Frames();
  Check(Ids().Length==0&&Text().Contains("当前筛选无匹配记录")&&!Text().Contains("当前没有已记录任务"),"all-completed filtered result is not falsely reported as empty server records");
  Check(B("SourceQuestJournalNavigate").Disabled&&host.Requests.Count==2,"filtered empty cannot navigate or request");
  await Click(filter);Check(Ids().Length==2&&filter.Text=="全部记录","physical switch restores completed records from same confirmed snapshot");
  await Click(filter);var retiredFilterCallback=filter.GetSignalConnectionList(Button.SignalName.Pressed).Last()["callable"].AsCallable();host.FixtureClose(true);request=host.FixtureOpenRead();await Frames();filter=B("SourceQuestJournalFilter");
  Check(filter.Text=="全部记录"&&filter.Disabled,"close/reopen resets local reading filter");
  retiredFilterCallback.Call();Check(filter.Text=="全部记录"&&host.Requests.Count==3,"retired old filter cannot affect reopened owner");
  Confirm(request,11,'f',Row(1204,"Completed"));await Frames();Check(Ids().SequenceEqual(new uint[]{1204}),"reopened all mode displays verified completion normally");
  host.Context=host.Context with{ReceiveGeneration=9};filter.EmitSignal(Button.SignalName.Pressed);Check(host.Requests.Count==3,"expired owner filter callback cannot issue request");host.FixtureRefresh();Check(!host.State.IsOpen&&!host.View.IsOpen,"real owner retirement still closes filtered view");
 }
 async Task ProgressCases()
 {
  // Retire prior hosts so no unrelated native control can obscure this input fixture.
  foreach(var old in GetChildren().OfType<NewConfiguredWorldMain>().ToArray()){RemoveChild(old);old.QueueFree();}await Frames();
  var host=new NewConfiguredWorldMain{LongTitles=true};AddChild(host);host.FixtureSetup(new Clock());var request=host.FixtureOpenRead();
  NewRecordedQuestLogRow Row(uint id,string primitive,string category,int progress,int target)=>new(id,primitive,category,progress,target,new string('a',64),category=="Completed","fixture");
  NewRecordedQuestLogRow[] rows=[Row(1204,"Talk","Accepted",0,1),Row(1205,"Kill","Accepted",2,3),Row(1206,"Guide","AwaitingSubmit",1,1),Row(1207,"Talk","UnsupportedOrUnknown",-1,1),Row(1208,"Kill","Completed",3,3),Row(1209,"Guide","Accepted",0,1)];
  Check(host.FixtureReceive(new(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(host.Context.Owner,12,new string('a',64),new string('b',64)),rows)),"real protocol admits source-shaped progress matrix");host.FixtureRefresh();await Frames();
  Label Label(string prefix)=>Nodes(host.View).OfType<Label>().First(l=>l.IsVisibleInTree()&&l.Text.StartsWith(prefix));
  Check(Label("[已接取 0/1]").TooltipText.Contains("上次确认进度：0/1"),"accepted zero progress remains visible and explicitly last-confirmed");
  Check(Label("[已接取 2/3]").TooltipText.Contains("上次确认进度：2/3"),"partial kill progress appears directly in list");
  Check(Label("[待提交 1/1]").TooltipText.Contains("不表示当前可提交"),"recorded complete condition retains no-current-capability warning");
  var unknown=Label("[状态未知]");Check(unknown.TooltipText.Contains("上次确认进度：未知")&&!unknown.TooltipText.Contains("-1/1"),"unknown progress is not exposed as invented negative progress");
  var completed=Label("[已完成]");Check(completed.TooltipText.Contains("上次确认进度：3/3")&&!completed.Text.Contains("3/3"),"completed entry keeps short receipt category and factual tooltip");
  foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,540)})
  {
   GetTree().Root.Size=size;await Frames();
   foreach(var prefix in new[]{"[已接取 0/1]","[已接取 2/3]","[待提交 1/1]"})
   {var label=Label(prefix);float width=label.GetThemeFont("font").GetStringSize(prefix,HorizontalAlignment.Left,-1,label.GetThemeFontSize("font_size")).X;
    Check(width<=label.Size.X&&label.ClipText&&label.TextOverrunBehavior==TextServer.OverrunBehavior.TrimEllipsis,"native progress prefix fits before long-title ellipsis at "+size+" "+prefix);}
  }
  GetTree().Root.Size=new(1280,720);await Frames();var filter=Nodes(host.View).OfType<Button>().Single(b=>b.Name=="SourceQuestJournalFilter");await Click(filter);
  Check(Label("[已接取 2/3]").Text.Contains(new string('长',80))&&!Nodes(host.View).OfType<Label>().Any(l=>l.IsVisibleInTree()&&l.Text.StartsWith("[已完成]")),"local filter preserves exact progress/long-title source while hiding only completed");
  Check(host.Requests.Count==1&&host.CancelCalls==0&&host.State.Display(host.Context)!.Rows.SequenceEqual(rows),"list progress rendering/filtering neither mutates owner records nor sends requests");
 }
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
}
namespace Jianxia2.Client.Business
{
 // Only peripheral owner fields/admission/navigation counters are synthetic. Refresh and Close
 // are compiled from the unchanged production partial except its approved notice selection.
 public partial class NewConfiguredWorldMain:Node
 {
  NewRecordedQuestJournalClientState recordedQuestLog=null!;NewRecordedQuestJournalView? recordedQuestLogView;Label status=new();
  public NewRecordedQuestJournalContext Context=null!;
  NewRecordedQuestJournalContext? RecordedQuestJournalContext=>Context;
  public bool LongTitles;public int CancelCalls;public readonly List<NewRecordedQuestLogRequest> Requests=[];
  public NewRecordedQuestJournalClientState State=>recordedQuestLog;public NewRecordedQuestJournalView View=>recordedQuestLogView!;public string Notice=>status.Text;
  void CancelRecordedTaskNavigation()=>CancelCalls++;
  public void FixtureSetup(TimeProvider clock){recordedQuestLog=new(clock);Context=new(new object(),3,4,new("fixture-character",7,1,9,100,2));AddChild(status);recordedQuestLogView=new();AddChild(recordedQuestLogView);}
  public NewRecordedQuestLogRequest FixtureOpenRead()
  {
   recordedQuestLog.Activate(Context,NewRecordedQuestLogProtocol.Mode,new string('b',64),Enumerable.Range(1204,6).Select(i=>new NewRecordedQuestJournalDefinition((uint)i,LongTitles?new string('长',80):"任务 "+i,new string('a',64))));
   recordedQuestLogView!.Open(()=>recordedQuestLog.IsOpen&&recordedQuestLog.Observe(Context),recordedQuestLog.Title,()=>{throw new Exception("unexpected automatic refresh callback");},()=>CloseRecordedQuestJournal());
   var request=recordedQuestLog.Read(Context)!;Requests.Add(request);RefreshRecordedQuestJournal();return request;
  }
  public NewRecordedQuestLogRequest FixtureStartRead(){var request=recordedQuestLog.Read(Context)!;Requests.Add(request);RefreshRecordedQuestJournal();return request;}
  public void FixtureRefresh()=>RefreshRecordedQuestJournal();public void FixtureClose(bool cancel)=>CloseRecordedQuestJournal(cancel);
  public bool FixtureReceive(NewRecordedQuestLogReply reply)=>recordedQuestLog.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,NewRecordedQuestLogProtocol.EncodeReply(reply));
 }
}
