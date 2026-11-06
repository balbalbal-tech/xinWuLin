using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace XinWuLin.NewCombatJournal;

internal static class JournalCodec
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 32
    };
    internal static byte[] Encode<T>(T value) => JsonSerializer.SerializeToUtf8Bytes(value, Options);
    internal static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static string ValueHash<T>(T value) => Hash(Encode(value));
    internal static T DecodeCanonical<T>(byte[] bytes) where T : class
    {
        using var doc = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 32 });
        void Unique(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.Ordinal);
                foreach (var property in element.EnumerateObject())
                {
                    if (!names.Add(property.Name)) throw new JournalFailure("duplicate_json_property");
                    Unique(property.Value);
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
                foreach (var item in element.EnumerateArray()) Unique(item);
        }
        Unique(doc.RootElement);
        T value = JsonSerializer.Deserialize<T>(bytes, Options) ?? throw new JournalFailure("null_json_record");
        if (!Encode(value).AsSpan().SequenceEqual(bytes)) throw new JournalFailure("noncanonical_json_record");
        return value;
    }
}
