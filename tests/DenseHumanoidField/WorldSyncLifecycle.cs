using Jianxia2.BusinessHost;
using Jianxia2.Shared;

internal static class WorldSyncLifecycle
{
    internal static void Run(Fixture f, Action<bool,string> check, string output)
    {
        // Real durable use and the real current-time ItemPolicy.View. This clock
        // seam changes no inventory ledger and no persistent revision at expiry.
        f.Cast(105001);
        var usable=f.View().Items.First(i=>i.Genre==1&&i.ManaRestorePercent>0&&i.CanUse);
        // Consume resources through real saved casts, so one potion cannot fill
        // mana completely: natural expiry must restore CanUse, not only a code.
        int casts=0;
        while(f.View().Mana >= f.View().MaxMana*(100-usable.ManaRestorePercent)/100)
        {
            if(++casts>100)throw new InvalidDataException("bounded_mana_spend_fixture");
            f.Cast(f.View().Combat!.Monsters.First(m=>m.Hp>0).EntityId);
        }
        var request=f.Request("use-potion") with{ItemInstanceId=usable.InstanceId,ItemGeneration=usable.Generation};
        check(f.Service.Command(f.Caller,request) is{Accepted:true,Saved:true},"world_real_potion_use_saved");
        var during=f.View();var row=during.Items.Single(i=>i.InstanceId==usable.InstanceId);
        check(!row.CanUse&&row.UnavailableCode=="combat_test_potion_cooldown"&&row.Quantity==usable.Quantity-1,"world_real_potion_cooldown_row");
        check(during.Items.Where(i=>i.Genre==row.Genre&&i.Detail==row.Detail&&i.Particular==row.Particular).All(i=>i.CooldownUntilUnixMs==row.CooldownUntilUnixMs),"world_potion_shared_absolute_deadline");
        string inventory=CombatTestWorldSyncCodec.InventoryHash(during),monsters=CombatTestWorldSyncCodec.MonsterHash(during);
        byte[] durable=f.Live();f.Clock.Set(row.CooldownUntilUnixMs-1);
        check(CombatTestWorldSyncCodec.InventoryHash(f.View())==inventory,"world_before_deadline_hash_stable");
        f.Clock.Set(row.CooldownUntilUnixMs);var after=f.View();
        check(CombatTestWorldSyncCodec.InventoryHash(after)!=inventory&&after.Items.Single(i=>i.InstanceId==row.InstanceId) is {CanUse:true,UnavailableCode:""},"world_exact_expiry_recomputes_eligibility_digest");
        check(after.Revision==during.Revision&&f.Live().SequenceEqual(durable)&&CombatTestWorldSyncCodec.MonsterHash(after)==monsters,"world_expiry_no_save_revision_or_monster_change");
        File.WriteAllBytes(Path.Combine(output,"world-potion-before-full.json"),WireJson.Encode(new CombatTestReply{
            RequestId="potion-before",RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,SkillsDetached=true,
            State=during with{Skills=[],SkillPage=0,SkillPageCount=1},WorldSync=CombatTestWorldSyncCodec.Snapshot(during)}));
        File.WriteAllBytes(Path.Combine(output,"world-potion-after-full.json"),WireJson.Encode(new CombatTestReply{
            RequestId="potion-after",RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,SkillsDetached=true,
            State=after with{Skills=[],SkillPage=0,SkillPageCount=1},WorldSync=CombatTestWorldSyncCodec.Snapshot(after)}));
        var meta=CombatTestWorldSyncCodec.Snapshot(after);
        var full=new CombatTestReply{RequestId="world-pure",RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,SkillsDetached=true,State=after,WorldSync=meta};
        var cursor=new CombatTestWorldSyncRequest{KnownCombatEpoch=after.Combat!.Epoch,InventoryHash=inventory,MonsterHash=monsters};
        var encoded=BusinessServer.PrepareCombatTestWorldReply(full,cursor,true);
        check(encoded.WorldSync is{Inventory.Mode:"snapshot",Monsters.Mode:"unchanged"}&&encoded.State!.Items.Count==51&&encoded.State.Combat!.Monsters.Count==0,"world_expiry_only_inventory_snapshot");
        bool denied=false;
        try{BusinessServer.PrepareCombatTestWorldReply(full with{State=after with{MenuToken=new string('x',65532)}},cursor,true);}
        catch(InvalidDataException e){denied=e.Message=="combat_test_world_sync_payload_capacity";}
        check(denied,"world_oversize_full_never_hidden_by_unchanged");
    }
}
