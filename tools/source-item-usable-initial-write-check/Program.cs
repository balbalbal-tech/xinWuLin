using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;

// Source configuration only. Does not execute original binary, RNG, Lua, Host entry, consumable use or actor state.
int checks=0;
void Check(bool pass,string code) {checks++;if(!pass)throw new InvalidDataException(code);}
void Reject(Action action,string reason)
{ bool rejected=false;try{action();}catch(InvalidDataException e) when(e.Message==reason){rejected=true;}Check(rejected,"expected_rejection_"+reason); }
string N<T>(T? v) where T:struct,IFormattable=>v.HasValue?v.Value.ToString(null,CultureInfo.InvariantCulture):"~";
string Tuple(SourceDropItemTuple key)=>$"{key.Genre},{key.Detail},{key.Particular}";
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
var canonical=SourceItemConfiguration.Current;
var keys=SourceNativeItemTemplateKeyConfiguration.Current;
var config=SourceNativeItemUsableInitialWriteConfiguration.Current;
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
Check(ReferenceEquals(keys,config.Declarations)&&ReferenceEquals(config.SourceTable,keys.Tables.Single(t=>t.Source.SourcePath==SourceNativeItemUsableInitialWriteConfiguration.SourcePath)),"exact_owner");
Check(config.Rows.Count==477&&config.ExcludedGenre2Declarations.Count==3&&!config.RuntimeEnabled,"bounded_domain");
var sourceBytes=CanonicalItemSourceBytes.ReadTable(canonical,SourceNativeItemUsableInitialWriteConfiguration.SourcePath,SourceNativeItemUsableInitialWriteConfiguration.SourceSha256,200_000);
Check(sourceBytes.Length==115583&&Hash(sourceBytes)==SourceNativeItemUsableInitialWriteConfiguration.SourceSha256,"exact_crlf_bytes");
Reject(()=>CanonicalItemSourceBytes.ReadTable(canonical,SourceNativeItemUsableInitialWriteConfiguration.SourcePath,SourceNativeItemUsableInitialWriteConfiguration.SourceSha256,200_000,CanonicalItemSourceLineEnding.LineFeed),"canonical_item_source_source_identity");
using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
var blanks=new Dictionary<int,int>();int nonzero=0,positive=0;
foreach(var row in config.Rows)
{
    var d=row.Declaration;var key=d.ParsedInt32Tuple!.Value;
    Check(key.Genre==1&&d.CanonicalSourceKey==key&&d.InitializerStoredKey!.Value.AsTuple==key,"exact_canonical_and_stored_tuple");
    Check(ReferenceEquals(row,config.ForDeclaration(d))&&ReferenceEquals(d,config.SourceTable.Rows.Single(r=>r.PhysicalLine==d.PhysicalLine)),"declaration_reference_identity");
    Check(row.Status==SourceNativeItemUsableInitialWriteStatus.InitialWriteEvidence&&!row.RuntimeEnabled&&row.LaterFinalState==SourceNativeItemUnprovenOutcome.Unknown&&d.RowEligibility==SourceNativeItemUnprovenOutcome.Unknown&&d.NativeDuplicateOutcome==SourceNativeItemUnprovenOutcome.Unknown,"unknowns_no_admission");
    Check(row.Fields.Select(f=>f.PhysicalColumn).SequenceEqual(new[]{16,17,18,28}),"four_physical_columns");
    var line=new List<string>{d.Source.SourcePath,N((int?)d.PhysicalLine),d.RawRowSha256,Tuple(key)};
    foreach(var f in row.Fields)
    {
        Check(f.RawText==d.RawConfiguration.GetProperty("cells")[f.PhysicalColumn-1].GetString(),"raw_cell_unchanged");
        Check(f.TemplateWidthBits==32&&f.InitialWrites.Count==(f.PhysicalColumn==16?3:1)&&f.InitialWrites.All(w=>w.WidthBits==(f.PhysicalColumn==16?32:16)),"native_copy_widths");
        if(f.RawText=="")
        { Check(f.StrictParsedInt32 is null&&f.GetterInt32==0&&f.ParseStatus==SourceNativeItemUsableIntegerStatus.EmptyCellDefaultZero,"blank_not_authored_zero");blanks[f.PhysicalColumn]=blanks.GetValueOrDefault(f.PhysicalColumn)+1; }
        else Check(f.StrictParsedInt32==f.GetterInt32&&f.ParseStatus==SourceNativeItemUsableIntegerStatus.CanonicalSignedInt32,"strict_parsed");
        line.AddRange([N((int?)f.PhysicalColumn),f.RawText!,f.ParseStatus.ToString(),N(f.StrictParsedInt32),N(f.GetterInt32),N((uint?)f.ProducerCallAddress),N((int?)f.TemplateOffset),N((int?)f.TemplateWidthBits),f.TemplateArithmetic.ToString(),N(f.TemplateInt32),f.ConstructorArithmetic.ToString(),N(f.ConstructorInt32)]);
        foreach(var w in f.InitialWrites)line.Add(string.Join(',',N((int?)w.ItemOffset),N((int?)w.WidthBits),N((uint?)w.InstructionAddress),N(w.StoredBits)));
    }
    foreach(var w in row.ConditionalWrites)
    {
        Check(w.WidthBits==8&&w.BranchTaken.HasValue&&w.WrittenBits==(w.BranchTaken==true?1u:null),"skipped_branch_is_not_zero_store");
        line.Add(string.Join(',',N((int?)w.ItemOffset),N((int?)w.WidthBits),N((uint?)w.InstructionAddress),w.Predicate.ToString(),w.PredicateReached==true?"true":"false",w.BranchTaken==true?"true":"false",N(w.WrittenBits)));
    }
    Check(row.ConditionalWrites[0].PredicateReached==true&&row.ConditionalWrites[1].PredicateReached==row.ConditionalWrites[0].BranchTaken,"second_predicate_not_reached_after_zero");
    if(row.ConditionalWrites[0].BranchTaken==true)nonzero++;
    if(row.ConditionalWrites[1].BranchTaken==true)positive++;
    digest.AppendData(Encoding.UTF8.GetBytes(string.Join('\t',line)+"\n"));
}
string projection=Convert.ToHexString(digest.GetHashAndReset()).ToLowerInvariant();
Check(projection==pins.RootElement.GetProperty("projectionSha256").GetString(),"independent_python_all_477_projections");
Check(blanks[16]==194&&blanks[17]==177&&blanks[18]==114&&blanks[28]==214&&nonzero==363&&positive==15,"source_field_counts");
foreach(var excluded in config.ExcludedGenre2Declarations)
{
    Check(config.FindParsedDeclarations(excluded.ParsedInt32Tuple!.Value).Count==0&&config.FindStoredDeclarations(excluded.InitializerStoredKey!.Value).Count==0,"genre2_not_projected");
    Reject(()=>config.ForDeclaration(excluded),"native_item_usable_initial_write_declaration_not_owned_in_genre1_domain");
}
foreach(var group in config.Rows.GroupBy(r=>r.Declaration.ParsedInt32Tuple!.Value))
    Check(config.FindParsedDeclarations(group.Key).SequenceEqual(group),"parsed_duplicate_order");
foreach(var group in config.Rows.GroupBy(r=>r.Declaration.InitializerStoredKey!.Value))
    Check(config.FindStoredDeclarations(group.Key).SequenceEqual(group),"stored_duplicate_order");
Check(config.FindParsedDeclarations(new(1,0,int.MaxValue)).Count==0&&config.FindParsedDeclarations(new(0,0,1)).Count==0,"no_cross_family_fallback");
Reject(()=>config.ForDeclaration(config.Rows[0].Declaration with{}),"native_item_usable_initial_write_declaration_not_owned_in_genre1_domain");
var foreign=SourceNativeItemTemplateKeyConfiguration.Load(canonical);
Reject(()=>config.ForDeclaration(foreign.Tables.Single(t=>t.Source.SourcePath==SourceNativeItemUsableInitialWriteConfiguration.SourcePath).Rows[0]),"native_item_usable_initial_write_declaration_not_owned_in_genre1_domain");
foreach(string? text in new string?[]{null,"+1","01","-0"," 1","1 ","1x","0x10","2147483648","-2147483649","１","\t1","1\0"})
foreach(int col in new[]{16,17,18,28})
{
    var f=SourceNativeItemUsableInitialWriteConfiguration.ReadField(col,text);
    Check(f.RawText==text&&f.StrictParsedInt32 is null&&f.GetterInt32 is null&&f.TemplateInt32 is null&&f.ConstructorInt32 is null&&f.InitialWrites.All(w=>w.StoredBits is null),"unsupported_numeric_no_default_or_write");
    if(col==18)Check(SourceNativeItemUsableInitialWriteConfiguration.ReadConditionalWrites(f).All(w=>w.PredicateReached is null&&w.BranchTaken is null&&w.WrittenBits is null),"unsupported_conditional_unknown");
}
// Explicit 32-bit arithmetic/low16 fixtures under checked compilation; not original execution.
foreach(int v in new[]{int.MinValue,-65537,-32769,-1,0,1,32767,32768,65535,65536,119304647,119304648,int.MaxValue})
foreach(int col in new[]{16,17,18,28})
{
    var f=SourceNativeItemUsableInitialWriteConfiguration.ReadField(col,v.ToString(CultureInfo.InvariantCulture));
    int template=col==16?unchecked(v*18):col==17?unchecked(v-1):v;
    int ctor=col==17?unchecked(template+1):template;
    uint bits=col==16?unchecked((uint)ctor):unchecked((ushort)ctor);
    Check(f.StrictParsedInt32==v&&f.TemplateInt32==template&&f.ConstructorInt32==ctor&&f.InitialWrites.All(w=>w.StoredBits==bits),"wrap32_and_low16_fixture");
    if(col==18)
    {
        var c=SourceNativeItemUsableInitialWriteConfiguration.ReadConditionalWrites(f);
        Check(c[0].PredicateReached==true&&c[1].PredicateReached==(bits!=0)&&c[0].BranchTaken==(bits!=0)&&c[1].BranchTaken==(bits>0&&bits<32768),"signed16_branch_not_raw_int32_or_unsigned_positive");
    }
}
foreach(var example in new[]{(Input:int.MinValue,Template:0,Bits:0u),(Input:int.MaxValue,Template:-18,Bits:4294967278u),(Input:119304647,Template:2147483646,Bits:2147483646u),(Input:119304648,Template:-2147483632,Bits:2147483664u)})
{
    var field=SourceNativeItemUsableInitialWriteConfiguration.ReadField(16,example.Input.ToString(CultureInfo.InvariantCulture));
    Check(field.TemplateInt32==example.Template&&field.InitialWrites.All(w=>w.StoredBits==example.Bits),"explicit_native_wrap32_boundaries");
}
Reject(()=>SourceNativeItemUsableInitialWriteConfiguration.ReadField(15,"0"),"native_item_usable_initial_write_physical_column");
var stable=StableOutputSnapshot.Read(canonical);
var baseline=JsonSerializer.Deserialize<StableOutputSnapshot.Snapshot>(File.ReadAllBytes(args[1]))!;
Check(stable==baseline&&stable.ConsumableSelections==5&&stable.StaticProfiles==2&&stable.NewNoStateProfiles==3,"old_evidence_and_actual_five_consumer_parity");
var selections=new List<object>();
foreach(var entry in ConfiguredConsumableCatalog.Registry.Entries)
{
    var view=config.Rows.Single(r=>r.Declaration.PhysicalLine==entry.PhysicalLine);
    Check(view.Declaration.RawRowSha256==entry.RawRowSha256&&view.Fields[0].GetterInt32==0&&view.Fields[0].InitialWrites.All(w=>w.StoredBits==0)&&view.Fields[2].InitialWrites[0].StoredBits==65535&&view.ConditionalWrites[0].BranchTaken==true&&view.ConditionalWrites[1].BranchTaken==false,"existing_selected_native_metadata_not_new_behavior");
    Check(view.Fields[1].InitialWrites[0].StoredBits==(entry.Profile==ConfiguredConsumableCatalog.Profile?1u:0u),"blank_new_profile_not_rewritten_to_one");
    selections.Add(new{entry.Genre,entry.Detail,entry.Particular,entry.Profile,entry.PhysicalLine,entry.RawRowSha256});
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,initialWriteRows=477,excludedGenre2Rows=3,projectionSha256=projection,blankCells=blanks,nonzeroConditionalStores=nonzero,signedPositiveConditionalStores=positive,stable,selections,sourceConfigurationOnly=true,originalExecuted=false,rngExecuted=false,hostEntryExecuted=false,gameplayExecuted=false,runtimeAdmissionChanged=false,effectSymbolsResolvedOrEnabled=0,laterFinalState="Unknown"},new JsonSerializerOptions{WriteIndented=true}));
