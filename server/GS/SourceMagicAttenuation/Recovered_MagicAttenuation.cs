using System.Text.Json;
using System.Text.Json.Serialization;

namespace Recovered.GsSourceMagicAttenuation;

/// <summary>Capability for the one audited source row, not permission to install a state.</summary>
public sealed class SourceMagicAttenuationPolicy
{
    public const string SourceTableSha256 = "9024823eb1a87e65056641c008ca037f458c1a46331316f348287efdf9873eea";
    public const string SourceRowSha256 = "290c71f542f43ab04bc1098ce25d4481f51d8f7922af69fc359f4ac74824ae8b";
    public const int SourcePhysicalLine = 5;
    public int EffectId => 103;
    public string Operation => "state_fetter";
    public int BeginCount { get; }
    public int StableCount { get; }
    public int ValueBeginPercent { get; }
    public int ValueStablePercent { get; }
    public int TimeBeginPercent { get; }
    public int TimeStablePercent { get; }
    public int ValidSeconds { get; }
    public int MinimumFrames { get; }

    private SourceMagicAttenuationPolicy(Parameters p)
    {
        BeginCount = p.BeginCount; StableCount = p.StableCount;
        ValueBeginPercent = p.ValueBeginPercent; ValueStablePercent = p.ValueStablePercent;
        TimeBeginPercent = p.TimeBeginPercent; TimeStablePercent = p.TimeStablePercent;
        ValidSeconds = p.ValidSeconds; MinimumFrames = p.MinimumFrames;
    }

    /// <summary>Strict derived configuration; original table bytes are not embedded here.</summary>
    public static SourceMagicAttenuationPolicy Parse(ReadOnlySpan<byte> utf8)
    {
        if (utf8.Length is 0 or > 4096) throw new InvalidDataException("source_magic_attenuation_budget");
        using JsonDocument document = JsonDocument.Parse(utf8.ToArray(), new JsonDocumentOptions { MaxDepth = 8 });
        RejectDuplicateProperties(document.RootElement);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            MaxDepth = 8
        };
        Envelope e = document.RootElement.Deserialize<Envelope>(options)
            ?? throw new InvalidDataException("source_magic_attenuation_null");
        if (e.SchemaVersion != 1 || e.Operation != "state_fetter" || e.EffectId != 103 ||
            e.SourceTableSha256 != SourceTableSha256 || e.SourceRowSha256 != SourceRowSha256 ||
            e.SourcePhysicalLine != SourcePhysicalLine || e.Parameters is null)
            throw new InvalidDataException("source_magic_attenuation_identity");
        Parameters p = e.Parameters;
        // Values are admitted only by the audited row identity. No arbitrary source operation is enabled.
        if (p.BeginCount != 1 || p.StableCount != 4 || p.ValueBeginPercent != 15 ||
            p.ValueStablePercent != 75 || p.TimeBeginPercent != 0 || p.TimeStablePercent != 75 ||
            p.ValidSeconds != 5 || p.MinimumFrames != 18)
            throw new InvalidDataException("source_magic_attenuation_row");
        return new SourceMagicAttenuationPolicy(p);
    }

    private static void RejectDuplicateProperties(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonProperty p in element.EnumerateObject())
            {
                if (!names.Add(p.Name)) throw new InvalidDataException("source_magic_attenuation_duplicate");
                RejectDuplicateProperties(p.Value);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
            foreach (JsonElement e in element.EnumerateArray()) RejectDuplicateProperties(e);
    }

    private sealed class Envelope
    {
        public Envelope() { }
        public required int SchemaVersion { get; init; }
        public required string Operation { get; init; }
        public required int EffectId { get; init; }
        public required string SourceTableSha256 { get; init; }
        public required string SourceRowSha256 { get; init; }
        public required int SourcePhysicalLine { get; init; }
        public required Parameters Parameters { get; init; }
    }
    private sealed class Parameters
    {
        public Parameters() { }
        public required int BeginCount { get; init; }
        public required int StableCount { get; init; }
        public required int ValueBeginPercent { get; init; }
        public required int ValueStablePercent { get; init; }
        public required int TimeBeginPercent { get; init; }
        public required int TimeStablePercent { get; init; }
        public required int ValidSeconds { get; init; }
        public required int MinimumFrames { get; init; }
    }
}

public readonly record struct SourceMagicRepeatState(int Count, int ExpiryCounter);
public readonly record struct SourceMagicAttenuationResult(int Value, int DurationFrames, bool Accepted);

/// <summary>Pure instruction-order model; no RNG, handler, NPC, clock advancement or state installation.</summary>
public static class SourceMagicAttenuation
{
    public static SourceMagicAttenuationResult Apply(SourceMagicAttenuationPolicy policy,
        int value, int modifiedDurationFrames, int originalDurationFrames, SourceMagicRepeatState? repeat)
    {
        ArgumentNullException.ThrowIfNull(policy);
        bool attenuate = repeat.HasValue ? repeat.Value.Count >= policy.BeginCount : policy.BeginCount == 0;
        int count = repeat.HasValue ? Math.Min(repeat.Value.Count, policy.StableCount) : 0;
        if (attenuate)
        {
            int valuePercent = Interpolate(policy.ValueBeginPercent, policy.ValueStablePercent,
                policy.BeginCount, policy.StableCount, count);
            value = unchecked(value * unchecked(100 - valuePercent)) / 100;
            if (originalDurationFrames > 0)
            {
                int timePercent = Interpolate(policy.TimeBeginPercent, policy.TimeStablePercent,
                    policy.BeginCount, policy.StableCount, count);
                modifiedDurationFrames = unchecked(modifiedDurationFrames * unchecked(100 - timePercent)) / 100;
                if (modifiedDurationFrames > 0 && modifiedDurationFrames < policy.MinimumFrames)
                    modifiedDurationFrames = policy.MinimumFrames;
            }
        }
        // The native function remembers its incoming duration before any preceding effect-specific modifications.
        if (originalDurationFrames <= 0)
            return new(value, originalDurationFrames, true);
        return new(value, modifiedDurationFrames, modifiedDurationFrames > 0);
    }

    private static int Interpolate(int beginValue, int stableValue, int beginCount, int stableCount, int count)
    {
        if (beginCount == stableCount) return beginValue;
        // Native divides the slope FIRST. Reordering to multiply first is not equivalent.
        int slope = unchecked(stableValue - beginValue) / unchecked(stableCount - beginCount);
        return unchecked(beginValue + unchecked(unchecked(count - beginCount) * slope));
    }

    /// <summary>Run only when the original caller would tick aging; this does not advance any clock.</summary>
    public static SourceMagicRepeatState? Age(SourceMagicRepeatState? repeat, int currentCounter)
    {
        if (repeat.HasValue && repeat.Value.ExpiryCounter > 0 && repeat.Value.ExpiryCounter <= currentCounter)
            return new SourceMagicRepeatState(0, 0);
        return repeat;
    }

    /// <summary>Caller must already have performed the handler. False preserves even absent entries.
    /// This flag is the original apply-vs-reapply choice, not a new authorization decision.</summary>
    public static SourceMagicRepeatState? AfterApply(SourceMagicAttenuationPolicy policy,
        SourceMagicRepeatState? repeat, int currentCounter, bool originalApplyFlag)
    {
        ArgumentNullException.ThrowIfNull(policy);
        if (!originalApplyFlag || policy.ValidSeconds <= 0) return repeat;
        return new SourceMagicRepeatState(unchecked((repeat?.Count ?? 0) + 1),
            unchecked(currentCounter + unchecked(policy.ValidSeconds * 18)));
    }
}
