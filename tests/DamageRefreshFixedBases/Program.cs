using Jianxia2.SourceComponents;
int n=0;void C(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] source=File.ReadAllBytes("docs/damage-refresh-fixed-bases-20261108/player_setting.original.ini");
var settings=DamageRefreshBaseSettings.FromFixedSuccessfulLoad(source);C(settings.ReadGlobal(0x639f0)==5&&settings.ReadGlobal(0x639f4)==14);
foreach(byte[] bad in new[]{Array.Empty<byte>(),source[..^1],source.Concat(new byte[]{0}).ToArray()}){bool rejected=false;try{DamageRefreshBaseSettings.FromFixedSuccessfulLoad(bad);}catch(ArgumentException){rejected=true;}C(rejected);}
foreach(int p in new[]{0,25,100,-200})foreach(int q in new[]{0,25})
{
 var f=new Dictionary<int,int>{{0x84,p},{0x17a,q},{0x178,999}};
 var owner=new DamageModifierMaps(id=>f.GetValueOrDefault(id),(id,val,mode)=>f[id]=val);
 var calls=new Calls(settings){Kind=5};DamageIllusionRefresh.Run60a824(owner,calls);
 C(f[0x9a]==Math.Max(1,14*(100+p+q)/100));C(f[0x99]==Math.Max(1,5*(100+p)/100));
}
// Linked owner output produced above is reused, not a made-up linked 9A value.
var parentFields=new Dictionary<int,int>();var parent=new DamageModifierMaps(id=>parentFields.GetValueOrDefault(id),(id,v,m)=>parentFields[id]=v);
DamageIllusionRefresh.Run60a824(parent,new Calls(settings){Kind=5});
var childFields=new Dictionary<int,int>();var child=new DamageModifierMaps(_=>0,(id,v,m)=>childFields[id]=v);
var linked=new Linked(parentFields);DamageIllusionRefresh.Run60a824(child,new Calls(settings){Kind=7,Linked=linked});
C(childFields[0x9a]==0&&childFields[0x99]==21);C(linked.Reads.SequenceEqual(new[]{0x9a,0x18e}));
Console.WriteLine($"PASS {n}; pinned original Walk5/Run14 -> original kind5 refresh -> linked kind7 refresh; explicit NPC fields, no Host");
sealed class Linked(Dictionary<int,int> f):IIllusionLinkedNpc{public List<int>Reads=new();public int Identity4b9eca()=>72;public int Attribute(int id){Reads.Add(id);return id==0x18e?50:f[id];}}
sealed class Calls(DamageRefreshBaseSettings settings):IDamageIllusionRefreshCalls
{
 public int Kind;public IIllusionLinkedNpc?Linked;
 public int ReadNpcField(int o)=>o switch{0x15c=>Kind,0xe8=>8,0x1348=>1,0xec=>72,_=>throw new Exception()};
 public int ReadGlobal(int o)=>settings.ReadGlobal(o);public IIllusionLinkedNpc?Lookup4bb42e(int i)=>Linked;
 public object?Resolve5ffb94()=>null;public int Index4b9edc(object p)=>throw new Exception();public void EventB101da(int t,int a,int z)=>throw new Exception();
}
