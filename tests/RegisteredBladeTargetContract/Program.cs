using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
if(args.Length!=1)throw new ArgumentException("candidate-root");
string root=Path.GetFullPath(args[0]);int checks=0;
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
bool Refused(Action a){try{a();return false;}catch(ProtocolException){return true;}}
MobileSkillRuntimeConfiguration.InitializeFromFile(Path.Combine(root,MobileSkillRuntimeConfiguration.RelativePath));
using var templates=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"shared/Resources/runtime-skill-execution-templates.json")));
var json=new JsonSerializerOptions{PropertyNameCaseInsensitive=true};
var rows=templates.RootElement.GetProperty("rows").EnumerateArray().ToArray();
var learned=rows.Select(r=>MobileSkillCostDomains.Upgrade(r.GetProperty("endurance").Deserialize<MobileBladeActionDefinition>(json)!)).ToArray();
var approvedSources=new HashSet<int>{24,27,107,110};
Check(RegisteredSkillTargets.Mode=="gs-business-lua55-online-registered-root-targets-v2"&&RegisteredSkillTargets.PolicyId=="NEW-registered-root-primary3-24-27-107-110-source144-v2","distinct v2 registered mode and policy");
Check(RegisteredSkillTargets.Health==new MobileBladeTargetHealthPolicy("NEW-registered-canonical24-source144-v1",1,144,1,144),"source144 named health unchanged");
foreach(var d in learned){Check(RegisteredSkillTargets.Allows(d)==approvedSources.Contains(d.SourceSkillId),"exact current Endurance registration membership "+d.SourceSkillId);}
foreach(var row in rows.Where(r=>approvedSources.Contains(r.GetProperty("sourceSkillId").GetInt32())))
{
 var raw=row.GetProperty("endurance").Deserialize<MobileBladeActionDefinition>(json)!;
 var normal=MobileSkillCostDomains.Upgrade(row.GetProperty("standard").Deserialize<MobileBladeActionDefinition>(json)!);
 var d=MobileSkillCostDomains.Upgrade(raw);
 var requirement=d.Requirement??throw new Exception("missing requirement");var cooldown=d.Cooldown??throw new Exception("missing cooldown");
 Check(!RegisteredSkillTargets.Allows(raw)&&!RegisteredSkillTargets.Allows(normal),"legacy and wrong health-world definitions rejected "+d.SourceSkillId);
 var mutations=new Dictionary<string,MobileBladeActionDefinition>{
  ["stale config identity"]=d with{DefinitionId=d.DefinitionId[..^64]+new string('0',64)},
  ["source"]=d with{SourceSkillId=25},["display"]=d with{DisplaySkillId=11040},["level"]=d with{Level=2},
  ["digest"]=d with{ConfigurationDigest=new string('0',64)},["mana"]=d with{ManaCost=d.ManaCost+1},
  ["chant"]=d with{ChantMilliseconds=d.ChantMilliseconds+1},["channel"]=d with{ChannelMilliseconds=d.ChannelMilliseconds+1},
  ["cast"]=d with{CastMilliseconds=d.CastMilliseconds+1},["stop"]=d with{NormalStopMilliseconds=d.NormalStopMilliseconds+1},
  ["followup"]=d with{Followup=new(160,1,1,"forged")},["Qi"]=d with{AggregatedQiCost=new("forged",1,1)},
  ["weapon"]=d with{Requirement=requirement with{WeaponType=1005}},
  ["requirement amount"]=d with{Requirement=requirement with{Amount=requirement.Amount+1}},
  ["cooldown"]=d with{Cooldown=cooldown with{DurationMs=cooldown.DurationMs+1}}
 };
 // The 107/110 native roots already require1005. Mutate away from the held exact requirement.
 mutations["weapon"]=d with{Requirement=requirement with{WeaponType=requirement.WeaponType==1001?1005u:1001u}};
 foreach(var (label,bad) in mutations)Check(!RegisteredSkillTargets.Allows(bad),"full definition rejects "+label+" "+d.SourceSkillId);
 var reference=new RegisteredTargetRef(630100,new string('a',32),InstGuid.Create(1,8,1).Raw,1,MobileConfiguredSpawnCatalog.Digest,new string('b',64));
 var w=new MobileBladeRootImpactWitness{RegisteredTarget=reference,DefinitionId=d.DefinitionId,TargetUid=reference.Uid,TargetCreationGeneration=1,CastSerial=1,CastInstance=((ulong)43<<32)|1,Ordinal=1,AttackResult=2,Damage=20,HpBefore=144,HpAfter=124,MaximumHp=144,TargetHealth=RegisteredSkillTargets.Health};
 Check(RegisteredSkillTargets.Witness(w,d),"bound primary witness accepted "+d.SourceSkillId);
 Check(!RegisteredSkillTargets.Witness(w,null)&&!RegisteredSkillTargets.Witness(w,mutations["digest"])&&!RegisteredSkillTargets.Witness(w,learned.First(x=>x.SourceSkillId!=d.SourceSkillId)),"witness cannot carry an unbound or different definition "+d.SourceSkillId);
 Check(!RegisteredSkillTargets.Witness(w with{Ordinal=2},d)&&!RegisteredSkillTargets.Witness(w with{FollowupSkipReason="first-impact-lethal"},d)&&!RegisteredSkillTargets.Witness(w with{TargetCreationGeneration=2},d)&&!RegisteredSkillTargets.Witness(w with{TargetUid=630101},d),"witness ordinal/followup/creation/UID pins "+d.SourceSkillId);
 Check(RegisteredSkillTargets.Witness(w with{AttackResult=1,Damage=0,HpAfter=144},d)&&RegisteredSkillTargets.Witness(w with{Damage=144,HpAfter=0},d)&&!RegisteredSkillTargets.Witness(w with{AttackResult=1},d),"source miss and lethal receipt semantics "+d.SourceSkillId);
 var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.CompletePolicyId,PolicyVersion=3,PublicationId=new string('c',32),ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=new string('d',32),MapId=8,RuntimeMode=MobileBladeRootEnduranceContract.RuntimeMode,CasterUid=43,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=reference.WorldEpoch,TargetUid=reference.Uid,TargetCreationGeneration=1,CastSerial=1,CastInstance=w.CastInstance,Definition=d,TargetHealth=RegisteredSkillTargets.Health,MaximumHp=144,RegisteredTarget=reference};
 var impact=new MobileBladeObserverImpact{PolicyId=start.PolicyId,PolicyVersion=start.PolicyVersion,PublicationId=start.PublicationId,ObserverCharacterId=42,ObserverGeneration=1,ObserverMovementSession=start.ObserverMovementSession,MapId=8,CasterUid=43,CasterCreationGeneration=1,TargetSessionEpoch=start.TargetSessionEpoch,Witness=w};
 Check(MobileBladeObserverContract.IsStartValid(start)&&MobileBladeObserverContract.IsImpactValid(impact,start),"observer exact current primary and witness "+d.SourceSkillId);
 Check(!MobileBladeObserverContract.IsStartValid(start with{Definition=normal})&&!MobileBladeObserverContract.IsStartValid(start with{Definition=mutations["digest"]})&&!MobileBladeObserverContract.IsImpactValid(impact with{Witness=w with{Ordinal=2}},start),"observer wrong world/digest/ordinal rejected "+d.SourceSkillId);
}
var wr=new NewRegisteredTargetReference(630100,new string('a',32),InstGuid.Create(1,8,1).Raw,1,MobileConfiguredSpawnCatalog.Digest,new string('b',64));
var request=new MobileSpellCastRequest(11036,1,ObjGuid.Create(wr.Uid,10),new(1,0,1),1,new(1,0,1),new(1,0,0)){RegisteredTarget=wr};
var valid=MobileWorldCodec.EncodeSpellCastRequest(request);int suffixOffset=MobileWorldCodec.EncodeSpellCastRequest(request with{RegisteredTarget=null}).Payload.Length;
Check(BinaryPrimitives.ReadUInt32LittleEndian(valid.Payload.AsSpan(suffixOffset))==0x265001,"exact collision-checked265 suffix");
int syntaxCount=0;
foreach(int display in Enumerable.Range(0,65536).Concat(new[]{int.MinValue,-1,int.MaxValue}))
{
 bool allowed=RegisteredSkillTargets.AllowsDisplay(display),expected=display is 11017 or 11036 or 11037 or 11793 or 11798;
 if(allowed!=expected)throw new Exception("shared syntax scope "+display);
 bool encoded=!Refused(()=>MobileWorldCodec.EncodeSpellCastRequest(request with{SpellId=display}));
 byte[] bytes=(byte[])valid.Payload.Clone();BinaryPrimitives.WriteInt32LittleEndian(bytes,display);
 bool decoded=!Refused(()=>MobileWorldCodec.DecodeSpellCastRequest(new(187,bytes)));
 if(encoded!=allowed||decoded!=allowed)throw new Exception("independent compiled syntax mismatch "+display);
 if(allowed)syntaxCount++;
}
Check(syntaxCount==5,"exhaustive16-bit and signed boundary shared/encode/decode parity: exactly five displays");
byte[] obsolete=(byte[])valid.Payload.Clone();BinaryPrimitives.WriteUInt32LittleEndian(obsolete.AsSpan(suffixOffset),0x263002);
Check(Refused(()=>MobileWorldCodec.DecodeSpellCastRequest(new(187,obsolete))),"old263 registered suffix rejected without compatibility");
Check(Refused(()=>MobileWorldCodec.EncodeSpellCastRequest(request with{ConfiguredTarget=new(wr.PopulationDigest,wr.WorldInstance,1)})),"compound suffix rejected");
var ordinary=request with{SpellId=11001,RegisteredTarget=null,ConfiguredTarget=new(wr.PopulationDigest,wr.WorldInstance,1)};
var ordinaryWire=MobileWorldCodec.EncodeSpellCastRequest(ordinary);
Check(BinaryPrimitives.ReadUInt32LittleEndian(ordinaryWire.Payload.AsSpan(suffixOffset))==0x263001&&MobileWorldCodec.DecodeSpellCastRequest(ordinaryWire)==ordinary,"ordinary261/263 configured-basic suffix untouched");
Console.WriteLine(JsonSerializer.Serialize(new{checks,mode=RegisteredSkillTargets.Mode,capability=RegisteredSkillTargets.Sha256,costIdentity=MobileSkillCostDomains.SourceDigest,compiledSyntaxDisplays=syntaxCount,runtimeGameplay=false}));
