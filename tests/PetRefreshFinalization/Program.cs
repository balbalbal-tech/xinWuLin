using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
foreach(int a in new[]{int.MinValue,-1,0,10,int.MaxValue})foreach(int b in new[]{int.MinValue,-1,0,10,int.MaxValue})
{
 var o=new Owner();var e=new Events();PetRefreshFinalization.WriteReached6094ef(o,a,b,b,a,null,e);
 C(o.D[0x7c]==a&&o.D[0x78]==Math.Min(a,b));C(o.D[0x84]==b&&o.D[0x80]==Math.Min(b,a));C(o.Order.SequenceEqual(new[]{0x7c,0x78,0x84,0x80}));C(e.CountReads==0);
}
var owner=new Owner();var events=new Events();var player=new Player(()=>{C(owner.Order.Count==4);return 77;});
events.Handlers.Add((t,i,z)=>{C(t==0&&i==77&&z==0);C(owner.D[0x78]==4);events.Handlers.Add((t2,i2,z2)=>{C(t2==0&&i2==77&&z2==0);owner.D[0x80]=999;});});
PetRefreshFinalization.WriteReached6094ef(owner,4,8,10,3,player,events);C(events.CountReads==3);C(owner.D[0x80]==999);
owner=new();events=new();events.Handlers.Add((_,_,_)=>events.Handlers.RemoveAt(0));events.Handlers.Add((_,_,_)=>throw new Exception("snapshot dispatch"));PetRefreshFinalization.WriteReached6094ef(owner,1,1,2,2,new Player(()=>1),events);C(events.CountReads==2);
owner=new();events=new();events.Handlers.Add((_,_,_)=>throw new InvalidOperationException());try{PetRefreshFinalization.WriteReached6094ef(owner,1,2,3,4,new Player(()=>5),events);throw new Exception();}catch(InvalidOperationException){C(owner.Order.Count==4);C(owner.D[0x80]==3);}
owner=new();owner.FailOffset=0x84;events=new();try{PetRefreshFinalization.WriteReached6094ef(owner,1,2,3,4,new Player(()=>throw new Exception()),events);throw new Exception();}catch(InvalidOperationException){C(owner.Order.SequenceEqual(new[]{0x7c,0x78,0x84}));C(!owner.D.ContainsKey(0x80));C(events.CountReads==0);}
Console.WriteLine($"PASS {n} checks; four actual owner writes + nonempty mutable event0 vector; no upstream formulas/Host");
class Owner:IPetRefreshOutputOwner{public Dictionary<int,int>D=new();public List<int>Order=new();public int FailOffset=-1;public void WriteDword(int o,int v){D[o]=v;Order.Add(o);if(o==FailOffset)throw new InvalidOperationException();}}
class Player(Func<int> read):IPetRefreshCapturedPlayer{public int Index4b9edc()=>read();}
class Events:IRefreshEventVector{public List<Action<int,int,int>>Handlers=new();public int CountReads;public int ReadCountLow32(int t){if(t!=0)throw new Exception("wrong event");CountReads++;return Handlers.Count;}public Action<int,int,int>ReadHandler(int t,int i)=>Handlers[i];}
