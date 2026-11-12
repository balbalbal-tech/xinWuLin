using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using Q = XinWuLin.NewQuest1201;
using G = XinWuLin.GenericNewQuest;

namespace Npc1267RealRoot;

internal sealed record SourceNpc(G.NpcIdentity Identity, Q.Position Position);

internal sealed class Inputs
{
    internal Q.PinnedPolicy Policy { get; }
    internal All31Registry Registry { get; }
    internal G.Deployment Normal { get; }
    internal G.Deployment Reviewed { get; }
    internal IReadOnlyDictionary<long, SourceNpc> Npcs { get; }
    internal string BindingIdentity { get; }
    private Inputs(Q.PinnedPolicy policy, All31Registry registry, G.Deployment normal,
        G.Deployment reviewed, Dictionary<long, SourceNpc> npcs, string binding)
    { Policy = policy; Registry = registry; Normal = normal; Reviewed = reviewed; Npcs = npcs; BindingIdentity = binding; }

    internal static Inputs Load(string manifest)
    {
        Files.CanonicalNoLinks(manifest, true);
        using var doc = JsonDocument.Parse(File.ReadAllBytes(manifest));
        var rows = doc.RootElement.GetProperty("files").EnumerateArray().ToArray();
        string[] required = ["policy", "registry", "normal", "npc", "talk", "kill", "reviewed"];
        if (rows.Length != required.Length || !rows.Select(x => x.GetProperty("key").GetString()).Order().SequenceEqual(required.Order()))
            throw new InvalidDataException("root_slice_input_keys");
        var data = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var paths = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            string key = row.GetProperty("key").GetString()!, path = row.GetProperty("path").GetString()!;
            Files.CanonicalNoLinks(path, true);
            long length = row.GetProperty("bytes").GetInt64();
            if (length is < 1 or > 8 * 1024 * 1024 || new FileInfo(path).Length != length)
                throw new InvalidDataException("root_slice_input_length");
            byte[] bytes = File.ReadAllBytes(path);
            if (bytes.Length != length || Files.Hash(bytes) != row.GetProperty("sha256").GetString())
                throw new InvalidDataException("root_slice_input_hash");
            data.Add(key, bytes); paths.Add(key, path);
        }
        var policy = Q.PinnedPolicy.Load(data["policy"]);
        var registry = All31Registry.Load(data["registry"]);
        var binding = NewGuide1206BindingInput.Compile(data["normal"], data["npc"], data["talk"], data["kill"]);
        if (binding.DeploymentIdentity != FreshCombatQuestStore.Default1267OrdinaryDeployment)
            throw new InvalidDataException("root_slice_real_normal_deployment");
        var normal = G.Deployment.Load(binding.DeploymentJson.ToArray(), FreshCombatQuestStore.Default1267OrdinaryDeployment,
            G.ReviewedGuide1267Admission.RegistryIdentity);
        var reviewed = G.Deployment.Load(data["reviewed"], FreshCombatQuestStore.CombinedGuideDeploymentSha256,
            G.ReviewedGuide1267Admission.RegistryIdentity);
        G.ReviewedGuide1267Admission.Require(reviewed);
        return new(policy, registry, normal, reviewed, ReadNpcPositions(data["npc"]), binding.Identity);
    }

    private static Dictionary<long, SourceNpc> ReadNpcPositions(byte[] bytes)
    {
        using var input = new MemoryStream(bytes, false);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var decoded = new MemoryStream(); byte[] buffer = new byte[32768]; int count;
        while ((count = gzip.Read(buffer)) > 0)
        {
            if (decoded.Length + count > 12 * 1024 * 1024) throw new InvalidDataException("root_slice_npc_budget");
            decoded.Write(buffer, 0, count);
        }
        if (Files.Hash(decoded.ToArray()) != NewConfiguredNpcSourceCatalog.DecodedSha256)
            throw new InvalidDataException("root_slice_npc_decoded_identity");
        using var doc = JsonDocument.Parse(decoded.ToArray());
        var result = new Dictionary<long, SourceNpc>();
        foreach (var n in doc.RootElement.GetProperty("npcs").EnumerateArray())
        {
            var id = new G.NpcIdentity(n.GetProperty("entityId").GetInt64(), n.GetProperty("spawnId").GetUInt32(),
                n.GetProperty("prototypeId").GetUInt32(), n.GetProperty("mapId").GetUInt32(), n.GetProperty("sourceRecordSha256").GetString()!);
            var v = n.GetProperty("sourcePosition");
            var point = new Q.Position(v.GetProperty("x").GetDouble(), v.GetProperty("y").GetDouble(), v.GetProperty("z").GetDouble());
            if (!point.IsFinite || !result.TryAdd(id.EntityId, new(id, point))) throw new InvalidDataException("root_slice_npc_row");
        }
        if (result.Count != 1152) throw new InvalidDataException("root_slice_npc_count");
        return result;
    }

    internal SourceNpc Npc(G.NpcIdentity id)
    {
        if (!Npcs.TryGetValue(id.EntityId, out var source) || source.Identity != id || id.MapId != 1)
            throw new InvalidDataException("root_slice_exact_source_npc");
        return source;
    }
}
