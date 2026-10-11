using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// Stored beside the original gameplay snapshot, never in a separately committed
// sidecar. These are storage records; Source and Window still require the concrete
// Host projector and the original combat ledger before a snapshot can be written.
internal sealed class StoredPassive1228World
{
    [JsonRequired] public int SchemaVersion { get; set; } = 2;
    [JsonRequired] public string PolicyId { get; set; } = CombatTestPassive1228Journal.WorldPolicy;
    [JsonRequired] public string WorldId { get; set; } = "";
    [JsonRequired] public long CreatedUnixMs { get; set; }
    [JsonRequired] public long CommitRevision { get; set; } = 1;
    [JsonRequired] public long AcceptedFrame { get; set; }
    [JsonRequired] public Dictionary<uint,StoredPassive1228Owner> Owners { get; set; } = [];
}
internal sealed class StoredPassive1228Owner
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public StoredPassive1228HostSourceLedger Source { get; set; } = null!;
    [JsonRequired] public StoredPassive1228AuthorityWindow Window { get; set; } = null!;
    [JsonRequired] public StoredCombatTestPassive1228Journal Journal { get; set; } = null!;
}
internal static class Passive1228StoredWorld
{
    internal const string OnlineMode = "gs-business-lua55-online-passive1228-v2";
    internal const int MaximumBytes = 4*1024*1024, MaximumOwners = 32;
    internal static void ValidateRawSnapshot(JsonElement root)
    {
        Unique(root);
        Need(root.ValueKind==JsonValueKind.Object,"raw_root");
        Need(root.TryGetProperty("Passive1228World",out var world)&&world.ValueKind==JsonValueKind.Object,"raw_world");
        Need(Encoding.UTF8.GetByteCount(world.GetRawText())<=MaximumBytes,"raw_world_byte_budget");
        Need(world.TryGetProperty("Owners",out var owners)&&owners.ValueKind==JsonValueKind.Object,"raw_owners");
        Need(owners.EnumerateObject().Count()<=MaximumOwners,"raw_owner_budget");
        foreach(var owner in owners.EnumerateObject())
        {
            var held=owner.Value;
            Need(held.ValueKind==JsonValueKind.Object,"raw_owner");
            Need(held.TryGetProperty("Source",out var source),"raw_source_field");
            Need(held.TryGetProperty("Window",out var window),"raw_window_field");
            Need(held.TryGetProperty("Journal",out var journal),"raw_journal_field");
            Passive1228HostSourceLedger.ReadBounded(CompactRawTokens(source));
            Passive1228AuthorityWindow.ReadBounded(CompactRawTokens(window));
            CombatTestPassive1228Journal.ReadBounded(CompactRawTokens(journal));
        }
        Need(Encoding.UTF8.GetByteCount(world.GetRawText())<=MaximumBytes,"raw_world_byte_budget");
    }
    // The complete v2 UTF8 buffer is already bounded and parsed. Remove only
    // JSON whitespace outside strings; retain exact scalar tokens, property order,
    // escapes and duplicate keys. No dictionary or typed DTO round-trip occurs.
    internal static byte[] CompactRawTokens(JsonElement element)
    {
        byte[] raw=Encoding.UTF8.GetBytes(element.GetRawText());int used=0;
        bool quoted=false,escaped=false;
        foreach(byte value in raw)
        {
            if(quoted)
            {
                raw[used++]=value;
                if(escaped)escaped=false;
                else if(value==92)escaped=true;
                else if(value==34)quoted=false;
            }
            else if(value is not(32 or 9 or 10 or 13))
            {raw[used++]=value;if(value==34)quoted=true;}
        }
        Need(!quoted&&!escaped,"raw_token_boundary");return raw.AsSpan(0,used).ToArray();
    }
    private static void Unique(JsonElement element)
    {
        if(element.ValueKind==JsonValueKind.Object)
        {
            HashSet<string> keys=new(StringComparer.Ordinal);
            foreach(var property in element.EnumerateObject())
            {Need(keys.Add(property.Name),"raw_duplicate_key");Unique(property.Value);}
        }
        else if(element.ValueKind==JsonValueKind.Array)
            foreach(var child in element.EnumerateArray())Unique(child);
    }
    internal static void ValidateEnvelope(OnlineState state)
    {
        var w=state.Passive1228World;
        if(w is null)
        {Need(state.Mode==BusinessStore.Mode&&state.Version==1,"v1_envelope");return;}
        Need(state.Mode==OnlineMode&&state.Version==2&&state.CombatTestWorld is not null,"v2_envelope");
        Need(w.SchemaVersion==2&&w.PolicyId==CombatTestPassive1228Journal.WorldPolicy&&
            Passive1228AuthorityWindow.Hex(w.WorldId,32)&&w.WorldId==state.CombatTestWorld.WorldId&&
            w.CreatedUnixMs==state.CombatTestWorld.CreatedUnixMs&&w.CreatedUnixMs>=0&&
            w.CommitRevision>0&&w.CommitRevision<long.MaxValue-1&&w.AcceptedFrame>=0&&
            w.AcceptedFrame<int.MaxValue-SelectedPassive1228.PeriodFrames&&
            w.Owners is not null&&w.Owners.Count<=MaximumOwners,"world_header");
        foreach(var (id,held) in w.Owners)
        {
            Need(held is not null&&held.CharacterId==id&&id>0&&held.Generation>0&&
                state.AdventurePlayers.TryGetValue(id,out var player)&&player.CharacterGeneration==held.Generation&&
                state.Gameplay.Actors.TryGetValue(id,out var actor)&&actor.Generation==held.Generation&&
                state.CombatTestWorld.Players.ContainsKey(id)&&held.Source is not null&&held.Window is not null&&held.Journal is not null,
                "owner_membership");
            var source=Passive1228HostSourceLedger.ReadBounded(Passive1228HostSourceLedger.Encode(held.Source));
            var window=Passive1228AuthorityWindow.ReadBounded(Passive1228AuthorityWindow.EncodeCandidate(held.Window));
            var journal=CombatTestPassive1228Journal.ReadBounded(JsonSerializer.SerializeToUtf8Bytes(held.Journal));
            Need(source.Initial.Context.Owner==new PassiveOwner(id,held.Generation)&&
                window.Initial.PassiveContext==source.Initial.Context&&journal.InitialContext==source.Initial.Context&&
                source.WindowId==window.WindowId&&source.InitialCommitRevision==window.Initial.CommitRevision&&
                source.InitialAcceptedFrame==window.Initial.AcceptedFrame&&journal.InitialAcceptedFrame==source.InitialAcceptedFrame&&
                window.Initial.SourceOrdinal==0&&window.Final.SourceOrdinal==source.Records.Count&&
                window.Final.CommitRevision<=w.CommitRevision&&window.Final.AcceptedFrame<=w.AcceptedFrame,
                "owner_window_identity");
            var last=source.Records.Count==0?null:source.Records[^1];
            Need(window.Final.CommitRevision==(last?.CommitRevision??source.InitialCommitRevision)&&
                window.Final.AcceptedFrame==(last?.AcceptedFrame??source.InitialAcceptedFrame)&&
                window.Final.HostContext==(last?.After??source.Initial),"source_final_anchor");
        }
        Need(JsonSerializer.SerializeToUtf8Bytes(w,BusinessStore.Json).Length<=MaximumBytes,"world_byte_budget");
    }
    private static void Need([DoesNotReturnIf(false)]bool okay,string code)
    {if(!okay)throw new InvalidDataException("passive1228_snapshot_"+code);}
}
