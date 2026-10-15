using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.RegionReceivers;
using Jianxia2.Server.GS.RegionMigration;
int checks=0;
void Check(bool ok){if(!ok)throw new Exception("migration assertion");checks++;}
var f=new Fields();
f.Old.Recovered_AppendAt4d4810(f.NpcNode.Node);f.NpcNode.Count=1;
Recovered_RegionMigration.MoveNpc(f.Old,0,f.New,1,1,f);
Check(f.Old.ManagedCount==0&&f.New.ManagedCount==1&&f.NpcNode.Count==1);
Check(f.Region==1&&string.Join(",",f.Events)=="reset,reduce,region:-1,increase,region:1");
var g=new Fields();g.Old.Recovered_AppendAt4d4810(g.Player.Node);g.Player.Count=1;
Recovered_RegionMigration.MoveReceiver(g,g.Old,0,g.New,1,2,g,g);
Check(g.Old.ManagedCount==0&&g.New.ManagedCount==1&&g.Player.Count==1);
Check(string.Join(",",g.Events)=="reduce,frame,increase,frame");
var h=new Fields();h.Old.Recovered_AppendAt4d4810(h.NpcNode.Node);h.NpcNode.Count=1;h.ThrowReduce=true;
try{Recovered_RegionMigration.MoveNpc(h.Old,0,h.New,1,1,h);throw new Exception("expected fault");}catch(ApplicationException){}
Check(h.Old.ManagedCount==0&&h.New.ManagedCount==0&&h.NpcNode.Count==0&&h.Region==0);
try{Recovered_RegionMigration.MoveNpc(h.Old,0,h.New,-2,1,h);throw new Exception("expected reject");}catch(ArgumentOutOfRangeException){}
Check(string.Join(",",h.Events)=="reset,reduce");
Console.WriteLine($"PASS {checks} migration checks");
sealed class MigrationNode : IRegionMigrationNode {
 public Recovered_KNode Node {get;}=Recovered_KNode.Recovered_ConstructAt4b9cc6();
 public int Count;public int ReadCount()=>Count;public void WriteCount(int c)=>Count=c;
}
sealed class Fields:IRegionMigrationFields,IRegionMigrationNpc,IRegionReceiverTopology {
 public Recovered_DualSentinelList Old=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(),New=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
 public MigrationNode NpcNode=new(),Player=new();public List<string> Events=[];public int Region;public bool ThrowReduce;
 public int ReadNpcPoolLimit()=>3;public IRegionMigrationNpc ResolveNpc(int i)=>this;
 public IRegionMigrationNode ResolvePlayerNodeAt5F48(int i)=>Player;
 public Recovered_DualSentinelList ReadList(object r,int o)=>(Recovered_DualSentinelList)r;
 public void IncreaseActiveAt5D6E20(object r)=>Events.Add("increase");
 public void ReduceActiveAt5D6E60(object r){Events.Add("reduce");if(ThrowReduce)throw new ApplicationException();}
 public int ReadWorldAtABC(object w)=>1;public int ReadGlobalFrameAt24()=>7;public void WriteWorldAtABC(object w,int f)=>Events.Add("frame");
 public void ReportReceiverAttachFailure(int r,int p)=>throw new Exception("unexpected attachment failure");
 public IRegionMigrationNode MembershipAtF0=>NpcNode;public int ReadKindAt15C()=>1;public byte ReadActivationFlagAt1924()=>1;
 public void WriteRegionAt7C(int i){Region=i;Events.Add("region:"+i);}public void ResetAt5FFC3E(int a,int b)=>Events.Add("reset");
 public object ReadRegionArray(object w)=>this;public object ResolveRegion(object a,int i)=>i==0?Old:New;public int ReadNeighborIndexAt128(object r,int o)=>-1;
}
