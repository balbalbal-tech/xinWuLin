using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.CombatTestPassive;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

internal sealed record CapacityCounts(int Journal,int Source,int Window);
internal sealed record CapacityBytes(long Journal,long Source,long Window,long Whole);
internal sealed record CapacityOwnerUsage(uint Owner,CapacityCounts Counts,CapacityBytes Bytes,bool Moving,bool Closed);
internal sealed record CapacityReserve(uint Owner,CapacityCounts Counts,CapacityBytes Bytes,bool IncludesOriginalReturn);
internal enum CapacityDecisionKind { Fit, CloseCurrent, RejectNoReservation }
internal sealed record CapacityDecision(CapacityDecisionKind Kind,CapacityCause Reasons);
// Size-only envelope. Prefix bytes are actual serializer output. Terminal pieces
// remain counted INSIDE each old nested cap, even when stored in distinct slots.
internal sealed record CapacitySegment(int SchemaVersion,string PolicyId,JsonElement Prefix,
    CapacityCloseFact? Close,CapacityReturnFact? ReturnTail,ClosedSessionFact? LatestSession);
internal static class Capacity1228ByteBudget
{
    internal const int JournalLimit=256*1024,SourceLimit=768*1024,WindowLimit=512*1024,WholeLimit=4*1024*1024;
    internal const int MaximumOwners=32,MaximumFacts=512,MaximumEntries=256,NormalEntries=252;
    internal static readonly JsonSerializerOptions Compact=new(){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    internal static readonly JsonSerializerOptions Persisted=new(Compact){WriteIndented=true};
    internal static byte[] Encode<T>(T value,bool persisted=false)=>JsonSerializer.SerializeToUtf8Bytes(value,persisted?Persisted:Compact);
    // A seal ends THROUGH Close. Mutable continuation slots are explicitly null.
    // This computes bytes only; authentic prefix replay and Close provenance stay mandatory.
    internal static SealedIdentity ComputeSeal(CapacitySegment journal,CapacitySegment source,CapacitySegment window)
    {
        Need(journal.SchemaVersion==3&&source.SchemaVersion==2&&window.SchemaVersion==2&&
            new[]{journal,source,window}.All(x=>x.PolicyId==Capacity1228Continuation.PolicyId)&&journal.Close is not null&&
            Capacity1228Continuation.Same(journal.Close,source.Close)&&Capacity1228Continuation.Same(journal.Close,window.Close),"seal_segment_shape");
        string Digest(CapacitySegment value)
        {
            Unique(value.Prefix);
            byte[] exact=Encode(value with{ReturnTail=null,LatestSession=null});
            return Convert.ToHexString(SHA256.HashData(exact)).ToLowerInvariant();
        }
        return new(Digest(source),Digest(window),Digest(journal));
    }
    internal static SealedIdentity VerifySealReferences(CapacitySegment journal,CapacitySegment source,CapacitySegment window)
    {
        var seal=ComputeSeal(journal,source,window);
        foreach(var part in new[]{journal,source,window})
            Need((part.ReturnTail is null||part.ReturnTail.Sealed==seal)&&
                (part.LatestSession is null||part.LatestSession.Sealed==seal),"computed_seal_reference");
        return seal;
    }
    internal static T ReadExact<T>(ReadOnlySpan<byte> raw,int maximum)
    {
        Need(raw.Length is >0&&raw.Length<=maximum,"read_bytes");byte[] bytes=raw.ToArray();
        _=new UTF8Encoding(false,true).GetString(bytes);using var d=JsonDocument.Parse(bytes);
        Unique(d.RootElement);var value=JsonSerializer.Deserialize<T>(bytes,Compact);Need(value is not null,"read_null");
        using var canonical=JsonDocument.Parse(Encode(value));Shape(d.RootElement,canonical.RootElement);return value!;
    }
    internal static byte[] CompactTokens(ReadOnlySpan<byte> raw)
    {
        byte[] bytes=raw.ToArray();_ =new UTF8Encoding(false,true).GetString(bytes);using var doc=JsonDocument.Parse(bytes);Unique(doc.RootElement);
        int used=0;bool quoted=false,escaped=false;
        foreach(byte b in bytes)
        {
            if(quoted){bytes[used++]=b;if(escaped)escaped=false;else if(b==92)escaped=true;else if(b==34)quoted=false;}
            else if(b is not(32 or 9 or 10 or 13)){bytes[used++]=b;if(b==34)quoted=true;}
        }
        Need(!quoted&&!escaped,"token_boundary");return bytes.AsSpan(0,used).ToArray();
    }
    internal static CapacityOwnerUsage Measure(uint owner,CapacitySegment journal,CapacitySegment source,CapacitySegment window,
        bool moving,bool closed)
    {
        Need(owner>0&&journal.SchemaVersion==3&&source.SchemaVersion==2&&window.SchemaVersion==2&&
            new[]{journal,source,window}.All(x=>x.PolicyId==Capacity1228Continuation.PolicyId),"segment_versions");
        // All three views bind the exact same terminal facts. Different physical
        // placement never releases an event from the logical counters.
        Need(Capacity1228Continuation.Same(journal.Close,source.Close)&&Capacity1228Continuation.Same(journal.Close,window.Close)&&
            Capacity1228Continuation.Same(journal.ReturnTail,source.ReturnTail)&&Capacity1228Continuation.Same(journal.ReturnTail,window.ReturnTail)&&
            Capacity1228Continuation.Same(journal.LatestSession,source.LatestSession)&&Capacity1228Continuation.Same(journal.LatestSession,window.LatestSession),"segment_tail_identity");
        bool actualClosed=journal.Close is not null;bool actualMoving;
        if(journal.ReturnTail is{} returned)actualMoving=returned.After.Movement.Moving;
        else if(journal.Close is{} stopped)actualMoving=stopped.After.Movement.Moving;
        else
        {
            var rows=source.Prefix.GetProperty("Records");var current=rows.GetArrayLength()==0?source.Prefix.GetProperty("Initial"):rows[rows.GetArrayLength()-1].GetProperty("After");
            actualMoving=current.GetProperty("Movement").GetProperty("Moving").GetBoolean();
        }
        Need(closed==actualClosed&&moving==actualMoving&&(!closed||!moving),"measured_phase_flags");
        int terminal=(journal.Close is null?0:1+(journal.Close.SafetyStopped?1:0))+(journal.ReturnTail is null?0:1);
        int sourceTerminal=terminal+(journal.LatestSession is null?0:1);
        var count=new CapacityCounts(checked(Rows(journal.Prefix,"Entries")+terminal),
            checked(Rows(source.Prefix,"Records")+sourceTerminal),checked(Rows(window.Prefix,"Facts")+sourceTerminal));
        return new(owner,count,new(Encode(journal).Length,Encode(source).Length,Encode(window).Length,0),moving,closed);
    }
    internal static long WholeActualBytes(ReadOnlySpan<byte> exactPersistedBuffer)
    {Need(exactPersistedBuffer.Length is >0&&exactPersistedBuffer.Length<=WholeLimit,"actual_whole_budget");using var d=JsonDocument.Parse(exactPersistedBuffer.ToArray());Unique(d.RootElement);return exactPersistedBuffer.Length;}
    internal static CapacityDecision Decide(IReadOnlyList<CapacityOwnerUsage> candidate,IReadOnlyList<CapacityReserve> reserve,
        long actualWhole,long otherLegacyReserve,uint currentOwner,bool currentHasCommittedReservation)
    {
        Need(candidate.Count<=MaximumOwners&&candidate.Select(x=>x.Owner).Distinct().Count()==candidate.Count&&
            candidate.All(x=>x.Owner>0)&&reserve.Count==candidate.Count&&reserve.Select(x=>x.Owner).Distinct().Count()==reserve.Count&&
            reserve.All(r=>candidate.Any(x=>x.Owner==r.Owner))&&actualWhole>=0&&otherLegacyReserve>=0,"owner_reserve_set");
        Need(candidate.Any(x=>x.Owner==currentOwner),"current_owner");
        CapacityCause reasons=0;long total=checked(actualWhole+otherLegacyReserve);
        foreach(var u in candidate)
        {
            var r=reserve.Single(x=>x.Owner==u.Owner);Nonnegative(u.Bytes);Nonnegative(r.Bytes);Counts(u.Counts);Counts(r.Counts);
            if(checked(u.Counts.Journal+r.Counts.Journal)>MaximumEntries||checked(u.Counts.Source+r.Counts.Source)>MaximumFacts||
                checked(u.Counts.Window+r.Counts.Window)>MaximumFacts||!u.Closed&&(u.Counts.Journal>NormalEntries||u.Moving&&u.Counts.Journal>=NormalEntries))reasons|=CapacityCause.Count;
            if(checked(u.Bytes.Journal+r.Bytes.Journal)>JournalLimit)reasons|=CapacityCause.JournalBytes;
            if(checked(u.Bytes.Source+r.Bytes.Source)>SourceLimit)reasons|=CapacityCause.SourceBytes;
            if(checked(u.Bytes.Window+r.Bytes.Window)>WindowLimit)reasons|=CapacityCause.WindowBytes;
            total=checked(total+r.Bytes.Whole);
        }
        if(total>WholeLimit)reasons|=CapacityCause.WholeBytes;
        if(reasons==0)return new(CapacityDecisionKind.Fit,0);
        Need(candidate.Any(x=>x.Owner==currentOwner),"current_owner");
        return new(currentHasCommittedReservation?CapacityDecisionKind.CloseCurrent:CapacityDecisionKind.RejectNoReservation,reasons);
    }
    // Saturated schema bounds use the EXACT same serializer field names/options.
    // This upper-bound tree is never an authority fact, candidate or Saved DTO.
    // Nested suffixes include the independent return proof even when no return
    // yet exists. Whole growth counts three physical copies plus existing legacy
    // reserve supplied by the caller (which must not include that return twice).
    internal static CapacityReserve MaximumSuffix(uint owner,bool moving,bool closed,bool inTown,int wholeDepth=5,ClosedSessionFact? currentSession=null)
    {
        Need(owner>0&&wholeDepth==5,"suffix_input");
        long close=closed?0:Bound(typeof(CapacityCloseFact),false,0);
        long returned=inTown?0:Bound(typeof(CapacityReturnFact),false,0);
        long session=Math.Max(0,checked(Bound(typeof(ClosedSessionFact),false,0)-Encode(currentSession).Length));
        // CloseFact binds count+digest of the route already independently replayed
        // from the complete source prefix. Its provider must recompute that route;
        // a digest alone is not proof. This v3 format does not duplicate waypoints
        // in the closing record; the measured prefix retains their actual bytes.
        long nested=checked(close+returned+session+6); // three null->record property separators; positive conservative growth
        long whole=checked(3*((closed?0:Bound(typeof(CapacityCloseFact),true,wholeDepth))+
            (inTown?0:Bound(typeof(CapacityReturnFact),true,wholeDepth))+Math.Max(0,checked(Bound(typeof(ClosedSessionFact),true,wholeDepth)-AtDepth(currentSession,wholeDepth)))+6));
        int journal=(closed?0:1+(moving?1:0))+(inTown?0:1);int facts=journal+(currentSession is null?1:0);
        return new(owner,new(journal,facts,facts),new(nested,nested,nested,whole),false);
    }
    internal static long AtDepth<T>(T value,int depth)
    {Need(depth is >=0 and <=16,"actual_depth");var bytes=Encode(value,true);return checked(bytes.Length+2L*depth*bytes.Count(x=>x==10));}
    internal static long Bound(Type type,bool indented,int depth,string? property=null)
    {
        var nullable=Nullable.GetUnderlyingType(type);if(nullable is not null)return Math.Max(4,Bound(nullable,indented,depth,property));
        if(type==typeof(string))
        {
            int n=property switch
            {"PolicyId"=>Capacity1228Continuation.PolicyId.Length,"RequestId"=>64,"MapEpoch"=>64,
             "SourceId" or "OperationId"=>32,"SourceSha256" or "WindowSha256" or "JournalSha256" or "PayloadSha256" or "IntentSha256" or "OriginalRouteSha256"=>64,
             "IntentPayloadBase64" or "ReceiptPayloadBase64"=>4*((1024+2)/3),
             "ResolutionPayloadBase64"=>4*((4096+2)/3),
             "AuthenticationSession" or "Session"=>128,_=>throw new InvalidDataException("capacity_budget_unregistered_string_"+property)};
            if(property=="PolicyId")return JsonSerializer.SerializeToUtf8Bytes(Capacity1228Continuation.PolicyId,Compact).Length;
            if(property is "SourceId" or "OperationId" or "SourceSha256" or "WindowSha256" or "JournalSha256" or "PayloadSha256" or "IntentSha256" or "OriginalRouteSha256")return checked(2L+n);
            return checked(2L+6L*n);
        }
        if(type==typeof(bool))return 5;if(type==typeof(int)||type.IsEnum)return 11;if(type==typeof(uint))return 10;
        if(type==typeof(long))return 20;if(type==typeof(ushort))return 5;
        // .NET 8 Utf8JsonWriter JsonConstants.MaximumFormatDoubleLength=128;
        // finite-domain enforcement is separate and mandatory in Canonical.
        if(type==typeof(double))return 128;
        Need(type==typeof(CapacityCloseFact)||type==typeof(CapacityTrigger)||type==typeof(CapacityReturnFact)||type==typeof(ClosedSessionFact)||
            type==typeof(SealedIdentity)||type==typeof(Passive1228HostCanonical)||type==typeof(Passive1228Movement)||type==typeof(PassiveContext)||type==typeof(PassiveOwner),"unregistered_schema_type");
        var properties=type.GetProperties(BindingFlags.Public|BindingFlags.Instance).Where(p=>p.GetIndexParameters().Length==0).ToArray();
        long bytes=2; // braces
        for(int i=0;i<properties.Length;i++)
        {
            var p=properties[i];if(i>0)bytes++;
            if(indented)bytes=checked(bytes+1+2L*(depth+1));
            bytes=checked(bytes+JsonSerializer.SerializeToUtf8Bytes(p.Name,Compact).Length+1+(indented?1:0)+Bound(p.PropertyType,indented,depth+1,p.Name));
        }
        if(indented&&properties.Length>0)bytes=checked(bytes+1+2L*depth);
        return bytes;
    }
    private static int Rows(JsonElement prefix,string name)
    {Need(prefix.ValueKind==JsonValueKind.Object&&prefix.TryGetProperty(name,out var a)&&a.ValueKind==JsonValueKind.Array,"prefix_rows");return prefix.GetProperty(name).GetArrayLength();}
    private static void Nonnegative(CapacityBytes x)=>Need(x.Journal>=0&&x.Source>=0&&x.Window>=0&&x.Whole>=0,"negative_bytes");
    private static void Counts(CapacityCounts x)=>Need(x.Journal>=0&&x.Source>=0&&x.Window>=0,"negative_counts");
    internal static void Unique(JsonElement e)
    {if(e.ValueKind==JsonValueKind.Object){HashSet<string> names=new(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){Need(names.Add(p.Name),"duplicate_key");Unique(p.Value);}}
     else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
    private static void Shape(JsonElement actual,JsonElement expected)
    {
        Need(actual.ValueKind==expected.ValueKind,"token_kind");
        if(actual.ValueKind==JsonValueKind.Object)
        {Need(actual.EnumerateObject().Count()==expected.EnumerateObject().Count(),"field_count");foreach(var p in expected.EnumerateObject()){Need(actual.TryGetProperty(p.Name,out var x),"missing_field");Shape(x,p.Value);}}
        else if(actual.ValueKind==JsonValueKind.Array){Need(actual.GetArrayLength()==expected.GetArrayLength(),"array_count");for(int i=0;i<actual.GetArrayLength();i++)Shape(actual[i],expected[i]);}
        else if(actual.ValueKind==JsonValueKind.Number)Need(actual.GetRawText()==expected.GetRawText(),"numeric_token");
    }
    private static void Need([System.Diagnostics.CodeAnalysis.DoesNotReturnIf(false)]bool okay,string code)
    {if(!okay)throw new InvalidDataException("capacity_budget_"+code);}
}
