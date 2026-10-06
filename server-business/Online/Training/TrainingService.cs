using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Training;

internal sealed record StoredTrainingRound(
    [property:JsonRequired]string Profile,
    [property:JsonRequired]int CharacterGeneration,
    [property:JsonRequired]string RoundId,
    [property:JsonRequired]long Revision,
    [property:JsonRequired]int Turn,
    [property:JsonRequired]string Status,
    [property:JsonRequired]int PlayerHp,
    [property:JsonRequired]int MirrorHp,
    [property:JsonRequired]uint AttackState,
    [property:JsonRequired]uint ProbabilityState,
    [property:JsonRequired]TrainingStrikeView[] LastExchange);

// NEW isolated training lifecycle and turn order. No original actor attribute,
// map position, NPC, quest, money, inventory, kill credit or reward is changed.
internal sealed class TrainingService(BusinessStore store,NpcLearningService npc)
{
    internal const string ProfileId="new-training-finite-ordinary-v1";
    internal const int MaximumTurns=64,MaximumRecords=1000,MaximumBytes=1024*1024;
    internal static readonly TrainingProfileView Profile=new(ProfileId,
        "NEW训练回放：以下全是显式测试属性，不是原角色或怪物初值。HP归零只结束训练，不结算击杀、任务、掉落。",
        new("本人测试角色",180,60,101,70,100,16,20,10),
        new("训练镜像",180,50,91,60,100,20,15,5),MaximumTurns,
        "服务器持有种子：已证概率LCG；攻击取样为独立NEW xorshift32输入，并非原libc rand序列。",
        "NEW回合：本人攻击；镜像仍有HP才反击。命中→因素P100→暴击P0都消费概率draw；最多64回合。特效时序只作展示。");
    internal Func<uint>? SeedForTest{get;set;}

    internal TrainingReply Read(uint character,ushort opcode,string requestId,bool accepted=true,string code="")
    {
        var actor=store.State.Gameplay.Actors[character];
        store.State.Training.TryGetValue(character,out var round);
        return new(){CharacterId=character,Generation=actor.Generation,RequestOpcode=opcode,RequestId=requestId,
            Accepted=accepted,Saved=npc.IsSaved,Code=code,Profile=Profile,Round=round is null?null:View(round)};
    }
    internal TrainingReply Start(uint character,TrainingCommandRequest request,ushort opcode,string id)
    {
        var old=Current(character,request);
        if(old is null&&store.State.Training.Count>=MaximumRecords)return Read(character,opcode,id,false,"training_capacity");
        long revision=checked((old?.Revision??0)+1);
        uint attack=Seed();if(attack==0)attack=0x6d2b79f5U;
        var next=new StoredTrainingRound(ProfileId,store.State.Gameplay.Actors[character].Generation,
            Guid.NewGuid().ToString("N"),revision,0,"active",Profile.Player.MaximumHp,Profile.Mirror.MaximumHp,attack,Seed(),[]);
        return Commit(character,old,next,opcode,id);
    }
    internal TrainingReply Strike(uint character,TrainingCommandRequest request,ushort opcode,string id)
    {
        var old=Current(character,request)??throw new InvalidOperationException("training_round_required");
        if(old.Status!="active")return Read(character,opcode,id,false,"training_round_finished");
        long revision=checked(old.Revision+1);int turn=checked(old.Turn+1);
        uint attackSeed=old.AttackState,probabilitySeed=old.ProbabilityState;
        List<TrainingStrikeView> events=[];int player=old.PlayerHp,mirror=old.MirrorHp;
        events.Add(StrikeOne(1,Profile.Player,Profile.Mirror,ref mirror,ref attackSeed,ref probabilitySeed));
        if(mirror>0)events.Add(StrikeOne(2,Profile.Mirror,Profile.Player,ref player,ref attackSeed,ref probabilitySeed));
        string status=mirror==0?"player_won":player==0?"mirror_won":turn>=MaximumTurns?"turn_limit":"active";
        var next=old with{Revision=revision,Turn=turn,Status=status,PlayerHp=player,MirrorHp=mirror,
            AttackState=attackSeed,ProbabilityState=probabilitySeed,LastExchange=events.ToArray()};
        return Commit(character,old,next,opcode,id);
    }
    private StoredTrainingRound? Current(uint character,TrainingCommandRequest request)
    {
        if(request.RoundId is null||request.RoundId.Length is not(0 or 32)||request.Revision<0||
           request.RoundId.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("malformed_training_command");
        store.State.Training.TryGetValue(character,out var old);
        if(old is null){if(request.RoundId.Length!=0||request.Revision!=0)throw new InvalidOperationException("training_round_stale");}
        else if(request.RoundId!=old.RoundId||request.Revision!=old.Revision||old.CharacterGeneration!=store.State.Gameplay.Actors[character].Generation)
            throw new InvalidOperationException("training_round_stale");
        return old;
    }
    private TrainingReply Commit(uint character,StoredTrainingRound? old,StoredTrainingRound next,ushort opcode,string id)
    {
        // Training is a NEW staged transaction. On failed snapshot persistence its
        // proposed HP, seeds and revision are discarded together. This does not
        // roll back already accepted original-script business effects.
        long previousProtectedBytes=OnlineSnapshotCapacity.ProtectedBytes(store.State);
        store.State.Training[character]=next;
        try
        {
            Validate(store.State.Training,store.State);
            if(!OnlineSnapshotCapacity.CanCommitStaged(store.State,previousProtectedBytes))
            {Restore();return Read(character,opcode,id,false,"online_snapshot_budget");}
            if(npc.Checkpoint())return Read(character,opcode,id);
        }
        catch
        {
            Restore();throw;
        }
        Restore();return Read(character,opcode,id,false,"training_save_failed");
        void Restore(){if(old is null)store.State.Training.Remove(character);else store.State.Training[character]=old;}
    }
    private uint Seed()=>SeedForTest?.Invoke()??BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
    private static TrainingRoundView View(StoredTrainingRound r)=>new(r.RoundId,r.Revision,r.Turn,r.Status,r.PlayerHp,r.MirrorHp,r.LastExchange.ToArray());
    private static int NextAttack(ref uint state)
    {
        // Explicit NEW stream, never asserted to reproduce original libc rand.
        unchecked{state^=state<<13;state^=state>>17;state^=state<<5;}
        return (int)(state&0x7fffffffU);
    }
    private static TrainingStrikeView StrikeOne(int who,TrainingFighterProfile attacker,TrainingFighterProfile target,
        ref int hp,ref uint attackSeed,ref uint probabilitySeed)
    {
        int chance=TrainingArithmetic.HitRate(new(attacker.Hit,target.Dodge,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(probabilitySeed,chance);probabilitySeed=hit.NextSeed;
        if(!hit.Passed)return new(who,0,chance,hit.Draw,false,-1,false,0,0,hp,hp);
        int sampled=TrainingArithmetic.SampleAttack(new(attacker.AttackMinimum,attacker.AttackMaximumExclusive,0,NextAttack(ref attackSeed),AttackOverride.None));
        var factor=TrainingArithmetic.DrawProbability(probabilitySeed,100);probabilitySeed=factor.NextSeed;
        if(!factor.Passed)throw new InvalidOperationException("training_factor_invariant");
        var damage=TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewTrainingNoSpecialStateV1,
            sampled,target.FixedDefense,target.PercentDefense,attacker.PenetrationPercent,0,0,
            new(0,0,0,0,0,0),new(0,0),hp,0,0,0),probabilitySeed);
        probabilitySeed=damage.NextSeed;hp=damage.HpAfter;
        return new(who,sampled,chance,hit.Draw,true,damage.CriticalDraw.Draw,damage.CriticalDraw.Passed,
            checked((int)damage.DamageAfterDefense),damage.Damage,damage.HpBefore,damage.HpAfter);
    }
    internal static void Validate(Dictionary<uint,StoredTrainingRound>? rounds,OnlineState state)
    {
        if(rounds is null||rounds.Count>MaximumRecords)throw new InvalidDataException("training_store_schema");
        foreach(var (id,r) in rounds)
        {
            if(r is null||!state.Characters.ContainsKey(id)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||r.Profile!=ProfileId||r.CharacterGeneration!=actor.Generation||
               r.RoundId is not{Length:32}||r.RoundId.Any(c=>!char.IsAsciiHexDigit(c))||r.Revision<1||r.Revision<=r.Turn||r.Turn is <0 or >MaximumTurns||
               r.PlayerHp is <0 or >180||r.MirrorHp is <0 or >180||(r.PlayerHp==0&&r.MirrorHp==0)||r.AttackState==0||r.LastExchange is null||r.LastExchange.Length>2)
                throw new InvalidDataException("training_round_schema");
            string status=r.MirrorHp==0?"player_won":r.PlayerHp==0?"mirror_won":r.Turn==MaximumTurns?"turn_limit":"active";
            if(r.Status!=status||(r.Turn==0&&(r.LastExchange.Length!=0||r.PlayerHp!=180||r.MirrorHp!=180))||
               (r.Turn>0&&(r.LastExchange.Length<1||r.LastExchange[0]?.Attacker!=1)))throw new InvalidDataException("training_round_state");
            for(int i=0;i<r.LastExchange.Length;i++)
            {
                var e=r.LastExchange[i];var a=i==0?Profile.Player:Profile.Mirror;
                if(e is null||e.Attacker!=i+1||e.HitChance!=(i==0?70:60)||e.HitDraw is <0 or >=100||e.Hit!=(e.HitDraw<e.HitChance)||
                   e.HpBefore is <1 or >180||e.HpAfter<0||e.HpAfter>e.HpBefore||e.Damage!=e.HpBefore-e.HpAfter||
                   (!e.Hit&&(e.AttackValue!=0||e.CriticalDraw!=-1||e.Critical||e.AfterDefense!=0||e.Damage!=0))||
                   (e.Hit&&(e.AttackValue<a.AttackMinimum||e.AttackValue>=a.AttackMaximumExclusive||e.CriticalDraw is <0 or >=100||e.Critical||e.Damage<1||e.AfterDefense<1)))
                    throw new InvalidDataException("training_exchange_schema");
                if(r.Turn==1&&e.HpBefore!=180)throw new InvalidDataException("training_first_turn_hp");
                if(e.Hit)
                {
                    var target=i==0?Profile.Mirror:Profile.Player;
                    // The V1 critical chance is exactly zero. Recompute all
                    // recorded fixed-profile stages without trusting display
                    // damage or asserting any original/full-history reachability.
                    var expected=TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewTrainingNoSpecialStateV1,
                        e.AttackValue,target.FixedDefense,target.PercentDefense,a.PenetrationPercent,0,0,
                        new(0,0,0,0,0,0),new(0,0),e.HpBefore,0,0,0),0);
                    if(e.AfterDefense!=expected.DamageAfterDefense||e.Damage!=expected.Damage||e.HpAfter!=expected.HpAfter)
                        throw new InvalidDataException("training_exchange_arithmetic");
                }
            }
            if(r.LastExchange.Length>0&&(r.LastExchange[0].HpAfter!=r.MirrorHp||
                (r.LastExchange.Length==2&&(r.LastExchange[0].HpAfter==0||r.LastExchange[1].HpAfter!=r.PlayerHp))||
                (r.LastExchange.Length==1&&r.MirrorHp!=0)))throw new InvalidDataException("training_exchange_result");
        }
        if(JsonSerializer.SerializeToUtf8Bytes(rounds,BusinessStore.Json).Length>MaximumBytes)throw new InvalidDataException("training_store_budget");
    }
}
