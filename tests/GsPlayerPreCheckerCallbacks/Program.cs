using System.Text.Json;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
var passed=new List<string>();
void Check(bool v,string n){if(!v)throw new Exception(n);passed.Add(n);}
void Throws(Action a,string n){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){passed.Add(n);return;}throw new Exception(n);}
Fixture F(int capacity=8)=>new(capacity);
var f=F();f.Frame=16200;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerCalls==0&&f.OwnerReads==0&&f.Stamp==0,"strict equality 16200 returns before owner");
f=F();f.Frame=16201;f.AfterResolve=()=>f.Frame=17000;f.Callback.Run51ec10(Fixture.M);Check(f.Global.ManagedCount==1&&ReferenceEquals(f.Global.Recovered_FirstAt4f23a8(),f.Node)&&f.Stamp==17000,"16201 actual enqueue and fresh post-queue frame");Check(f.OwnerReads==6,"owner pointer freshly reloaded six times");Check(f.PlayerIndices.SequenceEqual(new[]{1})&&f.NpcCalls==0,"owner178 gate is index test not NPC resolution");
f=F();f.Frame=5;f.Stamp=uint.MaxValue;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerCalls==0&&f.Stamp==uint.MaxValue,"uint wrap to small difference skips");
f=F();f.Frame=1;f.Stamp=uint.MaxValue-16200;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerCalls==1&&f.Stamp==1,"uint wrap beyond threshold attempts");
f=F();f.Frame=0x80000000;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerCalls==1,"unsigned high-bit delta remains eligible");
f=F();f.Owner=0;f.Callback.Run51ec10(Fixture.M);Check(f.OwnerReads==1&&f.PlayerCalls==0&&f.Stamp==0,"null owner lazy exit");
foreach(uint bad in new[]{0u,uint.MaxValue})
{
 f=F();f.Set(Fixture.P+0x178,bad);f.Callback.Run51ec10(Fixture.M);Check(f.OwnerReads==2&&f.PlayerCalls==0,"signed owner178 <=0 exit "+bad);
 f=F();f.Set(Fixture.P+0x0c,bad);f.Callback.Run51ec10(Fixture.M);Check(f.OwnerReads==3&&f.PlayerCalls==0,"signed Player index <=0 exit "+bad);
}
f=F();f.Set(Fixture.P+0x8720c,0x10);f.Callback.Run51ec10(Fixture.M);Check(f.OwnerReads==4&&f.PlayerCalls==0,"flag10 stops before flag40");
f=F();f.Set(Fixture.P+0x8720c,0x40);f.Callback.Run51ec10(Fixture.M);Check(f.OwnerReads==5&&f.PlayerCalls==0,"flag40 stops before fresh index");
f=F();f.OwnerTape=new(new[]{Fixture.P,Fixture.Q,Fixture.P,Fixture.P,Fixture.P,Fixture.Q});f.Set(Fixture.Q+0x178,3);f.Set(Fixture.Q+0x0c,2);f.PlayerResult=Fixture.Q;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerIndices.Single()==2&&ReferenceEquals(f.Global.Recovered_FirstAt4f23a8(),f.OtherNode),"changed owner pointer controls each reached field and final player index");
f=F();f.ReadTapes[Fixture.P+0x0c]=new(new[]{1u,uint.MaxValue});f.PlayerResult=0;f.Callback.Run51ec10(Fixture.M);Check(f.PlayerIndices.Single()==-1&&f.Stamp==16201,"fresh final index is not revalidated by invented gate");
f=F();f.PlayerResult=0;f.AfterResolve=()=>f.Frame=18000;f.Callback.Run51ec10(Fixture.M);Check(f.Global.ManagedCount==0&&f.Stamp==18000,"normal null-player queue failure still stores fresh frame");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.AfterLog=()=>f.Frame=19000;f.Callback.Run51ec10(Fixture.M);Check(f.LogCalls==1&&f.Stamp==19000&&f.Global.ManagedCount==1,"already linked diagnostic normal failure still updates frame");Check(f.Diagnostic==(4,0x1361c32UL,Fixture.P+0x380,Fixture.N+0xac),"source diagnostic exact level format and string addresses");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.NpcResult=0;f.Callback.Run51ec10(Fixture.M);Check(f.Diagnostic.Item4==0x1361c30,"null NPC diagnostic uses source question-mark literal");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.ReadTapes[Fixture.P+0x178]=new(new[]{1u,1u,7u});f.Callback.Run51ec10(Fixture.M);Check(f.NpcIndices.Single()==7,"diagnostic NPC index has fresh second load");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.ReadTapes[Fixture.P+0x178]=new(new[]{1u,0u});f.Callback.Run51ec10(Fixture.M);Check(f.NpcCalls==0&&f.Diagnostic.Item4==0x1361c30,"diagnostic nonpositive NPC index skips resolver");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.ThrowLog=true;Throws(()=>f.Callback.Run51ec10(Fixture.M),"diagnostic throw propagates");Check(f.Stamp==0&&f.FrameReads==1,"diagnostic exception prevents fresh-frame read/store");
f=F();f.ThrowPlayer=true;Throws(()=>f.Callback.Run51ec10(Fixture.M),"pool unavailable stops explicitly");Check(f.Stamp==0&&f.FrameReads==1,"pool failure no timestamp write");
f=F();f.Callback.Run4e7024(Fixture.P);Check(f.Local.ManagedCount==1&&ReferenceEquals(f.Local.Recovered_FirstAt4f23a8(),f.Node)&&f.Flag==0,"detached node inserted in actual local5f70");Check(f.FlagReads==0,"detached path does not read5fc4");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.Flag=0;f.Callback.Run4e7024(Fixture.P);Check(f.Global.ManagedCount==1&&f.Local.ManagedCount==0&&f.Writes.Count==0,"linked zero returns with no writes or migration");
f=F();f.Global.Recovered_AppendAt4d4810(f.Node);f.Flag=9;f.Callback.Run4e7024(Fixture.P);Check(f.Global.ManagedCount==0&&f.Local.ManagedCount==1&&f.Flag==0&&ReferenceEquals(f.Node.ManagedOwner,f.Local),"linked nonzero unlinks clears reappends same identity");
f=F();f.Local.Recovered_AppendAt4d4810(f.Node);f.Local.Recovered_AppendAt4d4810(f.OtherNode);f.Flag=1;f.Callback.Run4e7024(Fixture.P);Check(f.Local.ManagedCopyMembers().SequenceEqual(new[]{f.OtherNode,f.Node}),"same-list nonempty migration moves node to tail");
f=F(0);f.Global.Recovered_AppendAt4d4810(f.Node);f.Flag=3;Throws(()=>f.Callback.Run4e7024(Fixture.P),"target list budget rejects outside safety domain");Check(f.Flag==0&&f.Node.ManagedOwner is null&&f.Global.ManagedCount==0,"list rejection preserves committed unlink and flag clear");
f=F();var missing=new Recovered_PlayerPreCheckerCallbacks(f,f,new New_PlayerQueueObjects(Array.Empty<KeyValuePair<ulong,Recovered_KNode>>(),Array.Empty<KeyValuePair<ulong,Recovered_DualSentinelList>>()));Throws(()=>missing.Run4e7024(Fixture.P),"unknown node mapping refuses");
f=F();var onlyNode=new Recovered_PlayerPreCheckerCallbacks(f,f,new New_PlayerQueueObjects(new[]{new KeyValuePair<ulong,Recovered_KNode>(Fixture.P+0x5fa0,f.Node)},Array.Empty<KeyValuePair<ulong,Recovered_DualSentinelList>>()));f.Flag=4;Throws(()=>onlyNode.Run4e7024(Fixture.P),"unknown list mapping refuses after reached clear");Check(f.Flag==0&&f.Node.ManagedOwner is null,"missing list no fabricated insertion or rollback");
f=F();Throws(()=>new New_PlayerQueueObjects(new[]{new KeyValuePair<ulong,Recovered_KNode>(1,f.Node),new KeyValuePair<ulong,Recovered_KNode>(2,f.Node)},Array.Empty<KeyValuePair<ulong,Recovered_DualSentinelList>>()),"node alias mapping rejected");
Throws(()=>new New_PlayerQueueObjects(Array.Empty<KeyValuePair<ulong,Recovered_KNode>>(),new[]{new KeyValuePair<ulong,Recovered_DualSentinelList>(1,f.Local),new KeyValuePair<ulong,Recovered_DualSentinelList>(2,f.Local)}),"list alias mapping rejected");
Throws(()=>new New_PlayerQueueObjects(new[]{new KeyValuePair<ulong,Recovered_KNode>(1,f.Local.HeadAt00)},Array.Empty<KeyValuePair<ulong,Recovered_DualSentinelList>>()),"sentinel cannot impersonate Player node");
f=F();f.Global.Recovered_AppendAt4d4810(f.OtherNode);f.Callback.Run51ec10(Fixture.M);Check(f.Global.ManagedCopyMembers().SequenceEqual(new[]{f.OtherNode,f.Node}),"save queue nonempty append order");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=passed.Count,passed,scope="actual recovered list primitives plus isolated callbacks; strict fixture providers; no GS execution, Host, persistence, or HP85"}));

sealed class Fixture:IExternal_PlayerCallbackMemory,IExternal_PlayerCallbackBoundaries
{
 public const ulong P=0x100000,Q=0x200000,G=0x400000,PlayerPool=0x800000,NpcPool=0x900000,N=0xa00000,M=P+0x47120;
 readonly Dictionary<ulong,uint> words=new();readonly Dictionary<ulong,ulong> longs=new();
 public readonly Dictionary<ulong,Queue<uint>> ReadTapes=new();public Queue<ulong>? OwnerTape;
 public uint Frame=16201;public ulong Owner=P,PlayerResult=P,NpcResult=N;
 public int PlayerCalls,NpcCalls,LogCalls,OwnerReads,FrameReads,FlagReads;public bool ThrowPlayer,ThrowLog;
 public readonly List<int> PlayerIndices=new(),NpcIndices=new();public readonly List<(ulong,uint)> Writes=new();
 public (int,ulong,ulong,ulong) Diagnostic;public Action? AfterResolve,AfterLog;
 public readonly Recovered_KNode Node=Recovered_KNode.Recovered_ConstructAt4b9cc6(),OtherNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
 public readonly Recovered_DualSentinelList Global=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();public readonly Recovered_DualSentinelList Local;
 public readonly Recovered_PlayerPreCheckerCallbacks Callback;
 public Fixture(int capacity){Local=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);words[M+0x40008]=0;words[P+0x178]=1;words[P+0xc]=1;words[P+0x8720c]=0;words[P+0x5fc4]=7;
 longs[Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot]=G;longs[G+0x12a9e0]=PlayerPool;longs[G+0x12a9e8]=NpcPool;
 Callback=new(this,this,new New_PlayerQueueObjects(new[]{new KeyValuePair<ulong,Recovered_KNode>(P+0x5fa0,Node),new KeyValuePair<ulong,Recovered_KNode>(Q+0x5fa0,OtherNode)},new[]{new KeyValuePair<ulong,Recovered_DualSentinelList>(G+0x130a38,Global),new KeyValuePair<ulong,Recovered_DualSentinelList>(P+0x5f70,Local)}));}
 public uint Stamp{get=>words[M+0x40008];set=>words[M+0x40008]=value;}public uint Flag{get=>words[P+0x5fc4];set=>words[P+0x5fc4]=value;}
 public void Set(ulong a,uint v)=>words[a]=v;
 public uint Read32(ulong a){if(a==G+0x1c){FrameReads++;return Frame;}if(a==P+0x5fc4)FlagReads++;if(ReadTapes.TryGetValue(a,out var tape))return tape.Dequeue();return words.TryGetValue(a,out var v)?v:throw new InvalidOperationException("unknown DWORD "+a.ToString("x"));}
 public ulong Read64(ulong a){if(a==M+0x40010){OwnerReads++;return OwnerTape?.Dequeue()??Owner;}return longs.TryGetValue(a,out var v)?v:throw new InvalidOperationException("unknown QWORD "+a.ToString("x"));}
 public void Write32(ulong a,uint v){Writes.Add((a,v));words[a]=v;}
 public ulong ResolvePlayer4d4f3c(ulong pool,int index){if(pool!=PlayerPool)throw new Exception("wrong PLAYER pool");PlayerCalls++;PlayerIndices.Add(index);if(ThrowPlayer)throw new InvalidOperationException("unavailable PLAYER provider");AfterResolve?.Invoke();return PlayerResult;}
 public ulong ResolveNpc4bb42e(ulong pool,int index){if(pool!=NpcPool)throw new Exception("wrong NPC pool");NpcCalls++;NpcIndices.Add(index);return NpcResult;}
 public void LogF6029c(int level,ulong format,ulong playerString,ulong npcString){LogCalls++;Diagnostic=(level,format,playerString,npcString);if(ThrowLog)throw new InvalidOperationException("diagnostic fault");AfterLog?.Invoke();}
}
