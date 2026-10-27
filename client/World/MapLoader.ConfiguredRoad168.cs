using Godot;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;

public partial class MapLoader
{
    private NewConfiguredWorldRoadNavigationAdapter? _experimentalRoad;
    private NewConfiguredPointRoadPresentationMotion? _roadPresentation;
    public bool UsesExperimentalPointRoad=>_experimentalRoad is not null;
    // Not called by LoadMap or native LoadConfiguredWorldMap. This path needs BOTH metadata and an explicit NEW test launch.
    public void LoadConfiguredWorldRoad168Map(NewConfiguredMap row,string profile,string revision,NewConfiguredWorldNavigationUse use)
    {if(row.ClientMapId!=168)throw new InvalidDataException("NEW_source_road_legacy_entry_scope");LoadConfiguredWorldRoadMap(row,profile,revision,use);}
    public void LoadConfiguredWorldRoadMap(NewConfiguredMap row,string profile,string revision,NewConfiguredWorldNavigationUse use)=>LoadConfiguredWorldRoadMap(row,profile,revision,use,null);
    public void LoadConfiguredWorldRoadMap(NewConfiguredMap row,string profile,string revision,NewConfiguredWorldNavigationUse use,string? expectedNavigationIdentity)
    {
        var pin=NewConfiguredRoadProfileRegistry.Require(row.ClientMapId);
        NewConfiguredWorldNavigationPolicy.ValidateSelection(row,profile,revision);
        NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,use);
        if(row.ExperimentalNavigation is null)throw new InvalidDataException("NEW_source_road_explicit_selection_required");
        string directory=row.ResourceDirectory;
        byte[] mapBytes=ReadConfiguredWorldAsset(directory+"/map.json");
        byte[] groundBytes=ReadConfiguredWorldAsset(directory+"/ground.json.gz");
        byte[] renderingBytes=ReadConfiguredWorldAsset(directory+"/rendering.json.gz");
        byte[] candidate;
        using(var file=Godot.FileAccess.Open(directory+"/"+pin.ArtifactFile,Godot.FileAccess.ModeFlags.Read))
        {
            if(file is null)throw new FileNotFoundException("NEW source road navigation candidate missing");
            ulong length=file.GetLength();if(length is 0 or >2*1024*1024)throw new InvalidDataException("NEW_source_road_navigation_budget");
            candidate=file.GetBuffer((long)length);if((ulong)candidate.Length!=length||file.GetLength()!=length)throw new InvalidDataException("NEW_source_road_navigation_changed");
        }
        if(expectedNavigationIdentity is not null&&NewConfiguredJsonInput.NavigationIdentity(candidate,false)!=expectedNavigationIdentity)
            throw new InvalidDataException("configured_world_navigation_identity_changed");
        var textureSnapshots=new Dictionary<string,byte[]>(StringComparer.Ordinal);
        _=NewConfiguredWorldRoadBundleContract.Verify(row,profile,revision,mapBytes,candidate,groundBytes,renderingBytes,
            path=>{byte[] bytes=ReadConfiguredWorldAsset(path);textureSnapshots.Add(path,bytes);return bytes;});
        var road=NewConfiguredWorldRoadNavigationAdapter.Compile(row,profile,revision,candidate);
        using var mapDocument=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(mapBytes));
        using var groundDocument=NewMapBundleIdentityContract.ParseSidecar(groundBytes);
        using var renderingDocument=NewMapBundleIdentityContract.ParseSidecar(renderingBytes);
        using var roadDocument=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(candidate));
        var root=mapDocument.RootElement;var ground=SourceGroundSampler.FromJson(groundDocument.RootElement);
        var entry=road.EntryCandidate;
        // Real ground coverage is an additional presentation check, never a replacement authority or synthetic plane.
        foreach(var offset in new[]{(0d,0d),(.05,0d),(-.05,0d),(0d,.05),(0d,-.05),(.05,.05),(.05,-.05),(-.05,.05),(-.05,-.05)})
        {
            if(!road.Contains(entry.X+offset.Item1,entry.Z+offset.Item2)||
                !ground.TrySampleActorGround(new((float)(entry.X+offset.Item1),(float)entry.Y,(float)(entry.Z+offset.Item2)),out float y)||!float.IsFinite(y))
                throw new InvalidDataException("NEW_source_road_entry_real_ground_coverage");
        }
        var geometry=roadDocument.RootElement.GetProperty("geometry");
        var vv=geometry.GetProperty("verticesUnityXYZ");var indices=geometry.GetProperty("triangleIndices").EnumerateArray().Select(x=>x.GetInt32()).ToArray();
        var vertices=new Vector3[vv.GetArrayLength()/3];
        for(int i=0;i<vertices.Length;i++)vertices[i]=new((float)vv[i*3].GetDouble(),(float)vv[i*3+1].GetDouble(),-(float)vv[i*3+2].GetDouble());
        // Only after all CPU/hash/source/entry inputs passed: retire the prior scene and build exact source-art resources.
        UnloadMap();_experimentalRoad=road;_roadPresentation=new(road,entry.X,entry.Z);_sourceGround=ground;
        MapId=checked((int)pin.ResourceId);MapName=row.ResourceName;DisplayName=row.DisplayName;Name="NEW_PointRoad"+row.ClientMapId;
        CameraSize=root.GetProperty("camera").GetProperty("size").GetSingle();
        var statistics=root.GetProperty("statistics");SourceSpriteCount=statistics.GetProperty("visibleSpriteRenderers").GetInt32();
        SourceTileCellCount=statistics.GetProperty("sourceTileCells").GetInt32();VisibleTileCellCount=statistics.GetProperty("visibleTileCells").GetInt32();TilemapCount=statistics.GetProperty("sourceTilemaps").GetInt32();
        SourceSpawn=new((float)entry.X,(float)entry.Z);
        float minX=vertices.Min(p=>p.X),maxX=vertices.Max(p=>p.X),minZ=vertices.Min(p=>-p.Z),maxZ=vertices.Max(p=>-p.Z);
        SourceBounds=new(minX,minZ,maxX-minX,maxZ-minZ); // Bounds are diagnostics/camera only, never walkable terrain.
        foreach(var texture in root.GetProperty("textures").EnumerateObject())
        {
            using var image=new Image();string path=texture.Value.GetProperty("path").GetString()!;
            if(image.LoadPngFromBuffer(textureSnapshots[path])!=Error.Ok)throw new InvalidDataException("NEW_source_road_texture_decode");
            _textures.Add(texture.Name,ImageTexture.CreateFromImage(image));
        }
        AddSourceRenderers(renderingDocument.RootElement);
        var faces=indices.Select(i=>vertices[i]).ToArray();
        var shape=new ConcavePolygonShape3D{BackfaceCollision=true};shape.SetFaces(faces);
        var body=new StaticBody3D{Name="NEW_source_road_OriginalRoadPointPickingSurface",CollisionLayer=1,CollisionMask=0};
        body.AddChild(new CollisionShape3D{Shape=shape});AddChild(body);
        GD.Print($"MAP_LOADED id={MapId} sprites={SourceSpriteCount} batches={BatchCount} textures={_textures.Count} NEW_point_road_triangles={pin.Source.TriangleCount} radius=0 original_native=false height_clearance=false dynamic_obstacles_unrestored=true");
    }

    public void ResetConfiguredRoadPresentation(double x,double z)=>_roadPresentation?.Reset(x,z);
    public void TargetConfiguredRoadPresentation(double x,double z)
    {if(_roadPresentation is null)throw new InvalidOperationException("NEW_source_road_presentation_not_loaded");_roadPresentation.Retarget(x,z);}
    public (Vector3 Point,bool Moving) AdvanceConfiguredRoadPresentation(double delta)
    {
        if(_roadPresentation is null)throw new InvalidOperationException("NEW_source_road_presentation_not_loaded");
        bool moving=_roadPresentation.Moving;var p=_roadPresentation.Advance(delta);
        return (new((float)p.X,(float)(p.Y+.29),-(float)p.Z),moving);
    }

    public Vector3 RenderConfiguredActorPosition(double x,double z)
    {
        if(_experimentalRoad is null)return RenderActorPosition(new((float)x,0,(float)z));
        if(!_experimentalRoad.TryGetHeight(x,z,out double y))throw new InvalidDataException("NEW_source_road_authoritative_position_outside_road");
        // The NEW point surface uses original triangle Y; +.29 remains visual model offset only, not collision clearance.
        return new((float)x,(float)(y+.29),-(float)z);
    }
}
