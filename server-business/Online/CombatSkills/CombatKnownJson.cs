using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Server.GS.PassiveAdmission1228;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.BusinessHost.CombatSkills;

// NEW strict host storage envelope. Frozen Known<T> is an in-memory evidence
// type; absent JSON Value/Origin must never deserialize into zero/OriginalSource.
internal sealed class CombatKnownJson:JsonConverterFactory
{
    public override bool CanConvert(Type type)=>type.IsGenericType&&type.GetGenericTypeDefinition()==typeof(Known<>);
    public override JsonConverter CreateConverter(Type type,JsonSerializerOptions options)=>
        (JsonConverter)Activator.CreateInstance(typeof(Converter<>).MakeGenericType(type.GetGenericArguments()[0]))!;
    private sealed class Converter<T>:JsonConverter<Known<T>>
    {
        public Converter(){}
        public override Known<T> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
        {
            using var document=JsonDocument.ParseValue(ref reader);var root=document.RootElement;
            if(root.ValueKind!=JsonValueKind.Object)throw new JsonException("combat_known_object_required");
            var names=root.EnumerateObject().Select(p=>p.Name).ToArray();
            if(names.Length!=3||names.Distinct(StringComparer.Ordinal).Count()!=3||!names.Contains("Value")||!names.Contains("Origin")||!names.Contains("Evidence"))
                throw new JsonException("combat_known_explicit_value_origin_evidence_required");
            var origin=root.GetProperty("Origin").Deserialize<InputOrigin>(options);
            string? evidence=root.GetProperty("Evidence").GetString();
            if(!Enum.IsDefined(origin)||string.IsNullOrWhiteSpace(evidence))throw new JsonException("combat_known_evidence_invalid");
            var value=root.GetProperty("Value");
            if(typeof(T)==typeof(NativeIntLookup))
            {
                if(value.ValueKind!=JsonValueKind.Object)throw new JsonException("combat_modifier_lookup_required");
                var keys=value.EnumerateObject().Select(p=>p.Name).ToArray();
                if(keys.Length!=2||keys.Distinct().Count()!=2||!keys.Contains("Present")||!keys.Contains("Value"))throw new JsonException("combat_modifier_explicit_lookup_required");
            }
            return new(value.Deserialize<T>(options)!,origin,evidence);
        }
        public override void Write(Utf8JsonWriter writer,Known<T> value,JsonSerializerOptions options)
        {
            writer.WriteStartObject();writer.WritePropertyName("Value");JsonSerializer.Serialize(writer,value.Value,options);
            writer.WritePropertyName("Origin");JsonSerializer.Serialize(writer,value.Origin,options);
            writer.WriteString("Evidence",value.Evidence);writer.WriteEndObject();
        }
    }
}
