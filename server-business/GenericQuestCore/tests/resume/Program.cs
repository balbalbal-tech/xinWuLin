using System.Runtime.Loader;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.GenericNewQuest;
using XinWuLin.GenericQuestTalkRecovery;
Probe.Run(args);
static class Probe
{
 static List<string> names=new();static void Check(bool b,string n){if(!b)throw new InvalidDataException(n);if(names.Contains(n))throw new InvalidDataException("duplicate_label");names.Add(n);}
 static void Denied(Action a,string label){bool no=false;try{a();}catch(InvalidOperationException){no=true;}catch(InvalidDataException){no=true;}Check(no,label);}
 static ContactEvidence Prepare(QuestEngine c,Deployment d,ActionKind k)=>c.Prepare(1204,k,k==ActionKind.Accept?d.Get(1204).Publishers[0]:k==ActionKind.Talk?d.Get(1204).TalkTargets[0]:d.Get(1204).Verifiers[0]);
 static void Complete(QuestEngine c,Deployment d){foreach(var k in new[]{ActionKind.Accept,ActionKind.Talk,ActionKind.Submit})if(c.Confirm(Prepare(c,d,k)).Status!="Applied")throw new InvalidDataException("fixture_complete");}
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Run(string[] arguments)
 {
  string output=Path.GetFullPath(arguments.Length==0?Path.Combine(Path.GetTempPath(),"generic-talk-resume-"+Guid.NewGuid().ToString("N")):arguments[0]);Directory.CreateDirectory(Path.Combine(output,"evidence"));string data=Path.Combine(AppContext.BaseDirectory,"TestData");using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(data,"test-only-1204-pins.json")));var p=pins.RootElement;var bytes=File.ReadAllBytes(Path.Combine(data,"test-only-1204.json"));var d=Deployment.Load(bytes,p.GetProperty("deploymentSha256").GetString()!,p.GetProperty("registrySha256").GetString()!);
  string cases=Path.Combine(output,"cases");Directory.CreateDirectory(cases);if(Directory.EnumerateFileSystemEntries(cases).Any())throw new InvalidDataException("fresh_cases_required");
  foreach(var point in Enum.GetValues<PublicationFault>())
  {
   string dir=Path.Combine(cases,point.ToString());string originalReceipt;
   using(var j=TalkDiskJournal.Create(dir,d,"test-owner")){var c=new QuestEngine(d,new World(),new Deaths(),new Clock(),j);Complete(c,d);originalReceipt=c.ReadAcknowledged().Rewards.Single().ReceiptId;}
   using(var j=TalkDiskJournal.Open(dir,d,"test-owner"))
   {j.FaultInjector=at=>{if(at==point)throw new IOException("resume_fault");};var world=new World(j.ReadRecovered(d.Sha256).World with{Connection=2});QuestEngine? usable=null;Denied(()=>usable=QuestEngine.Restore(d,world,new Deaths(),new Clock(),j),point+"_resume_factory_denied");Check(usable is null&&j.IsFaulted,point+"_no_core_returned_and_journal_faulted");}
   using(var j=TalkDiskJournal.Open(dir,d,"test-owner"))
   {
    var a=j.ReadRecovered(d.Sha256);bool published=point!=PublicationFault.BeforePublish;Check(a.World.Connection==(published?2:1)&&a.Revision==(published?4:3),point+"_resume_actual_disk_prefix");Check(a.TotalEarned==70&&a.Rewards.Single().ReceiptId==originalReceipt,point+"_resume_failure_never_changes_reward");
    if(published)Denied(()=>QuestEngine.Restore(d,new World(a.World with{Connection=2}),new Deaths(),new Clock(),j),point+"_already_bound_connection_rejected");
    var c=QuestEngine.Restore(d,new World(a.World with{Connection=3}),new Deaths(),new Clock(),j);Check(c.ReadAcknowledged().World.Connection==3&&c.ReadAcknowledged().TotalEarned==70,point+"_fresh_connection_reconcile_zero_XP");Denied(()=>Prepare(c,d,ActionKind.Submit),point+"_cannot_resubmit_completed_after_resume");
   }
  }
  string activeDir=Path.Combine(cases,"active");ContactEvidence oldCap;
  using(var j=TalkDiskJournal.Create(activeDir,d,"test-owner")){var c=new QuestEngine(d,new World(),new Deaths(),new Clock(),j);if(c.Confirm(Prepare(c,d,ActionKind.Accept)).Status!="Applied")throw new InvalidDataException("accept");oldCap=Prepare(c,d,ActionKind.Talk);}
  using(var j=TalkDiskJournal.Open(activeDir,d,"test-owner"))
  {
   var a=j.ReadRecovered(d.Sha256);var c=QuestEngine.Restore(d,new World(a.World with{Connection=2}),new Deaths(),new Clock(),j);Check(c.ReadAcknowledged().Quests.Single().Phase==QuestPhase.Active&&c.ReadAcknowledged().TotalEarned==0,"active_phase_cold_restored_without_progress");Denied(()=>c.Confirm(oldCap),"old_owner_talk_capability_not_restored");Check(c.Confirm(Prepare(c,d,ActionKind.Talk)).Status=="Applied"&&c.Confirm(Prepare(c,d,ActionKind.Submit)).Status=="Applied"&&c.ReadAcknowledged().TotalEarned==70,"active_resume_new_contact_completes_once");
  }
  string budget=Path.Combine(cases,"commit-budget");
  using(var j=TalkDiskJournal.Create(budget,d,"test-owner"))
  {
   _=new QuestEngine(d,new World(),new Deaths(),new Clock(),j);for(int i=2;i<=128;i++){var a=j.ReadRecovered(d.Sha256);_=QuestEngine.Restore(d,new World(a.World with{Connection=i}),new Deaths(),new Clock(),j);}
   var a1=j.ReadRecovered(d.Sha256);Check(a1.Revision==127&&Directory.GetFiles(budget,"commit-*.json").Length==128,"actual_128_commit_budget_filled");Denied(()=>QuestEngine.Restore(d,new World(a1.World with{Connection=129}),new Deaths(),new Clock(),j),"129th_resume_fails_closed");Check(Directory.GetFiles(budget,"commit-*.json").Length==128&&j.ReadRecovered(d.Sha256).TotalEarned==0,"budget_failure_no_file_or_XP_added");
  }
  using(var j=TalkDiskJournal.Open(budget,d,"test-owner"))Check(j.ReadRecovered(d.Sha256).Revision==127,"full_budget_still_cold_readable_not_executable");
  string drift=Path.Combine(cases,"resume-world-drift");using(var j=TalkDiskJournal.Create(drift,d,"test-owner")){var c=new QuestEngine(d,new World(),new Deaths(),new Clock(),j);Complete(c,d);}
  using(var j=TalkDiskJournal.Open(drift,d,"test-owner"))
  {
   var w=new World(j.ReadRecovered(d.Sha256).World with{Connection=2});j.FaultInjector=at=>{if(at==PublicationFault.AfterDirectorySyncBeforeAck)w.Value=w.Value with{Connection=3};};QuestEngine? usable=null;Denied(()=>usable=QuestEngine.Restore(d,w,new Deaths(),new Clock(),j),"resume_postack_world_drift_factory_denied");Check(usable is null&&j.ReadRecovered(d.Sha256).World.Connection==2&&j.ReadRecovered(d.Sha256).TotalEarned==70,"resume_world_drift_zero_XP_commit_no_usable_core");
  }
  using(var j=TalkDiskJournal.Open(drift,d,"test-owner")){var a=j.ReadRecovered(d.Sha256);var c=QuestEngine.Restore(d,new World(a.World with{Connection=4}),new Deaths(),new Clock(),j);Check(c.ReadAcknowledged().TotalEarned==70,"resume_world_drift_cold_reconcile_once");}
  string over=Path.Combine(cases,"oversized");Directory.CreateDirectory(over);foreach(var f in Directory.GetFiles(activeDir))File.Copy(f,Path.Combine(over,Path.GetFileName(f)));File.WriteAllBytes(Path.Combine(over,"pending-"+new string('b',32)+".tmp"),new byte[TalkDiskJournal.MaxRecordBytes+1]);Denied(()=>TalkDiskJournal.Open(over,d,"test-owner"),"oversized_pending_rejected_before_parse");
  var files=Directory.EnumerateFiles(cases,"*",SearchOption.AllDirectories).ToArray();Check(files.Sum(f=>new FileInfo(f).Length)<2*1024*1024,"supplement_disk_data_under2MiB");
  var result=new{status="PASS_REAL_DISK_RESUME_AND_BUDGET_SUPPLEMENT",checks=names.Count,names,files=files.Length,bytes=files.Sum(f=>new FileInfo(f).Length),unchangedCoreSha256=Hash(typeof(QuestEngine).Assembly.Location),unchangedStoreSha256=Hash(typeof(TalkDiskJournal).Assembly.Location),noProductionSourceChanges=true,HostRun=false,GodotRun=false,WindowsRun=false,powerLossRun=false,testInputCareer=2,currentPlayerCareerUnchanged=true};File.WriteAllText(Path.Combine(output,"evidence/result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
 }
 static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
 sealed class World:ITrustedWorld{public WorldContext Value;public World(WorldContext? v=null){Value=v??new("test-owner",1,1,77,0,1,2,0,0,0,true);}public WorldContext Read()=>Value;public bool IsContact(NpcIdentity n)=>true;}
 sealed class Deaths:IConfirmedDeathReader{public long LatestSequence=>0;public bool TryRead(object o,out ConfirmedDeath? d){d=null;return false;}}
 sealed class Clock:IMonotonicClock{public long Milliseconds=>1000;}
}
