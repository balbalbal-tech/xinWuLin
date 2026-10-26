using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Byte-pinned2336 L1 configuration. Legacy Read retains its bounded VM API;
// the existing production parameter owner uses ReadOriginalLiteral.
internal static class QiongtuSourceConfig
{
    internal const string FunctionsHash="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal const string SourceHash="db176d18f780faa8e734493c157c4e39f784ed158ece78af0ceab67dee979c11";
    private static readonly string[] Categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
    internal static TumoSourceConfiguration Read(int sourceId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(sourceId,level,functions,script);
        using var reader=new PrivateReader(f,s,sourceId);var records=new List<TumoSourceRecord>();
        for(int category=0;category<Categories.Length;category++)
        {
            bool ended=false;
            for(int index=1;index<=reader.TerminatorIndex(category);index++)
            {
                byte[] value=reader.Query(category,index);
                if(value.Length==1&&value[0]==0){ended=true;break;}
                if(value.Any(b=>b is <32 or >126))throw new InvalidDataException("qiongtu_configuration_non_ascii");
                records.Add(new(Categories[category],index,Encoding.ASCII.GetString(value)));
            }
            if(!ended)throw new InvalidDataException("qiongtu_configuration_unterminated");
        }
        return Complete(sourceId,level,records);
    }
    // Nonexecuting existing L1 consumer; legacy Read retains its VM path.
    internal static TumoSourceConfiguration ReadOriginalLiteral(int sourceId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(sourceId,level,functions,script);
        int maximum=SourceSkillConfiguration.Current.Require(sourceId).MaxLevel
            ??throw new InvalidDataException("qiongtu_source_level_domain");
        var records=SourceSkillLiteralReader.ReadLevel(f,s,level,maximum)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToList();
        return Complete(sourceId,level,records);
    }
    private static (byte[] Helper,byte[] Script) PrepareOriginal(int sourceId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        if(level!=1)throw new NotSupportedException("qiongtu_source_L1_only");
        if(sourceId!=2336)throw new NotSupportedException("qiongtu_only_source2336");
        const int length=1354; const string hash=SourceHash;
        byte[] f=RequireOriginal(functions,7016,FunctionsHash),s=RequireOriginal(script,length,hash);
        return (f,s);
    }
    private static TumoSourceConfiguration Complete(int sourceId,int level,List<TumoSourceRecord> records)
    {
        var costs=records.Where(r=>r.Category==Categories[1]).ToArray();
        if(costs.Length!=1||costs[0].Index!=1||costs[0].Value!="cost_mana_point,1")throw new InvalidDataException("qiongtu_exact_MP1");
        return new(sourceId,level,records.AsReadOnly(),1);
    }
    private static byte[] RequireOriginal(ReadOnlySpan<byte> bytes,int length,string sha)
    {
        if(bytes.Length!=length||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("qiongtu_configuration_source_identity");
        return bytes.ToArray();
    }
    private sealed class PrivateReader : IDisposable
    {
        private readonly LuaVm vm;
        private readonly int sourceId;
        private int category, index, reads;
        private byte[]? reply;
        private bool running;
        internal PrivateReader(byte[] functions, byte[] script, int sourceId)
        {
            this.sourceId = sourceId;
            vm = new LuaVm(Transport, 2 * 1024 * 1024, 100000);
            try
            {
                var loaded = vm.Load(Chunks(functions, script));
                if (!loaded.Success) throw new InvalidDataException("qiongtu_configuration_load:" + loaded.Error);
            }
            catch { vm.Dispose(); throw; }
        }
        internal int TerminatorIndex(int category)
        {
            if (category is < 0 or > 5) throw new InvalidOperationException("qiongtu_configuration_category_domain");
            return 3; // Source base has2 records; all remaining categories have at most1.
        }
        internal byte[] Query(int category, int index)
        {
            if (running || category is < 0 or > 5 || index < 1 || index > TerminatorIndex(category))
                throw new InvalidOperationException("qiongtu_configuration_query_domain");
            this.category = category; this.index = index; reads = 0; reply = null; running = true;
            try
            {
                var result = vm.Run(1);
                if (!result.Success || reads != 3 || reply is null)
                    throw new InvalidDataException("qiongtu_configuration_query:" + result.Error);
                return reply.ToArray();
            }
            finally { running = false; }
        }
        private HostReply Transport(HostCall call)
        {
            if (!running || call.Player != 1) throw new NotSupportedException("qiongtu_configuration_no_gameplay_context");
            if (call.Operation == 1 && reply is null && call.A == reads + 1 && call.B == 0 && call.C == 0 && call.D == 0)
            {
                reads++;
                return new(call.A switch { 1 => category, 2 => index, 3 => 1, _ => throw new InvalidDataException("qiongtu_configuration_argument_count") });
            }
            if (call.Operation == 4 && reads == 3 && reply is null && call.Message.Length is > 0 and <= 319)
            { reply = call.Message.ToArray(); return new(); }
            throw new NotSupportedException("qiongtu_configuration_host_operation");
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
