using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;

namespace Jianxia2.Server.GS.NativeSkill701;

/// <summary>NEW execution adapter. Reuses existing bounded Lua5.5.1 bridge, never the original
/// script object layout or cache. Exact original GBK chunks run unchanged inside one private VM.</summary>
internal sealed class NewSkill701Lua55 : IDisposable
{
    internal static readonly string[] Categories = ["SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_COST_ATTRIB", "SKILL_LEVEL_MISSLE_ATTRIB",
        "SKILL_MAGIC_DAMAGE_ATTRIB", "SKILL_MAGIC_STATE_ATTRIB", "SKILL_MAGIC_IMME_ATTRIB"];
    private readonly LuaVm vm;
    private int category, index;
    private int transportReads;
    private byte[]? reply;
    private bool running;
    private static readonly byte[] EndMarker = [0];

    internal NewSkill701Lua55()
    {
        vm = new LuaVm(Transport, 2 * 1024 * 1024, 100000);
        try
        {
            var status = vm.Load(BuildExactChunks());
            if (!status.Success) throw new InvalidDataException("NEW Lua5.5 original 701 load failed: " + status.Error);
        }
        catch { vm.Dispose(); throw; }
    }
    internal byte[] Query(int sourceCategory, int sourceIndex)
    {
        if (running || sourceCategory is < 0 or > 5 || sourceIndex is < 1 or > 2)
            throw new InvalidOperationException("Finite original 701/L2 query domain.");
        category = sourceCategory; index = sourceIndex; transportReads = 0; reply = null; running = true;
        try
        {
            // Existing ABI calls its isolated OnDeath entry. It is only an argument/result transport;
            // no player death/event, gameplay callback, root identity, or Host is installed here.
            var status = vm.Run(1);
            if (!status.Success || transportReads != 3 || reply is null)
                throw new InvalidDataException("NEW Lua5.5 original query failed: " + status.Error);
            return reply.ToArray();
        }
        finally { running = false; }
    }
    internal static bool IsOriginalMinusOne(byte[] value) => value.AsSpan().SequenceEqual(EndMarker);
    private HostReply Transport(HostCall call)
    {
        if (!running || call.Player != 1) throw new InvalidOperationException("No gameplay context is admitted.");
        if (call.Operation == 1 && reply is null && call.A == transportReads + 1 && call.B == 0 && call.C == 0 && call.D == 0)
        {
            transportReads++;
            return new(call.A switch { 1 => category, 2 => index, 3 => 2, _ => throw new InvalidDataException("Query transport read.") });
        }
        if (call.Operation == 4 && transportReads == 3 && reply is null && call.Message.Length is > 0 and <= 319)
        {
            reply = call.Message.ToArray(); return new();
        }
        throw new NotSupportedException("All other legacy bridge host operations are disabled.");
    }
    private static byte[] BuildExactChunks()
    {
        byte[] functions = Resource("OriginalSkillFunctions.gbk", false, 7016,
            "1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818");
        byte[] npc = Resource("OriginalNpc701.base64", true, 936,
            "d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f");
        // NEW compatibility only: finite dense tables, floor -> exact integral Lua5 value, and
        // one pinned Include resolved at the original script's actual Include call. No disk loader.
        const string prefix = "function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\n" +
            "function Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
        const string middle = "\nend\n";
        const string suffix = "\nlocal sourceCategories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}\n" +
            "function OnDeath() local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(sourceCategories[c+1],i,l); " +
            "if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
        using var output = new MemoryStream();
        output.Write(Encoding.ASCII.GetBytes(prefix)); output.Write(functions);
        output.Write(Encoding.ASCII.GetBytes(middle)); output.Write(npc); output.Write(Encoding.ASCII.GetBytes(suffix));
        return output.ToArray();
    }
    private static byte[] Resource(string name, bool base64, int length, string hash)
    {
        using Stream input = typeof(NewSkill701Lua55).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidDataException("Missing pinned Lua input.");
        using var buffer = new MemoryStream(); input.CopyTo(buffer); byte[] raw = buffer.ToArray();
        if (base64) raw = Convert.FromBase64String(Encoding.ASCII.GetString(raw));
        if (raw.Length != length || !Convert.ToHexString(SHA256.HashData(raw)).Equals(hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Original Lua input hash mismatch.");
        return raw;
    }
    public void Dispose() => vm.Dispose();
}
