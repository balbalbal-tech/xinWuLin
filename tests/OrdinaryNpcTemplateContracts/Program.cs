using System.Reflection;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using T = Jianxia2.BusinessHost.New_CanonicalCreatureState.Template;
int checks=0;void Check(bool b,string label){if(!b)throw new Exception(label);checks++;}
void Reject(Action a,string label){try{a();}catch(Exception e)when(e is InvalidDataException or ArgumentException or NotSupportedException){checks++;return;}throw new Exception("accepted:"+label);}
var validate=typeof(New_CanonicalCreatureState).GetMethod("ValidateTemplate",BindingFlags.Static|BindingFlags.NonPublic)!;
void Validate(T t){try{validate.Invoke(null,new object[]{t});}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();}}
var resources=Path.GetFullPath(args[0]);int combatLevel=args.Length>1?int.Parse(args[1]):9;
Check(New_CanonicalCreatureState.TemplateContracts.Count==5,"five finite contracts");
foreach(var c in New_CanonicalCreatureState.TemplateContracts)
{
 string path=Path.Combine(resources,c.FileName);var t=New_CanonicalCreatureState.ReadTemplate(path,c.MapId,c.SpawnId);
 Check(t==c.Template,"actual loader equals generated resource metadata");Check(t.SourceTemplateLevel==(t.PrototypeId==1183?combatLevel:80),"configuration metadata consumed");Validate(t);checks++;
 if(c.IsMapDefault)Check(New_CanonicalCreatureState.ReadTemplate(path,c.MapId)==t,"legacy map default");
 foreach(var bad in new[]{t with{Schema="unknown"},t with{SourceSha256=new string('0',64)},t with{DisplaySha256=new string('0',64)},t with{PrototypeId=99999},t with{ModelId=t.ModelId+1},t with{SpawnId=99999},t with{Name=t.Name+"bad"},t with{X=t.X+1},t with{Y=1},t with{Z=t.Z+1},t with{SourceHeadingDegrees=45},t with{SourceSpawnLevel=t.SourceSpawnLevel+1},t with{SourceTemplateLevel=t.SourceTemplateLevel+1},t with{Race=t.Race+1},t with{Camp=t.Camp+1},t with{Element=t.Element+1},t with{LeftWeapon=t.LeftWeapon+1},t with{RightWeapon=t.RightWeapon+1},t with{TemplateWalkSpeed=t.TemplateWalkSpeed+1},t with{TemplateRunSpeed=t.TemplateRunSpeed+1},t with{TemplateWalkTurn=t.TemplateWalkTurn+1},t with{TemplateRunTurn=t.TemplateRunTurn+1}})
  Reject(()=>Validate(bad),"mutated template field");
 if(t.PrototypeId!=1183)Reject(()=>Validate(t with{EnduranceCamp=true}),"noncombat cannot borrow camp");
 string temp=Path.Combine(Path.GetTempPath(),"npc-contract-test-"+Guid.NewGuid().ToString("N")+".json");
 try{
  string original=File.ReadAllText(path);File.WriteAllText(temp,original.Replace("\r\n","\n").Replace("\n","\r\n"));Check(New_CanonicalCreatureState.ReadTemplate(temp,c.MapId,c.SpawnId)==t,"CRLF portability");
  File.WriteAllText(temp,original+" ");Reject(()=>New_CanonicalCreatureState.ReadTemplate(temp,c.MapId,c.SpawnId),"non-newline mutation hash");
 }finally{File.Delete(temp);}
 foreach(var other in New_CanonicalCreatureState.TemplateContracts.Where(x=>x!=c))Reject(()=>New_CanonicalCreatureState.ReadTemplate(path,other.MapId,other.SpawnId),"wrong route");
}
Reject(()=>New_CanonicalCreatureState.RequireTemplateContract(999),"unknown map");Reject(()=>New_CanonicalCreatureState.RequireTemplateContract(25,999999),"unknown spawn no fallback");
Reject(()=>((IList<New_CanonicalCreatureState.TemplateContract>)New_CanonicalCreatureState.TemplateContracts)[0]=New_CanonicalCreatureState.TemplateContracts[1],"immutable registry");
var combat=New_CanonicalCreatureState.ReadTemplate(Path.Combine(resources,New_CanonicalCreatureState.CombatTemplateFile),8,28732);
foreach(var d in MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:true,includeCombatField:true).Where(x=>x.PrototypeId==1183))
{var t=New_CanonicalCreatureState.SelectCombatSpawn(combat,d.SpawnId,true,true);Check(t.X==d.X&&t.Z==d.Z&&t.SourceTemplateLevel==combatLevel,"ordinary clones retain configured metadata and spawn");}
foreach(var d in MobileBladeEnduranceCampContract.TargetCatalog)
{var t=New_CanonicalCreatureState.SelectEnduranceCampSpawn(combat,d.SpawnId);Check(t.EnduranceCamp&&t.X==d.X&&t.SourceTemplateLevel==combatLevel,"camp existing clone policy retained");}
Reject(()=>New_CanonicalCreatureState.SelectCombatSpawn(combat,28733,false),"density opt-in retained");
if(args.Length>2)Reject(()=>New_CanonicalCreatureState.ReadTemplate(args[2],8,28732),"old metadata resource rejected by changed config pin");
Console.WriteLine($"PASS {checks} actual loader/metadata/clone contract checks; no native lifecycle or live-server claim");
