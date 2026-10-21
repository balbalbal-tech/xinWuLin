using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;

// Test-only observation. Never writes a runtime, resource, clock, seed or receipt.
// Caller uses the actual Host gate and original BeforeHeartbeat/AfterTick hooks.
// No serialization or output occurs while holding that gate.
internal sealed class SourceIdleMpAudit(object hostGate)
{
    internal sealed record MpWrite(uint Pc, string Mode, int Argument, int Before, int After);
    internal sealed record Sample(long Index, uint Character, string Runtime, long SelectionEpoch,
        ulong MetricAcceptedFrameBefore, ulong MetricAcceptedFrameAfter, int? MaintenanceSourceFrame, long RootRevisionBefore, long RootRevisionAfter,
        int MpBefore, int MpAfter, int MaxMp, int NetCredit, IReadOnlyList<MpWrite> IdleWrites, IReadOnlyList<MpWrite> MaintenanceMpNoOps);
    internal sealed record Mark(uint Character, string Runtime, long SelectionEpoch, long SampleIndex,
        long Credits, int Mp, int MaxMp, ulong MetricAcceptedFrame, long RootRevision);
    private sealed record Pending(uint Character, NewMobileRuntimeHandle Handle,
        NewMobileMetricSnapshot Before, NewMobileMetricHeartbeatResult? Previous);
    private Pending? pending;
    private readonly List<Sample> samples = [];
    private readonly Dictionary<uint,long> credits = [];
    private const int MaximumSamples = 16384;
    private const int MaximumEffectsPerHeartbeat = 1024;
    private void Gate()
    {
        if (!System.Threading.Monitor.IsEntered(hostGate))
            throw new InvalidOperationException("source_idle_audit_requires_actual_host_gate");
    }
    internal void Begin(uint character, NewMobileRuntimeHandle handle, NewMobileMetricSnapshot before,
        NewMobileMetricHeartbeatResult? previous)
    {
        Gate();
        if (pending is not null) throw new InvalidOperationException("source_idle_audit_unflushed_heartbeat");
        if (character == 0 || handle.Input.CharacterId != character.ToString(System.Globalization.CultureInfo.InvariantCulture)
            || before.State.Lifetime.Character != character
            || before.State.Lifetime.SelectionEpoch != checked((ulong)handle.Input.SelectionEpoch))
            throw new InvalidOperationException("source_idle_audit_owner_lifetime");
        pending = new(character, handle, before, previous);
    }
    internal void Complete(NewMobileMetricHeartbeatResult result)
    {
        Gate();
        var held = pending ?? throw new InvalidOperationException("source_idle_audit_missing_begin");
        if (ReferenceEquals(result, held.Previous)) throw new InvalidOperationException("source_idle_audit_stale_result");
        var h = result.Heartbeat; var before = held.Before; var after = result.Snapshot;
        if (h.Disposition != FiniteHeartbeatDisposition.SourceReturned || h.BoundaryPc != 0x5aaec4
            || !h.Snapshot.Root.SourceId.IsKnown || h.Snapshot.Root.SourceId.Value != held.Handle.SourceId
            || before.State.Lifetime != after.State.Lifetime || before.Resources.MaxMp != after.Resources.MaxMp
            || after.RootRevision < before.RootRevision || after.State.LastAcceptedFrame < before.State.LastAcceptedFrame)
            throw new InvalidOperationException("source_idle_audit_return_or_lifetime");
        if ((h.Idle?.Effects.Count ?? 0) > MaximumEffectsPerHeartbeat
            || (h.Maintenance?.Effects.Count ?? 0) > MaximumEffectsPerHeartbeat)
            throw new InvalidOperationException("source_idle_audit_effect_limit");
        MpWrite[] writes=(h.Idle?.Effects ?? []).OfType<IdleAttributeWrite>().Where(x=>x.Slot==IdleAttributeSlot.Mp)
            .Select(a=>new MpWrite(a.PC,a.Mode.ToString(),a.Argument,a.Before,a.After)).ToArray();
        MpWrite[] maintenance=(h.Maintenance?.Effects ?? []).Where(x=>x.Target==MaintenanceTarget.Attribute&&x.Index==15)
            .Select(a=>new MpWrite(a.PC,a.Mode==1?"SaturatingAdd":a.Mode==0?"Assign":"Unknown",
                a.Operand??throw new InvalidOperationException("source_idle_audit_missing_actual_maintenance_operand"),a.Before,a.After)).ToArray();
        int running=ValidateRecordedMpWrites(before.Resources.Mp,after.Resources.MaxMp,writes,maintenance);
        int net = checked(after.Resources.Mp - before.Resources.Mp);
        if (running != after.Resources.Mp || net < 0 || after.Resources.Mp > after.Resources.MaxMp)
            throw new InvalidOperationException("source_idle_audit_mp_not_explained_by_actual_effects");
        if (samples.Count >= MaximumSamples) throw new InvalidOperationException("source_idle_audit_sample_limit");
        credits[held.Character] = checked(credits.GetValueOrDefault(held.Character) + net);
        samples.Add(new(samples.Count + 1, held.Character, held.Handle.Identity, held.Handle.Input.SelectionEpoch,
            before.State.LastAcceptedFrame, after.State.LastAcceptedFrame, h.Maintenance?.Frame, before.RootRevision, after.RootRevision,
            before.Resources.Mp, after.Resources.Mp, after.Resources.MaxMp, net, writes.ToArray(), maintenance.ToArray()));
        pending = null;
    }
    // Exact cardinality/order of source Restore(false); no isolated cap and no
    // duplicate add. In this fixture maintenance MP may only be genuine add0.
    internal static int ValidateRecordedMpWrites(int before,int maximum,IReadOnlyList<MpWrite> idle,IReadOnlyList<MpWrite> maintenance)
    {
        if(before<0||maximum<1||before>maximum||idle.Count>2)
            throw new InvalidDataException("source_idle_audit_mp_source_domain");
        int running=before;
        if(idle.Count>0)
        {
            var add=idle[0];
            if(add.Pc!=0x5bca4f||add.Mode!="SaturatingAdd"||add.Before!=before
                ||add.After!=FiniteIdleContinuation.SourceSaturatingAdd(before,add.Argument))
                throw new InvalidDataException("source_idle_audit_mp_source_add");
            running=add.After;
            if(running>maximum)
            {
                if(idle.Count!=2||idle[1] is not{Pc:0x5bcabe,Mode:"Assign"} cap
                    ||cap.Argument!=maximum||cap.Before!=running||cap.After!=maximum)
                    throw new InvalidDataException("source_idle_audit_mp_required_source_cap");
                running=maximum;
            }
            else if(idle.Count!=1)throw new InvalidDataException("source_idle_audit_mp_extra_source_write");
        }
        if(running<before)throw new InvalidDataException("source_idle_audit_negative_source_credit");
        uint lastPc=0;
        foreach(var m in maintenance)
        {
            if(m.Pc is not(0x5b06a1 or 0x5b1288)||m.Pc<=lastPc||m.Mode!="SaturatingAdd"||m.Argument!=0
                ||m.Before!=running||m.After!=running)
                throw new InvalidDataException("source_idle_audit_non_idle_maintenance_mp_change");
            lastPc=m.Pc;
        }
        return running;
    }
    internal sealed record CaptureProbe(bool HasPending,uint? PendingCharacter,long SampleCount,
        ulong ActualCharacter,string HandleCharacter,ulong ActualSelectionEpoch,long HandleSelectionEpoch,
        string HandleRuntime,int ActualMp,int ActualMaxMp,long ActualRootRevision,
        bool LastReturnPresent,bool? LastReturnDifferentFromPendingPrevious,string? LastDisposition,
        uint? LastBoundaryPc,uint? LastSourceId,int? LastReturnedMp);
    internal CaptureProbe InspectCapture(NewMobileRuntimeHandle handle,NewMobileMetricSnapshot actual,NewMobileMetricHeartbeatResult? last)
    {
        Gate();
        return new(pending is not null,pending?.Character,samples.Count,actual.State.Lifetime.Character,
            handle.Input.CharacterId,actual.State.Lifetime.SelectionEpoch,handle.Input.SelectionEpoch,
            handle.Identity,actual.Resources.Mp,actual.Resources.MaxMp,actual.RootRevision,last is not null,
            pending is null?null:!ReferenceEquals(last,pending.Previous),last?.Heartbeat.Disposition.ToString(),
            last?.Heartbeat.BoundaryPc,last is null||!last.Heartbeat.Snapshot.Root.SourceId.IsKnown?null:last.Heartbeat.Snapshot.Root.SourceId.Value,
            last?.Snapshot.Resources.Mp);
    }
    internal bool HasPending { get { Gate(); return pending is not null; } }
    internal uint PendingCharacter { get { Gate(); return pending?.Character ?? throw new InvalidOperationException("source_idle_audit_missing_pending_owner"); } }
    internal Mark Capture(uint character, NewMobileRuntimeHandle handle, NewMobileMetricSnapshot actual)
    {
        Gate();
        if (pending is not null || actual.State.Lifetime.Character != character
            || actual.State.Lifetime.SelectionEpoch != checked((ulong)handle.Input.SelectionEpoch))
            throw new InvalidOperationException("source_idle_audit_capture_boundary");
        return new(character, handle.Identity, handle.Input.SelectionEpoch, samples.Count,
            credits.GetValueOrDefault(character), actual.Resources.Mp, actual.Resources.MaxMp,
            actual.State.LastAcceptedFrame, actual.RootRevision);
    }
    internal Sample[] CopyInterval(Mark before, Mark after)
    {
        Gate();
        if (before.Character != after.Character || before.Runtime != after.Runtime
            || before.SelectionEpoch != after.SelectionEpoch || before.MaxMp != after.MaxMp
            || before.SampleIndex > after.SampleIndex || after.SampleIndex > samples.Count)
            throw new InvalidOperationException("source_idle_audit_interval_identity");
        // Immutable scalar snapshots and bounded arrays only. Caller logs out of gate.
        return samples.Skip(checked((int)before.SampleIndex)).Take(checked((int)(after.SampleIndex-before.SampleIndex)))
            .Where(s => s.Character == before.Character).Select(s => s with { IdleWrites = s.IdleWrites.ToArray(), MaintenanceMpNoOps = s.MaintenanceMpNoOps.ToArray() }).ToArray();
    }
    internal static void RequireZeroAdditionalManaDebit(Mark before, Mark after, IReadOnlyList<Sample> actual)
    {
        long observed = actual.Sum(s => (long)s.NetCredit);
        int replay = before.Mp;
        foreach (var s in actual)
        {
            if (s.Character != before.Character || s.Runtime != before.Runtime || s.SelectionEpoch != before.SelectionEpoch
                || s.MpBefore != replay || s.MaxMp != before.MaxMp)
                throw new InvalidDataException("source_idle_audit_interval_write_chain");
            replay = s.MpAfter;
        }
        if (before.Character != after.Character || before.Runtime != after.Runtime
            || before.SelectionEpoch != after.SelectionEpoch || after.Credits - before.Credits != observed
            || after.Mp != before.Mp + observed || replay != after.Mp || after.MaxMp != before.MaxMp)
            throw new InvalidDataException("source_idle_audit_zero_additional_debit_failed");
    }
    // Place the one real persisted accepted debit between actual ordered heartbeat
    // samples. No guessed timing, tolerance, fabricated credit, or extra debit.
    internal static void RequireExactlyOneAcceptedDebit(Mark before, Mark after, IReadOnlyList<Sample> actual,
        int receiptBefore, int receiptAfter, int cost)
    {
        if (cost < 0 || receiptAfter != receiptBefore - cost || before.Character != after.Character
            || before.Runtime != after.Runtime || before.SelectionEpoch != after.SelectionEpoch
            || before.MaxMp != after.MaxMp || actual.Any(s => s.Character != before.Character
                || s.Runtime != before.Runtime || s.SelectionEpoch != before.SelectionEpoch || s.MaxMp != before.MaxMp))
            throw new InvalidDataException("source_idle_audit_debit_identity_or_cost");
        long credit = actual.Sum(s => (long)s.NetCredit);
        if (after.Credits - before.Credits != credit || after.Mp != before.Mp + credit - cost)
            throw new InvalidDataException("source_idle_audit_debit_net");
        bool matched = false;
        for (int split = 0; split <= actual.Count; split++)
        {
            int running = before.Mp; bool valid = true;
            for (int i = 0; i <= actual.Count; i++)
            {
                if (i == split)
                {
                    if (running != receiptBefore) { valid = false; break; }
                    running = receiptAfter;
                }
                if (i == actual.Count) break;
                if (actual[i].MpBefore != running) { valid = false; break; }
                running = actual[i].MpAfter;
            }
            if (valid && running == after.Mp) { matched = true; break; }
        }
        if (!matched) throw new InvalidDataException("source_idle_audit_debit_not_placeable_in_actual_write_chain");
    }
}
