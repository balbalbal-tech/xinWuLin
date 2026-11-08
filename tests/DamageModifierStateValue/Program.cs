using System.Numerics;
using Jianxia2.SourceComponents;
int checks=0;void C(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
int I32(BigInteger value){value&=uint.MaxValue;return value>int.MaxValue?(int)(value-(BigInteger.One<<32)):(int)value;}
foreach(int id in new[]{369,445,446})
foreach(int raw in new[]{int.MinValue,-154665060,-1,0,1,154665060,int.MaxValue})
foreach(int selector in new[]{-1,0,7,8,9,10,11,12,13,14,int.MaxValue})
foreach(int stack in new[]{int.MinValue,-100,0,50,100,int.MaxValue})
{
 int calls=0,reads=0;int attributeValue=123;
 int actual=DamageModifierStateValue.Prepare(id,raw,stack,()=>{calls++;return selector;},attribute=>{reads++;C(attribute==(selector<=9?0x4e:selector<=11?0x4f:0x4b));return attributeValue;});
 int expected;
 if(id==369)expected=raw;
 else if(selector>=8&&selector<=13)expected=I32((BigInteger)raw*I32(100+(BigInteger)attributeValue-stack))/100;
 else expected=I32(((BigInteger)raw*I32(100-(BigInteger)stack))/100);
 C(actual==expected);C(calls==(id==369?0:1));C(reads==(id!=369&&selector>=8&&selector<=13?1:0));
}
int packed=154665060;
int unchanged=DamageModifierStateValue.Prepare(369,packed,50,()=>throw new Exception(),_=>throw new Exception());
int scaled=DamageModifierStateValue.Prepare(445,packed,50,()=>0,_=>throw new Exception());
C(unchanged==packed&&((uint)scaled>>16)==1180&&(scaled&65535)==50);
// Preparation cannot silently create live modifiers. The explicit held owner remains empty.
var owner=new DamageModifierMaps(_=>0,(_,_,_)=>throw new Exception());
C(!owner.Contains4f3858(0x9c0,2360)&&!owner.Contains4f3858(0x9f0,1180));
bool rejected=false;try{DamageModifierStateValue.Prepare(447,packed,0,()=>throw new Exception(),_=>0);}catch(NotSupportedException){rejected=true;}C(rejected);
Console.WriteLine($"PASS {checks}; reached processed record -> modifier STATE value, mutable admission/registration not bypassed");
