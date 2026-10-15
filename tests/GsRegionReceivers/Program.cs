using Jianxia2.Server.GS.RegionReceivers;
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
var f=new Fixture();var budget=new RegionReceiverBudget(4);
Recovered_RegionReceiverOrder.VisitNeighborhood(f,0,f.Source,budget,f,f,f);
Check(string.Join(',',f.Sent)=="p2,a4,p5","filtered nodes consume shared budget; negative-link self and aux qualify");
Check(budget.Remaining==0,"one shared budget");
Check(f.Events.IndexOf("sendp2")<f.Events.IndexOf("next2"),"broadcast next after callback");
Check(!f.Events.Contains("flag2"),"negative link skips flag getter, self still qualifies");
Check(f.Events.Contains("first2:OrdinaryAtC8")&&f.Events.Contains("first2:AuxiliaryAtF8"),"empty budget still reads neighbor heads");
Check(f.NeighborReads[0]==2&&f.NeighborReads[1]==2&&f.NeighborReads.Skip(2).All(x=>x==1),"fresh second neighbor reads and negative skip");
f=new Fixture();f.ThrowSend=true;budget=new(8);bool failed=false;
try{Recovered_RegionReceiverOrder.VisitRegion(f.Regions[0],f.Source,budget,f,f);}catch(InvalidOperationException){failed=true;}
Check(failed&&budget.Remaining==7,"send exception preserves prior filtered decrement but not throwing node decrement");
Check(!f.Events.Contains("next2")&&!f.Events.Contains("first0:AuxiliaryAtF8"),"send exception stops exact prefix");
f=new Fixture();budget=new(0);Recovered_RegionReceiverOrder.VisitRegion(f.Regions[0],f.Source,budget,f,f);
Check(f.Events.SequenceEqual(new[]{"first0:OrdinaryAtC8","first0:AuxiliaryAtF8"}),"zero budget no pool/field reads");
f=new Fixture();var times=new List<long>();
Recovered_RegionReceiverOrder.VisitPlayerStage(f.Regions[0],f,()=>{f.Events.Add("time");return -1;},(player,time)=>{times.Add(time);f.Events.Add("update"+((Node)player).Index);});
Check(times.SequenceEqual(new long[]{-1,-1}),"one signed64 wall time shared by Player stage");
Check(f.Events[0]=="time"&&f.Events.IndexOf("next1")<f.Events.IndexOf("resolve1")&&f.Events.IndexOf("next2")<f.Events.IndexOf("update2"),"Player stage next before lookup/update");
f=new Fixture();f.NeighborSecond=2;budget=new(9);Recovered_RegionReceiverOrder.VisitNeighborhood(f,0,f.Source,budget,f,f,f);
Check(!f.Sent.Contains("p5"),"second neighbor value used, not cached first");
Console.WriteLine($"PASS {checks} region order/prefix checks");

sealed class Node(int index,int link,object npc,bool flag=false,int enabled=1)
{public int Index=index,Link=link,Enabled=enabled;public object Npc=npc;public bool Flag=flag;public Node? Next;}
sealed class Region(int index,Node? ordinary=null,Node? auxiliary=null)
{public int Index=index;public Node? Ordinary=ordinary,Auxiliary=auxiliary;}
sealed class Fixture:IRegionReceiverTopology,IRegionReceiverFields,IRegionReceiverDispatch
{
 public object Source=new();public Region[] Regions;public Dictionary<int,Node> Nodes=new();
 public List<string> Events=new(),Sent=new();public int[] NeighborReads=new int[8];public bool ThrowSend;public int NeighborSecond=1;
 public Fixture(){var one=new Node(1,3,new(),true);var two=new Node(2,-1,Source);one.Next=two;var four=new Node(4,0,new());var five=new Node(5,4,new());Nodes.Add(1,one);Nodes.Add(2,two);Nodes.Add(4,four);Nodes.Add(5,five);Regions=[new(0,one,four),new(1,five),new(2)];}
 public object ReadRegionArray(object world){Events.Add("array");return Regions;}
 public object ResolveRegion(object array,int index){Events.Add("region"+index);return((Region[])array)[index];}
 public int ReadNeighborIndexAt128(object region,int ordinal){NeighborReads[ordinal]++;if(ordinal==0)return NeighborReads[ordinal]==1?1:NeighborSecond;return ordinal==1?2:-1;}
 public object? First(object region,RegionReceiverChain chain){var r=(Region)region;Events.Add($"first{r.Index}:{chain}");return chain==RegionReceiverChain.OrdinaryAtC8?r.Ordinary:r.Auxiliary;}
 public object? Next(object node){var n=(Node)node;Events.Add("next"+n.Index);return n.Next;}
 public int ReadIndexAt18(object node){Events.Add("index"+((Node)node).Index);return((Node)node).Index;}
 public object ResolvePlayer(int index){Events.Add("resolve"+index);return Nodes[index];}
 public object? ResolvePlayerNpcAt178(object player)=>((Node)player).Npc;
 public int ReadPlayerLinkAt2FC(object player)=>((Node)player).Link;
 public bool PlayerHasFlag4(object player){Events.Add("flag"+((Node)player).Index);return((Node)player).Flag;}
 public object ResolveAuxiliary(int index)=>Nodes[index];
 public int ReadAuxiliaryLinkAt150(object auxiliary)=>((Node)auxiliary).Link;
 public int ReadAuxiliaryEnabledAt198(object auxiliary)=>((Node)auxiliary).Enabled;
 public void ModifyAndSendOrdinary(object player,object? npc,object source){var n=(Node)player;Events.Add("sendp"+n.Index);if(ThrowSend)throw new InvalidOperationException("sender");Sent.Add("p"+n.Index);}
 public void SendAuxiliary(object auxiliary){Sent.Add("a"+((Node)auxiliary).Index);}
}
