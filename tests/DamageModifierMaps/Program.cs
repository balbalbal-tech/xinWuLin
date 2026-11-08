using Jianxia2.SourceComponents;
int checks=0;void C(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
int P(int key,int value)=>unchecked((key<<16)|(value&65535));
DamageModifierMaps New()=>new(_=>0,(_,_,_)=>throw new Exception("Unexpected attribute write"));
foreach(int offset in new[]{0x9c0,0x9f0,0xa20})
{
 var owner=New();int queries=0;
 void Apply(int p,int m,Func<int,int> query)
 { if(offset==0x9c0)owner.Apply729364(p,m,query);else if(offset==0x9f0)owner.Apply729448(p,m,query);else owner.Apply729546(p,m,query); }
 int Reject(int k){queries++;return -1;}
 Apply(P(0,0),0,Reject);C(queries==(offset==0x9c0?1:0));C(owner.Contains4f3858(offset,0)==(offset!=0x9c0));
 Apply(P(65535,12),0,Reject);C(!owner.Contains4f3858(offset,65535));
 Apply(P(695,10),-1,_=>1);C(!owner.Contains4f3858(offset,695));
 Apply(P(695,0),0,_=>1);C(owner.Contains4f3858(offset,695));
 Apply(P(695,65535),0,_=>1);Apply(P(695,65535),2,_=>1);C(owner.Read4f3770(offset,695)==0);
 Apply(P(695,7),int.MinValue,_=>1);C(owner.Read4f3770(offset,695)==-7);
 for(int i=0;i<32769;i++)Apply(P(65535,65535),0,_=>0);
 C(owner.Read4f3770(offset,65535)==unchecked(32769*65535));
 C(!owner.Contains4f3858(offset,-1));C(owner.Read4f3770(offset,-1)==0&&owner.Contains4f3858(offset,-1));
}
// No supplied map values: all modifiers below come through the recovered producers.
foreach(int kind in new[]{0,5,6})foreach(int family in new[]{0,695})
{
 var source=New();source.Apply729364(P(695,50),0,_=>1);
 source.Apply729448(P(0,10),0,_=>throw new Exception("zero key queried"));
 source.Apply729448(P(695,20),0,_=>1);
 source.Apply729546(P(0,30),0,_=>throw new Exception("zero key queried"));
 source.Apply729546(P(695,40),0,_=>1);
 var normalization=new DamageRawNormalization(2000);
 normalization.RunReached5c89f0(source,()=>kind,_=>family,695,11,0,0,0);
 int expected=2000;
 foreach(int key in new[]{0,family})
 { if(key==695)expected+=expected*50/100; if(kind==0)expected+=expected*(key==0?10:20)/100; if(kind==5)expected+=expected*(key==0?30:40)/100; }
 C(normalization.Raw308==expected&&normalization.Basis274==expected);
 var split=normalization.ContinueSplitAt5c8e24(0,new Actor(),new Actor());
 C(split!=null&&split.Local270==expected);
 source.Apply729364(P(695,50),1,_=>1);C(source.Contains4f3858(0x9c0,695)&&source.Read4f3770(0x9c0,695)==0);
}
Console.WriteLine($"PASS {checks}; native packed producers -> held maps -> normalization -> split, explicit reached raw and attribute dependencies; no Host");
sealed class Actor:IDamageSplitActor
{public int Attribute(int id)=>id==0x13a?50:0;public int Query4b9eee()=>0;public short LevelD6()=>1;public int Kind15C()=>0;}
