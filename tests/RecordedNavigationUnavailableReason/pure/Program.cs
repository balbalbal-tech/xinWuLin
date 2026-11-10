using System.Reflection.Metadata;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
public static class Program
{
 static int checks;
 static void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
 public static void Main()
 {
  using var doc=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Environment.GetEnvironmentVariable("NAV_REASON_MANIFEST")!));var manifest=doc.RootElement;
  var assembly=typeof(NewConfiguredWorldMain).Assembly;Check(typeof(NewRecordedQuestJournalClientState).Assembly==assembly,"actual state source identity");
  using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(assembly.Location));var md=pe.GetMetadataReader();Check(assembly.ManifestModule.ModuleVersionId==md.GetGuid(md.GetModuleDefinition().Mvid),"actual loaded MVID");
  using var pp=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(assembly.Location,".pdb")));var pdb=pp.GetMetadataReader();var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);var id=pdb.DebugMetadataHeader!.Id;
  Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cvEntry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4))&&cv.Age==1,"complete PDB identity");
  var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.PdbChecksum));var bytes=File.ReadAllBytes(Path.ChangeExtension(assembly.Location,".pdb"));bytes.AsSpan(pdb.DebugMetadataHeader.IdStartOffset,20).Clear();Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(System.Security.Cryptography.SHA256.HashData(bytes)),"normalized PDB checksum");
  foreach(var source in manifest.GetProperty("sources").EnumerateObject()){var d=pdb.Documents.Select(h=>pdb.GetDocument(h)).Single(d=>pdb.GetString(d.Name)==source.Name);Check(Convert.ToHexString(pdb.GetBlobBytes(d.Hash)).ToLowerInvariant()==source.Value.GetString(),"compiled document "+source.Name);}
  var shared=typeof(NewRecordedQuestLogReply).Assembly;var expectedShared=manifest.GetProperty("references").EnumerateObject().Single().Value.GetString();Check(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(shared.Location))).ToLowerInvariant()==expectedShared,"actual loaded Shared SHA");
  using(var sharedPe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(shared.Location)))
  using(var sharedProvider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(Path.ChangeExtension(shared.Location,".pdb"))))
  {var sharedMetadata=sharedPe.GetMetadataReader();var sharedPdb=sharedProvider.GetMetadataReader();var entry=sharedPe.ReadDebugDirectory().Single(e=>e.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);var sharedCv=sharedPe.ReadCodeViewDebugDirectoryData(entry);var sharedId=sharedPdb.DebugMetadataHeader!.Id;
   Check(shared.ManifestModule.ModuleVersionId==sharedMetadata.GetGuid(sharedMetadata.GetModuleDefinition().Mvid)&&sharedCv.Guid==new Guid(sharedId.AsSpan(0,16))&&sharedCv.Age==1&&entry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(sharedId.AsSpan(16,4)),"loaded Shared complete PE/PDB identity");}
  var cases=new HashSet<uint>{0,(1u<<21)-1};for(int i=0;i<21;i++){cases.Add(1u<<i);for(int j=i+1;j<21;j++)cases.Add((1u<<i)|(1u<<j));}uint seed=271828;for(int i=0;i<96;i++){seed=unchecked(seed*1664525+1013904223);cases.Add(seed&((1u<<21)-1));}
  foreach(uint mask in cases)
  {
   var h=new NewConfiguredWorldMain(mask);var reply=h.Reply;var row=h.Row;var status=h.State.Status;var pending=h.State.PendingRequestId;var generation=h.State.ViewGeneration;
   var original=h.Original(reply,row);string trace=string.Join("|",h.Trace);h.Trace.Clear();bool current=h.Current(reply,row);string actual=string.Join("|",h.Trace);h.Trace.Clear();string reason=h.Reason(reply,row);string reasonTrace=string.Join("|",h.Trace);
   Check(original==current&&trace==actual&&trace==reasonTrace&&current==(reason.Length==0),"boolean/order/reason equivalence mask="+mask+" original="+trace+" actual="+actual);
   Check(h.State.Status==status&&h.State.PendingRequestId==pending&&h.State.ViewGeneration==generation,"readiness must not mutate real owner state mask="+mask);
  }
  var expected=new Dictionary<int,string>{{0,"角色或连接"},{1,"任务记录"},{3,"任务记录"},{4,"任务操作结果未确认"},{5,"装备操作"},{8,"交互尚未结束"},{14,"移动请求"},{16,"来源目标"},{17,"来源目标"},{18,"来源目标"}};
  foreach(var pair in expected){var h=new NewConfiguredWorldMain(1u<<pair.Key);Check(h.Reason(h.Reply,h.Row).Contains(pair.Value),"specific existing gate reason bit="+pair.Key);}
  var changing=new NewConfiguredWorldMain(0);Check(changing.Current(changing.Reply,changing.Row),"initial allowed");changing.Mask|=1u<<4;Check(!changing.Current(changing.Reply,changing.Row)&&changing.Reason(changing.Reply,changing.Row).Contains("任务操作结果未确认"),"displayed allowed is not retained permission; click-time reevaluation changes");
  Console.WriteLine($"PASS TOTAL {checks}; {cases.Count} source-derived predicate cases, actual state plus synthetic outer Main fields/resolvers; no UI/Main/network acceptance");
 }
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
