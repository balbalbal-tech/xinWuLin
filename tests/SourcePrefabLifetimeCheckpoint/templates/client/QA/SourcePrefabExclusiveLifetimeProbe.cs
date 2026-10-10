using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// NEW isolated QA for the exact recovered production file. No historical PASS
// is inherited. Reflection observes the real renderer's ownership sets only;
// all allocations and retirement use its unmodified production entry points.
public partial class SourcePrefabExclusiveLifetimeProbe : Node
{
    private const string ProductionSha = "b46d5186b72fc27be0ba56fd47451b925c72d72b22ac0700779142c5c7521638";
    private const string SourceIconsSha = "b0fa7f268f6abfa2bb6f8a6921d70d7e4e348702ef6e3dd5c3c6168ab23ae002";
    private const long NativeGrowthLimit = 16L * 1024 * 1024;
    private static T Field<T>(SourcePrefabView view, string name) =>
        (T)(typeof(SourcePrefabView).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(view)
            ?? throw new InvalidOperationException("missing_production_field:" + name));
    private static long Monitor(Performance.Monitor monitor)
    {
        long value = checked((long)Performance.GetMonitor(monitor));
        if (value <= 0) throw new InvalidOperationException("native_monitor_unavailable:" + monitor);
        return value;
    }
    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    public override async void _Ready()
    {
        try { await Run(); GetTree().Quit(0); }
        catch (Exception error) { GD.PrintErr("NEW_SOURCE_PREFAB_EXCLUSIVE_FAIL " + error); GetTree().Quit(1); }
    }
    private async Task Run()
    {
        string output = OS.GetEnvironment("RENDERER_CHECKPOINT_OUTPUT");
        if (output.Length == 0) throw new InvalidOperationException("output_required");
        Directory.CreateDirectory(output);
        var checks = new List<string>();
        void Check(bool ok, string name)
        {
            if (!ok) throw new InvalidOperationException(name);
            checks.Add(name); GD.Print("PASS NEW_SOURCE_PREFAB_EXCLUSIVE " + name);
        }
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Frames() { await Frame(); await Frame(); }
        var producer = CombatTestRuntimeProducer.Capture(typeof(SourcePrefabView).Assembly);
        Check(producer.Mvid == producer.DiskMvid, "actual_runtime_mvid_matches_new_disk_producer");
        var portablePdb = RendererPortablePdbEvidence.Verify(producer.Path, ProductionSha, SourceIconsSha);
        Check(portablePdb.PeLinked && portablePdb.ExactProductionBytes && portablePdb.ExactSourceIconsBytes, "portable_pdb_pe_link_and_both_compiled_production_document_checksums_match");
        Check(Sha(File.ReadAllBytes(ProjectSettings.GlobalizePath("res://UI/SourcePrefabView.cs"))) == ProductionSha,
            "exact_recovered_production_file_not_modified");
        Check(OS.IsDebugBuild(), "official_editor_has_debug_native_monitors");
        Check(Monitor(Performance.Monitor.MemoryStatic) > 0 && Monitor(Performance.Monitor.ObjectCount) > 0,
            "native_memory_and_object_monitors_are_available_positive_controls");
        var originalTexturePaths = new List<string>();
        using (var manifest = JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://QA/RendererAssets.json")))
        {
            foreach (var asset in manifest.RootElement.GetProperty("assets").EnumerateArray())
            {
                string path = asset.GetProperty("path").GetString()!;
                byte[] bytes = File.ReadAllBytes(ProjectSettings.GlobalizePath(path));
                Check(bytes.LongLength == asset.GetProperty("bytes").GetInt64() && Sha(bytes) == asset.GetProperty("sha256").GetString(),
                    "exact_original_asset_" + Path.GetFileName(path));
                if (path.EndsWith(".png", StringComparison.Ordinal)) originalTexturePaths.Add(path);
            }
        }
        using var ids = new NativeObjectIdProbe();
        var host = new Control { Size = new Vector2(1280, 720) }; AddChild(host);
        Check(originalTexturePaths.Count == 10 && originalTexturePaths.All(path => !ResourceLoader.HasCached(path) && !ResourceLoader.Exists(path)),
            "ten_original_textures_are_unimported_and_uncached_before_default_positive_control");

        // The default API keeps its historical exported-resource behavior.
        // Retaining a real exported atlas/base is a positive control; this QA
        // explicitly releases those caller-owned references after the check.
        var normal = SourcePrefabView.Create(host, "LegacySkillForm");
        Check(!Field<bool>(normal, "_exclusiveTextureLifetime"), "omitted_argument_is_default_false");
        Check(Field<HashSet<ImageTexture>>(normal, "_ownedFallbackTextures").Count == 0 &&
              Field<HashSet<AtlasTexture>>(normal, "_ownedAtlasTextures").Count == 0,
            "default_view_does_not_claim_owned_texture_sets");
        var normalBases = Field<Dictionary<string, Texture2D>>(normal, "_textures").Values.Distinct().ToArray();
        var normalFallbacks = normalBases.OfType<ImageTexture>().ToArray();
        Check(normalFallbacks.Length == 10 && normalFallbacks.Length == normalBases.Length &&
              originalTexturePaths.All(path => !ResourceLoader.HasCached(path) && !ResourceLoader.Exists(path)),
            "default_cleanup_is_limited_to_ten_actual_uncached_fallback_image_textures");
        var normalAtlases = SourcePrefabView.Descendants(normal).OfType<SourcePrefabImage>()
            .Select(graphic => graphic.Texture).OfType<AtlasTexture>().Distinct().ToArray();
        Check(normal.SourceNodeCount > 100 && normalBases.Length == 10 && normalAtlases.Length > 0,
            "default_constructs_complete_real_source_form_and_ten_original_atlases");
        var normalIds = normalBases.Concat<Texture2D>(normalAtlases).Select(texture => texture.GetInstanceId()).ToArray();
        normal.QueueFree(); await Frames();
        Check(normalIds.All(ids.Alive), "default_close_preserves_caller_retained_original_resources");
        Check(normalBases.All(texture => texture.NativeInstance != IntPtr.Zero) && normalAtlases.All(texture => texture.NativeInstance != IntPtr.Zero),
            "default_close_does_not_dispose_exported_managed_peers");
        foreach (var atlas in normalAtlases) { atlas.Atlas = null; atlas.Dispose(); }
        foreach (var texture in normalFallbacks) texture.Dispose();
        await Frames();
        Check(normalIds.All(id => !ids.Alive(id)), "default_positive_control_cleanup_retires_only_fixture_owned_exports");

        // Register one exact original texture in ResourceLoader's cache to
        // exercise the real GD.Load borrowed/shared branch in the same form.
        const string sharedPath = "res://assets/ui/source/UI_Common_ad1d1c5a29.png";
        using var original = Image.LoadFromFile(ProjectSettings.GlobalizePath(sharedPath));
        using var shared = ImageTexture.CreateFromImage(original);
        shared.TakeOverPath(sharedPath);
        Check(ResourceLoader.HasCached(sharedPath) && ResourceLoader.Exists(sharedPath), "real_original_shared_texture_uses_resource_loader_branch");
        ulong sharedId = shared.GetInstanceId();
        var externalOwner = new TextureRect { Texture = shared, Size = new Vector2(16, 16) }; AddChild(externalOwner);
        var samples = new List<object>();
        var closedMemory = new List<long>();
        var closedObjects = new List<long>();
        long peakMemory = Monitor(Performance.Monitor.MemoryStatic);
        long baselineMemory = 0, baselineObjects = 0;
        for (int cycle = 0; cycle < 10; cycle++)
        {
            var view = SourcePrefabView.Create(host, "LegacySkillForm", exclusiveTextureLifetime: true);
            var bases = Field<Dictionary<string, Texture2D>>(view, "_textures");
            var ownedBases = Field<HashSet<ImageTexture>>(view, "_ownedFallbackTextures");
            var ownedAtlases = Field<HashSet<AtlasTexture>>(view, "_ownedAtlasTextures");
            Check(bases.Count == 10 && bases[sharedPath].GetInstanceId() == sharedId && !ownedBases.Contains(shared),
                "cycle_" + cycle + "_borrowed_original_is_never_claimed");
            Check(ownedBases.Count == 9 && ownedAtlases.Count > 0,
                "cycle_" + cycle + "_nine_raw_fallback_bases_are_really_owned");
            var graphic = SourcePrefabView.Descendants(view).OfType<SourcePrefabImage>().First(item => item.Texture is AtlasTexture);
            int beforeClone = ownedAtlases.Count;
            _ = view.CloneSubtree((Control)graphic.GetParent());
            Check(ownedAtlases.Count > beforeClone, "cycle_" + cycle + "_clone_uses_same_production_ownership_accounting");
            // External replacement must not be cleared or disposed as if owned.
            graphic.Texture = shared;
            var keepBases = ownedBases.ToArray(); var keepAtlases = ownedAtlases.ToArray();
            ulong[] baseIds = keepBases.Select(texture => texture.GetInstanceId()).ToArray();
            ulong[] atlasIds = keepAtlases.Select(texture => texture.GetInstanceId()).ToArray();
            Check(baseIds.All(ids.Alive) && atlasIds.All(ids.Alive), "cycle_" + cycle + "_live_id_positive_controls");
            await Frames();
            long openMemory = Monitor(Performance.Monitor.MemoryStatic), openObjects = Monitor(Performance.Monitor.ObjectCount);
            Check(openMemory > 0 && openObjects > 0, "cycle_" + cycle + "_open_native_samples_positive");
            peakMemory = Math.Max(peakMemory, openMemory);
            host.RemoveChild(view); // real _ExitTree cleanup, while Control is inspectable
            Check(ReferenceEquals(graphic.Texture, shared) && ids.Alive(sharedId) && shared.NativeInstance != IntPtr.Zero,
                "cycle_" + cycle + "_exit_preserves_external_graphic_replacement_and_shared_base");
            Check(ownedBases.Count == 0 && ownedAtlases.Count == 0 && bases.Count == 0,
                "cycle_" + cycle + "_owned_sets_cleared_on_exit");
            view.QueueFree(); await Frames(); // real Predelete after ExitTree is idempotent
            Check(baseIds.All(id => !ids.Alive(id)) && atlasIds.All(id => !ids.Alive(id)),
                "cycle_" + cycle + "_all_owned_native_ids_retired_after_two_frames");
            Check(keepBases.All(texture => texture.NativeInstance == IntPtr.Zero) && keepAtlases.All(texture => texture.NativeInstance == IntPtr.Zero),
                "cycle_" + cycle + "_original_owned_wrappers_disposed_without_gc");
            Check(ids.Alive(sharedId) && shared.NativeInstance != IntPtr.Zero,
                "cycle_" + cycle + "_borrowed_native_base_and_other_owner_survive");
            long memory = Monitor(Performance.Monitor.MemoryStatic), objects = Monitor(Performance.Monitor.ObjectCount);
            Check(memory > 0 && objects > 0, "cycle_" + cycle + "_closed_native_samples_positive");
            samples.Add(new { cycle, warmup = cycle < 2, openMemory, openObjects, closedMemory = memory, closedObjects = objects,
                ownedFallbackCount = baseIds.Length, ownedAtlasCount = atlasIds.Length, allOwnedIdsRetired = true, sharedStillAlive = true });
            if (cycle == 1) { baselineMemory = memory; baselineObjects = objects; }
            if (cycle >= 2) { closedMemory.Add(memory); closedObjects.Add(objects); }
        }
        Check(closedMemory.Count == 8, "eight_full_reopens_measured_after_two_warmups");
        long retainedGrowth = closedMemory.Max() - baselineMemory;
        Check(retainedGrowth <= NativeGrowthLimit, "retained_native_memory_growth_within_unchanged_16MiB_gate");
        Check(closedObjects[^1] <= closedObjects[0], "closed_native_object_count_does_not_accumulate_across_eight_reopens");
        externalOwner.QueueFree(); await Frames();
        Check(ids.Alive(sharedId), "borrowed_base_survives_other_owner_retirement_while_fixture_still_owns_it");
        host.QueueFree(); await Frames();
        File.WriteAllText(Path.Combine(output, "exclusive-result.json"), JsonSerializer.Serialize(new
        {
            passed = true, status = "NEW-isolated-renderer-verification", checks = checks.Count,
            sourceSha256 = ProductionSha, runtimeAssemblyPath = producer.Path, runtimeAssemblySha256 = producer.Sha256,
            portablePdb,
            runtimeAssemblyMvid = producer.Mvid, diskAssemblyMvid = producer.DiskMvid, runtimeAssemblyLoadKind = producer.LoadKind,
            completeOriginalForm = "LegacySkillForm", originalTextureCount = 10, warmups = 2, measuredCycles = 8,
            baselineMemory, baselineObjects, peakNativeMemory = peakMemory, retainedGrowth, nativeGrowthLimit = NativeGrowthLimit,
            closedNativeMemory = closedMemory, closedNativeObjects = closedObjects, samples, assertions = checks,
            borrowedOriginalStillAlive = ids.Alive(sharedId), originalResourceBytesVerified = true,
            observer = "original-native-GDScript-scalar-only", noDisposedPeerRehydration = true,
            historicalPassInherited = false, producerHistoricalIdentityClaimed = false,
            liveHost = false, gameplay = false, forcedGC = false, screenRenderedPixels = false
        }, new JsonSerializerOptions { WriteIndented = true }));
        GD.Print("NEW_SOURCE_PREFAB_EXCLUSIVE_PASS " + checks.Count);
    }
}
