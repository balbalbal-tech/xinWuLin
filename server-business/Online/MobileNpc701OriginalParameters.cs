using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

// Independent original data for the TWO existing NEW 701/L2 adapters only.
// This does not load a native skill, resolve an actor, run Lua or admit AI/casts.
internal static class MobileNpc701OriginalParameters
{
    internal const string MasterSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string HelperSha256="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal const string ScriptSha256="d1268abb96fafe4421ee35e99638f91aef20c71d8dc86b0960b84532a32b4f5f";
    internal const string MasterRowSha256="066755f52e03d328c9d2c387f9c74b2381b4715e79350eea465e7867e8a5a733";
    private static readonly Lazy<SourceDamageLifeParameters> current=new(Load);
    internal static SourceDamageLifeParameters Current=>current.Value;
    private static SourceDamageLifeParameters Load()
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return Read(701,2,ReadExact(Path.Combine(root,"native","skills.txt"),470245),
            ReadExact(Path.Combine(root,"native","skillfunctions.lua"),7016),
            ReadExact(Path.Combine(root,"npc701","701.lua"),936));
    }
    private static byte[] ReadExact(string path,int length)
    {
        using var stream=File.OpenRead(path);
        if(stream.Length!=length)throw new InvalidDataException("npc701_original_source_length");
        var bytes=new byte[length];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("npc701_original_source_length");
        return bytes;
    }
    internal static SourceDamageLifeParameters Read(int sourceId,int level,ReadOnlySpan<byte> master,
        ReadOnlySpan<byte> helper,ReadOnlySpan<byte> script)
    {
        if(sourceId!=701||level!=2)throw new NotSupportedException("npc701_original_L2_only");
        byte[] m=Require(master,470245,MasterSha256),h=Require(helper,7016,HelperSha256),s=Require(script,936,ScriptSha256);
        // Exact original physical row 663 includes ID701, MaxLevel20 and the
        // original ordinary-attack script path. It is not a live manager winner.
        string[] rows=Encoding.Latin1.GetString(m).Split("\r\n",StringSplitOptions.None);
        if(rows.Length<=662)throw new InvalidDataException("npc701_original_master_row");
        byte[] row=Encoding.Latin1.GetBytes(rows[662]);
        if(Convert.ToHexString(SHA256.HashData(row)).ToLowerInvariant()!=MasterRowSha256)
            throw new InvalidDataException("npc701_original_master_row");
        string[] cells=rows[662].Split('\t');
        if(cells.Length!=61||cells[0]!="701"||cells[2]!="20")throw new InvalidDataException("npc701_original_master_domain");
        var records=SourceSkillLiteralReader.ReadLevel(h,s,level,20);
        // Includes the empty base/cost/missile/state/immediate categories: no
        // ignored companions, extra records, inferred callback or cost overlay.
        if(records.Count!=1||records[0]!=("SKILL_MAGIC_DAMAGE_ATTRIB",1,MobileNpc701PracticeSource.DamageVector))
            throw new InvalidDataException("npc701_original_exact_configuration");
        return SourceDamageLifeParameters.Parse(new(records[0].Category,records[0].Index,records[0].Value));
    }
    private static byte[] Require(ReadOnlySpan<byte> bytes,int length,string sha256)
    {
        if(bytes.Length!=length||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=sha256)
            throw new InvalidDataException("npc701_original_source_identity");
        return bytes.ToArray();
    }
}
