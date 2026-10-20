using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
int count=0;void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
var s=new MobileWuxiangObserverStart{PublicationId=new string('a',32),ObserverCharacterId=2,ObserverGeneration=1,ObserverMovementSession=new string('b',32),MapId=25,CasterUid=1,CasterCharacterGeneration=1,CasterCreationGeneration=7,CasterDeathGeneration=0,TargetUid=1,CastSerial=5,CastInstance=(1UL<<32)|0x40000001UL};
Check(MobileWuxiangObserverContract.IsStartValid(s),"exact self53 start");
Check(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(MobileWuxiangObserverContract.CapabilityShape))).ToLowerInvariant()==MobileWuxiangObserverContract.CapabilitySha256,"versioned exact capability digest");
Check(MobileWuxiangObserverContract.IsCapability(1,MobileWuxiangObserverContract.CapabilitySha256),"exact handshake");
foreach(var pair in new (int,string?)[]{(0,null),(1,null),(2,MobileWuxiangObserverContract.CapabilitySha256),(1,new string('0',64)),(1,MobileWuxiangObserverContract.CapabilitySha256.ToUpperInvariant())})Check(!MobileWuxiangObserverContract.IsCapability(pair.Item1,pair.Item2),"reject handshake "+pair.Item1+":"+pair.Item2);
var variants=new[]{s with{PolicyId="other"},s with{PolicyVersion=2},s with{Version=2},s with{RequestId="owner_request"},s with{PublicationId="bad"},s with{ObserverCharacterId=1},s with{ObserverGeneration=0},s with{ObserverMovementSession="bad"},s with{MapId=100},s with{CasterUid=0},s with{CasterCharacterGeneration=0},s with{CasterCreationGeneration=0},s with{CasterDeathGeneration=-1},s with{TargetUid=28732},s with{SourceSkillId=26},s with{DisplaySkillId=11043},s with{Level=2},s with{CastSerial=0},s with{CastInstance=0},s with{CastInstance=(1UL<<32)|0x80000001UL},s with{CastInstance=(2UL<<32)|0x40000001UL},s with{ChantMs=1},s with{ChannelMs=1},s with{CastMs=501}};
foreach(var value in variants)Check(!MobileWuxiangObserverContract.IsStartValid(value),"strict public shape variant "+count);
var bytes=WireJson.Encode(s);Check(MobileWuxiangObserverContract.IsStartValid(WireJson.Decode<MobileWuxiangObserverStart>(bytes)),"production WireJson roundtrip");
var json=Encoding.UTF8.GetString(bytes);foreach(var term in new[]{"remainingPool","manaCost","resources","requestHash","inputs","definition","targetHealth","counters","seed"})Check(!json.Contains('"'+term+'"',StringComparison.OrdinalIgnoreCase),"no private/attack key "+term);
foreach(var field in new[]{"sourceSkillId","displaySkillId","casterUid","targetUid","policyId","castMs"})
{var node=JsonNode.Parse(bytes)!.AsObject();node.Remove(field);bool rejected=false;try{WireJson.Decode<MobileWuxiangObserverStart>(Encoding.UTF8.GetBytes(node.ToJsonString()));}catch(JsonException){rejected=true;}Check(rejected,"missing required "+field);}
{var node=JsonNode.Parse(bytes)!.AsObject();node["remainingPool"]=1030;bool rejected=false;try{WireJson.Decode<MobileWuxiangObserverStart>(Encoding.UTF8.GetBytes(node.ToJsonString()));}catch(JsonException){rejected=true;}Check(rejected,"private extra field rejected");}
Check(!MobileBladeObserverContract.IsStartValid(new MobileBladeObserverStart{PolicyId=MobileWuxiangObserverContract.PolicyId}),"old NPC shape unchanged");
Console.WriteLine("WUXIANG_OBSERVER_CONTRACT_FINALPASS "+count);
