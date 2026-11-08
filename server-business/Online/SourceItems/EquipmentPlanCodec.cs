using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.SourceItems;

// Independent candidate format. Never an existing Store schema or ownership proof.
public static class EquipmentPlanCodec
{
    public const string Format="NEW-equipment-location-candidate";
    public const int Version=1,MaximumBytes=1024*1024;
    public static byte[] Encode(EquipmentPlanState state)
    {
        EquipmentLocationPlanner.Validate(state);
        if(state.Owner.Length>128)throw Bad();
        for(int index=0;index<state.Owner.Length;index++)
        {
            char c=state.Owner[index];if(char.IsControl(c))throw Bad();
            if(char.IsHighSurrogate(c)){if(++index>=state.Owner.Length||!char.IsLowSurrogate(state.Owner[index]))throw Bad();}
            else if(char.IsLowSurrogate(c))throw Bad();
        }
        using var stream=new MemoryStream();
        using(var writer=new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();writer.WriteString("format",Format);writer.WriteNumber("version",Version);
            writer.WriteString("owner",state.Owner);writer.WriteNumber("revision",state.Revision);writer.WriteNumber("capacity",state.Capacity);
            writer.WriteStartArray("instances");
            foreach(var (id,item) in state.Instances.OrderBy(x=>x.Key,StringComparer.Ordinal))
            {
                writer.WriteStartObject();writer.WriteString("id",id);writer.WriteNumber("generation",item.Generation);writer.WriteNumber("nativePosition",item.NativePosition);
                var location=state.Locations[id];writer.WriteString("location",location is EquipmentPlanBag?"bag":"worn");
                writer.WriteNumber("position",location is EquipmentPlanBag bag?bag.Cell:((EquipmentPlanWorn)location).Position);writer.WriteEndObject();
            }
            writer.WriteEndArray();writer.WriteEndObject();
        }
        if(stream.Length>MaximumBytes)throw Bad();return stream.ToArray();
    }
    public static string Digest(EquipmentPlanState state)=>Convert.ToHexString(SHA256.HashData(Encode(state))).ToLowerInvariant();
    public static EquipmentPlanState Decode(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1 or >MaximumBytes)throw Bad();
        try
        {
            using var document=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});var root=document.RootElement;
            if(root.ValueKind!=JsonValueKind.Object||root.EnumerateObject().Count()!=6||root.GetProperty("format").GetString()!=Format||root.GetProperty("version").GetInt32()!=Version)throw Bad();
            string owner=root.GetProperty("owner").GetString()??throw Bad();
            var rows=root.GetProperty("instances");if(rows.ValueKind!=JsonValueKind.Array||rows.GetArrayLength()>8192)throw Bad();
            var items=ImmutableDictionary.CreateBuilder<string,EquipmentPlanInstance>(StringComparer.Ordinal);
            var locations=ImmutableDictionary.CreateBuilder<string,EquipmentPlanLocation>(StringComparer.Ordinal);
            foreach(var row in rows.EnumerateArray())
            {
                if(row.ValueKind!=JsonValueKind.Object||row.EnumerateObject().Count()!=5)throw Bad();
                string id=row.GetProperty("id").GetString()??throw Bad();int generation=row.GetProperty("generation").GetInt32(),slot=row.GetProperty("nativePosition").GetInt32(),position=row.GetProperty("position").GetInt32();
                var location=row.GetProperty("location").GetString() switch{"bag"=>(EquipmentPlanLocation)new EquipmentPlanBag(position),"worn"=>new EquipmentPlanWorn(position),_=>throw Bad()};
                items.Add(id,new(id,generation,slot));locations.Add(id,location);
            }
            var result=new EquipmentPlanState(owner,root.GetProperty("revision").GetInt64(),root.GetProperty("capacity").GetInt32(),items.ToImmutable(),locations.ToImmutable());
            // Exact canonical re-encoding rejects extra/duplicate properties, alternate
            // number/string spellings, ordering and trailing data. No silent migration.
            if(!bytes.SequenceEqual(Encode(result)))throw Bad();return result;
        }
        catch(Exception error)when(error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException or ArgumentException)
        {throw new InvalidDataException("equipment_candidate_encoding",error);}
    }
    private static InvalidDataException Bad()=>new("equipment_candidate_encoding");
}
