using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.NoviceHunting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryPractice;

// NEW ordinary training only. Original generation1 rabbits and task rewards are immutable.
internal static partial class OrdinaryPracticePolicy
{
    internal const long HitReserveBytes=OrdinaryPracticeContract.RoundReserveBytes/OrdinaryPracticeContract.HitsPerRound;
    internal static string Hash<T>(T value)=>Ordinary35UpgradePolicy.Hash(value);
    internal static T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    internal static bool RequestValid(string value)=>value is{Length:>=1 and <=64}&&value.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or ':' or '.');
    internal static bool Hex(string value,int length)=>value is not null&&value.Length==length&&value.All(char.IsAsciiHexDigit);
    internal static string CommandHash(string session,long revision,int target,int generation,int version=1)=>Hash(new NoviceHuntingAttackRequest{Version=version,Session=session,ExpectedRevision=revision,TargetId=target,TargetGeneration=generation});
    internal static StoredPracticeRound? Last(StoredAdventurePlayer p)=>p.OrdinaryPractice?.Rounds.LastOrDefault();
    internal static int RemainingCommands(StoredAdventurePlayer p)=>Last(p) is{CompletedUnixMs:0} r?(r.SkillTimeline is null?OrdinaryPracticeContract.HitsPerRound-r.Hits.Count:OrdinaryPracticeSkillRules.BasicCompletionCommands(Health(p))+r.SkillTimeline.PendingImpactCommands):0;
    internal static int[] Health(StoredAdventurePlayer p)
    {
        var last=Last(p);var hp=Enumerable.Repeat(OrdinaryPracticeContract.Hp,10).ToArray();
        if(last?.SkillTimeline is not null)return OrdinaryPracticeSkillPolicy.CurrentHealth(last);
        if(last is not null)foreach(var hit in last.Hits)hp[hit.LocalId-1]=hit.HpAfter;
        return hp;
    }
    internal static string BusyCode(StoredAdventurePlayer p)=>
        p.OrdinaryGrowth?.Receipts.Any(r=>!r.Timer.Completed)==true?"ordinary_practice_growth_pending":
        p.OrdinaryCrafting?.Receipts.Any(r=>r.Status=="pending")==true?"ordinary_practice_craft_pending":
        p.OrdinaryCrafting?.RestReceipts?.Any(r=>r.Status=="pending")==true?"ordinary_practice_rest_pending":"";
    internal static string BeginCode(OnlineState state,StoredAdventurePlayer p,long now,int generation,bool skills=false)
    {
        string busy=BusyCode(p);if(busy.Length>0)return busy;
        if(skills&&!ActiveSkills.ActiveSkillService.PracticeSkillOwner(state,p.CharacterId))return "practice_skill_scope_unavailable";
        if(!Ordinary35UpgradePolicy.OwnerDomain(state,p.CharacterId))return "ordinary_practice_owner_domain";
        if(p.NoviceHunting is not{} n||!n.Completions.ContainsKey(279)||n.Rabbits.Count!=10||n.Rabbits.Any(r=>r.Hp!=0))return "ordinary_practice_original_incomplete";
        if(p.Hp<=0||p.Position.Map!=100)return "ordinary_practice_location";
        if(state.ActiveSkills.TryGetValue(p.CharacterId,out var owner)&&owner.PendingCastId.Length!=0)return "active_cast_pending";
        state.ActiveSkills.TryGetValue(p.CharacterId,out var priorOwner);
        if(now<SecondCombatLessonPolicy.LatestRecordedTime(p,priorOwner))return "ordinary_practice_clock";
        var last=Last(p);
        if(last?.SkillTimeline?.Facets.Values.Any(f=>f.Fetters.Count!=0)==true)return "practice_skill_fetter_pending";
        if(generation!=(last?.Generation??1)+1)return "rabbit_target_stale";
        if(last is not null&&(last.CompletedUnixMs==0||now<checked(last.CompletedUnixMs+OrdinaryPracticeContract.RoundWaitMs)))return "ordinary_practice_round_wait";
        if((p.OrdinaryPractice?.Rounds.Count??0)>=OrdinaryPracticeContract.MaxRounds)return "ordinary_practice_record_limit";
        int reserve=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p);
        if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserve-OrdinaryPracticeContract.HitsPerRound-1||
            state.Gameplay.Actors[p.CharacterId].Revision>long.MaxValue-reserve-OrdinaryPracticeContract.HitsPerRound-1)return "ordinary_practice_revision_reserved";
        return "";
    }
    internal static void StageBegin(OnlineState next,uint id,string requestId,NoviceHuntingAttackRequest command,string movement,long now)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(!RequestValid(requestId)||!Hex(command.Session,64)||!Hex(movement,32)||command.TargetId!=0||command.ExpectedRevision!=p.Revision||command.Version is not (1 or 2)||BeginCode(next,p,now,command.TargetGeneration,command.Version==2)!="")throw new InvalidDataException("ordinary_practice_begin_command");
        if(p.OrdinaryPractice is null)
        {
            var before=Copy(p);var actor=Copy(a);var combat=next.ActiveSkills.TryGetValue(id,out var owner)?Copy(owner):null;
            p.OrdinaryPractice=new(){CharacterId=id,CharacterGeneration=p.CharacterGeneration,CreationSha256=p.PolicySha256,
                PrefixPlayer=before,PrefixActor=actor,PrefixCombat=combat,PrefixPlayerSha256=Hash(before),PrefixActorSha256=Hash(actor),PrefixCombatSha256=Hash(combat)};
        }
        p.OrdinaryPractice.Rounds.Add(new(){Generation=command.TargetGeneration,RequestId=requestId,RequestSha256=CommandHash(command.Session,p.Revision,0,command.TargetGeneration,command.Version),
            SkillTimeline=command.Version==2?new(){Facets=Enumerable.Range(1,10).ToDictionary(x=>x,x=>new StoredPracticeSkillFacet())}:null,
            SessionToken=command.Session,MovementSession=movement,PositionXQ16=p.Position.XQ16,PositionYQ16=p.Position.YQ16,
            ExpectedPlayerRevision=p.Revision,ExpectedActorRevision=a.Revision,StartedUnixMs=now});
    }
    private static void StageSkillRoundBasic(OnlineState next,uint id,string requestId,NoviceHuntingAttackRequest command,string movement,long now)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var r=Last(p)!;
        if(next.ActiveSkills.TryGetValue(id,out var combat)&&combat.PendingCastId.Length!=0)throw new InvalidDataException("active_cast_pending");
        if(command.Version!=2)throw new InvalidDataException("practice_skill_basic_version");
        int beforeBytes=OnlineSnapshotCapacity.Bytes(next),hp=Health(p)[command.TargetId-1];
        if(hp<=0)throw new InvalidDataException("rabbit_dead");
        int after=Math.Max(0,hp-10);long xp=after==0?Math.Min(StarterStoryPolicy.ExperienceCap,checked(p.Experience+100)):p.Experience;
        var facet=r.SkillTimeline!.Facets[command.TargetId];
        r.SkillTimeline.Impacts.Add(new(OrdinaryPracticeSkillPolicy.Reference(p,r,command.TargetId),requestId,
            CommandHash(command.Session,p.Revision,command.TargetId,r.Generation,2),p.Revision,a.Revision,facet.Revision,now,hp,after,p.Experience,xp,null,
            new(command.Session,movement,p.Position.XQ16,p.Position.YQ16,combat!.Revision)));
        facet.Revision++;p.Experience=xp;if(after==0){facet.Fetters.Clear();facet.FetterCount=0;facet.StateFlags=0;facet.FetterDeadlineMs=0;}
        if(Health(p).All(x=>x==0))r.CompletedUnixMs=now;
        if(checked((long)OnlineSnapshotCapacity.Bytes(next)-beforeBytes+2)>HitReserveBytes)
            throw new InvalidDataException("practice_skill_basic_growth_bound");
    }
    internal static void StageHit(OnlineState next,uint id,string requestId,NoviceHuntingAttackRequest command,string movement,long now)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];var round=Last(p)??throw new InvalidDataException("ordinary_practice_absent");
        if(!RequestValid(requestId)||!Hex(command.Session,64)||!Hex(movement,32)||command.ExpectedRevision!=p.Revision||command.TargetGeneration!=round.Generation||command.TargetId is <1 or >10)throw new InvalidDataException("ordinary_practice_hit_command");
        if(round.SkillTimeline is not null){StageSkillRoundBasic(next,id,requestId,command,movement,now);return;}
        if(command.Version!=1)throw new InvalidDataException("practice_basic_version");
        int beforeBytes=OnlineSnapshotCapacity.Bytes(next);
        int before=Health(p)[command.TargetId-1];if(before<=0)throw new InvalidDataException("rabbit_dead");
        int after=before-OrdinaryPracticeContract.Damage;long xp=p.Experience;
        long awarded=after==0?Math.Min(StarterStoryPolicy.ExperienceCap,checked(xp+OrdinaryPracticeContract.TrainingExperience)):xp;
        round.Hits.Add(new(requestId,CommandHash(command.Session,p.Revision,command.TargetId,command.TargetGeneration),command.Session,movement,p.Position.XQ16,p.Position.YQ16,
            round.Generation,command.TargetId,p.Revision,a.Revision,now,before,after,xp,awarded));
        p.Experience=awarded;if(Health(p).All(h=>h==0))round.CompletedUnixMs=now;
        // Execute subsequently increments the two positive revisions, adding at most two decimal characters.
        // Measure this exact detached root as a future-proof guard against outgrowing the per-hit reservation.
        if(checked((long)OnlineSnapshotCapacity.Bytes(next)-beforeBytes+2)>HitReserveBytes)
            throw new InvalidDataException("ordinary_practice_hit_growth_bound");
    }
}
