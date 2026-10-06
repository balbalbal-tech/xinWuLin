using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

// NEW finite extraction. No Include/Import graph, original dispatcher or GS VM.
internal static class VerifiedPlayerGrowthEntry
{
    internal const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private static readonly (string Path, string Blob, string Sha256)[] Sources =
    [
        ("script/global/playerloginin.lua", "cc4214d6c746588652b578076abc72bde0f8215d", "332a18129b05a61ce8537882cddefffc6cb1d8341c29a6c99a98ac8ccb967349"),
        ("script/global/gm/creen_capture.lua", "579c2dff42e065e3272e69496f8a83c33c673d1b", "75a011a813b23bac95f0d752075281ab60696e6e64a87a9c81a61418c146c534"),
        ("script/online_activites/xinshouzhiyin/head.lua", "0e69c0b7b17160181bf0d89dd1c86f3034162873", "56ef058d28756d966b9ca684cc63c8f8e2d45ffe521f2f02ab7d7f6ef12c6b96"),
        ("script/global/player_level_up.lua", "2af7147dd2bd61f193923cc1f525b8bb2e26f76f", "df03af3f2f712a20ea326d5f19fb43ef44435860d8655c7b507ccdb663de145f"),
        ("script/lib/globalfunctions.lua", "ad7881bad03bc7b8a2d4af627899b694ca70f7f6", "2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae"),
        ("settings/trigger/time.txt", "a293d704cbc64ad592d3ccc2403cfc17c549b694", "6d0107e2f74cf3bcc014401c84600f99a74cc5b5a367998b108f4a65c638e177"),
        ("settings/static_script/lib/item_define.lua", "9723bf38d92abd7425ad9e94405d1f7b9a2641ba", "53d33660c8884d969239699dbaf77e1e184ecec8b24d7672d3041218cfe578ca")
    ];
    internal static byte[] Read(string directory)
    {
        Dictionary<string, byte[]> sources = [];
        foreach (var source in Sources)
        {
            byte[] bytes = BoundedFile.Read(Path.Combine(directory, source.Path), 262144);
            string blob = Convert.ToHexString(SHA1.HashData([.. Encoding.ASCII.GetBytes($"blob {bytes.Length}\0"), .. bytes])).ToLowerInvariant();
            if (blob != source.Blob || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != source.Sha256)
                throw new InvalidDataException("growth_source_identity: " + source.Path);
            sources.Add(source.Path, bytes);
        }
        // Manifest is explanatory; admission is bound to constants above, never
        // caller-controlled manifest entries. Original head is checked, not run.
        byte[] callback = Lines(sources["script/global/player_level_up.lua"], 4, 11);
        callback = ReplaceOnce(callback,
            "SendScript2VM(\"\\\\script\\\\global\\\\playerloginin.lua\", \"levelTianMing()\");"u8.ToArray(),
            "levelTianMing(); -- NEW same-player finite local dispatch"u8.ToArray());
        using var module = new MemoryStream();
        module.Write("-- NEW finite source module, same-player synchronous local dispatch.\n"u8);
        module.Write(Lines(sources["settings/static_script/lib/item_define.lua"], 139, 139));
        module.Write(Lines(sources["script/lib/globalfunctions.lua"], 1147, 1153));
        module.Write(Lines(sources["script/global/playerloginin.lua"], 1530, 1679));
        module.Write(callback);
        module.Write(Lines(sources["script/global/gm/creen_capture.lua"], 2, 2));
        module.Write(Lines(sources["script/global/gm/creen_capture.lua"], 28, 32));
        module.Write(Lines(sources["script/global/gm/creen_capture.lua"], 50, 61));
        byte[] result = module.ToArray();
        if (Convert.ToHexString(SHA256.HashData(result)).ToLowerInvariant() != ModuleSha256)
            throw new InvalidDataException("growth_module_identity");
        return result;
    }
    internal const string ModuleSha256 = "dc04adfbce5b756fa4b98eb692720890d24b947406f09433e22984f07113e6a5";
    private static byte[] Lines(byte[] bytes, int first, int last)
    {
        int line = 1, begin = -1, end = -1;
        for (int i = 0; i < bytes.Length; i++)
        {
            if (line == first && begin < 0) begin = i;
            if (bytes[i] == (byte)'\n') { if (line == last) { end = i + 1; break; } line++; }
        }
        if (begin < 0 || end < begin) throw new InvalidDataException("growth_source_lines");
        return bytes.AsSpan(begin, end - begin).ToArray();
    }
    private static byte[] ReplaceOnce(byte[] source, byte[] before, byte[] after)
    {
        int at = source.AsSpan().IndexOf(before);
        if (at < 0 || source.AsSpan(at + before.Length).IndexOf(before) >= 0) throw new InvalidDataException("growth_source_derivation");
        return [.. source.AsSpan(0, at), .. after, .. source.AsSpan(at + before.Length)];
    }
}
