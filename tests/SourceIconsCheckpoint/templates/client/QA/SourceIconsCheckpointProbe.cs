using Godot;
using Jianxia2.Client.UI;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// NEW checkpoint: real SourceIcons and original assets. No substitute loader,
// fake NativeIcons cache, forced GC, Host, or inherited runtime PASS.
public partial class SourceIconsCheckpointProbe : Node
{
    private sealed record IconSpec(string Key,string Texture,Rect2 Region,Rect2 Margin);
    private static readonly string[] Manifests=[
        "res://assets/ui/source/runtime-item-icons.json",
        "res://assets/ui/source/runtime-skill-ui.json"];
    private const string LegacyImage="res://assets/ui/source_icons.png";

    public override async void _Ready()
    {
        try{await Run();GetTree().Quit(0);}
        catch(Exception error){GD.PrintErr("NEW_SOURCE_ICONS_CHECKPOINT_FAIL "+error);GetTree().Quit(1);}
    }

    private async Task Run()
    {
        string output=OS.GetEnvironment("SOURCE_ICONS_CHECKPOINT_OUTPUT");
        string diskAssembly=OS.GetEnvironment("SOURCE_ICONS_CHECKPOINT_ASSEMBLY");
        if(output.Length==0||diskAssembly.Length==0)throw new InvalidOperationException("explicit_output_and_actual_assembly_paths_required");
        Directory.CreateDirectory(output);var checks=new List<string>();
        void Check(bool ok,string label)
        {if(!ok)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS NEW_SOURCE_ICONS "+label);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(){await Frame();await Frame();}
        long Native()=>checked((long)Performance.GetMonitor(Performance.Monitor.MemoryStatic));
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();

        var assembly=typeof(SourceIcons).Assembly;Guid runtimeMvid=assembly.ManifestModule.ModuleVersionId,diskMvid,codeViewGuid;
        using(var stream=File.OpenRead(diskAssembly))
        using(var pe=new PEReader(stream))
        {
            var metadata=pe.GetMetadataReader();diskMvid=metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
            var entries=pe.ReadDebugDirectory().Where(e=>e.Type==DebugDirectoryEntryType.CodeView).ToArray();
            Check(entries.Length==1,"disk_assembly_has_one_portable_pdb_binding");
            codeViewGuid=pe.ReadCodeViewDebugDirectoryData(entries[0]).Guid;
        }
        Check(runtimeMvid==diskMvid,"loaded_production_module_matches_explicit_disk_assembly");
        string assemblySha=Hash(File.ReadAllBytes(diskAssembly));
        string sourceSha=Hash(File.ReadAllBytes(ProjectSettings.GlobalizePath("res://UI/SourceIcons.cs")));
        string pdbPath=Path.ChangeExtension(diskAssembly,".pdb"),pdbSha=Hash(File.ReadAllBytes(pdbPath));
        var sourceDocuments=new Dictionary<string,string>(StringComparer.Ordinal);
        using(var pdbStream=File.OpenRead(pdbPath))
        using(var provider=MetadataReaderProvider.FromPortablePdbStream(pdbStream))
        {
            var metadata=provider.GetMetadataReader();var header=metadata.DebugMetadataHeader!;
            Check(new Guid(header.Id.Take(16).ToArray())==codeViewGuid,"portable_pdb_matches_actual_disk_assembly_codeview_id");
            foreach(string relative in new[]{"UI/SourceIcons.cs","QA/SourceIconsCheckpointProbe.cs"})
            {
                string expectedPath=ProjectSettings.GlobalizePath("res://"+relative);
                var docs=metadata.Documents.Select(h=>metadata.GetDocument(h)).Where(d=>Path.GetFullPath(metadata.GetString(d.Name))==Path.GetFullPath(expectedPath)).ToArray();
                Check(docs.Length==1,"portable_pdb_contains_exact_original_source_path_"+relative);
                var document=docs[0];
                Check(metadata.GetGuid(document.HashAlgorithm)==new Guid("8829d00f-11b8-4213-878b-770e8597ac16"),"portable_pdb_uses_sha256_"+relative);
                byte[] checksum=metadata.GetBlobBytes(document.Hash),actual=SHA256.HashData(File.ReadAllBytes(expectedPath));
                Check(checksum.SequenceEqual(actual),"actual_compiled_source_checksum_matches_frozen_bytes_"+relative);
                sourceDocuments[relative]=Convert.ToHexString(checksum).ToLowerInvariant();
            }
        }
        var loadedField=typeof(SourceIcons).GetField("_nativeLoaded",BindingFlags.NonPublic|BindingFlags.Static)!;
        Check(loadedField.GetValue(null) is false,"fresh_process_has_not_initialized_source_icons");

        var specs=new List<IconSpec>();var manifestCounts=new List<int>();var assetHashes=new Dictionary<string,string>(StringComparer.Ordinal);
        foreach(string manifest in Manifests)
        {
            Check(Godot.FileAccess.FileExists(manifest),"original_manifest_present_"+Path.GetFileName(manifest));
            assetHashes[manifest]=Hash(File.ReadAllBytes(ProjectSettings.GlobalizePath(manifest)));
            using var document=JsonDocument.Parse(Godot.FileAccess.GetFileAsString(manifest));int count=0;
            foreach(var property in document.RootElement.GetProperty("icons").EnumerateObject())
            {
                var icon=property.Value;string file=icon.GetProperty("texture").GetString()!;
                Check(file.StartsWith("res://assets/ui/source/",StringComparison.Ordinal)&&file.EndsWith(".png",StringComparison.Ordinal)&&
                    !file.Contains('\\')&&file[6..].Split('/').All(part=>part.Length>0&&part!="."&&part!=".."),"canonical_full_texture_path_"+property.Name);
                var r=icon.GetProperty("rect");var p=icon.GetProperty("padding");
                specs.Add(new(property.Name,file,new(r[0].GetSingle(),r[1].GetSingle(),r[2].GetSingle(),r[3].GetSingle()),
                    new(p[0].GetSingle(),p[1].GetSingle(),p[0].GetSingle()+p[2].GetSingle(),p[1].GetSingle()+p[3].GetSingle())));count++;
            }
            manifestCounts.Add(count);
        }
        Check(manifestCounts.SequenceEqual(new[]{26,414})&&specs.Count==440&&specs.Select(s=>s.Key).Distinct(StringComparer.Ordinal).Count()==440,"all_440_original_icon_keys_without_manifest_collision");
        var paths=specs.Select(s=>s.Texture).Distinct(StringComparer.Ordinal).OrderBy(p=>p,StringComparer.Ordinal).ToArray();
        Check(paths.Length==6,"two_real_manifests_reference_six_unique_bases");
        var imported=new Dictionary<string,bool>(StringComparer.Ordinal);
        foreach(string path in paths)
        {Check(Godot.FileAccess.FileExists(path),"original_png_present_"+Path.GetFileName(path));imported[path]=ResourceLoader.Exists(path);assetHashes[path]=Hash(File.ReadAllBytes(ProjectSettings.GlobalizePath(path)));}

        long before=Native();_ = SourceIcons.Get(specs[0].Key);long after=Native();
        Check(before>0&&after>before,"native_memory_metric_and_real_initial_allocation_positive_control");
        Check(loadedField.GetValue(null) is true,"real_production_loader_initialized");
        var actualIcons=new Dictionary<string,AtlasTexture>(StringComparer.Ordinal);
        var bases=new Dictionary<string,Texture2D>(StringComparer.Ordinal);var ids=new Dictionary<string,ulong>(StringComparer.Ordinal);
        foreach(var spec in specs)
        {
            Check(SourceIcons.Get(spec.Key) is AtlasTexture,"actual_original_atlas_icon_"+spec.Key);
            var icon=(AtlasTexture)SourceIcons.Get(spec.Key)!;Texture2D texture=icon.Atlas;
            if(texture is null)throw new InvalidOperationException("actual_base_required_"+spec.Key);
            Check(GodotObject.IsInstanceValid(texture),"actual_base_alive_"+spec.Key);
            ulong id=texture.GetInstanceId();
            if(ids.TryGetValue(spec.Texture,out ulong earlier))Check(earlier==id,"same_path_reuses_same_native_base_"+spec.Key);
            else{ids[spec.Texture]=id;bases[spec.Texture]=texture;}
            Check(icon.Region==spec.Region&&icon.Margin==spec.Margin&&icon.FilterClip&&
                icon.GetWidth()==(int)(spec.Region.Size.X+spec.Margin.Size.X)&&icon.GetHeight()==(int)(spec.Region.Size.Y+spec.Margin.Size.Y),"unchanged_original_region_padding_filter_size_"+spec.Key);
            Check(ReferenceEquals(icon,SourceIcons.Get(spec.Key)),"repeated_lookup_reuses_static_icon_wrapper_"+spec.Key);actualIcons.Add(spec.Key,icon);
        }
        Check(ids.Count==6&&ids.Values.Distinct().Count()==6,"exactly_six_distinct_native_base_objects");
        var cache=(Dictionary<string,Texture2D>)typeof(SourceIcons).GetField("NativeIcons",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
        Check(cache.Count==440,"real_static_native_icons_cache_contains_all_original_keys");

        // Native sample precedes image comparison allocations. Distinct native
        // bases are measured, not a claim to count loader API invocations.
        File.WriteAllText(Path.Combine(output,"initial-load.json"),JsonSerializer.Serialize(new{status="new-diagnostic-not-test-pass",beforeNativeBytes=before,afterNativeBytes=after,deltaNativeBytes=after-before,uniqueNativeBases=ids.Count,loaderApiCallsMeasured=false,importedBranches=imported,assetHashes,sourceSha,assemblySha,pdbSha,codeViewGuid,sourceDocuments,runtimeMvid,diskMvid},new JsonSerializerOptions{WriteIndented=true}));
        long uniqueDecodedBytes=0;int paddedIcons=0;
        foreach(string path in paths)
        {
            using var source=Image.LoadFromFile(ProjectSettings.GlobalizePath(path));
            Check(source.GetWidth()==2048&&source.GetHeight()==2048&&source.GetFormat()==Image.Format.Rgba8,"original_2048_rgba8_base_"+Path.GetFileName(path));
            uniqueDecodedBytes+=source.GetData().LongLength;
            foreach(var spec in specs.Where(s=>s.Texture==path))
            {
                Check(spec.Region.Position.X==(int)spec.Region.Position.X&&spec.Region.Position.Y==(int)spec.Region.Position.Y&&spec.Region.Size.X==(int)spec.Region.Size.X&&spec.Region.Size.Y==(int)spec.Region.Size.Y,"integer_original_crop_"+spec.Key);
                using var expected=source.GetRegion(new Rect2I((int)spec.Region.Position.X,(int)spec.Region.Position.Y,(int)spec.Region.Size.X,(int)spec.Region.Size.Y));
                using var actual=actualIcons[spec.Key].GetImage();
                Check(actual is not null&&actual.GetSize()==expected.GetSize()&&actual.GetFormat()==expected.GetFormat()&&actual.GetData().SequenceEqual(expected.GetData()),"actual_crop_bytes_match_original_png_"+spec.Key);
                if(spec.Margin!=default(Rect2))paddedIcons++;
            }
        }
        Check(uniqueDecodedBytes==6L*2048*2048*4&&paddedIcons==44,"six_original_payloads_96mib_and_44_padded_icons");

        var ownerOne=new Control();var ownerTwo=new Control();AddChild(ownerOne);AddChild(ownerTwo);
        foreach(var icon in actualIcons.Values.Take(8))
        {ownerOne.AddChild(new TextureRect{Texture=icon});ownerTwo.AddChild(new TextureRect{Texture=icon});}
        ownerOne.QueueFree();await Frames();
        Check(!GodotObject.IsInstanceValid(ownerOne),"first_consumer_node_freed_after_two_frames");
        Check(actualIcons.Values.All(GodotObject.IsInstanceValid)&&bases.Values.All(GodotObject.IsInstanceValid),"closing_first_consumer_preserves_static_shared_icons_and_bases");
        ownerTwo.QueueFree();await Frames();
        Check(!GodotObject.IsInstanceValid(ownerTwo),"last_consumer_node_freed_after_two_frames");
        Check(specs.All(s=>ReferenceEquals(SourceIcons.Get(s.Key),actualIcons[s.Key]))&&bases.All(p=>p.Value.GetInstanceId()==ids[p.Key]),"closing_last_control_preserves_static_icon_and_base_ownership");
        Check(SourceIcons.Get("__NEW_SOURCE_ICONS_UNKNOWN_KEY__") is null,"unknown_key_keeps_null_behavior");

        Check(Godot.FileAccess.FileExists(LegacyImage),"original_legacy_fallback_png_present");
        Check(!cache.ContainsKey("icon_sit"),"legacy_fixture_key_is_not_a_static_native_cache_icon");
        assetHashes[LegacyImage]=Hash(File.ReadAllBytes(ProjectSettings.GlobalizePath(LegacyImage)));
        // These two AtlasTextures were created by the fallback Get branch for
        // this fixture only. No production/native-cache icon/base is disposed.
        Texture2D legacyBase;
        using(var legacy=SourceIcons.Get("icon_sit") as AtlasTexture)
        {
            Check(legacy is not null,"real_legacy_region_fallback_loads");
            legacyBase=legacy!.Atlas;ulong legacyBaseId=legacyBase.GetInstanceId();
            using(var source=Image.LoadFromFile(ProjectSettings.GlobalizePath(LegacyImage)))
            using(var expected=source.GetRegion(new Rect2I(921,104,100,92)))
            using(var actual=legacy.GetImage())Check(actual.GetData().SequenceEqual(expected.GetData()),"legacy_original_crop_bytes_survive_temporary_image_disposal");
            using var again=(AtlasTexture)SourceIcons.Get("icon_sit")!;
            Check(again.Atlas.GetInstanceId()==legacyBaseId&&legacy.Region==new Rect2(921,104,100,92)&&legacy.FilterClip,"legacy_base_stays_shared_with_original_region");
        }
        Check(GodotObject.IsInstanceValid(legacyBase),"legacy_static_base_survives_local_fallback_atlas_disposal");

        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,status="NEW-checkpoint-only",checks=checks.Count,assertions=checks,sourceSha,assemblySha,pdbSha,codeViewGuid,sourceDocuments,runtimeMvid,diskMvid,
            inheritedPass=false,fullClient=false,liveHost=false,forcedGC=false,actualCropPixels=true,screenRenderedPixels=false,display=DisplayServer.GetName(),uniqueNativeBases=ids.Count,uniqueDecodedBytes,paddedIcons,
            loaderApiCallsMeasured=false,importedBranches=imported,beforeNativeBytes=before,afterNativeBytes=after,deltaNativeBytes=after-before,assetHashes},new JsonSerializerOptions{WriteIndented=true}));
        GD.Print("NEW_SOURCE_ICONS_CHECKPOINT_PASS "+checks.Count);
    }
}
