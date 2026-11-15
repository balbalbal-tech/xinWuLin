using System.Text.Json;
using Jianxia2.BusinessHost.CityTour;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterTraining;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed partial class ActiveSkillService
{
    internal static bool IsOrdinaryOwner(OnlineState state,uint id)=>state.ActiveSkills.TryGetValue(id,out var s)&&s.OrdinaryTraining is not null;
    internal static string OrdinaryProfileCode(OnlineState state,uint id,StoredActiveSkillOwner s)
    {
        var p=state.AdventurePlayers[id];
        if(p.Hp<=0)return "ordinary_combat_caster_not_alive";
        if(!AdventureInitialPolicy.ProfileValid(p)||p.Gender!="male"||p.AppearanceId!=AdventureInitialPolicy.AppearanceId)
            return "ordinary_combat_presentation_unavailable";
        if(!OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(p))return "ordinary_combat_profile_changed";
        var a=state.Gameplay.Actors[id];
        if(a.Travel is not {FightState:0})return "ordinary_combat_actor_unavailable";
        if(p.OrdinaryGrowth is null&&(a.Level!=1||a.Potential!=0))return "ordinary_combat_growth_history_unknown";
        if(!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources))return "ordinary_combat_resources_invalid";
        if(!SecondCombatLessonPolicy.OwnershipValid(s))return "ordinary_combat_skill_not_owned";
        if(!OrdinaryCombatTrainingPolicy.IsEquipmentSupported(state,p))return "ordinary_combat_equipment_unsupported";
        return "";
    }
    private static void ValidateOrdinaryOwnerHeader(OnlineState state,uint id,StoredActiveSkillOwner s)
    {
        var r=s.OrdinaryTraining!;
        RequireWhole(state.AdventurePlayers.TryGetValue(id,out var p)&&state.Gameplay.Actors.TryGetValue(id,out _)&&
            state.Characters.TryGetValue(id,out var c)&&c.ProvenanceKind==AdventureInitialPolicy.ProvenanceKind,"ordinary_origin");
        var a=state.Gameplay.Actors[id];
        RequireWhole(r.PolicyId==OrdinaryCombatTrainingPolicy.Id&&r.CombatNamespace==OrdinaryCombatTrainingPolicy.Namespace&&
            s.Policy==r.PolicyId&&s.Provenance==OrdinaryCombatTrainingPolicy.Provenance&&
            s.Whole is not null&&OrdinaryCombatTrainingPolicy.IsProfileValid(s.Whole.Profile)&&
            r.CharacterId==id&&r.Generation==a.Generation&&r.Generation==p!.CharacterGeneration&&r.CreationSha256==p.PolicySha256&&
            AdventureInitialPolicy.ProfileValid(p)&&p.Gender=="male"&&p.AppearanceId==AdventureInitialPolicy.AppearanceId&&
            OrdinaryProgression.OrdinaryProgressionPolicy.GrowthProfileValid(p)&&(p.OrdinaryGrowth is not null||a.Level==1&&a.Potential==0)&&
            OrdinaryCombatTrainingPolicy.IsResourceShapeValid(p.CombatResources)&&s.InitialGas==OrdinaryCombatTrainingPolicy.MaxGas&&
            OrdinaryGrowth.OrdinaryGrowthPolicy.RequestValid(r.RequestId)&&AdventureInitialPolicy.HashValid(r.RequestSha256)&&r.Intent is not null&&r.Intent.RequestId==""&&r.Intent.Version==1&&r.Intent.LessonSkillId is null&&
            r.RequestSha256==AdventureInitialPolicy.Digest(JsonSerializer.Serialize(r.Intent,BusinessStore.Json))&&
            r.Intent.Generation==r.Generation&&r.Intent.ExpectedActorRevision==r.ExpectedActorRevision&&r.Intent.ExpectedPlayerRevision==r.ExpectedPlayerRevision&&
            r.Intent.PositionRevision==r.ExpectedPlayerRevision&&r.Intent.LearningToken is{Length:Jianxia2.Shared.OrdinaryCombatContract.TokenHexLength}&&r.Intent.LearningToken.All(char.IsAsciiHexDigit)&&
            r.Intent.MovementSession is{Length:Jianxia2.Shared.OrdinaryCombatContract.MovementSessionHexLength}&&r.Intent.MovementSession.All(char.IsAsciiHexDigit)&&
            r.ExpectedActorRevision>=1&&r.ExpectedActorRevision<a.Revision&&r.ExpectedPlayerRevision>=1&&r.ExpectedPlayerRevision<p.Revision&&
            r.LearnedUnixMs>=p.CreatedUtc.ToUnixTimeMilliseconds()&&r.LearnedUnixMs<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()&&
            r.Training273CompletionRevision==p.StarterTraining?.Completion?.PlayerRevision&&r.Training273CompletionRevision<=r.ExpectedPlayerRevision&&
            p.StarterTraining is{TriggerCompleted:true,KillCount:3}&&
            r.SectAtLearning is 0 or 1&&r.RouteAtLearning==0&&r.HpAtLearning is >=1 and <=AdventureInitialPolicy.InitialHp&&
            r.ExperienceAtLearning is >=0 and <=2000000000&&r.PotentialAtLearning>=0&&r.CashAtLearning>=0&&
            AdventureInitialPolicy.PositionDomain(r.LearnedPosition)&&
            AdventureNavigation.Distance(AdventureNavigation.Project(r.LearnedPosition),CityTourContacts.Npcs.Single(n=>n.Key=="martial-teacher").Position)<=AdventureNavigation.InteractionRadius&&s.Target.Position==StarterTrainingPolicy.Position(3)&&
            SecondCombatLessonPolicy.OwnershipValid(s),"ordinary_lesson_receipt");
        SecondCombatLessonPolicy.Validate(state,id,s);
        Ordinary35UpgradePolicy.Validate(state,id,s);
        Ordinary36UpgradePolicy.Validate(state,id,s);
        // Normal runtime never rewrites the player's admission identity/sect,
        // progression receipts or five attributes to match a mature QA profile.
    }
}
