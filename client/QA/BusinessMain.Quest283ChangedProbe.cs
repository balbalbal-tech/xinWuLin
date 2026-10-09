using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void RunQuest283ChangedProbe(Action<bool,string> check,Action setup,Quest283State source,
        BusinessActorState actor,AdventureMovementState movement,AdventureWorldState world)
    {
        var baseline=source with{PositionRevision=10,Phase="accepted",AcceptanceOperationId=new('2',32),AcceptanceReceiptSha256=new('a',64),
            Task=source.Task with{Accepted=true,ObjectiveMet=true,CanAccept=false}};
        var next=baseline with{ActorRevision=11,PlayerRevision=11,PositionRevision=11};
        void Setup()
        {setup();_adventureMovement=movement with{PositionRevision=10};_adventureWorld=world with{Movement=_adventureMovement};_quest283State=baseline;}
        void Receive(Quest283State state)=>Handle(new(Quest283Op.Changed,WireJson.Encode(new Quest283Changed{State=state})));
        void Actor()=>_cachedBusinessState=actor with{Revision=11,Adventure=actor.Adventure! with{Revision=11}};
        void World()
        {_adventureMovement=movement with{PositionRevision=11};_adventureWorld=world with{Sequence=2,Self=world.Self with{Revision=11},Movement=_adventureMovement};}
        foreach(bool worldFirst in new[]{false,true})
        {
            Setup();Receive(next);check(_quest283AwaitedChanged is not null&&_quest283State?.PlayerRevision==10&&_quest283View==""&&_quest283PresentedMenu is null,
                "future_changed_waits_without_authority_or_window_"+worldFirst);
            if(worldFirst)World();else Actor();Quest283MovementObserved();
            check(_quest283AwaitedChanged is not null&&_quest283State?.PlayerRevision==10,"one_authority_envelope_cannot_release_changed_"+worldFirst);
            if(worldFirst)Actor();else World();Quest283MovementObserved();
            check(_quest283AwaitedChanged is null&&_quest283State?.PlayerRevision==11&&_quest283State.AcceptanceReceiptSha256==baseline.AcceptanceReceiptSha256&&
                _quest283View==""&&_pendingQuest283 is null&&_quest283PresentedMenu is null,"exact_business_world_release_fact_once_without_ack_or_ui_"+worldFirst);
        }
        foreach(string reason in new[]{"close","connection","authentication","adventure","ui","selection","generation","session","map","position","sequence","moving","death","world-pass","actor-pass","deadline"})
        {
            Setup();Receive(next);
            switch(reason)
            {
                case"close":CloseQuest283();break;case"connection":_connectionGeneration++;break;case"authentication":_authenticationGeneration++;break;
                case"adventure":_adventureEpoch++;break;case"ui":_quest283Epoch++;break;case"selection":_selected=2;break;
                case"generation":_cachedBusinessState=actor with{Generation=2};break;case"session":_adventureMovement=_adventureMovement! with{Session=new('8',32)};break;
                case"map":_adventureMovement=_adventureMovement! with{GsMap=204,ClientMap=10007};break;
                case"position":_adventureMovement=_adventureMovement! with{Position=movement.Position with{X=movement.Position.X+1}};break;
                case"sequence":_adventureMovement=_adventureMovement! with{LastSequence=1};break;case"moving":_adventureMovement=_adventureMovement! with{Moving=true};break;
                case"death":_adventureWorld=_adventureWorld! with{Self=world.Self with{Hp=0}};break;
                case"world-pass":_adventureWorld=_adventureWorld! with{Self=world.Self with{Revision=12}};break;
                case"actor-pass":_cachedBusinessState=actor with{Revision=12};break;
                case"deadline":_quest283AwaitedChanged=_quest283AwaitedChanged! with{Deadline=Time.GetTicksMsec()};break;
            }
            Quest283MovementObserved();check(_quest283AwaitedChanged is null&&_quest283State?.PlayerRevision==10&&_quest283PresentedMenu is null,
                "deferred_changed_retires_"+reason);
        }
        Setup();Receive(next);ulong deadline=_quest283AwaitedChanged!.Deadline;
        Receive(next with{ActorRevision=12,PlayerRevision=12,PositionRevision=12});
        check(_quest283AwaitedChanged?.Deadline==deadline,"newer_changed_never_renews_first_candidate_deadline");
        Setup();Receive(next with{Experience=500});Actor();World();Quest283MovementObserved();
        check(_quest283State?.Experience==0&&_quest283AwaitedChanged is not null,"same_revision_alone_does_not_prove_changed_experience");
        _quest283AwaitedChanged=_quest283AwaitedChanged! with{Deadline=Time.GetTicksMsec()};Quest283MovementObserved();
        check(_quest283State?.Experience==0&&_quest283AwaitedChanged is null,"unproved_changed_reward_expires_without_local_gain");
        Setup();Receive(next with{PositionRevision=12});check(_quest283AwaitedChanged is null,"producer_position_player_revision_relation_required");
        setup();
    }
}
