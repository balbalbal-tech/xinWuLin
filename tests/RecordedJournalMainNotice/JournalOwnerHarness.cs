using Godot;
using System.Reflection.Metadata;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

public partial class JournalOwnerHarness:Node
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
 public override void _Ready()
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
   GD.Print($"PASS TOTAL {checks}: actual Refresh/Close source + state/View; synthetic owner host, not full Main/network");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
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
  public int CancelCalls;public readonly List<NewRecordedQuestLogRequest> Requests=[];
  public NewRecordedQuestJournalClientState State=>recordedQuestLog;public NewRecordedQuestJournalView View=>recordedQuestLogView!;public string Notice=>status.Text;
  void CancelRecordedTaskNavigation()=>CancelCalls++;
  public void FixtureSetup(TimeProvider clock){recordedQuestLog=new(clock);Context=new(new object(),3,4,new("fixture-character",7,1,9,100,2));AddChild(status);recordedQuestLogView=new();AddChild(recordedQuestLogView);}
  public NewRecordedQuestLogRequest FixtureOpenRead()
  {
   recordedQuestLog.Activate(Context,NewRecordedQuestLogProtocol.Mode,new string('b',64),Enumerable.Range(1204,6).Select(i=>new NewRecordedQuestJournalDefinition((uint)i,"任务 "+i,new string('a',64))));
   recordedQuestLogView!.Open(()=>recordedQuestLog.IsOpen&&recordedQuestLog.Observe(Context),recordedQuestLog.Title,()=>{throw new Exception("unexpected automatic refresh callback");},()=>CloseRecordedQuestJournal());
   var request=recordedQuestLog.Read(Context)!;Requests.Add(request);RefreshRecordedQuestJournal();return request;
  }
  public void FixtureRefresh()=>RefreshRecordedQuestJournal();public void FixtureClose(bool cancel)=>CloseRecordedQuestJournal(cancel);
  public bool FixtureReceive(NewRecordedQuestLogReply reply)=>recordedQuestLog.Receive(new(Context.Transport,Context.LocalGeneration,Context.ReceiveGeneration),Context,true,NewRecordedQuestLogProtocol.EncodeReply(reply));
 }
}
