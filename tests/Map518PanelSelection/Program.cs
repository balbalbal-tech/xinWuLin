using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(bool ok) { checks++; if(!ok) throw new Exception($"check {checks}"); }
// Compile the retained original source unchanged; stubs capture calls, not a real network.
var original=NpcPanelCache.Instance;
original.AddButton("first",900);original.AddButton("second",-4);
Check(original.btnList[0].order==900 && original.btnList[1].order==-4);
NpcPanelCache.Reply(1);
Check(GameSession.Instance.Last.Opcode==240 && (int)GameSession.Instance.Last.Values[0]==1);
NpcPanelCache.Reply(0,"sample");
Check(GameSession.Instance.Last.Values.Count==2 && (int)GameSession.Instance.Last.Values[0]==0 && (string)GameSession.Instance.Last.Values[1]=="sample");
original.Reset();Check(original.btnList.Count==0 && original.name==null && original.msg==null);
var guard=new NewMobilePanelSelection();
var a=guard.Replace(46875,2);
Check(!guard.TryConsume(a,4379,1,out _)); // Runtime handle must not be substituted by prototype.
Check(!guard.TryConsume(a,46875,-1,out _));Check(!guard.TryConsume(a,46875,2,out _));
Check(!guard.TryConsume(a,46875,900,out _)); // Display order is not received ordinal.
Check(guard.TryConsume(a,46875,1,out var ordinal)&&ordinal==1);
Check(!guard.TryConsume(a,46875,1,out _));
a=guard.Replace(46875,2);var b=guard.Replace(46875,2);
Check(!guard.TryConsume(a,46875,0,out _));Check(guard.TryConsume(b,46875,0,out _));
a=guard.Replace(46875,1);guard.Invalidate();Check(!guard.TryConsume(a,46875,0,out _));
a=guard.Replace(46875,0);Check(!guard.TryConsume(a,46875,0,out _));
foreach(var n in new[]{-1,257}) { a=guard.Replace(46875,1);try {guard.Replace(46875,n);throw new Exception("accepted invalid count");}catch(ArgumentOutOfRangeException) {checks++;}Check(!guard.TryConsume(a,46875,0,out _)); }
a=guard.Replace(46875,1);try {guard.Replace(0,1);throw new Exception("zero npc");}catch(ArgumentOutOfRangeException){checks++;}Check(!guard.TryConsume(a,46875,0,out _));
for(int i=0;i<256;i++){a=guard.Replace(123,256);Check(guard.TryConsume(a,123,i,out ordinal)&&ordinal==i);}
Console.WriteLine($"PASS {checks} checks; original client cache source only; no network, authorization, or map opening");
public class ComponentBase {public virtual bool Reset()=>true;}
public class MapState {public static MapState Instance=new(); public T GetComponent<T>() where T:new()=>new();}
public class NetBuffer {}
public class NetPacket {public int Opcode;public List<object> Values=new();public static NetPacket New(int op)=>new(){Opcode=op};public void Write(int v)=>Values.Add(v);public void Write(string v)=>Values.Add(v);}
public class GameSession {public static GameSession Instance=new();public NetPacket Last;public void AsyncRPCInvoke(NetPacket p,Action<NetBuffer,bool> cb,float timeout){Last=p;cb(new(),true);}}
