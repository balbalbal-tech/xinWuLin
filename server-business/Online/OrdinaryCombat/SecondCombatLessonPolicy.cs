using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

// Additive ownership only. The immutable pre-lesson graph is replayed as its
// original35-only version, including an already-live rabbit v2 prefix if any.
internal sealed class StoredSecondCombatLesson
{
    [JsonRequired] public int Version{get;set;}=2;
    [JsonRequired] public string PolicyId{get;set;}=SecondCombatLessonPolicy.Id;
    [JsonRequired] public StoredOrdinaryCombatLesson Receipt{get;set;}=null!;
    [JsonRequired] public StoredAdventurePlayer PrefixPlayer{get;set;}=null!;
    [JsonRequired] public LearningActor PrefixActor{get;set;}=null!;
    [JsonRequired] public StoredActiveSkillOwner PrefixOwner{get;set;}=null!;
    [JsonRequired] public string PrefixPlayerSha256{get;set;}="";
    [JsonRequired] public string PrefixActorSha256{get;set;}="";
    [JsonRequired] public string PrefixOwnerSha256{get;set;}="";
}
internal static partial class SecondCombatLessonPolicy
{
    internal const string Id="new-ordinary-gs35-gs36-lessons-v2",Namespace="new-local-training/gs36-l1-v1";
    internal const string Provenance="NEW free second local martial-teacher lesson after genuine273 and GS35L1 ownership. GS36L1 only; shared existing gas/RNG/cooldown/targets/receipts, no refill. Native acquisition remains blocked: level15, skill34effective2, EXP2000 and cash1000 are not granted or charged. Root36 maps to Unity11070;179 is logical only. NEW300/600ms impacts, shared2000ms cooldown and existing2000ms fetter policy. No native sect/route grant.";
    internal static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    internal static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
    private static void Require([DoesNotReturnIf(false)] bool condition,string code){if(!condition)throw new InvalidDataException("second_lesson_"+code);}
    internal static bool OwnershipValid(StoredActiveSkillOwner s)=>
        s.OrdinaryTraining is not null && s.Learned is not null &&
        s.Learned.Count==(s.SecondLesson is null?1:2) && s.Learned.GetValueOrDefault(35) is {Id:35} first &&
        first.BaseLevel==Ordinary35UpgradePolicy.CurrentLevel(s)&&first.EffectiveLevel==first.BaseLevel&&Ordinary35UpgradePolicy.ReferenceShape(s)&&
        (s.SecondLesson is null||s.SecondLesson is{Version:2,PolicyId:Id}&&s.Learned.GetValueOrDefault(36) is {Id:36} second&&second.BaseLevel==Ordinary36UpgradePolicy.CurrentLevel(s)&&second.EffectiveLevel==second.BaseLevel&&Ordinary36UpgradePolicy.ReferenceShape(s));
    internal static bool LearnedExtension(StoredActiveSkillOwner current,StoredActiveSkillOwner prefix)=>
        Hash(current.Learned)==Hash(prefix.Learned)&&Hash(current.SecondLesson)==Hash(prefix.SecondLesson)&&Hash(current.Ordinary35Upgrade)==Hash(prefix.Ordinary35Upgrade)&&Hash(current.Ordinary36Upgrade)==Hash(prefix.Ordinary36Upgrade) ||
        Ordinary35UpgradePolicy.RetainsLearnedPrefix(current,prefix) ||
        Ordinary36UpgradePolicy.RetainsLearnedPrefix(current,prefix) ||
        prefix.Ordinary36Upgrade is null&&current.Ordinary36Upgrade is null&&prefix.Ordinary35Upgrade is null&&current.Ordinary35Upgrade is null&&prefix.SecondLesson is null && current.SecondLesson is not null &&
        OwnershipValid(prefix)&&OwnershipValid(current)&&current.SecondLesson.PrefixOwner.Revision>=prefix.Revision;
    internal static StoredSecondCombatLesson Capture(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner s,StoredOrdinaryCombatLesson receipt)
    {
        Require(s.SecondLesson is null&&OwnershipValid(s)&&s.PendingCastId=="","capture_owner");
        var player=Copy(p);var actor=Copy(a);var owner=Copy(s);
        return new(){Receipt=receipt,PrefixPlayer=player,PrefixActor=actor,PrefixOwner=owner,
            PrefixPlayerSha256=Hash(player),PrefixActorSha256=Hash(actor),PrefixOwnerSha256=Hash(owner)};
    }
    internal static void Validate(OnlineState state,uint id,StoredActiveSkillOwner owner)
    {
        var second=owner.SecondLesson; if(second is null)return;
        Require(second.Version==2&&second.PolicyId==Id&&second.Receipt is not null&&second.PrefixPlayer is not null&&second.PrefixActor is not null&&second.PrefixOwner is not null,"schema");
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];var before=second.PrefixOwner;var old=second.PrefixPlayer;var actor=second.PrefixActor;var r=second.Receipt;
        Require(before.SecondLesson is null&&OwnershipValid(before)&&OwnershipValid(owner)&&before.PendingCastId==""&&before.Whole is not null&&
            before.Whole.Casts.All(c=>c.Status=="completed")&&old.CharacterId==id&&old.CharacterGeneration==owner.Generation&&actor.Id==id&&actor.Generation==owner.Generation&&
            before.CharacterId==id&&before.Generation==owner.Generation&&second.PrefixPlayerSha256==Hash(old)&&second.PrefixActorSha256==Hash(actor)&&second.PrefixOwnerSha256==Hash(before),"prefix_identity");
        Require(old.CreatedUtc==p.CreatedUtc&&old.PolicyId==p.PolicyId&&old.PolicyVersion==p.PolicyVersion&&old.PolicySha256==p.PolicySha256&&
            old.Gender==p.Gender&&old.AppearanceId==p.AppearanceId&&before.Policy==owner.Policy&&before.Provenance==owner.Provenance&&
            Hash(before.OrdinaryTraining)==Hash(owner.OrdinaryTraining)&&owner.InitialGas==before.InitialGas&&owner.Whole is not null&&
            owner.Whole.Profile==before.Whole.Profile&&owner.Whole.InitialProbabilitySeed==before.Whole.InitialProbabilitySeed&&owner.Whole.InitialByteSeed==before.Whole.InitialByteSeed&&
            owner.Revision>=before.Revision+1&&a.Revision>=actor.Revision+1&&p.Revision>=old.Revision+1&&
            old.CombatResources is not null&&old.CombatResources.MaxGas==10&&old.CombatResources.Gas>=0,"immutable_owner");
        Require(r.PolicyId==Id&&r.CombatNamespace==Namespace&&r.CharacterId==id&&r.Generation==owner.Generation&&r.CreationSha256==p.PolicySha256&&
            r.Intent is{Version:1,RequestId:"",LessonSkillId:36}&&r.RequestId is not null&&OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&
            r.RequestId!=before.OrdinaryTraining!.RequestId&&
            r.RequestSha256==AdventureInitialPolicy.Digest(JsonSerializer.Serialize(r.Intent,BusinessStore.Json))&&r.Intent.Generation==owner.Generation&&
            r.ExpectedActorRevision==actor.Revision&&r.ExpectedPlayerRevision==old.Revision&&r.Intent.ExpectedActorRevision==actor.Revision&&r.Intent.ExpectedPlayerRevision==old.Revision&&
            r.Intent.PositionRevision==old.Revision&&r.Intent.MovementSession is{Length:32}&&r.Intent.MovementSession.All(char.IsAsciiHexDigit)&&
            r.Intent.LearningToken is{Length:64}&&r.Intent.LearningToken.All(char.IsAsciiHexDigit)&&
            r.LearnedUnixMs>=old.CreatedUtc.ToUnixTimeMilliseconds()&&r.LearnedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&
            r.Training273CompletionRevision==old.StarterTraining?.Completion?.PlayerRevision&&old.StarterTraining is{TriggerCompleted:true,KillCount:3}&&
            r.LearnedPosition==old.Position&&AdventureNavigation.Distance(AdventureNavigation.Project(old.Position),CityTourContacts.Npcs.Single(n=>n.Key=="martial-teacher").Position)<=AdventureNavigation.InteractionRadius&&
            r.SectAtLearning==old.Sect&&r.RouteAtLearning==old.Route&&r.HpAtLearning==old.Hp&&old.Hp>0&&r.ExperienceAtLearning==old.Experience&&
            r.PotentialAtLearning==actor.Potential&&r.CashAtLearning==actor.Economy!.Cash,"receipt");
        Require(owner.Whole.TargetLifecycle.Count>=before.Whole.TargetLifecycle.Count&&
            owner.Whole.TargetLifecycle.Take(before.Whole.TargetLifecycle.Count).SequenceEqual(before.Whole.TargetLifecycle)&&
            owner.Whole.TargetLifecycle.Skip(before.Whole.TargetLifecycle.Count).All(x=>x.ServerTimeMs>=r.LearnedUnixMs)&&
            (!before.Whole.ExternalTargetDeath||owner.Whole.ExternalTargetDeath)&&
            (before.Whole.TargetPresent||!owner.Whole.TargetPresent)&&owner.Target.Revision>=before.Target.Revision&&
            owner.Target.Id==before.Target.Id&&OrdinaryGasRecoveryPolicy.RetainsPrefix(owner.GasRecoveries,before.GasRecoveries,actor.Revision,old.Revision,before.Revision,r.LearnedUnixMs)&&OrdinaryEarlyGasRecoveryPolicy.RetainsPrefix(owner.EarlyGasRecovery,before.EarlyGasRecovery,actor.Revision,old.Revision,before.Revision,r.LearnedUnixMs)&&OrdinaryDummyRenewalPolicy.RetainsTargetPrefix(owner,before,actor.Revision,old.Revision,r.LearnedUnixMs)&&owner.Target.Position==before.Target.Position&&
            owner.Target.ModelResource==before.Target.ModelResource&&owner.Target.MaxHp==before.Target.MaxHp,"target_lifecycle_prefix");
        Require(owner.Whole.Casts.Count>=before.Whole.Casts.Count,"cast_prefix_count");
        for(int i=0;i<before.Whole.Casts.Count;i++)
        {
            var oldCast=before.Whole.Casts[i];var retained=Copy(owner.Whole.Casts[i]);
            Require(retained.Events.Count>=oldCast.Events.Count&&retained.Events.Take(oldCast.Events.Count).SequenceEqual(oldCast.Events)&&
                retained.Events.Skip(oldCast.Events.Count).All(e=>e.Kind=="FetterExpired"&&e.ServerTimeMs>=r.LearnedUnixMs&&e.Revision>before.Revision+1&&(e.RabbitTarget is null||e.PlayerRevision>old.Revision)),"event_prefix");
            retained.Events=Copy(oldCast.Events);Require(Hash(retained)==Hash(oldCast),"cast_prefix");
        }
        foreach(var cast in owner.Whole.Casts.Skip(before.Whole.Casts.Count))
            Require(cast.Intent.PositionRevision>old.Revision&&cast.Intent.ExpectedRevision>before.Revision&&cast.AcceptedMs>=r.LearnedUnixMs&&
                cast.Events.Count>0&&cast.Events[0].Revision==cast.Intent.ExpectedRevision+1&&
                cast.Events.All(e=>e.Revision>before.Revision+1&&e.ServerTimeMs>=r.LearnedUnixMs&&
                    (e.RabbitTarget is null||e.PlayerRevision>old.Revision)),"post_lesson_cast_fence");
        ActiveSkillService.ValidateSecondLessonLegacy(state,id,old,actor,before);
        ValidatePlayerHistory(p,old,actor,before,r.LearnedUnixMs);
    }
}
