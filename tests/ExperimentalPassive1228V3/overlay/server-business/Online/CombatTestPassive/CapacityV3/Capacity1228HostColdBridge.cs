using Jianxia2.BusinessScripts;
using System.Collections.ObjectModel;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

internal sealed record Capacity1228CloseInputReserve(uint Owner,long SourceBytes,long WholeBytes);
internal sealed class Capacity1228HostMeasured
{
    internal CapacityMeasuredTicket Pure{get;}
    internal ReadOnlyCollection<Capacity1228CloseInputReserve> SourceInputs{get;}
    private Capacity1228HostMeasured(CapacityMeasuredTicket pure,Capacity1228CloseInputReserve[] sourceInputs)
    {Pure=pure;SourceInputs=Array.AsReadOnly(sourceInputs);}
    internal static Capacity1228HostMeasured Capture(ReadOnlyMemory<byte> actual,bool candidate=false)
    {
        byte[] copy=actual.ToArray();var provider=new Capacity1228HostLegacyReservations(candidate);
        var pure=candidate?CapacityMeasuredTicket.CaptureCandidate(copy,provider):CapacityMeasuredTicket.Capture(copy,provider);
        var snapshot=Capacity1228HostSnapshotCodec.DecodeExact(copy,candidate);List<Capacity1228CloseInputReserve> added=[];
        foreach(var (id,owner) in snapshot.Capacity1228World!.Owners)
        {
            bool closed=owner.Source.Close is not null;
            // The once-only CloseInput is part of the sealed prefix. After it is
            // stored it NEVER grows or changes during session/return operations.
            long source=closed?0:CloseInputMaximumSourceGrowth;
            long whole=closed?0:CloseInputMaximumWholeGrowth;
            added.Add(new(id,Math.Max(0,source),Math.Max(0,whole)));
        }
        return new(pure,added.ToArray());
    }
    internal CapacityCause Reasons()
    {
        var reasons=Pure.Reasons();long whole=checked(Pure.WholeBytes+Pure.LegacyAndHeaderReserve+Pure.Reserves.Sum(x=>x.Bytes.Whole));
        foreach(var extra in SourceInputs)
        {
            var usage=Pure.Owners.Single(x=>x.Owner==extra.Owner);var suffix=Pure.Reserves.Single(x=>x.Owner==extra.Owner);
            if(checked(usage.Bytes.Source+suffix.Bytes.Source+extra.SourceBytes)>Capacity1228ByteBudget.SourceLimit)reasons|=CapacityCause.SourceBytes;
            whole=checked(whole+extra.WholeBytes);
        }
        if(whole>Capacity1228ByteBudget.WholeLimit)reasons|=CapacityCause.WholeBytes;return reasons;
    }
    internal bool Protected=>Reasons()==0;
    internal static CapacityDecision Evaluate(Capacity1228HostMeasured saved,Capacity1228HostMeasured candidate,ReadOnlySpan<byte> actualSaved,uint? owner)
    {
        Capacity1228Continuation.Need(saved.Protected,"host_all_owner_source_reservation");
        var original=CapacityMeasuredTicket.Evaluate(saved.Pure,candidate.Pure,actualSaved,owner);
        var reasons=original.Reasons|candidate.Reasons();
        if(reasons==0)return new(CapacityDecisionKind.Fit,0);
        if(owner is null)return new(CapacityDecisionKind.RejectNoReservation,reasons);
        Capacity1228Continuation.Need(!saved.Pure.Owners.Single(x=>x.Owner==owner.Value).Closed,"host_already_closed_admission");
        return new(CapacityDecisionKind.CloseCurrent,reasons);
    }
    // This separately registered new source field is NOT part of pure68's
    // three-tail proof. A size-only upper tree uses the very same serializer.
    private static readonly Capacity1228CloseInput MaximumInput=BuildMaximumInput();
    internal static readonly long CloseInputMaximumSourceGrowth=checked(Capacity1228ByteBudget.Encode(MaximumInput).Length+14);
    internal static readonly long CloseInputMaximumWholeGrowth=checked(Capacity1228ByteBudget.AtDepth(MaximumInput,6)+28);
    private static Capacity1228CloseInput BuildMaximumInput()
    {
        const string alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";
        char maximum=alphabet.OrderByDescending(c=>JsonSerializer.SerializeToUtf8Bytes(c.ToString(),Capacity1228ByteBudget.Persisted).Length).First();
        int base64=checked(((StoredCapacity1228HostModel.MaximumWirePayload+2)/3)*4);
        // Saturated measurement tree only: it is never accepted as a fact.
        return new(1,new('f',64),long.MaxValue,long.MaxValue,long.MaxValue,"accepted-request",int.MaxValue,int.MaxValue,ushort.MaxValue,new(maximum,base64),new('f',64),long.MaxValue);
    }
}
internal sealed class Capacity1228HostColdBridge
{
    private readonly CombatTestCombatService combat;private readonly AdventureMapCatalog maps;
    internal Capacity1228HostColdBridge(CombatTestCombatService combat,AdventureMapCatalog maps){this.combat=combat;this.maps=maps;}
    internal IReadOnlyDictionary<uint,Capacity1228HostVerifiedOwner> Validate(OnlineState snapshot)
    {
        BusinessStore.Validate(snapshot);string before=PreparedWholeTransition.Fingerprint(snapshot);
        Dictionary<uint,Capacity1228HostVerifiedOwner> owners=[];
        foreach(var id in snapshot.CombatTestWorld!.Players.Keys)
        {
            if(snapshot.Capacity1228World!.Owners.ContainsKey(id))
            {
                var cursor=new Capacity1228HostHpCursor(snapshot,id,maps);
                var actual=combat.ValidateWithHpCursor(snapshot,id,cursor);
                Capacity1228Continuation.Need(ReferenceEquals(actual,cursor),"host_original_cursor_return");
                cursor.CombatValidationCompleted();owners.Add(id,cursor.ReadFinal());
            }
            else _=combat.ValidateWithHpCursor(snapshot,id,null);
        }
        RequireProtectedEncoding(snapshot);
        Capacity1228Continuation.Need(before==PreparedWholeTransition.Fingerprint(snapshot),"cold_validation_mutated_snapshot");
        return new ReadOnlyDictionary<uint,Capacity1228HostVerifiedOwner>(owners);
    }
    internal OnlineState ReadFile(string path)
    {
        var exact=BoundedFile.Read(path,Capacity1228ByteBudget.WholeLimit);var state=Capacity1228HostSnapshotCodec.DecodeExact(exact);
        _=Validate(state);return state;
    }
    internal static Capacity1228HostMeasured RequireProtectedEncoding(OnlineState snapshot)
    {
        var exact=Capacity1228HostSnapshotCodec.EncodeExact(snapshot);var measured=Capacity1228HostMeasured.Capture(exact);
        Capacity1228Continuation.Need(measured.Protected,"host_persisted_terminal_reservations");return measured;
    }
    // Installing this bridge enables strict persistence validation only. It does
    // not install gameplay mutation hooks, a CLI flag or a client capability.
    internal void InstallValidation(BusinessStore store)
    {
        _=Validate(store.State);store.ValidatePassive1228Extra=state=>{_=Validate(state);};
    }
}
