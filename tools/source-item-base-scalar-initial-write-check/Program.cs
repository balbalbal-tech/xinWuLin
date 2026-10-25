using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;

// Pure source-configuration inspection. Never calls Host entry, original binary, native getters, RNG or gameplay.
int checks=0;
void Check(bool pass,string code) {checks++;if(!pass)throw new InvalidDataException(code);}
void Reject(Action action,string reason)
{
    bool rejected=false;try{action();}catch(InvalidDataException e) when(e.Message==reason){rejected=true;}
    Check(rejected,"expected_rejection_"+reason);
}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string End(IncrementalHash hash)=>Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
string N<T>(T? v) where T:struct,IFormattable=>v.HasValue?v.Value.ToString(null,CultureInfo.InvariantCulture):"~";
string Tuple(SourceDropItemTuple? key)=>key is {} k?$"{k.Genre},{k.Detail},{k.Particular}":"~";
var source=SourceItemConfiguration.Current;
var declarations=SourceNativeItemTemplateKeyConfiguration.Current;
var evidence=SourceNativeItemBaseScalarInitialWriteConfiguration.Current;
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
var expected=pins.RootElement;
Check(ReferenceEquals(evidence.Declarations,declarations),"owner_configuration");
Check(evidence.Tables.Count==29&&evidence.Rows.Count==30343&&evidence.InitialWriteRows==30216&&evidence.CanonicalInitialWriteRows==30132&&evidence.NativeOnlyInitialWriteRows==84&&evidence.UnsupportedKeyRows==127,"coverage_split");
Check(!evidence.RuntimeEnabled,"not_admission");
var tableResults=new List<object>();using var combined=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
int blanks5=0,blanks6=0,large6=0;
foreach(var table in evidence.Tables)
{
    var original=table.Declarations;var pin=original.Source;
    var expectedTable=expected.GetProperty("tables").EnumerateArray().Single(t=>t.GetProperty("sourcePath").GetString()==pin.SourcePath);
    Check(ReferenceEquals(original,declarations.Tables.Single(t=>t.Source.SourcePath==pin.SourcePath)),"table_owner");
    Check(table.Rows.Count==original.Rows.Count,"physical_rows_retained");
    var ending=pin.LineEnding=="LF"?CanonicalItemSourceLineEnding.LineFeed:CanonicalItemSourceLineEnding.CarriageReturnLineFeed;
    var wrong=pin.LineEnding=="LF"?CanonicalItemSourceLineEnding.CarriageReturnLineFeed:CanonicalItemSourceLineEnding.LineFeed;
    byte[] exact=CanonicalItemSourceBytes.ReadTable(source,pin.SourcePath,pin.SourceSha256,2_000_000,ending);
    Check(exact.Length==pin.SourceBytes&&Hash(exact)==pin.SourceSha256,"exact_bytes");
    Reject(()=>CanonicalItemSourceBytes.ReadTable(source,pin.SourcePath,pin.SourceSha256,2_000_000,wrong),pin.LineEnding=="LF"?"canonical_item_source_length":"canonical_item_source_source_identity");
    using var tableHash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    for(int i=0;i<table.Rows.Count;i++)
    {
        var row=table.Rows[i];var declaration=row.Declaration;
        Check(ReferenceEquals(declaration,original.Rows[i])&&ReferenceEquals(row,evidence.ForDeclaration(declaration)),"exact_declaration_ownership");
        Check(!row.RuntimeEnabled&&row.LaterFamilyHelperPreservation==SourceNativeItemUnprovenOutcome.Unknown&&declaration.LoadSuccess==SourceNativeItemUnprovenOutcome.Unknown&&declaration.RowEligibility==SourceNativeItemUnprovenOutcome.Unknown&&declaration.NativeDuplicateOutcome==SourceNativeItemUnprovenOutcome.Unknown,"all_unknowns_preserved");
        var parts=new List<string>{pin.SourcePath,declaration.PhysicalLine.ToString(CultureInfo.InvariantCulture),declaration.RawRowSha256,Tuple(declaration.CanonicalSourceKey),row.Status.ToString()};
        if(declaration.Status==SourceNativeItemDeclarationStatus.UnsupportedKeyFields)
        {
            Check(row.Status==SourceNativeItemBaseScalarInitialWriteStatus.UnsupportedKeyDeclaration&&row.Column5 is null&&row.Column6 is null&&declaration.ParsedInt32Tuple is null&&declaration.InitializerStoredKey is null,"unsupported_not_promoted_or_evaluated");
        }
        else
        {
            Check(row.Status==SourceNativeItemBaseScalarInitialWriteStatus.InitialWriteEvidence&&row.Column5 is not null&&row.Column6 is not null,"initial_write_projection");
            parts.Add(Tuple(declaration.ParsedInt32Tuple));parts.Add(Tuple(declaration.InitializerStoredKey!.Value.AsTuple));
            foreach(var field in new[]{row.Column5!,row.Column6!})
            {
                Check(field.RawText==declaration.RawConfiguration.GetProperty("cells")[field.PhysicalColumn-1].GetString(),"raw_cell_unchanged");
                Check(field.TemplateInt32==field.GetterInt32&&field.TemplateWidthBits==32,"separate_template_width");
                Check(field.ItemOffset==(field.PhysicalColumn==5?0x4cc:0x4d0)&&field.TemplateOffset==(field.PhysicalColumn==5?0xac:0xa8)&&field.InitialStoredWidthBits==(field.PhysicalColumn==5?16:32),"native_offset_and_width");
                if(field.RawText=="")
                { Check(field.StrictParsedInt32 is null&&field.GetterInt32==0&&field.ParseStatus==SourceNativeItemBaseScalarParseStatus.EmptyCellDefaultZero,"blank_not_authored_zero");if(field.PhysicalColumn==5)blanks5++;else blanks6++; }
                else Check(field.StrictParsedInt32==field.GetterInt32&&field.ParseStatus==SourceNativeItemBaseScalarParseStatus.CanonicalSignedInt32,"strict_parsed_separate");
                if(field.PhysicalColumn==6&&field.GetterInt32>32767)large6++;
                parts.AddRange([N((int?)field.PhysicalColumn),field.RawText!,field.ParseStatus.ToString(),N(field.StrictParsedInt32),N(field.GetterInt32),N(field.TemplateInt32),N((int?)field.TemplateOffset),N((int?)field.TemplateWidthBits),N((int?)field.ItemOffset),N((int?)field.InitialStoredWidthBits),N(field.InitialStoredBits)]);
            }
        }
        var bytes=Encoding.UTF8.GetBytes(string.Join('\t',parts)+"\n");tableHash.AppendData(bytes);combined.AppendData(bytes);
    }
    string digest=End(tableHash);Check(digest==expectedTable.GetProperty("projectionSha256").GetString(),"independent_python_all_row_projection");
    tableResults.Add(new{sourcePath=pin.SourcePath,rows=table.Rows.Count,projectionSha256=digest});
}
string projection=End(combined);Check(projection==expected.GetProperty("projectionSha256").GetString(),"all_30343_rows_order_and_values");
Check(blanks5==837&&blanks6==13764&&large6==58,"field_counts_32_bit_not_16_bit_column6");
foreach(var group in declarations.Rows.Where(r=>r.ParsedInt32Tuple.HasValue).GroupBy(r=>r.ParsedInt32Tuple!.Value))
    Check(evidence.FindParsedDeclarations(group.Key).Select(r=>r.Declaration).SequenceEqual(group),"parsed_duplicate_order_and_no_winner");
foreach(var group in declarations.Rows.Where(r=>r.InitializerStoredKey.HasValue).GroupBy(r=>r.InitializerStoredKey!.Value))
    Check(evidence.FindStoredDeclarations(group.Key).Select(r=>r.Declaration).SequenceEqual(group),"stored_duplicate_order_and_no_winner");
Check(evidence.FindParsedDeclarations(new(int.MaxValue,int.MaxValue,int.MaxValue)).Count==0,"missing_key_no_fallback");
Reject(()=>evidence.ForDeclaration(declarations.Rows[0] with {}),"native_item_base_scalar_initial_write_foreign_declaration");
var separatelyOwned=SourceNativeItemTemplateKeyConfiguration.Load(source);
Reject(()=>evidence.ForDeclaration(separatelyOwned.Rows[0]),"native_item_base_scalar_initial_write_foreign_declaration");
foreach(string? text in new string?[]{null,"+1","01","-0"," 1","1 ","1x","0x10","2147483648","-2147483649","１","\t1","1\0"})
foreach(int col in new[]{5,6})
{
    var field=SourceNativeItemBaseScalarInitialWriteConfiguration.ReadField(col,text);
    Check(field.RawText==text&&field.StrictParsedInt32 is null&&field.GetterInt32 is null&&field.TemplateInt32 is null&&field.InitialStoredBits is null,"unsupported_numeric_preserves_raw_no_default");
}
foreach(int v in new[]{int.MinValue,-65537,-1,0,32768,65535,65536,int.MaxValue})
foreach(int col in new[]{5,6})
{
    var field=SourceNativeItemBaseScalarInitialWriteConfiguration.ReadField(col,v.ToString(CultureInfo.InvariantCulture));
    uint bits=col==5?unchecked((ushort)v):unchecked((uint)v);
    Check(field.StrictParsedInt32==v&&field.TemplateInt32==v&&field.InitialStoredBits==bits,"explicit_low16_or_full32_not_clamp");
}
Reject(()=>SourceNativeItemBaseScalarInitialWriteConfiguration.ReadField(7,"0"),"native_item_base_scalar_initial_write_physical_column");
Reject(()=>CanonicalItemSourceBytes.ReadTable(source,"settings/item/book.txt",SourceNativeItemTemplateKeyConfiguration.Pins[0].SourceSha256,2_000_000,(CanonicalItemSourceLineEnding)99),"canonical_item_source_line_ending");
var stable=StableOutputSnapshot.Read(source);
var baseline=JsonSerializer.Deserialize<StableOutputSnapshot.Snapshot>(File.ReadAllBytes(args[1]))!;
Check(stable==baseline&&stable.RestrictionRows==18021&&stable.DeclarationRows==30343&&stable.PreludeRows==127,"old_family_and_native_declaration_and_prelude_serialized_shape_parity");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,initialWriteRows=evidence.InitialWriteRows,canonicalRows=evidence.CanonicalInitialWriteRows,nativeOnlyRows=evidence.NativeOnlyInitialWriteRows,unsupportedKeyRows=evidence.UnsupportedKeyRows,blanks5,blanks6,column6AboveSignedInt16=large6,projectionSha256=projection,tableResults,stable,wrongLineEndingTablesRejected=29,sourceConfigurationOnly=true,originalExecuted=false,rngExecuted=false,hostEntryExecuted=false,gameplayExecuted=false,runtimeAdmissionChanged=false,laterFamilyHelperPreservation="Unknown"},new JsonSerializerOptions{WriteIndented=true}));
