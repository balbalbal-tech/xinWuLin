using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void C(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
C(DamageNpcNotificationResolution.Resolve64a1ae(null,_=>throw new Exception()) is null);
var trace=new List<string>();C(DamageNpcNotificationResolution.Resolve64a1ae(new Unsupported(trace),_=>throw new Exception()) is null);C(string.Join(",",trace)=="v8,v10");
foreach(bool playerBranch in new[]{false,true})foreach(bool ownerExists in new[]{false,true})
{
 trace.Clear();var player=new Player(trace);var npc=new Npc(trace){Owner=ownerExists?player:null};INotificationRootObject root=playerBranch?player:npc;
 var result=DamageNpcNotificationResolution.BuildBody64a1ae(root,index=>{C(index==7);trace.Add("lookup");return npc;},_=>new World(),0x123,0x456);
 C(result is {Complete:true});byte[] b=result!.Snapshot();C(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(1))==321);C((BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(13))&8)==(playerBranch||ownerExists?8:0));
 // A player original argument leaves coordinates untouched in640600, even though
 // resolved NPC has valid region coordinates. NPC original uses its own positions.
 C(BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(5))==(playerBranch?unchecked(0x123+(0x456<<24)):unchecked(100+(200<<24))));
 if(playerBranch)C(!trace.Contains("npc-owner")&&!trace.Contains("player-v10"));else C(trace.Contains("npc-owner"));
}
try{DamageNpcNotificationResolution.Resolve64a1ae(new Player(new()),_=>null);throw new Exception();}catch(NotSupportedException){checks++;}
Console.WriteLine($"PASS {checks}; original player/NPC branch resolution→same object coordinate/state body; no live pool or delivery");
sealed class Unsupported(List<string> t):INotificationRootObject{public int Virtual8(){t.Add("v8");return 0;}public int Virtual10(){t.Add("v10");return 0;}}
sealed class Player(List<string>t):INotificationPlayerObject{public int Virtual8(){t.Add("player-v8");return 2;}public int Virtual10(){t.Add("player-v10");return 0;}public int ReadNpcIndex178()=>7;public int Flag4d49b8(int m)=>1;public bool IsNpcVirtual10()=>false;public int ReadField(int o)=>throw new Exception();}
sealed class Npc(List<string>t):INotificationNpcObject
{
 public INotificationPlayerObject?Owner;public int Virtual8()=>0;public int Virtual10()=>1;public int Query4b9eee()=>1;public INotificationPlayerObject?Resolve5ffb94(){t.Add("npc-owner");return Owner;}
 public int ReadIndex4d48bc()=>7;public int ReadIdentity4b9eca()=>321;public bool IsNpcVirtual10()=>true;public int ReadField(int o)=>0;
 public int Attribute4d483a(int i)=>0;public byte ReadDirection94()=>0;public int Flag4d48e2(int m)=>0;public void SetFlag5a9398(int m,int v)=>throw new Exception();public int State4d4906(int s)=>0;public int ReadAction133c()=>0;public int Query5cdbf8()=>0;public int Query5d0d24()=>0;
}
sealed class World:IDamagePositionWorld{public int ReadRegionCount28()=>1;public int ReadRegionOrigin(int r,int o)=>o==0x168?100:200;}
