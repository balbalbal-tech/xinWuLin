using System.Buffers.Binary;
using System.Security.Cryptography;
namespace Jianxia2.Shared;

public static class CombatTestSkillSyncCodec
{
    public const int RecordSize = 16, MaximumCount = 2048;
    private static readonly string[] Capabilities = ["", "combat_test_derived_not_castable", "combat_test_passive_not_implemented", "combat_test_target_mode_not_implemented", "combat_test_skill_family_not_implemented", "combat_test_executor_unimplemented", "", ""];
    private static readonly string[] Visuals = ["unbound", "original-chant-channel-ready-go-hit-missile-empty", "original-chant-channel-damage-sound-ready-hit-empty-go-unbound", "original-chant-ready-channel-go-alias-unbound-hit-mesh-unbound", "original-chant-ready-go-hit-missile-sound-empty", "original-chant-ready-hit-damage-sound-go-unbound", "original-chant-ready-channel-go-hit-unbound", "original-chant-ready-go-hit-empty-missile-unbound", "original-main-stage-only"];
    public static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
    public static bool IsHash(string? value) => value is {Length:64} && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static bool IsSession(string? value) => value is {Length:32} && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static byte[] Encode(IReadOnlyList<CombatTestSkillSnapshot> rows)
    {
        if (rows.Count > MaximumCount) throw Invalid("count");
        var ordered = rows.OrderBy(x => x.SkillId).ToArray();
        byte[] data = new byte[ordered.Length * RecordSize]; int previous = 0;
        for (int i=0;i<ordered.Length;i++)
        {
            var row=ordered[i]; var dst=data.AsSpan(i*RecordSize,RecordSize);
            if(row.SkillId<=previous || row.Level is <=0 or >ushort.MaxValue || row.SourceClientSkillId is <=0 || row.CooldownMs is <0) throw Invalid("record");
            int capability=row.ExecutionKind=="new-level60-source-type1-primary"?7:row.ExecutionKind=="test-proxy-circle-pulse"?6:Array.IndexOf(Capabilities,row.UnavailableCode), visual=Array.IndexOf(Visuals,row.VisualCoverage);
            if(capability<0) throw Invalid("unknown_capability:"+row.UnavailableCode);
            if(visual<0) throw Invalid("unknown_visual:"+row.VisualCoverage);
            if(capability==6&&(row.SkillId!=2439||row.SourceClientSkillId!=11392||row.UnavailableCode!="")) throw Invalid("area_identity");
            if(capability==7&&(row.SkillId is not(35 or 36 or 38 or 39 or 41 or 46)||row.Level!=1||row.UnavailableCode!=""))throw Invalid("source_primary_identity");
            if(row.Executable!=(capability is 0 or 6 or 7) || row.ExecutionKind!=(capability==7?"new-level60-source-type1-primary":capability==6?"test-proxy-circle-pulse":capability==0?"test-proxy-single-impact":"unsupported")) throw Invalid("capability_mismatch");
            BinaryPrimitives.WriteInt32LittleEndian(dst,row.SkillId);
            BinaryPrimitives.WriteUInt16LittleEndian(dst[4..],(ushort)row.Level);
            dst[6]=(byte)capability; dst[7]=(byte)visual;
            BinaryPrimitives.WriteInt32LittleEndian(dst[8..],row.SourceClientSkillId??0);
            BinaryPrimitives.WriteInt32LittleEndian(dst[12..],row.CooldownMs??-1);
            previous=row.SkillId;
        }
        return data;
    }
    public static IReadOnlyList<CombatTestSkillSnapshot> Decode(byte[] data,int count,bool allowDeletes=false)
    {
        if(data is null || count<0 || count>MaximumCount || data.Length!=count*RecordSize) throw Invalid("length");
        var rows=new CombatTestSkillSnapshot[count]; int previous=0;
        for(int i=0;i<count;i++)
        {
            var src=data.AsSpan(i*RecordSize,RecordSize);
            int id=BinaryPrimitives.ReadInt32LittleEndian(src), level=BinaryPrimitives.ReadUInt16LittleEndian(src[4..]);
            int cap=src[6],visual=src[7],source=BinaryPrimitives.ReadInt32LittleEndian(src[8..]),cooldown=BinaryPrimitives.ReadInt32LittleEndian(src[12..]);
            if(id<=previous || cap>=Capabilities.Length || visual>=Visuals.Length || source<0 || cooldown < -1 || level==0&&!allowDeletes) throw Invalid("record");
            if(level==0 && (cap!=0 || visual!=0 || source!=0 || cooldown!=0)) throw Invalid("delete_record");
            if(cap==6&&(id!=2439||source!=11392||level==0))throw Invalid("area_identity");
            if(cap==7&&(id is not(35 or 36 or 38 or 39 or 41 or 46)||level!=1))throw Invalid("source_primary_identity");
            rows[i]=new(){SkillId=id,Level=level,Executable=cap is 0 or 6 or 7,ExecutionKind=cap==7?"new-level60-source-type1-primary":cap==6?"test-proxy-circle-pulse":cap==0?"test-proxy-single-impact":"unsupported",UnavailableCode=Capabilities[cap],VisualCoverage=Visuals[visual],SourceClientSkillId=source==0?null:source,CooldownMs=cooldown==-1?null:cooldown};
            previous=id;
        }
        return rows;
    }
    private static Dictionary<int,byte[]> Records(byte[] data,bool deletes=false)
    {
        var rows=Decode(data,data.Length/RecordSize,deletes); var map=new Dictionary<int,byte[]>();
        for(int i=0;i<rows.Count;i++)map.Add(rows[i].SkillId,data.AsSpan(i*RecordSize,RecordSize).ToArray());
        return map;
    }
    private static byte[] Join(Dictionary<int,byte[]> records)
    {
        if(records.Count>MaximumCount)throw Invalid("count");
        byte[] result=new byte[records.Count*RecordSize]; int i=0;
        foreach(var row in records.OrderBy(x=>x.Key)){row.Value.CopyTo(result,i*RecordSize);i++;}
        return result;
    }
    public static byte[] Diff(byte[] previous,byte[] current)
    {
        var old=Records(previous);var next=Records(current);var delta=new Dictionary<int,byte[]>();
        foreach(var row in next)if(!old.TryGetValue(row.Key,out var before)||!before.AsSpan().SequenceEqual(row.Value))delta[row.Key]=row.Value;
        foreach(int id in old.Keys)if(!next.ContainsKey(id)){var deleted=new byte[RecordSize];BinaryPrimitives.WriteInt32LittleEndian(deleted,id);delta[id]=deleted;}
        return Join(delta);
    }
    public static byte[] Apply(byte[] previous,byte[] delta)
    {
        var current=Records(previous);var changes=Records(delta,true);
        foreach(var row in changes)if(BinaryPrimitives.ReadUInt16LittleEndian(row.Value.AsSpan(4))==0){if(!current.Remove(row.Key))throw Invalid("delete_missing");}else current[row.Key]=row.Value;
        return Join(current);
    }
    private static InvalidDataException Invalid(string reason)=>new("combat_test_skill_sync_"+reason);
}
