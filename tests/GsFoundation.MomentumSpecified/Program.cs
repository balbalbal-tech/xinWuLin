using System.Globalization;using System.Security.Cryptography;using System.Text;using System.Text.Json;
using Jianxia2.GS;using Jianxia2.Server.GS.Files;using Jianxia2.Server.GS.Actors;using Jianxia2.Server.GS.MomentumSpecified;
using Owner=Jianxia2.Server.GS.MomentumSpecified.New_OwnedMomentumSpecified;
using Stage=Jianxia2.Server.GS.MomentumSpecified.New_MomentumSpecifiedStage;
internal static class Program
{
 static int checks;
 static readonly string[] Keys={"ChangeWhenKillPlayerTimes","ChangeWhenKillNpcTimes","ChangeWhenKillBossTimes","ChangeWhenKilledByPlayerTimes","ChangeWhenKilledByNpcTimes","ChangeWhenKilledByBossTimes","IncreaseOnlineCycSec","DecreaseOfflineCycSec"};
 static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
 static void Check(bool b,string s){checks++;if(!b)throw new Exception("FAIL: "+s);}
 static void Reject<T>(Action f,string s)where T:Exception{try{f();}catch(T){checks++;return;}catch(Exception e){throw new Exception("Wrong rejection: "+s,e);}throw new Exception("Expected rejection: "+s);}
 static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static string General()=>"[General]\n"+string.Join("\n",Keys.Select((k,i)=>k+"="+(i<6?$"{101+i},{201+i}":$"{301+i}")))+"\n";
 static string Section(int n,string ids,string extra="")=>$"[Specified_{n}]\nWorldID={ids}\n"+extra;
 static Recovered_GsFileSource Source(byte[] b)=>new([],new[]{new Recovered_LooseMemoryFile("\\settings\\player\\momentum.ini"u8,b,"synthetic-momentum")});
 static Owner Load(string s,New_MomentumSpecifiedLimits? l=null)=>Owner.New_Load(Source(A(s)),l);
 static void Synthetic()
 {
  for(int i=0;i<8;i++)Check(MomentumSpecifiedNumbers.Key(i).SequenceEqual(A(Keys[i])),"independent key identity");
  using(var empty=Load(General()+Section(1,"5"))){Check(empty.Observe().Stage==Stage.LoopEnded&&empty.Observe().Rules==0,"first absent section stops before later section");}
  using(var one=Load(General()+Section(0,"7,8-10,,0,-2,20-19,garbage,7")))
  {
   var o=one.Observe();Check(o.Stage==Stage.LoopEnded&&o.Rules==1&&o.Capacity==1&&o.MappedWorldIds==4&&o.MapWritesCompleted==5,"source skips/duplicate assignments");
   for(int i=0;i<6;i++){Check(one.ReadRuleDword(0,i*4)==101+i,"missing first fallback");Check(one.ReadRuleDword(0,(i+6)*4)==201+i,"missing second fallback");}
   Check(one.ReadRuleDword(0,48)==307&&one.ReadRuleDword(0,52)==308,"scalar General defaults");
   foreach(int id in new[]{7,8,9,10})Check(one.TryGetWorldRuleIndex(id,out var n)&&n==0,"positive world mapping");
   Check(!one.TryGetWorldRuleIndex(20,out _),"reversed range skipped");Check(!o.NativeGlobalPublished&&!o.WholeNativeLoaderCompleted,"no native loader authority");
  }
  using(var one=Load(General()+Section(0,"5",Keys[0]+"=999\n"+Keys[1]+"=8,9\n")))
  {Check(one.ReadRuleDword(0,0)==101&&one.ReadRuleDword(0,24)==201,"no comma first overwrite by both fallback");Check(one.ReadRuleDword(0,4)==8&&one.ReadRuleDword(0,28)==9,"specified override");}
  using(var two=Load(General()+Section(0,"5,6")+Section(1,"5",Keys[0]+"=99,98\n")))
  {Check(two.Observe().Rules==2&&two.TryGetWorldRuleIndex(5,out var n)&&n==1,"duplicate ID overwritten with later appended index");Check(two.TryGetWorldRuleIndex(6,out n)&&n==0,"other binding retained");}
  using(var partial=Load(General()+Section(0,"9",Keys[0]+"=2147483648,777\n")))
  {Check(partial.Observe().Stage==Stage.Stopped&&partial.Observe().Rules==0,"pair refusal before append");Check(partial.CopyPendingRule()![0]==0&&partial.CopyPendingRule()![6]==777,"first rejection leaves source second assignment");}
  using(var partial=Load(General()+Section(0,"5,6,2147483648")))
  {Check(partial.Observe().Stage==Stage.Stopped&&partial.Observe().Rules==1&&partial.Observe().MappedWorldIds==2,"appended rule and previous map prefix retained");}
  using(var truncated=Load(General()+Section(0,new string(',',510)+"7,8")))
  {Check(truncated.Observe().Stage==Stage.LoopEnded&&truncated.TryGetWorldRuleIndex(7,out _)&&!truncated.TryGetWorldRuleIndex(8,out _),"511 byte original string truncation");}
  using(var left=Load(General()+Section(0,"12345678-1234568")))
  {Check(left.Observe().MappedWorldIds==2&&left.TryGetWorldRuleIndex(1234567,out _)&&left.TryGetWorldRuleIndex(1234568,out _),"left endpoint seven-byte truncation");}
  using(var maxSingle=Load(General()+Section(0,"2147483647")))Check(maxSingle.TryGetWorldRuleIndex(int.MaxValue,out _),"max signed single supported");
  using(var maxRange=Load(General()+Section(0,"1-2147483647")))Check(maxRange.Observe().Stage==Stage.Stopped&&maxRange.Observe().MappedWorldIds==0,"unsafe increment endpoint refused after append");
  using(var big=Load(General()+Section(0,"1-8193")))Check(big.Observe().Stage==Stage.Stopped&&big.Observe().Rules==1&&big.Observe().MappedWorldIds==0,"range budget retained append");
  using(var maxRange=Load(General()+Section(0,"1-8192")))Check(maxRange.Observe().Stage==Stage.LoopEnded&&maxRange.Observe().MappedWorldIds==8192,"actual approved max registry profile");
  using(var nodeBudget=Load(General()+Section(0,"1-4"),new(MaxUniqueWorldIds:2)))
  {Check(nodeBudget.Observe().Stage==Stage.Stopped&&nodeBudget.Observe().MappedWorldIds==2&&nodeBudget.Observe().MapWriteAttempts==3,"map node budget actual prefix");}
  using(var writes=Load(General()+Section(0,"1,1,1,2"),new(MaxMapWriteAttempts:2)))
  {Check(writes.Observe().Stage==Stage.Stopped&&writes.Observe().MapWritesCompleted==2&&writes.Observe().MappedWorldIds==1,"duplicate assignment attempt budget");}
  using(var failure=Load(General()+Section(0,"1-4"),new(FailBeforeMapNodeRequest:3)))
  {Check(failure.Observe().Stage==Stage.Stopped&&failure.Observe().MappedWorldIds==2,"real arena NEW request failure");}
  string text=General();for(int i=0;i<5;i++)text+=Section(i,(20+i).ToString(CultureInfo.InvariantCulture));
  using(var rules=Load(text,new(MaxRules:3)))Check(rules.Observe().Rules==3&&rules.Observe().Capacity==4&&rules.Observe().Stage==Stage.Stopped,"rule count budget retains source capacity growth");
  using(var noSource=Owner.New_Load(new([],[])))Check(noSource.Observe().Stage==Stage.Stopped&&noSource.Observe().NewFailure!.Contains("Unobserved"),"missing input not native open-null");
  using(var malformed=Load("AcceptedKeyWithoutEquals"))Check(malformed.Observe().Stage==Stage.Stopped&&malformed.Observe().Rules==0,"selected INI rejection");
 }
 static void MoreBoundaries()
 {
  using(var empty=Load(General()+Section(0,""),new(MaxUniqueWorldIds:0,MaxMapWriteAttempts:0)))Check(empty.Observe().Stage==Stage.LoopEnded&&empty.Observe().Rules==1,"empty WorldID genuinely bypasses map budget");
  byte[] ignoredHigh=A(General()+"[Specified_0]\nWorldID=0000001").Concat(new byte[]{255}).Concat(A("-2\n")).ToArray();
  using(var o=Owner.New_Load(Source(ignoredHigh)))Check(o.Observe().Stage==Stage.LoopEnded&&o.Observe().MappedWorldIds==2,"unconverted left tail high byte ignored after original seven-byte truncation");
  byte[] badLater=A(General()+"[Specified_0]\nWorldID=7,").Concat(new byte[]{255}).ToArray();
  using(var o=Owner.New_Load(Source(badLater)))Check(o.Observe().Stage==Stage.Stopped&&o.Observe().MappedWorldIds==1&&o.Observe().MapWritesCompleted==1,"per-conversion rejection retains earlier token mapping");
  using(var o=Load(General()+Section(0,"-2147483648")))Check(o.Observe().Stage==Stage.Stopped&&o.Observe().Rules==1,"right conversion overflow occurs before invalid-left skip");
  foreach(var limit in new[]{new New_MomentumSpecifiedLimits(MaxRules:-1),new(MaxRules:257),new(MaxUniqueWorldIds:8193),new(MaxRangeLength:0),new(MaxRangeLength:8193),new(MaxMapWriteAttempts:262145),new(FailBeforeMapNodeRequest:8193)})Reject<ArgumentOutOfRangeException>(()=>Owner.New_Load(Source([]),limit),"NEW strict resource domain");
  string many=General();for(int i=0;i<257;i++)many+=Section(i,"");using(var o=Load(many)){Check(o.Observe().Stage==Stage.Stopped&&o.Observe().Rules==256&&o.Observe().Capacity==256,"actual256 rule cap before present next section");}
  Span<byte> section=stackalloc byte[64];foreach(int n in new[]{0,9,10,99,100,255,256}){int len=MomentumSpecifiedNumbers.SectionName(n,section);Check(Encoding.ASCII.GetString(section[..len])=="Specified_"+n.ToString(CultureInfo.InvariantCulture)&&section[len]==0,"bounded invariant section formatter");}
  var existing=new MomentumSpecifiedFaults{StopStage=Stage.MapBindingReturned,StopOccurrence=3};using(var o=Owner.Load(Source(A(General()+Section(0,"5")+Section(1,"5")+Section(2,"5"))),new(),existing))
  {Check(o.Observe().Rules==3&&o.TryGetWorldRuleIndex(5,out int index)&&index==1,"existing binding preserved before later overwrite");Check(o.MapForTest!.ReadAccounting().SuccessfulRequests==1,"duplicate keys retain actual unique node");}
 }
 static void FaultsAndLifetime()
 {
  foreach(int cleared in new[]{1,2,3})
  {
   var f=new MomentumSpecifiedFaults{StopStage=Stage.ClearTemporary,StopOccurrence=cleared,PoisonTemporary=true};using var o=Owner.Load(Source(A(General()+Section(0,"1"))),new(),f);
   for(int i=0;i<14;i++)Check(o.ObservePendingDword(i*4)==(i<Math.Min(cleared*6,14)?0:(int?)null),"partial construction knownness");
   if(cleared<3)Reject<InvalidOperationException>(()=>o.CopyPendingRule(),"partial constructor not concrete full rule");
  }
  foreach(Stage at in new[]{Stage.FallbackFirst,Stage.FallbackSecond,Stage.ReadWorldId,Stage.MapBindingReturned,Stage.StoreWorldIndex,Stage.NextSection})
  {
   var f=new MomentumSpecifiedFaults{StopStage=at};var o=Owner.Load(Source(A(General()+Section(0,"7,8"))),new(),f);Check(o.Observe().Stage==Stage.Stopped,"injected boundary stopped");
   if(at==Stage.FallbackFirst)Check(o.CopyPendingRule()![0]==101&&o.CopyPendingRule()![6]==0,"actual fallback first then second");
   if(at==Stage.FallbackSecond)Check(o.CopyPendingRule()![6]==201,"actual fallback second reached");
   if(at==Stage.ReadWorldId)Check(o.Observe().Rules==1&&o.Observe().MappedWorldIds==0&&o.Observe().SectionIndex==0,"append before WorldID query");
   Check(f.InputBytes!.All(x=>x==0),"input buffer always physically cleared");var rawTemp=f.InitialTemporary;var rawVec=o.VectorBackingForTest;var registry=o.MapForTest!;var entry=registry.Recovered_LowerBoundAt4d65dc(7) as Recovered_IdentityRegistry.Entry;
   var general=o.BorrowGeneralView();New_MomentumSpecifiedRuleView? view=o.Observe().Rules>0?o.BorrowRule(0):null;o.Dispose();o.Dispose();
   Check(f.WorldBytes is null||f.WorldBytes.All(x=>x==0),"held WorldID bytes physically cleared");Check(rawTemp is null||rawTemp.All(x=>x==0),"temporary physically cleared");Check(rawVec is null||rawVec.All(x=>x==0),"vector physically cleared");Check(registry.ReadAccounting().LiveNodes==0,"registry actual storage release");
   if(entry is not null)Reject<ObjectDisposedException>(()=>_ = entry.CurrentPair,"retained registry entry invalidated");
   Reject<ObjectDisposedException>(()=>general.CopyDwords(),"retained general invalidated");if(view is not null)Reject<ObjectDisposedException>(()=>view.CopyDwords(),"retained vector view invalidated");
   Reject<ObjectDisposedException>(()=>o.TryGetWorldRuleIndex(7,out _),"disposed world lookup");
  }
  var pendingDefault=new MomentumSpecifiedFaults{StopStage=Stage.MapBindingReturned,StopOccurrence=2};using(var o=Owner.Load(Source(A(General()+Section(0,"8")+Section(1,"9"))),new(),pendingDefault))
  {Check(o.Observe().Rules==2&&o.TryGetWorldRuleIndex(9,out var index)&&index==0,"new node default0 is held before later index assignment");}
  foreach(var point in new[]{(0,-1),(2,0),(2,6),(3,0),(4,-1),(1,0),(1,6)})
  {
   string text=General();for(int i=0;i<4;i++)text+=Section(i,(50+i).ToString());var f=new MomentumSpecifiedFaults{VectorStopPhase=point.Item1,VectorStopOrdinal=point.Item2};using var o=Owner.Load(Source(A(text)),new(),f);
   Check(o.Observe().Stage==Stage.Stopped,"vector fault stopped");Check(f.PendingBacking is null||f.PendingBacking.All(x=>x==0)||ReferenceEquals(f.PendingBacking,o.VectorBackingForTest),"unpublished growth array cleared");
   if(point.Item1==3)Check(o.Observe().Rules==1&&o.TryGetWorldRuleIndex(50,out _),"growth copy failure preserves prior vector/map");
   if(point.Item1==1)Check(o.Observe().Rules==3&&o.Observe().Capacity==4,"in-capacity append failure retains count");
  }
 }
 static void VectorOrder()
 {
  int[] first=Enumerable.Range(1,14).ToArray(),second=Enumerable.Range(101,14).ToArray();
  foreach(var point in new[]{(2,6),(3,0),(4,-1)})
  {
   var v=new MomentumSpecifiedVector();v.Append(first,256,null);int[] old=v.BackingForTest!;var f=new MomentumSpecifiedFaults{VectorStopPhase=point.Item1,VectorStopOrdinal=point.Item2};
   Reject<MomentumSpecifiedInjectedFailure>(()=>v.Append(second,256,f),"actual growth fault boundary");
   Check(v.Count==1&&v.Capacity==1&&ReferenceEquals(v.BackingForTest,old)&&old.SequenceEqual(first),"old vector remains published on failed growth");
   Check(f.PendingBacking!.All(x=>x==0),"failed pending allocation actually cleared");
   Check(f.VectorSnapshot!.Skip(14).SequenceEqual(second),"new appended record copied before old prefix");
   for(int i=0;i<14;i++)Check(f.VectorSnapshot![i]==(point.Item1==2?0:point.Item1==3?(i<2?first[i]:0):first[i]),"exact old-prefix copy stage");
   v.Dispose();Check(v.BackingForTest is null&&old.All(x=>x==0),"direct vector owner clear/drop");
  }
  var ok=new MomentumSpecifiedVector();ok.Append(first,256,null);var oldOk=ok.BackingForTest!;ok.Append(second,256,null);Check(oldOk.All(x=>x==0)&&!ReferenceEquals(ok.BackingForTest,oldOk),"successful growth physically clears old backing");Check(ok.Copy(0).SequenceEqual(first)&&ok.Copy(1).SequenceEqual(second),"committed copies retained");ok.Dispose();Check(ok.BackingForTest is null,"direct disposal drops backing");
 }
 static void Real(string settings,string report)
 {
  byte[] input=File.ReadAllBytes(settings);Check(Sha(input)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package hash");var pak=new Recovered_KapkArchive(input);byte[] iniBytes=pak.Read("\\settings\\player\\momentum.ini"u8);Check(Sha(iniBytes)=="9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e","original INI hash");
  var parsed=new Dictionary<string,Dictionary<string,string>>();string current="";
  foreach(string line in Encoding.ASCII.GetString(iniBytes).Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries))
  {if(line.StartsWith('[')){current=line;parsed.TryAdd(current,new());}else if(line.Contains('=')&&parsed.ContainsKey(current)){int p=line.IndexOf('=');parsed[current][line[..p]]=line[(p+1)..];}}
  var expected=new Dictionary<int,int>();var rules=new List<int[]>();for(int n=0;n<16;n++)
  {
   var fields=parsed[$"[Specified_{n}]"];int[] row=new int[14];for(int i=0;i<8;i++){var pieces=fields[Keys[i]].Split(',');row[i<6?i:i+6]=int.Parse(pieces[0],CultureInfo.InvariantCulture);if(i<6)row[i+6]=int.Parse(pieces[1],CultureInfo.InvariantCulture);}rules.Add(row);
   foreach(string token in fields["WorldID"].Split(',',StringSplitOptions.RemoveEmptyEntries)){var pair=token.Split('-');int first=int.Parse(pair[0],CultureInfo.InvariantCulture),last=pair.Length==1?first:int.Parse(pair[1],CultureInfo.InvariantCulture);for(int id=first;id<=last;id++)expected[id]=n;}
  }
  var source=new Recovered_GsFileSource(new[]{new Recovered_PakMount(0,"original-settings_s.pak",pak)},[]);long start=GC.GetAllocatedBytesForCurrentThread();using var owner=Owner.New_Load(source);long allocated=GC.GetAllocatedBytesForCurrentThread()-start;var status=owner.Observe();
  Check(status.Stage==Stage.LoopEnded&&status.SectionIndex==16&&status.Rules==16&&status.Capacity==16,"real original-order loop completed");Check(status.MappedWorldIds==464&&status.MapWritesCompleted==464&&expected.Count==464,"real 464 actual bindings");
  for(int n=0;n<16;n++)for(int j=0;j<14;j++)Check(owner.ReadRuleDword(n,j*4)==rules[n][j],"complete original vector result");
  foreach(var row in expected)Check(owner.TryGetWorldRuleIndex(row.Key,out int index)&&index==row.Value,"complete original map result");
  Check(!owner.TryGetWorldRuleIndex(700,out _),"unmapped ID remains absent");var copy=owner.CopyRule(0);copy[0]=9999;Check(owner.ReadRuleDword(0,0)==rules[0][0],"defensive actual rule copy");
  File.WriteAllText(report,JsonSerializer.Serialize(new{schemaVersion=1,InputSha256=Sha(iniBytes),RuleDwords=Enumerable.Range(0,16).Select(owner.CopyRule).ToArray(),Bindings=expected.OrderBy(x=>x.Key).Select(x=>new{Id=x.Key,ActualIndex=Get(owner,x.Key)}).ToArray(),WholeNativeLoaderCompleted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
  Console.WriteLine($"Real input: 16 rules / 464 mappings, NEW allocated bytes for file+INI+General+vector+registry={allocated}; no Player pool");
 }
 static int Get(Owner o,int id){if(!o.TryGetWorldRuleIndex(id,out int x))throw new Exception("missing actual map binding");return x;}
 static void Main(string[] args){if(args.Length!=2)throw new ArgumentException("settings_s.pak and output report required");Synthetic();MoreBoundaries();FaultsAndLifetime();VectorOrder();Real(args[0],args[1]);Console.WriteLine($"PASS: {checks} assertions; actual original-order Specified vector and world map; NEW registry profile");}
}
