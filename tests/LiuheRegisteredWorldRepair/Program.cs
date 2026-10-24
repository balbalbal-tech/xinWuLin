using System.Text.Json;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException or InvalidOperationException or JsonException){Check(true,label+":"+e.Message);return;}throw new Exception("NOT REJECTED "+label);}
const uint id=1;
var now=DateTimeOffset.FromUnixTimeMilliseconds(1792796400000);
var results=new List<object>();
for(int mode=0;mode<3;mode++)
{
 var s=new OnlineState();MobileBladeRootCombatPolicy.Open(s,false,field:mode==1,endurance:mode==2);
 Check(s.MobileTumoWorld!.Version==61+mode,"real Open current world "+mode);
 s.AdventurePlayers[id]=AdventureInitialPolicy.NewPlayer(id,now,AdventureInitialPolicy.AppearanceId,"male");
 s.Gameplay.Actors[id]=new LearningActor{Id=id,Generation=1,Level=1,Revision=1,Map=100,X=1450,Y=2805};
 MobileTumoEquipmentPolicy.InitializeFresh(s,id,1,now.ToUnixTimeMilliseconds(),MobileWeaponInstancePolicy.NewInputs(now.ToUnixTimeMilliseconds()));
 var glove=MobileTumoEquipmentPolicy.Bag(s,id).Single(x=>x.Item.TypeId==MobileLuohanWeaponCatalog.Type);
 MobileTumoEquipmentPolicy.StageSwap(s,id,glove.Slot,uint.MaxValue,true);
 Check(MobileTumoEquipmentPolicy.View(s,id) is{Approved:true,Type:1005},"real equipglove StageSwap "+mode);
 var witness=LiuheFiniteValuePolicy.Produce(s,id);
 if(args.Contains("--expect-baseline-failure")){Reject(()=>LiuheRootCombatArithmetic.Capture(s,id,witness),"baseline current world capture rejected "+mode);continue;}
 var snap=LiuheRootCombatArithmetic.Capture(s,id,witness);
 Check(snap==LiuheFiniteValuePolicy.Capture(s,id),"finite Produce and Capture "+mode);
 LiuheFiniteValuePolicy.ValidateHistorical(s,id,snap);Check(true,"ValidateHistorical "+mode);
 var cast=new StoredMobileTumoCast{DefinitionId=MobileLiuheRootContract.DefinitionId,SourceSkillId=110,DisplaySkillId=11798,SkillLevel=1,ManaCost=5,WeaponGuid=snap.Glove.WeaponGuid,WeaponSerial=snap.Glove.WeaponSerial,LiuheSnapshot=snap};
 MobileLiuheRootPolicy.ValidateAccepted(s,id,cast);Check(true,"Store ValidateAccepted isolated cast "+mode);
 string json=JsonSerializer.Serialize(cast,BusinessStore.Json);var cold=JsonSerializer.Deserialize<StoredMobileTumoCast>(json,BusinessStore.Json)!;
 MobileLiuheRootPolicy.ValidateAccepted(s,id,cold);Check(cold.LiuheSnapshot==snap,"cast JSON coldread "+mode);
 var staff=MobileTumoEquipmentPolicy.Bag(s,id).Single(x=>x.Item.TypeId==MobileFuhuWeaponCatalog.Type);
 MobileTumoEquipmentPolicy.StageSwap(s,id,staff.Slot,uint.MaxValue,true);
 LiuheFiniteValuePolicy.ValidateHistorical(s,id,snap);MobileLiuheRootPolicy.ValidateAccepted(s,id,cold);Check(true,"historical remains valid after real staff swap "+mode);
 foreach(int bad in new[]{54,55,56,60,64,999})Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{WorldVersion=bad}),"bad world version "+mode+"/"+bad);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{WorldHash=new string('0',64)}),"bad current hash "+mode);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{WorldPolicy="unknown"}),"bad current policy "+mode);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{ProducerHash=new string('0',64)}),"bad producer hash "+mode);
 Reject(()=>LiuheRootCombatArithmetic.ValidateSnapshotShape(snap with{ArithmeticHash=new string('0',64)}),"bad arithmetic hash "+mode);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{Strength=null}),"unknown strength "+mode);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{Observe=10051}),"out of domain observe "+mode);
 Reject(()=>LiuheRootCombatArithmetic.RequireAttributes(witness with{PlayerLevel=2}),"level outside finite domain "+mode);
 var world=s.MobileTumoWorld;s.MobileTumoWorld=world with{Version=54+mode};Reject(()=>LiuheFiniteValuePolicy.Produce(s,id),"finite old version rejected "+mode);s.MobileTumoWorld=world;
 // Pure historical branches remain testable; this does NOT admit old worlds to the finite producer.
 for(int v=48;v<=53;v++)
 {
  string policy=(v%3)==0?MobileBladeRootCombatContract.RuntimeMode:(v%3)==1?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootEnduranceContract.RuntimeMode;
  string hash=v switch{48=>MobileBladeRootCombatPolicy.Hash,49=>MobileBladeRootCombatPolicy.FieldHash,50=>MobileBladeRootCombatPolicy.EnduranceHash,51=>MobileBladeRootCombatPolicy.V2Hash,52=>MobileBladeRootCombatPolicy.V2FieldHash,_=>MobileBladeRootCombatPolicy.V2EnduranceHash};
  _=LiuheRootCombatArithmetic.RequireAttributes(witness with{WorldVersion=v,WorldPolicy=policy,WorldHash=hash});Check(true,"historical pure branch "+v);
 }
 var health=mode==2?MobileBladeRootEnduranceContract.TargetHealth:MobileBladeRootEnduranceContract.StandardHealth;
 var resolved=LiuheRootCombatArithmetic.Resolve(snap,true,health.MaxHp,1,1,health,MobileDachengPassiveContract.Grant);Check(resolved.Snapshot==snap,"Resolve endurance selection "+mode);
 results.Add(new{world=world.Version,worldHash=world.Sha256,producerHash=LiuheRootCombatArithmetic.ProducerHash,arithmeticHash=LiuheRootCombatArithmetic.ArithmeticHash,castJson=json});
}
using(var pdb=File.OpenRead(Path.ChangeExtension(typeof(LiuheRootCombatArithmetic).Assembly.Location,".pdb")))
using(var provider=MetadataReaderProvider.FromPortablePdbStream(pdb))
{
 var reader=provider.GetMetadataReader();int documents=0;
 foreach(var handle in reader.Documents)
 {
  var doc=reader.GetDocument(handle);string path=reader.GetString(doc.Name);
  if(!File.Exists(path))throw new Exception("PDB source missing: "+path);
  if(!reader.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("PDB source mismatch: "+path);
  documents++;
 }
 Check(documents>300,"compiled Host PDB matches all "+documents+" source documents");
}
if(args.Length>0&&!args[0].StartsWith("--"))File.WriteAllText(args[0],JsonSerializer.Serialize(new{checks,results,scope="Real fresh Open, original weapon construction and StageSwap, finite producer, snapshot/history, isolated Store ValidateAccepted and cast JSON only; no server/listener, full transaction, old-save, client or deployment test."},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS {checks} Liuhe registered-world checks");
