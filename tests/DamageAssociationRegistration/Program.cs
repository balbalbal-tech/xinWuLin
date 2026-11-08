using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var classes=new DamageAssociationClasses();int key=unchecked((int)classes.AssignReached94ca38(Convert.FromHexString("b4f3bbc6b7e4"),0));C(unchecked((uint)key)==0x96c53d2a); // original duplicated 大黄蜂 row
var list=new DamageAssociationList();var trace=new List<string>();var source=new Identity(trace);var npc=new Npc(trace,list);var registration=new DamageAssociationRegistration();byte[] prior=Enumerable.Repeat((byte)0xaa,84).ToArray();byte[] payload=Enumerable.Range(1,68).Select(x=>(byte)x).ToArray();
registration.RunReached94f49e(npc,source,list,key,65535,255,prior,payload);
C(registration.BoundBefore94f5b7&&!registration.Faulted&&list.ReadCount52cf82()==1);C(string.Join(",",trace)=="npc-index,npc-uid,source-index,E8,source-uid,EC");
byte[] entry=list.SnapshotEntry(0);C(BinaryPrimitives.ReadInt32LittleEndian(entry)==7);C(BinaryPrimitives.ReadInt32LittleEndian(entry.AsSpan(4))==123);C(entry[15]==0xaa&&entry[14]==255&&BinaryPrimitives.ReadUInt16LittleEndian(entry.AsSpan(12))==65535);C(entry.AsSpan(16).SequenceEqual(payload));prior[15]=0;payload[0]=0;C(list.SnapshotEntry(0)[15]==0xaa&&list.SnapshotEntry(0)[16]==1);
// The exact appended vector is consumed by the existing held-damage executor.
var o=new DamageCountedScaling(101);var empty=new Empty();o.RunReached5ca10c(empty);o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);o.ContinueAt5ca8d1(empty);o.ContinueNonNullHeldAt5caa7b(list,_=>100,classes.Read5d716e,index=>{C(index==7);return npc;},(_,p,_)=>C(p[9]==2));C(npc.Hp==899&&o.Amount==0&&o.ReachedTeamDistribution);
var brokenList=new DamageAssociationList();var broken=new Npc(new(),brokenList){ThrowOnEc=true};var fault=new DamageAssociationRegistration();try{fault.RunReached94f49e(broken,new Identity(new()),brokenList,key,1,1,new byte[84],new byte[68]);}catch(ApplicationException){}
C(fault.Faulted&&fault.Appended&&!fault.BoundBefore94f5b7&&brokenList.ReadCount52cf82()==1&&broken.OwnerIndex==19);
try{fault.RunReached94f49e(broken,source,brokenList,key,1,1,new byte[84],new byte[68]);throw new Exception();}catch(InvalidOperationException){checks++;}
Console.WriteLine($"PASS {checks}; reached append→binding→original-class held damage, synthetic pool/HP, no Host");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int i,int v,int m)=>throw new Exception();}
sealed class Identity(List<string> trace):IAssociationNpcIdentity{public int ReadIndex4d48bc(){trace.Add("source-index");return 19;}public int ReadIdentity4b9eca(){trace.Add("source-uid");return 456;}}
sealed class Npc(List<string> trace,DamageAssociationList list):IAssociationNewNpc,IHeldDamageNpc
{
 public int Hp=1000,OwnerIndex;public bool ThrowOnEc;
 public int ReadIndex4d48bc(){trace.Add("npc-index");return 7;}public int ReadIdentity4b9eca(){trace.Add("npc-uid");return 123;}
 public void WriteOwnerIndexE8(int v){if(list.ReadCount52cf82()!=1)throw new Exception("binding before append");trace.Add("E8");OwnerIndex=v;}
 public void WriteOwnerIdentityEc(int v){trace.Add("EC");if(ThrowOnEc)throw new ApplicationException();if(v!=456)throw new Exception();}
 public void Write60abe0(int a,int v,int m){if(a!=2||m!=1)throw new Exception();Hp+=v;}
}
