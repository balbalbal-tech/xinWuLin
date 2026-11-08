using Jianxia2.SourceComponents;
using System.Text;
int checks=0;void C(bool v){checks++;if(!v)throw new Exception($"check {checks}");}
DamageAssociationRegistration Begin(){var r=new DamageAssociationRegistration();r.RunReached94f49e(new Npc(),new Npc(),new DamageAssociationList(),1,1,1,new byte[84],new byte[68]);return r;}
foreach(byte? kind in new byte?[]{null,0,19,20,21})foreach(int cost in new[]{-100,0,100,1000})
{
 var r=Begin();var owner=new Owner{Kind=kind};int sends=0;var order=new List<string>();owner.Trace=order;
 r.ContinueAt94f5b7(owner,cost,(npc,arg)=>{C(arg==-1);order.Add("notify");owner.Capacity=250;},(client,p)=>{sends++;C(client==9&&p[0]==0x51&&p[^1]==0&&p[5]==0x32);C(Encoding.ASCII.GetString(p,7,p.Length-8)==((250-cost)/100.0).ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+"/10.0");});
 C(r.ReachedAssociationEvent94f60e&&owner.Capacity==250-cost&&sends==(kind==20?1:0));C(order.Take(3).SequenceEqual(new[]{"notify","read","write"}));
}
var fail=Begin();var f=new Owner();try{fail.ContinueAt94f5b7(f,10,(_,_)=>throw new ApplicationException(),(_,_)=>{});}catch(ApplicationException){}C(fail.Faulted&&f.Capacity==500);
var sentFail=Begin();var s=new Owner{Kind=20};try{sentFail.ContinueAt94f5b7(s,100,(_,_)=>{},(_,_)=>throw new ApplicationException());}catch(ApplicationException){}C(sentFail.Faulted&&s.Capacity==400&&!sentFail.ReachedAssociationEvent94f60e);
Console.WriteLine($"PASS {checks}; notification callback→live debit→native float capacity text/51 packet; no transport delivery");
sealed class Npc:IAssociationNewNpc{public int ReadIndex4d48bc()=>1;public int ReadIdentity4b9eca()=>2;public void WriteOwnerIndexE8(int v){}public void WriteOwnerIdentityEc(int v){}}
sealed class Owner:IAssociationCapacityOwner{public int Capacity=500;public byte?Kind;public List<string>Trace=new();public byte?ReadNpcD2After4e3452()=>Kind;public int ReadCapacity68e0(){Trace.Add("read");return Capacity;}public void WriteCapacity68e0(int v){Trace.Add("write");Capacity=v;}public int ReadMaximum68e4()=>1000;public int ReadClient2fc()=>9;}
