using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int score in new[]{0,1,-1,100,int.MaxValue,int.MinValue})foreach(short pct in new short[]{-32768,-101,-100,0,1,32767}){
 var a=new BlueTargetSlot(7,score,3,pct);var p=new BlueTargetPriority([a,new(8,0,4,0),new(9,0,5,0)]);
 Check(p.Select5e1f5c()==(unchecked(score*(100+pct))/100>0?7:0));
}
foreach(int incoming in new[]{-100000,-1,0,1,32767,32768,65535,int.MaxValue})foreach(short old in new short[]{short.MinValue,-1,0,short.MaxValue}){
 var p=new BlueTargetPriority([new(4,int.MaxValue,0,old),new(4,30,0,0),new(0,0,0,99)]);
 Check(p.ApplyDamageTail5e15ca(4,1,incoming,()=>12)==1);
 Check(p.Inspect(0)==new BlueTargetSlot(4,int.MinValue,12,old<incoming?unchecked((short)incoming):old));Check(p.Inspect(1).Score84==30);
}
{
 var p=new BlueTargetPriority([new(0,1,2,10),new(7,20,3,0),new(0,3,4,50)]);
 Check(p.ApplyDamageTail5e15ca(9,100,900,()=>8)==1);Check(p.Inspect(2)==new BlueTargetSlot(9,100,8,50)&&p.Inspect(0).Index78==0);Check(p.Select5e1f5c()==9);
 p.ApplyDamageTail5e15ca(10,100,0,()=>9);Check(p.Select5e1f5c()==9); // adjusted150 beats110
 var full=p.Inspect(0);Check(p.ApplyDamageTail5e15ca(11,999,0,()=>throw new Exception())==0&&p.Inspect(0)==full);
}
{
 var p=new BlueTargetPriority([new(2,100,0,0),new(3,100,0,0),new(4,100,0,0)]);Check(p.Select5e1f5c()==2);
 var owner=new Owner(p);var fallback=new Npc(99,900);int lookup=0,frame=10;
 Check(BlueTargetSelection.RunE09c58(owner,fallback,i=>{lookup++;Check(i==2);return null;},()=>frame++)==1);
 Check(lookup==1&&owner.Values[0xf00]==99&&owner.Values[0xefc]==900&&owner.Values[0xf60]==10&&owner.Values[0xf20]==11); // no second-best fallback
}
{
 var p=new BlueTargetPriority([new(0,0,0,0),new(0,0,0,0),new(0,0,0,0)]);p.ApplyDamageTail5e15ca(42,100,0,()=>1);
 var owner=new Owner(p);owner.Values[0xf20]=100;owner.Values[0xf68]=int.MaxValue;
 var target=new Npc(42,77);int reads=0;target.Guid=()=>++reads==1?77:78;
 BlueTargetSelection.RunE09c58(owner,new Npc(99,88),i=>target,()=>5);
 Check(owner.Values[0xefc]==78&&owner.Values[0xf00]==42&&owner.Values[0xf68]==int.MinValue&&reads==2);
 // Existing attack request consumes the same selected object at its explicitly reached entry.
 var source=new Npc(1,10);var calls=new Calls();
 Check(BlueAttackRequest.RunReachedE0a0a2(source,target,695,3,calls)==1&&source.Requests==1&&source.RequestIdentity==78);
}
// Exhaust all empty/matching/full arrangements. Preserve first-match and last-empty distinctions.
foreach(int a in new[]{0,1,2})foreach(int b in new[]{0,1,2})foreach(int c in new[]{0,1,2}){
 var before=new[]{new BlueTargetSlot(a,10,0,7),new BlueTargetSlot(b,20,0,8),new BlueTargetSlot(c,30,0,9)};
 var p=new BlueTargetPriority(before);int match=Array.FindIndex(before,x=>x.Index78==1);int empty=Array.FindLastIndex(before,x=>x.Index78==0);
 int chosen=match>=0?match:empty;Check(p.ApplyDamageTail5e15ca(1,11,12,()=>99)==(chosen>=0?1:0));
 for(int i=0;i<3;i++){
  var expected=i!=chosen?before[i]:match>=0?new BlueTargetSlot(1,before[i].Score84+11,99,12):new BlueTargetSlot(1,11,99,before[i].Adjustment9C);
  Check(p.Inspect(i)==expected);
 }
}
Check(BlueTargetSelection.RunE09c58(null,new Npc(1,1),_=>throw new Exception(),()=>throw new Exception())==0);
Console.WriteLine($"PASS {checks} checks; damage-tail storage -> priority target update -> reached attack request; no full damage/Host");
sealed class Owner(BlueTargetPriority p):IBluePriorityOwner{
 public BlueTargetPriority Targets1240=>p;public Dictionary<int,int> Values=new();public int ReadDword(int o)=>Values.GetValueOrDefault(o);public void WriteDword(int o,int v)=>Values[o]=v;
}
sealed class Npc(int index,int identity):IBlueAttackNpc{
 public Func<int>? Guid;public int Requests,RequestIdentity;public int CurrentSkill56d63c()=>695;public int CurrentLevel56d652()=>3;public void Synchronize5c115e(int s,int l){}
 public int Index4d48bc()=>index;public int Range56d66a()=>100;public int Flag4d4906(int s)=>0;public int Identity4b9eca()=>Guid?.Invoke()??identity;
 public int Request5aca52(int a,int m,int id,int p,int z0,int z1,int z2,int z3){if(a!=3||m!=-1||p!=((3<<16)+695))throw new Exception();Requests++;RequestIdentity=id;return 0;}
}
sealed class Calls:IBlueAttackCalls,IBlueAttackSkill{
 public int Distance4ca0a4(int a,int b)=>1;public IBlueAttackSkill? Lookup6c0140(int s,int l,int z,int m)=>this;public int Virtual10(int s)=>1;public int Virtual18(int s,int l)=>0;
}
