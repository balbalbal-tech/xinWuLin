using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
foreach(int kind in new[]{0,5,7})foreach(int d5 in new[]{-128,-1,0,1,127,255})foreach(int q in new[]{-10,0,50})foreach(int cap in new[]{-1,20,200})
{
 var c=new Calls{Kind=kind,D5=d5};var f=new Dictionary<int,int>{{0x84,10},{0xc1,2},{0x16b,30},{0x17a,q},{0x178,cap},{0x85,50},{0xa8,1},{0x87,10},{0x86,20}};
 var owner=new DamageModifierMaps(id=>f.GetValueOrDefault(id),(id,v,m)=>{C(m==0);c.Log.Add($"w:{id:x}");f[id]=v;});
 DamageIllusionRefresh.Run60a824(owner,c);
 int Limit(int v)=>Math.Max(1,q>0&&v>cap?cap:v);
 int expected=kind==5?100:Limit(unchecked((sbyte)d5)*(100+q)/100);
 C(f[0x99]==expected&&f[0x9a]==(kind==5?Limit(200*(100+q)/100):0));
 C(c.Log.TakeLast(4).SequenceEqual(new[]{"w:9a","w:99","resolve","event:1:44:0"}));
}
foreach(bool exists in new[]{false,true})foreach(int uid in new[]{21,22})
{
 var c=new Calls{Kind=7,LinkedGate=1,LinkedExists=exists,Identity=uid};var f=new Dictionary<int,int>();
 var owner=new DamageModifierMaps(id=>0,(id,v,m)=>f[id]=v);DamageIllusionRefresh.Run60a824(owner,c);
 C(f[0x9a]==0&&f[0x99]==(exists&&uid==22?80:0));
 C(c.E8Reads==2);
}
// Compose actual refresh after notification in the existing reserve transition.
var integrated=new Calls{D5=10};var fields=new Dictionary<int,int>();
var same=new DamageModifierMaps(id=>fields.GetValueOrDefault(id),(id,v,m)=>{fields[id]=v;integrated.Log.Add($"w:{id:x}");});
var transition=new DamageIllusionReserve(same);transition.Set728b3c(100,0);
transition.Transition728ba6(0,new byte[]{9,8,7,6},new TransitionCalls(same,integrated));
C(fields[0x99]==20&&fields[0x9a]==0);C(integrated.Log.IndexOf("send")<integrated.Log.IndexOf("w:9a"));
transition.Transition728ba6(1,[],new TransitionCalls(same,integrated));C(fields[0x99]==10);
bool threw=false;var broken=new DamageModifierMaps(_=>0,(id,v,m)=>{if(id==0x99)throw new ApplicationException();fields[id]=v;});
try{DamageIllusionRefresh.Run60a824(broken,new Calls());}catch(ApplicationException){threw=true;}C(threw&&fields[0x9a]==0);
Console.WriteLine($"PASS {n}; original60a824 branches/order -> same reserve owner; global bases/pool/event subscribers explicit, no Host");
sealed class Calls:IDamageIllusionRefreshCalls,IIllusionLinkedNpc
{
 public int Kind,D5=10,LinkedGate,Identity=22,E8Reads;public bool LinkedExists;public List<string>Log=new();
 public int ReadNpcField(int o)=>o switch{0x15c=>Kind,0xd5=>D5,0xe8=>ReadE8(),0x1348=>LinkedGate,0xec=>22,_=>throw new Exception()};
 int ReadE8(){E8Reads++;return LinkedGate;}
 public int ReadGlobal(int o)=>o==0x639f4?200:o==0x639f0?100:throw new Exception();
 public IIllusionLinkedNpc? Lookup4bb42e(int i)=>LinkedExists?this:null;
 public int Identity4b9eca()=>Identity;public int Attribute(int id)=>id==0x9a?20:id==0x18e?30:throw new Exception();
 public object? Resolve5ffb94(){Log.Add("resolve");return this;}public int Index4b9edc(object p)=>44;
 public void EventB101da(int t,int a,int z)=>Log.Add($"event:{t}:{a}:{z}");
}
sealed class TransitionCalls(IDamageRawSource owner,Calls calls):IDamageIllusionCalls
{
 public int Identity4b9eca()=>22;public void Notify64a1ae(int a)=>calls.Log.Add("notify");
 public void Send64844a(ReadOnlyMemory<byte> p,int b)=>calls.Log.Add("send");
 public void Refresh60a824()=>DamageIllusionRefresh.Run60a824(owner,calls);
}
