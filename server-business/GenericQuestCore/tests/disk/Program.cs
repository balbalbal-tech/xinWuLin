using System.Collections.Immutable;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using XinWuLin.GenericNewQuest;
using XinWuLin.GenericQuestTalkRecovery;

Tests.Run(args);
static class Tests
{
 static List<string> checks=new();static string Out="";static Deployment D=null!;
 static void Check(bool b,string n){if(!b)throw new InvalidDataException(n);if(checks.Contains(n))throw new InvalidDataException("duplicate_label:"+n);checks.Add(n);}
 static void Denied(Action a,string n){bool denied=false;try{a();}catch(InvalidOperationException){denied=true;}catch(InvalidDataException){denied=true;}catch(IOException){denied=true;}Check(denied,n);}
 static Deployment Load(byte[] b){using var doc=JsonDocument.Parse(b);return Deployment.Load(b,Policy.HashText(System.Text.Encoding.UTF8.GetString(b)),doc.RootElement.GetProperty("registrySha256").GetString()!);}
 static string Case(string n)=>Path.Combine(Out,"cases",n);
 [MethodImpl(MethodImplOptions.NoInlining)] public static void Run(string[] arguments)
 {
  Out=Path.GetFullPath(arguments.Length==0?Path.Combine(Path.GetTempPath(),"generic-talk-disk-"+Guid.NewGuid().ToString("N")):arguments[0]);
  var modes=arguments.Skip(1).ToArray();string config=Path.Combine(AppContext.BaseDirectory,"TestData","test-only-1204.json");using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"TestData","test-only-1204-pins.json")));
  D=Deployment.Load(File.ReadAllBytes(config),pins.RootElement.GetProperty("deploymentSha256").GetString()!,pins.RootElement.GetProperty("registrySha256").GetString()!);
  Directory.CreateDirectory(Path.Combine(Out,"evidence"));
  if(modes.Length>0){Child(modes);return;}
  Directory.CreateDirectory(Path.Combine(Out,"cases"));if(Directory.EnumerateFileSystemEntries(Path.Combine(Out,"cases")).Any())throw new InvalidDataException("tests_fresh_cases_required");
  Check(D.QuestIds.SequenceEqual(new uint[]{1204})&&D.Get(1204).CareerMask==4,"only_source1204_with_career4_unchanged");
  Check(Spawn("cold-create","cold")==0,"separate_process_created_and_disposed_journal");
  using(var j=TalkDiskJournal.Open(Case("cold"),D,"test-owner"))
  {
   var before=j.ReadRecovered(D.Sha256);Check(before.TotalEarned==70&&before.Rewards.Single().QuestId==1204,"cold_open_restores_own_single_reward70");var w=new World(before.World with{Connection=2});var c=QuestEngine.Restore(D,w,new Deaths(),new Clock(),j);Check(c.ReadAcknowledged().Revision==before.Revision+1&&c.ReadAcknowledged().TotalEarned==70,"resume_is_durable_zero_XP_rebind");
   Denied(()=>c.Prepare(1204,ActionKind.Submit,D.Get(1204).Verifiers[0]),"cold_reopen_completed_cannot_resubmit");Denied(()=>new QuestEngine(D,w,new Deaths(),new Clock(),j),"fresh_genesis_cannot_overwrite_existing_journal");
   var state=j.ReadRecovered(D.Sha256);var tx=Make("Resume",state with{Revision=state.Revision+1,World=state.World with{Connection=3}},state.Revision-1,Policy.Hash(state));int fileCount=Directory.GetFiles(Case("cold")).Length;Check(j.Commit(tx).Status==CommitStatus.Rejected&&Directory.GetFiles(Case("cold")).Length==fileCount,"stale_CAS_rejected_without_publication");
   Denied(()=>TalkDiskJournal.Open(Case("cold"),D,"test-owner"),"exclusive_lease_blocks_second_owner");
   Denied(()=>QuestEngine.Restore(D,w,new Deaths(),new Clock(),j),"resume_same_connection_rejected");
   var wrong=new World(state.World with{Connection=3,Career=1});Denied(()=>QuestEngine.Restore(D,wrong,new Deaths(),new Clock(),j),"resume_cannot_change_career2_into_livecareer1");
  }
  Check(Spawn("cold-inspect","cold")==0,"second_separate_process_cold_reopen_once");
  foreach(var point in Enum.GetValues<PublicationFault>())
  {
   string name="fault-"+point;using(var j=TalkDiskJournal.Create(Case(name),D,"test-owner"))
   {
    var f=new Fixture(j);f.Ready();j.FaultInjector=p=>{if(p==point)throw new IOException("injected");};var r=f.Core.Confirm(f.Prepare(ActionKind.Submit));Check(r.Status=="OutcomeUnknown"&&r.Acknowledged is null&&r.ReceiptId is null&&f.Core.Faulted&&j.IsFaulted,name+"_unknown_no_success");Denied(()=>f.Core.ReadAcknowledged(),name+"_old_core_remains_locked");Denied(()=>j.ReadRecovered(D.Sha256),name+"_old_journal_requires_dispose");
   }
   using(var j=TalkDiskJournal.Open(Case(name),D,"test-owner"))
   {
    var saved=j.ReadRecovered(D.Sha256);bool published=point!=PublicationFault.BeforePublish;Check(saved.TotalEarned==(published?70:0),name+"_actual_disk_committed_prefix");var f=new Fixture(j,saved);Check(f.Core.ReadAcknowledged().TotalEarned==saved.TotalEarned,name+"_restore_not_command_replay");
    if(!published)Check(f.Core.Confirm(f.Prepare(ActionKind.Submit)).Status=="Applied",name+"_fresh_explicit_submit_after_definite_unpublished");else Denied(()=>f.Prepare(ActionKind.Submit),name+"_already_committed_submit_rejected");Check(f.Core.ReadAcknowledged().TotalEarned==70&&f.Core.ReadAcknowledged().Rewards.Length==1,name+"_single_reward_after_reconcile");
   }
  }
  foreach(var point in Enum.GetValues<PublicationFault>())
  {
   string name="crash-"+point;Check(Spawn("crash-submit",name,point.ToString())==73,name+"_child_terminated_at_boundary");
   using var j=TalkDiskJournal.Open(Case(name),D,"test-owner");var saved=j.ReadRecovered(D.Sha256);Check(saved.TotalEarned==(point==PublicationFault.BeforePublish?0:70),name+"_cold_committed_prefix");var f=new Fixture(j,saved);if(saved.TotalEarned==0)Check(f.Core.Confirm(f.Prepare(ActionKind.Submit)).Status=="Applied",name+"_new_submit_after_recovery");else Denied(()=>f.Prepare(ActionKind.Submit),name+"_no_automatic_duplicate");Check(f.Core.ReadAcknowledged().TotalEarned==70&&f.Core.ReadAcknowledged().Rewards.Length==1,name+"_at_most_one_reward");
  }
  var changed=JsonNode.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"TestData","test-only-1204.json")))!.AsObject();var item=changed["quests"]![0]!;var source=JsonNode.Parse(item["sourceJson"]!.GetValue<string>())!;source["questRewardCheques"]![0]!["chequeValue"]=71;string st=source.ToJsonString();item["sourceJson"]=st;item["sourceSha256"]=Policy.HashText(st);var different=Load(System.Text.Encoding.UTF8.GetBytes(changed.ToJsonString()));Denied(()=>TalkDiskJournal.Open(Case("cold"),different,"test-owner"),"source_deployment_change_rejects_old_store");Denied(()=>TalkDiskJournal.Open(Case("cold"),D,"different-owner"),"character_change_rejects_old_store");
  foreach(string attack in new[]{"policy","reward","gap","unknown-file","duplicate-json"})
  {
   string dir=Case("tamper-"+attack);Copy(Case("crash-AfterDirectorySyncBeforeAck"),dir);
   if(attack=="policy"){var n=JsonNode.Parse(File.ReadAllBytes(Path.Combine(dir,"marker.json")))!;n["Policy"]="different-policy";File.WriteAllText(Path.Combine(dir,"marker.json"),n.ToJsonString());}
   if(attack=="reward")
   {
    string file=Directory.GetFiles(dir,"commit-*.json").Order(StringComparer.Ordinal).First(p=>JsonNode.Parse(File.ReadAllBytes(p))!["Transaction"]!["Kind"]!.GetValue<string>()=="Submit");var node=JsonNode.Parse(File.ReadAllBytes(file))!;var tx=node["Transaction"]!.Deserialize<QuestTransaction>()!;var rr=tx.After.Rewards.Single() with{Experience=140};var after=tx.After with{Rewards=ImmutableArray.Create(rr)};tx=tx with{After=after,AfterSha256=Policy.Hash(after),TransactionSha256=""};tx=tx with{TransactionSha256=Policy.Hash(tx)};node["Transaction"]=JsonSerializer.SerializeToNode(tx);File.WriteAllText(file,node.ToJsonString());
   }
   if(attack=="gap")File.Move(Path.Combine(dir,"commit-000001.json"),Path.Combine(dir,"pending-"+new string('a',32)+".tmp"));
   if(attack=="unknown-file")File.WriteAllText(Path.Combine(dir,"other.json"),"{}");
   if(attack=="duplicate-json"){string path=Path.Combine(dir,"marker.json");string s=File.ReadAllText(path);File.WriteAllText(path,s.Insert(1,"\"Version\":1,"));}
   Denied(()=>TalkDiskJournal.Open(dir,D,"test-owner"),"tampered_"+attack+"_rejected");
  }
  // Publication budget is exercised without allocating the 4 MiB maximum.
  string budget=Case("budget");using(var j=TalkDiskJournal.Create(budget,D,"test-owner")){var f=new Fixture(j);}
  for(int i=0;i<9;i++)File.WriteAllText(Path.Combine(budget,"pending-"+i.ToString("x32")+".tmp"),"x");Denied(()=>TalkDiskJournal.Open(budget,D,"test-owner"),"orphan_entry_budget_rejected");
  var files=Directory.EnumerateFiles(Path.Combine(Out,"cases"),"*",SearchOption.AllDirectories).ToArray();Check(files.Sum(p=>new FileInfo(p).Length)<2*1024*1024,"all_test_fixtures_under_2MiB");
  var result=new{status="PASS_ISOLATED_REAL_DISK_TALK_RECOVERY",checks=checks.Count,names=checks,realChildProcesses=5,storeFiles=files.Length,storeBytes=files.Sum(p=>new FileInfo(p).Length),coreSha256=Hash(typeof(QuestEngine).Assembly.Location),journalSha256=Hash(typeof(TalkDiskJournal).Assembly.Location),profile=TalkDiskJournal.Profile,sourceQuest=1204,sourceCareerField=4,constructedTestCareer=2,actualPlayerCareerChanged=false,HostInvoked=false,GodotInvoked=false,WindowsTested=false,powerLossTested=false,liveXPIntegrated=false,authorityBoundary="Trusted in-process World/Journal only; test Contact boolean is not actual nav or NPC authorization",filesystemThreatBoundary="Cooperative exclusive owner on trusted local directory; full directory rollback without an external trusted checkpoint is not detected. Checksums are integrity, not authentication."};File.WriteAllText(Path.Combine(Out,"evidence/disk-tests.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
 }
 static void Child(string[] args)
 {
  string dir=Case(args[1]);
  if(args[0]=="cold-inspect"){using var j=TalkDiskJournal.Open(dir,D,"test-owner");var a=j.ReadRecovered(D.Sha256);if(a.TotalEarned!=70||a.Rewards.Length!=1||a.Rewards[0].QuestId!=1204)throw new InvalidDataException("child_reopen");Console.WriteLine("COLD_REOPEN_SINGLE70");return;}
  using var journal=TalkDiskJournal.Create(dir,D,"test-owner");var f=new Fixture(journal);f.Ready();
  if(args[0]=="crash-submit"){var target=Enum.Parse<PublicationFault>(args[2]);journal.FaultInjector=p=>{if(p==target)Environment.Exit(73);};}
  if(f.Core.Confirm(f.Prepare(ActionKind.Submit)).Status!="Applied")throw new InvalidDataException("child_submit");Console.WriteLine("CREATED_SINGLE70");
 }
 static int Spawn(params string[] args)
 {
  var psi=new ProcessStartInfo(Environment.ProcessPath??"dotnet"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};psi.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);psi.ArgumentList.Add(Out);foreach(string s in args)psi.ArgumentList.Add(s);psi.Environment["DOTNET_GENERATE_ASPNET_CERTIFICATE"]="false";
  using var child=Process.Start(psi)!;var stdout=child.StandardOutput.ReadToEndAsync();var stderr=child.StandardError.ReadToEndAsync();if(!child.WaitForExit(10000)){child.Kill(entireProcessTree:true);child.WaitForExit();throw new InvalidDataException("child_timeout");}Task.WaitAll(stdout,stderr);File.WriteAllText(Path.Combine(Out,"evidence/child-"+args[0]+"-"+args[1]+".log"),stdout.Result+stderr.Result);if(stderr.Result.Length>0)throw new InvalidDataException("child_stderr:"+stderr.Result);return child.ExitCode;
 }
 static QuestTransaction Make(string kind,Aggregate a,long rev,string sha){var t=new QuestTransaction(Guid.NewGuid().ToString("N"),kind,rev,sha,a,Policy.Hash(a),"");return t with{TransactionSha256=Policy.Hash(t)};}
 static void Copy(string from,string to){Directory.CreateDirectory(to);foreach(string p in Directory.GetFiles(from))File.Copy(p,Path.Combine(to,Path.GetFileName(p)),false);}
 static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
 sealed class World:ITrustedWorld{public WorldContext Value;public World(WorldContext? value=null){Value=value??new("test-owner",1,1,77,0,1,2,0,0,0,true);}public WorldContext Read()=>Value;public bool IsContact(NpcIdentity n)=>true;}
 sealed class Deaths:IConfirmedDeathReader{public long LatestSequence=>0;public bool TryRead(object value,out ConfirmedDeath? death){death=null;return false;}}
 sealed class Clock:IMonotonicClock{public long Milliseconds=>1000;}
 sealed class Fixture
 {
  public QuestEngine Core;readonly World world;
  public Fixture(TalkDiskJournal journal,Aggregate? saved=null){world=new(saved is null?null:saved.World with{Connection=saved.World.Connection+1});Core=saved is null?new QuestEngine(D,world,new Deaths(),new Clock(),journal):QuestEngine.Restore(D,world,new Deaths(),new Clock(),journal);}
  public ContactEvidence Prepare(ActionKind a)=>Core.Prepare(1204,a,a==ActionKind.Accept?D.Get(1204).Publishers[0]:a==ActionKind.Talk?D.Get(1204).TalkTargets[0]:D.Get(1204).Verifiers[0]);
  public void Ready(){if(Core.Confirm(Prepare(ActionKind.Accept)).Status!="Applied"||Core.Confirm(Prepare(ActionKind.Talk)).Status!="Applied")throw new InvalidDataException("fixture_ready");}
 }
}
