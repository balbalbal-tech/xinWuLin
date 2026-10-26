using System.Text.Json;

namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Explicit experimental metadata, never a playable-map flag. Omission preserves the native-only v1 contract.</summary>
public sealed record NewConfiguredRoadCandidateSelection(string Kind,string Rule,string ArtifactSha256,
    string EntryPolicy,double EntryX,double EntryY,double EntryZ,NewConfiguredRoadBundlePins? Bundle=null);
public sealed record NewConfiguredRoadBundlePins(string MapSha256,string GroundSha256,string RenderingSha256);
public sealed record NewConfiguredNavigationStatus(string Kind,string Rule,bool OriginalNativeNavigation,
    bool RuntimeAdmitted,bool ExperimentalEvaluationAvailable,string Code);

/// <summary>Only an explicit finite integration-test launch may use registered road navigation; this is not production acceptance.</summary>
public static class NewConfiguredWorldNavigationPolicy
{
    public const uint RoadClientMapId=168,RoadSceneId=168,RoadResourceId=10168;
    public const string NativeKind="unity-native-navmesh-v16";
    public const string RoadKind="NEW-source-road-point-navigation-v1";
    public const string RoadRule="NEW-point-agent-on-source-road-v1";
    public const string RoadResource="10168_yanzhixiaozhu";
    public const string RoadArtifact="NEW-navigation168.json";
    public const string RoadArtifactSha256="72967e5e054038c9014404e92edd84a25c587f261c948d411ad743b9784e0dc9";
    public const string RoadEntryPolicy="NEW-max-triangle-inradius-entry-v1-not-original-spawn";
    public const string SourceRevision="10997606fbcb870f23762487239e6a5fa9f7db72";
    public const string SourceScene="Assets/AssetUse/Scene/10168_yanzhixiaozhu.unity";
    public const string SourceSceneSha256="10267ac22528406e66788ca58c9e114813aed4256596d5f03fbaf403f39d0b60";
    public const string SourceMeshSha256="956ac8a62cc7cdb4f6101cdf0b53e624628020a97dcd00d81ea60230e1d81671";
    public const string PendingCode="NEW168_pending_root_render_and_server_client_engine_acceptance";
    public static string PendingCodeFor(uint id)=>$"NEW{id}_pending_root_render_and_server_client_engine_acceptance";
    public const double EntryX=17.777938801303524,EntryY=0,EntryZ=8.04623803528476;

    public static void ValidateSelection(NewConfiguredMap row,string profile,string unityRevision)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(row.ExperimentalNavigation is not{} e)return;
        var pin=NewConfiguredRoadProfileRegistry.Require(row.ClientMapId);
        if(profile!=NewConfiguredWorldContract.Profile||unityRevision!=pin.Source.Revision||
            row.RuntimeMapId!=NewConfiguredWorldContract.RuntimeMapId(pin.ClientMapId)||
            row.SceneId!=pin.SceneId||row.ResourceName!=pin.ResourceName||row.Availability!="SourceReferenceConversionFailed"||
            row.NavigationSha256 is not null||row.EntryX is not null||row.EntryZ is not null||row.EntryPolicy is not null)
            throw Bad("scope_or_native_replacement");
        if(e.Kind!=RoadKind||e.Rule!=RoadRule||e.ArtifactSha256!=pin.ArtifactSha256||e.EntryPolicy!=RoadEntryPolicy||
            e.EntryX!=pin.EntryX||e.EntryY!=pin.EntryY||e.EntryZ!=pin.EntryZ)throw Bad("explicit_pinned_selection_required");
        if(e.Bundle is{} b){Digest(b.MapSha256);Digest(b.GroundSha256);Digest(b.RenderingSha256);}
    }

    public static NewConfiguredNavigationStatus Describe(NewConfiguredMap row,bool nativeRuntimeAdmitted=false,bool candidateLoaded=false,bool roadTestAdmitted=false)
    {
        if(row.ExperimentalNavigation is not null)
            return new(RoadKind,RoadRule,false,roadTestAdmitted,candidateLoaded,roadTestAdmitted?$"NEW{row.ClientMapId}_isolated_point_test_not_original_native":PendingCodeFor(row.ClientMapId));
        if(row.Availability==NewConfiguredWorldContract.NavigationReady)
            return new(NativeKind,"original-native-navigation",true,nativeRuntimeAdmitted,false,nativeRuntimeAdmitted?"native_admitted":"native_pending_assets");
        return new("unavailable","none",false,false,false,row.Availability);
    }

    /// <summary>Client cannot be tricked into mounting an experimental/unknown map by a server roster.</summary>
    public static void ValidateRuntimeMapSet(NewConfiguredWorldConfiguration configuration,IReadOnlyCollection<uint> ids,NewConfiguredWorldNavigationUse use=NewConfiguredWorldNavigationUse.NativeOnly)
    {
        ArgumentNullException.ThrowIfNull(configuration);ArgumentNullException.ThrowIfNull(ids);
        if(configuration.Profile!=NewConfiguredWorldContract.Profile||ids.Count>NewConfiguredWorldContract.MaximumMaps||ids.Distinct().Count()!=ids.Count)
            throw Bad("runtime_roster_scope");
        var rows=configuration.Maps.ToDictionary(m=>m.ClientMapId);
        foreach(uint id in ids)
            if(!rows.TryGetValue(id,out var row))throw Bad("runtime_unknown_map");
            else {ValidateSelection(row,configuration.Profile,configuration.UnityRevision);RequireRuntimeAdmission(row,use);}
    }

    public static void RequireRuntimeAdmission(NewConfiguredMap row,NewConfiguredWorldNavigationUse use=NewConfiguredWorldNavigationUse.NativeOnly)
    {
        if(row.ExperimentalNavigation is not null)
        {
            ValidateSelection(row,NewConfiguredWorldContract.Profile,SourceRevision);
            if(!NewConfiguredWorldNavigationUseParser.AllowsRoadMap(use,row.ClientMapId)||row.ExperimentalNavigation.Bundle is null)throw Bad(PendingCodeFor(row.ClientMapId));
        }
        else if(row.Availability!=NewConfiguredWorldContract.NavigationReady)throw Bad("runtime_unavailable");
    }

    public static (double X,double Z) ConfiguredEntry(NewConfiguredMap row)=>row.ExperimentalNavigation is{} e?(e.EntryX,e.EntryZ):(row.EntryX??throw Bad("entry_missing"),row.EntryZ??throw Bad("entry_missing"));

    public static void RejectDuplicateProperties(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object)
        {
            var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var p in value.EnumerateObject()){if(!keys.Add(p.Name))throw Bad("duplicate_property");RejectDuplicateProperties(p.Value);}
        }
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())RejectDuplicateProperties(item);
    }
    internal static void Digest(string? value)
    {if(value is not{Length:64}||value.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("digest");}
    internal static InvalidDataException Bad(string reason)=>new("configured_world_navigation_"+reason);
}
