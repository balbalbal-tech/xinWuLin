using Godot;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Globalization;

using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Jianxia2.Client.World;

/// <summary>
/// Main-thread-only, bounded original-model loader independent of .godot imports.
/// Reads exact manifest entries and embeds validated local buffers/PNG bytes into
/// GltfDocument input. No generated mesh, substitute model, network URI or install.
/// ActorView remains responsible for source projection/materials/render ordering.
/// </summary>
public sealed class SourceModelLoader : IDisposable
{
    public const string AssetRoot="res://assets/characters/";
    public const int MaximumCachedModels=64;
    public const long MaximumCachedPayloadBytes=64L*1024*1024;
    private const int MaximumGltfBytes=8*1024*1024;
    private const int MaximumBufferBytes=32*1024*1024;
    private const int MaximumPngBytes=16*1024*1024;
    // One retained source file is literally "monster_10385 1". A bounded ASCII
    // space inside a filename is safe; no dots, slashes or URI escaping are allowed.
    private static readonly Regex ModelName=new("^[A-Za-z0-9_-](?:[A-Za-z0-9_ -]{0,126}[A-Za-z0-9_-])?\\.gltf$",RegexOptions.CultureInvariant);
    private static readonly Regex ImagePath=new("^textures/[0-9a-f]{16}\\.png$",RegexOptions.CultureInvariant);
    private static readonly SourceModelLoader Shared=new();
    private sealed record SourceFile(long Bytes,string GitBlob);
    private sealed record LoadedClosure(string ModelPath,IReadOnlyDictionary<string,SourceFile> Files);
    // Actual consumed bytes are retained as compact evidence, including cache
    // hits. Legacy callers still admit by paths; source-display callers opt in
    // to exact descriptor verification through HasVerifiedLoadedSource.
    private static readonly ConditionalWeakTable<Node3D,LoadedClosure> LoadedInstances=new();
    private sealed record Cached(PackedScene Scene,long Bytes,LinkedListNode<string> Recency,LoadedClosure Source);
    private readonly Dictionary<string,Cached> _cache=new(StringComparer.Ordinal);
    private readonly HashSet<string> _allowed=new(StringComparer.Ordinal);
    private readonly LinkedList<string> _recency=new();
    private readonly int _modelLimit;
    private readonly long _byteLimit;
    private readonly string? _assetDirectory;
    private long _bytes;
    private bool _manifestLoaded;
    public string Error {get;private set;}="";
    public int Count=>_cache.Count;
    public long PayloadBytes=>_bytes;
    public int CacheHits {get;private set;}
    public int CacheMisses {get;private set;}
    public int Evictions {get;private set;}
    public static int CachedModelCount=>Shared.Count;
    public static long CachedPayloadBytes=>Shared.PayloadBytes;
    public static string LastError=>Shared.Error;

    /// <summary>Default cache64 models/64MiB original bytes; a smaller bound is useful for isolated tests.</summary>
    public SourceModelLoader(int maxCachedModels=MaximumCachedModels,long maxPayloadBytes=MaximumCachedPayloadBytes)
        : this(maxCachedModels,maxPayloadBytes,null) { }
    // Isolated asset roots let engine QA exercise real reads/import/cache without changing shipped files.
    internal SourceModelLoader(int maxCachedModels,long maxPayloadBytes,string? assetDirectory)
    {
        if(maxCachedModels<1||maxCachedModels>MaximumCachedModels||maxPayloadBytes<1||maxPayloadBytes>MaximumCachedPayloadBytes)
            throw new ArgumentOutOfRangeException(nameof(maxCachedModels));
        _modelLimit=maxCachedModels;_byteLimit=maxPayloadBytes;
        _assetDirectory=assetDirectory is null?null:Path.GetFullPath(assetDirectory);
    }
    public static Node3D? Instantiate(string exactResourcePath)=>Shared.Create(exactResourcePath);
    public static void Clear()=>Shared.ClearCache();

    /// <summary>Returns an unattached instance or null. Errors are explicit and never fall back to other art.</summary>
    public Node3D? Create(string exactResourcePath)
    {
        Error="";
        try
        {
            string name=ValidateModelPath(exactResourcePath);
            LoadManifest();
            // The optional training selection cannot block ordinary avatars.
            if(name=="player_unity_10212_training.gltf" && _assetDirectory is null)
            {
                byte[] trainingJson=ReadRelative(name,MaximumGltfBytes);
                byte[] trainingBuffer=ReadRelative("player_unity_10212_training.bin",MaximumBufferBytes);
                _allowed.Add(name);
            }
            if(!_allowed.Contains(name))throw new InvalidDataException("model-not-in-source-manifest");
            if(_cache.TryGetValue(name,out var cached))
            {
                _recency.Remove(cached.Recency);_recency.AddLast(cached.Recency);CacheHits++;
                return InstantiateTracked(cached.Scene,cached.Source);
            }
            CacheMisses++;
            byte[] json=ReadRelative(name,MaximumGltfBytes);
            var sourceFiles=new Dictionary<string,SourceFile>(StringComparer.Ordinal){{name,Describe(json)}};
            var root=JsonNode.Parse(json)?.AsObject()??throw new InvalidDataException("invalid-gltf-json");
            if(root["asset"]?["version"]?.GetValue<string>()!="2.0")throw new InvalidDataException("unsupported-gltf-version");
            if(root["extensionsRequired"] is JsonArray required && required.Count>0)throw new InvalidDataException("unsupported-required-extension");
            long payload=json.Length;
            var buffers=root["buffers"]?.AsArray()??throw new InvalidDataException("missing-buffer");
            if(buffers.Count!=1)throw new InvalidDataException("expected-one-local-buffer");
            string expectedBin=name[..^5]+".bin";
            var buffer=buffers[0]??throw new InvalidDataException("missing-buffer");
            if(buffer["uri"]?.GetValue<string>()!=expectedBin)throw new InvalidDataException("unsafe-buffer-uri");
            byte[] bytes=ReadRelative(expectedBin,MaximumBufferBytes);
            sourceFiles.Add(expectedBin,Describe(bytes));
            if(buffer["byteLength"]?.GetValue<long>()!=bytes.LongLength)throw new InvalidDataException("buffer-length-mismatch");
            payload+=bytes.LongLength;
            buffer["uri"]="data:application/octet-stream;base64,"+Convert.ToBase64String(bytes);
            var images=root["images"]?.AsArray();
            if(images is not null)
            {
                if(images.Count>32)throw new InvalidDataException("too-many-model-textures");
                var loadedImages=new Dictionary<string,byte[]>(StringComparer.Ordinal);
                foreach(var item in images)
                {
                    if(item is null || item["bufferView"] is not null)throw new InvalidDataException("unsupported-embedded-source-image");
                    string uri=item["uri"]?.GetValue<string>()??"";
                    if(!ImagePath.IsMatch(uri))throw new InvalidDataException("unsafe-image-uri");
                    if(!loadedImages.TryGetValue(uri,out var png))
                    {
                        png=ReadRelative(uri,MaximumPngBytes);ValidatePng(png);loadedImages.Add(uri,png);payload+=png.LongLength;
                        sourceFiles.Add(uri,Describe(png));
                        if(payload>_byteLimit)throw new InvalidDataException("model-payload-exceeds-budget");
                    }
                    item["uri"]="data:image/png;base64,"+Convert.ToBase64String(png);
                }
            }
            if(payload>_byteLimit)throw new InvalidDataException("model-payload-exceeds-budget");
            using var document=new GltfDocument();using var state=new GltfState();
            var result=document.AppendFromBuffer(Encoding.UTF8.GetBytes(root.ToJsonString()),"",state);
            if(result!=Godot.Error.Ok)throw new InvalidDataException("gltf-import-failed:"+result);
            var model=document.GenerateScene(state) as Node3D;
            if(model is null)throw new InvalidDataException("gltf-scene-missing");
            var packed=new PackedScene();
            try
            {
                result=packed.Pack(model);
                if(result!=Godot.Error.Ok)throw new InvalidDataException("gltf-pack-failed:"+result);
            }
            catch{packed.Dispose();throw;}
            finally{model.Free();}
            while(_cache.Count>=_modelLimit||_bytes+payload>_byteLimit)EvictOldest();
            var proof=new LoadedClosure(exactResourcePath,new System.Collections.ObjectModel.ReadOnlyDictionary<string,SourceFile>(sourceFiles));
            var link=_recency.AddLast(name);_cache.Add(name,new Cached(packed,payload,link,proof));_bytes+=payload;
            return InstantiateTracked(packed,proof);
        }
        catch(Exception e)
        {
            Error="source-model-load-failed:"+exactResourcePath+":"+e.Message;
            return null;
        }
    }
    private static SourceFile Describe(byte[] bytes)
    {
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob "+bytes.LongLength.ToString(CultureInfo.InvariantCulture)+"\0"));
        hash.AppendData(bytes);
        return new(bytes.LongLength,Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
    private static Node3D InstantiateTracked(PackedScene scene,LoadedClosure source)
    {
        var instance=scene.Instantiate<Node3D>();LoadedInstances.Add(instance,source);return instance;
    }
    // Legacy API name: verifies model/dependency paths and nonempty loaded payloads, not historical bytes.
    internal static bool HasExactLoadedSource(Node3D instance,string modelPath,IReadOnlyList<(string Name,int Bytes,string Hash)> expected)
    {
        if(!GodotObject.IsInstanceValid(instance)||!LoadedInstances.TryGetValue(instance,out var source)
            ||source.ModelPath!=modelPath||source.Files.Count!=expected.Count)return false;
        return expected.All(file=>source.Files.TryGetValue(file.Name,out var actual)&&actual.Bytes>0);
    }
    // Source-specific opt-in: validate the original payloads consumed during
    // import, not files reread after import or just a matching cache key. The
    // same immutable proof follows every instance of a cached PackedScene.
    internal static bool HasVerifiedLoadedSource(Node3D instance,string modelPath,IReadOnlyList<(string Name,int Bytes,string Hash)> expected)
    {
        if(!GodotObject.IsInstanceValid(instance)||!LoadedInstances.TryGetValue(instance,out var source)
            ||source.ModelPath!=modelPath||source.Files.Count!=expected.Count||expected.Count==0
            ||expected.Select(file=>file.Name).Distinct(StringComparer.Ordinal).Count()!=expected.Count)return false;
        return expected.All(file=>file.Bytes>0&&file.Hash is {Length:40}&&
            source.Files.TryGetValue(file.Name,out var actual)&&actual.Bytes==file.Bytes&&actual.GitBlob==file.Hash);
    }
    private void LoadManifest()
    {
        if(_manifestLoaded)return;
        var root=JsonNode.Parse(ReadRelative("manifest.json",16*1024*1024));
        var models=root?["models"]?.AsArray()??throw new InvalidDataException("source-manifest-missing");
        if(models.Count>4096)throw new InvalidDataException("source-manifest-size-limit");
        foreach(var model in models)
        {
            string path=model?["scene"]?.GetValue<string>()??"";
            _allowed.Add(ValidateModelPath(path));
        }
        // A finite local display extension adds only the supported female model path.
        string directory=Path.GetFullPath(_assetDirectory??ProjectSettings.GlobalizePath(AssetRoot));
        if(File.Exists(Path.Combine(directory,"female-characters-manifest.json")))
        {
            byte[] extension=ReadRelative("female-characters-manifest.json",64*1024);
            var extra=JsonNode.Parse(extension)?["models"]?.AsArray()??throw new InvalidDataException("female-source-manifest-missing");
            if(extra.Count!=1||extra[0]?["scene"]?.GetValue<string>()!=AssetRoot+"player_unity_10212.gltf")
                throw new InvalidDataException("female-source-manifest-model");
            _allowed.Add("player_unity_10212.gltf");
        }
        _manifestLoaded=true;
    }
    private static string ValidateModelPath(string path)
    {
        if(path is null||!path.StartsWith(AssetRoot,StringComparison.Ordinal))throw new InvalidDataException("unsafe-model-path");
        string name=path[AssetRoot.Length..];
        if(!ModelName.IsMatch(name))throw new InvalidDataException("unsafe-model-path");
        return name;
    }
    private byte[] ReadRelative(string relative,int limit)
    {
        string root=Path.GetFullPath(_assetDirectory??ProjectSettings.GlobalizePath(AssetRoot));
        return AssetFile.Read(root,relative,CancellationToken.None,limit);
    }
    private static void ValidatePng(byte[] bytes)
    {
        ReadOnlySpan<byte> signature=new byte[]{137,80,78,71,13,10,26,10};
        if(bytes.Length<33||!bytes.AsSpan(0,8).SequenceEqual(signature)||Encoding.ASCII.GetString(bytes,12,4)!="IHDR")throw new InvalidDataException("invalid-source-png");
        uint width=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16,4)),height=BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20,4));
        if(width==0||height==0||width>8192||height>8192||(ulong)width*height>16_777_216)throw new InvalidDataException("source-image-dimension-limit");
    }
    private void EvictOldest()
    {
        if(_recency.First is null)throw new InvalidDataException("cache-budget-underflow");
        string name=_recency.First.Value;var old=_cache[name];_recency.RemoveFirst();_cache.Remove(name);_bytes-=old.Bytes;old.Scene.Dispose();Evictions++;
    }
    /// <summary>Release templates only. Existing actor/prop instances keep their resources.</summary>
    public void ClearCache()
    {
        foreach(var e in _cache.Values)e.Scene.Dispose();
        _cache.Clear();_recency.Clear();_allowed.Clear();_bytes=0;_manifestLoaded=false;Error="";
    }
    public void Dispose()=>ClearCache();
}
