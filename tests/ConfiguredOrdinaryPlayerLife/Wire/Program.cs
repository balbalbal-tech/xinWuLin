using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewQuest1201;
if(args.Length==4&&args[0]=="--verify-runtime"){RuntimeClosure.Verify(args[1],args[2],args[3]);return;}
// Seed mode is an explicit offline real-Store fixture while Host is stopped, never a production RPC.
if(args.Length==5&&args[0]=="--seed")
{
 string directory=Path.GetFullPath(args[1]),repositoryRoot=Path.GetFullPath(args[2]);int damage=int.Parse(args[3]);
 var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(repositoryRoot,"config/new-configured-world/quest1201-new-policy.v1.json")));
 var registry=All31Registry.LoadFile(Path.Combine(repositoryRoot,"config/new-configured-world/all31-monster-registry.v1.json"));
 using var store=FreshCombatQuestStore.OpenOrdinaryPlayerLife(Path.Combine(directory,"aggregate"),policy,registry);var before=store.Read();var life=before.PlayerLife??throw new InvalidDataException("seed_actual_life");var owner=store.BindAuthenticatedOwner(before.CharacterId);
 var after=store.DamageOrdinaryPlayer(owner,before,life.LifeSequence,life.HealthRevision,damage);
 if(after.PlayerLife!.Hp!=Math.Max(0,life.Hp-damage)||after.StoreRevision!=before.StoreRevision+1||after.Position!=before.Position)throw new InvalidDataException("seed_actual_CAS");
 File.WriteAllText(args[4],JsonSerializer.Serialize(new{status="PASS",scope="offline_actual_store_fixture_not_game_damage",hp=after.PlayerLife.Hp,life=after.PlayerLife.LifeSequence,healthRevision=after.PlayerLife.HealthRevision}));return;
}
if(args.Length!=7||args[0]!="--wire")throw new ArgumentException("--wire port save output repository expectedHp reviveBool");
int port=int.Parse(args[1]);string save=Path.GetFullPath(args[2]),output=args[3],repository=Path.GetFullPath(args[4]);int expectedHp=int.Parse(args[5]);bool revive=bool.Parse(args[6]);
var checks=new List<string>();void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);}
using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(75));
using var profile=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(save,"all31manuallevel-world.profile.json")));
Check(profile.RootElement.GetProperty("profile").GetString()==FreshCombatQuestStore.OrdinaryPlayerLifeProfile,"actual_ordinary_schema10_world_profile");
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

NewOrdinaryPlayerLifeState? previousConnection=null;
for(int connectionIndex=0;connectionIndex<2;connectionIndex++)
{
 using var tcp=new TcpClient();await tcp.ConnectAsync("127.0.0.1",port,timeout.Token);using var stream=tcp.GetStream();
 async Task<Packet> Read()=>await FrameCodec.ReadAsync(stream,timeout.Token)??throw new EndOfStreamException();
 T Decode<T>(Packet p)=>JsonSerializer.Deserialize<T>(p.Payload,NewConfiguredWorldContract.Json)??throw new InvalidDataException("null_body");
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"ordinary-life-smoke","ordinary-life-smoke",catalogIdentity,token,Pin("npcSourceSha256"),Pin("policySha256"),NewConfiguredAll31CombatProtocol.Mode,NewConfiguredAll31CombatProtocol.RegistrySha256,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredManualLevelProtocol.Mode){InventoryReadMode=NewConfiguredInventoryRead.Mode};
 await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.JoinRequest,join,timeout.Token);
 var first=await Read();Check(first.Opcode==NewConfiguredWorldContract.JoinResult,"join_opcode");var admitted=Decode<NewConfiguredWorldJoinResult>(first);
 Check(admitted.Accepted&&admitted.OrdinaryPlayerLifeMode==NewConfiguredOrdinaryPlayerLifeProtocol.Mode&&admitted.OrdinaryPlayerLifeConnectionGeneration>0,"default_ordinary_life_negotiated_without_field");
 Check(admitted.PlayerHealthMode is null&&admitted.FieldAiMode is null,"not_a_field_profile");
 var position=admitted.Position??throw new InvalidDataException("join_position");
 async Task<NewOrdinaryPlayerLifeMessage> Entry(string code)
 {
  var health=new List<NewConfiguredAll31HealthPage>();int rosterPages=0,pages=-1;
  while(true)
  {
   var packet=await Read();
   if(packet.Opcode==NewConfiguredWorldContract.Roster)
   {
    var page=Decode<NewConfiguredWorldRosterPage>(packet);if(pages<0)pages=page.Pages;Check(page.MapEpoch==position.MapEpoch&&page.Page==rosterPages&&page.Pages==pages,"actual_roster_page");
    await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldEntryProtocol.RosterAck,new NewConfiguredWorldRosterAck(page.MapEpoch,page.Page),timeout.Token);rosterPages++;
   }
   else if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage)health.Add(Decode<NewConfiguredAll31HealthPage>(packet));
   else if(packet.Opcode==NewConfiguredCombatProtocol.Quest1202Result){}
   else if(packet.Opcode==NewConfiguredWorldContract.State)position=Decode<NewConfiguredWorldState>(packet).Position;
   else if(packet.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State)
   {
    var message=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(packet.Payload);
    Check(message.Accepted&&message.Code==code&&rosterPages>0&&rosterPages==pages,"life_after_real_complete_roster");
    Check(health.Count>0&&health.Count==health[0].Pages&&health.Select(x=>x.Page).SequenceEqual(Enumerable.Range(0,health.Count)),"life_after_complete_monster_health");
    var h=health[0];var rows=health.SelectMany(x=>x.Rows).ToArray();var whole=new NewConfiguredAll31HealthSnapshot(h.Version,h.MapId,h.RuntimeMapId,h.MapEpoch,h.WorldRevision,h.CombatInstanceId,h.CombatRevision,h.RegistrySha256,h.MapSubsetSha256,h.Checkpoint,rows);
    Check(rows.Length==h.TotalRows&&health.All(x=>x.SnapshotSha256==h.SnapshotSha256)&&NewConfiguredAll31CombatProtocol.Hash(whole)==h.SnapshotSha256,"actual_monster_checkpoint_complete_hash");
    Check(message.State.Scope.InstanceId==h.CombatInstanceId&&message.State.Scope.MapEpoch==position.MapEpoch&&message.State.WorldRevision==position.Revision&&message.State.Scope.CharacterId==admitted.OrdinaryPlayerLifeCharacterId&&message.State.Scope.ConnectionGeneration==admitted.OrdinaryPlayerLifeConnectionGeneration,"same_real_entry_owner_life");return message;
   }
   else throw new InvalidDataException("entry_opcode_"+packet.Opcode);
  }
 }
 var initial=await Entry("Snapshot");var state=initial.State;
 Check(state.Hp==expectedHp,"persisted_initial_hp_without_refill");
 if(previousConnection is{} old)Check(state.LifeSequence==old.LifeSequence&&state.HealthRevision==old.HealthRevision&&state.Hp==old.Hp&&state.MaxHp==old.MaxHp&&state.DeathNonce==old.DeathNonce&&state.Scope.ConnectionGeneration>old.Scope.ConnectionGeneration,"real_disconnect_reconnect_preserves_life");
 await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Read,new NewOrdinaryPlayerLifeRead(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,1,state.Scope,position.Revision),timeout.Token);
 var read=await Read();Check(read.Opcode==NewConfiguredOrdinaryPlayerLifeProtocol.State,"ordinary_read_reply");var reread=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(read.Payload);Check(reread.Accepted&&reread.RequestId==1&&reread.State==state,"readonly_snapshot_same_root");
 if(revive&&connectionIndex==0)
 {
  Check(state.Hp==0&&state.DeathNonce.Length==64,"actual_persisted_dead_nonce");
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredWorldContract.MoveRequest,new NewConfiguredWorldMoveRequest(position.MapEpoch,position.Revision,position.X+.1,position.Z),timeout.Token);
  var blocked=await Read();Check(blocked.Opcode==NewConfiguredWorldContract.Rejected&&Decode<NewConfiguredWorldRejected>(blocked).Code=="ordinary_player_dead_actions_disabled","dead_move_rejected_by_host");
  var unchanged=await Read();Check(unchanged.Opcode==NewConfiguredWorldContract.State&&Decode<NewConfiguredWorldState>(unchanged).Position==position,"dead_does_not_move");
  var bad=new NewOrdinaryPlayerLifeRevive(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,999,state.Scope,position.Revision,state.LifeSequence,state.HealthRevision,new string('a',64)==state.DeathNonce?new string('b',64):new string('a',64));
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,bad,timeout.Token);var rejected=await Read();var rejection=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(rejected.Payload);Check(!rejection.Accepted&&rejection.State==state,"wrong_death_nonce_no_mutation_or_watermark_poison");
  var valid=bad with{RequestId=2,DeathNonce=state.DeathNonce};await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,valid,timeout.Token);
  var revived=await Entry("Revived");Check(revived.RequestId==2&&revived.Previous==state&&revived.State.LifeSequence==state.LifeSequence+1&&revived.State.HealthRevision==state.HealthRevision+1&&revived.State.Hp==revived.State.MaxHp&&revived.State.StoreRevision>state.StoreRevision,"real_dead_entry_then_durable_revive_proof");state=revived.State;expectedHp=state.Hp;
  await FrameCodec.WriteJsonAsync(stream,NewConfiguredOrdinaryPlayerLifeProtocol.Revive,valid,timeout.Token);var replay=await Read();var replayed=NewConfiguredOrdinaryPlayerLifeProtocol.Decode<NewOrdinaryPlayerLifeMessage>(replay.Payload);Check(!replayed.Accepted&&replayed.State==state,"revive_replay_no_second_life");
 }
 previousConnection=state;
}
File.WriteAllText(output,JsonSerializer.Serialize(new{status="PASS",scope="real_default_host_life_reconnect_and_optional_revive_seeded_offline_not_production_damage",checks,finalHp=previousConnection!.Hp,life=previousConnection.LifeSequence,healthRevision=previousConnection.HealthRevision},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=checks.Count}));
