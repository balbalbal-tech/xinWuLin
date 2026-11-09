using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
foreach(int type in new[]{-1,0,3,5,6,7,25,31})foreach(int style in new[]{-33,-1,0,1,31,32,33})
foreach(int ad in new[]{0,1,2,int.MinValue,-1})for(int ac=0;ac<8;ac++)foreach(int left in new[]{0,1})
foreach(int ae in new[]{0,1})foreach(byte predicate in new byte[]{0,1,255})foreach(int weapon in new[]{0,0x400,-1})
{
 int Def(int p)=>p switch{0x18=>type,0x20=>style,0x48=>left,0x34=>weapon,_=>throw new Exception()};
 bool actual=BlueCastStyleGate.ContinuesReached6a143c(Def,null,p=>p switch{0xad=>ad,0xac=>ac,0xae=>ae,_=>throw new Exception()},x=>predicate);
 bool special=type==6||type==7;bool blockedStyle=((unchecked((uint)ad)>>(style&31))&1)!=0;
 bool expected=!(blockedStyle&&!special)&&!((ac&1)!=0&&left==0&&!special)&&!((ac&4)!=0&&left!=0&&!special)&&!((ac&2)!=0&&type==7)&&!(ae>0&&predicate!=0&&(weapon&0x400)!=0&&type is not(0 or 3 or 6 or 7 or 25));
 Check(actual==expected);
}
{
 var trace=new List<string>();int ac=0,ae=0;
 bool r=BlueCastStyleGate.ContinuesReached6a143c(p=>throw new Exception(),p=>{trace.Add($"d{p:x}");return p==0x18?6:0;},p=>{trace.Add($"a{p:x}");return p switch{0xac=>++ac==1?1:ac==2?4:0,0xae=>++ae==1?1:-5,_=>0};},v=>{trace.Add($"predicate{v}");return 255;});
 Check(r);Check(string.Join(",",trace)=="d18,aad,d20,aac,d48,aac,d48,aac,aae,aae,predicate-5,d34");
}
{
 int reads=0;int type=5;
 Check(!BlueCastStyleGate.ContinuesReached6a143c(p=>p==0x18?type:p==0x20?0:throw new Exception(),null,p=>{reads++;type=6;return 1;},v=>throw new Exception()));Check(reads==1);
}
Console.WriteLine($"BlueCastStyleGate: {checks} checks passed");
