using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Isolated controller-boundary fixture, deliberately separate from the
    // rendered fresh-account TCP acceptance. No live progression is asserted.
    internal void RunStarterTrainingControllerAcceptance()
    {
        var cases=new List<string>();
        void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);cases.Add(name);}
        long now=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();int observed=0;
        var before=new StarterTrainingState{CharacterId=4,CharacterGeneration=2,Revision=30,PositionRevision=30,MovementSession=new string('a',32),Session=new string('b',64),SessionExpiresUnixMs=now+120000,
            PolicyId=StarterTrainingEnvelope.Policy,SourceCatalogSha256=StarterTrainingEnvelope.Catalog,Adopted=true,QuestAccepted=true,RequiredKills=3,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=now,
            Targets=Enumerable.Range(1,3).Select(id=>new StarterTrainingTarget(id,1,"新手练功木桩",100,10025,StarterTrainingEnvelope.Anchors[id-1],30,30,false)).ToArray()};
        var after=before with{Revision=31,PositionRevision=31,NextAttackUnixMs=now+700,Targets=before.Targets.Select(t=>t.TargetId==1?t with{Hp=20}:t).ToArray()};
        var reply=new StarterTrainingReply{RequestId="attack-owned",RequestOpcode=StarterTrainingOp.Attack,Enabled=true,Accepted=true,Saved=true,State=after};
        void Inject(StarterTrainingReply r,ushort opcode=StarterTrainingOp.Reply)=>HandleStarterTrainingPacket(new(opcode,WireJson.Encode(r)));
        void Setup()
        {
            _pending.Clear();_starterTrainingNextRefreshMs=0;_starterTrainingNeedsRefresh=false;_selected=4;_authenticated=true;_inAdventure=true;_leaving=false;_starterTrainingEpoch++;
            _cachedBusinessState=new(){CharacterId=4,Generation=2,Revision=30,Name="边界验证",Level=1};
            _adventureMovement=new(){CharacterId=4,CharacterGeneration=2,PositionRevision=30,Session=before.MovementSession,Saved=true,Position=new(64,0,78.8f)};
            _ui.ShowAdventureWorld(_cachedBusinessState);_starterTrainingState=before;
            _starterTrainingCapability=new(_connectionGeneration,_authenticationGeneration,4,2);
            _pendingStarterTraining=new("attack-owned",StarterTrainingOp.Attack,_starterTrainingEpoch,4,2,before.MovementSession,30,30,1,1,before.Session);
            _pending.Add("attack-owned",new(StarterTrainingOp.Attack,_connectionGeneration,_authenticationGeneration,4));
        }
        StarterTrainingObservedForQa=_=>observed++;
        Setup();Inject(reply);
        Check(_pendingStarterTraining is null && !_pending.ContainsKey("attack-owned") && _starterTrainingState?.Targets[0].Hp==20,"own_successful_reply_before_world_advances_hp_and_retires_pending");
        Check(_adventureMovement!.PositionRevision==30 && _starterTrainingState?.PositionRevision==31,"reply_does_not_fabricate_a_movement_snapshot");
        int count=observed;Inject(reply);Check(observed==count,"duplicate_reply_cannot_replay_or_reacquire");
        var next=after with{Revision=32,PositionRevision=32,Targets=after.Targets.Select(t=>t.TargetId==1?t with{Hp=10}:t).ToArray()};
        foreach(var bad in new[]{reply with{RequestId="foreign"},reply with{RequestOpcode=StarterTrainingOp.StateRequest},reply with{State=after with{CharacterId=9}},
            reply with{State=after with{CharacterGeneration=3}},reply with{State=after with{MovementSession=new string('d',32)}},reply with{State=next},reply with{State=before}})
        {Setup();count=observed;Inject(bad);Check(observed==count && _pendingStarterTraining is not null && ReferenceEquals(_starterTrainingState,before),"reject_foreign_or_nonexact_attack_reply_"+cases.Count);}
        Setup();_connectionGeneration++;Inject(reply);Check(_pendingStarterTraining is not null && ReferenceEquals(_starterTrainingState,before),"retired_connection_reply_cannot_mutate");
        Setup();_authenticationGeneration++;Inject(reply);Check(_pendingStarterTraining is not null && ReferenceEquals(_starterTrainingState,before),"retired_authentication_reply_cannot_mutate");
        Setup();_adventureMovement=_adventureMovement! with{Moving=true};Inject(reply);Check(_pendingStarterTraining is not null && ReferenceEquals(_starterTrainingState,before),"moving_actor_cannot_consume_old_attack_reply");
        Setup();_adventureMovement=_adventureMovement! with{PositionRevision=31,Position=new(65,0,78.8f)};Inject(reply);Check(_pendingStarterTraining is not null && ReferenceEquals(_starterTrainingState,before),"new_position_retires_old_attack_ownership");
        Setup();RetireStarterTraining();count=observed;Inject(reply);Inject(reply with{RequestId="",RequestOpcode=StarterTrainingOp.Changed},StarterTrainingOp.Changed);
        Check(observed==count && _starterTrainingState is null && _pendingStarterTraining is null,"retired_scene_reply_and_changed_cannot_reacquire");
        Setup();_pending.Remove("attack-owned");_pendingStarterTraining=null;count=observed;
        Inject(reply with{RequestId="",RequestOpcode=StarterTrainingOp.Changed,State=before with{Targets=after.Targets}},StarterTrainingOp.Changed);
        Check(observed==count && ReferenceEquals(_starterTrainingState,before),"same_revision_changed_cannot_alter_hp");
        Setup();Inject(reply);_adventureMovement=_adventureMovement! with{PositionRevision=31};StarterTrainingMovementObserved();
        Check(_starterTrainingState?.Revision==31 && _starterTrainingState.Session==after.Session,"subsequent_world_revision_preserves_successful_reply_authority");
        Setup();_pending.Remove("attack-owned");_pendingStarterTraining=null;
        _starterStoryReply=new(){RequestOpcode=StarterStoryOp.Changed,Enabled=true,Saved=true};
        _adventureMovement=_adventureMovement! with{PositionRevision=40};StarterTrainingMovementObserved();
        Check(_starterTrainingNeedsRefresh && CanSendStarterTraining(StarterTrainingOp.StateRequest),"movement_story_null_does_not_remove_owned_training_refresh_capability");
        Check(_starterTrainingState?.Session=="" && !CanSendStarterTraining(StarterTrainingOp.Attack),"retained_capability_never_retains_old_attack_token_or_authority");
        var refreshed=before with{Revision=40,PositionRevision=40,Session=new string('c',64)};
        _pendingStarterTraining=new("refresh-owned",StarterTrainingOp.StateRequest,_starterTrainingEpoch,4,2,before.MovementSession,40,30,0,0,"");
        _pending.Add("refresh-owned",new(StarterTrainingOp.StateRequest,_connectionGeneration,_authenticationGeneration,4));
        count=observed;Inject(reply);
        Check(observed==count && _pendingStarterTraining?.Id=="refresh-owned","old_attack_reply_cannot_consume_new_refresh");
        Inject(reply with{RequestId="refresh-owned",RequestOpcode=StarterTrainingOp.StateRequest,State=refreshed});
        Check(_pendingStarterTraining is null && _starterTrainingState?.Session==refreshed.Session && _starterTrainingState.PositionRevision==40,"only_fresh_owned_reply_restores_post_movement_context");
        Setup();_starterTrainingState=null;_pending.Clear();_pendingStarterTraining=null;_starterTrainingNeedsRefresh=false;
        _starterStoryReply=new(){RequestOpcode=StarterStoryOp.Changed,Enabled=true,Saved=true};
        _adventureMovement=_adventureMovement! with{Moving=true};StarterTrainingMovementObserved();
        _adventureMovement=_adventureMovement with{Moving=false,PositionRevision=40};StarterTrainingMovementObserved();
        Check(_starterTrainingNeedsRefresh && CanSendStarterTraining(StarterTrainingOp.StateRequest),"first_training_reply_cancelled_by_movement_can_still_refresh");
        _authenticationGeneration++;Check(!CanSendStarterTraining(StarterTrainingOp.StateRequest),"capability_cannot_cross_authentication_generation");
        Setup();_pending.Clear();_pendingStarterTraining=null;_connectionGeneration++;Check(!CanSendStarterTraining(StarterTrainingOp.StateRequest),"capability_cannot_cross_connection_generation");
        foreach(bool firstSnapshot in new[]{true,false})
        {
            Setup();_pending.Clear();_pendingStarterTraining=null;
            if(firstSnapshot)_starterTrainingState=null;
            string id=firstSnapshot?"first-state-save-barrier":"held-state-save-barrier";
            _pendingStarterTraining=new(id,StarterTrainingOp.StateRequest,_starterTrainingEpoch,4,2,before.MovementSession,30,30,0,0,"");
            _pending.Add(id,new(StarterTrainingOp.StateRequest,_connectionGeneration,_authenticationGeneration,4));
            var denied=new StarterTrainingReply{RequestId=id,RequestOpcode=StarterTrainingOp.StateRequest,Enabled=true,Accepted=false,Saved=false,Code="starter_existing_save_pending"};
            ulong nowTicks=Time.GetTicksMsec();Inject(denied);
            Check(_pendingStarterTraining is null && !_pending.ContainsKey(id) && _starterTrainingNeedsRefresh && HasStarterTrainingCapability,"save_barrier_rearms_owned_read_refresh_"+firstSnapshot);
            Check(_starterTrainingNextRefreshMs>=nowTicks+1000 && (_starterTrainingState is null || _starterTrainingState.Session==""),"save_barrier_revokes_attack_token_and_delays_state_retry_"+firstSnapshot);
            RequestStarterTrainingState();Check(_pendingStarterTraining is null,"save_barrier_retry_is_throttled_before_send_"+firstSnapshot);
            count=observed;Inject(denied);Check(observed==count,"duplicate_denied_reply_cannot_rearm_or_consume_new_owner_"+firstSnapshot);
            _pendingStarterTraining=new("recovered-state",StarterTrainingOp.StateRequest,_starterTrainingEpoch,4,2,before.MovementSession,30,30,0,0,"");
            _pending.Add("recovered-state",new(StarterTrainingOp.StateRequest,_connectionGeneration,_authenticationGeneration,4));
            var recovered=before with{Session=new string('e',64)};
            Inject(new StarterTrainingReply{RequestId="recovered-state",RequestOpcode=StarterTrainingOp.StateRequest,Enabled=true,Accepted=true,Saved=true,State=recovered});
            Check(_pendingStarterTraining is null && _starterTrainingState?.Session==recovered.Session && _starterTrainingNextRefreshMs==0,"fresh_owned_snapshot_restores_after_save_recovery_"+firstSnapshot);
            RetireStarterTraining();Check(!_starterTrainingNeedsRefresh && _starterTrainingCapability is null && _starterTrainingNextRefreshMs==0,"retired_identity_cancels_save_barrier_retry_"+firstSnapshot);
        }
        StarterTrainingObservedForQa=null;RetireConnection();
        string report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Isolated production controller boundary fixtures; not gameplay or TCP acceptance"},new JsonSerializerOptions{WriteIndented=true});
        string path=OS.GetEnvironment("STARTER_TRAINING_CONTROLLER_REPORT");if(path.Length>0)File.WriteAllText(path,report+"\n");GD.Print(report);
    }
}
