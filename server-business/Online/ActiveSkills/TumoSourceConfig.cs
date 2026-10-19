using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record TumoSourceRecord(string Category, int Index, string Value);
internal sealed record TumoSourceConfiguration(int SkillId, int Level,
    IReadOnlyList<TumoSourceRecord> Records, int? ManaPointCost);

// Reads original GS configuration only. There is deliberately no damage, sub-skill,
// state, inventory, player, world, RNG or cast entry point in this module.
internal static class TumoSourceConfig
{
    internal const int RootSkill = 2359, FirstSubSkill = 2363, StateSubSkill = 2362;
    internal const int MobilePresentationSkill = 1038;
    private const string FunctionsHash = "1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    private static readonly string[] Categories = ["SKILL_LEVEL_BASE_ATTRIB", "SKILL_LEVEL_COST_ATTRIB",
        "SKILL_LEVEL_MISSLE_ATTRIB", "SKILL_MAGIC_DAMAGE_ATTRIB", "SKILL_MAGIC_STATE_ATTRIB", "SKILL_MAGIC_IMME_ATTRIB"];

    internal static TumoSourceConfiguration Read(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        // These hashes identify server rules, not replaceable client appearance assets.
        var source = skillId switch
        {
            RootSkill => (Length: 1353, Hash: "9160daae5aa50aefaac59ad0c53cbbba838775eddcdc841da565359af12dde66"),
            FirstSubSkill => (Length: 1140, Hash: "7ec56358a5e29c180eef245e541de1c2c64fa5a7a06dd887fbc65258e683ca91"),
            StateSubSkill => (Length: 1035, Hash: "63547eb0019a4a728dd1d3dd40984fdfa30ceaf4a33a0fa6fac99ef1b323f79b"),
            _ => throw new NotSupportedException("tumo_configuration_skill_domain")
        };
        if (level != 1) throw new NotSupportedException("tumo_configuration_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, source.Length, source.Hash);
    }

    // A separate bounded source-only entry preserves Read's original three-ID
    // contract. The legacy record names are shared transport containers, not a
    // claim that Wubu2360/2364 are Tumo2359/2363/2362 or current mobile skills.
    internal static TumoSourceConfiguration ReadWubu(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        var source = skillId switch
        {
            2360 => (Length: 1352, Hash: "d08686628307318c2ac57d4bb2f2ba89624debab0b3f13a9519fe22ecf3f6479"),
            2364 => (Length: 1140, Hash: "3618ac61a4cf3fbba72cb7bfba89e56661b1141851ad6924e70224848bae2252"),
            _ => throw new NotSupportedException("wubu_configuration_skill_domain")
        };
        if (level != 1) throw new NotSupportedException("wubu_configuration_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, source.Length, source.Hash);
    }

    // Separate exact L1 source reader. Reads both primary damage_life and the
    // enmity record as data only; neither magic dispatch nor a child is invoked.
    internal static TumoSourceConfiguration ReadZhanmo(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        if (skillId != 24 || level != 1)
            throw new NotSupportedException("zhanmo_configuration_skill_or_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, 1262,
            "3e658e5f23f49ed9092274b4fb9d74ff6e842bc8cc1c71a52fc1be5ab048c635");
    }

    // Exact GS27/L1 only. The second magic row remains source data, never
    // an enmity operation, missile49 or child166 dispatch.
    internal static TumoSourceConfiguration ReadRanmu(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        if (skillId != 27 || level != 1)
            throw new NotSupportedException("ranmu_configuration_skill_or_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, 1293,
            "49a0100ca10f8da845e06c433fabceb19348d8d955001ac624852f8323ae0dd0");
    }

    // Exact GS25/L1 only. Missile and enmity rows are retained as source
    // configuration; no projectile, child162, area or enmity is dispatched.
    internal static TumoSourceConfiguration ReadFengmo(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        if (skillId != 25 || level != 1)
            throw new NotSupportedException("fengmo_configuration_skill_or_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, 1357,
            "20c032d633f9c00f843bc8f60a9f09c0a6fd3290b207b7874975631b3e64920e");
    }

    // Exact two source files, L1 only. Next1910 is an independent original
    // record, not suppressed by root28's SubSkill168 probability0. Reading it
    // never schedules it; absent child cost stays null rather than assumed0.
    internal static TumoSourceConfiguration ReadWuchang(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        var source = skillId switch
        {
            28 => (Length: 1375, Hash: "c07b30b2f77a523e52b87752901525d85c73d29a29d45def4b1e4e35a9798e3d"),
            1910 => (Length: 1004, Hash: "749a30a294c6835aeb3d8692995a67c7b6c94171624327af904d4a21f38c7cb5"),
            _ => throw new NotSupportedException("wuchang_configuration_skill_domain")
        };
        if (level != 1) throw new NotSupportedException("wuchang_configuration_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, source.Length, source.Hash);
    }

    // Exact31 root and independent Next172, L1 only. The latter has FIVE
    // BASE records, so only this pinned child gets a sixth termination slot.
    // Reading these records never activates Next172, vertigo,173/174 or missile59.
    internal static TumoSourceConfiguration ReadDamo(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        var source = skillId switch
        {
            31 => (Length: 1052, Hash: "7977e4f4026c0bd01a52caa958c55269dcba25696c2541817a7c013849f54150"),
            172 => (Length: 1418, Hash: "15d1a5ef2f1681a24b838d1bf9723244cbc0eab9add360f4bad4235d2b4b19c6"),
            _ => throw new NotSupportedException("damo_configuration_skill_domain")
        };
        if (level != 1) throw new NotSupportedException("damo_configuration_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript,
            source.Length, source.Hash, damo172BaseFive: skillId == 172);
    }

    // Exact GS30/L1 passive configuration. Three STATE rows plus slot4
    // termination only for this pinned file; this does not activate a passive.
    internal static TumoSourceConfiguration ReadDacheng(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript)
    {
        if (skillId != 30 || level != 1)
            throw new NotSupportedException("dacheng_configuration_skill_or_level_domain");
        return ReadPinnedConfiguration(skillId, level, originalFunctions, originalScript, 1127,
            "f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b", dacheng30StateThree: true);
    }

    private static TumoSourceConfiguration ReadPinnedConfiguration(int skillId, int level,
        ReadOnlySpan<byte> originalFunctions, ReadOnlySpan<byte> originalScript, int length, string hash, bool damo172BaseFive = false, bool dacheng30StateThree = false)
    {
        if (damo172BaseFive && (skillId != 172 || level != 1 || length != 1418 ||
            hash != "15d1a5ef2f1681a24b838d1bf9723244cbc0eab9add360f4bad4235d2b4b19c6"))
            throw new NotSupportedException("damo_configuration_category_domain");
        if (dacheng30StateThree && (damo172BaseFive || skillId != 30 || level != 1 || length != 1127 ||
            hash != "f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b"))
            throw new NotSupportedException("dacheng_configuration_category_domain");
        byte[] functions = RequireOriginal(originalFunctions, 7016, FunctionsHash);
        byte[] script = RequireOriginal(originalScript, length, hash);
        using var reader = new PrivateReader(functions, script, damo172BaseFive, dacheng30StateThree);
        var records = new List<TumoSourceRecord>();
        for (int category = 0; category < Categories.Length; category++)
        {
            bool ended = false;
            // Existing domains retain two entries plus their termination slot.
            // Only pinned172 BASE admits five entries plus slot6; no truncation.
            for (int index = 1; index <= reader.TerminatorIndex(category); index++)
            {
                byte[] value = reader.Query(category, index);
                if (value.Length == 1 && value[0] == 0) { ended = true; break; }
                if (value.Any(b => b is < 32 or > 126)) throw new InvalidDataException("tumo_configuration_non_ascii_record");
                records.Add(new(Categories[category], index, Encoding.ASCII.GetString(value)));
            }
            if (!ended) throw new InvalidDataException("tumo_configuration_unterminated_category");
        }
        int? cost = null;
        foreach (var row in records.Where(r => r.Category == Categories[1]))
        {
            string[] fields = row.Value.Split(',');
            if (fields.Length != 2 || fields[0] != "cost_mana_point" || cost is not null ||
                !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int value))
                throw new InvalidDataException("tumo_configuration_cost_shape");
            cost = value;
        }
        // A missing cost category remains unknown/not supplied, never implicit zero.
        return new(skillId, level, records.AsReadOnly(), cost);
    }

    private static byte[] RequireOriginal(ReadOnlySpan<byte> bytes, int length, string sha)
    {
        if (bytes.Length != length || !Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("tumo_configuration_source_identity");
        return bytes.ToArray();
    }

    // NEW bounded Lua5.5 execution adapter. Reuses the existing bridge; all host
    // calls except the three argument reads and one result write are rejected.
    // Its ABI entry is named OnDeath but no death event/gameplay state is installed.
    private sealed class PrivateReader : IDisposable
    {
        private readonly LuaVm vm;
        private readonly bool damo172BaseFive, dacheng30StateThree;
        private int category, index, reads;
        private byte[]? reply;
        private bool running;
        internal PrivateReader(byte[] functions, byte[] script, bool damo172BaseFive, bool dacheng30StateThree)
        {
            this.damo172BaseFive = damo172BaseFive; this.dacheng30StateThree = dacheng30StateThree;
            vm = new LuaVm(Transport, 2 * 1024 * 1024, 100000);
            try
            {
                var loaded = vm.Load(Chunks(functions, script));
                if (!loaded.Success) throw new InvalidDataException("tumo_configuration_load:" + loaded.Error);
            }
            catch { vm.Dispose(); throw; }
        }
        internal int TerminatorIndex(int category)
        {
            if (category is < 0 or > 5) throw new InvalidOperationException("tumo_configuration_category_domain");
            return damo172BaseFive && category == 0 ? 6 : dacheng30StateThree && category == 4 ? 4 : 3;
        }
        internal byte[] Query(int category, int index)
        {
            if (running || category is < 0 or > 5 || index < 1 || index > TerminatorIndex(category))
                throw new InvalidOperationException("tumo_configuration_query_domain");
            this.category = category; this.index = index; reads = 0; reply = null; running = true;
            try
            {
                var result = vm.Run(1);
                if (!result.Success || reads != 3 || reply is null)
                    throw new InvalidDataException("tumo_configuration_query:" + result.Error);
                return reply.ToArray();
            }
            finally { running = false; }
        }
        private HostReply Transport(HostCall call)
        {
            if (!running || call.Player != 1) throw new NotSupportedException("tumo_configuration_no_gameplay_context");
            if (call.Operation == 1 && reply is null && call.A == reads + 1 && call.B == 0 && call.C == 0 && call.D == 0)
            {
                reads++;
                return new(call.A switch { 1 => category, 2 => index, 3 => 1, _ => throw new InvalidDataException("tumo_configuration_argument_count") });
            }
            if (call.Operation == 4 && reads == 3 && reply is null && call.Message.Length is > 0 and <= 319)
            { reply = call.Message.ToArray(); return new(); }
            throw new NotSupportedException("tumo_configuration_host_operation");
        }
        private static byte[] Chunks(byte[] functions, byte[] script)
        {
            // Compatibility for the original finite tables only. Exact original
            // chunks are inserted unchanged, with their one real Include resolved.
            const string prefix = "function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\n" +
                "function Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
            const string suffix = "\nlocal categories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}\n" +
                "function OnDeath() local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(categories[c+1],i,l); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
            using var output = new MemoryStream();
            output.Write(Encoding.ASCII.GetBytes(prefix)); output.Write(functions);
            output.Write(Encoding.ASCII.GetBytes("\nend\n")); output.Write(script);
            output.Write(Encoding.ASCII.GetBytes(suffix)); return output.ToArray();
        }
        public void Dispose() => vm.Dispose();
    }
}
