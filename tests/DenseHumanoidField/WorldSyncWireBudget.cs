using System.Text.Json;
using Jianxia2.Shared;

internal static class WorldSyncWireBudget
{
    internal static void Run(CombatTestState real, CombatTestState stress, Action<bool,string> check, string output)
    {
        var measurements=new List<object>();int maxFull=0,maxMetadata=0;
        foreach(var pair in new[]{(Name:"actual_saved51_80",State:real),(Name:"independent_numeric_stress_not_reachable",State:stress)})
        {
            var state=pair.State with{Skills=[],SkillPage=0,SkillPageCount=1};
            var meta=CombatTestWorldSyncCodec.Snapshot(state);
            check(CombatTestWorldSyncCodec.ValidMetadata(meta),"world_metadata_valid_"+pair.Name);
            foreach(var op in new[]{CombatTestOp.StateRequest,CombatTestOp.Open,CombatTestOp.Command})
            foreach(bool accepted in new[]{true,false})
            {
                var full=new CombatTestReply{RequestId=new('f',32),RequestOpcode=op,Accepted=accepted,Saved=true,
                    SkillsDetached=true,Code=accepted?"":"combat_test_target_generation_conflict",State=state,WorldSync=meta};
                var fullBytes=WireJson.Encode(full);int overhead=fullBytes.Length-WireJson.Encode(full with{WorldSync=null}).Length;
                maxMetadata=Math.Max(maxMetadata,overhead);maxFull=Math.Max(maxFull,fullBytes.Length);
                check(overhead<=512&&fullBytes.Length<=65531,"world_full_budget_"+pair.Name+"_"+op+"_"+accepted);
                foreach(var mode in new[]{"snapshot","both_unchanged","inventory_unchanged","monsters_unchanged"})
                {
                    if((op!=CombatTestOp.StateRequest||!accepted)&&mode!="snapshot")continue;
                    bool inv=mode is "both_unchanged" or "inventory_unchanged",mon=mode is "both_unchanged" or "monsters_unchanged";
                    var reply=full with{WorldSync=meta with{Inventory=meta.Inventory with{Mode=inv?"unchanged":"snapshot"},Monsters=meta.Monsters with{Mode=mon?"unchanged":"snapshot"}},
                        State=state with{Items=inv?[]:state.Items,Combat=state.Combat is {} combat?combat with{Monsters=mon?[]:combat.Monsters}:null}};
                    var bytes=WireJson.Encode(reply);using var stream=new MemoryStream(FrameCodec.Encode(CombatTestOp.Reply,bytes));
                    var packet=FrameCodec.ReadAsync(stream).GetAwaiter().GetResult();
                    check(packet is not null&&packet.Payload.SequenceEqual(bytes)&&stream.Position==stream.Length,"world_frame_roundtrip_"+pair.Name+"_"+op+"_"+accepted+"_"+mode);
                    measurements.Add(new{scenario=pair.Name,opcode=op,accepted,mode,payload=bytes.Length,fullPayload=fullBytes.Length,metadata=overhead,
                        inventoryCount=state.Items.Count,monsterCount=state.Combat?.Monsters.Count??0,eventCount=state.Combat?.Events.Count??0});
                }
            }
        }
        var item=real.Items[0];var combatReal=real.Combat!;
        string ih=CombatTestWorldSyncCodec.InventoryHash(real),mh=CombatTestWorldSyncCodec.MonsterHash(real);
        check(ih==CombatTestWorldSyncCodec.InventoryHash(real with{Items=real.Items.Reverse().ToArray()})&&mh==CombatTestWorldSyncCodec.MonsterHash(real with{Combat=combatReal with{Monsters=combatReal.Monsters.Reverse().ToArray()}}),"world_canonical_order_independent");
        check(ih==CombatTestWorldSyncCodec.InventoryHash(real with{Revision=real.Revision+1})&&mh==CombatTestWorldSyncCodec.MonsterHash(real with{Combat=combatReal with{ServerTimeMs=combatReal.ServerTimeMs+1,CooldownUntilMs=combatReal.CooldownUntilMs+1,LastEventId=combatReal.LastEventId+1}}),"world_clock_outer_revision_not_content");
        int dynamicCase=0;
        foreach(var changed in new[]{item with{CanEquip=!item.CanEquip},item with{CanUnequip=!item.CanUnequip},item with{CanUse=!item.CanUse},item with{UnavailableCode=item.UnavailableCode+"_changed"},item with{CooldownUntilUnixMs=item.CooldownUntilUnixMs+1},item with{Quantity=item.Quantity+1}})
            check(ih!=CombatTestWorldSyncCodec.InventoryHash(real with{Items=real.Items.Select(i=>i.InstanceId==item.InstanceId?changed:i).ToArray()}),"world_inventory_complete_dynamic_digest_"+(dynamicCase++));
        check(ih!=CombatTestWorldSyncCodec.InventoryHash(real with{InventoryFreeCells=real.InventoryFreeCells+1})&&ih!=CombatTestWorldSyncCodec.InventoryHash(real with{EquippedWeaponType=real.EquippedWeaponType+1}),"world_inventory_summary_digest");
        var monster=combatReal.Monsters[0];
        foreach(var changed in new[]{monster with{Generation=monster.Generation+1},monster with{Revision=monster.Revision+1},monster with{Hp=0,Lifecycle="dead"},monster with{Position=monster.Position with{X=monster.Position.X+1}}})
            check(mh!=CombatTestWorldSyncCodec.MonsterHash(real with{Combat=combatReal with{Monsters=combatReal.Monsters.Select(m=>m.EntityId==monster.EntityId?changed:m).ToArray()}}),"world_monster_complete_digest_"+changed.EntityId+"_"+changed.Generation+"_"+changed.Revision+"_"+changed.Hp+"_"+changed.Position);
        foreach(var changed in new[]{combatReal with{Epoch=new('a',32)},combatReal with{RulesSha256=new('a',64)},combatReal with{SourceCatalogSha256=new('a',64)},combatReal with{DeploymentId=CombatTestDeployment.HumanoidField},combatReal with{GsMap=100,ClientMap=10025}})
            check(mh!=CombatTestWorldSyncCodec.MonsterHash(real with{Combat=changed}),"world_monster_scope_digest_"+changed.Epoch+"_"+changed.GsMap+"_"+changed.DeploymentId);
        check(CombatTestWorldSyncCodec.ValidRequest(new())&&!CombatTestWorldSyncCodec.ValidRequest(new(){Version=2})&&!CombatTestWorldSyncCodec.ValidRequest(new(){InventoryHash="bad"})&&!CombatTestWorldSyncCodec.ValidRequest(new(){KnownCombatEpoch="bad"}),"world_request_shape_values");
        var snapshot=CombatTestWorldSyncCodec.Snapshot(real);
        check(!CombatTestWorldSyncCodec.ValidMetadata(snapshot with{Version=2})&&!CombatTestWorldSyncCodec.ValidMetadata(snapshot with{Inventory=snapshot.Inventory with{Mode="delta"}})&&!CombatTestWorldSyncCodec.ValidMetadata(snapshot with{Inventory=snapshot.Inventory with{Count=70}}),"world_no_delta_unknown_or_unbounded");
        var synthetic=real with{Items=Enumerable.Range(0,69).Select(n=>item with{InstanceId=n+1}).ToArray()};
        check(CombatTestWorldSyncCodec.ValidMetadata(CombatTestWorldSyncCodec.Snapshot(synthetic)),"world_synthetic69_defense_not_host_reachability");
        using var legacyRequest=JsonDocument.Parse(WireJson.Encode(new CombatTestStateRequest()));
        using var legacyReply=JsonDocument.Parse(WireJson.Encode(new CombatTestReply()));
        check(!legacyRequest.RootElement.TryGetProperty("worldSync",out _)&&!legacyReply.RootElement.TryGetProperty("worldSync",out _),"world_legacy_optional_fields_absent");
        File.WriteAllText(Path.Combine(output,"WORLD_SYNC_WIRE_RESULT.json"),JsonSerializer.Serialize(new{passed=true,maxFull,maxMetadata,limit=65531,measurements,
            scope="Actual WireJson and FrameCodec on saved 51-item/80-monster fixture plus independently widened conservative stress. 69 rows are synthetic defense only; no assertion they are Host-reachable."},new JsonSerializerOptions{WriteIndented=true}));
    }
}
