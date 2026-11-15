using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO.Compression;

namespace Jianxia2.Client.World;

/// <summary>Loads deterministic source-art map payloads into native Godot ArrayMeshes.
/// Authoritative coordinates are Unity X/Z. Source geometry is reflected to (X,Y,-Z).
/// Source sorting keys never alter geometry or authoritative collision height.</summary>
public partial class MapLoader : Node3D
{
    public Vector2 SourceSpawn { get; private set; }
    public Rect2 SourceBounds { get; private set; }
    public int MapId { get; private set; }
    public string MapName { get; private set; } = "";
    public string DisplayName { get; private set; } = "";
    public float CameraSize { get; private set; } = 7f;
    public int BatchCount { get; private set; }
    public int SourceSpriteCount { get; private set; }
    public int SourceTileCellCount { get; private set; }
    public int VisibleTileCellCount { get; private set; }
    public int TilemapCount { get; private set; }
    public int LoadedTilemapBatchCount { get; private set; }
    private Jianxia2.Shared.NavigationMesh? _navigation;
    private SourceGroundSampler? _sourceGround;
    private Vector2[] _navVertices = Array.Empty<Vector2>();
    private int[] _navIndices = Array.Empty<int>();
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly HashSet<Texture2D> _borrowedTextures = new(ReferenceEqualityComparer.Instance);
    private readonly List<ArrayMesh> _meshes = new();
    private readonly List<Material> _materials = new();
    private double _animationTime;

    /// <summary>Caller owns this node and the camera. Accepts a res:// map.json path.
    /// Throws on missing/malformed data rather than substituting a fake map.</summary>
    public void LoadMap(string mapPath)=>LoadMapCore(mapPath,false);
    // Explicit isolated entry, with a bounded source-pinned map35 exception only.
    public void LoadConfiguredWorldMap(string mapPath)=>LoadConfiguredWorldMap(mapPath,null);
    public void LoadConfiguredWorldMap(string mapPath,string? expectedNavigationIdentity)=>LoadMapCore(mapPath,true,expectedNavigationIdentity);
    private static byte[] ReadConfiguredWorldAsset(string resourcePath)
    {
        using var input=Godot.FileAccess.Open(resourcePath,Godot.FileAccess.ModeFlags.Read);
        if(input is null)throw new FileNotFoundException("Configured-world asset is missing: "+resourcePath,resourcePath);
        ulong length=input.GetLength();
        if(length==0||length>(ulong)Jianxia2.Shared.ConfiguredWorld.NewConfiguredWorldAssetBudget.MaximumBytes(resourcePath))throw new InvalidDataException("configured_world_asset_size");
        byte[] bytes=input.GetBuffer((long)length);
        if((ulong)bytes.Length!=length||input.GetLength()!=length)throw new InvalidDataException("configured_world_asset_changed");
        Jianxia2.Shared.ConfiguredWorld.NewConfiguredWorldAssetBudget.Validate(resourcePath,bytes);return bytes;
    }
    // Explicit legacy combat snapshot entry; no sidecar is reopened after admission.
    internal void LoadCombatTestMap(string mapPath,Jianxia2.Client.Business.CombatTestMapSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if(!string.Equals(mapPath,snapshot.MapPath,StringComparison.Ordinal))throw new InvalidDataException("combat_map_snapshot_path");
        LoadMapOwnedCore(mapPath,false,null,snapshot);
    }
    private void LoadMapCore(string mapPath,bool configuredWorld,string? expectedNavigationIdentity=null)
        =>LoadMapOwnedCore(mapPath,configuredWorld,expectedNavigationIdentity,null);

    private void LoadMapOwnedCore(string mapPath,bool configuredWorld,string? expectedNavigationIdentity,Jianxia2.Client.Business.CombatTestMapSnapshot? combatSnapshot)
    {
        if (combatSnapshot is null && !Godot.FileAccess.FileExists(mapPath)) throw new System.IO.FileNotFoundException("Converted map is missing: "+mapPath, mapPath);
        // Prepare CPU-only inputs before retiring this loader's existing map.
        // Caller scope retirement and GPU/resource failures remain caller-owned.
        using var doc = combatSnapshot is not null ? combatSnapshot.ParseMap() : configuredWorld ? JsonDocument.Parse(Jianxia2.Shared.ConfiguredWorld.NewConfiguredJsonInput.Snapshot(ReadConfiguredWorldAsset(mapPath))) : JsonDocument.Parse(Godot.FileAccess.GetFileAsString(mapPath));
        var root = doc.RootElement;
        if (root.GetProperty("schemaVersion").GetInt32() != 1) throw new InvalidOperationException("Unsupported converted-map schema");
        int preparedMapId = root.GetProperty("id").GetInt32();
        string preparedMapName = root.GetProperty("name").GetString() ?? "";
        string preparedDisplayName = root.TryGetProperty("displayName", out var displayName) ? displayName.GetString() ?? preparedMapName : preparedMapName;
        float preparedCameraSize = root.GetProperty("camera").GetProperty("size").GetSingle();
        var statistics = root.GetProperty("statistics");
        int preparedSourceSpriteCount = statistics.GetProperty("visibleSpriteRenderers").GetInt32();
        int preparedSourceTileCellCount = statistics.TryGetProperty("sourceTileCells", out var sourceCells) ? sourceCells.GetInt32() : 0;
        int preparedVisibleTileCellCount = statistics.TryGetProperty("visibleTileCells", out var visibleCells) ? visibleCells.GetInt32() : 0;
        int preparedTilemapCount = statistics.TryGetProperty("sourceTilemaps", out var tilemaps) ? tilemaps.GetInt32() : 0;
        string nativePath = mapPath.GetBaseDir() + "/navigation.json.gz";
        if (combatSnapshot is null && !Godot.FileAccess.FileExists(nativePath)) throw new FileNotFoundException("Source-native navigation is missing: "+nativePath,nativePath);
        // Own one read snapshot: the negotiated identity covers the exact navigation consumed below.
        byte[] nativeSnapshot=combatSnapshot is not null ? Array.Empty<byte>() : configuredWorld ? ReadConfiguredWorldAsset(nativePath) : Godot.FileAccess.GetFileAsBytes(nativePath);
        if(expectedNavigationIdentity is not null&&Jianxia2.Shared.ConfiguredWorld.NewConfiguredJsonInput.NavigationIdentity(nativeSnapshot,true)!=expectedNavigationIdentity)
            throw new InvalidDataException("configured_world_navigation_identity_changed");
        using var nativeDocument = combatSnapshot is not null ? combatSnapshot.ParseNavigation() : Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(nativeSnapshot);
        var nav = nativeDocument.RootElement.GetProperty("navigation");
        string groundPath=mapPath.GetBaseDir()+"/ground.json.gz";
        if(combatSnapshot is null && !Godot.FileAccess.FileExists(groundPath))throw new FileNotFoundException("Source ground colliders are missing: "+groundPath,groundPath);
        using var groundDocument=combatSnapshot is not null ? combatSnapshot.ParseGround() : Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(configuredWorld ? ReadConfiguredWorldAsset(groundPath) : Godot.FileAccess.GetFileAsBytes(groundPath));
        string renderingPath = mapPath.GetBaseDir() + "/rendering.json.gz";
        if (combatSnapshot is null && !Godot.FileAccess.FileExists(renderingPath)) throw new FileNotFoundException("Unflattened source renderer geometry is missing: "+renderingPath,renderingPath);
        using var rendering = combatSnapshot is not null ? combatSnapshot.ParseRendering() : Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(configuredWorld ? ReadConfiguredWorldAsset(renderingPath) : Godot.FileAccess.GetFileAsBytes(renderingPath));
        if(combatSnapshot is not null)combatSnapshot.ValidateBundleIdentity(root,nativeDocument.RootElement,groundDocument.RootElement,rendering.RootElement);
        else Jianxia2.Shared.NewMapBundleIdentityContract.Validate(root, nativeDocument.RootElement, groundDocument.RootElement, rendering.RootElement);
        // Actual consumer of the pure CPU preparation boundary; still synchronous.
        // Future off-thread scheduling must carry its own caller/owner retirement ticket.
        var cpu=NewMapCpuPreparation.Prepare(groundDocument.RootElement,nav);
        InstallPreparedNative(root,rendering.RootElement,cpu,new NewNativeMapHeader(preparedMapId,preparedMapName,preparedDisplayName,preparedCameraSize,preparedSourceSpriteCount,preparedSourceTileCellCount,preparedVisibleTileCellCount,preparedTilemapCount),configuredWorld);
    }
    private void InstallPreparedNative(JsonElement root,JsonElement renderingRoot,NewMapCpuPreparation cpu,NewNativeMapHeader h,bool configuredWorld)
    { foreach(var ignored in InstallPreparedNativeSteps(root,renderingRoot,cpu,h,configuredWorld,false)){} }
    private IEnumerable<int> InstallPreparedNativeSteps(JsonElement root,JsonElement renderingRoot,NewMapCpuPreparation cpu,NewNativeMapHeader h,bool configuredWorld,bool staged)
    {
        int preparedMapId=h.Id;string preparedMapName=h.Name,preparedDisplayName=h.DisplayName;float preparedCameraSize=h.CameraSize;
        int preparedSourceSpriteCount=h.Sprites,preparedSourceTileCellCount=h.SourceCells,preparedVisibleTileCellCount=h.VisibleCells,preparedTilemapCount=h.Tilemaps;
        var preparedGround=cpu.Ground;var preparedNavigation=cpu.Navigation;
        var preparedSpawn=new Vector2(cpu.SpawnX,cpu.SpawnZ);
        Rect2 preparedBounds=cpu.Bounds is{} b?new Rect2(b[0],b[1],b[2]-b[0],b[3]-b[1]):default;
        var preparedVertices=new Vector2[cpu.Vertices.Length/2];
        for(int i=0;i<preparedVertices.Length;i++)preparedVertices[i]=new Vector2(cpu.Vertices[i*2],cpu.Vertices[i*2+1]);
        var preparedIndices=cpu.Indices;
        // Commit only after all identity and CPU navigation/ground preparation succeeds.
        // Texture upload and mesh construction below are deliberately not transactional.
        UnloadMap();
        if(staged)_stagedResourceOwnership=true;
        MapId = preparedMapId;
        MapName = preparedMapName;
        DisplayName = preparedDisplayName;
        CameraSize = preparedCameraSize;
        SourceSpriteCount = preparedSourceSpriteCount;
        SourceTileCellCount = preparedSourceTileCellCount;
        VisibleTileCellCount = preparedVisibleTileCellCount;
        TilemapCount = preparedTilemapCount;
        Name = "SourceMap_" + MapId;
        _sourceGround = preparedGround; _navigation = preparedNavigation;
        SourceSpawn = preparedSpawn; SourceBounds = preparedBounds;
        _navVertices = preparedVertices; _navIndices = preparedIndices;
        foreach (var texture in root.GetProperty("textures").EnumerateObject())
        {
            string path = texture.Value.GetProperty("path").GetString()!;
            // Load original PNG bytes directly. This avoids a mandatory full Godot texture import
            // and keeps the exact same path working in PCK exports with PNGs included as raw files.
            if (Godot.FileAccess.FileExists(path))
            {
                var bytes = configuredWorld ? ReadConfiguredWorldAsset(path) : Godot.FileAccess.GetFileAsBytes(path);
                using var img = new Image();
                if (img.LoadPngFromBuffer(bytes) != Error.Ok) throw new InvalidOperationException("PNG decode failed: " + path);
                var created=ImageTexture.CreateFromImage(img);
                if(staged)_stagedOwnedTextures.Add(created);
                _textures.Add(texture.Name, created);
            }
            else
            {
                // Standard Godot PCK exports may keep the imported .ctex and remap only.
                var imported = ResourceLoader.Load<Texture2D>(path);
                if (imported is null) throw new InvalidOperationException("Map texture is missing from export: " + path);
                // Cached imported wrappers are borrowed, not independently disposable.
                _borrowedTextures.Add(imported);
                _textures.Add(texture.Name, imported);
            }
            yield return 1; // One texture; not a time bound.
        }
        // Consume the already validated snapshot; do not reread or recheck the file.
        {
            foreach(var unit in AddSourceRendererSteps(renderingRoot,staged))yield return unit;
            AddNativeNavigationCollision();
            yield return 1;
            GD.Print($"MAP_LOADED id={MapId} sprites={SourceSpriteCount} batches={BatchCount} textures={_textures.Count} native_polygons={_navigation.PolygonCount} exact_source_geometry=true");
            yield break;
        }
    }

    public void UnloadMap()
    {
        ForgetStagedRenderOrder();
        foreach (Node child in GetChildren()) { RemoveChild(child); child.Free(); }
        ReleaseManagedResources();
        _navigation = null; _experimentalRoad = null; _roadPresentation = null; _sourceGround = null; _navVertices = Array.Empty<Vector2>(); _navIndices = Array.Empty<int>();
        _sourceAnimations.Clear(); MapId = 0; BatchCount = 0; LoadedTilemapBatchCount = 0;
    }

    public override void _ExitTree() { ForgetStagedRenderOrder(); ReleaseManagedResources(); }

    private void ReleaseManagedResources()
    {
        foreach (var mesh in _meshes) mesh.Dispose();
        foreach (var material in _materials) material.Dispose();
        if(_stagedResourceOwnership){foreach(var texture in _stagedOwnedTextures)texture.Dispose();}
        else foreach (var texture in _textures.Values)
            if (!_borrowedTextures.Contains(texture)) texture.Dispose();
        _stagedOwnedTextures.Clear();_stagedResourceOwnership=false;
        _borrowedTextures.Clear();
        _textures.Clear(); _meshes.Clear(); _materials.Clear(); _sourceAnimations.Clear(); _animationTime = 0;
    }

    public override void _Process(double delta)
    {
        _animationTime += delta;
        foreach (var sequence in _sourceAnimations)
        {
            double time = _animationTime * sequence.Speed;
            if (sequence.Duration > 0) time = sequence.Loop ? time % sequence.Duration : Math.Min(time, sequence.Duration);
            int frame = 0;
            for (int i = 1; i < sequence.Times.Length && sequence.Times[i] <= time; i++) frame = i;
            if (frame != sequence.Current) { sequence.Instance.Mesh = sequence.Frames[frame]; sequence.Current = frame; }
        }
    }

    public bool TrySampleActorGround(Jianxia2.Shared.Vec3 networkPosition,out float sourceY)
    {sourceY=networkPosition.Y;return _sourceGround?.TrySampleActorGround(networkPosition,out sourceY)??false;}
    // Explicit read-only source query for future qualified movement providers.
    // It cannot use the flattened navigation StaticBody as a replacement ground.
    public bool TryRaycastSourceDown(Jianxia2.Shared.Vec3 origin,float maximumDistance,int sourceLayerMask,out Jianxia2.Shared.Vec3 hit)
    {
        if(!IsInsideTree()||_sourceGround is null)throw new InvalidOperationException("source_ground_owner_unavailable");
        return _sourceGround.TryRaycastDown(origin,maximumDistance,sourceLayerMask,out hit);
    }
    public Vector3 RenderActorPosition(Jianxia2.Shared.Vec3 networkPosition)
    {var p=_sourceGround?.ResolveActorPosition(networkPosition)??networkPosition;return new(p.X,p.Y,-p.Z);}

    public bool IsWalkable(Vector2 point) => _experimentalRoad?.Contains(point.X,point.Y) ?? (_navigation?.Contains(point.X, point.Y) ?? false);
    // Match the ordinary Host catalog's native float query exactly; road doubles are a different mode.
    public bool IsNativeOrdinarySegment(double fromX,double fromZ,double toX,double toZ) =>
        _experimentalRoad is null && _navigation is{IsNative:true} nav &&
        double.IsFinite(fromX)&&double.IsFinite(fromZ)&&double.IsFinite(toX)&&double.IsFinite(toZ)&&
        nav.Contains((float)fromX,(float)fromZ)&&nav.Contains((float)toX,(float)toZ)&&
        nav.ContainsSegment(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ));

    public bool IsWalkableSegment(Vector2 from, Vector2 to) => _experimentalRoad?.ContainsSegment(from.X,from.Y,to.X,to.Y) ?? (_navigation?.ContainsSegment(new(from.X,0,from.Y),new(to.X,0,to.Y)) ?? false);

    private sealed class SourceAnimation
    {
        public MeshInstance3D Instance = null!;
        public ArrayMesh[] Frames = Array.Empty<ArrayMesh>();
        public float[] Times = Array.Empty<float>();
        public float Duration, Speed = 1;
        public bool Loop;
        public int Current = -1;
    }
    private readonly List<SourceAnimation> _sourceAnimations = new();
    private void AddSourceRenderers(JsonElement root)
    {foreach(var ignored in AddSourceRendererSteps(root,false)){} }
    private IEnumerable<int> AddSourceRendererSteps(JsonElement root,bool staged)
    {
        if(root.GetProperty("schemaVersion").GetInt32()!=1)throw new InvalidDataException("Unsupported source rendering schema");
        var meshData=root.GetProperty("meshes");var sourceMaterials=root.GetProperty("materials");
        var meshCache=new Dictionary<(string Mesh,string Material,Color Tint),ArrayMesh>();
        var rawGeometry=new NewSourceMeshGeometryCache(meshData);
        var materialCache=new Dictionary<(string Texture,string Material,Color Tint),ShaderMaterial>();
        ArrayMesh MakeMesh(string id,string materialId,Color rendererTint)
        {
            var key=(id,materialId,rendererTint);if(meshCache.TryGetValue(key,out var ready))return ready;
            var data=meshData.GetProperty(id);string texture=data.GetProperty("texture").GetString()!;var mk=(texture,materialId,rendererTint);
            if(!materialCache.TryGetValue(mk,out var material))
            {
                material=SourceMaterials.Create(_textures[texture],sourceMaterials.GetProperty(materialId),rendererTint);
                materialCache[mk]=material;_materials.Add(material);
            }
            var geometry=rawGeometry.Get(id);var v=geometry.Vertices;var u=geometry.Uv;var vertices=new Vector3[v.Length/3];var uv=new Vector2[u.Length/2];
            // Pure coordinate reflection. Original Y is retained at full float32 precision.
            for(int i=0;i<vertices.Length;i++)vertices[i]=new(v[i*3],v[i*3+1],-v[i*3+2]);
            for(int i=0;i<uv.Length;i++)uv[i]=new(u[i*2],u[i*2+1]);
            var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);arrays[(int)Mesh.ArrayType.Vertex]=vertices;arrays[(int)Mesh.ArrayType.TexUV]=uv;arrays[(int)Mesh.ArrayType.Index]=geometry.Indices.ToArray();
            if(geometry.HasColors)
            {
                var c=geometry.Colors;var colors=new Color[c.Length/4];for(int i=0;i<colors.Length;i++)colors[i]=new(c[i*4],c[i*4+1],c[i*4+2],c[i*4+3]);arrays[(int)Mesh.ArrayType.Color]=colors;
            }
            var mesh=new ArrayMesh();if(staged)_meshes.Add(mesh);mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);mesh.SurfaceSetMaterial(0,material);meshCache[key]=mesh;if(!staged)_meshes.Add(mesh);return mesh;
        }
        BatchCount=0;LoadedTilemapBatchCount=0;
        foreach(var draw in root.GetProperty("draws").EnumerateArray())
        {
            string materialId=draw.GetProperty("material").GetString()!;var m=draw.GetProperty("matrix");var flip=draw.GetProperty("flip");float fx=flip[0].GetInt32()==0?1:-1,fy=flip[1].GetInt32()==0?1:-1;
            var color=draw.GetProperty("color");var rendererTint=new Color(color[0].GetSingle(),color[1].GetSingle(),color[2].GetSingle(),color[3].GetSingle());
            // C * sourceMatrix * C, with C=(1,1,-1), because local mesh Z is reflected too.
            var basis=new Basis(new Vector3(m[0].GetSingle()*fx,m[4].GetSingle()*fx,-m[8].GetSingle()*fx),new Vector3(m[1].GetSingle()*fy,m[5].GetSingle()*fy,-m[9].GetSingle()*fy),new Vector3(-m[2].GetSingle(),-m[6].GetSingle(),m[10].GetSingle()));
            var instance=new MeshInstance3D{Name="Source_"+draw.GetProperty("id").GetInt64()+"_"+BatchCount,Mesh=MakeMesh(draw.GetProperty("mesh").GetString()!,materialId,rendererTint),Transform=new Transform3D(basis,new Vector3(m[3].GetSingle(),m[7].GetSingle(),-m[11].GetSingle())),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            AddChild(instance);
            TrackNativeRenderer(staged,instance,draw.GetProperty("layer").GetInt32(),draw.TryGetProperty("sourceOrder",out var authoredOrder)?authoredOrder.GetInt32():draw.GetProperty("order").GetInt32(),sourceMaterials.GetProperty(materialId).GetProperty("queue").GetInt32(),draw.GetProperty("worldZ").GetSingle(),null,draw.TryGetProperty("sortPoint",out var sortPoint)&&sortPoint.GetInt32()==0);
            if(draw.TryGetProperty("animation",out var animation))
            {
                var clip=root.GetProperty("animations").GetProperty(animation.GetString()!);var frames=clip.GetProperty("frames").EnumerateArray().ToArray();
                _sourceAnimations.Add(new SourceAnimation{Instance=instance,Frames=frames.Select(f=>MakeMesh(f.GetProperty("sprite").GetString()!,materialId,rendererTint)).ToArray(),Times=frames.Select(f=>f.GetProperty("time").GetSingle()).ToArray(),Duration=clip.GetProperty("duration").GetSingle(),Speed=clip.GetProperty("speed").GetSingle(),Loop=clip.GetProperty("loop").GetBoolean()});
            }
            if(draw.GetProperty("kind").GetString()=="tilemap")LoadedTilemapBatchCount++;BatchCount++;
            yield return 1; // One draw, including its animation frames; no frame-time guarantee.
        }
        AddChild(new SourceRenderOrder{Name="SourceRendererOrdering"});
        GD.Print($"MAP_SOURCE_RENDERERS draws={BatchCount} tiles={LoadedTilemapBatchCount} frames={meshCache.Count} materials={materialCache.Count} animations={_sourceAnimations.Count} instance_uniforms=0");
    }

    private void AddNativeNavigationCollision()
    {
        if (_navIndices.Length == 0) return;
        var faces = new Vector3[_navIndices.Length];
        for (int i = 0; i < faces.Length; i++) { var p = _navVertices[_navIndices[i]]; faces[i] = new Vector3(p.X, 0, -p.Y); }
        var shape = new ConcavePolygonShape3D { BackfaceCollision = true }; shape.SetFaces(faces);
        var ground = new StaticBody3D { Name = "SourceNativeNavigationCollider", CollisionLayer = 1, CollisionMask = 0 };
        ground.AddChild(new CollisionShape3D { Shape = shape }); AddChild(ground);
    }
    private static float[] Floats(JsonElement element)
    {
        byte[] bytes = Convert.FromBase64String(element.GetString()!);
        var output = new float[bytes.Length / 4]; Buffer.BlockCopy(bytes, 0, output, 0, bytes.Length); return output;
    }
    private static int[] Ints(JsonElement element)
    {
        byte[] bytes = Convert.FromBase64String(element.GetString()!);
        var output = new int[bytes.Length / 4]; Buffer.BlockCopy(bytes, 0, output, 0, bytes.Length); return output;
    }
}
