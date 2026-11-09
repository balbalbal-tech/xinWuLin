using System.Text;
using Jianxia2.Client.Business;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using XinWuLin.All31Combat;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
if(args.Length==5&&args[0]=="--native-bag-server"){await NativeBagServer.Run(args[1],args[2],args[3],args[4]);return;}
if(args.Length!=4)throw new ArgumentException("repository new-test-root old-schema13-fixture maps-directory");
string config=Path.Combine(args[0],"config/new-configured-world"),work=Path.GetFullPath(args[1]);
if(Directory.Exists(work))throw new InvalidDataException("fresh_test_root_required");Directory.CreateDirectory(work);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));
var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
var deployment=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz")).GuideBinding!.Deployment;
var creation=OrdinaryGenericFreshCreationPolicy.CreateNamed("训练测试",1);var position=new QuestWorldPosition(25,1,1,74.416,0,79.4823);
int checks=0;void Check(bool v,string n){if(!v)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or QuestStoreConflictException or QuestStoreFaultedException or IOException or JsonException or InvalidOperationException){checks++;Console.WriteLine("PASS "+n);return;}throw new Exception("accepted "+n);}
FreshCombatQuestStore Create(string p)=>FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(p,policy,position,registry,deployment,creation);
FreshCombatQuestStore Open(string p)=>FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(p,policy,registry,deployment,creation);
string path=Path.Combine(work,"schema15");byte[] saved;
using(var store=Create(path))
{
 var initial=store.Read();using var doc=JsonDocument.Parse(store.ReadCommittedBytes());
 Check(store.IsMultiPartEquipmentProfile&&doc.RootElement.GetProperty("schemaVersion").GetInt32()==15,"actual_schema15_profile");
 Check(initial.MultiEquipment is{Version:1,Revision:0}&&initial.MultiEquipment.Instances.IsEmpty&&initial.MultiEquipment.Locations.IsEmpty&&initial.Equipment is null&&initial.Inventory.IsEmpty,"fresh_empty_ownership_no_import");
 var retired=store.BindAuthenticatedOwner(initial.CharacterId);var live=store.BindAuthenticatedOwner(initial.CharacterId);var nextPosition=initial.Position with{Revision=initial.Position.Revision+1};
 Reject(()=>store.UpdateWorld(retired,initial,nextPosition),"retired_lease_still_rejected");
 var next=store.UpdateWorld(live,initial,nextPosition);
 Check(next.StoreRevision==1&&next.MultiEquipment is{Revision:0}&&next.MultiEquipment.Instances.IsEmpty&&next.Inventory.IsEmpty,"real_commit_preserves_empty_partition");
 Reject(()=>store.UpdateWorld(live,initial,nextPosition),"old_snapshot_still_rejected");
 saved=store.ReadCommittedBytes();
}
using(var store=Open(path)){Check(store.ReadCommittedBytes().SequenceEqual(saved)&&store.Read().MultiEquipment!.Instances.IsEmpty,"strict_reopen_preserves_canonical_bytes");store.VerifyHistoryBytes();Check(true,"actual_history_bytes_valid");}
Reject(()=>{using var s=Create(path);},"no_overwrite_or_migration");
Reject(()=>{using var s=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(path,policy,registry,deployment,creation);},"schema13_api_cannot_open_schema15");
Reject(()=>{using var s=FreshCombatQuestStore.OpenOrdinaryGeneric(path,policy,registry,deployment,creation);},"schema12_api_cannot_open_schema15");
void Copy(string source,string destination){Directory.CreateDirectory(destination);foreach(string f in Directory.GetFiles(source))File.Copy(f,Path.Combine(destination,Path.GetFileName(f)));}
void Corrupt(string name,Func<string,string> change)
{
 string destination=Path.Combine(work,"bad-"+name);Copy(path,destination);
 string cf=Directory.GetFiles(destination,"commit-*.json").Order(StringComparer.Ordinal).Last();var commit=JsonNode.Parse(File.ReadAllBytes(cf))!.AsObject();
 string original=File.ReadAllText(Path.Combine(destination,commit["aggregateFile"]!.GetValue<string>()));string altered=change(original);if(altered==original)throw new Exception("unchanged mutation "+name);
 byte[] bytes=Encoding.UTF8.GetBytes(altered);string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();string file="state-"+hash+".json";File.WriteAllBytes(Path.Combine(destination,file),bytes);commit["aggregateSha256"]=hash;commit["aggregateFile"]=file;File.WriteAllText(cf,commit.ToJsonString());
 Reject(()=>{using var s=Open(destination);},"semantic_recovery_rejects_"+name);
}
Corrupt("invented-instance",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instances"]=new JsonArray(new string('a',64));return a.ToJsonString();});
Corrupt("invented-location",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["locations"]=new JsonArray("worn:0");return a.ToJsonString();});
Corrupt("revision",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["revision"]=1;return a.ToJsonString();});
Corrupt("missing-revision",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!.AsObject().Remove("revision");return a.ToJsonString();});
Corrupt("version",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["version"]=2;return a.ToJsonString();});
Corrupt("missing",raw=>{var a=JsonNode.Parse(raw)!.AsObject();a.Remove("multiEquipment");return a.ToJsonString();});
Corrupt("unknown-field",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["admin"]=true;return a.ToJsonString();});
Corrupt("duplicate-field",raw=>raw.Replace("\"version\":1","\"version\":1,\"version\":1"));
Corrupt("wrong-schema",raw=>raw.Replace("\"schemaVersion\":15","\"schemaVersion\":14"));
string oldCopy=Path.Combine(work,"old13-copy");Copy(args[2],oldCopy);byte[] beforeOld;
using(var old=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(oldCopy,policy,registry,deployment,creation))
{beforeOld=old.ReadCommittedBytes();Check(old.Read().MultiEquipment is null&&!Encoding.UTF8.GetString(beforeOld).Contains("multiEquipment"),"old_original_dll_save_has_no_new_field");}
using(var old=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(oldCopy,policy,registry,deployment,creation))Check(old.ReadCommittedBytes().SequenceEqual(beforeOld),"old13_reopen_exact_bytes_no_migration");
Reject(()=>{using var s=Open(oldCopy);},"new_api_rejects_old_profile");
foreach(int schema in new[]{12,13,14})
{
 string legacy=Path.Combine(work,"fresh-old-"+schema);byte[] raw;
 FreshCombatQuestStore CreateOld()=>schema switch{12=>FreshCombatQuestStore.CreateOrdinaryGeneric(legacy,policy,position,registry,deployment,creation),13=>FreshCombatQuestStore.CreateTrainingEquipmentGeneric(legacy,policy,position,registry,deployment,creation),_=>FreshCombatQuestStore.CreateTrainingDamageGeneric(legacy,policy,position,registry,deployment,creation)};
 FreshCombatQuestStore OpenOld()=>schema switch{12=>FreshCombatQuestStore.OpenOrdinaryGeneric(legacy,policy,registry,deployment,creation),13=>FreshCombatQuestStore.OpenTrainingEquipmentGeneric(legacy,policy,registry,deployment,creation),_=>FreshCombatQuestStore.OpenTrainingDamageGeneric(legacy,policy,registry,deployment,creation)};
 using(var store=CreateOld())
 {
  var before=store.Read();var owner=store.BindAuthenticatedOwner(before.CharacterId);
  Reject(()=>store.ClaimMultiPartTrainingWeapon(owner,before,new string('c',32)),"old_profile_cannot_claim_"+schema);
  _=store.UpdateWorld(owner,before,before.Position with{Revision=before.Position.Revision+1});raw=store.ReadCommittedBytes();using var document=JsonDocument.Parse(raw);
  Check(document.RootElement.GetProperty("schemaVersion").GetInt32()==schema&&!document.RootElement.TryGetProperty("multiEquipment",out _),"old_schema_write_omits_new_field_"+schema);
 }
 using(var store=OpenOld())Check(store.ReadCommittedBytes().SequenceEqual(raw)&&store.Read().MultiEquipment is null,"old_schema_reopen_unchanged_"+schema);
 Reject(()=>{using var store=Open(legacy);},"no_implicit_old_profile_import_"+schema);
}
// Explicit v1->v2 issuance uses the real compiled Store, with no imported item or legacy inventory delta.
path=Path.Combine(work,"claim15");byte[] claimedBytes;string issued;
using(var store=Create(path))
{
 var before=store.Read();var retired=store.BindAuthenticatedOwner(before.CharacterId);var lease=store.BindAuthenticatedOwner(before.CharacterId);
 Reject(()=>store.ClaimMultiPartTrainingWeapon(retired,before,new string('a',32)),"claim_retired_lease");
 Reject(()=>store.ClaimMultiPartTrainingWeapon(lease,before,"invalid"),"claim_invalid_operation");
 Check(store.Read().StoreRevision==0,"failed_claim_no_write");
 var after=store.ClaimMultiPartTrainingWeapon(lease,before,new string('a',32));var p=after.MultiEquipment!;issued=p.Instance!.InstanceId;
 Check(p.Version==2&&p.Revision==1&&p.Instances.Length==1&&p.Instances[0]==issued&&issued.Length==64&&p.Locations.SequenceEqual(new[]{"bag:0"}),"real_claim_registers_one_full_identity_and_location");
 XinWuLin.All31Combat.NewOwnedTrainingWeaponPolicy.Validate(p.Instance,after.CharacterId,p.Claim!.ReceiptSha256);Check(true,"source_row_stats_owner_claim_validated");
 Check(after.StoreRevision==1&&after.Inventory.IsEmpty&&after.Equipment is null&&after.Position==before.Position,"claim_no_legacy_inventory_or_world_mutation");
 Reject(()=>store.ClaimMultiPartTrainingWeapon(lease,before,new string('b',32)),"claim_stale_cas");
 Reject(()=>store.ClaimMultiPartTrainingWeapon(lease,after,new string('a',32)),"claim_replay");
 Reject(()=>store.ClaimMultiPartTrainingWeapon(lease,after,new string('b',32)),"claim_duplicate_new_operation");
 var moved=store.UpdateWorld(lease,after,after.Position with{Revision=after.Position.Revision+1});
 Check(JsonSerializer.Serialize(moved.MultiEquipment)==JsonSerializer.Serialize(p)&&moved.Inventory.IsEmpty,"unrelated_commit_preserves_ownership");claimedBytes=store.ReadCommittedBytes();
}
using(var store=Open(path)){Check(store.ReadCommittedBytes().SequenceEqual(claimedBytes)&&store.Read().MultiEquipment!.Instances[0]==issued,"claimed_cold_reopen_exact_bytes");store.VerifyHistoryBytes();Check(true,"claim_history_verified");}
Corrupt("claim-owner",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instance"]!["characterId"]="foreign";return a.ToJsonString();});
Corrupt("claim-location",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["locations"]=new JsonArray("worn:2");return a.ToJsonString();});
Corrupt("claim-duplicate-instance",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instances"]=new JsonArray(issued,issued);return a.ToJsonString();});
Corrupt("claim-source",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instance"]!["sourceRowSha256"]=new string('0',64);return a.ToJsonString();});
Corrupt("claim-revert",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]=JsonNode.Parse("{\"version\":1,\"revision\":0,\"instances\":[],\"locations\":[]}");return a.ToJsonString();});
using(var store=Open(path))
{
 var before=store.Read();var p=before.MultiEquipment!;var retired=store.BindAuthenticatedOwner(before.CharacterId);var owner=store.BindAuthenticatedOwner(before.CharacterId);int gen=p.Instance!.Generation;
 Reject(()=>store.EquipMultiPartTrainingWeapon(retired,before,new string('d',32),issued,gen),"equip_retired_lease");
 Reject(()=>store.EquipMultiPartTrainingWeapon(owner,before,new string('d',32),new string('0',64),gen),"equip_wrong_instance");
 Reject(()=>store.EquipMultiPartTrainingWeapon(owner,before,new string('d',32),issued,gen+1),"equip_wrong_generation");
 Reject(()=>store.EquipMultiPartTrainingWeapon(owner,before,p.Claim!.OperationId,issued,gen),"equip_claim_operation_replay");
 Reject(()=>store.UnequipMultiPartTrainingWeapon(owner,before,new string('d',32),issued,gen),"unequip_unworn");
 Check(store.Read().StoreRevision==before.StoreRevision,"rejected_moves_no_commit");
 var worn=store.EquipMultiPartTrainingWeapon(owner,before,new string('d',32),issued,gen);
 Check(worn.MultiEquipment is{Version:3,Revision:2}&&worn.MultiEquipment.Locations[0]=="worn:2"&&worn.MultiEquipment.Instance==p.Instance&&worn.Inventory.IsEmpty,"actual_equip_conserves_instance_and_legacy_inventory");
 Reject(()=>store.EquipMultiPartTrainingWeapon(owner,worn,new string('e',32),issued,gen),"equip_already_worn");
 Reject(()=>store.UnequipMultiPartTrainingWeapon(owner,before,new string('e',32),issued,gen),"unequip_stale_root");
 var bag=store.UnequipMultiPartTrainingWeapon(owner,worn,new string('e',32),issued,gen);
 Check(bag.MultiEquipment is{Revision:3}&&bag.MultiEquipment.Locations[0]=="bag:0"&&bag.MultiEquipment.Instance==p.Instance&&bag.MultiEquipment.Claim==p.Claim,"actual_unequip_conserves_source_and_claim");
 Reject(()=>store.EquipMultiPartTrainingWeapon(owner,bag,new string('d',32),issued,gen),"equip_old_move_replay");
 var again=store.EquipMultiPartTrainingWeapon(owner,bag,new string('f',32),issued,gen);
 var moved=store.UpdateWorld(owner,again,again.Position with{Revision=again.Position.Revision+1});
 Check(moved.MultiEquipment!.Moves!.Value.Length==3&&moved.MultiEquipment.Locations[0]=="worn:2"&&moved.MultiEquipment.Instance==p.Instance,"three_moves_and_world_commit_preserve_owned_identity");claimedBytes=store.ReadCommittedBytes();
}
using(var store=Open(path)){Check(store.ReadCommittedBytes().SequenceEqual(claimedBytes)&&store.Read().MultiEquipment!.Locations[0]=="worn:2","worn_cold_reopen_exact_bytes");store.VerifyHistoryBytes();Check(true,"move_history_verified");}
Corrupt("move-location",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["locations"]=new JsonArray("bag:0");return a.ToJsonString();});
Corrupt("move-receipt",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["moves"]![0]!["beforeAggregateSha256"]=new string('0',64);return a.ToJsonString();});
Corrupt("move-missing",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!.AsObject().Remove("moves");return a.ToJsonString();});
Corrupt("move-instance-generation",raw=>{var a=JsonNode.Parse(raw)!;a["multiEquipment"]!["instance"]!["generation"]=2;return a.ToJsonString();});
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>())
{
 string target=Path.Combine(work,"move-fault-"+point);string identity;
 using(var seed=Create(target)){var b=seed.Read();var owner=seed.BindAuthenticatedOwner(b.CharacterId);identity=seed.ClaimMultiPartTrainingWeapon(owner,b,new string('a',32)).MultiEquipment!.Instance!.InstanceId;}
 var injector=new MoveInjector(point);
 using(var store=FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(target,policy,registry,deployment,creation,injector))
 {
  var b=store.Read();var owner=store.BindAuthenticatedOwner(b.CharacterId);injector.Armed=true;
  Reject(()=>store.EquipMultiPartTrainingWeapon(owner,b,new string('b',32),identity,b.MultiEquipment!.Instance!.Generation),"move_fault_not_success_"+point);
  Check(store.IsFaulted,"move_fault_latches_unknown_"+point);
  Reject(()=>store.EquipMultiPartTrainingWeapon(owner,b,new string('c',32),identity,b.MultiEquipment!.Instance!.Generation),"move_fault_no_retry_"+point);
 }
 using(var recovered=Open(target))
 {
  bool published=point is QuestStoreFaultPoint.AfterCommitPublish or QuestStoreFaultPoint.AfterCommitDirectorySync;var b=recovered.Read();var p=b.MultiEquipment!;
  Check(b.StoreRevision==(published?2:1)&&p.Revision==(published?2:1)&&p.Locations[0]==(published?"worn:2":"bag:0"),"move_recovery_whole_old_or_new_"+point);
  Check(p.Instance!.InstanceId==identity&&p.Instances.Length==1&&p.Instances[0]==identity&&b.Inventory.IsEmpty,"move_recovery_conserves_one_owned_instance_"+point);
 }
}
string servicePath=Path.Combine(work,"service");
using(var store=Create(servicePath))
{
 var b=store.Read();var lease=store.BindAuthenticatedOwner(b.CharacterId);var claimed=store.ClaimMultiPartTrainingWeapon(lease,b,new string('a',32));long now=100;bool active=true;
 using var service=new MultiPartEquipmentService(new object(),store,lease,()=>active,()=>now);
 MultiPartMoveRequest Request(long id,MultiPartMoveAction action){var r=store.Read();return new(id,r.StoreRevision,r.AggregateSha256,r.MultiEquipment!.Instance!.InstanceId,r.MultiEquipment.Instance.Generation,action);}
 using(var malformed=new MultiPartEquipmentService(new object(),store,lease,()=>active,()=>now))
 {
  Reject(()=>malformed.Prepare(Request(1,(MultiPartMoveAction)42)),"service_unknown_action");
  Reject(()=>malformed.Prepare(Request(2,MultiPartMoveAction.Equip) with{Generation=2}),"service_wrong_generation");
  Reject(()=>malformed.Prepare(Request(3,MultiPartMoveAction.Equip) with{AggregateSha256=new string('0',64)}),"service_wrong_root_hash");
 }
 var original=store.ReadCommittedBytes();var first=service.Prepare(Request(1,MultiPartMoveAction.Equip));Check(store.ReadCommittedBytes().SequenceEqual(original),"service_prepare_is_read_only");
 Reject(()=>service.Confirm(2,Guid.NewGuid()),"service_wrong_ticket");Reject(()=>service.Confirm(3,first.Token),"service_ticket_consumed_on_failure");
 var expired=service.Prepare(Request(4,MultiPartMoveAction.Equip));now=expired.ExpiresAtMilliseconds;Reject(()=>service.Confirm(5,expired.Token),"service_expiry_boundary");
 var cancel=service.Prepare(Request(6,MultiPartMoveAction.Equip));service.Cancel();Reject(()=>service.Confirm(7,cancel.Token),"service_cancel");
 var stale=service.Prepare(Request(8,MultiPartMoveAction.Equip));var r=store.Read();store.UpdateWorld(lease,r,r.Position with{Revision=r.Position.Revision+1});Reject(()=>service.Confirm(9,stale.Token),"service_intervening_store_commit");
 Reject(()=>service.Prepare(Request(9,MultiPartMoveAction.Equip)),"service_sequence_replay");
 var ticket=service.Prepare(Request(10,MultiPartMoveAction.Equip));var worn=service.Confirm(11,ticket.Token);Check(worn.MultiEquipment!.Locations[0]=="worn:2","service_actual_store_equip");
 Reject(()=>service.Confirm(12,ticket.Token),"service_confirm_replay");
 var off=service.Prepare(Request(13,MultiPartMoveAction.Unequip));var bag=service.Confirm(14,off.Token);Check(bag.MultiEquipment!.Locations[0]=="bag:0"&&bag.MultiEquipment.Instance==claimed.MultiEquipment!.Instance,"service_actual_store_unequip_conservation");
 var inactive=service.Prepare(Request(15,MultiPartMoveAction.Equip));active=false;Reject(()=>service.Confirm(16,inactive.Token),"service_retired_connection");active=true;
 var retired=service.Prepare(Request(17,MultiPartMoveAction.Equip));_=store.BindAuthenticatedOwner(b.CharacterId);Reject(()=>service.Confirm(18,retired.Token),"service_actual_store_lease_recheck");
 Check(store.Read().MultiEquipment!.Locations[0]=="bag:0","service_denials_preserve_location");service.Dispose();Reject(()=>service.Prepare(Request(19,MultiPartMoveAction.Equip)),"service_disposed");
}
using(var reopened=Open(servicePath)){Check(reopened.Read().MultiEquipment!.Locations[0]=="bag:0"&&reopened.Read().MultiEquipment!.Moves!.Value.Length==2,"service_cold_reopen_only_two_confirmed_moves");reopened.VerifyHistoryBytes();}
var prepareWire=new NewMultiPartEquipmentRequest(1,NewMultiPartEquipmentProtocol.Mode,1,NewMultiPartOperation.Prepare,NewMultiPartAction.Equip,1,new string('a',64),new string('b',64),1,Guid.Empty);
var confirmWire=prepareWire with{Operation=NewMultiPartOperation.Confirm,Action=NewMultiPartAction.None,StoreRevision=-1,AggregateSha256="",InstanceId="",Generation=0,Ticket=Guid.NewGuid()};
foreach(var wire in new[]{prepareWire,prepareWire with{Action=NewMultiPartAction.Unequip},confirmWire,confirmWire with{Operation=NewMultiPartOperation.Cancel,Ticket=Guid.Empty}})
 Check(NewMultiPartEquipmentProtocol.Decode(NewMultiPartEquipmentProtocol.Encode(wire))==wire,"wire_roundtrip_"+wire.Operation+wire.Action);
byte[] canonical=NewMultiPartEquipmentProtocol.Encode(prepareWire);string json=Encoding.UTF8.GetString(canonical);
foreach(var invalid in new[]{json+" ",json.Replace("\"version\":1","\"version\":1,\"version\":1"),json.Replace("\"version\":1,",""),json.Replace("\"version\":1","\"version\":1,\"extra\":true"),json.Replace("\"generation\":1","\"generation\":1.0"),json.Replace("\"version\":1","\"Version\":1")})
 Reject(()=>NewMultiPartEquipmentProtocol.Decode(Encoding.UTF8.GetBytes(invalid)),"wire_rejects_ambiguous_json");
Reject(()=>NewMultiPartEquipmentProtocol.Decode(new byte[769]),"wire_size_bound");Reject(()=>NewMultiPartEquipmentProtocol.Decode(canonical.AsSpan(0,canonical.Length-1)),"wire_truncation");
foreach(var invalid in new[]{prepareWire with{Version=2},prepareWire with{Mode="legacy"},prepareWire with{RequestId=0},prepareWire with{Operation=(NewMultiPartOperation)99},prepareWire with{Action=NewMultiPartAction.None},prepareWire with{Generation=0},prepareWire with{InstanceId=new string('A',64)},prepareWire with{StoreRevision=-1},prepareWire with{Ticket=Guid.NewGuid()},confirmWire with{InstanceId=new string('a',64)},confirmWire with{Action=NewMultiPartAction.Equip},confirmWire with{Ticket=Guid.Empty}})
 Reject(()=>NewMultiPartEquipmentProtocol.Encode(invalid),"wire_rejects_payload_shape");
string wirePath=Path.Combine(work,"decoded-service");
using(var store=Create(wirePath))
{
 var initial=store.Read();var lease=store.BindAuthenticatedOwner(initial.CharacterId);var root=store.ClaimMultiPartTrainingWeapon(lease,initial,new string('a',32));
 using var service=new MultiPartEquipmentService(new object(),store,lease,()=>true,()=>100);
 var request=prepareWire with{StoreRevision=root.StoreRevision,AggregateSha256=root.AggregateSha256,InstanceId=root.MultiEquipment!.Instance!.InstanceId,Generation=root.MultiEquipment.Instance.Generation};
 var decoded=NewMultiPartEquipmentProtocol.Decode(NewMultiPartEquipmentProtocol.Encode(request));
 var prompt=service.Prepare(new(decoded.RequestId,decoded.StoreRevision,decoded.AggregateSha256,decoded.InstanceId,decoded.Generation,decoded.Action==NewMultiPartAction.Equip?MultiPartMoveAction.Equip:MultiPartMoveAction.Unequip));
 var confirm=NewMultiPartEquipmentProtocol.Decode(NewMultiPartEquipmentProtocol.Encode(confirmWire with{RequestId=2,Ticket=prompt.Token}));
 var worn=service.Confirm(confirm.RequestId,confirm.Ticket);Check(worn.MultiEquipment!.Locations[0]=="worn:2"&&worn.MultiEquipment.Instance==root.MultiEquipment.Instance,"decoded_request_to_real_service_to_store");
}
using(var reopened=Open(wirePath))Check(reopened.Read().MultiEquipment!.Locations[0]=="worn:2","decoded_service_cold_reopen");
var sampleView=new NewMultiPartEquipmentView(1,new string('a',64),new string('b',64),1,"bag:0",new string('c',64));
var preparedReply=new NewMultiPartEquipmentReply(1,NewMultiPartEquipmentProtocol.Mode,1,NewMultiPartReplyCode.Prepared,Guid.NewGuid(),10000,sampleView);
foreach(var code in Enum.GetValues<NewMultiPartReplyCode>())
{
 var reply=code==NewMultiPartReplyCode.Prepared?preparedReply:preparedReply with{Code=code,Ticket=Guid.Empty,LifetimeMilliseconds=0,State=code==NewMultiPartReplyCode.Committed?sampleView:null};
 Check(NewMultiPartEquipmentProtocol.DecodeReply(NewMultiPartEquipmentProtocol.EncodeReply(reply))==reply,"reply_roundtrip_"+code);
}
foreach(var bad in new[]{preparedReply with{Code=(NewMultiPartReplyCode)99},preparedReply with{Ticket=Guid.Empty},preparedReply with{LifetimeMilliseconds=9999},preparedReply with{State=null},preparedReply with{State=sampleView with{Location="worn:0"}},preparedReply with{State=sampleView with{InstanceId="short"}},preparedReply with{Code=NewMultiPartReplyCode.Rejected},preparedReply with{Version=2},preparedReply with{State=sampleView with{ReceiptSha256=""}}})
 Reject(()=>NewMultiPartEquipmentProtocol.EncodeReply(bad),"reply_invalid_shape");
string replyJson=Encoding.UTF8.GetString(NewMultiPartEquipmentProtocol.EncodeReply(preparedReply));
foreach(var bad in new[]{replyJson+" ",replyJson.Replace("\"version\":1","\"version\":1,\"version\":1"),replyJson.Replace("\"version\":1,",""),replyJson.Replace("\"generation\":1","\"generation\":1,\"secret\":true")})
 Reject(()=>NewMultiPartEquipmentProtocol.DecodeReply(Encoding.UTF8.GetBytes(bad)),"reply_ambiguous_json");
Reject(()=>NewMultiPartEquipmentProtocol.DecodeReply(new byte[1025]),"reply_byte_limit");
string framePath=Path.Combine(work,"frame-service");
using(var store=Create(framePath))
{
 var b=store.Read();var lease=store.BindAuthenticatedOwner(b.CharacterId);var root=store.ClaimMultiPartTrainingWeapon(lease,b,new string('a',32));
 using var service=new MultiPartEquipmentService(new object(),store,lease,()=>true,()=>100);
 NewMultiPartEquipmentReply Send(NewMultiPartEquipmentRequest r)=>NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(r)));
 var req=prepareWire with{StoreRevision=root.StoreRevision,AggregateSha256=root.AggregateSha256,InstanceId=root.MultiEquipment!.Instance!.InstanceId};
 var prepared=Send(req);Check(prepared.Code==NewMultiPartReplyCode.Prepared&&prepared.State!.Location=="bag:0"&&store.Read().StoreRevision==root.StoreRevision,"frame_prepare_reply_no_mutation");
 var committed=Send(confirmWire with{RequestId=2,Ticket=prepared.Ticket});Check(committed.Code==NewMultiPartReplyCode.Committed&&committed.State!.Location=="worn:2"&&committed.State.AggregateSha256==store.Read().AggregateSha256,"frame_confirm_reply_actual_root");
 var replay=Send(confirmWire with{RequestId=3,Ticket=prepared.Ticket});Check(replay.Code==NewMultiPartReplyCode.Rejected&&replay.State is null,"frame_replay_no_success_or_state_leak");
 var cancel=confirmWire with{RequestId=4,Operation=NewMultiPartOperation.Cancel,Ticket=Guid.Empty};Check(Send(cancel).Code==NewMultiPartReplyCode.Cancelled,"frame_cancel_reply");Check(Send(cancel).Code==NewMultiPartReplyCode.Rejected,"frame_cancel_sequence_replay");
}
string unknownPath=Path.Combine(work,"frame-unknown");
using(var seed=Create(unknownPath)){var b=seed.Read();seed.ClaimMultiPartTrainingWeapon(seed.BindAuthenticatedOwner(b.CharacterId),b,new string('a',32));}
var frameInjector=new MoveInjector(QuestStoreFaultPoint.AfterCommitPublish);
using(var store=FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(unknownPath,policy,registry,deployment,creation,frameInjector))
{
 var b=store.Read();var owner=store.BindAuthenticatedOwner(b.CharacterId);using var service=new MultiPartEquipmentService(new object(),store,owner,()=>true,()=>100);
 var req=prepareWire with{StoreRevision=b.StoreRevision,AggregateSha256=b.AggregateSha256,InstanceId=b.MultiEquipment!.Instance!.InstanceId};
 var prepared=NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(req)));frameInjector.Armed=true;
 var response=NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(confirmWire with{RequestId=2,Ticket=prepared.Ticket})));
 Check(response.Code==NewMultiPartReplyCode.OutcomeUnknown&&response.State is null&&response.Ticket==Guid.Empty,"frame_postpublish_failure_not_reported_as_rejection_or_success");
 var retry=NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(req with{RequestId=3})));Check(retry.Code==NewMultiPartReplyCode.OutcomeUnknown&&store.IsFaulted,"frame_unknown_latched_no_retry");
}
using(var recovered=Open(unknownPath))Check(recovered.Read().MultiEquipment!.Locations[0]=="worn:2","frame_unknown_recovery_whole_committed_state");
string enteredPath=Path.Combine(work,"entered-session");
using(var store=Create(enteredPath))
{
 var b=store.Read();var lease=store.BindAuthenticatedOwner(b.CharacterId);var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};
 var live=new TrustedCombatContext(b.CharacterId,b.ConnectionGeneration+1,pos,true);var geometry=new EnteredGeometry();bool active=true;var gate=new object();
 using var journal=store.PrepareMapEntry(lease,b,()=>live,geometry);
 Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live,()=>active,MultiPartEquipmentSessionFactory.IdentitySha256),"factory_rejects_prepared_but_uncommitted_map");
 var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);
 using var core=WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,b.CharacterId,journal,geometry);
 using(var legacy=FreshCombatQuestStore.OpenTrainingEquipmentGeneric(oldCopy,policy,registry,deployment,creation))
 {
  var old=legacy.Read();var oldLease=legacy.BindAuthenticatedOwner(old.CharacterId);var bytes=legacy.ReadCommittedBytes();
  Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,legacy,oldLease,journal,()=>live,()=>active,MultiPartEquipmentSessionFactory.IdentitySha256),"factory_rejects_legacy_profile_without_migration");
  Check(legacy.ReadCommittedBytes().SequenceEqual(bytes),"factory_legacy_refusal_preserves_bytes");
 }
 Check(store.Read().ConnectionGeneration==live.ConnectionGeneration&&store.IsCurrentMapOwner(lease,journal,b.CharacterId,live.ConnectionGeneration,(uint)pos.MapId,pos.MapEpoch),"factory_test_actual_core_committed_map_owner");
 Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live,()=>active,new string('0',64)),"factory_wrong_identity");
 Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live with{ConnectionGeneration=live.ConnectionGeneration+1},()=>active,MultiPartEquipmentSessionFactory.IdentitySha256),"factory_wrong_live_generation");
 Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live with{Alive=false},()=>active,MultiPartEquipmentSessionFactory.IdentitySha256),"factory_dead_live_context");
 var claimed=store.ClaimMultiPartTrainingWeapon(lease,store.Read(),new string('a',32));byte[] beforeFactory=store.ReadCommittedBytes();
 using var service=MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live,()=>active,MultiPartEquipmentSessionFactory.IdentitySha256,()=>100);
 Check(store.ReadCommittedBytes().SequenceEqual(beforeFactory),"factory_creation_does_not_write_or_grant");
 NewMultiPartEquipmentRequest Req(long id,NewMultiPartAction action){var r=store.Read();return prepareWire with{RequestId=id,Action=action,StoreRevision=r.StoreRevision,AggregateSha256=r.AggregateSha256,InstanceId=r.MultiEquipment!.Instance!.InstanceId};}
 NewMultiPartEquipmentReply Send(NewMultiPartEquipmentRequest r)=>NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(r)));
 var ready=Send(Req(1,NewMultiPartAction.Equip));Check(ready.Code==NewMultiPartReplyCode.Prepared,"entered_service_prepares");
 live=live with{Position=live.Position with{X=live.Position.X+0.1,Revision=live.Position.Revision+1}};
 Check(Send(confirmWire with{RequestId=2,Ticket=ready.Ticket}).Code==NewMultiPartReplyCode.Rejected&&store.Read().MultiEquipment!.Locations[0]=="bag:0","entered_service_live_uncommitted_pose_rejects_confirm");
 live=live with{Position=store.Read().Position};var again=Send(Req(3,NewMultiPartAction.Equip));
 Check(Send(confirmWire with{RequestId=4,Ticket=again.Ticket}).Code==NewMultiPartReplyCode.Committed,"entered_service_real_map_equip");
 var off=Send(Req(5,NewMultiPartAction.Unequip));active=false;
 Check(Send(confirmWire with{RequestId=6,Ticket=off.Ticket}).Code==NewMultiPartReplyCode.Rejected,"entered_service_connection_retirement");active=true;
 journal.Dispose();Check(Send(Req(7,NewMultiPartAction.Unequip)).Code==NewMultiPartReplyCode.Rejected,"entered_service_retired_journal");
 Reject(()=>MultiPartEquipmentSessionFactory.Create(gate,store,lease,journal,()=>live,()=>active,MultiPartEquipmentSessionFactory.IdentitySha256),"factory_cannot_rebind_retired_map");
 Check(store.Read().MultiEquipment!.Instance==claimed.MultiEquipment!.Instance,"entered_service_conserves_source_instance");
}
using(var reopened=Open(enteredPath))Check(reopened.Read().MultiEquipment!.Locations[0]=="worn:2","entered_session_cold_reopen_committed_result");
var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(args[0],"config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath(args[3]),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
NewConfiguredManualLevelWorldSave World(string path,bool multipart,bool damage=false)=>new(path,catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,creation,trainingDamage:damage,multiPartEquipment:multipart);
string worldPath=Path.Combine(work,"world15");byte[] worldAggregate,worldMarker;
using(var save=World(worldPath,true))
{
 Check(save.Aggregate.IsMultiPartEquipmentProfile&&save.Aggregate.StorageSchemaVersion==15&&save.OwnerLease is null&&save.ConnectionGeneration==0,"actual_worldsave_selects_schema15_without_authenticating");
 worldAggregate=save.Aggregate.ReadCommittedBytes();worldMarker=File.ReadAllBytes(Path.Combine(worldPath,NewConfiguredManualLevelWorldSave.Marker));
 Check(Encoding.UTF8.GetString(worldMarker).Contains(MultiPartEquipmentSessionFactory.IdentitySha256),"worldsave_marker_binds_session_identity");
 Check(!save.Authorize("not-a-valid-credential")&&save.OwnerLease is null&&save.Aggregate.ReadCommittedBytes().SequenceEqual(worldAggregate),"worldsave_bad_authorization_does_not_bind_or_write");
}
using(var reopened=World(worldPath,true))Check(reopened.Aggregate.ReadCommittedBytes().SequenceEqual(worldAggregate)&&File.ReadAllBytes(Path.Combine(worldPath,NewConfiguredManualLevelWorldSave.Marker)).SequenceEqual(worldMarker),"worldsave15_cold_reopen_exact_identity");
Reject(()=>{using var wrong=World(worldPath,false,true);},"worldsave14_rejects_schema15_root");
string world14=Path.Combine(work,"world14");byte[] oldMarker,oldAggregate;
using(var legacy=World(world14,false,true)){oldMarker=File.ReadAllBytes(Path.Combine(world14,NewConfiguredManualLevelWorldSave.Marker));oldAggregate=legacy.Aggregate.ReadCommittedBytes();Check(legacy.Aggregate.StorageSchemaVersion==14&&!Encoding.UTF8.GetString(oldMarker).Contains("sessionIdentity"),"worldsave14_marker_unchanged_shape");}
Reject(()=>{using var wrong=World(world14,true);},"worldsave15_rejects_schema14_root");
using(var legacy=World(world14,false,true))Check(legacy.Aggregate.ReadCommittedBytes().SequenceEqual(oldAggregate)&&File.ReadAllBytes(Path.Combine(world14,NewConfiguredManualLevelWorldSave.Marker)).SequenceEqual(oldMarker),"worldsave14_no_migration_after_rejected_open");
Reject(()=>{using var wrong=World(Path.Combine(work,"conflicting-selector"),true,true);},"worldsave_rejects_multiple_profiles");
Check(!Directory.Exists(Path.Combine(work,"conflicting-selector")),"conflicting_selector_creates_no_root");
var multipartFactory=new NewMultiPartCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
var legacyFactory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
Check(multipartFactory.Identity!=legacyFactory.Identity,"directory_factories_have_distinct_identity");
Reject(()=>multipartFactory.CreatePolicy("新角色",3),"multipart_directory_does_not_broaden_creation_careers");
string directoryPath=Path.Combine(work,"multipart-directory");string management=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();string selectedId;
using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(directoryPath,multipartFactory,management))
{
 Reject(()=>directory.Authenticate(new string('0',64)),"directory_management_auth_failure");var manager=directory.Authenticate(management);var list=directory.List(manager);
 var permit=directory.PrepareCreate(manager,list.Revision,Guid.NewGuid(),"多装角色",1);_=directory.ConfirmCreate(manager,permit);list=directory.List(manager);
 Check(list.Rows.Length==1,"directory_actual_schema15_creation_receipt");
 var character=list.Rows[0];selectedId=character.CharacterId;var handle=directory.Select(manager,list.Revision,character.SlotId);
 using var game=directory.OpenGameplay(manager,handle);var save=game.WorldSave;Check(save.Aggregate.IsMultiPartEquipmentProfile&&save.OwnerLease is null,"directory_selection_not_authentication");
 using var transport=new MemoryStream();using var wrongTransport=new MemoryStream();
 var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,transport,list,character);
 Check(!save.AuthorizeDirectorySelection(authorization,wrongTransport,authorization.Result.SelectionId,""),"directory_handoff_wrong_transport");
 Check(!save.AuthorizeDirectorySelection(authorization,transport,"wrong-selection",""),"directory_handoff_wrong_selection_id");
 Check(!save.AuthorizeDirectorySelection(authorization,transport,authorization.Result.SelectionId,management),"directory_management_credential_not_world_token");
 Check(save.OwnerLease is null,"directory_failed_handoffs_do_not_bind");
 Check(save.AuthorizeDirectorySelection(authorization,transport,authorization.Result.SelectionId,"")&&save.OwnerLease is not null,"directory_actual_one_use_authentication");
 Check(!save.AuthorizeDirectorySelection(authorization,transport,authorization.Result.SelectionId,""),"directory_handoff_replay_rejected");
 var store=save.Aggregate;var b=store.Read();var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};var context=new TrustedCombatContext(b.CharacterId,save.ConnectionGeneration,pos,true);var geometry=new EnteredGeometry();
 using var journal=store.PrepareMapEntry(save.OwnerLease!,b,()=>context,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);
 using var core=WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x,1,true)).ToArray(),pos.MapEpoch,b.CharacterId,journal,geometry);
 var claimed=store.ClaimMultiPartTrainingWeapon(save.OwnerLease!,store.Read(),Guid.NewGuid().ToString("N"));
 using var service=MultiPartEquipmentSessionFactory.Create(new object(),store,save.OwnerLease!,journal,()=>context,()=>directory.IsCurrentGameplay(manager,game,list.DirectoryId,list.Revision,character),MultiPartEquipmentSessionFactory.IdentitySha256,()=>100);
 var request=prepareWire with{StoreRevision=claimed.StoreRevision,AggregateSha256=claimed.AggregateSha256,InstanceId=claimed.MultiEquipment!.Instance!.InstanceId};
 var prompt=NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(request)));
 var response=NewMultiPartEquipmentProtocol.DecodeReply(service.HandleFrame(NewMultiPartEquipmentProtocol.Encode(confirmWire with{RequestId=2,Ticket=prompt.Ticket})));
 Check(response.Code==NewMultiPartReplyCode.Committed&&store.Read().MultiEquipment!.Locations[0]=="worn:2","directory_auth_map_entry_to_service_actual_move");
}
Reject(()=>{using var wrong=NewOrdinaryCharacterDirectory.Open(directoryPath,legacyFactory);},"legacy_factory_cannot_open_multipart_directory");
using(var reopened=NewOrdinaryCharacterDirectory.Open(directoryPath,multipartFactory))
{
 var owner=reopened.Authenticate(management);var list=reopened.List(owner);Check(list.Rows.Length==1&&list.Rows[0].CharacterId==selectedId,"directory_cold_reopen_keeps_owned_character");
 using var game=reopened.OpenGameplay(owner,reopened.Select(owner,list.Revision,list.Rows[0].SlotId));Check(game.WorldSave.Aggregate.Read().MultiEquipment!.Locations[0]=="worn:2"&&game.WorldSave.OwnerLease is null,"directory_reopen_requires_new_auth_and_preserves_equipment");
}
// Real loopback transport; no existing Host listener or default profile is changed.
using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,multipartFactory))
using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15)))
{
 var manager=directory.Authenticate(management);var list=directory.List(manager);var character=list.Rows[0];using var game=directory.OpenGameplay(manager,directory.Select(manager,list.Revision,character.SlotId));var save=game.WorldSave;
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 try
 {
  using var client=new TcpClient();var acceptedTask=listener.AcceptTcpClientAsync(timeout.Token);await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);using var server=await acceptedTask;
  using var clientStream=client.GetStream();using var serverStream=server.GetStream();using var wrongStream=new MemoryStream();
  var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,serverStream,list,character);var gate=new object();bool active=true;int entries=0;
  TrustedCombatContext live=new(save.Aggregate.Read().CharacterId,0,save.Aggregate.Read().Position,true);MapJournal? journal=null;WorldCombatCore? core=null;
  MapJournal Enter()
  {
   entries++;var b=save.Aggregate.Read();var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};live=new(b.CharacterId,save.ConnectionGeneration,pos,true);var geometry=new EnteredGeometry();
   journal=save.Aggregate.PrepareMapEntry(save.OwnerLease!,b,()=>live,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);
   core=WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry);return journal;
  }
  Reject(()=>MultiPartSelectedFrameRoute.Create(serverStream,save,authorization,authorization.Result.SelectionId,"legacy",gate,Enter,()=>live,()=>active),"tcp_route_wrong_mode_before_auth_entry");
  Reject(()=>MultiPartSelectedFrameRoute.Create(wrongStream,save,authorization,authorization.Result.SelectionId,NewMultiPartEquipmentTransport.Mode,gate,Enter,()=>live,()=>active),"tcp_route_wrong_transport_before_entry");
  Check(entries==0&&save.OwnerLease is null,"tcp_rejected_negotiation_no_auth_or_entry_write");
  try
  {
   using var route=MultiPartSelectedFrameRoute.Create(serverStream,save,authorization,authorization.Result.SelectionId,NewMultiPartEquipmentTransport.Mode,gate,Enter,()=>live,()=>active,()=>100);
   Check(entries==1&&save.OwnerLease is not null&&save.Aggregate.Read().ConnectionGeneration==save.ConnectionGeneration,"tcp_route_authorizes_before_real_resume");
   async Task<NewMultiPartEquipmentReply> Exchange(NewMultiPartEquipmentRequest r)
   {
    var serving=route.ProcessNextAsync(timeout.Token);await FrameCodec.WriteAsync(clientStream,NewMultiPartEquipmentTransport.Request,NewMultiPartEquipmentProtocol.Encode(r),timeout.Token);
    var packet=await FrameCodec.ReadAsync(clientStream,timeout.Token);Check(packet?.Opcode==NewMultiPartEquipmentTransport.Reply,"tcp_reply_dedicated_opcode");Check(await serving,"tcp_route_remains_live");return NewMultiPartEquipmentProtocol.DecodeReply(packet!.Payload);
   }
   var b=save.Aggregate.Read();var request=prepareWire with{Action=NewMultiPartAction.Unequip,StoreRevision=b.StoreRevision,AggregateSha256=b.AggregateSha256,InstanceId=b.MultiEquipment!.Instance!.InstanceId};
   var prompt=await Exchange(request);Check(prompt.Code==NewMultiPartReplyCode.Prepared,"tcp_actual_prepare_reply");
   var result=await Exchange(confirmWire with{RequestId=2,Ticket=prompt.Ticket});Check(result.Code==NewMultiPartReplyCode.Committed&&result.State!.Location=="bag:0","tcp_actual_authorized_unequip_commit");
   var replay=await Exchange(confirmWire with{RequestId=3,Ticket=prompt.Ticket});Check(replay.Code==NewMultiPartReplyCode.Rejected,"tcp_replay_denied");
   active=false;var retired=await Exchange(confirmWire with{RequestId=4,Operation=NewMultiPartOperation.Cancel,Ticket=Guid.Empty});Check(retired.Code==NewMultiPartReplyCode.Rejected,"tcp_retired_session_denied");active=true;
   byte[] before=save.Aggregate.ReadCommittedBytes();var wrongOpcode=route.ProcessNextAsync(timeout.Token);await FrameCodec.WriteAsync(clientStream,NewTrainingEquipmentProtocol.Request,NewMultiPartEquipmentProtocol.Encode(request with{RequestId=5}),timeout.Token);
   try{await wrongOpcode;throw new Exception("wrong opcode accepted");}catch(InvalidDataException){Check(true,"tcp_legacy_opcode_not_aliased");}
   Check(save.Aggregate.ReadCommittedBytes().SequenceEqual(before),"tcp_wrong_opcode_no_mutation");
   Reject(()=>route.ProcessNextAsync(timeout.Token).GetAwaiter().GetResult(),"tcp_bad_frame_closes_route");
  }
  finally{core?.Dispose();journal?.Dispose();}
 }
 finally{listener.Stop();}
}
using(var reopened=NewOrdinaryCharacterDirectory.Open(directoryPath,multipartFactory))
{
 var owner=reopened.Authenticate(management);var list=reopened.List(owner);using var game=reopened.OpenGameplay(owner,reopened.Select(owner,list.Revision,list.Rows[0].SlotId));Check(game.WorldSave.Aggregate.Read().MultiEquipment!.Locations[0]=="bag:0","tcp_committed_state_survives_directory_reopen");
}
var joinSample=new NewMultiPartSelectionJoin(1,NewMultiPartEquipmentProtocol.Mode,MultiPartEquipmentSessionFactory.IdentitySha256,new string('a',32));
Check(NewMultiPartEquipmentProtocol.DecodeJoin(NewMultiPartEquipmentProtocol.EncodeJoin(joinSample))==joinSample,"join_request_roundtrip");
foreach(var bad in new[]{joinSample with{Version=2},joinSample with{Mode="legacy"},joinSample with{SelectionId=""},joinSample with{SessionIdentity="short"}})Reject(()=>NewMultiPartEquipmentProtocol.EncodeJoin(bad),"join_invalid_request_shape");
string joinJson=Encoding.UTF8.GetString(NewMultiPartEquipmentProtocol.EncodeJoin(joinSample));
foreach(var bad in new[]{joinJson+" ",joinJson.Replace("\"version\":1","\"version\":1,\"version\":1"),joinJson.Replace("\"version\":1,",""),joinJson.Replace("\"version\":1","\"version\":1,\"accessToken\":\"not-allowed\"")})Reject(()=>NewMultiPartEquipmentProtocol.DecodeJoin(Encoding.UTF8.GetBytes(bad)),"join_strict_no_credential_or_ambiguous_fields");
Reject(()=>NewMultiPartEquipmentProtocol.DecodeJoin(new byte[385]),"join_request_size_limit");
foreach(var code in new[]{NewMultiPartJoinCode.Rejected,NewMultiPartJoinCode.OutcomeUnknown})
{
 var reply=new NewMultiPartSelectionJoinReply(1,NewMultiPartEquipmentProtocol.Mode,code,MultiPartEquipmentSessionFactory.IdentitySha256,null);Check(NewMultiPartEquipmentProtocol.DecodeJoinReply(NewMultiPartEquipmentProtocol.EncodeJoinReply(reply))==reply,"join_denial_roundtrip_"+code);
}
Reject(()=>NewMultiPartEquipmentProtocol.DecodeJoinReply(new byte[1537]),"join_reply_size_limit");
using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,multipartFactory))
using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15)))
{
 var manager=directory.Authenticate(management);var list=directory.List(manager);var character=list.Rows[0];using var game=directory.OpenGameplay(manager,directory.Select(manager,list.Revision,character.SlotId));var save=game.WorldSave;
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 try
 {
  using var client=new TcpClient();var acceptedTask=listener.AcceptTcpClientAsync(timeout.Token);await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);using var server=await acceptedTask;
  using var clientStream=client.GetStream();using var serverStream=server.GetStream();var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,serverStream,list,character);var gate=new object();int entries=0;
  TrustedCombatContext live=new(save.Aggregate.Read().CharacterId,0,save.Aggregate.Read().Position,true);MapJournal? journal=null;WorldCombatCore? core=null;
  MapJournal Enter(){entries++;var b=save.Aggregate.Read();var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};live=new(b.CharacterId,save.ConnectionGeneration,pos,true);var geometry=new EnteredGeometry();journal=save.Aggregate.PrepareMapEntry(save.OwnerLease!,b,()=>live,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);core=WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry);return journal;}
  async Task<(MultiPartSelectedFrameRoute? Route,NewMultiPartSelectionJoinReply Reply)> Join(NewMultiPartSelectionJoin request)
  {
   var accepting=MultiPartSelectedFrameRoute.AcceptSelectedAsync(serverStream,save,authorization,gate,Enter,()=>live,()=>true,timeout.Token,()=>100);
   await FrameCodec.WriteAsync(clientStream,NewMultiPartEquipmentTransport.Join,NewMultiPartEquipmentProtocol.EncodeJoin(request),timeout.Token);
   var packet=await FrameCodec.ReadAsync(clientStream,timeout.Token);Check(packet?.Opcode==NewMultiPartEquipmentTransport.JoinReply,"wire_join_reply_opcode");return(await accepting,NewMultiPartEquipmentProtocol.DecodeJoinReply(packet!.Payload));
  }
  try
  {
   var wrongIdentity=await Join(joinSample with{SessionIdentity=new string('0',64),SelectionId=authorization.Result.SelectionId});Check(wrongIdentity.Route is null&&wrongIdentity.Reply.Code==NewMultiPartJoinCode.Rejected&&entries==0&&save.OwnerLease is null,"wire_join_identity_refusal_before_auth");
   var wrongSelection=await Join(joinSample);Check(wrongSelection.Route is null&&wrongSelection.Reply.Code==NewMultiPartJoinCode.Rejected&&entries==0&&save.OwnerLease is null,"wire_join_selection_refusal_before_entry");
   var accepted=await Join(joinSample with{SelectionId=authorization.Result.SelectionId});using var route=accepted.Route??throw new Exception("join did not create route");var state=accepted.Reply.State!;
   Check(accepted.Reply.Code==NewMultiPartJoinCode.Accepted&&state.CharacterId==character.CharacterId&&state.Connection==save.ConnectionGeneration&&state.AggregateSha256==save.Aggregate.Read().AggregateSha256&&state.Equipment!.Location=="bag:0"&&entries==1,"wire_join_actual_auth_entry_snapshot");
   var request=prepareWire with{StoreRevision=state.StoreRevision,AggregateSha256=state.AggregateSha256,InstanceId=state.Equipment!.InstanceId,Generation=state.Equipment.Generation};
   async Task<NewMultiPartEquipmentReply> Exchange(NewMultiPartEquipmentRequest r){var processing=route.ProcessNextAsync(timeout.Token);await FrameCodec.WriteAsync(clientStream,NewMultiPartEquipmentTransport.Request,NewMultiPartEquipmentProtocol.Encode(r),timeout.Token);var packet=await FrameCodec.ReadAsync(clientStream,timeout.Token);Check(await processing&&packet?.Opcode==NewMultiPartEquipmentTransport.Reply,"joined_equipment_reply_opcode");return NewMultiPartEquipmentProtocol.DecodeReply(packet!.Payload);}
   var prompt=await Exchange(request);var committed=await Exchange(confirmWire with{RequestId=2,Ticket=prompt.Ticket});Check(committed.Code==NewMultiPartReplyCode.Committed&&committed.State!.Location=="worn:2","wire_join_to_equipment_commit");
   var repeatedJoin=route.ProcessNextAsync(timeout.Token);await FrameCodec.WriteAsync(clientStream,NewMultiPartEquipmentTransport.Join,NewMultiPartEquipmentProtocol.EncodeJoin(joinSample with{SelectionId=authorization.Result.SelectionId}),timeout.Token);
   try{await repeatedJoin;throw new Exception("join accepted inside equipment lane");}catch(InvalidDataException){Check(true,"wire_join_cannot_reenter_established_lane");}
   Reject(()=>NewMultiPartEquipmentProtocol.EncodeJoinReply(accepted.Reply with{State=state with{Equipment=state.Equipment! with{AggregateSha256=new string('0',64)}}}),"join_reply_rejects_mismatched_nested_root");
  }
  finally{core?.Dispose();journal?.Dispose();}
 }
 finally{listener.Stop();}
}
using(var directory=NewOrdinaryCharacterDirectory.Open(directoryPath,multipartFactory))
using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15)))
{
 var manager=directory.Authenticate(management);var list=directory.List(manager);var character=list.Rows[0];using var game=directory.OpenGameplay(manager,directory.Select(manager,list.Revision,character.SlotId));var save=game.WorldSave;
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 try
 {
  using var socket=new TcpClient();var acceptedTask=listener.AcceptTcpClientAsync(timeout.Token);await socket.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);using var server=await acceptedTask;
  using var clientStream=socket.GetStream();using var serverStream=server.GetStream();var authorization=new NewOrdinaryCharacterSelectionAuthorization(directory,manager,game,serverStream,list,character);var gate=new object();bool active=true;long clientTime=100;
  TrustedCombatContext live=new(save.Aggregate.Read().CharacterId,0,save.Aggregate.Read().Position,true);MapJournal? journal=null;WorldCombatCore? core=null;
  MapJournal Enter(){var b=save.Aggregate.Read();var pos=b.Position with{MapEpoch=b.Position.MapEpoch+1,Revision=b.Position.Revision+1};live=new(b.CharacterId,save.ConnectionGeneration,pos,true);var geometry=new EnteredGeometry();journal=save.Aggregate.PrepareMapEntry(save.OwnerLease!,b,()=>live,geometry);var map=CombatMapRegistry.ForMap(registry,(uint)pos.MapId);core=WorldCombatCore.RestoreCommitted(map,b.CharacterId,pos.MapEpoch,journal,geometry);return journal;}
  try
  {
   var accepting=MultiPartSelectedFrameRoute.AcceptSelectedAsync(serverStream,save,authorization,gate,Enter,()=>live,()=>active,timeout.Token,()=>100);
   using var client=await NewMultiPartSelectedClient.JoinAsync(clientStream,authorization.Result,MultiPartEquipmentSessionFactory.IdentitySha256,timeout.Token,()=>clientTime);using var route=await accepting??throw new Exception("client join route missing");
   Check(client.State!.CharacterId==character.CharacterId&&client.State.Equipment!.Location=="worn:2","actual_client_join_accepts_only_server_owned_state");
   var preparing=client.PrepareAsync(NewMultiPartAction.Unequip,timeout.Token);
   Reject(()=>client.PrepareAsync(NewMultiPartAction.Unequip,timeout.Token).GetAwaiter().GetResult(),"client_no_parallel_stream_reader");
   Check(await route.ProcessNextAsync(timeout.Token)&&await preparing&&client.CanConfirm&&client.State!.Equipment!.Location=="worn:2","client_prepare_no_optimistic_mutation");
   var confirming=client.ConfirmAsync(timeout.Token);Check(await route.ProcessNextAsync(timeout.Token)&&await confirming&&client.State!.Equipment!.Location=="bag:0"&&client.State.AggregateSha256==save.Aggregate.Read().AggregateSha256,"actual_client_confirm_adopts_real_commit");
   Reject(()=>client.ConfirmAsync(timeout.Token).GetAwaiter().GetResult(),"client_no_confirm_without_prompt");
   var toCancel=client.PrepareAsync(NewMultiPartAction.Equip,timeout.Token);_=await route.ProcessNextAsync(timeout.Token);_=await toCancel;
   var cancel=client.CancelAsync(timeout.Token);Check(await route.ProcessNextAsync(timeout.Token)&&await cancel&&!client.CanConfirm&&save.Aggregate.Read().MultiEquipment!.Locations[0]=="bag:0","client_cancel_no_mutation");
   var expire=client.PrepareAsync(NewMultiPartAction.Equip,timeout.Token);_=await route.ProcessNextAsync(timeout.Token);_=await expire;clientTime=10100;
   Reject(()=>client.ConfirmAsync(timeout.Token).GetAwaiter().GetResult(),"client_local_expiry_no_confirm_sent");Check(!client.CanConfirm&&!client.OutcomeUnknown&&save.Aggregate.Read().MultiEquipment!.Locations[0]=="bag:0","client_expiry_preserves_known_state");
   var bagController=new NewMultiPartBagController(client);bagController.Open();var oldDisplay=bagController.Read();Check(oldDisplay.CanEquip&&!oldDisplay.CanConfirm,"bag_ui_projects_verified_bag_location");
   var latePrepare=bagController.PrepareAsync(oldDisplay,NewMultiPartAction.Equip,timeout.Token);await bagController.CloseAsync(timeout.Token);
   _=await route.ProcessNextAsync(timeout.Token);_=await route.ProcessNextAsync(timeout.Token);
   Check(!await latePrepare&&!bagController.Read().Open&&!client.CanConfirm&&save.Aggregate.Read().MultiEquipment!.Locations[0]=="bag:0","bag_ui_close_during_prepare_cancels_late_ticket");
   bagController.Open();Check(!await bagController.PrepareAsync(oldDisplay,NewMultiPartAction.Equip,timeout.Token),"bag_ui_old_open_button_is_retired");
   var shown=bagController.Read();var uiPrepare=bagController.PrepareAsync(shown,NewMultiPartAction.Equip,timeout.Token);_=await route.ProcessNextAsync(timeout.Token);
   Check(await uiPrepare&&bagController.Read().CanConfirm&&!bagController.Read().CanEquip,"bag_ui_prepare_exposes_confirmation_only");
   Check(!await bagController.ConfirmAsync(shown,timeout.Token),"bag_ui_old_preparation_view_cannot_confirm");
   var uiConfirm=bagController.ConfirmAsync(bagController.Read(),timeout.Token);_=await route.ProcessNextAsync(timeout.Token);
   Check(await uiConfirm&&bagController.Read().CanUnequip&&bagController.Read().Root!.Equipment!.Location=="worn:2","bag_ui_confirm_adopts_real_worn_instance");
   var uiOff=bagController.PrepareAsync(bagController.Read(),NewMultiPartAction.Unequip,timeout.Token);_=await route.ProcessNextAsync(timeout.Token);_=await uiOff;
   var uiOffConfirm=bagController.ConfirmAsync(bagController.Read(),timeout.Token);_=await route.ProcessNextAsync(timeout.Token);
   Check(await uiOffConfirm&&bagController.Read().CanEquip&&save.Aggregate.Read().MultiEquipment!.Locations[0]=="bag:0","bag_ui_real_unequip_restores_same_instance");
   var closingView=bagController.Read();await bagController.CloseAsync(timeout.Token);Check(!await bagController.PrepareAsync(closingView,NewMultiPartAction.Equip,timeout.Token),"bag_ui_closed_view_callback_cannot_send");
   active=false;var retired=client.PrepareAsync(NewMultiPartAction.Equip,timeout.Token);_=await route.ProcessNextAsync(timeout.Token);
   Check(!await retired&&client.NeedsResync&&client.State is null&&!client.OutcomeUnknown,"client_rejection_requires_resync_not_local_authority");
   Reject(()=>client.PrepareAsync(NewMultiPartAction.Equip,timeout.Token).GetAwaiter().GetResult(),"client_no_automatic_retry_after_denial");
   client.Dispose();Check(client.IsClosed&&!client.CanConfirm&&client.State is null,"client_dispose_clears_presentation_authority");
  }
  finally{core?.Dispose();journal?.Dispose();}
 }
 finally{listener.Stop();}
}
Console.WriteLine($"MULTIPART_STORE_SCHEMA PASS {checks}");

sealed class MoveInjector(QuestStoreFaultPoint point):IQuestStoreFaultInjector
{public bool Armed;public void Hit(QuestStoreFaultPoint actual){if(Armed&&actual==point)throw new IOException("isolated-multipart-move-fault");}}

// Geometry is the required journal dependency only; no hit, attack or AI is executed.
sealed class EnteredGeometry:IServerHitGeometry{public bool Admits(HitSegment _) => true;}
