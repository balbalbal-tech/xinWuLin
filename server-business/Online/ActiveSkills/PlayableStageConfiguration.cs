// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Metadata only: no provider callbacks, reflection, source execution or ownership.
// Semantic ownership bindings keep this an equivalent registration of existing routes,
// never a new skill admission surface or a persisted receipt identity component.
internal sealed class PlayableStageConfiguration
{
    internal const string ResourceName = "PlayableStages.Topology";
    internal const string Sha256 = "fd9d33e8ccb98bb77b311095959750eeceecb148f6d88611fc56155599ee2fa2";
    private const int MaximumBytes = 16384;
    private static readonly Lazy<PlayableStageConfiguration> Loaded = new(Load);
    internal static PlayableStageConfiguration Current => Loaded.Value;
    internal enum RowProvider { Luohan, Jiaye, Wenshu, Fuhu }
    internal enum ClockProvider { None, Profile, Jiaye }
    internal enum AdmissionSelector { Always, ProfileAdmit177, ProfileAdmit178 }
    internal sealed record Root(int RootSkillId, int DisplaySkillId, RowProvider Provider,
        ClockProvider Clock, int ChildStage, IReadOnlyList<int> Stages);
    internal sealed record Stage(int SkillId, int RootSkillId, RowProvider Provider, AdmissionSelector Admission);
    private readonly IReadOnlyDictionary<int, Root> roots;
    private readonly IReadOnlyDictionary<int, Stage> stages;
    internal IReadOnlyList<Root> Roots { get; }
    internal IReadOnlyList<Stage> Stages { get; }
    private PlayableStageConfiguration(Root[] roots, Stage[] stages)
    {
        Roots = Array.AsReadOnly(roots); Stages = Array.AsReadOnly(stages);
        this.roots = new ReadOnlyDictionary<int, Root>(roots.ToDictionary(r => r.RootSkillId));
        this.stages = new ReadOnlyDictionary<int, Stage>(stages.ToDictionary(s => s.SkillId));
    }
    internal Root? FindRoot(int id) => roots.GetValueOrDefault(id);
    internal Stage? FindStage(int id) => stages.GetValueOrDefault(id);
    private static PlayableStageConfiguration Load()
    {
        using var stream = typeof(PlayableStageConfiguration).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("playable_stage_resource_missing");
        using var memory = new MemoryStream(); byte[] buffer = new byte[4096]; int count;
        while ((count = stream.Read(buffer, 0, buffer.Length)) != 0)
        {
            if (memory.Length + count > MaximumBytes) throw new InvalidDataException("playable_stage_size");
            memory.Write(buffer, 0, count);
        }
        return Parse(memory.ToArray());
    }
    internal static PlayableStageConfiguration Parse(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length is < 1 or > MaximumBytes) throw new InvalidDataException("playable_stage_size");
        byte[] snapshot = bytes.ToArray();
        using var document = JsonDocument.Parse(SourceAssetBytes.Json(snapshot), new JsonDocumentOptions { MaxDepth = 8 });
        var root = document.RootElement; Fields(root, "schemaVersion", "purpose", "entries");
        if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
            Text(root, "purpose") != "fixed-equivalent-four-root-stage-routing-no-new-skill-admission")
            throw new InvalidDataException("playable_stage_header");
        var entries = root.GetProperty("entries");
        if (entries.ValueKind != JsonValueKind.Array || entries.GetArrayLength() != 4)
            throw new InvalidDataException("playable_stage_root_count");
        var roots = new List<Root>(); var stages = new List<Stage>();
        var rootIds = new HashSet<int>(); var stageIds = new HashSet<int>();
        foreach (var entry in entries.EnumerateArray())
        {
            Fields(entry, "rootSkillId", "displaySkillId", "rowProvider", "clockProvider", "childStage", "stages");
            int id = entry.GetProperty("rootSkillId").GetInt32(), display = entry.GetProperty("displaySkillId").GetInt32();
            int child = entry.GetProperty("childStage").GetInt32();
            if (id <= 0 || display <= 0 || child < 0 || !rootIds.Add(id)) throw new InvalidDataException("playable_stage_root_domain");
            RowProvider provider = Text(entry, "rowProvider") switch
            {
                "luohan" => RowProvider.Luohan, "jiaye" => RowProvider.Jiaye,
                "wenshu" => RowProvider.Wenshu, "fuhu" => RowProvider.Fuhu,
                _ => throw new InvalidDataException("playable_stage_provider")
            };
            ClockProvider clock = Text(entry, "clockProvider") switch
            {
                "none" => ClockProvider.None, "profile" => ClockProvider.Profile, "jiaye" => ClockProvider.Jiaye,
                _ => throw new InvalidDataException("playable_stage_clock")
            };
            var configuredStages = entry.GetProperty("stages");
            if (configuredStages.ValueKind != JsonValueKind.Array || configuredStages.GetArrayLength() is < 1 or > 3)
                throw new InvalidDataException("playable_stage_count");
            var ids = new List<int>();
            foreach (var stage in configuredStages.EnumerateArray())
            {
                Fields(stage, "skillId", "admission"); int skill = stage.GetProperty("skillId").GetInt32();
                if (skill <= 0 || !stageIds.Add(skill)) throw new InvalidDataException("playable_stage_duplicate_or_domain");
                AdmissionSelector admission = Text(stage, "admission") switch
                {
                    "always" => AdmissionSelector.Always,
                    "profile-admit177" => AdmissionSelector.ProfileAdmit177,
                    "profile-admit178" => AdmissionSelector.ProfileAdmit178,
                    _ => throw new InvalidDataException("playable_stage_admission")
                };
                ids.Add(skill); stages.Add(new(skill, id, provider, admission));
            }
            if (!ids.Contains(id) || (child != 0 && (child == id || !ids.Contains(child))) ||
                (child == 0) != (clock == ClockProvider.None)) throw new InvalidDataException("playable_stage_topology");
            roots.Add(new(id, display, provider, clock, child, Array.AsReadOnly(ids.ToArray())));
        }
        if (stages.Count != 10) throw new InvalidDataException("playable_stage_total_count");
        // These are runtime capability/admission bindings, not resource-byte pins.
        foreach(var configured in roots)
        {
            var binding=configured.RootSkillId switch
            {
                35=>(11069,RowProvider.Luohan,ClockProvider.Profile,177,new[]{35,177,178}),
                36=>(11070,RowProvider.Jiaye,ClockProvider.Jiaye,179,new[]{36,179,180}),
                39=>(11073,RowProvider.Wenshu,ClockProvider.None,0,new[]{39,184,185}),
                46=>(11046,RowProvider.Fuhu,ClockProvider.None,0,new[]{46}),
                _=>throw new InvalidDataException("playable_stage_ownership")
            };
            if(configured.DisplaySkillId!=binding.Item1||configured.Provider!=binding.Item2||
                configured.Clock!=binding.Item3||configured.ChildStage!=binding.Item4||
                !configured.Stages.SequenceEqual(binding.Item5))throw new InvalidDataException("playable_stage_ownership");
        }
        foreach(var configured in stages)
        {
            var admission=configured.SkillId switch
            {177 or 179=>AdmissionSelector.ProfileAdmit177,178 or 180=>AdmissionSelector.ProfileAdmit178,_=>AdmissionSelector.Always};
            if(configured.Admission!=admission)throw new InvalidDataException("playable_stage_admission_owner");
        }
        return new(roots.ToArray(), stages.ToArray());
    }
    private static string Text(JsonElement entry, string name) =>
        entry.GetProperty(name).ValueKind == JsonValueKind.String && entry.GetProperty(name).GetString() is { Length: > 0 and <= 128 } value
            ? value : throw new InvalidDataException("playable_stage_text");
    private static void Fields(JsonElement entry, params string[] expected)
    {
        if (entry.ValueKind != JsonValueKind.Object) throw new InvalidDataException("playable_stage_object");
        var actual = entry.EnumerateObject().Select(p => p.Name).ToArray();
        if (actual.Length != expected.Length || actual.Distinct(StringComparer.Ordinal).Count() != actual.Length ||
            actual.Except(expected, StringComparer.Ordinal).Any()) throw new InvalidDataException("playable_stage_fields");
    }
}
