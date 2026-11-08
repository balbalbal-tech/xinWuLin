using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var v=new Vector();var trace=new List<int>();
v.H.Add((t,a,b)=>{trace.Add(a);v.H.Add((t,a,b)=>trace.Add(b));});
DamageRefreshPetObserver.DispatchB101da(v,1,21,7);C(trace.SequenceEqual(new[]{21,7}));
v.H.Clear();v.H.Add((t,a,b)=>v.H.Clear());v.H.Add((t,a,b)=>throw new Exception());
DamageRefreshPetObserver.DispatchB101da(v,1,0,0);C(v.H.Count==0);
var c=new Calls();int cursor=0;C(DamageRefreshPetObserver.NextB36710(c,999,ref cursor)==0&&cursor==0);
foreach(int start in new[]{-1,4,int.MaxValue}){cursor=start;C(DamageRefreshPetObserver.NextB36710(c,10,ref cursor)==0&&cursor==start);}
c.Slots[10]=new Slots(-1,0,8,9);cursor=0;C(DamageRefreshPetObserver.NextB36710(c,10,ref cursor)==8&&cursor==3);C(DamageRefreshPetObserver.NextB36710(c,10,ref cursor)==9&&cursor==4);
// Real refresh calculation is called on the same explicitly observed pet attributes.
var fields=new Dictionary<int,int>();var owner=new DamageModifierMaps(_=>0,(id,val,mode)=>fields[id]=val);
var refresh=new RefreshCalls();var pet=new Npc{Owner=10,Apply=()=>DamageIllusionRefresh.Run60a824(owner,refresh)};
c.Slots[10]=new Slots(1,2,3,4);c.Npcs[1]=pet;c.Npcs[2]=new Npc{Kind=5};c.Npcs[3]=new Npc{Owner=99};
DamageRefreshPetObserver.Event1B2e9fe(c,44);C(fields[0x99]==12&&fields[0x9a]==0);C(pet.Applied==1&&c.Lookups.SequenceEqual(new[]{1,2,3,4}));
// Callback changes player UID and the next row. The cursor is retained, not reset.
c.Lookups.Clear();c.Uid=10;c.Slots[10]=new Slots(1,9,9,9);c.Slots[20]=new Slots(99,5,0,0);
pet.Apply=()=>c.Uid=20;c.Npcs[5]=new Npc{Owner=20};
DamageRefreshPetObserver.Event1B2e9fe(c,44);C(c.Lookups.SequenceEqual(new[]{1,5}));C(c.Npcs[5].Applied==1);
// Positive slot is read twice, and a changed second result is returned verbatim.
c.Slots[20]=new Slots(1,0,0,0){Changing=true};cursor=0;C(DamageRefreshPetObserver.NextB36710(c,20,ref cursor)==-2&&cursor==1);
c.MissingPlayer=true;c.Lookups.Clear();DamageRefreshPetObserver.Event1B2e9fe(c,44);C(c.Lookups.Count==0);
Console.WriteLine($"PASS {n}; live event iteration -> four-slot owner lookup -> observed pet -> actual60a824; no Host/pool installation");
sealed class Vector:IRefreshEventVector{public List<Action<int,int,int>>H=new();public int ReadCountLow32(int t)=>H.Count;public Action<int,int,int>ReadHandler(int t,int i)=>H[i];}
sealed class Slots(params int[] values):IRefreshPetSlots{public bool Changing;int reads;public int ReadIndex(int i)=>Changing&&++reads==2?-2:values[i];}
sealed class Npc:IRefreshPetNpc{public int Kind=7,Owner=10,Applied;public Action?Apply;public int Kind15c()=>Kind;public int OwnerIdentityEc()=>Owner;public void Refresh60a824(){Applied++;Apply?.Invoke();}}
sealed class Calls:IRefreshPetCalls,IRefreshPetPlayer{public int Uid=10;public bool MissingPlayer;public Dictionary<int,Slots>Slots=new();public Dictionary<int,Npc>Npcs=new();public List<int>Lookups=new();public IRefreshPetPlayer?LookupPlayer4d4f3c(int i)=>MissingPlayer?null:this;public int Identity4b9eca()=>Uid;public IRefreshPetNpc?LookupNpc4bb42e(int i){Lookups.Add(i);return Npcs.GetValueOrDefault(i);}public IRefreshPetSlots?FindOwner(int uid)=>Slots.GetValueOrDefault(uid);}
sealed class RefreshCalls:IDamageIllusionRefreshCalls{public int ReadNpcField(int o)=>o==0x15c?0:o==0xd5?12:throw new Exception();public int ReadGlobal(int o)=>throw new Exception();public IIllusionLinkedNpc?Lookup4bb42e(int i)=>throw new Exception();public object?Resolve5ffb94()=>null;public int Index4b9edc(object p)=>throw new Exception();public void EventB101da(int t,int a,int z)=>throw new Exception();}
