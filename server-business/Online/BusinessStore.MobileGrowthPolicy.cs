using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessScripts;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

// NEW finite fresh-player domain, separate from unchanged static/idle admission.
// Task261's actual completion bit is its existing durable reward receipt; the
// original ordinary upgrade receipt accounts for spending the earned ten EXP.
internal static class MobileMetricGrowthPolicy
{
    internal const string Id="new-mobile-task261-earned10-level1to2-v1";

    // Called only inside actual CreateAdventurePlayer's private proposal, after
    // its initial metric record is inserted, before the common durable Write.
    // No save/enrollment path retrofits this capability onto existing records.
    internal static void MarkFresh(OnlineState proposal,uint id)
    {
        if(!proposal.MobileMetricRecords.TryGetValue(id,out var metric)||metric.GrowthPolicy is not null||
            metric.Revision!=1||proposal.AdventurePlayers[id].Revision!=1||proposal.Gameplay.Actors[id].Revision!=1||
            !MobileRuntimePolicy.BaseEligible(proposal,id,preserveActualHp:true)||
            proposal.AdventurePlayers[id].Tasks.GetValueOrDefault(3359)!=0||
            proposal.AdventurePlayers[id].Tasks.GetValueOrDefault(3016)!=0)
            throw new InvalidDataException("mobile_growth_fresh_creation_required");
        proposal.MobileMetricRecords[id]=metric with{GrowthPolicy=Id};
        if(!Eligible(proposal,id))throw new InvalidDataException("mobile_growth_fresh_domain");
    }

    internal static bool Eligible(OnlineState s,uint id)
    {
        if(!s.MobileMetricRecords.TryGetValue(id,out var metric)||metric is null||metric.GrowthPolicy!=Id||
            metric.Policy!=NewMobileRepeatedMetricProfile.PolicyId||!MobileMetricStorePolicy.MapOf(metric).AllowsPortalTravel||
            s.MobileRuntimeRecords.ContainsKey(id)||!s.AdventurePlayers.TryGetValue(id,out var p)||
            !s.Gameplay.Actors.TryGetValue(id,out var a)||!s.Characters.TryGetValue(id,out var c)||
            c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||
            metric.CharacterId!=id||metric.CharacterGeneration!=p.CharacterGeneration||a.Generation!=p.CharacterGeneration)
            return false;
        // Preserve the other finite mobile owner restrictions verbatim in intent.
        if(p.Tasks is null||!AdventureInitialPolicy.ProfileValid(p)||p.AppearanceId!=1011||p.Gender!="male"||p.Sect!=0||p.Route!=0||
            !MobilePlayerDeathPolicy.ValidHealth(metric,p.Hp,p.MaxHp)||p.Hp>p.MaxHp||p.MaxHp!=100||a.Skills.Count!=0||a.Economy?.Cash!=0||
            a.Economy.Skill3Recipes is not{Count:0}||a.Travel?.FightState!=0||a.Travel.PartyId is not null||
            (!MobileMedicineInventoryPolicy.HasMedicine(metric) ? p.Inventory.Items.Count!=0||p.Inventory.Equipment.Count!=0||p.Inventory.BagSlots.Any(v=>v!=0) : !MobileMedicinePolicy.InventoryEligible(s,id))||
            p.CombatResources is not null||p.NoviceHunting is not null||p.OrdinaryCrafting is not null||
            p.OrdinaryProgression is not null||p.OrdinaryStorage is not null||p.HeadgearUse is not null||p.Quest283 is not null||
            p.FactionTravel is not null||p.CityTour is not null||p.StarterTraining is not null||p.StarterTown is not null||
            s.ActiveSkills.ContainsKey(id)||s.CombatSkills.ContainsKey(id))return false;
        // Only unaccepted261, active261, or completed261; never admit262+.
        if(p.Tasks.GetValueOrDefault(2956)!=0||p.Tasks.GetValueOrDefault(3378)!=0||
            p.Tasks.GetValueOrDefault(3017)!=0||Enumerable.Range(2969,39).Any(k=>p.Tasks.GetValueOrDefault(k)!=0))return false;
        long active=p.Tasks.GetValueOrDefault(2968),completed=p.Tasks.GetValueOrDefault(3016),step=p.Tasks.GetValueOrDefault(3359);
        bool earned=active==0&&completed==4096&&step==1;
        bool before=completed==0&&(active==0&&step==0||active==261&&step==1);
        if(!before&&!earned)return false;
        if(p.OrdinaryGrowth is null)
            return a.Level==1&&a.Potential==0&&p.Experience==(earned?10:0);
        if(!earned||a.Level!=2||a.Potential!=3||p.Experience!=0)return false;
        var growth=p.OrdinaryGrowth;
        if(growth.PolicyId!=OrdinaryGrowthPolicy.Id||growth.Version!=1||growth.SourceSha256!=OrdinaryGrowthPolicy.SourceSha256||
            growth.ModuleSha256!=VerifiedPlayerGrowthEntry.ModuleSha256||growth.Receipts is not{Count:1})return false;
        var receipt=growth.Receipts[0];
        if(receipt is null||receipt.TargetLevel!=2||receipt.Cost!=10||receipt.PotentialGain!=3||receipt.Generation!=p.CharacterGeneration)return false;
        // Existing source receipt/timer validation remains authoritative, including
        // one-shot pending/completed timestamps and actor/player revision bounds.
        try { OrdinaryGrowthService.Validate(s); }
        catch(InvalidDataException){return false;}
        return true;
    }
}

internal sealed partial class BusinessStore
{
    internal bool MobileGrowthEnabled { get; private set; }
    // Actual Host startup configures this before admitting fresh creation. It
    // does not rewrite or mark any loaded record.
    internal void ConfigureMobileGrowth(bool enabled)=>MobileGrowthEnabled=enabled;
}

internal sealed partial class BusinessStore
{
    // The actual Host serialization gate and exact captured lease remain held.
    // The source VM has already returned before this managed commit delegate.
    internal void CommitMobileGrowth(OnlineState proposal,Action publish,Action validateOwner)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        ArgumentNullException.ThrowIfNull(publish);
        ArgumentNullException.ThrowIfNull(validateOwner);
        if(!MobileGrowthEnabled)throw new InvalidOperationException("mobile_growth_disabled");
        if(HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted)
            throw new InvalidOperationException("mobile_growth_store_transition_pending");
        string before=PreparedWholeTransition.Fingerprint(State);
        try
        {
            WritePreparedWholeTransition(proposal,before,validateOwner);
            publish();
            CompletePreparedWholePublication();
        }
        catch(Exception error)
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)
            {
                LatchWholeTransitionRecoveryRequired();
                // Even IOException after a possibly successful replace must not
                // be interpreted by the old source service as a safe save retry.
                throw new InvalidOperationException("mobile_growth_cold_reload_required",error);
            }
            CompletePreparedWholePublication();
            throw;
        }
    }
}
