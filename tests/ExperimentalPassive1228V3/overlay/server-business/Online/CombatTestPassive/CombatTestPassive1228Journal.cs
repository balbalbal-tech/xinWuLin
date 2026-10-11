using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// NEW data/replay boundary only. The production Host adapter must implement the
// authority interface by recomputing actual Saved command/movement/session facts.
// No caller-supplied boolean, timestamp, HP or weapon DTO grants authority here.
internal interface ICombatTestPassive1228ReplayAuthority
{
    PassiveContext ReadInitialCanonicalContext();
    long ReadInitialSavedAcceptedFrame();
    long ReadFinalSavedAcceptedFrame();
    void ValidateSavedNpcSelection(PassiveEntry selection);
    PassiveContext ReplaySavedBoundary(PassiveEntry boundary);
    PassiveContext ReadFinalCanonicalContext();
    // Must prove the independently Saved source window was fully consumed.
    // It cannot derive expected completeness by simply counting these same entries.
    void CompleteSavedReplay(IReadOnlyList<PassiveEntry> entries,PassiveState finalState);
}
internal sealed record StoredCombatTestPassive1228Journal
{
    [JsonRequired] public int SchemaVersion { get; init; }
    [JsonRequired] public string WorldPolicyId { get; init; } = "";
    [JsonRequired] public string PolicyId { get; init; } = "";
    [JsonRequired] public string SourceLuaSha256 { get; init; } = "";
    [JsonRequired] public string SkillCatalogSha256 { get; init; } = "";
    [JsonRequired] public long InitialAcceptedFrame { get; init; }
    [JsonRequired] public PassiveContext InitialContext { get; init; } = null!;
    [JsonRequired] public List<PassiveEntry> Entries { get; init; } = [];
    [JsonRequired] public string FinalStateSha256 { get; init; } = "";
}
internal static class CombatTestPassive1228Journal
{
    internal const int SchemaVersion=2,MaximumBytes=256*1024;
    internal const string WorldPolicy="new-isolated-combat-test-passive1228-v2";
    internal const string CatalogSha256="866cfb0c38432639aad28a1ed7afb10a82754fa82be2fba8e49312af5bb14f3e";
    private static readonly JsonSerializerOptions Json=new()
    {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false};
    internal static StoredCombatTestPassive1228Journal CreateFresh(PassiveContext canonical,long acceptedFrame)
    {
        var initial=SelectedPassive1228.Begin(canonical,acceptedFrame);
        return new(){SchemaVersion=SchemaVersion,WorldPolicyId=WorldPolicy,PolicyId=SelectedPassive1228.PolicyId,
            SourceLuaSha256=SelectedPassive1228.SourceLuaSha256,SkillCatalogSha256=CatalogSha256,
            InitialAcceptedFrame=acceptedFrame,InitialContext=canonical,FinalStateSha256=SelectedPassive1228.Digest(initial)};
    }
    internal static StoredCombatTestPassive1228Journal ReadBounded(ReadOnlySpan<byte> bytes)
    {
        Need(bytes.Length is >0 and <=MaximumBytes,"journal_bytes");
        // This model is storage-only: a malformed/mixed or duplicate-key save is
        // rejected before it can select a version or construct a runtime policy.
        byte[] owned=bytes.ToArray();
        try
        {
            _=new UTF8Encoding(false,true).GetString(owned);
            using var doc=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=64,CommentHandling=JsonCommentHandling.Disallow,AllowTrailingCommas=false});
            UniqueProperties(doc.RootElement);
            var journal=JsonSerializer.Deserialize<StoredCombatTestPassive1228Journal>(owned,Json)??throw Bad("journal_null");
            ValidateHeader(journal);
            using var canonical=JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(journal,Json));
            SameShape(doc.RootElement,canonical.RootElement);return journal;
        }
        catch(JsonException e){throw Bad("journal_json",e);}
        catch(DecoderFallbackException e){throw Bad("journal_utf8",e);}
    }
    internal static PassiveState Replay(StoredCombatTestPassive1228Journal journal,ICombatTestPassive1228ReplayAuthority authority)
    {
        ArgumentNullException.ThrowIfNull(authority);ValidateHeader(journal);
        Need(authority.ReadInitialCanonicalContext()==journal.InitialContext,"initial_canonical_mismatch");
        long savedThrough=authority.ReadFinalSavedAcceptedFrame();
        Need(authority.ReadInitialSavedAcceptedFrame()==journal.InitialAcceptedFrame&&savedThrough>=journal.InitialAcceptedFrame&&
            savedThrough<long.MaxValue-SelectedPassive1228.PeriodFrames,"saved_clock_identity");
        PassiveState state=SelectedPassive1228.Begin(journal.InitialContext,journal.InitialAcceptedFrame);
        foreach(var entry in journal.Entries)
        {
            Need(entry is not null&&entry.Frame<=savedThrough,"entry_exceeds_saved_clock");
            if(entry.Kind=="select")authority.ValidateSavedNpcSelection(entry);
            PassiveContext? actualBoundary=null;
            if(entry.Kind=="boundary")
            {
                actualBoundary=authority.ReplaySavedBoundary(entry);
                Need(entry.Boundary is not null&&entry.Boundary.After==actualBoundary,"external_boundary_canonical_mismatch");
            }
            state=SelectedPassive1228.Replay(state,[entry],boundary=>
                actualBoundary is not null&&boundary.Before==state.Context&&boundary.After==actualBoundary);
        }
        Need(SelectedPassive1228.Digest(state)==journal.FinalStateSha256,"final_digest");
        Need(state.Context==authority.ReadFinalCanonicalContext(),"final_canonical_mismatch");
        Need(state.Retired||!state.Context.Online||savedThrough<SelectedPassive1228.NextTickFrame(state),"unrecorded_due_saved_cycle");
        authority.CompleteSavedReplay(journal.Entries,state);
        return state;
    }
    internal static StoredCombatTestPassive1228Journal Append(StoredCombatTestPassive1228Journal before,
        PassiveState prior,PassiveProposal proposal,ICombatTestPassive1228ReplayAuthority authority)
    {
        ValidateHeader(before);
        Need(SelectedPassive1228.Digest(prior)==before.FinalStateSha256,"append_prior_digest");
        if(proposal.Replay)
        {Need(proposal.Entry is null&&proposal.State==prior,"replay_changed_state");
            Need(Replay(before,authority)==prior,"replay_noop_saved_authority");return before;}
        Need(proposal.Entry is not null&&proposal.Entry.Sequence==before.Entries.Count+1&&
            proposal.Entry.BeforeDigest==before.FinalStateSha256&&proposal.Entry.AfterDigest==SelectedPassive1228.Digest(proposal.State),"append_entry_identity");
        var next=before with{Entries=[..before.Entries,proposal.Entry!],FinalStateSha256=proposal.Entry!.AfterDigest};
        ValidateHeader(next);Need(JsonSerializer.SerializeToUtf8Bytes(next,Json).Length<=MaximumBytes,"journal_capacity_bytes");
        Need(Replay(next,authority)==proposal.State,"append_recomputed_state");return next;
    }
    internal static void ValidateSaveMode(int onlineVersion,string worldPolicy,bool explicitV2Enabled,bool freshEmptyWorld,
        bool enablingNewWorld)
    {
        if(enablingNewWorld)
        {Need(explicitV2Enabled&&freshEmptyWorld&&onlineVersion==2&&worldPolicy==WorldPolicy,"explicit_fresh_v2_required");return;}
        if(onlineVersion==1)
        {Need(!explicitV2Enabled&&worldPolicy=="new-isolated-combat-test-v1","v1_upgrade_or_mixed_version");return;}
        Need(onlineVersion==2&&explicitV2Enabled&&worldPolicy==WorldPolicy,"v2_mode_or_mixed_version");
    }
    private static void ValidateHeader(StoredCombatTestPassive1228Journal journal)
    {
        Need(journal is not null&&journal.SchemaVersion==SchemaVersion&&journal.WorldPolicyId==WorldPolicy&&
            journal.PolicyId==SelectedPassive1228.PolicyId&&journal.SourceLuaSha256==SelectedPassive1228.SourceLuaSha256&&
            journal.SkillCatalogSha256==CatalogSha256,"journal_version_or_source_identity");
        Need(journal.InitialContext is not null&&journal.Entries is not null&&journal.Entries.Count<=SelectedPassive1228.MaximumEntries&&
            journal.FinalStateSha256 is {Length:64}&&journal.FinalStateSha256.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c)),"journal_shape");
        _=SelectedPassive1228.Begin(journal.InitialContext,journal.InitialAcceptedFrame);
    }
    private static void SameShape(JsonElement actual,JsonElement canonical)
    {
        Need(actual.ValueKind==canonical.ValueKind,"field_kind");
        if(canonical.ValueKind==JsonValueKind.Object)
        {
            var expected=canonical.EnumerateObject().ToArray();
            Need(actual.EnumerateObject().Count()==expected.Length,"missing_record_field");
            foreach(var property in expected)
            {Need(actual.TryGetProperty(property.Name,out var value),"missing_record_field");SameShape(value,property.Value);}
        }
        else if(canonical.ValueKind==JsonValueKind.Array)
        {Need(actual.GetArrayLength()==canonical.GetArrayLength(),"array_shape");for(int i=0;i<actual.GetArrayLength();i++)SameShape(actual[i],canonical[i]);}
    }
    private static void UniqueProperties(JsonElement element)
    {
        if(element.ValueKind==JsonValueKind.Object)
        {HashSet<string> keys=new(StringComparer.Ordinal);foreach(var property in element.EnumerateObject()){Need(keys.Add(property.Name),"duplicate_property");UniqueProperties(property.Value);}}
        else if(element.ValueKind==JsonValueKind.Array)foreach(var item in element.EnumerateArray())UniqueProperties(item);
    }
    private static void Need([DoesNotReturnIf(false)] bool value,string code){if(!value)throw Bad(code);}
    private static InvalidDataException Bad(string code,Exception? cause=null)=>new("combat_test_passive_v2_"+code,cause);
}
