using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.CombatTestPassive;

internal enum Passive1228SourceView { Candidate, Committed }
internal enum Passive1228SourceFactKind { Selection, Boundary, HostOnlyLifecycle, ClockCheckpoint }
internal sealed record Passive1228Movement(string Session,long Sequence,bool Moving,double X,double Z,
    double DestinationX,double DestinationZ,long SpeedEpoch,double Speed);
internal sealed record Passive1228HostCanonical(PassiveContext Context,string AuthenticationSession,Passive1228Movement Movement);
internal sealed record Passive1228SourceAnchor(long CommitRevision,long AcceptedFrame,long SourceOrdinal,
    PassiveContext PassiveContext,Passive1228HostCanonical HostContext);
internal sealed record Passive1228SourceReference(long SourceOrdinal,long CommitRevision,long AcceptedFrame,
    string Domain,string SourceId,string PayloadSha256);
internal sealed record Passive1228SourceFact(Passive1228SourceReference Reference,Passive1228SourceFactKind Kind,
    PassiveSelection? Selection,PassiveBoundaryKind? BoundaryKind,PassiveContext? PassiveBefore,PassiveContext? PassiveAfter,
    Passive1228HostCanonical? HostBefore,Passive1228HostCanonical? HostAfter);
internal sealed record StoredPassive1228AuthorityWindow(int SchemaVersion,string WorldPolicyId,string PolicyId,
    string SourceLuaSha256,string SkillCatalogSha256,string WindowId,Passive1228SourceAnchor Initial,
    Passive1228SourceAnchor Final,List<Passive1228SourceFact> Facts);
internal sealed record Passive1228SourceWindowKey(string WindowId,PassiveOwner Owner,long InitialCommitRevision,
    long FinalCommitRevision,long InitialSourceOrdinal,long FinalSourceOrdinal);
internal sealed record Passive1228IndependentSourceResult(Passive1228SourceView View,
    StoredPassive1228AuthorityWindow Window,string SourceEvidenceSha256);
// Implement only in the authenticated Host storage/replay layer. No journal is
// passed to this API. The real adapter MUST recompute the complete independent
// command/movement/NPC/session interval. Synthetic test implementations are not Host.
internal interface IPassive1228IndependentSource
{
    Passive1228IndependentSourceResult ReadWindow(Passive1228SourceWindowKey key,Passive1228SourceView view);
}
internal static class Passive1228AuthorityWindow
{
    internal const int SchemaVersion=1,MaximumBytes=512*1024,MaximumFacts=512;
    private static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false};
    internal static Passive1228SourceWindowKey Key(StoredPassive1228AuthorityWindow w)=>new(w.WindowId,w.Initial.PassiveContext.Owner,
        w.Initial.CommitRevision,w.Final.CommitRevision,w.Initial.SourceOrdinal,w.Final.SourceOrdinal);
    internal static StoredPassive1228AuthorityWindow ReadBounded(ReadOnlySpan<byte> bytes)
    {
        Need(bytes.Length is >0 and <=MaximumBytes,"bytes");byte[] owned=bytes.ToArray();
        try
        {
            _=new UTF8Encoding(false,true).GetString(owned);
            using var doc=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=64,CommentHandling=JsonCommentHandling.Disallow,AllowTrailingCommas=false});
            Unique(doc.RootElement);
            var w=JsonSerializer.Deserialize<StoredPassive1228AuthorityWindow>(owned,Json)??throw Bad("null");Validate(w);
            using var canonical=JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(w,Json));Shape(doc.RootElement,canonical.RootElement);return w;
        }
        catch(JsonException e){throw Bad("json",e);}catch(DecoderFallbackException e){throw Bad("utf8",e);}
    }
    internal static byte[] EncodeCandidate(StoredPassive1228AuthorityWindow w)
    {Validate(w);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(w,Json);Need(bytes.Length<=MaximumBytes,"bytes");return bytes;}
    internal static byte[] ExportCommitted(StoredPassive1228AuthorityWindow w,StoredCombatTestPassive1228Journal journal,IPassive1228IndependentSource source)
    {var authority=new Passive1228WindowReplayAuthority(w,source,Passive1228SourceView.Committed);_=CombatTestPassive1228Journal.Replay(journal,authority);return authority.CopyVerifiedWindowBytes();}
    internal static StoredPassive1228AuthorityWindow VerifyIndependent(StoredPassive1228AuthorityWindow supplied,
        IPassive1228IndependentSource source,Passive1228SourceView view)
    {
        ArgumentNullException.ThrowIfNull(source);Need(Enum.IsDefined(view),"view");
        var copy=ReadBounded(EncodeCandidate(supplied));var proof=source.ReadWindow(Key(copy),view);
        Need(proof is not null&&proof.View==view&&Hex(proof.SourceEvidenceSha256,64),"independent_source_mode_or_evidence");
        var actual=ReadBounded(EncodeCandidate(proof.Window));
        Need(Key(actual)==Key(copy)&&EncodeCandidate(actual).AsSpan().SequenceEqual(EncodeCandidate(copy)),"independent_complete_window_mismatch");
        return copy;
    }
    internal static void Validate(StoredPassive1228AuthorityWindow w)
    {
        Need(w is not null&&w.SchemaVersion==SchemaVersion&&w.WorldPolicyId==CombatTestPassive1228Journal.WorldPolicy&&
            w.PolicyId==SelectedPassive1228.PolicyId&&w.SourceLuaSha256==SelectedPassive1228.SourceLuaSha256&&
            w.SkillCatalogSha256==CombatTestPassive1228Journal.CatalogSha256&&Hex(w.WindowId,32),"header");
        Need(w.Initial is not null&&w.Final is not null&&w.Facts is not null&&w.Facts.Count<=MaximumFacts,"shape");
        Anchor(w.Initial);Anchor(w.Final);var owner=w.Initial.PassiveContext.Owner;
        _=SelectedPassive1228.Begin(w.Initial.PassiveContext,w.Initial.AcceptedFrame);
        Need(w.Initial.PassiveContext==w.Initial.HostContext.Context&&w.Final.PassiveContext.Owner==owner&&
            w.Final.HostContext.Context.Owner==owner&&w.Final.CommitRevision>=w.Initial.CommitRevision&&
            w.Final.AcceptedFrame>=w.Initial.AcceptedFrame&&w.Final.SourceOrdinal-w.Initial.SourceOrdinal==w.Facts.Count,"anchor_interval");
        long ordinal=w.Initial.SourceOrdinal,frame=w.Initial.AcceptedFrame,commit=w.Initial.CommitRevision;
        HashSet<string> refs=new(StringComparer.Ordinal);
        foreach(var f in w.Facts)
        {
            Need(f is not null&&f.Reference is not null&&Enum.IsDefined(f.Kind),"fact_shape");var r=f.Reference;
            Need(r.SourceOrdinal==checked(++ordinal)&&r.CommitRevision>=commit&&r.CommitRevision<=w.Final.CommitRevision&&
                r.AcceptedFrame>=frame&&r.AcceptedFrame<=w.Final.AcceptedFrame&&Hex(r.SourceId,32)&&Hex(r.PayloadSha256,64)&&
                r.Domain is "npc-select" or "combat-test-command" or "saved-movement" or "lifecycle" or "accepted-clock"&&refs.Add(r.Domain+":"+r.SourceId),"source_reference");
            frame=r.AcceptedFrame;commit=r.CommitRevision;
            if(f.Kind==Passive1228SourceFactKind.ClockCheckpoint)
            {Need(r.Domain=="accepted-clock"&&f.Selection is null&&f.BoundaryKind is null&&f.PassiveBefore is null&&f.PassiveAfter is null&&f.HostBefore is null&&f.HostAfter is null,"clock_shape");continue;}
            Need(f.PassiveBefore is not null&&f.PassiveAfter is not null&&f.HostBefore is not null&&f.HostAfter is not null,"fact_contexts");
            Context(f.PassiveBefore);Context(f.PassiveAfter);Host(f.HostBefore);Host(f.HostAfter);
            Need(f.PassiveBefore.Owner==owner&&f.PassiveAfter.Owner==owner&&f.HostBefore.Context.Owner==owner&&f.HostAfter.Context.Owner==owner,"fact_owner");
            if(f.Kind==Passive1228SourceFactKind.Selection)
            {Need(r.Domain=="npc-select"&&f.Selection is not null&&f.BoundaryKind is null&&f.Selection.OperationId==r.SourceId&&
                f.PassiveBefore==f.HostBefore.Context&&f.PassiveAfter==f.HostAfter.Context&&
                f.PassiveAfter==(f.PassiveBefore with{ActorRevision=checked(f.PassiveBefore.ActorRevision+1),PlayerRevision=checked(f.PassiveBefore.PlayerRevision+1)})&&
                f.HostBefore.Movement==f.HostAfter.Movement&&f.HostBefore.AuthenticationSession==f.HostAfter.AuthenticationSession,"selection_shape");}
            else
            {
                Need(f.Selection is null&&f.BoundaryKind is not null&&Enum.IsDefined(f.BoundaryKind.Value),"boundary_shape");
                bool life=f.BoundaryKind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire;
                Need(r.Domain==(life?"lifecycle":f.BoundaryKind==PassiveBoundaryKind.Move?"saved-movement":"combat-test-command"),"boundary_source_domain");
                if(f.Kind==Passive1228SourceFactKind.HostOnlyLifecycle)
                    Need(life&&f.PassiveBefore==f.PassiveAfter,"host_only_lifecycle_shape");
                else Need(f.Kind==Passive1228SourceFactKind.Boundary&&f.PassiveAfter==f.HostAfter.Context,"matched_boundary_after");
            }
        }
    }
    private static void Anchor(Passive1228SourceAnchor a)
    {Need(a.CommitRevision>0&&a.SourceOrdinal>=0&&a.SourceOrdinal<long.MaxValue-MaximumFacts&&a.AcceptedFrame>=0&&a.AcceptedFrame<long.MaxValue-SelectedPassive1228.PeriodFrames,"anchor_domain");Context(a.PassiveContext);Host(a.HostContext);}
    private static void Context(PassiveContext c)
    {Need(c is not null&&c.Owner.CharacterId>0&&c.Owner.Generation>0&&c.Map is 100 or 105&&Text(c.MapEpoch)&&c.Level==60&&c.Sect==0&&c.Route==0&&c.Learned1228 is 0 or 1&&c.WeaponType is >=-1 and <=14&&c.MaxHp==3000&&c.Hp>=0&&c.Hp<=c.MaxHp&&c.ActorRevision>0&&c.ActorRevision<long.MaxValue-1&&c.PlayerRevision>0&&c.PlayerRevision<long.MaxValue-1&&c.CombatReceiptCount>=0,"context_domain");}
    private static void Host(Passive1228HostCanonical h)
    {Need(h is not null&&Text(h.AuthenticationSession)&&h.Movement is not null,"host_shape");Context(h.Context);var m=h.Movement;
        Need(Text(m.Session)&&m.Sequence>=0&&m.SpeedEpoch>0&&double.IsFinite(m.Speed)&&m.Speed>0&&double.IsFinite(m.X)&&double.IsFinite(m.Z)&&double.IsFinite(m.DestinationX)&&double.IsFinite(m.DestinationZ),"movement_domain");}
    private static bool Text(string v)=>!string.IsNullOrWhiteSpace(v)&&v.Length<=128;
    internal static bool Hex(string v,int n)=>v is not null&&v.Length==n&&v.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
    private static void Unique(JsonElement e)
    {if(e.ValueKind==JsonValueKind.Object){HashSet<string> keys=new(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){Need(keys.Add(p.Name),"duplicate_key");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var item in e.EnumerateArray())Unique(item);}
    private static void Shape(JsonElement a,JsonElement c)
    {Need(a.ValueKind==c.ValueKind,"field_kind");if(c.ValueKind==JsonValueKind.Object){Need(a.EnumerateObject().Count()==c.EnumerateObject().Count(),"missing_field");foreach(var p in c.EnumerateObject()){Need(a.TryGetProperty(p.Name,out var v),"missing_field");Shape(v,p.Value);}}else if(c.ValueKind==JsonValueKind.Array){Need(a.GetArrayLength()==c.GetArrayLength(),"array_shape");for(int i=0;i<c.GetArrayLength();i++)Shape(a[i],c[i]);}}
    internal static void Need([DoesNotReturnIf(false)]bool value,string code){if(!value)throw Bad(code);}
    private static InvalidDataException Bad(string code,Exception? inner=null)=>new("passive1228_authority_"+code,inner);
}
