using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;

// Immutable source configuration only, not Host/store/gameplay/admission execution.
const string path="settings/item/gang_tokens.txt";
const string sha="53ee7d03105c0c579b36b184a330569fa6f67d34889069a8e33d60fdca8d7470";
const string blob="5aab431902a5304bb117ad67ff5db0f3e7aa3db5";
int checks=0;
void Check(bool pass,string code) {checks++;if(!pass)throw new InvalidDataException(code);}
void Reject(Action action,string reason)
{
    bool rejected=false;try{action();}catch(InvalidDataException e) when(e.Message==reason){rejected=true;}
    Check(rejected,"expected_rejection_"+reason);
}
string Hash(byte[] value)=>Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
string Blob(byte[] value)
{
    using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
    hash.AppendData(Encoding.ASCII.GetBytes("blob "+value.Length.ToString(CultureInfo.InvariantCulture)+"\0"));hash.AppendData(value);
    return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
}
var config=SourceItemConfiguration.Current;
var table=config.Document.GetProperty("tables").EnumerateArray().Single(x=>x.GetProperty("sourcePath").GetString()==path);
Check(table.GetProperty("sha256").GetString()==sha&&table.GetProperty("gitBlob").GetString()==blob,"source_identity");
byte[] original=CanonicalItemSourceBytes.ReadTable(config,path,sha,2_000_000);
Check(Hash(original)==sha&&Blob(original)==blob&&original.Length==4_232,"whole_source_bytes");
Check(original[^2]==13&&original[^1]==10,"exact_crlf_final_crlf");
Reject(()=>CanonicalItemSourceBytes.ReadTable(config,path,sha,2_000_000,CanonicalItemSourceLineEnding.LineFeed),"canonical_item_source_source_identity");
Check(table.GetProperty("columns").GetArrayLength()==30&&table.GetProperty("rows").GetArrayLength()==22,"source_layout");
int rows=0,blank=0;
var exactRows=new List<object>();
foreach(var raw in table.GetProperty("rows").EnumerateArray())
{
    var k=raw.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
    rows++;int line=raw.GetProperty("physicalLine").GetInt32();
    var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
    Check(key.Genre==0&&key.Detail==155,"gang_tokens_tuple_domain");
    var source=config.FindAll(key).Single(x=>x.SourcePath==path&&x.PhysicalLine==line);
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==path&&x.Source.PhysicalLine==line);
    Check(view.Completeness==SourceItemRestrictionCompleteness.RecoveredGangTokenSubset&&view.Equipment is not null,"gang_tokens_partial_view");
    Check(view.Book is null&&view.OrdinaryWeapon is null,"no_wrong_evidence_type");
    Check(view.Source==source&&source.RawRowSha256==raw.GetProperty("rawRowSha256").GetString()&&source.RawConfiguration.GetRawText()==raw.GetRawText(),"all_raw_cells_preserved");
    var evidence=view.Equipment!;
    Check(evidence.PhysicalLine==line&&evidence.RawRowSha256==source.RawRowSha256&&evidence.Detail==155,"evidence_identity");
    Check(evidence.NumericEvidence.Count==3,"three_authored_restriction_cells");
    var fields=new List<object>();int[] indices=[15,16,27];
    for(int i=0;i<3;i++)
    {
        string text=raw.GetProperty("cells")[indices[i]].GetString()!;var field=evidence.NumericEvidence[i];
        Check(text==""&&field.RawText==text&&field.Kind==SourceRestrictionIntegerKind.EmptyCellDefaultZero&&field.Value==0,"source_empty_getter_default");blank++;
        fields.Add(new {column=indices[i]+1,rawText=text,kind=field.Kind.ToString(),getterInt32=field.Value});
    }
    Check(evidence.RawSex==0&&evidence.RawBody==0&&evidence.RawRoute==0,"raw_default_values");
    Check(evidence.NativeSex==0&&evidence.NativeBody==-1&&evidence.NativeRoute==0,"body_decrement_then_three_narrowing_copies");
    using var serialized=JsonDocument.Parse(JsonSerializer.Serialize(view));
    Check(serialized.RootElement.GetProperty("Equipment").ValueKind==JsonValueKind.Object&&!serialized.RootElement.TryGetProperty("Book",out _),"existing_equipment_shape");
    exactRows.Add(new {physicalLine=line,sourceKey=key,rawRowSha256=source.RawRowSha256,fields,
        nativeSex=(int)evidence.NativeSex,nativeBody=(int)evidence.NativeBody,nativeRoute=(int)evidence.NativeRoute});
}
Check(rows==20&&blank==60,"gang_tokens_coverage");
Check((int)SourceItemRestrictionCompleteness.RecoveredBookSubset==12&&(int)SourceItemRestrictionCompleteness.RecoveredLeftPearlSubset==13&&(int)SourceItemRestrictionCompleteness.RecoveredGangTokenSubset==14,"append_only_status");
var families=new Dictionary<string,SourceItemRestrictionCompleteness>(StringComparer.Ordinal)
{
    ["settings/item/weapon.txt"]=SourceItemRestrictionCompleteness.RecoveredOrdinaryWeaponSubset,
    ["settings/item/cloth.txt"]=SourceItemRestrictionCompleteness.RecoveredClothSubset,
    ["settings/item/cap.txt"]=SourceItemRestrictionCompleteness.RecoveredCapSubset,
    ["settings/item/shoe.txt"]=SourceItemRestrictionCompleteness.RecoveredShoeSubset,
    ["settings/item/ring.txt"]=SourceItemRestrictionCompleteness.RecoveredRingSubset,
    ["settings/item/horse.txt"]=SourceItemRestrictionCompleteness.RecoveredHorseSubset,
    ["settings/item/ornament.txt"]=SourceItemRestrictionCompleteness.RecoveredOrnamentSubset,
    ["settings/item/armory.txt"]=SourceItemRestrictionCompleteness.RecoveredArmorySubset,
    ["settings/item/book.txt"]=SourceItemRestrictionCompleteness.RecoveredBookSubset,
    ["settings/item/left_pearl.txt"]=SourceItemRestrictionCompleteness.RecoveredLeftPearlSubset,
    [path]=SourceItemRestrictionCompleteness.RecoveredGangTokenSubset
};
var statuses=new Dictionary<string,int>(StringComparer.Ordinal);int allRows=0;
foreach(var t in config.Document.GetProperty("tables").EnumerateArray())
foreach(var raw in t.GetProperty("rows").EnumerateArray())
{
    var k=raw.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
    string sourcePath=t.GetProperty("sourcePath").GetString()!;int line=raw.GetProperty("physicalLine").GetInt32();
    var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==sourcePath&&x.Source.PhysicalLine==line);
    var expected=families.TryGetValue(sourcePath,out var status)?status:SourceItemRestrictionCompleteness.UnsupportedTableFamily;
    Check(view.Completeness==expected,"family_no_unintended_expansion");
    bool isBook=sourcePath=="settings/item/book.txt";
    Check((view.Equipment is not null)==(families.ContainsKey(sourcePath)&&!isBook)&&(view.Book is not null)==isBook,"separate_evidence_domains");
    string name=view.Completeness.ToString();statuses[name]=statuses.GetValueOrDefault(name)+1;allRows++;
}
Check(allRows==38_339&&statuses[nameof(SourceItemRestrictionCompleteness.RecoveredGangTokenSubset)]==20&&statuses[nameof(SourceItemRestrictionCompleteness.UnsupportedTableFamily)]==20_318,"canonical_coverage");
Check(config.Restrictions.FindAll(new(0,155,int.MaxValue)).Count==0,"missing_key_no_fallback");
var stable=StableFamilySnapshot.Read(config);
Check(stable.Rows==18_001&&stable.Sha256=="9a2b34adbbc3073b5e21e0c8f1f6389ffe0b018c3ad4e2f9f8111cd1b8feec9c","previous_ten_family_raw_numeric_typed_serialized_output_identical");
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",checks,gangTokenRows=rows,authoredRestrictionCells=blank,
    canonicalDescriptors=allRows,statuses,sourceSha256=sha,sourceGitBlob=blob,sourceBytes=original.Length,sourceLineEnding="CRLF with final CRLF",exactRows,
    sourceConfigurationOnly=true,hostEntryPointExecuted=false,originalExecuted=false,gameplayExecuted=false,equipPredicateExecuted=false,runtimeAdmissionChanged=false,
    previousFamilyRows=stable.Rows,previousFamilyEvidenceAndQueryShapeSha256=stable.Sha256,wrongLineEndingsRejected=1,rngExecuted=false}));
