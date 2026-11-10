using Godot;
using System.Reflection.Metadata;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class NavigationReasonHarness:Node
{
 int checks;
 void Check(bool value,string label){if(!value)throw new Exception(label);GD.Print($"PASS {++checks}: {label}");}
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
   GetTree().Root.Size=new(1280,720);Identity();var owner=new NewConfiguredWorldMain(0);var view=new NewRecordedQuestJournalView();AddChild(view);int reads=0,navigations=0;
   view.Open(owner.UiValid,owner.State.Title,()=>reads++,view.Retire,owner.Current,(_,_)=>navigations++,owner.Reason);
   void Present()=>view.Present(owner.State.Status,owner.Reply,!owner.State.Pending);
   string Text()=>string.Join("\n",Nodes(view).OfType<Label>().Where(l=>l.IsVisibleInTree()).Select(l=>l.Text));
   Button Button(string name)=>Nodes(view).OfType<Button>().Single(b=>b.Name==name);
   Present();await Frames();var destination=Button("SourceQuestJournalNavigate");
   Check(!destination.Disabled&&!Text().Contains("暂不能前往"),"actual allowed gate displays no fabricated refusal");
   await Click(destination);Check(navigations==1&&reads==0,"physical explicit click reaches existing guarded callback only once");
   owner.Mask=1u<<5;destination.EmitSignal(Godot.Button.SignalName.Pressed);Check(navigations==1&&reads==0,"already-rendered enabled callback rechecks changed real gate and rejects");
   var cases=new Dictionary<int,string>{{4,"任务操作结果未确认"},{5,"装备操作"},{6,"装备操作"},{7,"装备操作"},{8,"交互尚未结束"},{9,"交互尚未结束"},{10,"交互尚未结束"},{11,"交互尚未结束"},{12,"交互尚未结束"},{13,"交互尚未结束"},{14,"移动请求"},{15,"移动请求"},{16,"来源目标"},{17,"来源目标"},{18,"来源目标"}};
   foreach(var pair in cases)
   {
    owner.Mask=1u<<pair.Key;Present();await Frames();string expected=owner.Reason(owner.Reply,owner.Row);
    Check(destination.Disabled&&Text().Contains("暂不能前往："+expected)&&destination.TooltipText=="暂不能前往："+expected&&expected.Contains(pair.Value),"real owner refusal reaches native detail and tooltip for bit "+pair.Key);
    destination.EmitSignal(Godot.Button.SignalName.Pressed);Check(navigations==1&&reads==0,"disabled/stale callback cannot navigate or read for bit "+pair.Key);
   }
   owner.Mask=(1u<<4)|(1u<<5)|(1u<<14);Present();Check(Text().Contains("任务操作结果未确认")&&!destination.TooltipText.Contains("装备操作"),"first existing denial keeps original precedence");
   owner.Mask=0;Present();await Frames();Check(!destination.Disabled&&!Text().Contains("暂不能前往")&&destination.TooltipText.StartsWith("NEW："),"clearing gate removes old refusal and restores original help");
   await Click(destination);Check(navigations==2&&reads==0,"recovery still requires another physical explicit click");
   owner.Mask=1u<<14;Present();await Frames();
   foreach(var size in new[]{new Vector2I(1280,720),new Vector2I(960,540)})
   {
    GetTree().Root.Size=size;await Frames();
    var description=Nodes(view).OfType<Label>().Single(l=>l.Text.StartsWith("暂不能前往："));
    Check(description.IsVisibleInTree()&&description.Text.StartsWith("暂不能前往：当前移动请求尚未完成")&&destination.Disabled,"reason remains first detail line at "+size);
   }
   GetTree().Root.Size=new(1280,720);await Frames();var old=destination.GetSignalConnectionList(Godot.Button.SignalName.Pressed).Last()["callable"].AsCallable();owner.Mask=1u;Present();await Frames();Check(!view.IsOpen,"owner invalidation retires actual View rather than retaining reason as authority");old.Call();Check(navigations==2&&reads==0,"retired navigation callback sends no action");
   view.Open(()=>true,_=>"legacy fixture",()=>reads++,view.Retire,(_,_)=>false,(_,_)=>navigations++);view.Present("Confirmed",owner.Reply,true);await Frames();Check(!Text().Contains("暂不能前往")&&Button("SourceQuestJournalNavigate").Disabled,"existing callers without optional reason retain default no-explanation behavior");
   Check(reads==0&&navigations==2,"reason display never creates automatic read or navigation");
   GD.Print($"PASS TOTAL {checks}: actual gate/state + native reason override; synthetic peripheral owner, no full Main/network acceptance");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Button button){var p=button.GetGlobalRect().GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true},true);await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();}
 static IEnumerable<Node> Nodes(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var x in Nodes(c))yield return x;}
}
namespace Jianxia2.Client.Business
{
 public partial class NewConfiguredWorldMain
 {
  public uint Mask;public readonly List<string> Trace=[];public readonly NewRecordedQuestJournalClientState State=new();public NewRecordedQuestLogReply Reply;public NewRecordedQuestLogRow Row;
  readonly NewRecordedQuestJournalContext context=new(new object(),3,4,new("fixture-character",7,1,9,100,2));
  bool Flag(int bit)=>(Mask&(1u<<bit))!=0;
  bool Gate(string name,int bit){Trace.Add(name);return Flag(bit);}
  NewRecordedQuestJournalContext? RecordedQuestJournalContext {get{Trace.Add("owner");return Flag(0)?null:context;}}
  NewRecordedQuestJournalClientState recordedQuestLog {get{Trace.Add("journal");return State;}}
  bool DefaultGenericMutationUnknown=>Gate("task-unknown",4);
  sealed class Equipment(NewConfiguredWorldMain p){public bool OutcomeUnknown=>p.Gate("equipment-unknown",5);public bool MutationPending=>p.Gate("equipment-pending",6);public bool Faulted=>p.Gate("equipment-faulted",7);}
  Equipment trainingEquipment;
  bool GenericTalkOpen=>Gate("generic-open",8);
  sealed class Interaction(NewConfiguredWorldMain p,string name,int bit){public bool IsOpen=>p.Gate(name,bit);}
  Interaction questClient,quest1202,guide1203,manualLevel;
  sealed class Npc(NewConfiguredWorldMain p){public object? Pending=>p.Gate("npc-pending",13)?p:null;}
  Npc npcClient;
  long? commandRevision=>Gate("command",14)?1:null;
  object? queuedMove=>Gate("queued",15)?this:null;
  sealed class Binding(NewConfiguredWorldMain p){public string DeploymentIdentity {get{p.Trace.Add("deployment");return new string(p.Flag(18)?'f':'b',64);}}}
  Binding? defaultGuide1206Binding {get{Trace.Add("binding");return Flag(16)?null:new Binding(this);}}
  object? ResolveRecordedTaskNavigationTarget(NewRecordedQuestLogRow row,out string source){Trace.Add("source-npc");source="";return Flag(17)||Flag(19)||Flag(20)?null:this;}
  bool IsRecordedGuideLandmark(NewRecordedQuestLogRow row){Trace.Add("source-guide");return !Flag(17)&&Flag(19);}
  bool IsRecordedKillTarget(NewRecordedQuestLogRow row){Trace.Add("source-kill");return !Flag(17)&&Flag(20);}
  public NewConfiguredWorldMain(uint mask)
  {
   Mask=mask;trainingEquipment=new(this);questClient=new(this,"quest",9);quest1202=new(this,"quest1202",10);guide1203=new(this,"guide",11);manualLevel=new(this,"manual",12);npcClient=new(this);
   State.Activate(context,NewRecordedQuestLogProtocol.Mode,new string('b',64),Enumerable.Range(1204,6).Select(i=>new NewRecordedQuestJournalDefinition((uint)i,"task "+i,new string('a',64))));var request=State.Read(context)!;Row=new(1204,"Talk","Accepted",0,1,new string('a',64),false,"fixture");var reply=new NewRecordedQuestLogReply(1,NewRecordedQuestLogProtocol.Mode,request.RequestId,request.ViewGeneration,true,"observed-recorded-quests",new(context.Owner,1,new string('c',64),new string('b',64)),[Row]);
   if(!State.Receive(new(context.Transport,3,4),context,true,NewRecordedQuestLogProtocol.EncodeReply(reply)))throw new Exception("fixture state admission");Reply=State.Display(context)!;
   if(Flag(1))Reply=Reply with{};if(Flag(2))Row=Row with{QuestId=1207};if(Flag(3))_=State.Read(context);Trace.Clear();
  }
  public bool UiValid()=>RecordedQuestJournalContext is{} current&&State.IsOpen&&State.Observe(current);
  public bool Original(NewRecordedQuestLogReply r,NewRecordedQuestLogRow row)=>OriginalCanNavigateRecordedTask(r,row);
  public bool Current(NewRecordedQuestLogReply r,NewRecordedQuestLogRow row)=>CanNavigateRecordedTask(r,row);
  public string Reason(NewRecordedQuestLogReply r,NewRecordedQuestLogRow row)=>RecordedTaskNavigationUnavailableReason(r,row);
 bool OriginalCanNavigateRecordedTask(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner||!ReferenceEquals(recordedQuestLog.Display(owner),reply)||!reply.Rows.Contains(row)||recordedQuestLog.Pending||DefaultGenericMutationUnknown||trainingEquipment.OutcomeUnknown||trainingEquipment.MutationPending||trainingEquipment.Faulted||GenericTalkOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||manualLevel.IsOpen||npcClient.Pending is not null||commandRevision is not null||queuedMove is not null||defaultGuide1206Binding is null)return false;
  return (ResolveRecordedTaskNavigationTarget(row,out _) is not null||IsRecordedGuideLandmark(row)||IsRecordedKillTarget(row))&&reply.Scope?.DeploymentSha256==defaultGuide1206Binding.DeploymentIdentity;
 }

 }
}
