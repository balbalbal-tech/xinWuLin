using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Registered only on OnlineState. Legacy serialization delegates to the ORIGINAL
// options with no converter, preserving property order, omissions and escaping.
internal sealed class Capacity1228OnlineStateConverter:JsonConverter<OnlineState>
{
    public override OnlineState Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
    {
        using var doc=JsonDocument.ParseValue(ref reader);var root=doc.RootElement;
        if(Capacity1228HostSnapshotCodec.IsV3(root))return Capacity1228HostSnapshotCodec.ReadRoot(root);
        if(root.TryGetProperty("Capacity1228World",out _))throw new JsonException("capacity_v3_private_clr_field");
        return JsonSerializer.Deserialize<OnlineState>(root.GetRawText(),BusinessStore.LegacyJson)??throw new JsonException("empty_world_save");
    }
    public override void Write(Utf8JsonWriter writer,OnlineState value,JsonSerializerOptions options)
    {
        if(value.Capacity1228World is null)
        {
            if(value.Mode==CapacityMeasuredTicket.RuntimeMode||value.Version==3)throw new JsonException("capacity_v3_world_required");
            JsonSerializer.Serialize(writer,value,BusinessStore.LegacyJson);return;
        }
        if(value.Passive1228World is not null||value.Version!=3||value.Mode!=CapacityMeasuredTicket.RuntimeMode)
            throw new JsonException("capacity_v3_mixed_envelope");
        var original=JsonSerializer.SerializeToElement(value,BusinessStore.LegacyJson);
        writer.WriteStartObject();writer.WritePropertyName("Passive1228World");JsonSerializer.Serialize(writer,value.Capacity1228World,options);
        foreach(var p in original.EnumerateObject())p.WriteTo(writer);writer.WriteEndObject();
    }
}
internal static class Capacity1228HostSnapshotCodec
{
    internal static bool IsV3(JsonElement root)=>root.ValueKind==JsonValueKind.Object&&(
        root.TryGetProperty("Version",out var v)&&v.ValueKind==JsonValueKind.Number&&v.TryGetInt32(out int n)&&n==3||
        root.TryGetProperty("Mode",out var m)&&m.ValueKind==JsonValueKind.String&&m.GetString()==CapacityMeasuredTicket.RuntimeMode||
        root.TryGetProperty("Passive1228World",out var w)&&w.ValueKind==JsonValueKind.Object&&
        w.TryGetProperty("SchemaVersion",out var schema)&&schema.ValueKind==JsonValueKind.Number&&schema.TryGetInt32(out int s)&&s==3);
    internal static OnlineState DecodeExact(ReadOnlyMemory<byte> bytes,bool privateCandidate=false)
    {
        Capacity1228Continuation.Need(bytes.Length>0&&bytes.Length<=(privateCandidate?8*1024*1024:Capacity1228ByteBudget.WholeLimit),"host_whole_budget");
        _=new UTF8Encoding(false,true).GetString(bytes.Span);using var doc=JsonDocument.Parse(bytes,new(){MaxDepth=64});
        var value=ReadRoot(doc.RootElement);ValidateEnvelope(value,privateCandidate);return value;
    }
    internal static OnlineState ReadRoot(JsonElement root)
    {
        Capacity1228ByteBudget.Unique(root);
        Capacity1228Continuation.Need(root.ValueKind==JsonValueKind.Object&&root.GetProperty("Version").GetInt32()==3&&
            root.GetProperty("Mode").GetString()==CapacityMeasuredTicket.RuntimeMode&&!root.TryGetProperty("Capacity1228World",out _),"host_v3_exact_mode");
        var raw=root.GetProperty("Passive1228World");
        var world=Capacity1228ByteBudget.ReadExact<StoredCapacity1228HostWorld>(Passive1228StoredWorld.CompactRawTokens(raw),8*1024*1024);
        using var memory=new MemoryStream();using(var writer=new Utf8JsonWriter(memory))
        {writer.WriteStartObject();foreach(var p in root.EnumerateObject())if(p.Name!="Passive1228World")p.WriteTo(writer);writer.WriteEndObject();}
        var value=JsonSerializer.Deserialize<OnlineState>(memory.ToArray(),BusinessStore.LegacyJson)??throw new JsonException("empty_world_save");
        value.Capacity1228World=world;return value;
    }
    internal static byte[] EncodeExact(OnlineState state,bool privateCandidate=false)
    {
        ValidateEnvelope(state,privateCandidate);byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json);
        Capacity1228Continuation.Need(bytes.Length<=(privateCandidate?8*1024*1024:Capacity1228ByteBudget.WholeLimit),"host_whole_budget");
        return bytes;
    }
    internal static void ValidateEnvelope(OnlineState state,bool privateCandidate=false)
    {
        var world=state.Capacity1228World;
        Capacity1228Continuation.Need(world is not null&&state.Passive1228World is null&&state.Version==3&&state.Mode==CapacityMeasuredTicket.RuntimeMode&&
            state.CombatTestWorld is not null,"host_v3_envelope");
        Capacity1228Continuation.Need(world.SchemaVersion==3&&world.PolicyId==CapacityMeasuredTicket.StoragePolicy&&
            Capacity1228Continuation.Hex(world.WorldId,32)&&world.WorldId==state.CombatTestWorld.WorldId&&world.CreatedUnixMs==state.CombatTestWorld.CreatedUnixMs&&
            world.CreatedUnixMs>=0&&world.CommitRevision is >0 and <long.MaxValue-2&&world.AcceptedFrame is >=0 and <int.MaxValue-180&&
            world.Owners is not null&&world.Owners.Count<=32,"host_v3_world");
        foreach(var (id,owner) in world.Owners)
        {
            Capacity1228Continuation.Need(owner is not null&&id>0&&owner.CharacterId==id&&owner.Generation>0&&
                state.Characters.ContainsKey(id)&&state.AdventurePlayers.TryGetValue(id,out var player)&&player.CharacterGeneration==owner.Generation&&
                state.Gameplay.Actors.TryGetValue(id,out var actor)&&actor.Generation==owner.Generation&&state.CombatTestWorld.Players.ContainsKey(id)&&
                owner.Source is not null&&owner.Window is not null&&owner.Journal is not null,"host_v3_owner");
            if(privateCandidate)
            {
                // A private candidate can exceed a nested PERSISTENCE cap. Read
                // its strict segment shape/counts for measurement, not cold
                // admission; the decision must be able to return that byte cause.
                foreach(var segment in new[]{owner.Source,owner.Window,owner.Journal})
                    _=Capacity1228ByteBudget.ReadExact<CapacitySegment>(Capacity1228ByteBudget.Encode(segment),8*1024*1024);
                bool candidateClosed=owner.Source.Close is not null;
                var rows=owner.Source.Prefix.GetProperty("Records");
                var actual=owner.Source.Close?.After??owner.Source.ReturnTail?.After;
                bool moving=actual?.Movement.Moving??(rows.GetArrayLength()==0?owner.Source.Prefix.GetProperty("Initial"):
                    rows[rows.GetArrayLength()-1].GetProperty("After")).GetProperty("Movement").GetProperty("Moving").GetBoolean();
                _=Capacity1228ByteBudget.Measure(id,owner.Journal,owner.Source,owner.Window,moving,candidateClosed);
                continue;
            }
            var (source,input)=StoredCapacity1228HostModel.ReadSource(owner.Source.Prefix);
            var window=Passive1228AuthorityWindow.ReadBounded(Passive1228StoredWorld.CompactRawTokens(owner.Window.Prefix));
            var journal=CombatTestPassive1228Journal.ReadBounded(Passive1228StoredWorld.CompactRawTokens(owner.Journal.Prefix));
            Capacity1228Continuation.Need(source.Initial.Context.Owner==new PassiveOwner(id,owner.Generation)&&source.WindowId==window.WindowId&&
                source.Initial.Context==window.Initial.PassiveContext&&source.Initial.Context==journal.InitialContext&&
                source.InitialCommitRevision==window.Initial.CommitRevision&&source.InitialAcceptedFrame==journal.InitialAcceptedFrame&&
                source.InitialAcceptedFrame==window.Initial.AcceptedFrame,"host_v3_prefix_identity");
            bool closed=owner.Source.Close is not null;
            Capacity1228Continuation.Need(closed==(input is not null),"host_v3_close_input_presence");
            var current=owner.Source.LatestSession?.Current??owner.Source.ReturnTail?.After??owner.Source.Close?.After??StoredCapacity1228HostModel.Last(source);
            var usage=Capacity1228ByteBudget.Measure(id,owner.Journal,owner.Source,owner.Window,current.Movement.Moving,closed);
            Capacity1228Continuation.Need(usage.Counts.Journal<=256&&usage.Counts.Source<=512&&usage.Counts.Window<=512&&
                usage.Bytes.Journal<=Capacity1228ByteBudget.JournalLimit&&usage.Bytes.Source<=Capacity1228ByteBudget.SourceLimit&&usage.Bytes.Window<=Capacity1228ByteBudget.WindowLimit,
                "host_v3_nested_budget");
            long lastCommit=owner.Source.LatestSession?.CommitRevision??owner.Source.ReturnTail?.CommitRevision??owner.Source.Close?.CommitRevision??window.Final.CommitRevision;
            long lastFrame=owner.Source.LatestSession?.AcceptedFrame??owner.Source.ReturnTail?.AcceptedFrame??owner.Source.Close?.AcceptedFrame??window.Final.AcceptedFrame;
            Capacity1228Continuation.Need(lastCommit<=world.CommitRevision&&lastFrame<=world.AcceptedFrame,"host_v3_global_anchor");
            if(closed)_=Capacity1228ByteBudget.VerifySealReferences(owner.Journal,owner.Source,owner.Window);
        }
    }
}
