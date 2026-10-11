using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using Jianxia2.Shared;

internal sealed class BridgeClock:TimeProvider
{
    private long timestamp;private readonly DateTimeOffset start=new(2026,10,11,12,0,0,TimeSpan.Zero);
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>timestamp;
    public override DateTimeOffset GetUtcNow()=>start+TimeSpan.FromTicks(timestamp);
    internal void Advance(TimeSpan value)=>timestamp=checked(timestamp+value.Ticks);
}
internal static class BridgeCases
{
    internal static void Run(string root,string maps,string report,string historicalV2,Action<bool,string> check)
    {
        Reject(()=>CharacterKey(0),"fixture_publish_zero_character_id_rejected",check);
        Reject(()=>CharacterKey(-1),"fixture_publish_negative_character_id_rejected",check);
        Reject(()=>CharacterKey((long)uint.MaxValue+1),"fixture_publish_over_uint_character_id_rejected",check);
        BoundaryCases.RunLazyClock(root,maps,report,check);
        var clock=new BridgeClock();using var f=HostFixture.CreateFresh(root,maps,Path.Combine(report,"bridge-world"),clock);
        var town=f.CreateOwner();_=f.PrepareLevel60Flute(town,false);
        CodecCases.Run(f,check);
        LegacyCursorCases.Run(f,historicalV2,report,check);
        var other=f.CreateOwner();_=f.PrepareLevel60Flute(other,true);
        CodecCases.RunFieldReserve(f,other,check);
        var second=f.CreateOwner();_=f.PrepareLevel60Flute(second,false);
        SelectActual(f,town,check);
        SelectActual(f,second,(okay,label)=>check(okay,"second_"+label));
        BoundaryCases.RunLazyInPlace(f,town,check);
        TestAllOwnerReserves(f,town,second,other,check);
        var source=StoredCapacity1228HostModel.ReadSource(f.Store.State.Capacity1228World!.Owners[town.Id].Source.Prefix).Ledger;
        check(source.Records.Count==1&&source.Records[0].Kind==Passive1228HostSourceKind.NpcSelection&&
            source.InitialInventory.Items.Count==f.Store.State.AdventurePlayers[town.Id].Inventory.Items.Count,"actual_selection_source_inventory");
        var original=f.ColdBridge.Validate(f.Store.State)[town.Id];
        check(original.Open.Selected&&!original.Open.Retired&&original.Closed is null,"actual_original_ledger_selected_prefix");
        TestColdCopies(f,town,report,check);
        var field=StageMapCommand(f,town,"travel-out",105,check);
        check(field.Current.Context.Map==105&&field.Open.Sequence==2,"original_travel_out_source_in_hp_order");
        ActualMoveAndClose(f,town,clock,check);
        TestUnknownReplaceCopy(f,report,check);
        UniqueOriginalReturn(f,town,check);
        LatestSession(f,town,check);
        BoundaryCases.RunClock(root,maps,report,check);
    }
    private static uint CharacterKey(long id)
    {
        if(id<=0)throw new InvalidDataException("fixture_actor_identity_domain");
        return checked((uint)id);
    }
    private static string Nonce()=>Guid.NewGuid().ToString("N");
    private static void Reject(Action action,string label,Action<bool,string> check)
    {
        bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or JsonException or OverflowException or ArgumentException){rejected=true;}
        check(rejected,label);
    }
    private static void SelectActual(HostFixture f,HostFixtureOwner who,Action<bool,string> check)
    {
        _=f.Open(who);var c=f.Canonical(who);var old=f.Store.State;var next=HostFixture.Clone(old);
        var selection=new PassiveSelection(Nonce(),1228,1,0,c.Context.ActorRevision,c.Context.PlayerRevision,c.Context.CombatReceiptCount);
        var savedBytes=File.ReadAllBytes(f.SaveFile);string heldSha=PreparedWholeTransition.Fingerprint(old);
        var stale=HostFixture.Clone(old);
        Reject(()=>Capacity1228HostSourceCapture.SelectionCandidate(f.Store,stale,who.Caller,who.TestIdentityStandIn,f.Movement,f.Maps,f.OriginalNpc,
            selection with{ExpectedActorRevision=selection.ExpectedActorRevision+1}),"selection_stale_actor_cas_rejected",check);
        Reject(()=>Capacity1228HostSourceCapture.SelectionCandidate(f.Store,stale,who.Caller,who.TestIdentityStandIn,f.Movement,f.Maps,f.OriginalNpc,
            selection with{ExpectedPlayerRevision=selection.ExpectedPlayerRevision+1}),"selection_stale_player_cas_rejected",check);
        check(PreparedWholeTransition.Fingerprint(stale)==heldSha&&PreparedWholeTransition.Fingerprint(f.Store.State)==heldSha&&
            File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(savedBytes),"selection_rejected_cas_does_not_mutate_or_write");
        var captured=Capacity1228HostSourceCapture.SelectionCandidate(f.Store,next,who.Caller,who.TestIdentityStandIn,f.Movement,f.Maps,f.OriginalNpc,selection);
        var actual=StoredCapacity1228HostModel.ReadSource(captured.Source.Prefix).Ledger;
        var expected=SelectedPassive1228.Select(SelectedPassive1228.Begin(c.Context,old.Capacity1228World!.AcceptedFrame),c.Context.Owner,c.Context.MapEpoch,selection,old.Capacity1228World.AcceptedFrame);
        check(actual.Records.Count==1&&actual.Records[0].Before==c&&actual.Records[0].After==(c with{Context=expected.State.Context})&&
            next.Gameplay.Actors[who.Id].Revision==c.Context.ActorRevision+1&&next.AdventurePlayers[who.Id].Revision==c.Context.PlayerRevision+1&&
            next.CombatTestWorld!.Players[who.Id].Revision==old.CombatTestWorld!.Players[who.Id].Revision&&
            next.AdventurePlayers[who.Id].Hp==old.AdventurePlayers[who.Id].Hp,"selection_actual_proposal_source_and_revisions_join");
        check(PreparedWholeTransition.Fingerprint(f.Store.State)==heldSha&&File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(savedBytes),
            "selection_candidate_does_not_publish_before_save");
        next.Capacity1228World!.Owners.Add(who.Id,captured);next.Capacity1228World.CommitRevision++;
        Capacity1228HostSourceCapture.RebuildOpenProjection(next,who.Id,f.CombatExecutor,f.Maps);
        _=f.ColdBridge.Validate(next);
        void BadSelection(bool sourceChanged,bool actorChanged,bool playerChanged,string label)
        {
            var bad=HostFixture.Clone(next);
            if(sourceChanged)
            {
                var owner=bad.Capacity1228World!.Owners[who.Id];var node=System.Text.Json.Nodes.JsonNode.Parse(owner.Source.Prefix.GetRawText())!;
                var after=node["Records"]![0]!["After"]!["Context"]!;
                after["ActorRevision"]=after["ActorRevision"]!.GetValue<long>()+1;
                after["PlayerRevision"]=after["PlayerRevision"]!.GetValue<long>()+1;
                owner.Source=owner.Source with{Prefix=JsonSerializer.SerializeToElement(node)};
            }
            if(actorChanged)bad.Gameplay.Actors[who.Id].Revision++;
            if(playerChanged)bad.AdventurePlayers[who.Id].Revision++;
            Reject(()=>f.ColdBridge.Validate(bad),label,check);
        }
        BadSelection(true,false,false,"selection_source_only_revision_change_cold_rejected");
        BadSelection(false,true,false,"selection_actor_only_revision_change_cold_rejected");
        BadSelection(false,false,true,"selection_player_only_revision_change_cold_rejected");
        BadSelection(true,true,true,"selection_coherent_wrong_two_revision_delta_cold_rejected");
        Publish(f,next,()=>{},()=>{});
        check(f.Snapshot().MatchesLiveSnapshot,"selection_same_snapshot_original_store_write");
        check(f.Store.State.Capacity1228World!.Owners[who.Id].Journal.Prefix.GetProperty("Entries").GetArrayLength()==1,"selection_single_original_policy_entry");
        var selected=f.ColdBridge.Validate(f.Store.State)[who.Id].Open;var savedAfter=File.ReadAllBytes(f.SaveFile);
        var replay=SelectedPassive1228.Select(selected,c.Context.Owner,c.Context.MapEpoch,selection,selected.LastFrame);
        check(replay.Replay&&replay.Entry is null&&replay.State==selected,"selection_original_policy_same_nonce_replay_no_entry");
        Reject(()=>Capacity1228HostSourceCapture.SelectionCandidate(f.Store,HostFixture.Clone(f.Store.State),who.Caller,who.TestIdentityStandIn,f.Movement,f.Maps,f.OriginalNpc,selection),
            "selection_bridge_new_owner_api_rejects_existing_owner",check);
        check(File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(savedAfter),"selection_replay_probe_does_not_write_or_append");
    }
    // Explicit test harness around the ORIGINAL Store whole transaction. No
    // ordinary BusinessServer command hook is installed by this helper.
    private static void Publish(HostFixture f,OnlineState next,Action extraValidate,Action extraPublish)
    {
        var held=f.Store.State;string sha=PreparedWholeTransition.Fingerprint(held);int publications=0;
        void Fence(){if(!ReferenceEquals(held,f.Store.State)||PreparedWholeTransition.Fingerprint(held)!=sha)throw new InvalidOperationException("fixture_stale_whole");extraValidate();}
        f.Store.CommitCombatTest(next,()=>
        {
            if(++publications!=1)throw new InvalidOperationException("fixture_double_publish");
            foreach(var (id,a) in next.Gameplay.Actors)
            {
                var actor=held.Gameplay.Actors[id];actor.Level=a.Level;actor.Potential=a.Potential;actor.Revision=a.Revision;
                actor.Map=a.Map;actor.X=a.X;actor.Y=a.Y;actor.Travel!.FightState=a.Travel!.FightState;
                uint characterId=CharacterKey(id);
                var p=next.AdventurePlayers[characterId];var player=held.AdventurePlayers[characterId];player.Hp=p.Hp;player.MaxHp=p.MaxHp;
                player.Experience=p.Experience;player.Revision=p.Revision;player.Position=p.Position;player.Inventory=p.Inventory;
                player.MovementProfileId=p.MovementProfileId;player.MovementProfileRevision=p.MovementProfileRevision;
            }
            held.CombatTestWorld=next.CombatTestWorld;held.Capacity1228World=next.Capacity1228World;extraPublish();
        },Fence);
        if(publications!=1||PreparedWholeTransition.Fingerprint(held)!=PreparedWholeTransition.Fingerprint(next))throw new InvalidOperationException("fixture_exact_whole_publication");
    }
    private static Capacity1228HostVerifiedOwner StageMapCommand(HostFixture f,HostFixtureOwner who,string action,int map,Action<bool,string> check)
    {
        var held=f.Store.State;var before=f.ColdBridge.Validate(held)[who.Id];var t=held.CombatTestWorld!.Players[who.Id];
        var request=new CombatTestActionRequest{RequestId=Nonce(),OperationId=Nonce(),Action=action,TargetMap=map,Generation=who.Caller.Generation,
            ExpectedActorRevision=held.Gameplay.Actors[who.Id].Revision,ExpectedPlayerRevision=held.AdventurePlayers[who.Id].Revision,ExpectedTestRevision=t.Revision,
            MovementSession=f.MovementState(who).Session};
        var staged=f.StageExecutorOnly(held,who.Id,request,f.Time.GetUtcNow().ToUnixTimeMilliseconds());
        var rebound=f.Movement.PreparePassive1228MapRebind(who.Id,who.Caller.PeerId,staged.Candidate.AdventurePlayers[who.Id]);
        var membership=f.Npc.PrepareAdventureTransferMembership(new(who.Id,who.Caller.Generation),map);
        var after=Capacity1228HostSourceCapture.CandidateCanonical(staged.Candidate,who.Id,who.TestIdentityStandIn,rebound.State);
        if(before.Closed is null)
        {
            Capacity1228HostSourceCapture.CaptureExecutedCommand(held,staged.Candidate,who.Id,request,after,held.Capacity1228World!.AcceptedFrame);
            Capacity1228HostSourceCapture.RebuildOpenProjection(staged.Candidate,who.Id,f.CombatExecutor,f.Maps);
            var source=StoredCapacity1228HostModel.ReadSource(staged.Candidate.Capacity1228World!.Owners[who.Id].Source.Prefix).Ledger;
            var last=source.Records[^1];var command=last.Command;int sourceIndex=source.Records.Count-1;var receipt=staged.Candidate.CombatTestWorld!.Players[who.Id].Receipts[^1];
            check(last.Kind==Passive1228HostSourceKind.CombatCommand&&last.SourceId==request.OperationId&&
                command is not null&&command.OperationId==receipt.OperationId&&last.SourceId==command.Intent.OperationId&&
                command.ReceiptSha256==Passive1228HostSourceLedger.Digest(receipt),"command_source_id_original_receipt_intent_join");
            void RejectSource(Action<System.Text.Json.Nodes.JsonNode> mutate,string label)
            {
                var bad=HostFixture.Clone(staged.Candidate);var owner=bad.Capacity1228World!.Owners[who.Id];
                var node=System.Text.Json.Nodes.JsonNode.Parse(owner.Source.Prefix.GetRawText())!;mutate(node);
                owner.Source=owner.Source with{Prefix=JsonSerializer.SerializeToElement(node)};
                Reject(()=>f.ColdBridge.Validate(bad),label,check);
            }
            RejectSource(n=>n["Records"]![sourceIndex]!["SourceId"]=Nonce(),"command_source_wrong_id_cold_rejected");
            RejectSource(n=>
            {
                var row=n["Records"]![sourceIndex]!;string changed=Nonce();row["SourceId"]=changed;
                row["Command"]!["OperationId"]=changed;row["Command"]!["Intent"]!["OperationId"]=changed;
            },"command_source_wrong_operation_without_original_receipt_rejected");
            var otherId=held.AdventurePlayers.Single(x=>x.Key!=who.Id&&x.Value.Position.Map==105).Key;
            var otherTest=held.CombatTestWorld!.Players[otherId];var otherReceipt=otherTest.Receipts[^1];
            var otherResolution=otherTest.Combat!.Resolutions.Single(x=>x.Intent.OperationId==otherReceipt.OperationId);
            var otherCommand=new Passive1228CommandSource(otherReceipt.OperationId,otherReceipt.Action,otherTest.Receipts.Count,
                Passive1228HostSourceLedger.Digest(otherReceipt),Passive1228HostSourceLedger.Digest(otherResolution),null,otherResolution.Intent);
            RejectSource(n=>
            {
                n["Records"]![sourceIndex]!["SourceId"]=otherReceipt.OperationId;
                n["Records"]![sourceIndex]!["Command"]=System.Text.Json.Nodes.JsonNode.Parse(JsonSerializer.Serialize(otherCommand));
            },"command_source_cross_owner_original_receipt_rejected");
            RejectSource(n=>
            {
                var row=n["Records"]![sourceIndex]!;string first=n["Records"]![0]!["SourceId"]!.GetValue<string>();row["SourceId"]=first;
                row["Command"]!["OperationId"]=first;row["Command"]!["Intent"]!["OperationId"]=first;
            },"command_duplicate_source_id_cold_rejected");
        }
        else
        {
            var tail=Capacity1228HostSourceCapture.CaptureExecutedReturn(held,staged.Candidate,who.Id,before.Closed,after,held.Capacity1228World!.AcceptedFrame);
            var owner=staged.Candidate.Capacity1228World!.Owners[who.Id];
            owner.Source=owner.Source with{ReturnTail=tail,LatestSession=null};owner.Window=owner.Window with{ReturnTail=tail,LatestSession=null};owner.Journal=owner.Journal with{ReturnTail=tail,LatestSession=null};
            staged.Candidate.Capacity1228World.CommitRevision++; 
        }
        _=f.ColdBridge.Validate(staged.Candidate);Publish(f,staged.Candidate,()=>{rebound.Validate();membership.Validate();},()=>{rebound.Publish();membership.Publish();});
        check(f.Snapshot().MatchesLiveSnapshot,"original_"+action.Replace('-','_')+"_actual_file_cold");return f.ColdBridge.Validate(f.Store.State)[who.Id];
    }
    private static void TestColdCopies(HostFixture f,HostFixtureOwner who,string report,Action<bool,string> check)
    {
        var bytes=f.Snapshot().Bytes;string path=Path.Combine(report,"selected-cold.json");File.WriteAllBytes(path,bytes);
        var reopened=f.ColdBridge.ReadFile(path);
        check(PreparedWholeTransition.Fingerprint(reopened)==PreparedWholeTransition.Fingerprint(f.Store.State),"selected_real_file_original_replay");
        var invalid=HostFixture.Clone(reopened);invalid.AdventurePlayers[who.Id].Hp--;
        Reject(()=>f.ColdBridge.Validate(invalid),"cold_actual_hp_tamper_rejected",check);
        invalid=HostFixture.Clone(reopened);invalid.Gameplay.Actors[who.Id].Revision++;
        Reject(()=>f.ColdBridge.Validate(invalid),"cold_actual_actor_revision_tamper_rejected",check);
        invalid=HostFixture.Clone(reopened);var owner=invalid.Capacity1228World!.Owners[who.Id];
        owner.Journal=owner.Journal with{Prefix=JsonSerializer.SerializeToElement(new{})};
        Reject(()=>f.ColdBridge.Validate(invalid),"cold_missing_original_prefix_rejected",check);
        check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"cold_rejections_leave_original_file_unchanged");
    }
    private static void TestAllOwnerReserves(HostFixture f,HostFixtureOwner current,HostFixtureOwner second,HostFixtureOwner field,Action<bool,string> check)
    {
        var bytes=f.Store.ReadCapacity1228SavedBuffer();var ticket=Capacity1228HostMeasured.Capture(bytes);
        check(ticket.SourceInputs.Count==2&&ticket.SourceInputs.All(x=>x.SourceBytes==Capacity1228HostMeasured.CloseInputMaximumSourceGrowth&&
            x.WholeBytes==Capacity1228HostMeasured.CloseInputMaximumWholeGrowth),"two_actual_selected_owner_close_input_reserves");
        var obligations=new Capacity1228HostLegacyReservations().ReadOtherObligations(bytes);
        check(obligations.Items.Count(x=>x.Kind=="combat-return"&&x.Owner==field.Id)==1,"other_unselected_field_return_reserve_preserved");
        var removed=HostFixture.Clone(f.Store.State);removed.Capacity1228World!.Owners.Remove(second.Id);
        Reject(()=>Capacity1228HostMeasured.Evaluate(ticket,Capacity1228HostMeasured.Capture(Capacity1228HostSnapshotCodec.EncodeExact(removed,true),true),bytes,current.Id),
            "candidate_cannot_delete_other_saved_owner_reserve",check);
        Reject(()=>Capacity1228HostMeasured.Evaluate(ticket,ticket,bytes,uint.MaxValue),"candidate_current_owner_must_exist",check);
        var stale=bytes.ToArray();stale[^1]=(byte)' ';
        Reject(()=>Capacity1228HostMeasured.Evaluate(ticket,ticket,stale,current.Id),"reservation_ticket_cannot_reuse_other_buffer",check);
    }
    private static void TestSavedRawIdentity(HostFixture f,HostFixtureOwner who,Capacity1228HostSourceCapture.Boundary boundary,Action<bool,string> check)
    {
        byte[] original=File.ReadAllBytes(f.SaveFile);using var document=JsonDocument.Parse(original);
        byte[] compact=JsonSerializer.SerializeToUtf8Bytes(document.RootElement);
        check(!original.AsSpan().SequenceEqual(compact),"actual_saved_whitespace_variant_distinct_bytes");
        try
        {
            File.WriteAllBytes(f.SaveFile,compact);_=f.ColdBridge.ReadFile(f.SaveFile);
            var input=Capacity1228HostSourceCapture.CloseInput(f.Store,who.Id,boundary);
            check(input.SavedWholeSha256==CapacityMeasuredTicket.Digest(compact)&&input.SavedWholeSha256!=CapacityMeasuredTicket.Digest(original),
                "close_input_uses_actual_saved_raw_not_live_fingerprint");
        }
        finally{File.WriteAllBytes(f.SaveFile,original);}
        check(f.Snapshot().MatchesLiveSnapshot,"saved_raw_identity_probe_restores_original_bytes");
    }
    private static void ActualMoveAndClose(HostFixture f,HostFixtureOwner who,BridgeClock time,Action<bool,string> check)
    {
        Capacity1228HostSourceCapture.Boundary? closingBoundary=null;OnlineState? rejected=null;
        bool closePublished=false;bool checkedPartialOwner=false;int movementPublications=0;
        f.Movement.Passive1228Owns=id=>f.Store.State.Capacity1228World!.Owners.ContainsKey(id);
        f.Movement.PreparePassive1228Commit=batch=>
        {
            var held=f.Store.State;string fingerprint=PreparedWholeTransition.Fingerprint(held);
            var next=HostFixture.Clone(held);batch.ApplyCandidate(next);
            if(batch.CapacityStops.Count==0)
            {
                Capacity1228HostSourceCapture.CaptureMovementBatch(held,next,batch,held.Capacity1228World!.AcceptedFrame);
                foreach(var id in batch.Admissions.Select(x=>x.CharacterId).Concat(batch.Checkpoints.Select(x=>x.CharacterId)).Distinct())
                    Capacity1228HostSourceCapture.RebuildOpenProjection(next,id,f.CombatExecutor,f.Maps);
            }
            else
            {
                if(closingBoundary is null||rejected is null||batch.CapacityStops.Count!=1)throw new InvalidOperationException("fixture_actual_close_context");
                Capacity1228HostSourceCapture.CaptureClockClose(f.Store,next,who.Id,closingBoundary,rejected,batch.CapacityStops[0].Before);
            }
            _=f.ColdBridge.Validate(next);int count=0;
            void Fence(){if(!ReferenceEquals(held,f.Store.State)||fingerprint!=PreparedWholeTransition.Fingerprint(held))throw new InvalidOperationException("fixture_movement_held");batch.Validate();}
            return ()=>f.Store.CommitCombatTest(next,()=>
            {
                if(++count!=1)throw new InvalidOperationException("fixture_movement_published_twice");
                batch.Publish();held.Capacity1228World=next.Capacity1228World;movementPublications++;
                closePublished=batch.CapacityStops.Count==1;
            },Fence);
        };
        var m=f.MovementState(who);var position=f.Store.State.AdventurePlayers[who.Id].Position;
        Vec3? target=null;
        foreach(var (dx,dz) in new[]{(1d,0d),(-1d,0d),(0d,1d),(0d,-1d),(0.5d,0.5d)})
            if(f.Maps.TryPlan(position,m.Position.X+dx,m.Position.Z+dz,out var plan,out _)&&plan!.Waypoints.Count>0){target=plan.Destination;break;}
        check(target is not null,"actual_navigation_walkable_route_exists");
        var q=new AdventureMoveRequest{RequestId=Nonce(),CharacterId=who.Id,CharacterGeneration=who.Caller.Generation,
            Session=m.Session,Sequence=checked(m.LastSequence+1),PolicyId=m.PolicyId,PolicyVersion=m.PolicyVersion,TargetX=target!.Value.X,TargetZ=target.Value.Z};
        var reply=f.Movement.Move(who.Id,who.Caller.PeerId,q);
        check(reply.Accepted&&reply.State?.Saved==true&&f.MovementState(who).Moving&&movementPublications==1,"original_move_batch_saved_once");
        check(f.Snapshot().MatchesLiveSnapshot,"movement_original_file_cold_replay");
        var verified=f.ColdBridge.Validate(f.Store.State)[who.Id];long initialSequence=verified.Open.Sequence;
        var clock=new Capacity1228HostSourceCapture.Clock(time,f.Store);bool checkedFit=false;
        for(int turn=0;turn<250&&!closePublished;turn++)
        {
            if(turn>0)time.Advance(TimeSpan.FromSeconds(10));
            Capacity1228HostSourceCapture.ObserveClock(f.Store,clock,admitted=>
            {
                if(!checkedFit)
                {
                    TestSavedRawIdentity(f,who,admitted,check);
                    var untouched=HostFixture.Clone(f.Store.State);var closeTrial=HostFixture.Clone(f.Store.State);
                    var route=f.Movement.ReadRoute(who.Id,who.Caller.PeerId)!;
                    Reject(()=>Capacity1228HostSourceCapture.CaptureClockClose(f.Store,closeTrial,who.Id,admitted,untouched,route),
                        "under_budget_actual_candidate_cannot_close",check);checkedFit=true;
                }
                if(SelectedPassive1228.NextTickFrame(verified.Open)>admitted.Frontier)return true;
                var held=f.Store.State;var next=HostFixture.Clone(held);var state=verified.Open;
                while(SelectedPassive1228.NextTickFrame(state)<=admitted.Frontier)
                    state=SelectedPassive1228.Tick(state,state.Context.Owner,state.Context.MapEpoch,SelectedPassive1228.NextTickFrame(state)).State;
                next.AdventurePlayers[who.Id].Hp=state.Context.Hp;next.AdventurePlayers[who.Id].Revision=state.Context.PlayerRevision;
                next.Gameplay.Actors[who.Id].Revision=state.Context.ActorRevision;
                var after=verified.Current with{Context=state.Context};
                Capacity1228HostSourceCapture.CaptureAcceptedClock(held,next,who.Id,admitted,verified.Open,after);
                Capacity1228HostSourceCapture.RebuildOpenProjection(next,who.Id,f.CombatExecutor,f.Maps);
                var saved=f.Store.ReadCapacity1228SavedBuffer();
                var measuredSaved=Capacity1228HostMeasured.Capture(saved);
                var measuredNext=Capacity1228HostMeasured.Capture(Capacity1228HostSnapshotCodec.EncodeExact(next,privateCandidate:true),candidate:true);
                var decision=Capacity1228HostMeasured.Evaluate(measuredSaved,measuredNext,saved,who.Id);
                if(decision.Kind==CapacityDecisionKind.Fit)
                {
                    _=f.ColdBridge.Validate(next);Publish(f,next,()=>{},()=>{});verified=f.ColdBridge.Validate(f.Store.State)[who.Id];
                    if(!checkedPartialOwner)
                    {
                        Reject(()=>_ =new Capacity1228HostSourceCapture.Clock(time,f.Store),"new_clock_rejects_partial_online_owner_frontier",check);
                        var remaining=f.Store.State.Capacity1228World!.Owners.Keys.Single(x=>x!=who.Id);
                        var refreshed=Capacity1228HostSourceCapture.CurrentClockOwner(f.Store,admitted);
                        var second=f.ColdBridge.Validate(f.Store.State)[remaining];var secondHeld=f.Store.State;var secondNext=HostFixture.Clone(secondHeld);var secondState=second.Open;
                        while(SelectedPassive1228.NextTickFrame(secondState)<=refreshed.Frontier)
                            secondState=SelectedPassive1228.Tick(secondState,secondState.Context.Owner,secondState.Context.MapEpoch,SelectedPassive1228.NextTickFrame(secondState)).State;
                        secondNext.AdventurePlayers[remaining].Hp=secondState.Context.Hp;secondNext.AdventurePlayers[remaining].Revision=secondState.Context.PlayerRevision;
                        secondNext.Gameplay.Actors[remaining].Revision=secondState.Context.ActorRevision;
                        Capacity1228HostSourceCapture.CaptureAcceptedClock(secondHeld,secondNext,remaining,refreshed,second.Open,second.Current with{Context=secondState.Context});
                        Capacity1228HostSourceCapture.RebuildOpenProjection(secondNext,remaining,f.CombatExecutor,f.Maps);
                        _=f.ColdBridge.Validate(secondNext);Publish(f,secondNext,()=>{},()=>{});
                        _=new Capacity1228HostSourceCapture.Clock(time,f.Store);
                        check(f.Store.State.Capacity1228World.AcceptedFrame==admitted.Frontier&&
                            f.Store.State.Capacity1228World.Owners.Values.All(x=>StoredCapacity1228HostModel.ReadSource(x.Source.Prefix).Ledger.Records[^1].AcceptedFrame==admitted.Frontier),
                            "same_actual_frame_all_owner_saved_frontiers_allow_new_clock");checkedPartialOwner=true;
                    }
                    return true;
                }
                check(decision.Kind==CapacityDecisionKind.CloseCurrent&&decision.Reasons!=0,"actual_encoded_candidate_crosses_reserved_budget");
                var oldFile=File.ReadAllBytes(f.SaveFile);var oldState=PreparedWholeTransition.Fingerprint(held);
                closingBoundary=admitted;rejected=next;
                f.Store.BeforeReplace=()=>throw new IOException("fixture_definite_before_replace");
                try
                {
                    check(!f.Movement.StopForPassive1228Capacity(who.Id,who.Caller.PeerId)&&f.Movement.HasPassive1228Pending,
                        "close_before_replace_failure_retains_prepared_batch");
                    check(oldState==PreparedWholeTransition.Fingerprint(f.Store.State)&&File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(oldFile)&&
                        f.Movement.ReadRoute(who.Id,who.Caller.PeerId)!.RemainingWaypoints.Count>0&&!f.Store.WholeTransitionUnpublished,
                        "close_definite_failure_does_not_publish_or_clear_route");
                }
                finally{f.Store.BeforeReplace=null;}
                Reject(()=>Capacity1228HostSourceCapture.CheckHeld(f.Store,admitted),"close_failed_write_expires_original_capture_token",check);
                var retryOwner=Capacity1228HostSourceCapture.CurrentClockOwner(f.Store,admitted);
                check(retryOwner.Frontier==admitted.Frontier&&retryOwner.SavedReadAttempts==1&&retryOwner.Valid,
                    "close_definite_retry_revalidates_same_frame_saved_owner");
                // Movement retains its already captured candidate and Commit
                // Action. This refresh is a source-fence check, not a rebuild.
                closingBoundary=retryOwner;
                time.Advance(TimeSpan.FromSeconds(.1));
                _=f.Movement.Tick(new HashSet<uint>{who.Id});
                check(closePublished&&!f.Movement.HasPassive1228Pending&&f.Movement.IsSaved,"actual_moving_safety_stop_close_saved");
                check(closePublished&&oldState!=PreparedWholeTransition.Fingerprint(f.Store.State)&&!File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(oldFile),"close_actual_replace_and_publication");
                verified=f.ColdBridge.Validate(f.Store.State)[who.Id];closingBoundary=null;rejected=null;
                return false; // no later frame is consumed after the explicit closure
            });
        }
        check(closePublished&&verified.Closed is not null,"byte_capacity_reached_from_actual_clock_prefix");
        var closed=verified.Closed!;var owner=f.Store.State.Capacity1228World!.Owners[who.Id];
        check(!closed.Active&&!closed.Selected&&closed.Current.Context.Online&&!f.MovementState(who).Moving&&
            closed.Close.SafetyStopped&&closed.Close.OpenSequence>initialSequence&&closed.Sequence<=256,"closed_online_stop_not_retire_or_offline");
        check(closed.Close.Cause.HasFlag(CapacityCause.SourceBytes)||closed.Close.Cause.HasFlag(CapacityCause.WholeBytes)||
            closed.Close.Cause.HasFlag(CapacityCause.JournalBytes)||closed.Close.Cause.HasFlag(CapacityCause.WindowBytes),"actual_byte_limit_reason_not_fixed_record_number");
        check(closed.Close.Before.Context==closed.Close.After.Context&&closed.Close.Before.Movement.Sequence==closed.Close.After.Movement.Sequence,
            "capacity_stop_preserves_hp_revisions_transport_sequence");
        var input=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Input!;
        check(input.RejectedCandidateSha256 is {Length:64}&&input.RejectedCandidateBytes>0&&input.TriggerFrontier==closed.Close.AcceptedFrame,
            "close_actual_candidate_reference_and_clock_frontier");
        var stripped=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix).Ledger;
        var beforeInput=StoredCapacity1228HostModel.EncodeSource(stripped,null);
        long actualSourceGrowth=Passive1228StoredWorld.CompactRawTokens(owner.Source.Prefix).Length-Passive1228StoredWorld.CompactRawTokens(beforeInput).Length;
        long actualWholeGrowth=Capacity1228ByteBudget.AtDepth(owner.Source.Prefix,5)-Capacity1228ByteBudget.AtDepth(beforeInput,5);
        check(actualSourceGrowth>0&&actualSourceGrowth<=Capacity1228HostMeasured.CloseInputMaximumSourceGrowth&&
            actualWholeGrowth>0&&actualWholeGrowth<=Capacity1228HostMeasured.CloseInputMaximumWholeGrowth,
            "actual_close_input_depth_six_growth_within_separate_registered_reserve");
        var closeTicket=Capacity1228HostMeasured.Capture(f.Snapshot().Bytes);
        check(closeTicket.Protected,"close_preserves_all_owner_whole_and_nested_reserves");
        check(closeTicket.SourceInputs.Single(x=>x.Owner==who.Id).SourceBytes==0&&closeTicket.SourceInputs.Where(x=>x.Owner!=who.Id).All(x=>x.SourceBytes>0),
            "closing_owner_cannot_spend_other_selected_owner_source_reserve");
        check(new Capacity1228HostLegacyReservations().ReadOtherObligations(f.Snapshot().Bytes).Items.Count(x=>x.Kind=="combat-return"&&x.Owner==who.Id)==1,
            "closed_field_owner_keeps_original_return_reserve");
        var corrupt=HostFixture.Clone(f.Store.State);var bad=corrupt.Capacity1228World!.Owners[who.Id];
        var altered=System.Text.Json.Nodes.JsonNode.Parse(bad.Source.Prefix.GetRawText())!.AsObject();
        altered["CloseInput"]!["SavedOwnerFrame"]=input.TriggerFrontier+1;
        bad.Source=bad.Source with{Prefix=JsonSerializer.SerializeToElement(altered)};
        Reject(()=>f.ColdBridge.Validate(corrupt),"cold_close_saved_frontier_tamper_rejected",check);
        check(f.Snapshot().MatchesLiveSnapshot,"closed_actual_file_cold_replay");
    }
    private static void TestUnknownReplaceCopy(HostFixture f,string report,Action<bool,string> check)
    {
        string directory=Path.Combine(report,"unknown-replace-copy");Directory.CreateDirectory(directory);
        string path=Path.Combine(directory,"business-world.json");File.WriteAllBytes(path,File.ReadAllBytes(f.SaveFile));
        var store=new BusinessStore(directory,f.Worlds.Snapshot().Select(x=>x.Map).ToHashSet(),f.Maps,
            combatTestEnabled:true,passive1228Enabled:false,passive1228CapacityV3:true,capacityColdBridge:f.ColdBridge);
        bool disposed=false;
        try
        {
            var held=store.State;string before=PreparedWholeTransition.Fingerprint(held);var next=HostFixture.Clone(held);
            next.Capacity1228World!.CommitRevision++;bool published=false;
            store.AfterWholeTransitionReplace=()=>throw new IOException("fixture_unknown_after_replace");
            bool failed=false;
            try{store.CommitCombatTest(next,()=>published=true,()=>{if(!ReferenceEquals(held,store.State)||before!=PreparedWholeTransition.Fingerprint(held))throw new InvalidOperationException("fixture_copy_changed");});}
            catch(IOException e)when(e.Message=="fixture_unknown_after_replace"){failed=true;}
            check(failed&&!published&&store.WholeTransitionUnpublished&&before==PreparedWholeTransition.Fingerprint(held),
                "v3_after_replace_fault_keeps_live_unpublished_and_recovery_latch");
            var actual=f.ColdBridge.ReadFile(path);
            check(PreparedWholeTransition.Fingerprint(actual)==PreparedWholeTransition.Fingerprint(next),"v3_unknown_write_disk_contains_exact_cold_valid_candidate");
            Reject(()=>store.ReadCapacity1228SavedBuffer(),"v3_unknown_latch_cannot_capture_new_saved_source",check);
            // Direct BusinessStore.Dispose releases its file lease. The stronger
            // ordinary_unpublished_snapshot_shutdown belongs to BusinessServer,
            // which this in-process fixture deliberately does not instantiate.
            store.Dispose();disposed=true;
            using var recovered=new BusinessStore(directory,f.Worlds.Snapshot().Select(x=>x.Map).ToHashSet(),f.Maps,
                combatTestEnabled:true,passive1228Enabled:false,passive1228CapacityV3:true,capacityColdBridge:f.ColdBridge);
            check(!recovered.WholeTransitionUnpublished&&PreparedWholeTransition.Fingerprint(recovered.State)==PreparedWholeTransition.Fingerprint(next),
                "v3_unknown_copy_reopens_through_new_store_full_cold_validation");
        }
        finally{if(!disposed)store.Dispose();}
        check(f.Snapshot().MatchesLiveSnapshot,"unknown_fault_copy_does_not_modify_main_save");
    }
    private static void UniqueOriginalReturn(HostFixture f,HostFixtureOwner who,Action<bool,string> check)
    {
        var closed=f.ColdBridge.Validate(f.Store.State)[who.Id].Closed!;var seal=closed.Sealed;
        long beforeCount=f.Store.State.CombatTestWorld!.Players[who.Id].Receipts.Count;
        var returned=StageMapCommand(f,who,"travel-return",100,check);var final=returned.Closed!;
        check(final.Phase==CapacityPhase.ClosedInTown&&final.ReturnTail is not null&&final.Sealed==seal&&
            final.Current.Context.Map==100&&final.Current.Context.Hp==final.Current.Context.MaxHp,"unique_original_return_after_sealed_close");
        check(!new Capacity1228HostLegacyReservations().ReadOtherObligations(f.Snapshot().Bytes).Items.Any(x=>x.Kind=="combat-return"&&x.Owner==who.Id),
            "original_return_reserve_released_only_after_actual_return_save");
        check(f.Store.State.CombatTestWorld!.Players[who.Id].Receipts.Count==beforeCount+1&&final.Sequence==closed.Sequence+1,
            "return_counts_original_receipt_and_passive_tail");
        var held=f.Store.State;var fake=closed with{LatestSession=new(Nonce(),closed.Close.CommitRevision+1,closed.Close.AcceptedFrame,seal,closed.Phase,
            ClosedSessionKind.Reconnect,closed.Current with{AuthenticationSession="made-up",Movement=closed.Current.Movement with{Session="made-up",Sequence=0}},closed.Current)};
        Reject(()=>Capacity1228HostSourceCapture.CaptureExecutedReturn(held,HostFixture.Clone(held),who.Id,fake,final.Current,held.Capacity1228World!.AcceptedFrame),
            "return_rejects_caller_fabricated_prior",check);
        Reject(()=>Capacity1228HostSourceCapture.CaptureExecutedReturn(held,HostFixture.Clone(held),who.Id,final,final.Current,held.Capacity1228World!.AcceptedFrame),
            "return_second_new_tail_rejected",check);
        var bad=HostFixture.Clone(held);var owner=bad.Capacity1228World!.Owners[who.Id];var tail=owner.Source.ReturnTail!;
        tail=tail with{Before=tail.Before with{Context=tail.Before.Context with{ActorRevision=tail.Before.Context.ActorRevision+1}}};
        owner.Source=owner.Source with{ReturnTail=tail};owner.Window=owner.Window with{ReturnTail=tail};owner.Journal=owner.Journal with{ReturnTail=tail};
        Reject(()=>f.ColdBridge.Validate(bad),"cold_return_before_cas_join_rejected",check);
    }
    private static void LatestSession(HostFixture f,HostFixtureOwner original,Action<bool,string> check)
    {
        var prior=f.ColdBridge.Validate(f.Store.State)[original.Id].Closed!;var originalSeal=prior.Sealed;long sequence=prior.Sequence;
        var nextOwner=f.RebindForTest(original,true);var held=f.Store.State;var row=held.Capacity1228World!.Owners[original.Id];
        var badPrior=prior with{LatestSession=new(Nonce(),Capacity1228Continuation.LastCommit(prior),Capacity1228Continuation.LastFrame(prior),prior.Sealed,
            prior.Phase,ClosedSessionKind.Disconnect,prior.Current with{AuthenticationSession="forged-prior"},prior.Current)};
        Reject(()=>Capacity1228HostSourceCapture.Reconnect(f.Store,row,badPrior,nextOwner.Caller,nextOwner.TestIdentityStandIn,f.Movement,held.Capacity1228World.AcceptedFrame),
            "reconnect_rejects_fabricated_saved_prior",check);
        Reject(()=>Capacity1228HostSourceCapture.Reconnect(f.Store,row,prior,nextOwner.Caller,nextOwner.TestIdentityStandIn,f.Movement,held.Capacity1228World.AcceptedFrame+1),
            "reconnect_cannot_claim_unsaved_future_frame",check);
        var connected=Capacity1228HostSourceCapture.Reconnect(f.Store,row,prior,nextOwner.Caller,nextOwner.TestIdentityStandIn,f.Movement,held.Capacity1228World.AcceptedFrame);
        SaveSession(f,nextOwner.Id,connected);
        var actual=f.ColdBridge.Validate(f.Store.State)[original.Id].Closed!;
        check(actual.Current.AuthenticationSession==prior.Current.AuthenticationSession&&actual.Current.Movement.Session!=prior.Current.Movement.Session&&
            actual.Current.Movement.Sequence==0&&actual.Current.Context.Online,"actual_rebind_same_identity_new_movement_session");
        var disconnected=Capacity1228HostSourceCapture.Disconnect(f.Store,f.Store.State.Capacity1228World!.Owners[original.Id],actual,
            nextOwner.Caller,f.Movement,f.Store.State.Capacity1228World.AcceptedFrame);
        SaveSession(f,nextOwner.Id,disconnected);
        var cold=f.ColdBridge.Validate(f.Snapshot().State)[original.Id].Closed!;
        check(!cold.Current.Context.Online&&cold.LatestSession!.Kind==ClosedSessionKind.Disconnect&&cold.Sealed==originalSeal&&cold.Sequence==sequence,
            "fixed_latest_reconnect_disconnect_cold_chain");
        var bad=HostFixture.Clone(f.Store.State);var owner=bad.Capacity1228World!.Owners[original.Id];var session=owner.Source.LatestSession!;
        session=session with{Current=session.Current with{Movement=session.Current.Movement with{X=session.Current.Movement.X+1}}};
        owner.Source=owner.Source with{LatestSession=session};owner.Window=owner.Window with{LatestSession=session};owner.Journal=owner.Journal with{LatestSession=session};
        Reject(()=>f.ColdBridge.Validate(bad),"latest_session_cannot_change_saved_position",check);
        // Restore an actual live selected Bind for subsequent metadata-only tests.
        var third=f.RebindForTest(nextOwner,false);prior=f.ColdBridge.Validate(f.Store.State)[original.Id].Closed!;
        connected=Capacity1228HostSourceCapture.Reconnect(f.Store,f.Store.State.Capacity1228World!.Owners[original.Id],prior,
            third.Caller,third.TestIdentityStandIn,f.Movement,f.Store.State.Capacity1228World.AcceptedFrame);
        SaveSession(f,third.Id,connected);
        check(f.Snapshot().MatchesLiveSnapshot&&f.ColdBridge.Validate(f.Store.State)[third.Id].Closed!.Sequence==sequence,"latest_slot_overwrite_has_no_history_append");
        BoundaryCases.RunRaw(f,third,check);
    }
    private static void SaveSession(HostFixture f,uint id,ClosedSessionFact session)
    {
        var next=HostFixture.Clone(f.Store.State);var owner=next.Capacity1228World!.Owners[id];
        owner.Source=owner.Source with{LatestSession=session};owner.Window=owner.Window with{LatestSession=session};owner.Journal=owner.Journal with{LatestSession=session};
        next.Capacity1228World.CommitRevision=session.CommitRevision;next.Capacity1228World.AcceptedFrame=Math.Max(next.Capacity1228World.AcceptedFrame,session.AcceptedFrame);
        _=f.ColdBridge.Validate(next);Publish(f,next,()=>{},()=>{});
    }
}
