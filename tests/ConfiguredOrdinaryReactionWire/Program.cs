using System.Collections.Immutable;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
// Actual TCP probe. This never invokes Host or Store methods directly.
if(args.Length==4&&args[0]=="--verify-runtime"){RuntimeClosure.Verify(args[1],args[2],args[3]);return;}
if(args.Length!=4)throw new ArgumentException("port save-directory result-file repository-root");
int port=int.Parse(args[0]);string save=Path.GetFullPath(args[1]);string output=args[2];
var checks=new List<string>();void Check(bool yes,string name){if(!yes)throw new InvalidDataException(name);checks.Add(name);}
using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(75));
using var profile=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(save,"all31manuallevel-world.profile.json")));
string repository=Path.GetFullPath(args[3]);
byte[] configurationBytes=NewConfiguredJsonInput.Snapshot(File.ReadAllBytes(Path.Combine(repository,"config/configured-world/maps.NEW168-170.v1.json")));
var configuration=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(configurationBytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configuration");
var navigation=new Dictionary<uint,string>();int nativeCount=0,roadCount=0;
foreach(var row in configuration.Maps)
{
 NewConfiguredWorldNavigationPolicy.ValidateSelection(row,configuration.Profile,configuration.UnityRevision);
 if(row.ExperimentalNavigation is not null)
 {
  byte[] bytes=File.ReadAllBytes(Path.Combine(repository,"client/assets/maps",row.ResourceName,NewConfiguredRoadProfileRegistry.Require(row.ClientMapId).ArtifactFile));
  navigation.Add(row.ClientMapId,NewConfiguredJsonInput.NavigationIdentity(bytes,false));roadCount++;
 }
 if(row.Availability==NewConfiguredWorldContract.NavigationReady)
 {
  byte[] bytes=File.ReadAllBytes(Path.Combine(repository,"client/assets/maps",row.ResourceName,"navigation.json.gz"));
  navigation.Add(row.ClientMapId,NewConfiguredJsonInput.NavigationIdentity(bytes,true));nativeCount++;
 }
}
Check(nativeCount==29&&roadCount==2&&navigation.Count==31,"exact_loaded_navigation_identity_scope");
string catalogIdentity=NewConfiguredJsonInput.CatalogIdentity(configurationBytes,NewConfiguredWorldNavigationUseParser.Parse("NEW-map168-map170-point-agent-isolated-test-v1"),navigation);
string Pin(string name)=>profile.RootElement.GetProperty(name).GetString()!;
string token=File.ReadAllText(Path.Combine(save,"all31manuallevel.access-token")).Trim();
using var tcp=new TcpClient();await tcp.ConnectAsync("127.0.0.1",port,timeout.Token);using var stream=tcp.GetStream();
async Task<Packet> Read()=>await FrameCodec.ReadAsync(stream,timeout.Token)??throw new EndOfStreamException();
T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("null_body");
var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"inventory-wire-smoke","inventory-wire-smoke",catalogIdentity,token,Pin("npcSourceSha256"),Pin("policySha256"),NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){InventoryReadMode=NewConfiguredInventoryRead.Mode};
await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,join,timeout.Token);token=string.Empty;
var first=await Read();Check(first.Opcode==NewConfiguredWorldContract.JoinResult,"join_opcode");var admitted=Decode<NewConfiguredWorldJoinResult>(first);
File.WriteAllText(output+".join.json",JsonSerializer.Serialize(new{admitted.Accepted,admitted.Code,admitted.CatalogSha256,admitted.InventoryReadMode,admitted.GuideConnectionGeneration,expectedCatalog=catalogIdentity},new JsonSerializerOptions{WriteIndented=true}));
Check(admitted.Accepted&&admitted.CatalogSha256==catalogIdentity&&admitted.InventoryReadMode==NewConfiguredInventoryRead.Mode&&admitted.GuideConnectionGeneration>0,"actual_join_readonly_capability");
var position=admitted.Position??throw new InvalidDataException("join_position");
int rosterPages=0,expectedRosterPages=-1,progressMessages=0;var health=new List<NewConfiguredAll31HealthPage>();var roster=new List<NewConfiguredEntityState>();
while(true)
{
 var packet=await Read();
 if(packet.Opcode==NewConfiguredWorldContract.Roster)
 {
  var page=Decode<NewConfiguredWorldRosterPage>(packet);roster.AddRange(page.Entities);if(expectedRosterPages<0)expectedRosterPages=page.Pages;
  Check(page.MapEpoch==position.MapEpoch&&page.Pages==expectedRosterPages&&page.Page==rosterPages,"roster_page_"+rosterPages);
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),timeout.Token);rosterPages++;
 }
 else if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage)health.Add(Decode<NewConfiguredAll31HealthPage>(packet));
 else if(packet.Opcode==NewConfiguredCombatProtocol.Quest1202Result){var progress=Decode<NewConfiguredQuest1202Result>(packet);Check(progress.MapEpoch==position.MapEpoch&&progress.RequestId==0,"initial_actual_quest_progress");progressMessages++;}
 else if(packet.Opcode==NewConfiguredWorldContract.State){position=Decode<NewConfiguredWorldState>(packet).Position;break;}
 else throw new InvalidDataException("unexpected_initial_opcode_"+packet.Opcode);
}
Check(progressMessages==1,"one_initial_progress_message");
Check(rosterPages>0&&rosterPages==expectedRosterPages,"all_actual_roster_pages_acknowledged");
Check(health.Count>0&&health.Count==health[0].Pages&&health.Select(x=>x.Page).SequenceEqual(Enumerable.Range(0,health.Count)),"complete_initial_health_pages");
var h=health[0];var rows=health.SelectMany(x=>x.Rows).ToArray();var snapshot=new NewConfiguredAll31HealthSnapshot(h.Version,h.MapId,h.RuntimeMapId,h.MapEpoch,h.WorldRevision,h.CombatInstanceId,h.CombatRevision,h.RegistrySha256,h.MapSubsetSha256,h.Checkpoint,rows);
Check(rows.Length==h.TotalRows&&health.All(x=>x.SnapshotSha256==h.SnapshotSha256&&x.MapEpoch==position.MapEpoch)&&NewConfiguredAll31CombatProtocol.Hash(snapshot)==h.SnapshotSha256,"actual_health_snapshot_hash");

Check(admitted.OrdinaryReactionMode==NewConfiguredOrdinaryReactionProtocol.Mode&&!string.IsNullOrWhiteSpace(admitted.OrdinaryReactionCharacterId),"default_join_reaction_owner");
var mapDefinition=configuration.Maps.Single(x=>x.ClientMapId==position.ClientMapId);
using var navJson=JsonDocument.Parse(NavigationMesh.DecodePayload(File.ReadAllBytes(Path.Combine(repository,"client/assets/maps",mapDefinition.ResourceName,"navigation.json.gz")),true));
var nav=NavigationMesh.FromJson(navJson.RootElement.GetProperty("navigation"));
using var sourceJson=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"source-reaction-capabilities.v1.json")));
var eligible=sourceJson.RootElement.EnumerateArray().Where(x=>x.GetProperty("joinCombat").GetBoolean()&&!x.GetProperty("undead").GetBoolean()&&!x.GetProperty("keepDirection").GetBoolean()&&!x.GetProperty("staticBody").GetBoolean()&&x.GetProperty("runSpeed").GetDouble()>0).ToDictionary(x=>x.GetProperty("prototypeId").GetUInt32(),x=>x.GetProperty("modelId").GetUInt32());
var origin=new Vec3((float)position.X,0,(float)position.Z);NewConfiguredEntityState? selected=null;Vec3 destination=default;
foreach(var candidate in roster.Where(x=>x.Alive&&x.Entity.Role=="Monster"&&x.Entity.SourceTable=="creature_spawn"&&rows.Any(h=>h.EntityId==x.Entity.EntityId&&h.Generation==x.Generation&&h.Hp==100)&&eligible.TryGetValue(x.Entity.PrototypeId,out var model)&&model==x.Entity.ModelId).OrderBy(x=>Math.Pow(x.Entity.X-position.X,2)+Math.Pow(x.Entity.Z-position.Z,2)))
{
 var source=new Vec3((float)candidate.Entity.X,0,(float)candidate.Entity.Z);
 for(int i=0;i<16;i++)
 {
  var at=new Vec3(source.X+(float)(.8*Math.Cos(i*Math.PI/8)),0,source.Z+(float)(.8*Math.Sin(i*Math.PI/8)));
  if(nav.ContainsSegment(at,source)&&nav.FindPath(origin,at) is{Count:>0}){selected=candidate;destination=at;break;}
 }
 if(selected is not null)break;
}
Check(selected is not null,"actual_registry_monster_navigable_attack_segment");var target=selected!;
await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,destination.X,destination.Z),timeout.Token);
do
{
 var packet=await Read();Check(packet.Opcode==NewConfiguredWorldContract.State,"movement_state");position=Decode<NewConfiguredWorldState>(packet).Position;
}while(Math.Abs(position.X-destination.X)>1e-4||Math.Abs(position.Z-destination.Z)>1e-4);
Check(Math.Sqrt(Math.Pow(position.X-target.Entity.X,2)+Math.Pow(position.Z-target.Entity.Z,2))<1.5,"actual_arrival_in_attack_range");
var targetHealth=rows.Single(x=>x.EntityId==target.Entity.EntityId);int reactions=0;long sequence=0;
async Task<NewConfiguredAll31AttackResult> Hit(long seq)
{
 await FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Attack,new NewConfiguredAll31Attack(1,seq,position.ClientMapId,position.MapEpoch,position.Revision,target.Entity.EntityId,targetHealth.Generation,targetHealth.TargetRevision),timeout.Token);
 var firstResult=await Read();Check(firstResult.Opcode==NewConfiguredAll31CombatProtocol.Result,"attack_result_first");var result=Decode<NewConfiguredAll31AttackResult>(firstResult);health.Clear();
 while(true){var packet=await Read();if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage)health.Add(Decode<NewConfiguredAll31HealthPage>(packet));else if(packet.Opcode==NewConfiguredCombatProtocol.Quest1202Result){}else if(packet.Opcode==NewConfiguredWorldContract.State){position=Decode<NewConfiguredWorldState>(packet).Position;break;}else throw new InvalidDataException("attack_order_"+packet.Opcode);}
 return result;
}
for(int hit=0;hit<4;hit++)
{
 if(hit>0)await Task.Delay(800,timeout.Token);
 int oldHp=targetHealth.Hp;var result=await Hit(++sequence);Check(result.Code=="Committed","positive_attack_committed");Check(health.Count==health[0].Pages,"complete_post_hit_health");
 var firstHealth=health[0];var allRows=health.SelectMany(x=>x.Rows).ToArray();var whole=new NewConfiguredAll31HealthSnapshot(firstHealth.Version,firstHealth.MapId,firstHealth.RuntimeMapId,firstHealth.MapEpoch,firstHealth.WorldRevision,firstHealth.CombatInstanceId,firstHealth.CombatRevision,firstHealth.RegistrySha256,firstHealth.MapSubsetSha256,firstHealth.Checkpoint,allRows);
 Check(NewConfiguredAll31CombatProtocol.Hash(whole)==firstHealth.SnapshotSha256,"post_hit_health_hash");targetHealth=allRows.Single(x=>x.EntityId==target.Entity.EntityId);Check(oldHp-targetHealth.Hp==25,"actual_positive_damage");
 if(targetHealth.Hp>0)
 {
  var packet=await Read();Check(packet.Opcode==NewConfiguredOrdinaryReactionProtocol.Facing,"reaction_after_complete_health_and_state");var reaction=Decode<NewConfiguredOrdinaryReaction>(packet);
  Check(reaction.Version==1&&reaction.ConnectionGeneration==admitted.GuideConnectionGeneration&&reaction.TargetCharacterId==admitted.OrdinaryReactionCharacterId,"actual_authenticated_target");
  Check(reaction.MapId==position.ClientMapId&&reaction.MapEpoch==position.MapEpoch&&reaction.WorldRevision==position.Revision&&reaction.CombatInstanceId==firstHealth.CombatInstanceId&&reaction.CombatRevision==firstHealth.CombatRevision&&reaction.Checkpoint==firstHealth.Checkpoint,"reaction_exact_committed_scope");
  Check(reaction.EntityId==targetHealth.EntityId&&reaction.Generation==targetHealth.Generation&&reaction.TargetRevision==targetHealth.TargetRevision&&reaction.Hp==targetHealth.Hp&&reaction.ReactionSequence==sequence,"reaction_exact_living_target");
  double dx=position.X-target.Entity.X,dz=position.Z-target.Entity.Z,len=Math.Sqrt(dx*dx+dz*dz);Check(Math.Abs(reaction.DirectionX-dx/len)<1e-9&&Math.Abs(reaction.DirectionZ-dz/len)<1e-9,"server_current_position_unit_direction");reactions++;
  if(hit==0){var replay=await Hit(sequence);Check(replay.Code=="Rejected:request"&&health.Count==0,"replayed_attack_no_mutation");await Barrier("replayed_attack_no_facing");}
 }
 else await Barrier("lethal_attack_no_facing");
}
async Task Barrier(string name)
{
 await FrameCodec.WriteJsonAsync(stream,NewConfiguredManualLevelProtocol.Action,new NewManualLevelRequest(1,100+sequence,position.ClientMapId,position.MapEpoch,position.Revision,NewManualLevelOperation.Read,Guid.Empty),timeout.Token);
 var packet=await Read();Check(packet.Opcode==NewConfiguredManualLevelProtocol.State,name);Check(Decode<NewManualLevelReply>(packet).Accepted,"barrier_read_accepted");
}
Check(reactions==3&&targetHealth.Hp==0,"three_living_reactions_one_lethal_suppression");
var report=new{status="PASS_ACTUAL_ORDINARY_REACTION",checks=checks.ToArray(),entityId=target.Entity.EntityId,prototypeId=target.Entity.PrototypeId,reactions,claims="Default ordinary manual server actual TCP; authenticated committed damage then facing only, no pursuit or retaliation."};File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine(JsonSerializer.Serialize(new{report.status,checkCount=checks.Count,reactions}));
