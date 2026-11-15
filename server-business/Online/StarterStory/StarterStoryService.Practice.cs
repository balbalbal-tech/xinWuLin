using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;
internal sealed partial class StarterStoryService
{
    private NoviceHuntingState PracticeView(StoredAdventurePlayer p,NoviceHuntingState view)
    {
        if(!view.Adopted)return view;
        var round=OrdinaryPracticePolicy.Last(p);int generation=round?.Generation??1;
        string code=OrdinaryPracticePolicy.BeginCode(state,p,view.ServerUnixMs,generation+1);
        var health=OrdinaryPracticePolicy.Health(p);
        var result=view with{Practice=new(1,OrdinaryPracticeContract.Id,generation,round is null?0:health.Count(h=>h==0),
            round?.CompletedUnixMs>0?checked(round.CompletedUnixMs+OrdinaryPracticeContract.RoundWaitMs):0,code.Length==0,code)};
        if(round is null)return result;
        return result with{NextAttackUnixMs=round.Hits.Count==0?0:checked(round.Hits[^1].UnixMs+OrdinaryPracticeContract.CooldownMs),
            Targets=Enumerable.Range(1,10).Select(id=>new NoviceHuntingTarget(id,generation,"练功兔（NEW）",100,AdventureNavigation.ClientMap,
                AdventureNavigation.Project(NoviceContacts.RabbitPosition(id)),health[id-1],50,false,false)).ToArray()};
    }
    internal StarterStoryReply BeginPractice(StarterStoryCaller caller,string requestId,NoviceHuntingAttackRequest command,string movement)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,command.ExpectedRevision,(p,a)=>OrdinaryPracticePolicy.BeginCode(state,p,now,command.TargetGeneration),
            (next,p,a,effects)=>{OrdinaryPracticePolicy.StageBegin(next,p.CharacterId,requestId,command,movement,now);
                effects.Add(new("practice-round",command.TargetGeneration,0,10,"NEW basic-only practice; original task history unchanged"));});
    }
    internal StarterStoryReply AttackPractice(StarterStoryCaller caller,string requestId,NoviceHuntingAttackRequest command,string movement)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,command.ExpectedRevision,(p,a)=>PracticeAttackCode(p,command,now),(next,p,a,effects)=>
        {long before=p.Experience;OrdinaryPracticePolicy.StageHit(next,p.CharacterId,requestId,command,movement,now);
         effects.Add(new("practice-hit",command.TargetId,before,p.Experience,"NEW basic-only training reward, no task/drop replay"));});
    }
    private string PracticeAttackCode(StoredAdventurePlayer p,NoviceHuntingAttackRequest command,long now)
    {
        string busy=OrdinaryPracticePolicy.BusyCode(p);if(busy.Length>0)return busy;
        if(!OrdinaryCombat.Ordinary35UpgradePolicy.OwnerDomain(state,p.CharacterId))return "ordinary_practice_owner_domain";
        state.ActiveSkills.TryGetValue(p.CharacterId,out var owner);
        if(now<OrdinaryCombat.SecondCombatLessonPolicy.LatestRecordedTime(p,owner))return "ordinary_practice_clock";
        var round=OrdinaryPracticePolicy.Last(p);
        if(round is null||command.TargetGeneration!=round.Generation||command.TargetId is <1 or >10)return "rabbit_target_stale";
        if(OrdinaryPracticePolicy.Health(p)[command.TargetId-1]<=0)return "rabbit_dead";
        var point=NoviceContacts.RabbitPosition(command.TargetId);
        if(p.Hp<=0||p.Position.Map!=point.Map||!navigation.Contains(point)||!navigation.ContainsSegment(p.Position,point)||
            AdventureNavigation.Distance(AdventureNavigation.Project(p.Position),AdventureNavigation.Project(point))>1.5)return "rabbit_out_of_range";
        long last=round.Hits.LastOrDefault()?.UnixMs??0;
        return last>0&&now<checked(last+OrdinaryPracticeContract.CooldownMs)?"rabbit_cooldown":"";
    }
}
