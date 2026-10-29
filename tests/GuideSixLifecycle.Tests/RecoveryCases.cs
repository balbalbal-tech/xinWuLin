using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using G=XinWuLin.GuideSixQuest;
using S=XinWuLin.GuideSixManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
internal static partial class Program
{
 static readonly JsonSerializerOptions Wire=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
 static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static string CommitName(long revision)=>"commit-"+revision.ToString("D16",System.Globalization.CultureInfo.InvariantCulture)+".json";
 static JsonNode Node(string file)=>JsonNode.Parse(File.ReadAllBytes(file))??throw new Exception("missing node");
 static void CopyPrefix(string source,string target,long revision)
 {
  if(Directory.Exists(target))throw new Exception("fresh prefix only");Directory.CreateDirectory(target);
  void Copy(string name){if(Path.GetFileName(name)!=name)throw new Exception("filename");string to=Path.Combine(target,name);if(!File.Exists(to))File.Copy(Path.Combine(source,name),to,false);if(Hash(File.ReadAllBytes(to))!=Hash(File.ReadAllBytes(Path.Combine(source,name))))throw new Exception("prefix copy mismatch");}
  Copy(S.FreshCombatQuestStore.MarkerName);
  for(long i=0;i<=revision;i++)
  {
   string name=CommitName(i);Copy(name);var record=Node(Path.Combine(source,name));if(record["sequence"]!.GetValue<long>()!=i)throw new Exception("prefix sequence");string state=record["aggregateFile"]!.GetValue<string>();Copy(state);var aggregate=Node(Path.Combine(source,state));foreach(var map in aggregate["mapHashes"]!.AsObject())Copy("map-"+map.Value!.GetValue<string>()+".json");
  }
 }
 static void RewriteVisit(string directory,long revision,G.Deployment deployment,G.GuideRootObservation earlier,string attack)
 {
  string commit=Path.Combine(directory,CommitName(revision));var record=Node(commit);var aggregate=Node(Path.Combine(directory,record["aggregateFile"]!.GetValue<string>()));var progress=aggregate["genericRoot"]!.Deserialize<S.GenericRootProgress>(Wire)!;var tx=progress.Transaction;if(tx.Kind!="GuideVisit"||tx.After.GuideVisits.Length!=1)throw new Exception("actual GuideVisit fixture required");var e=tx.After.GuideVisits[0];
  if(attack=="earlier-valid-same-pose-root")
  {if(e.Observation.World!=earlier.World||e.Observation.X!=earlier.X||e.Observation.Y!=earlier.Y||e.Observation.Z!=earlier.Z||e.Observation.StoreRevision<=earlier.StoreRevision||e.Observation.AggregateSha256==earlier.AggregateSha256)throw new Exception("not genuine earlier samepose proof");e=e with{Observation=earlier};}
  else if(attack=="geometry-with-valid-selfhash")e=e with{Observation=e.Observation with{X=e.Target.X+2}};
  else if(attack=="source-with-valid-selfhash")e=e with{QuestSourceIdentity=new string('f',64)};
  else throw new Exception("unsupported attack");
  e=e with{ReceiptId=""};e=e with{ReceiptId=G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=deployment.Sha256,Completion=e})};var after=tx.After with{GuideVisits=tx.After.GuideVisits.SetItem(0,e)};tx=tx with{After=after,AfterSha256=G.Policy.Hash(after),TransactionSha256=""};tx=tx with{TransactionSha256=G.Policy.Hash(tx)};
  Check("attack recomputes event/after/transaction hashes",e.ReceiptId==G.Policy.Hash(new{Domain="NEW-guide-root-visit-v3-20261029",Deployment=deployment.Sha256,Completion=e with{ReceiptId=""}})&&tx.AfterSha256==G.Policy.Hash(tx.After)&&tx.TransactionSha256==G.Policy.Hash(tx with{TransactionSha256=""}));
  aggregate["genericRoot"]=JsonSerializer.SerializeToNode(progress with{Transaction=tx},Wire);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(aggregate,Wire);string sha=Hash(bytes),file="state-"+sha+".json";File.WriteAllBytes(Path.Combine(directory,file),bytes);record["aggregateSha256"]=sha;record["aggregateFile"]=file;File.WriteAllBytes(commit,JsonSerializer.SerializeToUtf8Bytes(record,Wire));
 }
 static void RejectHistory(string attack,string expected,Action action)
 {try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){if(!e.Message.Contains(expected,StringComparison.Ordinal))throw new Exception("wrong rejection:"+attack+":"+e.Message,e);checks++;names.Add("actual history authority:"+attack);return;}throw new Exception("history tamper accepted:"+attack);}
 static void FaultVisit(string original,string copy,long prefix,QuestStoreFaultPoint point,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,S.GenericTalkFamilyFreshPolicy creation,int career,uint guide,Dictionary<long,(double,double,double)> poses)
 {
  CopyPrefix(original,copy,prefix);var injected=new Fault(point);var clock=new Clock();
  using(var store=S.FreshCombatQuestStore.OpenGenericTalkFamily(copy,policy,registry,deployment,creation,injected,clock))
  {
   var initial=store.Read();var owner=store.BindAuthenticatedOwner(initial.CharacterId);var world=new World(initial.CharacterId,career,poses){Connection=initial.ConnectionGeneration+1,Level=initial.DerivedLevel,Position=initial.Position with{MapEpoch=initial.Position.MapEpoch+1,Revision=initial.Position.Revision+1}};var geometry=new Geometry();using var journal=store.PrepareMapEntry(owner,initial,()=>new(world.Character,world.Connection,world.Position,true),geometry);using var combat=C.WorldCombatCore.RestoreCommitted(C.CombatMapRegistry.ForMap(registry,1),initial.CharacterId,world.Position.MapEpoch,journal,geometry,clock);store.AttachGeneric(owner,store.Read(),world,clock);
   Check("fault clone true accepted Guide active",store.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==guide).Phase==G.QuestPhase.Active);var before=store.Read();var capability=store.PrepareGuideVisit(owner,before,guide);injected.Armed=true;var result=store.ConfirmGuideVisit(owner,before,capability);Check("actual publish fault outcome unknown",injected.Hits==1&&result.Status=="OutcomeUnknown"&&store.IsFaulted);
   bool locked=false;try{store.ConfirmGuideVisit(owner,before,capability);}catch(QuestStoreFaultedException){locked=true;}Check("uncertain owner cannot retry",locked);
  }
  using(var reopened=S.FreshCombatQuestStore.OpenGenericTalkFamily(copy,policy,registry,deployment,creation,clock:clock))
  {
   var s=reopened.Read();var state=s.GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==guide);int expected=point==QuestStoreFaultPoint.BeforeCommitPublish?0:1;Check("cold prefix atomic Guide0or1",state.Progress==expected&&state.Phase==(expected==0?G.QuestPhase.Active:G.QuestPhase.Ready));Check("fault never grants650",s.TotalExperience==270&&s.SpentExperience==10&&s.AvailableExperience==260&&s.GenericRoot.Transaction.After.Rewards.Select(x=>x.Experience).SequenceEqual(new long[]{70,200}));reopened.VerifyHistoryBytes();Check("fault prefix full history verified",!reopened.IsFaulted);
  }
 }
 sealed class Fault(QuestStoreFaultPoint target):IQuestStoreFaultInjector
 {public bool Armed;public int Hits;public void Hit(QuestStoreFaultPoint point){if(Armed&&point==target){Armed=false;Hits++;throw new IOException("controlled Guide root publication fault:"+point);}}}
}
