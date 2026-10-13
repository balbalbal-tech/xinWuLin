using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

// Real Host TCP framing, authentication, selection, durable commands and writer fences.
// The only initial fixture change is a validated saved position beside the test NPC.
// Pure stream cases below are explicitly separate from the TCP integration checks.
if (args.Length != 3) throw new ArgumentException("SOURCE_ROOT MAPS_PACKAGE FRESH_OUTPUT_DIRECTORY");
string root=Path.GetFullPath(args[0]), maps=Path.GetFullPath(args[1]), output=Path.GetFullPath(args[2]);
if(Directory.Exists(output)||File.Exists(output))throw new IOException("fresh_output_required");
Directory.CreateDirectory(output);
var checks=new List<string>(); bool passed=false; string? failure=null;
void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS SKILL_SYNC_HOST "+label);}
try
{
    QaEnvironment.Initialize(root);
    string save=Path.Combine(output,"private-save"), account="skillsynchost", password=Guid.NewGuid().ToString("N");
    uint cid, otherCid;
    using(var store=QaEnvironment.OpenStore(save,true))
    {
        // Match production initialization before adding any account or actor.
        _ = new CombatTestService(store,true,(_,_)=>null,_=>null,()=>true);
        var credentials=PasswordCredentials.Create(password);
        store.State.Accounts.Add(account,new(){Username=account,Salt=credentials.Salt,PasswordHash=credentials.Hash});store.Save();
        string nonce=AdventureInitialPolicy.Digest("skill-sync-host-fixture");
        cid=store.CreateAdventurePlayer(account,AdventureInitialPolicy.CreationKey(account,nonce),nonce,
            AdventureInitialPolicy.RequestDigest("技能同步核验",1011,"male"),"技能同步核验",1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
        Check(AdventureNavigation.TryQuantize(76,79,out var position)&&QaEnvironment.Maps.Contains(position),"fixture_npc_position_real_navigation");
        var p=store.State.AdventurePlayers[cid];p.Position=position;p.Revision++;
        var a=store.State.Gameplay.Actors[cid];a.X=position.ScriptX;a.Y=position.ScriptY;a.Revision++;
        store.Save();
        var otherCredentials=PasswordCredentials.Create(password);
        store.State.Accounts.Add("skillsyncother",new(){Username="skillsyncother",Salt=otherCredentials.Salt,PasswordHash=otherCredentials.Hash});store.Save();
        string otherNonce=AdventureInitialPolicy.Digest("skill-sync-other-owner-fixture");
        otherCid=store.CreateAdventurePlayer("skillsyncother",AdventureInitialPolicy.CreationKey("skillsyncother",otherNonce),otherNonce,
            AdventureInitialPolicy.RequestDigest("另一个技能角色",1011,"male"),"另一个技能角色",1011,"male",DateTimeOffset.UtcNow,(_,_)=>()=>{});
    }
    var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
        AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),CombatTestEnabled:true,
        CombatTestMapRoot:Path.Combine(root,"server-business/Online/CombatTestMap/Resources"),CombatTestItemRoot:Path.Combine(root,"server-business/Online/CombatTestItems/Resources"));
    await using var host=new BusinessServer(options);await host.StartAsync();
    using var wire=await Wire.Connect(host.Port);
    var auth=await wire.Ask<AuthResult>(Op.AuthLogin,new AuthRequest{RequestId="login",Username=account,Password=password},Op.AuthResult);
    Check(auth.Success,"tcp_authenticated");
    Check((await wire.Ask<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{RequestId="select",CharacterId=cid},Op.Result)).Success,"tcp_selected");
    async Task<FactionTravelState> Ready(string prefix)
    {
        var s=(await wire.Ask<FactionTravelReply>(FactionTravelOp.StateRequest,new FactionTravelStateRequest{RequestId=prefix+"_state"},FactionTravelOp.Reply)).State!;
        var result=await wire.Ask<FactionTravelReply>(FactionTravelOp.Ready,new FactionTravelReadyRequest{RequestId=prefix+"_ready",
            Generation=s.Generation,MapLoadToken=s.MapLoadToken,MapEpoch=s.MapEpoch,MovementSession=s.MovementSession,GsMap=s.GsMap,ClientMap=s.ClientMap,
            ProfileId=s.ProfileId,ProfileRevision=s.ProfileRevision,ProfileSemanticSha256=s.ProfileSemanticSha256,NavigationSha256=s.NavigationSha256},FactionTravelOp.Reply);
        Check(result.Accepted,prefix+"_real_scene_ready");return result.State!;
    }
    var travel=await Ready("city");
    var legacy=await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="legacy"},CombatTestOp.Reply);
    Check(!legacy.SkillsDetached&&!JsonDocument.Parse(WireJson.Encode(legacy)).RootElement.TryGetProperty("skillsDetached",out _),"legacy_marker_omitted_before_query");
    Check(legacy.WorldSync is null && !JsonDocument.Parse(WireJson.Encode(legacy)).RootElement.TryGetProperty("worldSync",out _),"world_legacy_metadata_omitted");
    var premature=await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="premature_world",WorldSync=new()},CombatTestOp.Reply);
    Check(!premature.Accepted&&premature.WorldSync is null&&premature.Code=="combat_test_world_sync_request_invalid","world_requires_skill_detachment");
    var wrong=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,new CombatTestSkillSyncRequest{RequestId="wrong",CatalogSha256=new string('0',64)},CombatTestSkillSyncOp.Reply);
    Check(!wrong.Accepted&&wrong.CharacterId==0&&wrong.Data.Length==0&&wrong.Code=="combat_test_skill_catalog_mismatch","catalog_failure_actor_free");
    var query=new CombatTestSkillSyncRequest{RequestId="first",CatalogSha256=CombatTestCatalog.Sha256};
    var first=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query,CombatTestSkillSyncOp.Reply);
    Check(first is{Accepted:true,Saved:true,Revision:1,Count:0,Mode:"snapshot",BaseRevision:0}&&first.BaseHash==""&&CombatTestSkillSyncCodec.IsSession(first.SkillSession),"one_empty_snapshot_negotiates_revision_one");
    var detached=await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="detached"},CombatTestOp.Reply);
    Check(detached.SkillsDetached&&detached.State is{SkillPage:0,SkillPageCount:1,LearnedSkillCount:0}&&detached.State.Skills.Count==0,"world_explicit_detached_shape");
    async Task<CombatTestReply> World(string id,CombatTestWorldSyncRequest? cursor=null) =>
        await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId=id,WorldSync=cursor??new()},CombatTestOp.Reply);
    CombatTestWorldSyncRequest Cursor(CombatTestReply reply) => new(){KnownCombatEpoch=reply.State!.Combat?.Epoch??"",
        InventoryHash=reply.WorldSync!.Inventory.Hash,MonsterHash=reply.WorldSync.Monsters.Hash};
    var initialWorld=await World("world_initial");
    Check(initialWorld is{Accepted:true,Saved:true}&&initialWorld.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"},"world_first_full_snapshot");
    var cityCursor=Cursor(initialWorld);
    var idleWorld=await World("world_idle",cityCursor);
    Check(idleWorld.WorldSync is{Inventory.Mode:"unchanged",Monsters.Mode:"unchanged"}&&idleWorld.State!.Items.Count==0,"world_town_idle_both_unchanged");
    var unknownWorld=await World("world_unknown",cityCursor with{Version=2});
    Check(!unknownWorld.Accepted&&unknownWorld.WorldSync is null&&unknownWorld.Code=="combat_test_world_sync_request_invalid","world_unknown_version_refused_full");
    var badHash=await World("world_bad_hash",cityCursor with{InventoryHash="not-a-hash"});
    Check(!badHash.Accepted&&badHash.WorldSync is null,"world_malformed_hash_refused");
    // Handle recursively rejects duplicate JSON keys before ID/auth dispatch;
    // strict DTO decoding separately rejects unknown members and numeric strings.
    foreach(var malformed in new[]{
        ("duplicate_version", "{\"version\":1,\"version\":1}", "duplicate_json_key"),
        ("duplicate_hash", "{\"inventoryHash\":\"\",\"inventoryHash\":\"\"}", "duplicate_json_key"),
        ("unknown_member", "{\"version\":1,\"extra\":0}", "malformed_payload"),
        ("numeric_string", "{\"version\":\"1\"}", "malformed_payload")})
    {
        string raw="{\"version\":1,\"requestId\":\"world_shape_"+malformed.Item1+"\",\"skillPage\":0,\"worldSync\":"+malformed.Item2+"}";
        var refusal=await wire.AskRawResult(CombatTestOp.StateRequest,raw);
        Check(!refusal.Success&&refusal.Error==malformed.Item3,"world_strict_transport_"+malformed.Item1);
    }
    int actionSequence=0;CombatTestActionRequest? lastAction=null;
    async Task<CombatTestReply> Act(string action,bool shouldSave=true)
    {
        string id="act"+(++actionSequence);
        var state=CombatTestService.RequiresNpc(action)?
            (await wire.Ask<CombatTestReply>(CombatTestOp.Open,new CombatTestOpenRequest{RequestId=id+"_open",MovementSession=travel.MovementSession},CombatTestOp.Reply)).State!:
            (await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId=id+"_state"},CombatTestOp.Reply)).State!;
        if(!shouldSave)host.Store.BeforeReplace=()=>throw new IOException("controlled_skill_sync_save_failure");
        try
        {
            lastAction=new CombatTestActionRequest{RequestId=id,OperationId=actionSequence.ToString("x32"),
                Action=action,Generation=state.Generation,ExpectedActorRevision=state.ActorRevision,ExpectedPlayerRevision=state.PlayerRevision,
                ExpectedTestRevision=state.Revision,MenuToken=state.MenuToken,MovementSession=travel.MovementSession,TargetMap=action=="travel-out"?105:action=="travel-return"?100:0};
            var answer=await wire.Ask<CombatTestReply>(CombatTestOp.Command,lastAction,CombatTestOp.Reply);
            if(!answer.Accepted)Console.WriteLine("INFO SKILL_SYNC_HOST command="+action+" code="+answer.Code+" saved="+answer.Saved);
            return answer;
        }
        finally{host.Store.BeforeReplace=null;}
    }
    int mark=wire.Frames.Count;
    var failed=await Act("learn-all-skills",false);
    Check(!failed.Accepted&&!failed.Saved&&wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestSkillSyncOp.Changed),"save_failure_emits_no_changed");
    Check(failed.WorldSync is null,"world_save_failure_has_no_cursor");
    var known=new CombatTestSkillSyncRequest{RequestId="known_empty",CatalogSha256=CombatTestCatalog.Sha256,KnownSession=first.SkillSession,KnownRevision=first.Revision,KnownHash=first.ContentSha256};
    var afterFailure=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,known,CombatTestSkillSyncOp.Reply);
    Check(afterFailure.Mode=="unchanged"&&afterFailure.Revision==1&&afterFailure.BaseHash==first.ContentSha256&&afterFailure.Data.Length==0,"save_failure_keeps_skill_revision_and_hash");
    mark=wire.Frames.Count;var learned=await Act("learn-all-skills");
    var pushes=wire.Frames.Skip(mark).Where(p=>p.Opcode==CombatTestSkillSyncOp.Changed).Select(p=>p.Json<CombatTestSkillSyncReply>()).ToArray();
    Check(learned.Accepted&&learned.Saved&&learned.SkillsDetached&&learned.State is{LearnedSkillCount:1245,SkillPage:0,SkillPageCount:1}&&learned.State.Skills.Count==0,"learn_all_real_durable_detached_world");
    Check(pushes.Length==1&&pushes[0] is{Revision:2,BaseRevision:1,Mode:"delta",Count:1245,RequestId:"",RequestOpcode:2705}&&pushes[0].Data.Length==1245*16,"learn_all_exactly_one_bounded_changed");
    mark=wire.Frames.Count;
    var replayed=await wire.Ask<CombatTestReply>(CombatTestOp.Command,lastAction!,CombatTestOp.Reply);
    Check(replayed.Accepted&&replayed.WasReplay&&wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestSkillSyncOp.Changed),"command_replay_has_no_cached_duplicate_delta");
    mark=wire.Frames.Count;
    var badNonce=await wire.Ask<CombatTestReply>(CombatTestOp.Command,lastAction! with{RequestId="bad_nonce",OperationId="bad"},CombatTestOp.Reply);
    Check(!badNonce.Accepted&&wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestSkillSyncOp.Changed),"bad_nonce_does_not_publish_skills");
    Check(learned.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"}&&replayed.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"},"world_commands_and_replays_always_snapshot");
    Check(badNonce.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"},"world_saved_command_rejection_full_snapshot");
    var full=CombatTestSkillSyncCodec.Apply(first.Data,pushes[0].Data);
    Check(CombatTestSkillSyncCodec.Hash(full)==pushes[0].ContentSha256,"tcp_delta_reconstructs_canonical_digest");
    var snapshot=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query,CombatTestSkillSyncOp.Reply);
    Check(snapshot.Count==1245&&snapshot.Revision==2&&snapshot.Mode=="snapshot"&&snapshot.Data.SequenceEqual(full),"same_request_id_reauthorizes_and_returns_current_not_cached_empty");
    var learnedKnown=new CombatTestSkillSyncRequest{RequestId="learned_known",CatalogSha256=CombatTestCatalog.Sha256,KnownSession=snapshot.SkillSession,KnownRevision=snapshot.Revision,KnownHash=snapshot.ContentSha256};
    mark=wire.Frames.Count;Check((await Act("level-60")).Accepted,"real_level_command");
    Check(wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestSkillSyncOp.Changed),"non_skill_command_does_not_push_or_increment");
    mark=wire.Frames.Count;
    for(int i=0;i<3;i++){await Task.Delay(500);await wire.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="poll"+i},CombatTestOp.Reply);}
    Check(wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestSkillSyncOp.Changed),"normal_500ms_world_polls_do_not_resend_skills");
    Check((await Act("grant-equipment")).Accepted,"world_real_grant_equipment");
    Check((await Act("grant-potions")).Accepted,"world_real_grant_potions");
    Check((await Act("grant-appearance-weapons")).Accepted,"world_real_grant_appearance");
    var inventorySkills=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query with{RequestId="post_equipment_skills"},CombatTestSkillSyncOp.Reply);
    learnedKnown=learnedKnown with{KnownSession=inventorySkills.SkillSession,KnownRevision=inventorySkills.Revision,KnownHash=inventorySkills.ContentSha256};
    var inventoryWorld=await World("world_inventory_full");
    Check(inventoryWorld.State!.Items.Count==51&&inventoryWorld.WorldSync!.Inventory.Count==51,"world_real_saved_51_inventory");
    var inventoryCursor=Cursor(inventoryWorld);
    var inventoryIdle=await World("world_inventory_idle",inventoryCursor);
    Check(inventoryIdle.WorldSync!.Inventory.Mode=="unchanged"&&inventoryIdle.State!.Items.Count==0,"world_real_inventory_rows_omitted");
    var openWorld=await wire.Ask<CombatTestReply>(CombatTestOp.Open,new CombatTestOpenRequest{RequestId="world_open_full",MovementSession=travel.MovementSession},CombatTestOp.Reply);
    Check(openWorld.State!.Items.Count==51&&openWorld.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"},"world_open_full_with_51_rows");
    Check((await Act("travel-out")).Accepted,"real_travel_out");travel=await Ready("field");
    var fieldWorld=await World("world_field_old_cursor",inventoryCursor);
    Check(fieldWorld.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"}&&fieldWorld.State!.Items.Count==51&&fieldWorld.State.Combat!.Monsters.Count>0,"world_map_scope_forces_full_preserves_inventory");
    var fieldIdle=await World("world_field_idle",Cursor(fieldWorld));
    Check(fieldIdle.WorldSync is{Inventory.Mode:"unchanged",Monsters.Mode:"unchanged"}&&fieldIdle.State!.Items.Count==0&&fieldIdle.State.Combat!.Monsters.Count==0,"world_field_both_arrays_omitted");
    Check(fieldIdle.State!.Combat!.ServerTimeMs>=fieldWorld.State!.Combat!.ServerTimeMs,"world_realtime_clock_survives_omission");
    var field=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,learnedKnown with{RequestId="field_skills"},CombatTestSkillSyncOp.Reply);
    Check(field.Mode=="unchanged"&&field.SkillSession==snapshot.SkillSession&&field.Revision==learnedKnown.KnownRevision,"same_role_map_change_keeps_skill_session");
    var resetWorld=await Act("reset-monsters");
    Check(resetWorld.Accepted,"real_world_reset_command");
    Check(resetWorld.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"snapshot"}&&resetWorld.State!.Combat!.Monsters.Count>0,"world_reset_command_full");
    var postReset=await World("world_reset_old_cursor",Cursor(fieldWorld));
    Check(postReset.WorldSync!.Monsters.Mode=="snapshot","world_reset_old_monster_hash_forces_full");
    Check((await Act("travel-return")).Accepted,"real_travel_return");travel=await Ready("city_again");
    var returned=await wire.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,learnedKnown with{RequestId="returned_skills"},CombatTestSkillSyncOp.Reply);
    Check(returned.Mode=="unchanged"&&returned.SkillSession==snapshot.SkillSession&&returned.Revision==learnedKnown.KnownRevision,"roundtrip_does_not_repaginate_or_revise_skills");
    // Pause the exact queued optimized world reply immediately before writer authority check. A
    // second authenticated socket revokes that same ticket without reselecting.
    var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    host.BeforeOutboundWriteForTest=async(op,ct)=>{if(op==CombatTestOp.Reply){blocked.TrySetResult();await release.Task.WaitAsync(ct);}};
    mark=wire.Frames.Count;
    await wire.Send(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="fenced_snapshot",WorldSync=cityCursor});
    await blocked.Task.WaitAsync(TimeSpan.FromSeconds(10));
    using(var revoker=await Wire.Connect(host.Port))
    {
        Check((await revoker.Ask<AuthResult>(Op.AuthResume,new ResumeRequest{RequestId="resume",Token=auth.Token},Op.AuthResult)).Success,"second_socket_resumes_exact_ticket");
        Check((await revoker.Ask<ActionResult>(Op.Logout,new EmptyRequest{RequestId="revoke"},Op.Result)).Success,"ticket_revoked_while_snapshot_queued");
    }
    release.TrySetResult();host.BeforeOutboundWriteForTest=null;
    // Production writer closes a peer when its queued exact ticket is revoked.
    // Read to actual EOF (not timeout or a blanket exception catch), retaining
    // every intervening frame so the no-leak assertion covers the full boundary.
    await wire.ReadUntilClosed();
    Check(wire.Frames.Skip(mark).All(p=>p.Opcode!=CombatTestOp.Reply||p.Json<CombatTestReply>().RequestId!="fenced_snapshot"),"queued_snapshot_exact_ticket_write_fence_drops_old_data");
    Check(true,"revoked_queued_ticket_closes_original_tcp_peer");
    using var reconnected=await Wire.Connect(host.Port);
    var deniedReplay=await reconnected.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query,CombatTestSkillSyncOp.Reply);
    Check(!deniedReplay.Accepted&&deniedReplay.CharacterId==0&&deniedReplay.Data.Length==0&&deniedReplay.SkillSession=="","old_request_id_after_revoke_never_leaks_cached_owner");
    auth=await reconnected.Ask<AuthResult>(Op.AuthLogin,new AuthRequest{RequestId="relogin",Username=account,Password=password},Op.AuthResult);
    Check(auth.Success,"reauthentication_succeeds");
    await reconnected.Ask<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{RequestId="reselect",CharacterId=cid},Op.Result);
    var reconnectWorld=await reconnected.Ask<CombatTestReply>(CombatTestOp.StateRequest,new CombatTestStateRequest{RequestId="world_reconnect_legacy"},CombatTestOp.Reply);
    Check(reconnectWorld.WorldSync is null&&reconnectWorld.State!.Items.Count==51,"world_reconnect_retires_negotiation_and_keeps_full");
    var newSession=await reconnected.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query with{RequestId="fresh_after_auth"},CombatTestSkillSyncOp.Reply);
    Check(newSession.Accepted&&newSession.Count==1245&&newSession.Revision==1&&newSession.SkillSession!=snapshot.SkillSession,"reauthentication_selection_creates_new_skill_session");
    // Pure producer fixtures: single upgrade/delete, capability/appearance bytes,
    // and oversized union snapshots use the exact production stream and codec.
    var rows=CombatTestSkillSyncCodec.Decode(full,1245).ToArray();
    var stream=CombatTestSkillStream.Create("fixture","fixture",1,cid,1,full);
    var upgraded=rows.ToArray();upgraded[0]=upgraded[0] with{Level=2};
    var advanced=stream.Advance(CombatTestSkillSyncCodec.Encode(upgraded));var upgrade=advanced.Reply("pure",stream);
    Check(upgrade.Mode=="delta"&&upgrade.Data.Length==16&&CombatTestSkillSyncCodec.Apply(full,upgrade.Data).SequenceEqual(advanced.Data),"pure_single_upgrade_one_record");
    var deleted=advanced.Advance(CombatTestSkillSyncCodec.Encode(upgraded.Skip(1).ToArray()));var deletion=deleted.Reply("pure",advanced);
    Check(deletion.Mode=="delta"&&deletion.Count==1244&&deletion.Data.Length==16&&CombatTestSkillSyncCodec.Apply(advanced.Data,deletion.Data).SequenceEqual(deleted.Data),"pure_single_delete_one_record");
    var canonical=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(host.Store.State,BusinessStore.Json),BusinessStore.Json)!;var male=canonical.AdventurePlayers[cid];uint originalAppearance=male.AppearanceId;string originalGender=male.Gender;
    var prototype=CombatTestCatalog.View(CombatTestCatalog.Definitions.Single(s=>s.SkillId==41),1);var rules=CombatTestCombatRules.Load(null);
    var maleRow=BusinessServer.DecorateCombatTestSkill(canonical,cid,prototype,rules);
    // Projection fixture only, restored immediately. This is NOT a supported appearance command or save migration.
    CombatTestSkillSnapshot femaleRow;
    try{male.AppearanceId=10212;male.Gender="female";femaleRow=BusinessServer.DecorateCombatTestSkill(canonical,cid,prototype,rules);}
    finally{male.AppearanceId=originalAppearance;male.Gender=originalGender;}
    var appearance=CombatTestSkillStream.Create("fixture","fixture",1,cid,1,CombatTestSkillSyncCodec.Encode([maleRow]));
    var appearanceChanged=appearance.Advance(CombatTestSkillSyncCodec.Encode([femaleRow]));
    Check(appearanceChanged.Revision==2&&appearanceChanged.Hash!=appearance.Hash&&appearanceChanged.Reply("pure",appearance).Mode=="delta","pure_existing_appearance_decorator_changes_stream_without_learned_change");
    var aRows=Enumerable.Range(1,2048).Select(id=>new CombatTestSkillSnapshot{SkillId=id,Level=1}).ToArray();
    var bRows=aRows.Select(r=>r with{SkillId=r.SkillId+2048}).ToArray();
    var maximum=CombatTestSkillStream.Create("fixture","fixture",1,cid,1,CombatTestSkillSyncCodec.Encode(aRows));
    var replaced=maximum.Advance(CombatTestSkillSyncCodec.Encode(bRows));
    Check(replaced.Reply("pure",maximum).Mode=="snapshot","delta_union_over_2048_falls_back_to_bounded_snapshot");
    Check((await reconnected.Ask<AuthResult>(Op.AuthLogin,new AuthRequest{RequestId="other_login",Username="skillsyncother",Password=password},Op.AuthResult)).Success,"different_account_login");
    await reconnected.Ask<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{RequestId="other_select",CharacterId=otherCid},Op.Result);
    var other=await reconnected.Ask<CombatTestSkillSyncReply>(CombatTestSkillSyncOp.Query,query,CombatTestSkillSyncOp.Reply);
    Check(other.Accepted&&other.CharacterId==otherCid&&other.Count==0&&other.Revision==1&&other.SkillSession!=newSession.SkillSession&&other.Data.Length==0,
        "same_request_id_different_account_character_cannot_replay_old_owner_skills");
    passed=true;
}
catch(Exception e){failure=e.GetType().Name+":"+e.Message;throw;}
finally{File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{schema="combat-test-skill-sync-host-v1",passed,failure,checks},new JsonSerializerOptions{WriteIndented=true}));}

internal sealed class Wire:IDisposable
{
    private readonly TcpClient client;private readonly NetworkStream stream;
    internal List<Packet> Frames{get;}=[];
    private Wire(TcpClient client){this.client=client;stream=client.GetStream();}
    internal static async Task<Wire> Connect(int port){var tcp=new TcpClient();await tcp.ConnectAsync("127.0.0.1",port);return new(tcp);}
    internal async Task Send<T>(ushort op,T request) where T:Versioned
    {await Task.Delay(25);await FrameCodec.WriteJsonAsync(stream,op,request);}
    internal async Task<T> Ask<T>(ushort op,Versioned request,ushort reply) where T:Versioned
    {
        // Preserve runtime DTO, rather than serializing only Versioned properties.
        await Task.Delay(25);await FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),WireJson.Options));
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(true)
        {
            var packet=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("tcp_closed");Frames.Add(packet);
            if(packet.Opcode==reply&&packet.Json<Versioned>().RequestId==request.RequestId)return packet.Json<T>();
        }
    }
    internal async Task<ActionResult> AskRawResult(ushort op,string json)
    {
        await Task.Delay(25);await FrameCodec.WriteAsync(stream,op,System.Text.Encoding.UTF8.GetBytes(json));
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(true)
        {
            var packet=await FrameCodec.ReadAsync(stream,timeout.Token)??throw new IOException("tcp_closed");Frames.Add(packet);
            if(packet.Opcode==Op.Result&&packet.Json<ActionResult>().RequestOpcode==op)return packet.Json<ActionResult>();
        }
    }
    internal async Task ReadUntilClosed()
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while(await FrameCodec.ReadAsync(stream,timeout.Token) is{} packet)Frames.Add(packet);
    }
    public void Dispose(){stream.Dispose();client.Dispose();}
}
