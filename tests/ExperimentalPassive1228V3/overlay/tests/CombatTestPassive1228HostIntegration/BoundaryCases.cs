using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using Jianxia2.Shared;
using Capture = Jianxia2.BusinessHost.CombatTestPassive.CapacityV3.Capacity1228HostSourceCapture;

// DRAFT PREPARED ASSERTIONS. Not compiled or executed; no SDK or network used.
// Clocks are the actual Host Clock/CombatSharedFrames path over fresh v3 Stores.
// Raw cases are bounded request-METADATA checks over real canonical state and
// original DTO serialization. Passing ReadTrigger is NOT gameplay admission,
// authentication, nonce replay admission, a save, or permission to close a window.
internal static class BoundaryCases
{
    private sealed class ExpectedClockFailure : Exception { }

    internal static void RunClock(string root, string maps, string report, Action<bool, string> check)
    {
        ArgumentNullException.ThrowIfNull(check);
        var firstTime = new BridgeClock();
        var secondTime = new BridgeClock();
        var throwTime = new BridgeClock();
        using var first = HostFixture.CreateFresh(root, maps, Path.Combine(report, "boundary-clock-first"), firstTime);
        using var second = HostFixture.CreateFresh(root, maps, Path.Combine(report, "boundary-clock-second"), secondTime);
        using var throwing = HostFixture.CreateFresh(root, maps, Path.Combine(report, "boundary-clock-throw"), throwTime);
        var initialFirst = first.Snapshot();
        var initialSecond = second.Snapshot();
        var initialThrow = throwing.Snapshot();
        var clock = new Capture.Clock(firstTime, first.Store);
        var wrongStoreClock = new Capture.Clock(secondTime, second.Store);
        var throwClock = new Capture.Clock(throwTime, throwing.Store);
        var firstWorld = first.Store.State.Capacity1228World ?? throw new InvalidOperationException("boundary_first_v3_world_missing");
        var secondWorld = second.Store.State.Capacity1228World ?? throw new InvalidOperationException("boundary_second_v3_world_missing");
        long epoch = firstWorld.AcceptedFrame;
        check(epoch == secondWorld.AcceptedFrame && epoch == 0 && firstWorld.WorldId != secondWorld.WorldId,
            "boundary_two_fresh_stores_have_same_epoch_distinct_worlds");

        Capture.Boundary? failed = null;
        Capture.Boundary? derived = null;
        List<long> failedFrames = [];
        int consumed = Capture.ObserveClock(first.Store, clock, admitted =>
        {
            failed = admitted;
            failedFrames.Add(admitted.Frontier);
            check(admitted.Valid && ReferenceEquals(admitted.Store, first.Store) && ReferenceEquals(admitted.Held, first.Store.State) &&
                admitted.Epoch == epoch && admitted.Core == 1 && admitted.Frontier == epoch + 1,
                "boundary_initial_clock_is_actual_active_first_frame");
            derived = Capture.CurrentClockOwner(first.Store, admitted);
            check(derived.Valid && derived.Frontier == admitted.Frontier && derived.Epoch == admitted.Epoch && derived.Core == admitted.Core,
                "boundary_current_owner_preserves_actual_clock_admission");
            RejectCode(() => _ = Capture.CurrentClockOwner(second.Store, admitted),
                "capacity_v3_host_capture_current_clock_owner", "boundary_active_ticket_cannot_cross_same_epoch_stores", check);
            RejectCode(() => _ = Capture.ObserveClock(first.Store, clock, _ => true),
                "capacity_v3_host_capture_clock_store_identity", "boundary_same_clock_reentry_rejected", check);
            return false;
        });
        var firstFailed = failed ?? throw new InvalidOperationException("boundary_initial_callback_missing");
        var child = derived ?? throw new InvalidOperationException("boundary_derived_callback_missing");
        check(consumed == 0 && failedFrames.SequenceEqual(new[] { epoch + 1 }) && !firstFailed.Valid && !child.Valid,
            "boundary_false_callback_retains_pending_but_expires_tokens");
        RejectCode(() => _ = Capture.CurrentClockOwner(first.Store, firstFailed),
            "capacity_v3_host_capture_current_clock_owner", "boundary_expired_false_ticket_rejected", check);
        RejectCode(() => _ = Capture.CurrentClockOwner(first.Store, child),
            "capacity_v3_host_capture_current_clock_owner", "boundary_expired_derived_ticket_rejected", check);
        RejectCode(() => _ = Capture.ObserveClock(second.Store, clock, _ => true),
            "capacity_v3_host_capture_clock_store_identity", "boundary_inactive_clock_cannot_move_to_second_store", check);
        RejectCode(() => _ = Capture.ObserveClock(first.Store, wrongStoreClock, _ => true),
            "capacity_v3_host_capture_clock_store_identity", "boundary_other_clock_cannot_move_to_first_store", check);

        // Retry without advancing time: no reconstructed wall-clock calculation
        // can replace the exact frame that the original core already admitted.
        consumed = Capture.ObserveClock(first.Store, clock, admitted =>
        {
            failedFrames.Add(admitted.Frontier);
            check(admitted.Valid && !ReferenceEquals(admitted, firstFailed) && admitted.Frontier == firstFailed.Frontier &&
                admitted.Epoch == firstFailed.Epoch && admitted.Core == firstFailed.Core,
                "boundary_false_retry_gets_fresh_token_same_pending_frame");
            return false;
        });
        check(consumed == 0 && failedFrames.SequenceEqual(new[] { epoch + 1, epoch + 1 }), "boundary_repeated_false_never_skips_pending_frame");

        firstTime.Advance(TimeSpan.FromMilliseconds(100));
        List<long> resumed = [];
        Capture.Boundary? successful = null;
        bool resumedEpochCoreJoined = true;
        consumed = Capture.ObserveClock(first.Store, clock, admitted =>
        {
            resumed.Add(admitted.Frontier); successful = admitted;
            resumedEpochCoreJoined &= admitted.Valid && admitted.Frontier == admitted.Epoch + admitted.Core;
            return true;
        });
        check(resumed.Count > 0 && resumedEpochCoreJoined, "boundary_retry_admission_keeps_epoch_core_join");
        check(consumed == 2 && resumed.SequenceEqual(new[] { epoch + 1, epoch + 2 }),
            "boundary_false_retry_finishes_pending_before_next_due_frame");
        var completed = successful ?? throw new InvalidOperationException("boundary_success_callback_missing");
        check(!completed.Valid, "boundary_successful_callback_ticket_expires");
        RejectCode(() => _ = Capture.CurrentClockOwner(first.Store, completed),
            "capacity_v3_host_capture_current_clock_owner", "boundary_expired_success_ticket_rejected", check);

        firstTime.Advance(TimeSpan.FromMilliseconds(100));
        List<long> next = [];
        consumed = Capture.ObserveClock(first.Store, clock, admitted => { next.Add(admitted.Frontier); return true; });
        check(consumed == 2 && next.SequenceEqual(new[] { epoch + 3, epoch + 4 }), "boundary_next_pump_continues_original_core_order");
        int duplicateCallbacks = 0;
        consumed = Capture.ObserveClock(first.Store, clock, _ => { duplicateCallbacks++; return true; });
        check(consumed == 0 && duplicateCallbacks == 0, "boundary_same_time_after_success_does_not_readmit_frame");

        Capture.Boundary? thrownBoundary = null;
        bool originalThrowObserved = false;
        try
        {
            _ = Capture.ObserveClock(throwing.Store, throwClock, admitted =>
            {
                thrownBoundary = admitted;
                check(admitted.Valid && admitted.Frontier == 1, "boundary_throw_case_uses_actual_first_frame");
                throw new ExpectedClockFailure();
            });
        }
        catch (ExpectedClockFailure) { originalThrowObserved = true; }
        var thrown = thrownBoundary ?? throw new InvalidOperationException("boundary_throw_callback_missing");
        check(originalThrowObserved && !thrown.Valid, "boundary_callback_throw_propagates_and_expires_ticket");
        RejectCode(() => _ = Capture.CurrentClockOwner(throwing.Store, thrown),
            "capacity_v3_host_capture_current_clock_owner", "boundary_expired_throw_ticket_rejected", check);
        throwTime.Advance(TimeSpan.FromMilliseconds(100));
        List<long> afterThrow = [];
        consumed = Capture.ObserveClock(throwing.Store, throwClock, admitted => { afterThrow.Add(admitted.Frontier); return true; });
        check(consumed == 2 && afterThrow.SequenceEqual(new long[] { 1, 2 }),
            "boundary_throw_retry_preserves_pending_then_original_next_frame");
        consumed = Capture.ObserveClock(throwing.Store, throwClock, _ => throw new InvalidOperationException("boundary_unexpected_repeat"));
        check(consumed == 0, "boundary_throw_retry_success_clears_pending_once");

        check(Unchanged(first, initialFirst) && Unchanged(second, initialSecond) && Unchanged(throwing, initialThrow),
            "boundary_clock_observation_does_not_publish_or_modify_any_store");
    }

    // NEW R6: real Store/file and actual 18Hz core, no source/HP fabrication.
    // Reflection is used only for otherwise unreachable overflow and identity
    // corruption negative fixtures; it is never a production source of a token.
    internal static void RunLazyClock(string root,string maps,string report,Action<bool,string> check)
    {
        var time=new BridgeClock();
        using var f=HostFixture.CreateFresh(root,maps,Path.Combine(report,"lazy-clock"),time);
        var clock=new Capture.Clock(time,f.Store);var initial=f.Snapshot();
        long startingEpoch=f.Store.CapacityWriteAttemptEpoch;
        List<long> frames=[];int noCapture=0,reads=0,hashes=0;
        bool Admit(Capture.Boundary b)
        {
            frames.Add(b.Frontier);
            if(b.Frontier==180)
            {
                Capture.CheckHeld(f.Store,b);Capture.CheckHeld(f.Store,b);
                reads+=b.SavedReadAttempts;hashes+=b.LiveFingerprintChecks;
            }
            else
            {
                if(b.SavedReadAttempts!=0||b.LiveFingerprintChecks!=0||b.HeldSha is not null)
                    throw new InvalidOperationException("lazy_no_source_performed_snapshot_work");
                noCapture++;
            }
            return true;
        }
        int first=Capture.ObserveClock(f.Store,clock,Admit);
        time.Advance(TimeSpan.FromSeconds(10));int rest=Capture.ObserveClock(f.Store,clock,Admit);
        check(first==1&&rest==180&&frames.SequenceEqual(Enumerable.Range(1,181).Select(x=>(long)x)),"lazy_all_181_real_core_frames_remain_ordered");
        check(noCapture==180&&reads==1&&hashes==3,"lazy_no_source_180_frames_have_zero_saved_reads_or_fingerprints");
        check(Unchanged(f,initial)&&f.Store.CapacityWriteAttemptEpoch==startingEpoch,"lazy_observation_does_not_write_or_change_epoch");
        // Retain a real pending frame, then reissue a fresh token on every retry.
        time.Advance(TimeSpan.FromMilliseconds(60));
        void Probe(Action<Capture.Boundary> body)
        {
            int calls=0;int consumed=Capture.ObserveClock(f.Store,clock,b=>{calls++;body(b);return false;});
            if(calls!=1||consumed!=0)throw new InvalidOperationException("lazy_probe_exact_pending_admission");
        }
        Capture.Boundary? child=null;
        Probe(b=>
        {
            long epoch=f.Store.CapacityWriteAttemptEpoch;f.Store.Save();
            check(f.Store.CapacityWriteAttemptEpoch==epoch+1&&Unchanged(f,initial),"lazy_same_bytes_saved_write_invalidates_attempt_identity");
            RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_old_token_rejected_after_successful_save",check);
            child=Capture.CurrentClockOwner(f.Store,b);
            check(child.Valid&&child.Frontier==b.Frontier&&child.WriteAttemptEpoch==epoch+1&&child.SavedReadAttempts==1,
                "lazy_active_same_frame_child_revalidates_new_saved_snapshot");
            RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_child_does_not_reauthorize_old_parent_snapshot",check);
        });
        var expired=child??throw new InvalidOperationException("lazy_child_missing");
        RejectLazy(()=>Capture.CheckHeld(f.Store,expired),"capacity_v3_host_capture_capture_saved_fence","lazy_child_expires_with_original_admission",check);
        Probe(b=>
        {
            long epoch=f.Store.CapacityWriteAttemptEpoch;bool failed=false;
            f.Store.BeforeReplace=()=>throw new ExpectedClockFailure();
            try{f.Store.Save();}catch(ExpectedClockFailure){failed=true;}finally{f.Store.BeforeReplace=null;}
            check(failed&&f.Store.CapacityWriteAttemptEpoch==epoch+1&&!f.Store.CapacityWriteInProgress&&Unchanged(f,initial),
                "lazy_definite_write_failure_expires_epoch_without_publishing");
            RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_old_token_rejected_after_definite_write_failure",check);
            var fresh=Capture.CurrentClockOwner(f.Store,b);
            check(fresh.SavedReadAttempts==1&&fresh.Valid,"lazy_definite_failure_allows_new_verified_same_frame_child");
        });
        Probe(b=>
        {
            long epoch=f.Store.CapacityWriteAttemptEpoch;bool rejected=false;
            f.Store.HasIncompleteSourceSlice=()=>true;
            try{f.Store.Save();}catch(InvalidOperationException e)when(e.Message=="combat_incomplete_slice_checkpoint_forbidden"){rejected=true;}
            finally{f.Store.HasIncompleteSourceSlice=null;}
            check(rejected&&f.Store.CapacityWriteAttemptEpoch==epoch+1&&!f.Store.CapacityWriteInProgress&&Unchanged(f,initial),
                "lazy_write_entry_rejection_also_expires_epoch");
            RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_old_token_rejected_after_guarded_write",check);
        });
        Probe(b=>
        {
            bool denied=false;
            f.Store.BeforeReplace=()=>
            {
                try{_=Capture.CurrentClockOwner(f.Store,b);}
                catch(InvalidDataException e)when(e.Message=="capacity_v3_host_capture_capture_saved_fence"){denied=true;}
            };
            try{f.Store.Save();}finally{f.Store.BeforeReplace=null;}
            check(denied&&!f.Store.CapacityWriteInProgress&&Unchanged(f,initial),"lazy_before_replace_cannot_issue_saved_child_while_write_active");
            check(Capture.CurrentClockOwner(f.Store,b).SavedReadAttempts==1,"lazy_child_after_completed_replace_uses_full_saved_validation");
        });
        Probe(b=>
        {
            long epoch=f.Store.CapacityWriteAttemptEpoch;bool inner=false,outer=false;
            f.Store.BeforeReplace=()=>
            {
                try{f.Store.Save();}catch(InvalidOperationException e)when(e.Message=="capacity_v3_write_reentry"){inner=true;}
            };
            try{f.Store.Save();}catch(InvalidOperationException e)when(e.Message=="capacity_v3_write_attempt_changed"){outer=true;}
            finally{f.Store.BeforeReplace=null;}
            check(inner&&outer&&f.Store.CapacityWriteAttemptEpoch==epoch+2&&!f.Store.CapacityWriteInProgress&&Unchanged(f,initial),
                "lazy_nested_write_attempt_cannot_continue_outer_replace");
        });
        Probe(b=>
        {
            var old=f.Store.State;var copy=HostFixture.Clone(old);
            var state=typeof(Jianxia2.BusinessHost.BusinessStore).GetProperty("State",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
            state.SetValue(f.Store,copy);
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_equal_value_replaced_root_identity_rejected",check);}
            finally{state.SetValue(f.Store,old);}
        });
        Probe(b=>
        {
            uint prior=f.Store.State.NextCharacterId;f.Store.State.NextCharacterId=checked(prior+1);
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_saved_file_differs_from_live","lazy_first_capture_rejects_no_write_inplace_metadata_change",check);}
            finally{f.Store.State.NextCharacterId=prior;}
            check(b.HeldSha is null,"lazy_failed_materialization_does_not_cache_unverified_snapshot");
        });
        Probe(b=>
        {
            uint prior=f.Store.State.NextCharacterId;int calls=0;
            f.Store.HasIncompleteSourceSlice=()=>{if(++calls==3)f.Store.State.NextCharacterId=checked(prior+1);return false;};
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_guard_after_saved_read_cannot_bless_new_inplace_content",check);}
            finally{f.Store.HasIncompleteSourceSlice=null;f.Store.State.NextCharacterId=prior;}
            check(calls==3&&b.HeldSha is null,"lazy_guard_mutation_does_not_publish_capture_fingerprint");
        });
        Probe(b=>
        {
            Capture.CheckHeld(f.Store,b);uint prior=f.Store.State.NextCharacterId;int calls=0;
            f.Store.HasIncompleteSourceSlice=()=>{calls++;f.Store.State.NextCharacterId=checked(prior+1);return false;};
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_materialized_guard_mutation_is_checked_before_final_hash",check);}
            finally{f.Store.HasIncompleteSourceSlice=null;f.Store.State.NextCharacterId=prior;}
            check(calls==1,"lazy_no_guard_callback_runs_after_last_fingerprint");
        });
        check(Unchanged(f,initial),"lazy_write_and_identity_negative_probes_preserve_original_file");

        var unknownTime=new BridgeClock();
        using var unknown=HostFixture.CreateFresh(root,maps,Path.Combine(report,"lazy-unknown-replace"),unknownTime);
        var unknownClock=new Capture.Clock(unknownTime,unknown.Store);byte[] oldBytes=File.ReadAllBytes(unknown.SaveFile);
        _=Capture.ObserveClock(unknown.Store,unknownClock,b=>
        {
            var next=HostFixture.Clone(unknown.Store.State);next.NextCharacterId++;
            bool failed=false;unknown.Store.AfterWholeTransitionReplace=()=>throw new ExpectedClockFailure();
            try{unknown.Store.WritePreparedWholeTransition(next,PreparedWholeTransition.Fingerprint(unknown.Store.State));}
            catch(ExpectedClockFailure){failed=true;}finally{unknown.Store.AfterWholeTransitionReplace=null;}
            check(failed&&unknown.Store.WholeTransitionUnpublished&&!unknown.Store.CapacityWriteInProgress&&
                !File.ReadAllBytes(unknown.SaveFile).AsSpan().SequenceEqual(oldBytes)&&unknown.Store.State.NextCharacterId+1==next.NextCharacterId,
                "lazy_after_replace_failure_keeps_new_disk_old_live_and_recovery_latch");
            RejectLazy(()=>Capture.CheckHeld(unknown.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_unknown_replace_rejects_existing_capture",check);
            RejectLazy(()=>_=Capture.CurrentClockOwner(unknown.Store,b),"capacity_v3_host_capture_current_clock_owner","lazy_unknown_replace_rejects_same_frame_new_child",check);
            return false;
        });
        check(unknown.Store.WholeTransitionUnpublished,"lazy_unknown_latch_never_cleared_by_probe");

        var maxTime=new BridgeClock();
        using var maximum=HostFixture.CreateFresh(root,maps,Path.Combine(report,"lazy-epoch-overflow"),maxTime);
        var maxClock=new Capture.Clock(maxTime,maximum.Store);var maxBytes=File.ReadAllBytes(maximum.SaveFile);
        var epochField=typeof(Jianxia2.BusinessHost.BusinessStore).GetField("capacityWriteAttemptEpoch",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
        epochField.SetValue(maximum.Store,long.MaxValue);
        _=Capture.ObserveClock(maximum.Store,maxClock,b=>
        {
            bool overflow=false;try{maximum.Store.Save();}catch(OverflowException){overflow=true;}
            check(overflow&&maximum.Store.CapacityWriteAttemptEpoch==long.MaxValue&&maximum.Store.CapacityWriteEpochExhausted&&
                !maximum.Store.CapacityWriteInProgress&&File.ReadAllBytes(maximum.SaveFile).AsSpan().SequenceEqual(maxBytes),"lazy_epoch_overflow_permanently_exhausts_before_disk_write");
            RejectLazy(()=>Capture.CheckHeld(maximum.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_exhausted_epoch_rejects_preexisting_max_value_token",check);
            RejectLazy(()=>maximum.Store.Save(),"capacity_v3_write_epoch_exhausted","lazy_exhausted_epoch_never_wraps_or_accepts_later_write",check);
            RejectLazy(()=>_=new Capture.Clock(maxTime,maximum.Store),"capacity_v3_host_capture_clock_saved_epoch","lazy_exhausted_epoch_cannot_create_new_clock",check);
            RejectLazy(()=>_=Capture.CurrentClockOwner(maximum.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_exhausted_epoch_rejects_new_child",check);
            return false;
        });
    }

    internal static void RunLazyInPlace(HostFixture f,HostFixtureOwner who,Action<bool,string> check)
    {
        var time=new BridgeClock();var clock=new Capture.Clock(time,f.Store);
        byte[] saved=File.ReadAllBytes(f.SaveFile);long epoch=f.Store.CapacityWriteAttemptEpoch;
        _=Capture.ObserveClock(f.Store,clock,b=>
        {
            var actor=f.Store.State.Gameplay.Actors[who.Id];long revision=actor.Revision;actor.Revision++;
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_saved_file_differs_from_live","lazy_first_capture_rejects_inplace_actor_revision_without_write",check);}
            finally{actor.Revision=revision;}
            var player=f.Store.State.AdventurePlayers[who.Id];int hp=player.Hp;player.Hp--;
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_saved_file_differs_from_live","lazy_first_capture_rejects_inplace_hp_without_write",check);}
            finally{player.Hp=hp;}
            var owner=f.Store.State.Capacity1228World!.Owners[who.Id];var original=owner.Source;
            var json=JsonNode.Parse(original.Prefix.GetRawText())!;json["SchemaVersion"]=999;
            owner.Source=original with{Prefix=JsonSerializer.SerializeToElement(json)};
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_saved_file_differs_from_live","lazy_first_capture_rejects_inplace_source_bytes_without_write",check);}
            finally{owner.Source=original;}
            Capture.CheckHeld(f.Store,b);int reads=b.SavedReadAttempts;
            actor.Revision++;
            try{RejectLazy(()=>Capture.CheckHeld(f.Store,b),"capacity_v3_host_capture_capture_saved_fence","lazy_materialized_capture_rehashes_inplace_revision_each_use",check);}
            finally{actor.Revision=revision;}
            check(reads==4&&b.SavedReadAttempts==4&&b.LiveFingerprintChecks==6,"lazy_three_failed_materializations_never_replace_first_verified_snapshot");
            return false;
        });
        check(f.Store.CapacityWriteAttemptEpoch==epoch&&File.ReadAllBytes(f.SaveFile).AsSpan().SequenceEqual(saved)&&f.Snapshot().MatchesLiveSnapshot,
            "lazy_inplace_probes_restore_live_and_leave_real_saved_bytes_unchanged");
    }

    private static void RejectLazy(Action action,string expected,string label,Action<bool,string> check)
    {
        bool rejected=false;
        try{action();}
        catch(Exception e)when((e is InvalidDataException or InvalidOperationException)&&e.Message==expected){rejected=true;}
        check(rejected,label);
    }

    internal static void RunRaw(HostFixture f, HostFixtureOwner who, Action<bool, string> check)
    {
        ArgumentNullException.ThrowIfNull(check);
        var saved = f.Snapshot();
        string live = PreparedWholeTransition.Fingerprint(f.Store.State);
        var actual = f.Canonical(who); // who must still be the actual selected stand-in.
        var owner = actual.Context.Owner;
        var movement = f.MovementState(who);
        var command = CommandFor(actual);
        byte[] original = WireJson.Encode(command);
        var normal = Capture.ReadTrigger(CombatTestOp.Command, original, owner, actual);
        check(normal.Opcode == CombatTestOp.Command && normal.RequestId == command.RequestId && normal.OperationId == command.OperationId &&
            normal.PayloadSha256 == CapacityMeasuredTicket.Digest(original), "boundary_original_command_dto_metadata_identity");
        check(FrameCodec.MaxPayload == 65531 && StoredCapacity1228HostModel.MaximumWirePayload == FrameCodec.MaxPayload,
            "boundary_raw_limit_is_original_65531_byte_frame_payload");
        byte[] maximum = Pad(original, FrameCodec.MaxPayload);
        var maximumTrigger = Capture.ReadTrigger(CombatTestOp.Command, maximum, owner, actual);
        check(maximumTrigger.RequestId == normal.RequestId && maximumTrigger.OperationId == normal.OperationId &&
            maximumTrigger.PayloadSha256 == CapacityMeasuredTicket.Digest(maximum) && maximumTrigger.PayloadSha256 != normal.PayloadSha256 &&
            FrameCodec.Encode(CombatTestOp.Command, maximum).Length == ushort.MaxValue,
            "boundary_65531_legal_padding_retains_exact_payload_hash_and_original_frame");
        byte[] tooLarge = Pad(original, FrameCodec.MaxPayload + 1);
        RejectCode(() => _ = Capture.ReadTrigger(CombatTestOp.Command, tooLarge, owner, actual),
            "capacity_v3_host_capture_trigger_original_frame_budget", "boundary_65532_metadata_payload_rejected", check);
        RejectCode(() => _ = FrameCodec.Encode(CombatTestOp.Command, tooLarge), "payload_too_large", "boundary_original_frame_also_rejects_65532", check);

        RejectRaw(Change(original, root => root["expectedActorRevision"] = actual.Context.ActorRevision.ToString(CultureInfo.InvariantCulture)),
            CombatTestOp.Command, actual, "boundary_quoted_revision_number_rejected", check);
        RejectRaw(Change(original, root => root["version"] = "1"), CombatTestOp.Command, actual, "boundary_quoted_version_number_rejected", check);
        RejectRaw(Change(original, root => root["version"] = 2), CombatTestOp.Command, actual, "boundary_nonexact_protocol_version_rejected", check);
        RejectRaw(Rename(original, "version", "Version"), CombatTestOp.Command, actual, "boundary_version_field_requires_exact_lowercase", check);
        RejectRaw(Rename(original, "requestId", "RequestId"), CombatTestOp.Command, actual, "boundary_request_id_field_requires_exact_lowercase", check);
        RejectRaw(Inject(original, "\"version\":1,"), CombatTestOp.Command, actual, "boundary_exact_duplicate_property_rejected", check);
        RejectRaw(Inject(original, "\"Version\":1,"), CombatTestOp.Command, actual, "boundary_case_variant_duplicate_property_rejected", check);
        RejectRaw(Inject(original, "\"\\u0076ersion\":1,"), CombatTestOp.Command, actual, "boundary_escaped_duplicate_property_rejected", check);
        RejectRaw(Change(original, root => root["futureUnrecognizedField"] = 1), CombatTestOp.Command, actual, "boundary_unknown_request_field_rejected", check);

        // Field-name casing follows original Web DTO options except the two
        // explicit envelope keys above. The nonce VALUE is lowercase hex only.
        var fieldCase = Capture.ReadTrigger(CombatTestOp.Command, Rename(original, "operationId", "OperationID"), owner, actual);
        check(fieldCase.OperationId == command.OperationId, "boundary_operation_field_case_uses_original_dto_semantics");
        RejectRaw(Change(original, root => root["OperationID"] = command.OperationId), CombatTestOp.Command, actual,
            "boundary_operation_field_case_duplicate_rejected", check);
        RejectRaw(WireJson.Encode(command with { OperationId = command.OperationId.ToUpperInvariant() }), CombatTestOp.Command, actual,
            "boundary_uppercase_hex_operation_value_rejected", check);
        RejectRaw(WireJson.Encode(command with { OperationId = new string('g', 32) }), CombatTestOp.Command, actual,
            "boundary_nonhex_operation_value_rejected", check);
        RejectRaw(WireJson.Encode(command with { OperationId = "" }), CombatTestOp.Command, actual,
            "boundary_empty_command_operation_value_rejected", check);
        RejectRaw(WireJson.Encode(command with { RequestId = new string('a', 65) }), CombatTestOp.Command, actual,
            "boundary_65char_request_id_rejected", check);
        _ = Capture.ReadTrigger(CombatTestOp.Command, WireJson.Encode(command with { RequestId = new string('a', 64) }), owner, actual);
        check(true, "boundary_64char_request_id_metadata_accepted");

        var select = new CombatTestPassive1228SelectRequest { RequestId = Guid.NewGuid().ToString("N"), OperationId = command.OperationId,
            Generation = owner.Generation, ExpectedActorRevision = actual.Context.ActorRevision,
            ExpectedPlayerRevision = actual.Context.PlayerRevision, ExpectedCombatReceiptCount = actual.Context.CombatReceiptCount,
            MovementSession = actual.Movement.Session };
        var selectTrigger = Capture.ReadTrigger(CombatTestPassive1228Op.Select, WireJson.Encode(select), owner, actual);
        check(selectTrigger.OperationId == select.OperationId, "boundary_original_select_dto_metadata_accepted");

        var move = new AdventureMoveRequest { RequestId = Guid.NewGuid().ToString("N"), CharacterId = owner.CharacterId,
            CharacterGeneration = owner.Generation, Session = actual.Movement.Session, Sequence = checked(actual.Movement.Sequence + 7),
            PolicyId = movement.PolicyId, PolicyVersion = movement.PolicyVersion, TargetX = movement.Position.X, TargetZ = movement.Position.Z };
        var moveTrigger = Capture.ReadTrigger(AdventureMovementOp.Move, WireJson.Encode(move), owner, actual);
        check(moveTrigger.OperationId == "" && move.Sequence > actual.Movement.Sequence + 1,
            "boundary_movement_metadata_allows_sequence_gap_without_fabricated_operation");
        var stop = new AdventureStopRequest { RequestId = Guid.NewGuid().ToString("N"), CharacterId = owner.CharacterId,
            CharacterGeneration = owner.Generation, Session = actual.Movement.Session, Sequence = move.Sequence,
            PolicyId = movement.PolicyId, PolicyVersion = movement.PolicyVersion };
        check(Capture.ReadTrigger(AdventureMovementOp.Stop, WireJson.Encode(stop), owner, actual).OperationId == "",
            "boundary_original_stop_dto_has_no_operation_identity");
        RejectRaw(WireJson.Encode(move with { Sequence = actual.Movement.Sequence }), AdventureMovementOp.Move, actual,
            "boundary_movement_equal_sequence_rejected", check);
        RejectRaw(WireJson.Encode(move with { Sequence = long.MaxValue }), AdventureMovementOp.Move, actual,
            "boundary_movement_terminal_sequence_rejected", check);
        RejectRaw(WireJson.Encode(move with { Session = "different-session" }), AdventureMovementOp.Move, actual,
            "boundary_movement_wrong_session_rejected", check);

        // ReadTrigger has no action/range/menu/admission executor. Make that
        // limited scope executable documentation rather than silently upgrading it.
        var metadataOnly = command with { Action = "fixture-unknown-action", TargetMap = -123, MenuToken = "fixture-no-menu" };
        check(Capture.ReadTrigger(CombatTestOp.Command, WireJson.Encode(metadataOnly), owner, actual).OperationId == metadataOnly.OperationId,
            "boundary_metadata_pass_is_not_complete_business_admission");

        var selected = f.Store.State.Capacity1228World?.Owners.GetValueOrDefault(who.Id)
            ?? throw new InvalidOperationException("boundary_raw_request_requires_actual_selected_source");
        // ObserveRequest deliberately checks the actual prefix frontier. After a
        // Close/Return this may precede Current; never forge current CAS to fit it.
        var prefix = StoredCapacity1228HostModel.Last(StoredCapacity1228HostModel.ReadSource(selected.Source.Prefix).Ledger);
        byte[] prefixRequest = WireJson.Encode(CommandFor(prefix));
        Capture.Boundary? requestBoundary = null;
        bool callbackRan = Capture.ObserveRequest(f.Store, who.Id, CombatTestOp.Command, prefixRequest, admitted =>
        {
            requestBoundary = admitted;
            check(admitted.Valid && admitted.Opcode == CombatTestOp.Command && admitted.RequestOwner == who.Id,
                "boundary_request_metadata_observed_at_real_prefix");
            RejectCode(() => _ = Capture.CloseInput(f.Store, who.Id, admitted),
                "capacity_v3_host_capture_original_request_admission_hook_not_installed", "boundary_request_close_requires_original_admission_hook", check);
            RejectCode(() => _ = Capture.CurrentClockOwner(f.Store, admitted),
                "capacity_v3_host_capture_current_clock_owner", "boundary_request_token_cannot_be_reinterpreted_as_clock", check);
            return true;
        });
        var expiredRequest = requestBoundary ?? throw new InvalidOperationException("boundary_request_callback_missing");
        check(callbackRan && !expiredRequest.Valid, "boundary_request_token_expires_after_callback");
        RejectCode(() => _ = Capture.CloseInput(f.Store, who.Id, expiredRequest),
            "capacity_v3_host_capture_capture_saved_fence", "boundary_expired_request_close_rejected_before_use", check);
        check(Unchanged(f, saved) && live == PreparedWholeTransition.Fingerprint(f.Store.State),
            "boundary_raw_metadata_probes_do_not_execute_commands_or_mutate_save");
    }

    private static CombatTestActionRequest CommandFor(Passive1228HostCanonical actual) => new()
    {
        RequestId = Guid.NewGuid().ToString("N"), OperationId = "abcdef0123456789abcdef0123456789", Action = "travel-return", TargetMap = 100,
        Generation = actual.Context.Owner.Generation, ExpectedActorRevision = actual.Context.ActorRevision,
        ExpectedPlayerRevision = actual.Context.PlayerRevision, ExpectedTestRevision = actual.Context.CombatReceiptCount,
        MovementSession = actual.Movement.Session
    };
    private static bool Unchanged(HostFixture f, HostFixtureSnapshot before) =>
        before.Bytes.AsSpan().SequenceEqual(File.ReadAllBytes(f.SaveFile)) &&
        before.Bytes.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(f.Store.State, Jianxia2.BusinessHost.BusinessStore.Json));
    private static void RejectCode(Action action, string expected, string label, Action<bool, string> check)
    {
        bool rejected = false;
        try { action(); }
        catch (InvalidDataException error) when (error.Message == expected) { rejected = true; }
        check(rejected, label);
    }
    private static void RejectRaw(byte[] raw, ushort opcode, Passive1228HostCanonical actual, string label, Action<bool, string> check)
    {
        bool rejected = false;
        try { _ = Capture.ReadTrigger(opcode, raw, actual.Context.Owner, actual); }
        catch (Exception error) when (error is InvalidDataException or JsonException or InvalidOperationException or KeyNotFoundException)
        { rejected = true; }
        // These inputs intentionally target JsonElement missing/wrong-kind
        // failures as well as explicit guards. Do not swallow other failures.
        check(rejected, label);
    }
    private static byte[] Pad(byte[] actual, int length)
    {
        if (length < actual.Length) throw new InvalidOperationException("boundary_padding_smaller_than_original");
        var result = new byte[length]; actual.CopyTo(result, 0); result.AsSpan(actual.Length).Fill((byte)' '); return result;
    }
    private static byte[] Change(byte[] actual, Action<JsonObject> change)
    {
        var root = JsonNode.Parse(actual)?.AsObject() ?? throw new InvalidDataException("boundary_raw_root_missing");
        change(root); return JsonSerializer.SerializeToUtf8Bytes(root, WireJson.Options);
    }
    private static byte[] Rename(byte[] actual, string from, string to) => Change(actual, root =>
    {
        var value = root[from]?.DeepClone();
        if (!root.Remove(from)) throw new InvalidOperationException("boundary_raw_original_property_missing");
        root.Add(to, value);
    });
    private static byte[] Inject(byte[] actual, string exactProperty)
    {
        if (actual.Length == 0 || actual[0] != (byte)'{') throw new InvalidOperationException("boundary_raw_original_object_required");
        byte[] prefix = Encoding.UTF8.GetBytes("{" + exactProperty);
        var result = new byte[actual.Length + prefix.Length - 1]; prefix.CopyTo(result, 0); actual.AsSpan(1).CopyTo(result.AsSpan(prefix.Length)); return result;
    }
}
