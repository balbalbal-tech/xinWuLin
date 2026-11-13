using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW controlled inputs. Not output recorded from a server. Calls below are
// mandatory real boundary checks in the future fixture; nothing here has run.
internal static class StopCastInput
{
    internal static ActiveSkillState Baseline() => new()
    {
        CharacterId=7,Generation=1,Revision=1,PlayerRevision=1,Enabled=true,Saved=true,
        CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="controlled Stop/cast processing-order input",
        Hp=100,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,
        MovementSession=new('a',32),PositionRevision=1,CasterPosition=new(125.556f,0,52.4006f),
        LearnedSkills=[new(35,1,1),new(36,1,1)],
        Target=new(3500000001,1,1,10001,120,120,"alive",new(126.1f,0,52.4006f),0,0,0)
    };
    internal static ActiveSkillEvent Cast() => new(1,"35-7-1-1","Cast",35,35,1,11069,
        7,1,3500000001,1,2,"casting",100,0,120,120,10,9,0,0,0,OrdinaryCombatContract.Policy);
    internal static ActiveSkillState Accepted() => Baseline() with
    {
        Revision=2,PlayerRevision=2,PositionRevision=2,Gas=9,NextCastSequence=2,
        ServerTimeMs=100,CooldownUntilMs=1000,PendingCastId="35-7-1-1",
        PendingImpactAtMs=500,LastEventId=1,Events=[Cast()]
    };
    internal static ActiveSkillReply Reply(string requestId) => new()
    {
        RequestId=requestId,RequestOpcode=ActiveSkillOp.Cast,Accepted=true,Saved=true,
        State=Accepted(),Events=[Cast()]
    };
    internal static OrdinaryCombatState Owner(ActiveSkillState skill) => new()
    {
        CharacterId=skill.CharacterId,Generation=skill.Generation,ActorRevision=2,
        PlayerRevision=skill.PlayerRevision,Enabled=true,Saved=true,
        PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,
        MovementSession=skill.MovementSession,PositionRevision=skill.PositionRevision,
        Learned=[new(35,1,1),new(36,1,1)],Combat=skill
    };
    internal static AdventurePlayerSummary Player() => new()
    {
        CharacterId=7,CharacterGeneration=1,Revision=1,AppearanceId=1011,Gender="male",Hp=100,MaxHp=100,
        PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new('b',64)
    };
    internal static AdventureMovementState Movement(long revision,long sequence=0) => new()
    {
        CharacterId=7,CharacterGeneration=1,PositionRevision=revision,Session=new('a',32),
        LastSequence=sequence,PolicyId=AdventureEnvelope.MovementPolicy,PolicyVersion=1,
        NavigationSha256=AdventureEnvelope.NavigationHash,GsMap=100,ClientMap=10025,
        XQ16=1607L*65536,YQ16=2970L*65536,Position=Baseline().CasterPosition,
        Destination=Baseline().CasterPosition,Saved=true,Speed=4
    };
    internal static AdventureMovementReply StopReply(string requestId,long revision,long sequence) => new()
    {
        RequestId=requestId,RequestOpcode=AdventureMovementOp.Stop,Accepted=true,State=Movement(revision,sequence)
    };
    internal static Packet Packet<T>(ushort opcode,T value) => new(opcode,WireJson.Encode(value));

    // These are executable C# oracles for the later permitted fixture, NOT
    // assertions evaluated by the Python source checker.
    internal static void RequireValidInputs()
    {
        static void Require(bool ok,string reason)
        { if(!ok)throw new InvalidOperationException("fixture_input_"+reason); }
        var before=Baseline();var next=Accepted();var evt=Cast();
        Require(ActiveSkillEnvelope.Valid(before),"baseline");
        Require(ActiveSkillEnvelope.Valid(evt),"cast_event");
        Require(ActiveSkillEnvelope.Valid(next),"accepted_state");
        Require(ActiveSkillEnvelope.Follows(next,before,7,1),"accepted_follows");
        Require(OrdinaryCombatEnvelope.Valid(Owner(before)),"baseline_owner");
        Require(OrdinaryCombatEnvelope.Valid(Owner(next)),"accepted_owner");
        Require(AdventureEnvelope.PlayerValid(Player()),"player");
        Require(ActiveSkillEnvelope.TryRead(Packet(ActiveSkillOp.Reply,Reply("cast-1")),out var decoded,out var reply)
            &&decoded is not null&&reply is {Accepted:true,WasReplay:false}
            &&reply.Events.Count==1&&reply.Events[0]==evt,"accepted_reply_wire");
        foreach(long revision in new long[]{1,2,3})
        {
            var state=Movement(revision,revision);
            Require(AdventureEnvelope.StateValid(state),"movement_"+revision);
            Require(AdventureEnvelope.TryMovement(Packet(AdventureMovementOp.Reply,StopReply("stop-1",revision,revision)),out var movement)
                &&movement.State==state,"movement_wire_"+revision);
        }
        var fresh=next with{PlayerRevision=3,PositionRevision=3};
        Require(OrdinaryCombatEnvelope.Valid(Owner(fresh)),"reopened_current_owner");
        Require(!ActiveSkillEnvelope.Valid(next with{PendingImpactAtMs=100}),"invalid_impact_rejected");
        Require(!ActiveSkillEnvelope.Valid(next with{NextCastSequence=1}),"invalid_sequence_rejected");
        Require(!AdventureEnvelope.StateValid(Movement(2) with{Position=new(0,0,0)}),"invalid_projection_rejected");
    }
}
