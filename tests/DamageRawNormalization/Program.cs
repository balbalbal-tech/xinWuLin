using Jianxia2.SourceComponents;
int checks=0;void C(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int raw in new[]{int.MinValue,-2000,0,1,2000,40000,int.MaxValue})foreach(int kind in new[]{-1,0,4,5,6})foreach(int family in new[]{0,696})
{
 var source=new Source();source.Values[(0x9c0,0)]=10;source.Values[(0x9f0,0)]=-20;source.Values[(0xa20,0)]=30;source.Values[(0x9c0,696)]=50;source.Values[(0x9f0,696)]=5;source.Values[(0xa20,696)]=-1;
 var o=new DamageRawNormalization(raw);o.RunReached5c89f0(source,()=>kind,id=>{C(id==695);return family;},695,11,999,10,3);
 int expected=unchecked(raw*150)/100;foreach(int key in new[]{0,family}){expected=unchecked(expected+unchecked(source.Values[(0x9c0,key)]*expected)/100);if(kind>=0&&kind<=4)expected=unchecked(expected+unchecked(source.Values[(0x9f0,key)]*expected)/100);if(kind==5)expected=unchecked(expected+unchecked(source.Values[(0xa20,key)]*expected)/100);}
 int basis=Math.Max(1,unchecked(unchecked(expected*90)/100-3));C(o.Raw308==expected&&o.Basis274==basis&&source.Consumed==1);C(source.Log.Take(4).SequenceEqual(new[]{"a:c1","a:169","a:169","consume"}));
 var result=o.ContinueSplitAt5c8e24(0,source,new Actor());C(result is not null);C(result!.Local270==unchecked(result.Part24C+result.Part248));
}
var doubled=new DamageRawNormalization(100);var shared=new Source{Flag=0};shared.Values[(0x9c0,0)]=100;doubled.RunReached5c89f0(shared,()=>6,_=>0,695,11,0,0,0);C(doubled.Raw308==400&&shared.Consumed==0);
var fault=new DamageRawNormalization(100);var broken=new Source{ThrowOnConsume=true};try{fault.RunReached5c89f0(broken,()=>0,_=>1,695,11,0,0,0);}catch(ApplicationException){}C(fault.Faulted&&fault.Raw308==150&&broken.Consumed==1&&fault.Basis274 is null);
Console.WriteLine($"PASS {checks}; actual169 consumption and two-key nonempty modifiers→basis→split defense; explicit reached raw,not final HP");
class Actor:IDamageSplitActor{public virtual int Attribute(int id)=>id==0x13a?50:0;public int Query4b9eee()=>0;public short LevelD6()=>1;public int Kind15C()=>0;}
sealed class Source:Actor,IDamageRawSource
{
 public int Flag=2,Consumed;public bool ThrowOnConsume;public Dictionary<(int,int),int>Values=new();public List<string>Log=new();
 public int ReadAttribute(int id){Log.Add("a:"+id.ToString("x"));return id==0xc1?Flag:50;}
 public void Write60abe0(int i,int v,int m){if(i!=0x169||v!=0||m!=0)throw new Exception();Log.Add("consume");Consumed++;if(ThrowOnConsume)throw new ApplicationException();}
 public bool Contains4f3858(int offset,int key){Log.Add($"find:{offset:x}:{key}");return Values.ContainsKey((offset,key));}
 public int Read4f3770(int offset,int key){Log.Add($"read:{offset:x}:{key}");return Values[(offset,key)];}
}
