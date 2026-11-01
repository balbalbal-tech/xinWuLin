using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
int checks=0;
void Check(bool x,string n){if(!x)throw new Exception(n);checks++;}
void Reject(Action a,string n){bool bad=false;try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){bad=true;}Check(bad,n);}
string parent=Path.GetFullPath(args.Single());Directory.CreateDirectory(parent);
string path=Path.Combine(parent,"new-directory"),credential=new string('a',64);var factory=new FakeFactory(true);
using(var d=NewOrdinaryCharacterDirectory.CreateFresh(path,factory,credential)){
 var owner=d.Authenticate(credential);var list=d.List(owner);Check(list.Revision==0&&list.Rows.Length==0,"empty");
 Reject(()=>d.PrepareCreate(owner,0,Guid.NewGuid(),"训练甲",0),"zero career");
 Reject(()=>d.PrepareCreate(owner,0,Guid.NewGuid(),"训练甲",4),"career four");
 var operation=Guid.NewGuid();var permit=d.PrepareCreate(owner,0,operation,"训练甲",3);var outcome=d.ConfirmCreate(owner,permit);
 Check(outcome.State=="Committed"&&outcome.Revision==2&&outcome.Character!.Career==3,"career3 two commits");
 Check(d.ConfirmCreate(owner,permit)==outcome,"same permit receipt idempotent");
 Reject(()=>d.PrepareCreate(owner,2,operation,"训练甲",2),"operation payload career conflict");
 Reject(()=>d.PrepareCreate(owner,2,operation,"训练乙",3),"operation payload name conflict");
 Reject(()=>d.PrepareCreate(owner,0,Guid.NewGuid(),"训练乙",3),"stale CAS");
 var retry=d.PrepareCreate(owner,2,operation,"训练甲",3);Check(d.ConfirmCreate(owner,retry)==outcome,"same operation exact payload");
 var pending=d.PrepareCreate(owner,2,Guid.NewGuid(),"训练乙",1);var owner2=d.Authenticate(credential);
 Reject(()=>d.ConfirmCreate(owner2,pending),"old permit owner");Reject(()=>d.List(owner),"retired manager");
 var h=d.Select(owner2,2,outcome.Character!.SlotId);using(var game=d.OpenGameplay(owner2,h)){
  Check(game.Descriptor.Career==3&&game.Descriptor.Name=="训练甲","actual factory descriptor");
  Reject(()=>d.PrepareCreate(owner2,2,Guid.NewGuid(),"训练乙",2),"gameplay busy");
 }
 Reject(()=>d.OpenGameplay(owner2,h),"retired selection handle");
}
using(var d=NewOrdinaryCharacterDirectory.Open(path,factory)){
 var owner=d.Authenticate(credential);Check(d.List(owner).Rows.Single().Career==3,"reopen via trusted v2 factory");
}
Reject(()=>{using var d=NewOrdinaryCharacterDirectory.Open(path,new FakeFactory(false));},"factory identity prevents old domain reopen");
string old=Path.Combine(parent,"old-directory");
using(var d=NewOrdinaryCharacterDirectory.CreateFresh(old,new FakeFactory(false),credential)){
 var o=d.Authenticate(credential);Reject(()=>d.PrepareCreate(o,0,Guid.NewGuid(),"训练甲",3),"legacy factory still rejects3");
 var p=d.PrepareCreate(o,0,Guid.NewGuid(),"训练甲",2);Check(d.ConfirmCreate(o,p).Character!.Career==2,"legacy career2");
}
Reject(()=>{using var d=NewOrdinaryCharacterDirectory.Open(old,factory);},"new factory rejects old directory");
string fault=Path.Combine(parent,"fault-directory");var faultOp=Guid.NewGuid();
using(var d=NewOrdinaryCharacterDirectory.CreateFresh(fault,factory,credential,faults:p=>{if(p==NewCharacterDirectoryFaultPoint.AfterRootBeforeReceipt)throw new IOException("synthetic publication fault");})){
 var o=d.Authenticate(credential);var p=d.PrepareCreate(o,0,faultOp,"训练故障",3);bool failed=false;try{d.ConfirmCreate(o,p);}catch(IOException){failed=true;}Check(failed,"fault occurred");
 Reject(()=>d.PrepareCreate(o,1,Guid.NewGuid(),"训练乙",2),"unknown write locks mutation");Check(d.Outcome(o,faultOp).State=="Pending","pending not claimed committed");
}
using(var d=NewOrdinaryCharacterDirectory.Open(fault,factory)){
 var o=d.Authenticate(credential);Check(d.Recover(o,faultOp).Character!.Career==3,"explicit cold recovery exact factory");Check(d.List(o).Rows.Length==1,"no duplicate root");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,classification="actual directory/CAS/durability with synthetic trusted root factory and actual Store creation-policy API; not full WorldSave, Host, UI or gameplay"}));
sealed class FakeFactory(bool modern):INewCharacterRootFactory{
 public string Identity=>modern?"synthetic-v2-policy-identity":"synthetic-old-policy-identity";
 public OrdinaryGenericFreshCreationPolicy CreatePolicy(string name,int career)=>modern?OrdinaryGenericFreshCreationPolicy.CreateNamedCareersV2(name,career):OrdinaryGenericFreshCreationPolicy.CreateNamed(name,career);
 public NewCharacterRootDescriptor Create(string directory,OrdinaryGenericFreshCreationPolicy p){Directory.CreateDirectory(directory);var r=new NewCharacterRootDescriptor(Guid.NewGuid().ToString("N"),p.Name,p.Career);File.WriteAllText(Path.Combine(directory,"fixture.json"),JsonSerializer.Serialize(r));return r;}
 public NewCharacterRootDescriptor Inspect(string directory,OrdinaryGenericFreshCreationPolicy p)=>JsonSerializer.Deserialize<NewCharacterRootDescriptor>(File.ReadAllText(Path.Combine(directory,"fixture.json")))!;
 public INewCharacterRootSession Open(string directory,OrdinaryGenericFreshCreationPolicy p)=>new Session(Inspect(directory,p));
 sealed class Session(NewCharacterRootDescriptor descriptor):INewCharacterRootSession{public NewCharacterRootDescriptor Descriptor=>descriptor;public NewConfiguredManualLevelWorldSave WorldSave=>throw new NotSupportedException("not a gameplay fixture");public void Dispose(){}}
}
namespace Jianxia2.BusinessHost.ConfiguredWorld{internal sealed class NewConfiguredManualLevelWorldSave{}}
