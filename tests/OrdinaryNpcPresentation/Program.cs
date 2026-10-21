using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
int checks=0;
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;}
void Reject(Action a,string label){try{a();}catch(InvalidDataException){checks++;return;}throw new Exception(label);}
Check(!OrdinaryNpcPresentations.IsResourcePath(null),"null path");Check(!OrdinaryNpcPresentations.IsResourcePath(""),"empty path");
Check(OrdinaryNpcPresentations.Entries.Count==5,"catalog size");
Reject(()=>OrdinaryNpcPresentations.Require((OrdinaryAssetContract)999),"unknown asset");
foreach(var d in MobileOrdinaryDefinitions.ForMap(25,true,true).Concat(MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true)))
{
 var hero=ObjGuid.Create(42,11);var map=InstGuid.Create(1,checked((ushort)d.MapId),1);
 var body=new CreatureCreateBody { Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=new(d.X,d.Y,d.Z),Direction=d.HeadingDegrees switch{0=>new(0,0,1),90=>new(1,0,0),180=>new(0,0,-1),270=>new(-1,0,0),_=>throw new Exception()},ModelId=d.ModelId,LifeTimeMilliseconds=-1},Unit=new(){CharPrototypeId=d.PrototypeId},Creature=new(){SpawnId=d.SpawnId,NameOverride=d.Name}};
 body.Values32[4]=1;body.Values32[23]=d.LeftWeapon;body.Values32[24]=d.RightWeapon;body.Values64[3]=100;body.Values64[4]=144;
 var msg=new CreateObjectMessage(ObjGuid.Create(d.SpawnId,10),body);
 New_OrdinaryRenderProjection Run(MobileOrdinaryDefinition def)=>New_OrdinaryRenderProjection.Project(msg,hero,map,OrdinaryAdmissionPolicy.CanonicalCreatureV1,definition:def);
 var p=Run(d);var descriptor=OrdinaryNpcPresentations.Require(p.Asset);
 Check(descriptor.PrototypeId==d.PrototypeId&&descriptor.ModelId==d.ModelId,"pair");Check(p.Health64==(descriptor.ShowCombatStats?100:null),"health");Check(p.Level==(descriptor.ShowCombatStats?1:null),"level");
 Check(OrdinaryNpcPresentations.IsResourcePath(descriptor.ModelPath),"model admitted");
 Reject(()=>Run(d with{ModelId=999}),"model mismatch");Reject(()=>Run(d with{MapId=999}),"map mismatch");
 body.Values32[24]=d.RightWeapon+1;Reject(()=>Run(d with{RightWeapon=d.RightWeapon+1}),"prop-wire mismatch");body.Values32[24]=d.RightWeapon;
 body.Values32[23]=1;Reject(()=>Run(d with{LeftWeapon=1}),"unsupported left prop");body.Values32[23]=0;
}
if(args.Length==1)Check(OrdinaryNpcPresentations.Require(OrdinaryAssetContract.Creature1183).ModelPath==args[0],"configuration variant");
Console.WriteLine($"PASS {checks} actual production projection checks");
