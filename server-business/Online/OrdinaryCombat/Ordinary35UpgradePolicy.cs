using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

internal static class Ordinary35UpgradePolicy
{
    internal static string Hash<T>(T value)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(value,BusinessStore.Json));
    private static void Require([DoesNotReturnIf(false)] bool value,string code)
    {if(!value)throw new InvalidDataException("ordinary35_upgrade_"+code);}
    internal static Ordinary35UpgradeReference Reference(StoredOrdinary35Upgrade r)=>new(Hash(r),r.ExpectedActorRevision,
        r.ExpectedPlayerRevision,r.ExpectedCombatRevision,r.CastSequenceCut,r.AcceptedUnixMs);
    internal static bool OwnerDomain(OnlineState state,uint id)=>!state.CombatSkills.ContainsKey(id)&&
        !state.Wanted.ContainsKey(id)&&!state.WantedTurnIns.ContainsKey(id)&&!state.WantedLifecycles.ContainsKey(id)&&
        !state.MobileMetricRecords.ContainsKey(id)&&!state.MobileRuntimeRecords.ContainsKey(id);
    internal static int CurrentLevel(StoredActiveSkillOwner s)=>s.Ordinary35Upgrade is null?1:2;
    internal static int LevelAt(StoredActiveSkillOwner s,int skill,long sequence)
        =>skill==36?Ordinary36UpgradePolicy.LevelAt(s,skill,sequence):skill==35&&s.Ordinary35Upgrade is{} r&&sequence>r.CastSequenceCut?2:1;
    internal static int LevelAt(StoredOrdinary35Upgrade? receipt,int skill,long sequence)
        =>skill==35&&receipt is not null&&sequence>receipt.CastSequenceCut?2:1;
    internal static bool ReferenceShape(StoredActiveSkillOwner s)=>s.Ordinary35Upgrade is null||
        s.Ordinary35Upgrade is{ExpectedActorRevision:>0,ExpectedPlayerRevision:>0,ExpectedCombatRevision:>0,CastSequenceCut:>=0,AcceptedUnixMs:>=0} r&&
        AdventureInitialPolicy.HashValid(r.ReceiptSha256)&&r.ExpectedCombatRevision<s.Revision&&r.CastSequenceCut<=s.LastCastSequence&&s.SecondLesson is not null;
    internal static bool RetainsLearnedPrefix(StoredActiveSkillOwner current,StoredActiveSkillOwner prefix)
    {
        if(prefix.Ordinary35Upgrade is not null||current.Ordinary35Upgrade is not{} upgrade||
            !SecondCombatLessonPolicy.OwnershipValid(prefix)||!SecondCombatLessonPolicy.OwnershipValid(current)||
            upgrade.ExpectedCombatRevision<prefix.Revision)return false;
        // Existing first-to-second lesson extension is still independently checked.
        // Normalize only this explicit final level step, never historical receipts.
        var atLevelOne=SecondCombatLessonPolicy.Copy(current);atLevelOne.Ordinary35Upgrade=null;atLevelOne.Learned[35]=new(35,1,1);
        return SecondCombatLessonPolicy.LearnedExtension(atLevelOne,prefix);
    }
    internal static void Validate(OnlineState state,uint id,StoredActiveSkillOwner owner)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var r=p.Ordinary35Upgrade;
        if(r is null)
        {Require(owner.Ordinary35Upgrade is null&&p.Ordinary35CashCheckpoints is null,"absent_pair");return;}
        Require(OwnerDomain(state,id),"owner_domain");
        Require(r.Version==1&&r.PolicyId==Ordinary35UpgradeContract.Id&&r.PrefixPlayer is not null&&r.PrefixActor is not null&&r.PrefixOwner is not null,"schema");
        var old=r.PrefixPlayer;var actor=r.PrefixActor;var before=r.PrefixOwner;
        Require(old.Ordinary35Upgrade is null&&old.Ordinary35CashCheckpoints is null&&actor.CashHistory is null&&before.Ordinary35Upgrade is null&&
            before.SecondLesson is not null&&SecondCombatLessonPolicy.OwnershipValid(before)&&before.PendingCastId==""&&before.Whole is not null&&
            before.Whole.Casts.All(c=>c.Status=="completed"),"finite_prefix");
        Require(r.CharacterId==id&&old.CharacterId==id&&actor.Id==id&&before.CharacterId==id&&r.Generation==a.Generation&&r.Generation==owner.Generation&&
            r.Generation==p.CharacterGeneration&&r.Generation==old.CharacterGeneration&&r.Generation==actor.Generation&&r.Generation==before.Generation&&
            r.CreationSha256==p.PolicySha256&&old.PolicySha256==p.PolicySha256&&old.CreatedUtc==p.CreatedUtc&&
            r.PrefixPlayerSha256==Hash(old)&&r.PrefixActorSha256==Hash(actor)&&r.PrefixOwnerSha256==Hash(before),"prefix_identity");
        Require(owner.Ordinary35Upgrade==Reference(r)&&r.ExpectedActorRevision==actor.Revision&&r.ExpectedPlayerRevision==old.Revision&&
            r.ExpectedCombatRevision==before.Revision&&r.CastSequenceCut==before.LastCastSequence&&
            a.Revision>actor.Revision&&p.Revision>old.Revision&&owner.Revision>before.Revision&&
            r.ExperienceBefore==old.Experience&&r.CashBefore==actor.Economy?.Cash&&r.ExperienceBefore>=1500&&r.CashBefore>=750&&
            r.ExperienceAfter==checked(r.ExperienceBefore-1500)&&r.CashAfter==checked(r.CashBefore-750)&&
            actor.Level>=15&&AdventureNavigation.Distance(AdventureNavigation.Project(old.Position),CityTour.CityTourContacts.Npcs.Single(n=>n.Key=="martial-teacher").Position)<=AdventureNavigation.InteractionRadius&&old.Hp>0&&actor.Travel is{FightState:0}&&old.Route==0&&old.OrdinaryGrowth is not null&&
            old.OrdinaryGrowth.Receipts.All(x=>x.Timer.Completed)&&old.OrdinaryCrafting?.Receipts.Any(x=>x.Status=="pending")!=true,"paid_receipt");
        Require(r.Intent is{Version:1,RequestId:"",LessonSkillId:null}&&r.RequestSha256==Hash(r.Intent)&&
            r.Intent.Generation==r.Generation&&r.Intent.ExpectedActorRevision==r.ExpectedActorRevision&&r.Intent.ExpectedPlayerRevision==r.ExpectedPlayerRevision&&
            r.Intent.ExpectedCombatRevision==r.ExpectedCombatRevision&&r.Intent.MovementSession==r.MovementSession&&r.Intent.PositionRevision==r.PositionRevision&&r.Intent.LearningToken==r.LearningToken&&
            OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&AdventureInitialPolicy.HashValid(r.RequestSha256)&&
            r.PositionRevision==old.Revision&&r.MovementSession is{Length:32}&&r.MovementSession.All(char.IsAsciiHexDigit)&&
            r.LearningToken is{Length:64}&&r.LearningToken.All(char.IsAsciiHexDigit)&&
            r.AcceptedUnixMs>=SecondCombatLessonPolicy.LatestRecordedTime(old,before)&&r.AcceptedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"command_fence");
        Require(owner.Policy==before.Policy&&owner.Provenance==before.Provenance&&owner.InitialGas==before.InitialGas&&
            Hash(owner.OrdinaryTraining)==Hash(before.OrdinaryTraining)&&Hash(owner.SecondLesson)==Hash(before.SecondLesson)&&owner.Whole is not null&&
            owner.Whole.Profile==before.Whole.Profile&&owner.Whole.InitialByteSeed==before.Whole.InitialByteSeed&&
            owner.Whole.InitialProbabilitySeed==before.Whole.InitialProbabilitySeed,"immutable_combat_prefix");
        Require(owner.Whole.TargetLifecycle.Count>=before.Whole.TargetLifecycle.Count&&
            owner.Whole.TargetLifecycle.Take(before.Whole.TargetLifecycle.Count).SequenceEqual(before.Whole.TargetLifecycle)&&
            owner.Whole.TargetLifecycle.Skip(before.Whole.TargetLifecycle.Count).All(x=>x.ServerTimeMs>=r.AcceptedUnixMs)&&
            (!before.Whole.ExternalTargetDeath||owner.Whole.ExternalTargetDeath)&&(before.Whole.TargetPresent||!owner.Whole.TargetPresent)&&
            owner.Target.Id==before.Target.Id&&OrdinaryGasRecoveryPolicy.RetainsPrefix(owner.GasRecoveries,before.GasRecoveries,actor.Revision,old.Revision,before.Revision,r.AcceptedUnixMs)&&OrdinaryEarlyGasRecoveryPolicy.RetainsPrefix(owner.EarlyGasRecovery,before.EarlyGasRecovery,actor.Revision,old.Revision,before.Revision,r.AcceptedUnixMs)&&OrdinaryDummyRenewalPolicy.RetainsTargetPrefix(owner,before,actor.Revision,old.Revision,r.AcceptedUnixMs)&&owner.Target.Position==before.Target.Position&&
            owner.Target.ModelResource==before.Target.ModelResource&&owner.Target.MaxHp==before.Target.MaxHp&&
            owner.Target.Revision>=before.Target.Revision,"target_lifecycle_prefix");
        Require(owner.Whole.Casts.Count>=before.Whole.Casts.Count,"cast_count");
        for(int i=0;i<before.Whole.Casts.Count;i++)
        {
            var oldCast=before.Whole.Casts[i];var retained=SecondCombatLessonPolicy.Copy(owner.Whole.Casts[i]);
            Require(retained.Events.Count>=oldCast.Events.Count&&retained.Events.Take(oldCast.Events.Count).SequenceEqual(oldCast.Events)&&
                retained.Events.Skip(oldCast.Events.Count).All(e=>e.Kind=="FetterExpired"&&e.ServerTimeMs>=r.AcceptedUnixMs&&e.Revision>r.ExpectedCombatRevision+1),"cast_events_prefix");
            retained.Events=SecondCombatLessonPolicy.Copy(oldCast.Events);Require(Hash(retained)==Hash(oldCast),"cast_prefix");
        }
        foreach(var cast in owner.Whole.Casts.Skip(before.Whole.Casts.Count))
            Require(cast.Intent.ExpectedRevision>r.ExpectedCombatRevision&&cast.Intent.PositionRevision>r.ExpectedPlayerRevision&&cast.AcceptedMs>=r.AcceptedUnixMs&&
                cast.Intent.SkillLevel==LevelAt(owner,cast.Intent.SkillId,cast.Intent.CastSequence),"new_cast_cut");
        ActiveSkillService.ValidateOrdinary35UpgradePrefix(state,id,old,actor,before);
        SecondCombatLessonPolicy.ValidatePlayerHistory(p,old,actor,before,r.AcceptedUnixMs);
        Quest283Transactions.Quest283SkillCompatibility.RequireUpgradeExperienceTail(p,checked(r.ExpectedPlayerRevision+1),r.ExperienceAfter);
        Ordinary35UpgradeCashTail.Require(p,a);
    }
}
