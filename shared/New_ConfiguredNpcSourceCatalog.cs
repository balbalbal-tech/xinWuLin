using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Shared.ConfiguredWorld;

public sealed record NewConfiguredNpcSourcePage(string Kind,string Title,string[] Lines,NewConfiguredNpcReadChoice[] Choices,int Pages);

/// <summary>Exact frozen worlddb-derived source, not an executable quest capability catalog.</summary>
public sealed class NewConfiguredNpcSourceCatalog
{
    public const string ArtifactSha256="320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10";
    public const string DecodedSha256="511d9812c6467a7487029caf199b00c59957f333afbba1762b040e942daed380";
    public const string PopulationDecodedSha256="0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816";
    private sealed record Choice(string Key,string Label,string Role,string Kind,string[] Lines);
    private sealed record Npc(uint EntityId,uint SpawnId,uint PrototypeId,uint MapId,string Name,string RecordHash,double X,double Y,double Z,Choice[] Choices);
    private readonly Dictionary<uint,Npc> npcs;
    public string IdentitySha256=>ArtifactSha256;
    public int NpcCount=>npcs.Count;
    public int ChoiceCount=>npcs.Values.Sum(x=>x.Choices.Length);
    private NewConfiguredNpcSourceCatalog(Dictionary<uint,Npc> npcs){this.npcs=npcs;}
    public static NewConfiguredNpcSourceCatalog Load(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path");
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length is <1 or >1024*1024)throw Bad("compressed_budget");
        byte[] bytes=new byte[(int)file.Length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw Bad("file_changed");
        return Compile(bytes);
    }
    public static NewConfiguredNpcSourceCatalog Compile(ReadOnlyMemory<byte> snapshot)
    {
        if(snapshot.Length is <1 or >1024*1024)throw Bad("compressed_budget");
        byte[] owned=snapshot.ToArray();
        if(Sha(owned)!=ArtifactSha256)throw Bad("artifact_pin");
        using var compressed=new MemoryStream(owned,false);using var gzip=new GZipStream(compressed,CompressionMode.Decompress);
        using var decoded=new MemoryStream();byte[] buffer=new byte[32768];int count;
        while((count=gzip.Read(buffer))>0){if(decoded.Length+count>12*1024*1024)throw Bad("decoded_budget");decoded.Write(buffer,0,count);}
        byte[] bytes=decoded.ToArray();if(Sha(bytes)!=DecodedSha256)throw Bad("decoded_pin");
        using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=24});
        NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(doc.RootElement);
        var root=doc.RootElement;
        if(root.GetProperty("schemaVersion").GetInt32()!=1||S(root,"profile")!=NewConfiguredNpcReadProtocol.Profile||
            S(root,"sourceRevision")!=NewConfiguredPopulationContract.SourceSchemaRevision||S(root,"worlddbSha256")!=NewConfiguredPopulationContract.RetainedInputSha256||
            S(root,"populationDecodedSha256")!=PopulationDecodedSha256||S(root.GetProperty("language"),"languageField")!="stringCN")throw Bad("identity");
        var policy=root.GetProperty("executionPolicy");
        foreach(string flag in new[]{"questExecutionEnabled","rewardExecutionEnabled","acceptSubmitCancelEnabled","eligibilityEvaluated","scriptExecutionEnabled","functionExecutionEnabled"})if(policy.GetProperty(flag).GetBoolean())throw Bad("execution_not_allowed");
        if(!policy.GetProperty("readOnly").GetBoolean()||!policy.GetProperty("headlessChoicesSuppressed").GetBoolean()||!policy.GetProperty("noSourceTitleFallback").GetBoolean())throw Bad("readonly_policy");
        var rows=root.GetProperty("npcs");if(rows.GetArrayLength()!=1152)throw Bad("npc_count");
        var result=new Dictionary<uint,Npc>();
        foreach(var n in rows.EnumerateArray())
        {
            uint id=U(n,"entityId"),spawn=U(n,"spawnId"),proto=U(n,"prototypeId"),map=U(n,"mapId");
            var position=n.GetProperty("sourcePosition");double x=position.GetProperty("x").GetDouble(),y=position.GetProperty("y").GetDouble(),z=position.GetProperty("z").GetDouble();
            if(id!=100_000_000UL+spawn||spawn==0||proto==0||map==0||!double.IsFinite(x)||!double.IsFinite(y)||!double.IsFinite(z))throw Bad("npc_identity");
            string name=S(n,"name"),record=S(n,"sourceRecordSha256");if(name.Length is <1 or >256||!Hex(record))throw Bad("npc_text_identity");
            var choices=new List<Choice>();var keys=new HashSet<string>(StringComparer.Ordinal);
            foreach(var c in n.GetProperty("choices").EnumerateArray())
            {
                string key=S(c,"key"),kind=S(c,"kind"),role=S(c,"role"),label=S(c,"label");uint sourceId=U(c,"sourceId");
                if(!keys.Add(key)||label.Length is <1 or >256||c.GetProperty("headless").GetBoolean()||c.GetProperty("eligibilityEvaluated").GetBoolean()||S(c,"executionStatus")!="unsupported-read-only")throw Bad("choice_policy");
                var fields=c.GetProperty("sourceFields");
                if(kind=="Quest")
                {
                    if(role is not("publisher" or "verifier")||key!=$"quest:{sourceId}:{role}"||U(fields,"questTypeID")!=sourceId||fields.GetProperty("questFlags").GetProperty("isHeadless").GetBoolean())throw Bad("quest_identity");
                    var reference=fields.GetProperty(role=="publisher"?"questPublisher":"questVerifier");
                    if(!(U(reference,"objType")==2&&U(reference,"objID")==spawn||U(reference,"objType")==4&&U(reference,"objID")==proto))throw Bad("quest_exact_binding");
                    VerifyText(c.GetProperty("labelSource"),label,15,sourceId);
                }
                else if(kind=="Function")
                {
                    if(role!="function"||key!=$"function:{sourceId}"||U(fields,"Id")!=sourceId||S(c.GetProperty("labelSource"),"status")!="NOT_ORIGINAL_MENU_LABEL")throw Bad("function_identity");
                    bool Has(string field,uint value)=>fields.GetProperty(field).ValueKind==JsonValueKind.Array&&fields.GetProperty(field).EnumerateArray().Any(v=>v.GetUInt32()==value);
                    if(!Has("spawnIDs",spawn)&&!Has("protoIDs",proto))throw Bad("function_exact_binding");
                }
                else throw Bad("choice_kind");
                var lines=new List<string>{"NEW 来源预览；不是当前可接取/提交的任务。条件未计算，接取、完成、奖励、脚本和功能执行均未实现。",$"{kind} #{sourceId} · {role} · {key}","原文来自 string_text_list.stringCN；占位符按来源保留。其他语言、原剧情播放行为未恢复。"};
                if(kind=="Function")lines.Add("此项名称是 NEW 功能审计标签，不冒充原菜单文字。原功能参数只用于追溯，不执行。\n"+fields.GetRawText());
                else
                {
                    lines.Add($"原要求（尚未求值）：等级 {U(fields,"questReqMinLv")}..{U(fields,"questReqMaxLv")}；门派 {U(fields,"questReqSect")}；职业 {U(fields,"questReqCareer")}；性别 {U(fields,"questReqGender")}；所有其他源条件同样未授权。");
                    lines.Add("原条件（只读）："+fields.GetProperty("questConditions").GetRawText());
                }
                foreach(var group in c.GetProperty("dialogueGroups").EnumerateArray())
                {
                    string timing=S(group,"timing"),phase=S(group,"phase"),status=S(group,"status");int index=group.GetProperty("index").GetInt32();uint groupId=U(group,"groupId");
                    if(timing is not("before" or "after")||index is <0 or >4||new[]{"Accept","Finish","Failed","Cancel","Submit"}[index]!=phase)throw Bad("dialogue_phase");
                    lines.Add($"来源对话 {timing}[{index}] {phase} / group {groupId} / {status}（仅预览，不触发阶段）");
                    foreach(var line in group.GetProperty("lines").EnumerateArray())
                    {
                        uint dialogue=U(line,"dialogueId");var text=line.GetProperty("text");
                        if(line.GetProperty("behaviorExecutionEnabled").GetBoolean()||!line.GetProperty("sourceTitleNotUsedAsText").GetBoolean()||line.GetProperty("placeholdersExpanded").GetBoolean())throw Bad("dialogue_execution");
                        if(text.ValueKind==JsonValueKind.String){string value=text.GetString()!;VerifyText(line.GetProperty("textSource"),value,32,dialogue);lines.Add($"[source dialogue {dialogue}; type={U(line,"type")}; who={U(line,"who")}; param={U(line,"param")}]\n"+value);}
                        else lines.Add($"dialogue {dialogue}: MISSING_SOURCE_TEXT（未使用title补造）");
                    }
                }
                choices.Add(new(key,label,role,kind,Chunks(lines).ToArray()));
            }
            if(choices.Count>128||!result.TryAdd(id,new(id,spawn,proto,map,name,record,x,y,z,choices.ToArray())))throw Bad("npc_duplicate_or_budget");
        }
        if(result.Values.Sum(x=>x.Choices.Length)!=1763)throw Bad("choice_count");
        return new(result);
    }
    public void RequireEntity(NewConfiguredEntity entity)
    {
        if(!npcs.TryGetValue(entity.EntityId,out var n)||!entity.IsNpc||entity.SourceTable!="creature_spawn"||entity.SourceId!=n.SpawnId||entity.PrototypeId!=n.PrototypeId||entity.ClientMapId!=n.MapId||entity.Name!=n.Name||entity.SourceRecordSha256!=n.RecordHash||entity.X!=n.X||entity.Y!=n.Y||entity.Z!=n.Z)throw Bad("population_binding");
    }
    public NewConfiguredNpcSourcePage Page(uint entityId,string key,int page)
    {
        if(!npcs.TryGetValue(entityId,out var n))throw new InvalidOperationException("configured_npc_unknown_entity");
        if(key.Length==0)
        {
            int pages=Math.Max(1,(n.Choices.Length+NewConfiguredNpcReadProtocol.ChoicesPerPage-1)/NewConfiguredNpcReadProtocol.ChoicesPerPage);CheckPage(page,pages);
            return new("Menu",n.Name+" · 来源资料（NEW 只读）",["只查看已核来源的任务关联/功能；未计算前置条件，不接取、不完成、不发奖。","NPC spawn="+n.SpawnId+" / prototype="+n.PrototypeId+"；模型可能为明确NEW占位，身份不随模型改变。"],
                n.Choices.Skip(page*NewConfiguredNpcReadProtocol.ChoicesPerPage).Take(NewConfiguredNpcReadProtocol.ChoicesPerPage).Select(c=>new NewConfiguredNpcReadChoice(c.Key,(c.Role=="publisher"?"发布者":c.Role=="verifier"?"核验者":"功能资料")+" · "+c.Label+"（查看）",c.Kind)).ToArray(),pages);
        }
        var choice=n.Choices.SingleOrDefault(c=>c.Key==key)??throw new InvalidOperationException("configured_npc_choice_not_bound");
        int count=Math.Max(1,(choice.Lines.Length+NewConfiguredNpcReadProtocol.LinesPerPage-1)/NewConfiguredNpcReadProtocol.LinesPerPage);CheckPage(page,count);
        return new("SourcePreview",choice.Label+" · 来源预览",choice.Lines.Skip(page*NewConfiguredNpcReadProtocol.LinesPerPage).Take(NewConfiguredNpcReadProtocol.LinesPerPage).ToArray(),[],count);
    }
    public void ValidateResultContent(NewConfiguredNpcReadResult value)
    {
        if(value.ChoiceKey is null||value.ChoiceKey.Length>80)throw Bad("result_choice_key");
        var expected=Page(value.EntityId,value.ChoiceKey,value.Page);
        if(value.Kind!=expected.Kind||value.Title!=expected.Title||value.Pages!=expected.Pages||!value.Lines.SequenceEqual(expected.Lines)||!value.Choices.SequenceEqual(expected.Choices))throw Bad("result_source_mismatch");
    }
    private static IEnumerable<string> Chunks(IEnumerable<string> lines)
    {
        foreach(string line in lines)
        {
            if(line.Length==0){yield return "";continue;}
            for(int at=0;at<line.Length;){int length=Math.Min(NewConfiguredNpcReadProtocol.MaximumLineCharacters,line.Length-at);if(at+length<line.Length&&char.IsHighSurrogate(line[at+length-1]))length--;yield return line.Substring(at,length);at+=length;}
        }
    }
    private static void VerifyText(JsonElement proof,string text,int type,uint id)
    {if(S(proof,"status")!="PRESENT"||S(proof,"table")!="string_text_list"||S(proof,"languageField")!="stringCN"||S(proof,"stringId")!=(((long)type<<32)+id).ToString(System.Globalization.CultureInfo.InvariantCulture)||S(proof,"sha256")!=Sha(Encoding.UTF8.GetBytes(text)))throw Bad("text_source_pin");}
    private static void CheckPage(int page,int pages){if(page<0||page>=pages)throw new InvalidOperationException("configured_npc_page_range");}
    private static string Sha(byte[] value)=>Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    private static bool Hex(string value)=>value.Length==64&&value.All(char.IsAsciiHexDigit);
    private static uint U(JsonElement e,string key)=>e.GetProperty(key).GetUInt32();
    private static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()??throw Bad("missing_text");
    private static InvalidDataException Bad(string reason)=>new("configured_npc_source_"+reason);
}
