using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// The pure measurement ticket binds real encoded buffers, not caller-reported
// byte/count values or a caller-provided "reservation exists" boolean. It does
// not replace semantic Host replay, authorization, ownership or commit fences.
internal sealed record CapacityBudgetOwnerIdentity(int Generation,string WindowId);
internal sealed record CapacityLegacyReserve(uint Owner,string Kind,long Bytes);
internal sealed record CapacityLegacyObligations(string SnapshotSha256,IReadOnlyList<CapacityLegacyReserve> Items);
internal interface ICapacity1228LegacyReservations
{
    // Concrete Host implementation must recompute old subsystem obligations from
    // this exact snapshot. Pure tests use a fixed independent synthetic provider.
    CapacityLegacyObligations ReadOtherObligations(ReadOnlyMemory<byte> exactSnapshot);
}
internal sealed class CapacityMeasuredTicket
{
    internal const string RuntimeMode="gs-business-lua55-online-passive1228-v3";
    internal const string StoragePolicy="new-isolated-passive1228-dual-capacity-v3";
    internal string SnapshotSha256{get;}
    internal ReadOnlyCollection<CapacityOwnerUsage> Owners{get;}
    internal ReadOnlyCollection<CapacityReserve> Reserves{get;}
    internal ReadOnlyDictionary<uint,CapacityBudgetOwnerIdentity> Identities{get;}
    internal long WholeBytes{get;}
    internal long LegacyAndHeaderReserve{get;}
    private CapacityMeasuredTicket(string sha,CapacityOwnerUsage[] owners,CapacityReserve[] reserves,Dictionary<uint,CapacityBudgetOwnerIdentity> identities,long bytes,long legacy)
    {SnapshotSha256=sha;Owners=Array.AsReadOnly(owners);Reserves=Array.AsReadOnly(reserves);Identities=new(identities);WholeBytes=bytes;LegacyAndHeaderReserve=legacy;}
    internal static CapacityMeasuredTicket Capture(ReadOnlyMemory<byte> exactPersisted,ICapacity1228LegacyReservations legacy)=>CaptureCore(exactPersisted,legacy,false);
    internal static CapacityMeasuredTicket CaptureCandidate(ReadOnlyMemory<byte> privateCandidate,ICapacity1228LegacyReservations legacy)=>CaptureCore(privateCandidate,legacy,true);
    private static CapacityMeasuredTicket CaptureCore(ReadOnlyMemory<byte> exactPersisted,ICapacity1228LegacyReservations legacy,bool candidate)
    {
        ArgumentNullException.ThrowIfNull(legacy);
        // Private working candidates may be measured above the write cap so the
        // decision can trigger safe closure. This is NOT a larger save/read cap.
        Need(exactPersisted.Length>0&&exactPersisted.Length<=(candidate?8*1024*1024:Capacity1228ByteBudget.WholeLimit),"working_buffer_bound");
        byte[] copy=exactPersisted.ToArray();string sha=Digest(copy);using var doc=JsonDocument.Parse(copy);var root=doc.RootElement;Capacity1228ByteBudget.Unique(root);
        Need(root.GetProperty("Version").GetInt32()==3&&root.GetProperty("Mode").GetString()==RuntimeMode,"whole_generation");
        var world=root.GetProperty("Passive1228World");
        Need(world.GetProperty("SchemaVersion").GetInt32()==3&&world.GetProperty("PolicyId").GetString()==StoragePolicy,"world_generation");
        long header=checked(HeaderGrowth(world,"CommitRevision",positive:true)+HeaderGrowth(world,"AcceptedFrame",positive:false));
        var rows=world.GetProperty("Owners");Need(rows.ValueKind==JsonValueKind.Object&&rows.EnumerateObject().Count()<=32,"owners");
        List<CapacityOwnerUsage> owners=[];List<CapacityReserve> reserves=[];Dictionary<uint,CapacityBudgetOwnerIdentity> identities=[];
        foreach(var row in rows.EnumerateObject())
        {
            Need(uint.TryParse(row.Name,NumberStyles.None,CultureInfo.InvariantCulture,out uint id)&&id>0&&row.Name==id.ToString(CultureInfo.InvariantCulture),"owner_key");
            var value=row.Value;Need(value.GetProperty("CharacterId").GetUInt32()==id&&value.GetProperty("Generation").GetInt32()>0,"owner_identity");
            CapacitySegment Segment(string name)=>Capacity1228ByteBudget.ReadExact<CapacitySegment>(
                Capacity1228ByteBudget.CompactTokens(System.Text.Encoding.UTF8.GetBytes(value.GetProperty(name).GetRawText())),Capacity1228ByteBudget.WholeLimit);
            var journal=Segment("Journal");var source=Segment("Source");var window=Segment("Window");
            string windowId=source.Prefix.GetProperty("WindowId").GetString()??"";
            Need(Capacity1228Continuation.Hex(windowId,32),"source_window_identity");
            identities.Add(id,new(value.GetProperty("Generation").GetInt32(),windowId));
            bool closed=journal.Close is not null;bool moving;int map;
            if(closed)_=Capacity1228ByteBudget.VerifySealReferences(journal,source,window);
            if(journal.ReturnTail is{} tail){moving=tail.After.Movement.Moving;map=tail.After.Context.Map;}
            else if(journal.Close is{} close){moving=close.After.Movement.Moving;map=close.After.Context.Map;}
            else
            {
                var records=source.Prefix.GetProperty("Records");var last=records.GetArrayLength()==0?source.Prefix.GetProperty("Initial"):records[records.GetArrayLength()-1].GetProperty("After");
                moving=last.GetProperty("Movement").GetProperty("Moving").GetBoolean();map=last.GetProperty("Context").GetProperty("Map").GetInt32();
            }
            Need((map is 100 or 105)&&(!closed||!moving),"phase_map_movement");
            owners.Add(Capacity1228ByteBudget.Measure(id,journal,source,window,moving,closed));
            var reserve=Capacity1228ByteBudget.MaximumSuffix(id,moving,closed,map==100,currentSession:journal.LatestSession);
            // Original CombatTestWorld return storage is a separate physical
            // occurrence; it must appear exactly once in the legacy list below.
            reserves.Add(reserve);
        }
        var obligations=legacy.ReadOtherObligations(copy);Need(Digest(copy)==sha,"legacy_source_mutated_buffer");Need(obligations.SnapshotSha256==sha&&obligations.Items is not null&&obligations.Items.Count<=256,"legacy_snapshot_identity");
        HashSet<(uint,string)> seen=[];long other=header;
        foreach(var x in obligations.Items)
        {
            Need(x.Bytes>=0&&x.Bytes<=Capacity1228ByteBudget.WholeLimit&&x.Kind is "combat-return" or "other-existing"&&seen.Add((x.Owner,x.Kind)),"legacy_reserve_shape");
            if(x.Kind=="combat-return")Need(x.Owner>0&&x.Bytes==16*1024,"original_return_reserve_once");
            other=checked(other+x.Bytes);
        }
        // Every actual map105 combat player must retain the original reserve,
        // including closed owners and combat players with no passive selection.
        var combatPlayers=root.GetProperty("CombatTestWorld").GetProperty("Players");
        var adventure=root.GetProperty("AdventurePlayers");HashSet<uint> field=[];
        foreach(var player in combatPlayers.EnumerateObject())
        {
            uint id=uint.Parse(player.Name,CultureInfo.InvariantCulture);
            if(adventure.GetProperty(player.Name).GetProperty("Position").GetProperty("Map").GetInt32()==105)field.Add(id);
        }
        Need(obligations.Items.Where(x=>x.Kind=="combat-return").Select(x=>x.Owner).ToHashSet().SetEquals(field),"all_original_returns_reserved");
        return new(sha,owners.ToArray(),reserves.ToArray(),identities,copy.Length,other);
    }
    internal bool Protected=>Reasons()==0;
    internal CapacityCause Reasons()
    {
        CapacityCause reasons=0;long total=checked(WholeBytes+LegacyAndHeaderReserve);
        foreach(var owner in Owners)
        {
            var r=Reserves.Single(x=>x.Owner==owner.Owner);
            if(checked((long)owner.Counts.Journal+r.Counts.Journal)>256||checked((long)owner.Counts.Source+r.Counts.Source)>512||
                checked((long)owner.Counts.Window+r.Counts.Window)>512||!owner.Closed&&(owner.Counts.Journal>252||owner.Moving&&owner.Counts.Journal>=252))reasons|=CapacityCause.Count;
            if(checked(owner.Bytes.Journal+r.Bytes.Journal)>Capacity1228ByteBudget.JournalLimit)reasons|=CapacityCause.JournalBytes;
            if(checked(owner.Bytes.Source+r.Bytes.Source)>Capacity1228ByteBudget.SourceLimit)reasons|=CapacityCause.SourceBytes;
            if(checked(owner.Bytes.Window+r.Bytes.Window)>Capacity1228ByteBudget.WindowLimit)reasons|=CapacityCause.WindowBytes;
            total=checked(total+r.Bytes.Whole);
        }
        if(total>Capacity1228ByteBudget.WholeLimit)reasons|=CapacityCause.WholeBytes;return reasons;
    }
    internal static CapacityDecision Evaluate(CapacityMeasuredTicket saved,CapacityMeasuredTicket candidate,
        ReadOnlySpan<byte> actualCurrentSaved,uint? currentOwner)
    {
        Need(saved.SnapshotSha256==Digest(actualCurrentSaved)&&saved.Protected,"current_saved_reserve");
        Need(saved.Identities.All(x=>candidate.Identities.TryGetValue(x.Key,out var next)&&next==x.Value),"no_owner_window_removal_or_replacement");
        if(currentOwner is uint id)Need(saved.Owners.Any(x=>x.Owner==id)&&candidate.Owners.Any(x=>x.Owner==id),"current_saved_owner");
        var reason=candidate.Reasons();if(reason==0)return new(CapacityDecisionKind.Fit,0);
        // Global account/other-owner admissions may refuse, never choose another
        // owner's close permission. Actual close must itself be measured/validated.
        if(currentOwner is null)return new(CapacityDecisionKind.RejectNoReservation,reason);
        Need(!saved.Owners.Single(x=>x.Owner==currentOwner.Value).Closed,"already_closed_admission");
        return new(CapacityDecisionKind.CloseCurrent,reason);
    }
    private static int HeaderGrowth(JsonElement world,string key,bool positive)
    {var x=world.GetProperty(key);long value=x.GetInt64();Need(value>=(positive?1:0)&&value<long.MaxValue-2&&x.GetRawText()==value.ToString(CultureInfo.InvariantCulture),"header_integer");return checked(19-x.GetRawText().Length);}
    internal static string Digest(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool okay,string code)
    {if(!okay)throw new InvalidDataException("capacity_ticket_"+code);}
}
