using Godot;
using Jianxia2.Shared;
using System.Net.Sockets;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Green-only integration with the published life fence. Authority below is
    // synthetic, but every Ordinary/Active/World envelope enters through the
    // actual TCP reader and Handle; no death predicate is mocked or assigned.
    private async Task RunNpcInteractionAudioLifeIngress(TcpClient peer,Action<bool,string> Check)
    {
        var movement=_adventureMovement!; var player=_cachedBusinessState!.Adventure!;
        var yesou=new AdventureVisibleNpc("yesou","野叟","npc_10045",new(74.41600036621094f,0,79.4822998046875f),270,true,true);
        var guide=new AdventureVisibleNpc(FactionTravelAssets.GuideKey,"门派接引人","npc_10041",new(77.800003f,0,53.099998f),180,true,true);
        long sequence=_adventureWorld!.Sequence;
        async Task Ingress(ushort opcode,Versioned state)
        {
            await FrameCodec.WriteJsonAsync(peer.GetStream(),opcode,(object)state);
            var end=DateTime.UtcNow.AddSeconds(5);
            while(_connection.Incoming.IsEmpty)
            { if(DateTime.UtcNow>end)throw new TimeoutException("life_facing_tcp_ingress"); await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
            while(_connection.Incoming.TryDequeue(out var packet))Handle(packet);
        }
        AdventureWorldState World(long revision)=>new(){CharacterId=7,CharacterGeneration=1,Sequence=++sequence,Saved=true,
            GsMap=100,ClientMap=10025,MapName="泉州",PolicyId=movement.PolicyId,PolicyVersion=1,NavigationSha256=movement.NavigationSha256,
            Self=player with{Revision=revision},Movement=movement,Npcs=[yesou,guide]};
        ActiveSkillState Skill(long revision)=>new(){CharacterId=7,Generation=1,Revision=1,PlayerRevision=revision,Enabled=true,Saved=true,
            CompatibilityPolicy=OrdinaryCombatContract.Policy,Provenance="isolated NPC facing / combat-life wire fixture",Hp=100,MaxHp=100,Gas=10,MaxGas=10,
            SkillId=35,SkillLevel=1,NextCastSequence=1,MovementSession=movement.Session,PositionRevision=movement.PositionRevision,CasterPosition=movement.Position,
            LearnedSkills=[new(35,1,1),new(36,1,1)],Target=new(3500000001,1,1,10001,120,120,"alive",new(126.1f,0,52.4006f),0,0,0)};
        OrdinaryCombatState Owned(ActiveSkillState skill)=>new(){CharacterId=7,Generation=1,ActorRevision=9,PlayerRevision=skill.PlayerRevision,
            Enabled=true,Saved=true,PolicyId=OrdinaryCombatContract.Policy,CombatNamespace=OrdinaryCombatContract.Namespace,
            MovementSession=movement.Session,PositionRevision=movement.PositionRevision,Learned=[new(35,1,1),new(36,1,1)],Combat=skill};
        async Task DispatchGuide()
        {
            CloseFactionTravel();
            SendFactionTravel(FactionTravelOp.Open,new FactionTravelOpenRequest{NpcKey=guide.Key,Generation=1,ExpectedPlayerRevision=_adventureWorld!.Self.Revision,MovementSession=movement.Session});
            using var stop=new CancellationTokenSource(5000);
            Packet? sent;
            do { sent=await FrameCodec.ReadAsync(peer.GetStream(),stop.Token);if(sent is null)throw new Exception("life_facing_tcp_closed"); } while(sent.Opcode!=FactionTravelOp.Open);
            Check(sent.Json<FactionTravelOpenRequest>().NpcKey==guide.Key,"life_facing_real_open_dispatched");
        }
        try
        {
            CloseStarterStory(false);CloseActiveSkills();RetireOrdinaryCombat();_pending.Clear();_pendingTravel=null;
            _ordinaryCombatNextRead=ulong.MaxValue;
            await Ingress(AdventureOp.World,World(player.Revision));
            Check(_adventureWorld?.Npcs.Contains(yesou)==true&&_adventure.ReadyFor(movement,_authenticationGeneration,"initial"),"life_facing_valid_source_npc_world_ingress");
            var actor=_adventure.Player!; actor.SetProcess(false);
            var skill=Skill(player.Revision); var owned=Owned(skill);
            Check(OrdinaryCombatEnvelope.Valid(owned),"life_facing_ordinary_wire_fixture_valid");
            string id=Guid.NewGuid().ToString("N");_pending[id]=new(OrdinaryCombatOp.StateRequest,_connectionGeneration,_authenticationGeneration,_selected);TrackOrdinaryCombatRequest(id,OrdinaryCombatOp.StateRequest);
            await Ingress(OrdinaryCombatOp.State,owned with{RequestId=id});
            Check(_ordinaryCombatFresh&&_pendingActiveSkill is not null,"life_facing_ordinary_ingress_created_real_active_read");
            await Ingress(ActiveSkillOp.State,skill with{RequestId=_pendingActiveSkill!.Id});
            Check(_activeSkillState?.Hp==100&&!OrdinaryCombatDeathBlocked,"life_facing_active_alive_ingress");
            FaceDispatchedNpc(yesou.Key);float held=actor.NpcHeadingForQa;
            Check(actor.NpcFacingHeldForQa,"life_facing_interaction_held_before_death");
            actor.ConfigurePredictedMotion((_,_)=>new(actor.Position+Vector3.Forward*.001f,Vector3.Forward,true));
            await Ingress(ActiveSkillOp.Changed,skill with{RequestId="",Revision=2,Hp=0});
            Check(OrdinaryCombatDeathBlocked&&!actor.Dead&&_adventureWorld?.Self.Hp==100,"life_facing_active_hp0_fence_precedes_world_death");
            actor._Process(.01);Check(actor.NpcFacingHeldForQa&&actor.NpcHeadingForQa==held,"life_facing_known_death_keeps_applied_heading_during_old_arrival");
            await Ingress(AdventureOp.World,World(player.Revision));
            Check(OrdinaryCombatDeathBlocked&&_adventureWorld?.Self.Hp==100,"life_facing_old_alive_world_cannot_clear_fence");
            int plays=_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0;
            await DispatchGuide();actor._Process(.01);
            Check((_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays,"active_hp0_old_world_open_silent");
            Check(actor.NpcFacingHeldForQa&&actor.NpcHeadingForQa==held,"life_facing_dead_open_does_not_turn_or_release_old_arrival_heading");
            await Ingress(AdventureOp.World,World(player.Revision+1));
            Check(!OrdinaryCombatDeathBlocked,"life_facing_new_alive_world_releases_fence");
            await DispatchGuide();
            Check((_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays+1,"newer_alive_world_restores_new_click_sound");
            Check(actor.NpcHeadingForQa!=held&&actor.NpcFacingHeldForQa,"life_facing_new_alive_world_allows_new_open_facing");
            // The other real ingress route embeds death in Ordinary.State.
            CloseFactionTravel();CloseActiveSkills();RetireOrdinaryCombat();_ordinaryCombatNextRead=ulong.MaxValue;
            held=actor.NpcHeadingForQa;skill=Skill(player.Revision+1) with{Hp=0};owned=Owned(skill);
            id=Guid.NewGuid().ToString("N");_pending[id]=new(OrdinaryCombatOp.StateRequest,_connectionGeneration,_authenticationGeneration,_selected);TrackOrdinaryCombatRequest(id,OrdinaryCombatOp.StateRequest);
            await Ingress(OrdinaryCombatOp.State,owned with{RequestId=id});
            Check(OrdinaryCombatDeathBlocked&&!_activeSkillOpen,"life_facing_embedded_ordinary_hp0_fence");
            plays=_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0;
            actor._Process(.01);FaceDispatchedNpc(yesou.Key);
            Check((_adventure.NpcAudioForQa?.NpcInteractionPlayCount??0)==plays,"ordinary_hp0_open_silent");
            Check(actor.NpcHeadingForQa==held&&actor.NpcFacingHeldForQa,"life_facing_ordinary_death_preserves_heading_and_blocks_new_turn");
            actor.ClearPredictedMotion();
        }
        finally {CloseFactionTravel();CloseActiveSkills();RetireOrdinaryCombat();}
    }
}
