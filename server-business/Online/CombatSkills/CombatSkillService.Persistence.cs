using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.BusinessHost.CombatSkills;

internal sealed partial class CombatSkillService
{
    internal static void Validate(OnlineState state)
    {
        if(state.CombatSkills is null||state.CombatSkills.Count>1000)throw new InvalidDataException("combat_skills_schema");
        var world=state.CombatSkillWorld;
        if(world is null){if(state.CombatSkills.Count!=0)throw new InvalidDataException("combat_world_owner_missing");return;}
        if(world.Policy!=WorldPolicy||world.RandomOrigin!="isolated-qa-explicit-seed"||world.SharedFrame<0||world.Revision<1)
            throw new InvalidDataException("combat_world_schema");
        foreach(var (id,s) in state.CombatSkills)
        {
            if(s is null||s.CharacterId!=id||!state.Characters.TryGetValue(id,out var character)||
                !state.Gameplay.Actors.TryGetValue(id,out var actor)||!state.AdventurePlayers.TryGetValue(id,out var player)||
                s.Generation!=actor.Generation||s.Generation!=player.CharacterGeneration||
                s.Revision is <1 or >AdventureInitialPolicy.MaximumRevision||s.Profile!=QaProfile||s.Provenance!=QaProvenance||s.ContactAuthority!=QaContact||
                !character.Account.StartsWith("qa1228_",StringComparison.Ordinal)||s.Learned is null||s.Learned.Count>64||
                s.Learned.Any(k=>k.Key is not(1223 or 1224 or 1228)||k.Value is null||k.Value.Id!=k.Key||k.Value.BaseLevel<1||k.Value.BaseLevel>(k.Key==1228?8:6)||k.Value.EffectiveLevel is <0 or >255)||
                s.Owner is null||s.Native is null||s.CantRestoreLife is null||s.Slot188 is null||s.Slot189 is null||s.DeadFlag80 is null||
                s.DeathQueueResolved is null||s.EarlierHeartbeatResolved is null||s.LastConsumedFrame<0||s.LastConsumedFrame>world.SharedFrame||
                s.LastHealFrame<0||s.LastHealFrame>s.LastConsumedFrame||s.LastHealBefore<0||s.LastHealAfter<0||
                s.TriggerIteratorResets<0||s.LastOperationOrder is null||s.LastOperationOrder.Count>32||
                s.LastOperationOrder.Any(x=>x is null||x.Length>256)||s.CallbackScriptIdentity is null||s.CallbackScriptIdentity.Length>128)
                throw new InvalidDataException("combat_actor_schema");
            var owner=Restore(s);var entry=s.Learned.GetValueOrDefault(1228);int registered=entry?.BaseLevel??0;
            if(registered!=(owner.State.Learned?.BaseLevel??0)||(entry?.EffectiveLevel??0)!=(owner.State.Learned?.EffectiveLevel??0)||registered==0&&owner.State.Record is not null)
                throw new InvalidDataException("combat_learned_record_mismatch");
            // This host exposes only new learn / relative setter / forget and
            // whole-owner suspend/resume in its zero-modifier profile. Every
            // present record therefore matches the current effective level and
            // enabled flag. A native receiver rejection legitimately leaves a
            // changed learned entry with NO record; preserve that source prefix.
            if(owner.State.Record is { } savedRecord&&
                (savedRecord.Level!=owner.State.Learned!.EffectiveLevel||savedRecord.Active!=owner.State.EffectsEnabled))
                throw new InvalidDataException("combat_record_level_or_activation_mismatch");
            // This isolated owner has no second producer of62/64. Persist the
            // aggregate and copied record together, never load+reapply both.
            var expected=owner.State.Record is {Active:true} record?record.Values:new Contributions(0,0);
            if(owner.State.Aggregate!=expected)throw new InvalidDataException("combat_aggregate_record_mismatch");
            var modifier=s.Native.SkillLevelModifier1228;
            if(modifier is null||modifier.Value is null||modifier.Value.Present||modifier.Value.Value is not null||
                modifier.Origin!=InputOrigin.OracleFixture||string.IsNullOrWhiteSpace(modifier.Evidence))
                throw new InvalidDataException("combat_qa_modifier_profile_mismatch");
            if(owner.State.Learned is { } learned&&learned.BaseLevel!=learned.EffectiveLevel)
                throw new InvalidDataException("combat_qa_effective_level_mismatch");
        }
        if(JsonSerializer.SerializeToUtf8Bytes(new{state.CombatSkills,state.CombatSkillWorld},BusinessStore.Json).Length>2*1024*1024)
            throw new InvalidDataException("combat_skills_budget");
    }

    // Only the isolated integration tests/preparation executable calls this,
    // under the real host gate. It deliberately creates test conditions after
    // actual normal character creation, with separate fixture provenance.
    internal void PrepareIsolatedQa(uint id,int prerequisite=1223,int level=53,long experience=2000000,long cash=1000000,int hp=10)
    {
        if(!IsSaved||faulted||state.CombatSkills.ContainsKey(id)||
            !state.Characters.TryGetValue(id,out var c)||!c.Account.StartsWith("qa1228_",StringComparison.Ordinal)||
            !state.AdventurePlayers.TryGetValue(id,out var p)||p.Sect!=0||p.Route!=0||p.Experience!=0||
            p.Inventory.Items.Count!=0||state.Gameplay.Actors[id].Level!=1||prerequisite is not(1223 or 1224))
            throw new InvalidDataException("combat_qa_requires_fresh_isolated_character");
        var a=state.Gameplay.Actors[id];p.Sect=10;p.Route=30;p.Experience=experience;p.Hp=hp;a.Level=level;a.Economy!.Cash=cash;
        var stored=CombatSkillProfiles.CreateIsolated(state,id,catalog);stored.Learned[prerequisite]=new(prerequisite,1,1);
        state.CombatSkills.Add(id,stored);owners.Add(id,Restore(stored));Bump(stored,p,a);SaveCompletedSlice();
    }
}
