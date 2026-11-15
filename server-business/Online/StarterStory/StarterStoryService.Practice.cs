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
        var result=view with{Practice=new(round?.SkillTimeline is null?1:2,round?.SkillTimeline?.PolicyId??OrdinaryPracticeContract.Id,generation,round is null?0:health.Count(h=>h==0),
            round?.CompletedUnixMs>0?checked(round.CompletedUnixMs+OrdinaryPracticeContract.RoundWaitMs):0,code.Length==0,code){BeginRequestSha256=round?.SkillTimeline is null?null:round.RequestSha256,
            Grant=PracticeGrantView(p,view.ServerUnixMs),
            CanBeginSkills=OrdinaryPracticePolicy.BeginCode(state,p,view.ServerUnixMs,generation+1,true).Length==0,
            SkillCode=OrdinaryPracticePolicy.BeginCode(state,p,view.ServerUnixMs,generation+1,true)}};
        if(round is null)return result;
        return result with{NextAttackUnixMs=LastPracticeBasicTime(round)==0?0:checked(LastPracticeBasicTime(round)+OrdinaryPracticeContract.CooldownMs),
            Targets=Enumerable.Range(1,10).Select(id=>new NoviceHuntingTarget(id,generation,"练功兔（NEW）",100,AdventureNavigation.ClientMap,
                AdventureNavigation.Project(NoviceContacts.RabbitPosition(id)),health[id-1],50,false,false){PracticeTarget=round.SkillTimeline is null?null:OrdinaryPracticeSkillPolicy.Reference(p,round,id)}).ToArray()};
    }
    private OrdinaryPracticeGrantView PracticeGrantView(StoredAdventurePlayer p,long now)
    {
        string code=OrdinaryPracticeGrantPolicy.Code(state,p,now);
        return new(1,OrdinaryPracticeGrantPolicy.Id,OrdinaryPracticeGrantPolicy.Amount,p.OrdinaryPractice?.Grant is not null,code.Length==0,code);
    }
    internal StarterStoryReply ClaimPracticeGrant(StarterStoryCaller caller,string requestId,NoviceHuntingAttackRequest command,string movement)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,command.ExpectedRevision,(p,a)=>OrdinaryPracticeGrantPolicy.Code(state,p,now),
            (next,p,a,effects)=>{long before=a.Economy!.Cash!.Value;OrdinaryPracticeGrantPolicy.Stage(next,p.CharacterId,requestId,command,movement,now);
                effects.Add(new("cash",0,before,a.Economy.Cash!.Value,"NEW one-time advanced practice course grant; never a kill reward"));});
    }
    internal StarterStoryReply BeginPractice(StarterStoryCaller caller,string requestId,NoviceHuntingAttackRequest command,string movement)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,command.ExpectedRevision,(p,a)=>OrdinaryPracticePolicy.BeginCode(state,p,now,command.TargetGeneration,command.Version==2),
            (next,p,a,effects)=>{OrdinaryPracticePolicy.StageBegin(next,p.CharacterId,requestId,command,movement,now);
                effects.Add(new("practice-round",command.TargetGeneration,0,10,command.Version==2?"NEW skill-enabled practice; original task history unchanged":"NEW basic-only practice; original task history unchanged"));});
    }
    internal StarterStoryReply AttackPractice(StarterStoryCaller caller,string requestId,NoviceHuntingAttackRequest command,string movement)
    {
        long now=time.GetUtcNow().ToUnixTimeMilliseconds();
        return Execute(caller,command.ExpectedRevision,(p,a)=>PracticeAttackCode(p,command,now),(next,p,a,effects)=>
        {long before=p.Experience;OrdinaryPracticePolicy.StageHit(next,p.CharacterId,requestId,command,movement,now);
         effects.Add(new("practice-hit",command.TargetId,before,p.Experience,"NEW training reward, no task/drop replay"));});
    }
    private static long LastPracticeBasicTime(StoredPracticeRound r)=>r.SkillTimeline is null?r.Hits.LastOrDefault()?.UnixMs??0:r.SkillTimeline.Impacts.LastOrDefault(x=>x.BasicSource is not null)?.UnixMs??0;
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
        long last=LastPracticeBasicTime(round);
        return last>0&&now<checked(last+OrdinaryPracticeContract.CooldownMs)?"rabbit_cooldown":"";
    }
}
