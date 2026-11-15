using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class OrdinaryDummyRenewalStage
{
    internal static string Code(OnlineState state,uint id,long now)
    {
        if(!Ordinary35UpgradePolicy.OwnerDomain(state,id)||!state.ActiveSkills.TryGetValue(id,out var s)||
            s.OrdinaryTraining is null||s.SecondLesson is null||s.Ordinary35Upgrade is null||s.Whole is null)return "dummy_35_upgrade_required";
        var p=state.AdventurePlayers[id];var t=s.Target;var w=s.Whole;
        if(p.Ordinary35Upgrade is null||!SecondCombatLessonPolicy.OwnershipValid(s))return "dummy_35_upgrade_required";
        if(p.NoviceHunting is null||p.NoviceHunting.Rabbits.Count!=10||p.NoviceHunting.Rabbits.Any(x=>x.Hp!=0))return "dummy_original_rabbits_remaining";
        if(s.LastCastSequence>=32||OrdinaryDummyRenewalPolicy.Count(s)>=OrdinaryDummyRenewalPolicy.MaximumRenewals)return "dummy_cast_capacity";
        if(s.PendingCastId.Length!=0||w.Casts.Any(c=>c.Status!="completed")||t.Fetters.Count!=0||t.FetterCount!=0)return "active_cast_pending";
        if(!w.TargetPresent||w.ExternalTargetDeath||w.TargetLifecycle.Count!=0||t.Lifecycle!="dead"||t.Hp!=0)return "dummy_skill_defeat_required";
        string busy=OrdinaryPractice.OrdinaryPracticePolicy.BusyCode(p);if(busy.Length>0)return busy;
        long died=w.Casts.Where(c=>c.Intent.RabbitTarget is null&&c.Intent.TargetGeneration==t.Generation).SelectMany(c=>c.Events).Where(e=>e.Kind=="Death").Select(e=>e.ServerTimeMs).DefaultIfEmpty(-1).Max();
        if(died<0||now<died||now-died<OrdinaryDummyRenewalPolicy.WaitMs)return "dummy_wait";
        if(now<SecondCombatLessonPolicy.LatestRecordedTime(p,s)||now<s.CooldownUntilMs)return "dummy_wait";
        if(AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(t.Position))>3)return "dummy_out_of_range";
        long reserved=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p);
        var actor=state.Gameplay.Actors[id];
        if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserved-1||actor.Revision>long.MaxValue-reserved-1||s.Revision>=1000000||t.Revision>=AdventureInitialPolicy.MaximumRevision||state.ActiveSkillWorld!.Revision>=1000000000)return "dummy_revision_capacity";
        return "";
    }
    internal static void Apply(OnlineState next,uint id,OrdinaryDummyRenewalRequest request,long now)
    {
        string code=Code(next,id,now);if(code.Length!=0)throw new InvalidDataException(code);
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var s=next.ActiveSkills[id];
        s.DummyRenewals??=new();s.DummyRenewals.Receipts.Add(new(){RequestId=request.RequestId,RequestSha256=OrdinaryDummyRenewalPolicy.Hash(request with{RequestId=""}),Intent=request with{RequestId=""},CharacterId=id,CharacterGeneration=s.Generation,CreationSha256=p.PolicySha256,AcceptedUnixMs=now,Position=p.Position});
        s.Target.Generation=checked(s.Target.Generation+1);s.Target.Hp=s.Target.MaxHp;s.Target.Lifecycle="alive";
        s.Target.Revision++;s.Revision++;p.Revision++;a.Revision++;next.ActiveSkillWorld!.Revision++;
    }
}
