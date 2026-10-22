using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
int checks=0;void Check(bool b,string s){if(!b)throw new Exception(s);checks++;}
string key="gs-0-3-10005-base-blade-v1";
var item=new ConfiguredWeaponItemV2(key,ConfiguredWeaponViewValidation.DefinitionHash(key),900005,0x90000001,0x90000001,10,1,3,ConfiguredWeaponDefinitions.FindType(900005)!.Name,3,10005,30,1,100,0,0,0,1001,false);
var view=new ConfiguredWeaponViewV2(2,ConfiguredEquipmentManifest.Sha256,1,1,1,[item]);
var reply=new ActionResult{RequestId="select-1",RequestOpcode=Op.CharacterSelect,Success=true,ConfiguredEquipment=view};
byte[] good=WireJson.Encode(reply);bool Decode(byte[] bytes)=>ConfiguredWeaponSelectionResult.TryDecode(new(Op.Result,bytes),out _);
byte[] Mutate(Action<JsonObject> f){var n=JsonNode.Parse(good)!.AsObject();f(n);return Encoding.UTF8.GetBytes(n.ToJsonString());}
Check(Decode(good),"valid bounded selection");ConfiguredWeaponViewValidation.Validate(view,1);
Check(!ConfiguredWeaponSelectionResult.TryDecode(new(Op.Pong,good),out _),"not Pong");
Check(!Decode(WireJson.Encode(reply with{RequestOpcode=Op.Ping})),"not ping envelope");
Check(!Decode(WireJson.Encode(reply with{Success=false})),"not failed selection");
Check(!Decode(WireJson.Encode(reply with{ConfiguredEquipment=null})),"legacy parser remains separate");
Check(!Decode(Mutate(n=>n["extra"]=1)),"unknown envelope");
Check(!Decode(Mutate(n=>n["configuredEquipment"]!["extra"]=1)),"unknown view");
Check(!Decode(Mutate(n=>n["configuredEquipment"]!["items"]![0]!["extra"]=1)),"unknown item");
foreach(string field in new[]{"requestId","capabilitySha256","templateKey"})Check(!Decode(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(good).Replace("\""+field+"\":","\""+field+"\":\"duplicate\",\""+field+"\":"))),"duplicate property "+field);
Check(!Decode(new byte[131073]),"bounded bytes");
Check(!Decode(Encoding.UTF8.GetBytes("{\"extra\":[[[[[[1]]]]]]}")),"bounded depth");
Check(!Decode(WireJson.Encode(reply with{ConfiguredEquipment=view with{Items=[]}})),"empty members");
Check(!Decode(WireJson.Encode(reply with{ConfiguredEquipment=view with{Items=Enumerable.Repeat(item,65).ToArray()}})),"bounded members");
Check(!Decode(Mutate(n=>n["requestId"]=null)),"null request");
Check(!Decode(Mutate(n=>n["success"]="true")),"wrong scalar");
foreach(var bad in new[]{view with{Character=2},view with{CapabilitySha256=new string('0',64)},view with{Items=[item,item]},view with{Items=[item with{DefinitionSha256=new string('0',64)}]}}){try{ConfiguredWeaponViewValidation.Validate(bad,1);throw new Exception("accepted bad identity");}catch(InvalidDataException){checks++;}}
Console.WriteLine($"PASS strict configured selection envelope/source membership: {checks}");
