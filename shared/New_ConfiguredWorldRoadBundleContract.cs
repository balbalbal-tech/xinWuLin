using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Integrity audit, not renderer acceptance, source collision equivalence or map admission.</summary>
public sealed record NewConfiguredRoadBundleAudit(string MapSha256,string NavigationSha256,string GroundSha256,
    string RenderingSha256,int TextureCount,uint ClientMapId=168)
{
    public bool RuntimeAdmitted=>false;
    public string AdmissionCode=>NewConfiguredWorldNavigationPolicy.PendingCodeFor(ClientMapId);
}

/// <summary>Independent NEW168 four-file contract. Never weakens the native bundle validator.</summary>
public static class NewConfiguredWorldRoadBundleContract
{
    public static NewConfiguredRoadBundleAudit Verify(NewConfiguredMap row,string profile,string revision,
        ReadOnlyMemory<byte> mapBytes,ReadOnlyMemory<byte> candidateBytes,ReadOnlyMemory<byte> groundBytes,
        ReadOnlyMemory<byte> renderingBytes,Func<string,byte[]> readTexture)
    {
        ArgumentNullException.ThrowIfNull(readTexture);
        NewConfiguredWorldNavigationPolicy.ValidateSelection(row,profile,revision);
        var pin=NewConfiguredRoadProfileRegistry.Require(row.ClientMapId);
        var e=row.ExperimentalNavigation??throw Bad("selection_missing");
        var pins=e.Bundle??throw Bad("four_sidecar_pins_missing");
        byte[] map=Snapshot(mapBytes,row.ResourceDirectory+"/map.json",pins.MapSha256,normalizeJsonText:true);
        byte[] ground=Snapshot(groundBytes,row.ResourceDirectory+"/ground.json.gz",pins.GroundSha256);
        byte[] rendering=Snapshot(renderingBytes,row.ResourceDirectory+"/rendering.json.gz",pins.RenderingSha256);
        // The immutable candidate pin also binds its complete source proof, not only its coordinates.
        _=NewConfiguredWorldRoadNavigationAdapter.Compile(row,profile,revision,candidateBytes);
        using var m=JsonDocument.Parse(map,new JsonDocumentOptions{MaxDepth=64});
        using var g=NewMapBundleIdentityContract.ParseSidecar(ground);
        using var r=NewMapBundleIdentityContract.ParseSidecar(rendering);
        foreach(var doc in new[]{m,g,r})
        {
            var v=doc.RootElement;NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(v);
            if(v.GetProperty("schemaVersion").GetInt32()!=1)throw Bad("schema");
            if(v.GetProperty("sourceCommit").GetString()!=revision)throw Bad("revision");
        }
        var root=m.RootElement;
        if(root.GetProperty("id").GetUInt32()!=pin.ResourceId||
            root.GetProperty("name").GetString()!=pin.ResourceName||row.SceneIdentity!=pin.SceneIdentity)
            throw Bad("map_identity");
        var sources=root.GetProperty("sources");
        if(sources.GetProperty(pin.SceneIdentity).GetString()!=pin.Source.SceneSha256||
            sources.GetProperty(pin.MeshSourcePath).GetString()!=pin.Source.MeshSha256)
            throw Bad("source_proof");
        foreach(var sidecar in new[]{g.RootElement,r.RootElement})
            if(sidecar.GetProperty("sourceSceneSha256").GetString()!=pin.Source.SceneSha256)throw Bad("sidecar_scene");
        // The old rounded embedded road projection is render-export metadata, not the selected navigation.
        // It must not claim a recovered native bake, and this class never executes it.
        if(root.TryGetProperty("navigation",out var embedded)&&
            (embedded.GetProperty("kind").GetString()!="source-road-collider-triangles"||embedded.GetProperty("sourceBinaryNavMeshDecoded").GetBoolean()))
            throw Bad("embedded_native_claim");
        var textures=root.GetProperty("textures");
        if(textures.ValueKind!=JsonValueKind.Object)throw Bad("textures_shape");
        int count=0;var paths=new HashSet<string>(StringComparer.Ordinal);
        foreach(var texture in textures.EnumerateObject())
        {
            if(++count>4096)throw Bad("textures_budget");
            string path=texture.Value.GetProperty("path").GetString()??"";
            if(!path.StartsWith("res://assets/maps/textures/",StringComparison.Ordinal)||!path.EndsWith(".png",StringComparison.Ordinal)||!paths.Add(path))throw Bad("texture_path");
            _=NewConfiguredWorldAssetBudget.MaximumBytes(path); // Reject traversal before invoking any reader.
            string hash=texture.Value.GetProperty("sha256").GetString()??"";NewConfiguredWorldNavigationPolicy.Digest(hash);
            byte[] supplied=readTexture(path)??throw Bad("texture_missing");
            _=Snapshot(supplied,path,hash);
        }
        if(count==0)throw Bad("textures_empty");
        return new(pins.MapSha256,e.ArtifactSha256,pins.GroundSha256,pins.RenderingSha256,count,row.ClientMapId);
    }
    private static byte[] Snapshot(ReadOnlyMemory<byte> bytes,string path,string expected,bool normalizeJsonText=false)
    {
        if(bytes.Length is <1||bytes.Length>NewConfiguredWorldAssetBudget.MaximumBytes(path))throw Bad("asset_budget");
        byte[] snapshot=bytes.ToArray();NewConfiguredWorldAssetBudget.Validate(path,snapshot);
        string actual=Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant();
        if(actual==expected)return snapshot; // Original bytes remain the fast path.
        if(normalizeJsonText)
        {
            // map.json is repository text: checkout CRLF and an optional UTF-8 BOM are not content changes.
            // Keep the complete pinned JSON bytes after only this narrow normalization. Do not apply it
            // to gzip sidecars or binary PNGs, and do not ignore any JSON field, number or escaped string.
            int start=snapshot.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0;
            int length=0;
            for(int i=start;i<snapshot.Length;i++)
            {
                if(snapshot[i]==(byte)'\r'&&i+1<snapshot.Length&&snapshot[i+1]==(byte)'\n')continue;
                snapshot[length++]=snapshot[i];
            }
            if(length!=snapshot.Length)Array.Resize(ref snapshot,length);
        }
        string normalized=Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant();
        if(normalized!=expected)throw Bad($"asset_digest:path={path};expected={expected};actual={actual};bytes={bytes.Length};normalized={normalized};normalizedBytes={snapshot.Length}");
        return snapshot;
    }
    private static InvalidDataException Bad(string reason)=>new("configured_world_road_bundle_"+reason);
}
