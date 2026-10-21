using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
int checks=0;void Check(bool b,string l){if(!b)throw new Exception(l);checks++;}
void Reject(Action a,string l){try{a();}catch(Exception e)when(e is InvalidDataException or ArgumentException){checks++;return;}throw new Exception(l);}
var original=New_CanonicalCreatureState.ReadTemplate(args[0],8,28732);
foreach(var d in MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:true,includeCombatField:true).Where(d=>d.PrototypeId==1183))
{
 var t=New_CanonicalCreatureState.SelectCombatSpawn(original,d.SpawnId,true,true);
 Check(t.X==d.X&&t.Y==d.Y&&t.Z==d.Z&&t.SourceHeadingDegrees==d.HeadingDegrees,"server selection consumes shared spawn");
 Check(t.PrototypeId==d.PrototypeId&&t.ModelId==d.ModelId&&t.Name==d.Name,"template identity");
 var map=InstGuid.Create(1,8,1);var b=new CreatureCreateBody{Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(t.X,t.Y,t.Z),Direction=t.SourceHeadingDegrees switch{0=>new(0,0,1),90=>new(1,0,0),270=>new(-1,0,0),_=>throw new Exception()},ModelId=t.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=t.PrototypeId},Creature=new(){SpawnId=t.SpawnId,NameOverride=t.Name}};b.Values32[4]=1;
 var p=New_OrdinaryRenderProjection.Project(new(ObjGuid.Create(t.SpawnId,10),b),ObjGuid.Create(42,11),map,OrdinaryAdmissionPolicy.CanonicalCreatureV1,definition:d);
 Check(p.Position==new Vector3f(d.X,d.Y,d.Z),"client consumes same configured coordinates");
}
Reject(()=>New_CanonicalCreatureState.SelectCombatSpawn(original,28733,false),"density remains opt in");Reject(()=>New_CanonicalCreatureState.SelectCombatSpawn(original,28735,true,false),"field remains opt in");Reject(()=>New_CanonicalCreatureState.SelectCombatSpawn(original,999999,true,true),"unknown spawn");
if(args.Length==2){float expected=float.Parse(args[1],System.Globalization.CultureInfo.InvariantCulture);var d=MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:true).Single(x=>x.SpawnId==28733);var t=New_CanonicalCreatureState.SelectCombatSpawn(original,28733,true);Check(d.X==expected&&t.X==expected,"configuration-only variant reaches server and client catalog");}
Console.WriteLine($"PASS {checks} real server selection and client projection checks; no live spawn/AI/GPU claim");
