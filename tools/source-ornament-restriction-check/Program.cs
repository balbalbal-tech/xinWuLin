using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;

// Configuration/byte projection only. No BusinessEntry, BusinessStore, inventory,
// equip predicate, actor construction, original binary or Lua execution.
const string path="settings/item/ornament.txt";
const string sha="7ec3832551d47282cc68db876f8622021fc48bce18435d109f621b819f5a0570";
const string blob="8dd3305bee736c4bb8caf464c366d5798e6d12e4";
int checks=0;
void Check(bool pass,string code) {checks++;if(!pass)throw new InvalidDataException(code);}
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
Check(Hash(original)==sha&&Blob(original)==blob&&original.Length==table.GetProperty("bytes").GetInt32(),"whole_source_bytes");
Check(table.GetProperty("columns").GetArrayLength()==30,"header_layout");
int rows=0,cells=0,blank=0,numeric=0,changed=0;
var exactRows=new List<object>();
foreach(var raw in table.GetProperty("rows").EnumerateArray())
{
    if(raw.GetProperty("sourceKey").ValueKind==JsonValueKind.Null)continue;
    rows++;
    int line=raw.GetProperty("physicalLine").GetInt32();
    var keyJson=raw.GetProperty("sourceKey");
    var key=new SourceItemKey(keyJson.GetProperty("genre").GetInt32(),keyJson.GetProperty("detail").GetInt32(),keyJson.GetProperty("particular").GetInt32());
    Check(key.Genre==0&&key.Detail is >=119 and <=121,"ornament_tuple_domain");
    var source=config.FindAll(key).Single(x=>x.SourcePath==path&&x.PhysicalLine==line);
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==path&&x.Source.PhysicalLine==line);
    Check(view.Completeness==SourceItemRestrictionCompleteness.RecoveredOrnamentSubset&&view.Equipment is not null,"ornament_partial_view");
    Check(view.Source==source&&view.Source.RawRowSha256==raw.GetProperty("rawRowSha256").GetString(),"row_identity");
    var evidence=view.Equipment!;
    Check(view.OrdinaryWeapon is null&&evidence.PhysicalLine==line&&evidence.Detail==key.Detail&&evidence.RawRowSha256==source.RawRowSha256,"evidence_shape");
    string[] rawFields=new[]{15,16,27}.Select(i=>raw.GetProperty("cells")[i].GetString()!).ToArray();
    Check(evidence.NumericEvidence.Count==3,"numeric_count");
    int[] expected=new int[3];
    for(int i=0;i<3;i++)
    {
        cells++;string text=rawFields[i];var field=evidence.NumericEvidence[i];
        Check(field.RawText==text,"raw_field_preserved");
        if(text.Length==0) {blank++;expected[i]=0;Check(field.Kind==SourceRestrictionIntegerKind.EmptyCellDefaultZero,"empty_kind");}
        else {numeric++;expected[i]=int.Parse(text,CultureInfo.InvariantCulture);Check(text==expected[i].ToString(CultureInfo.InvariantCulture)&&field.Kind==SourceRestrictionIntegerKind.CanonicalSignedInt32,"integer_kind");}
        Check(field.Value==expected[i],"native_getter_projection");
    }
    Check(evidence.RawSex==expected[0]&&evidence.RawBody==expected[1]&&evidence.RawRoute==expected[2],"raw_integer_values");
    Check(evidence.NativeSex==unchecked((short)expected[0])&&evidence.NativeBody==unchecked((short)(expected[1]-1))&&evidence.NativeRoute==unchecked((short)expected[2]),"stored_short_projection");
    if(rawFields.Any(x=>x.Length>0))changed++;
    exactRows.Add(new {physicalLine=line,key,rawRowSha256=source.RawRowSha256,rawFields,
        nativeFields=new[]{(int)evidence.NativeSex,(int)evidence.NativeBody,(int)evidence.NativeRoute}});
}
Check(rows==1058&&cells==3174&&blank==1166&&numeric==2008&&changed==1004,"ornament_coverage");
// Stable enum values and unchanged current families. Zero matching raw views does
// not establish native lookup failure; the entire canonical corpus is data only.
Check((int)SourceItemRestrictionCompleteness.RecoveredRingSubset==8&&(int)SourceItemRestrictionCompleteness.RecoveredHorseSubset==9&&(int)SourceItemRestrictionCompleteness.RecoveredOrnamentSubset==10,"append_only_status");
var families=new Dictionary<string,SourceItemRestrictionCompleteness>(StringComparer.Ordinal)
{
    ["settings/item/weapon.txt"]=SourceItemRestrictionCompleteness.RecoveredOrdinaryWeaponSubset,
    ["settings/item/cloth.txt"]=SourceItemRestrictionCompleteness.RecoveredClothSubset,
    ["settings/item/cap.txt"]=SourceItemRestrictionCompleteness.RecoveredCapSubset,
    ["settings/item/shoe.txt"]=SourceItemRestrictionCompleteness.RecoveredShoeSubset,
    ["settings/item/ring.txt"]=SourceItemRestrictionCompleteness.RecoveredRingSubset,
    ["settings/item/horse.txt"]=SourceItemRestrictionCompleteness.RecoveredHorseSubset,
    [path]=SourceItemRestrictionCompleteness.RecoveredOrnamentSubset
};
var statuses=new Dictionary<string,int>(StringComparer.Ordinal);
int allRows=0;
foreach(var t in config.Document.GetProperty("tables").EnumerateArray())
foreach(var raw in t.GetProperty("rows").EnumerateArray())
{
    var k=raw.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
    string sourcePath=t.GetProperty("sourcePath").GetString()!;int line=raw.GetProperty("physicalLine").GetInt32();
    var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==sourcePath&&x.Source.PhysicalLine==line);
    var expected=families.TryGetValue(sourcePath,out var status)?status:SourceItemRestrictionCompleteness.UnsupportedTableFamily;
    Check(view.Completeness==expected,"family_no_unintended_expansion");
    Check((view.Equipment is not null)==families.ContainsKey(sourcePath),"unsupported_null_evidence");
    string name=view.Completeness.ToString();statuses[name]=statuses.GetValueOrDefault(name)+1;allRows++;
}
Check(allRows==38_339&&statuses[nameof(SourceItemRestrictionCompleteness.RecoveredOrnamentSubset)]==1058,"canonical_coverage");
Check(config.Restrictions.FindAll(new(0,119,int.MaxValue)).Count==0,"missing_key_no_fallback");
// Test the lexical projection fence, not gameplay. Raw unsupported spellings
// remain unknown; the extension does not trim, broaden atoi or add a per-row case.
foreach(string unsupported in new[]{" 1","1x","2147483648","é","\0","12345678901234567890123456789012"})
    Check(SourceRestrictionInteger.Read(unsupported).Value is null,"numeric_domain_unchanged");
Check(SourceRestrictionInteger.Read(" ").Kind==SourceRestrictionIntegerKind.AsciiWhitespaceAtoiZero,"existing_ascii_space_domain");
var stable=StableFamilySnapshot.Read(config);
Check(stable.Rows==15_451&&stable.Sha256=="d9bff63616b2d7ec5b138260ba4b0837fe2c6ade8e6743ca5b16c64cae0d3189",
    "previous_six_families_byte_identical_evidence");
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",checks,ornamentRows=rows,restrictionCells=cells,emptyCells=blank,
    canonicalIntegerCells=numeric,rowsWithExplicitRestrictions=changed,canonicalDescriptors=allRows,statuses,
    sourceSha256=sha,sourceGitBlob=blob,exactRows,sourceConfigurationOnly=true,hostEntryPointExecuted=false,
    originalExecuted=false,gameplayExecuted=false,equipPredicateExecuted=false,runtimeAdmissionChanged=false,
    previousFamilyRows=stable.Rows,previousFamilyEvidenceSha256=stable.Sha256}));
