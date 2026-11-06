using System.Collections.Immutable;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatArena;

/// <summary>
/// NEW, two-character, in-memory test owner. One lock and one immutable-state replacement bind
/// HP, revisions, probability seed, cooldown and receipt. No authentication, files or durability.
/// Factory snapshots initialize once; attacks never recreate a fresh character or restore full HP.
/// </summary>
public sealed class TestArena
{
    public const string PolicyId = "NEW-in-memory-unarmed-test-arena-v1";
    public const int CooldownMilliseconds = 750, MaximumReceiptLimit = 1024;
    private readonly object gate = new();
    private readonly Guid scenario;
    private readonly int receiptLimit;
    private readonly DamageInput firstToSecond, secondToFirst;
    private sealed record State(ActorSnapshot First, ActorSnapshot Second, uint Seed, long Revision,
        long LastTime, ImmutableDictionary<Guid, AttackReceipt> Receipts);
    private State state;

    private TestArena(FreshTestCharacter first, FreshTestCharacter second, uint seed, int limit,
        DamageInput forward, DamageInput reverse)
    {
        scenario=first.ScenarioId; receiptLimit=limit; firstToSecond=forward; secondToFirst=reverse;
        state=new(new(first.CharacterId,first.Level,first.CurrentHp,first.CurrentHp,0,0),
            new(second.CharacterId,second.Level,second.CurrentHp,second.CurrentHp,0,0),seed,0,-1,
            ImmutableDictionary<Guid,AttackReceipt>.Empty);
    }

    public static ArenaCreation CreateNewTestArena(Guid scenarioId, Guid firstId, int firstLevel,
        Guid secondId, int secondLevel, uint probabilitySeed, int receiptLimit=MaximumReceiptLimit)
    {
        if(firstId==secondId)return new(false,"distinct_characters_required",null);
        if(receiptLimit is <1 or >MaximumReceiptLimit)return new(false,"receipt_limit_outside_NEW_domain",null);
        var a=NewTestProfile.CreateFreshTestCharacter(scenarioId,firstId,firstLevel);
        var b=NewTestProfile.CreateFreshTestCharacter(scenarioId,secondId,secondLevel);
        if(!a.Accepted||!b.Accepted)return new(false,"fresh_test_creation_rejected",null);
        // Pure bootstrap proposals provide immutable rule templates. Their arithmetic/seed tails are
        // discarded; they do not advance the owner stream. No factory is called during later attacks.
        var forward=NewTestProfile.ProposeAttack(a.Character,b.Character,0,0,0);
        var reverse=NewTestProfile.ProposeAttack(b.Character,a.Character,0,0,0);
        if(!forward.Accepted||forward.Proposal is null||!reverse.Accepted||reverse.Proposal is null)
            return new(false,"template_creation_rejected",null);
        return new(true,"created_in_memory_only",new(a.Character!,b.Character!,probabilitySeed,receiptLimit,forward.Proposal.Inputs,reverse.Proposal.Inputs));
    }

    public ArenaSnapshot ReadSnapshot()
    {
        lock(gate)return new(PolicyId,NewTestProfile.PolicyId,NewTestProfile.StorageNamespace,scenario,
            state.Revision,state.Seed,state.LastTime,state.Receipts.Count,receiptLimit,[state.First,state.Second]);
    }

    public AttackResult Attack(AttackCommand? command)
    {
        AttackResult Reject(string code)=>new(false,code,false,null);
        lock(gate)
        {
            if(command is null)return Reject("command_required");
            if(command.CommandId==Guid.Empty)return Reject("command_id_required");
            if(command.ScenarioId!=scenario)return Reject("scenario_mismatch");
            if(command.AttackerId==command.TargetId)return Reject("self_target_rejected");
            State before=state;
            bool forward=command.AttackerId==before.First.CharacterId&&command.TargetId==before.Second.CharacterId;
            bool reverse=command.AttackerId==before.Second.CharacterId&&command.TargetId==before.First.CharacterId;
            if(!forward&&!reverse)return Reject("participants_not_in_arena");
            if(before.Receipts.TryGetValue(command.CommandId,out var prior))
                return prior.Command==command ? new(true,"idempotent_replay",true,prior) : Reject("command_id_conflict");
            ActorSnapshot attacker=forward?before.First:before.Second, target=forward?before.Second:before.First;
            if(command.ExpectedArenaRevision!=before.Revision)return Reject("arena_revision_mismatch");
            if(command.ExpectedAttackerRevision!=attacker.Revision)return Reject("attacker_revision_mismatch");
            if(command.ExpectedTargetRevision!=target.Revision)return Reject("target_revision_mismatch");
            if(command.LogicalTimeMilliseconds<0||command.LogicalTimeMilliseconds>long.MaxValue-CooldownMilliseconds)
                return Reject("logical_time_outside_NEW_domain");
            if(command.LogicalTimeMilliseconds<before.LastTime)return Reject("logical_time_regression");
            if(attacker.CurrentHp==0)return Reject("attacker_dead");
            if(target.CurrentHp==0)return Reject("target_dead");
            if(command.LogicalTimeMilliseconds<attacker.ReadyAtMilliseconds)return Reject("cooldown_pending");
            if(before.Receipts.Count>=receiptLimit)return Reject("receipt_capacity_reached");

            DamageInput input=BindCurrent(forward?firstToSecond:secondToFirst,scenario,before.Revision,attacker,target);
            DamageResolution result=PhysicalDamageResolver.Resolve(input,new(before.Seed,null));
            if(!result.Accepted)return Reject("arithmetic_rejected:"+result.Code);
            if(result.HpBefore!=target.CurrentHp||result.HpAfter is not int hpAfter||hpAfter<0||hpAfter>target.CurrentHp)
                return Reject("arithmetic_hp_contract_mismatch");
            long nextArena=checked(before.Revision+1);
            var nextAttacker=attacker with{Revision=checked(attacker.Revision+1),
                ReadyAtMilliseconds=command.LogicalTimeMilliseconds+CooldownMilliseconds};
            var nextTarget=result.Damage>0?target with{CurrentHp=hpAfter,Revision=checked(target.Revision+1)}:target;
            var receipt=new AttackReceipt(command,PolicyId,NewTestProfile.PolicyId,before.Revision,nextArena,
                nextAttacker.Revision,nextTarget.Revision,target.CurrentHp>0&&hpAfter==0,result);
            var next=new State(forward?nextAttacker:nextTarget,forward?nextTarget:nextAttacker,result.SeedAfter,
                nextArena,command.LogicalTimeMilliseconds,before.Receipts.Add(command.CommandId,receipt));
            state=next; // The only owner-state write, after all staged values and receipt are constructed.
            return new(true,"committed_in_memory_only",false,receipt);
        }
    }

    private static DamageInput BindCurrent(DamageInput x,Guid scenario,long arenaRevision,ActorSnapshot attacker,ActorSnapshot target)
    {
        string suffix=$";arena={arenaRevision};a={attacker.Revision};t={target.Revision}";
        KnownNumber B(KnownNumber n)=>n with{Evidence=n.Evidence+suffix};
        var a=x.Attack;var h=x.Hit;var d=x.Defense;var c=x.Critical;var f=x.Destiny;var call=x.Caller;
        return new(x.Domain,new(B(a.Minimum),B(a.Maximum)),
            new(B(h.Hit),B(h.Dodge),B(h.Bonus),B(h.Reduction),B(h.CoefficientA),B(h.CoefficientB),B(h.MinimumRate),B(h.MaximumRate)),
            new(B(d.Fixed),B(d.Percent),B(d.PenetrationPercent)),new(B(x.Series.Attacker),B(x.Series.Target)),
            new(B(c.ChanceAddA),B(c.ChanceAddB),B(c.ChanceReduction),B(c.DamageAddA),B(c.DamageAddB),B(c.DamageReduction)),
            new(B(f.AttackerBonus),B(f.TargetReduction)),new(B(call.GroupPercent),B(call.CallerPercent),B(call.CallerFlat)),
            new(target.CurrentHp,InputOrigin.NewTemporary,
                $"{PolicyId}:{scenario:N}/{target.CharacterId:N}@{target.Revision}:currentHp;arena={arenaRevision}"));
    }
}
