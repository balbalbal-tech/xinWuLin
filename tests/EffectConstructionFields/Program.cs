using Jianxia2.SourceComponents;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
byte[] input=Enumerable.Range(0,160).Select(x=>(byte)x).ToArray();
foreach(int count in new[]{int.MinValue,-1,0,1,19,20,21,int.MaxValue})
{
 var r=ActivationRecord.CreateReached70f453(input,count,695);int c=(uint)count>20?20:count;Check(r.Count34==c&&r.Items3C.Length==160);Check(r.Items3C.Span[..(c*8)].SequenceEqual(input.AsSpan(0,c*8)));Check(r.Items3C.Span[(c*8)..].ToArray().All(x=>x==0));Check(r.Field30==0&&r.Field31==0&&r.Field32==20&&r.Field33==8&&r.FlagDC==0);
}
foreach(int skill in new[]{int.MinValue,-1,0,695,9999,10000,int.MaxValue})foreach(bool source in new[]{false,true})foreach(byte d2 in new byte[]{0,11,12,13,255})foreach(bool found in new[]{false,true})
{
 var r=ActivationRecord.CreateReached70f453(input,1,skill);r.CaptureSourceReached70f49c(source?1:0,9,_=>new object(),_=>42);var calls=new Calls{D2=d2,Found=found};r.PopulateReached70f511(-1,3,257,99,calls);
 bool query=(uint)skill<=9999;Check(calls.Lookups==(query?1:0));Check(r.FlagDC==(source&&d2==12?1:0));Check(r.Field32==(query&&found?6:20)&&r.Field33==(query&&found?7:8));Check(r.Level1C==3&&r.Deadline2C==-1&&r.Field35==1&&r.Field20==99);Check(calls.Selectors.SequenceEqual(query&&found?new[]{24,25,6,7}:Array.Empty<int>()));
}
var bad=ActivationRecord.CreateReached70f453(input,1,695);bad.CaptureSourceReached70f49c(0,0,_=>null,_=>0);
try{bad.PopulateReached70f511(10,2,0,0,new Calls{FailSelector=25});throw new Exception();}catch(ApplicationException){Check(bad.ConstructionFaulted&&bad.Field30==24&&bad.Field31==0&&bad.Level1C==0&&bad.Deadline2C==0);}
try{new HeldEffectActivation().AppendObserved(HeldEffectList.A98,bad);throw new Exception();}catch(InvalidOperationException){Check(true);}
var good=ActivationRecord.CreateReached70f453(input,1,695);object npc=new();good.CaptureSourceReached70f49c(7,8,_=>npc,_=>88);good.PopulateReached70f511(50,4,2,0,new Calls());var owner=new HeldEffectActivation();owner.AppendObserved(HeldEffectList.A98,good);owner.EnableReached60dbae(_=>npc,_=>88,c=>Check(c.Record.Deadline2C==50&&c.Record.Level1C==4&&c.SignedCount==1&&ReferenceEquals(c.Source,npc)));
Console.WriteLine($"PASS {n} checks; original field construction, explicit unresolved skill metadata and routing.");
sealed class Calls:IEffectConstructionCalls
{
 public byte D2;public bool Found=true;public int Lookups,FailSelector=-1;public List<int> Selectors=new();
 public byte ReadSourceD2(object o)=>D2;public int QueryFamily6166da(int s)=>82;public int QueryFamilyRule6c3cc8(int f)=>1;
 public object? ResolveSkill6c0140(int s,int l,int a,int b){if(l!=1||a!=0||b!=-1)throw new Exception();Lookups++;return Found?this:null;}
 public int QueryVirtual10(object s,int selector){Selectors.Add(selector);if(selector==FailSelector)throw new ApplicationException();return 256+selector;}
}
