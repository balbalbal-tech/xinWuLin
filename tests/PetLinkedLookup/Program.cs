using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
var f=new Fixture();C(ReferenceEquals(PetLinkedLookup.ResolveB2f6ac(5,f),f.Npc));C(f.Item.Reads.SequenceEqual(new[]{0xa4,0xa4,0xa8}));
f=new();f.Npc=null;C(PetLinkedLookup.ResolveB2f6ac(5,f)is null);C(f.Item.D[0xa4]==7&&f.Item.D[0xa8]==8);C(f.Item.Writes.Count==0);
f=new();f.Npc=new Npc{Guid=9};C(PetLinkedLookup.ResolveB2f6ac(5,f)is null);C(f.Item.Writes.SequenceEqual(new[]{0xa4,0xa8}));C(f.Item.D[0xa4]==0&&f.Item.D[0xa8]==0);
foreach(int index in new[]{-1,0}){f=new();C(PetLinkedLookup.ResolveB2f6ac(index,f)is null);C(f.Log.Count==0);}
f=new();f.Item.Genre=1;C(PetLinkedLookup.ResolveB2f6ac(5,f)is null);C(f.Item.DetailReads==0&&f.Item.Reads.Count==0);
f=new();f.Item.Detail=19;C(PetLinkedLookup.ResolveB2f6ac(5,f)is null);C(f.Item.Reads.Count==0);
f=new();f.Item.D[0xa4]=0;C(PetLinkedLookup.ResolveB2f6ac(5,f)is null);C(!f.Log.Any(x=>x.StartsWith("npc")));
f=new();f.Item.IndexReads=new Queue<int>(new[]{7,10});PetLinkedLookup.ResolveB2f6ac(5,f);C(f.Log.Contains("npc:10"));
f=new();f.Npc!.OnGuid=()=>f.Item.D[0xa8]=11;f.Npc.Guid=11;C(PetLinkedLookup.ResolveB2f6ac(5,f)is not null);
f=new();f.Npc!.Guid=9;f.Item.OnWrite=o=>{if(o==0xa4)throw new InvalidOperationException();};try{PetLinkedLookup.ResolveB2f6ac(5,f);throw new Exception();}catch(InvalidOperationException){C(f.Item.D[0xa4]==0&&f.Item.D[0xa8]==8);}
f=new();C(PetLinkedLookup.ResolveReached609286(null,f)is null);C(f.Log.Count==0);
f=new();f.Slot=0;C(PetLinkedLookup.ResolveReached609286(new object(),f)is null);C(f.Log.SequenceEqual(new[]{"slot:12"}));
f=new();var second=new Item();f.Items=new Queue<IPetLinkedItem?>(new[]{f.Item,second});var result=PetLinkedLookup.ResolveReached609286(new object(),f);C(result.HasValue);C(ReferenceEquals(result!.Value.CapturedFirstItem,f.Item));C(ReferenceEquals(result.Value.Pet,f.Npc));C(f.Log.SequenceEqual(new[]{"slot:12","item:5","item:5","npc:7"}));C(f.Item.Reads.Count==0&&second.Reads.Count==3);
f=new();f.Items=new Queue<IPetLinkedItem?>(new IPetLinkedItem?[]{f.Item,null});C(PetLinkedLookup.ResolveReached609286(new object(),f)is null);C(f.Item.Writes.Count==0);
Console.WriteLine($"PASS {n} checks; explicit mutable item links and repeated resolution; no full refresh/reclaim/event0/Host");
class Item:IPetLinkedItem
{public int Genre=2,Detail=20,DetailReads;public Dictionary<int,int>D=new(){{0xa4,7},{0xa8,8}};public List<int>Reads=new(),Writes=new();public Queue<int>?IndexReads;public Action<int>?OnWrite;
 public int Genre74cf50()=>Genre;public int Detail74cf86(){DetailReads++;return Detail;}public int ReadDword(int o){Reads.Add(o);return o==0xa4&&IndexReads is not null?IndexReads.Dequeue():D[o];}public void WriteDword(int o,int v){D[o]=v;Writes.Add(o);OnWrite?.Invoke(o);}}
class Npc:IPetLinkedNpc{public int Guid=8;public Action?OnGuid;public int Guid4b9eca(){OnGuid?.Invoke();return Guid;}}
class Fixture:IPetLinkedLookupCalls
{public Item Item=new();public Npc?Npc=new();public int Slot=5;public Queue<IPetLinkedItem?>?Items;public List<string>Log=new();
 public int Slot76997c(object p,int s){Log.Add($"slot:{s}");return Slot;}public IPetLinkedItem?Item4f3e80(int i){Log.Add($"item:{i}");return Items is null?Item:Items.Dequeue();}public IPetLinkedNpc?Npc4bb42e(int i){Log.Add($"npc:{i}");return Npc;}}
