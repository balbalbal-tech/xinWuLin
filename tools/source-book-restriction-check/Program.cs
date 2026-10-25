using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;

// Immutable configuration projection only; no Host entry, store, gameplay,
// original binary/Lua, equipment predicate, actor, grant or save execution.
const string path="settings/item/book.txt";
const string sha="f7208c755495b2018bebd0611b08ca8d26f7aa1adf070ea0bdeb6dc8865166bc";
const string blob="e91595b73ad6776a441ef4cc75519721f9fb21bb";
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
Check(Hash(original)==sha&&Blob(original)==blob&&original.Length==81_040,"whole_source_bytes");
Check(table.GetProperty("columns").GetArrayLength()==30&&table.GetProperty("rows").GetArrayLength()==279,"source_layout");
int rows=0,blank=0,numeric=0,qualityWithSemicolon=0;
var details=new Dictionary<int,int>();
var exactRows=new List<object>();
foreach(var raw in table.GetProperty("rows").EnumerateArray())
{
    var k=raw.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
    rows++;int line=raw.GetProperty("physicalLine").GetInt32();
    var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
    Check(key.Genre==0&&key.Detail is 107 or 112,"book_tuple_domain");
    details[key.Detail]=details.GetValueOrDefault(key.Detail)+1;
    var source=config.FindAll(key).Single(x=>x.SourcePath==path&&x.PhysicalLine==line);
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==path&&x.Source.PhysicalLine==line);
    Check(view.Completeness==SourceItemRestrictionCompleteness.RecoveredBookSubset&&view.Book is not null,"book_partial_view");
    Check(view.Equipment is null&&view.OrdinaryWeapon is null,"no_false_three_cell_view");
    Check(view.Source==source&&source.RawRowSha256==raw.GetProperty("rawRowSha256").GetString()&&source.RawConfiguration.GetRawText()==raw.GetRawText(),"all_raw_cells_preserved");
    var evidence=view.Book!;
    Check(evidence.PhysicalLine==line&&evidence.RawRowSha256==source.RawRowSha256&&evidence.Detail==key.Detail,"evidence_identity");
    string text=raw.GetProperty("cells")[27].GetString()!;
    var field=evidence.RouteEvidence;
    Check(field.RawText==text,"route_raw_preserved");
    int expected;
    if(text.Length==0) {blank++;expected=0;Check(field.Kind==SourceRestrictionIntegerKind.EmptyCellDefaultZero,"route_empty_kind");}
    else {numeric++;expected=int.Parse(text,CultureInfo.InvariantCulture);Check(text==expected.ToString(CultureInfo.InvariantCulture)&&field.Kind==SourceRestrictionIntegerKind.CanonicalSignedInt32,"route_integer_kind");}
    Check(field.Value==expected&&evidence.RawRoute==expected&&evidence.NativeRoute==unchecked((short)expected),"route_getter_and_store");
    Check(evidence.NativeSex==0&&evidence.NativeBody==-1,"constructor_constants_not_cell_defaults");
    string[] qualityCells=new[]{15,16}.Select(i=>raw.GetProperty("cells")[i].GetString()!).ToArray();
    if(qualityCells.Any(x=>x.Contains(';')))qualityWithSemicolon++;
    using var serialized=JsonDocument.Parse(JsonSerializer.Serialize(view));
    Check(serialized.RootElement.TryGetProperty("Book",out var book)&&book.ValueKind==JsonValueKind.Object,"additive_book_query_shape");
    Check(!book.TryGetProperty("RawSex",out _)&&!book.TryGetProperty("RawBody",out _)&&!book.TryGetProperty("NumericEvidence",out _),"no_fabricated_authored_sex_body");
    Check(book.GetProperty("NativeSex").GetInt32()==0&&book.GetProperty("NativeBody").GetInt32()==-1,"serialized_constructor_constants");
    exactRows.Add(new {physicalLine=line,key,rawRowSha256=source.RawRowSha256,rawRoute=text,
        rawNonRestrictionColumns16And17=qualityCells,routeGetterInt32=expected,
        constructorConstants=new {nativeSex=(int)evidence.NativeSex,nativeBody=(int)evidence.NativeBody},nativeRoute=(int)evidence.NativeRoute});
}
Check(rows==273&&blank==103&&numeric==170&&details[107]==246&&details[112]==27,"book_coverage");
Check(qualityWithSemicolon>0,"real_quality_strings_not_restriction_integers");
Check((int)SourceItemRestrictionCompleteness.RecoveredOrnamentSubset==10&&(int)SourceItemRestrictionCompleteness.RecoveredArmorySubset==11&&(int)SourceItemRestrictionCompleteness.RecoveredBookSubset==12,"append_only_status");
var oldFamilies=new Dictionary<string,SourceItemRestrictionCompleteness>(StringComparer.Ordinal)
{
    ["settings/item/weapon.txt"]=SourceItemRestrictionCompleteness.RecoveredOrdinaryWeaponSubset,
    ["settings/item/cloth.txt"]=SourceItemRestrictionCompleteness.RecoveredClothSubset,
    ["settings/item/cap.txt"]=SourceItemRestrictionCompleteness.RecoveredCapSubset,
    ["settings/item/shoe.txt"]=SourceItemRestrictionCompleteness.RecoveredShoeSubset,
    ["settings/item/ring.txt"]=SourceItemRestrictionCompleteness.RecoveredRingSubset,
    ["settings/item/horse.txt"]=SourceItemRestrictionCompleteness.RecoveredHorseSubset,
    ["settings/item/ornament.txt"]=SourceItemRestrictionCompleteness.RecoveredOrnamentSubset,
    ["settings/item/armory.txt"]=SourceItemRestrictionCompleteness.RecoveredArmorySubset
};
var statuses=new Dictionary<string,int>(StringComparer.Ordinal);int allRows=0;
foreach(var t in config.Document.GetProperty("tables").EnumerateArray())
foreach(var raw in t.GetProperty("rows").EnumerateArray())
{
    var k=raw.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
    string sourcePath=t.GetProperty("sourcePath").GetString()!;int line=raw.GetProperty("physicalLine").GetInt32();
    var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
    var view=config.Restrictions.FindAll(key).Single(x=>x.Source.SourcePath==sourcePath&&x.Source.PhysicalLine==line);
    var expected=sourcePath==path?SourceItemRestrictionCompleteness.RecoveredBookSubset:
        oldFamilies.TryGetValue(sourcePath,out var status)?status:SourceItemRestrictionCompleteness.UnsupportedTableFamily;
    Check(view.Completeness==expected,"family_no_unintended_expansion");
    Check((view.Equipment is not null)==oldFamilies.ContainsKey(sourcePath)&&(view.Book is not null)==(sourcePath==path),"separate_evidence_domains");
    if(sourcePath!=path)
    {
        using var json=JsonDocument.Parse(JsonSerializer.Serialize(view));
        Check(!json.RootElement.TryGetProperty("Book",out _),"no_new_null_book_field_on_old_queries");
    }
    string name=view.Completeness.ToString();statuses[name]=statuses.GetValueOrDefault(name)+1;allRows++;
}
Check(allRows==38_339&&statuses[nameof(SourceItemRestrictionCompleteness.RecoveredBookSubset)]==273,"canonical_coverage");
Check(config.Restrictions.FindAll(new(0,107,int.MaxValue)).Count==0,"missing_key_no_fallback");
foreach(string unsupported in new[]{" 1","1x","2147483648","é","\0","12345678901234567890123456789012"})
    Check(SourceRestrictionInteger.Read(unsupported).Value is null,"numeric_domain_unchanged");
Check(SourceRestrictionInteger.Read(" ").Kind==SourceRestrictionIntegerKind.AsciiWhitespaceAtoiZero,"existing_ascii_space_domain");
var stable=StableFamilySnapshot.Read(config);
Check(stable.Rows==16_849&&stable.Sha256=="a51bbef0d72f956cc90e18af695d62f749bc85f0dd4195f788ca32cf0f0e46b4",
    "previous_eight_families_raw_typed_numeric_and_serialized_shape_identical");
Console.WriteLine(JsonSerializer.Serialize(new {status="PASS",checks,bookRows=rows,authoredRestrictionCells=rows,
    emptyRouteCells=blank,canonicalIntegerRouteCells=numeric,constructorConstantAssignments=rows*2,qualityWithSemicolon,
    canonicalDescriptors=allRows,statuses,sourceSha256=sha,sourceGitBlob=blob,exactRows,
    sourceConfigurationOnly=true,hostEntryPointExecuted=false,originalExecuted=false,gameplayExecuted=false,
    equipPredicateExecuted=false,runtimeAdmissionChanged=false,previousFamilyRows=stable.Rows,
    previousFamilyEvidenceAndQueryShapeSha256=stable.Sha256}));
