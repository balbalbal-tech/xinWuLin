using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;
using System.Text.Json.Serialization;

if (args.Length != 2) throw new ArgumentException("Expected configuration root and output JSON path");
string root = Path.GetFullPath(args[0]);
var catalog = SourceMonsterConfiguration.Load(new(Path.Combine(root,"source-monster-authoring/manifest.json"),
    "148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",
    Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.json.gz"),
    Path.Combine(root,"source-monster-unlinked/unlinked-components.v1.receipt.json"),
    "7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
int checks=0;
void Check(bool condition,string label) { checks++; if(!condition) throw new Exception(label); }
var duplicate=catalog.Templates.Values.Where(t=>t.RawTemplateName.Length>0).GroupBy(t=>t.RawTemplateName)
    .Where(g=>g.Count()>1).OrderBy(g=>g.Min(t=>t.PhysicalLine)).First().OrderBy(t=>t.PhysicalLine).Take(2).ToArray();
var chosen=new[]{2,13,1272,4948}.Select(n=>catalog.Templates.Values.Single(t=>t.PhysicalLine==n))
    .Concat(duplicate).DistinctBy(t=>t.SourceRowId).ToArray();
var npc=chosen.Select(t=>new {key=t.SourceRowId,t.PhysicalLine,t.RawTemplateName,direct=SourceMonsterCombatSeeds.ReadTemplate(catalog,t.SourceRowId)}).ToArray();
foreach(var c in npc) {
    Check(c.direct.SourceRowId==c.key && c.direct.ImportedRowOwnershipChecked,"exact NPC ownership");
    Check(c.direct.Fields.Count==6 && !c.direct.RuntimeEnabled && !c.direct.CurrentActorValuesAvailable && !c.direct.OriginalTemplateLoadingEstablished,"six source-only seeds");
    Check(c.direct.DefenseAttributeArguments.Count==4 && c.direct.DefenseAttributeArguments.All(a=>!a.EffectiveAttributeValueAvailable && !a.RuntimeEnabled),"conditional args not effective defense");
}
var hp=npc.Single(n=>n.PhysicalLine==4948).direct;
Check(hp.Health.Field.RawValue=="50000000000" && hp.Health.ParsedInteger is null && hp.HealthSeedUsesNonpositiveFallback is null && hp.HealthStoreArgument.BitsIfSourceSeedUnchanged is null && hp.HealthAttributeArguments.All(a=>a.ValueIfSourceSeedUnchanged is null),"unsupported HP never converted to fallback1");
var defense=npc.Single(n=>n.PhysicalLine==1272).direct;
Check(defense.InternalDefense.ParsedInteger==99000 && defense.InternalDefense.StoredTemplateBits==33464 && defense.DefenseAttributeArguments[2].ValueIfSourceSeedUnchanged==-32072,"distinct parsed/stored/signed argument");
Check(npc.Any(n=>n.direct.HealthSeedUsesNonpositiveFallback==true && n.direct.HealthStoreArgument.BitsIfSourceSeedUnchanged==1),"known nonpositive seed conditional fallback only");
bool rejected=false;
try { _=SourceMonsterCombatSeeds.ReadTemplate(catalog,"npcs:"+new string('0',64)+":48:"+new string('0',64)); } catch(InvalidDataException) { rejected=true; }
Check(rejected,"foreign NPC identity refused");
var ambiguous=catalog.Maps.Values.SelectMany(m=>m.Placements).First(p=>p.CandidateTemplateKeys.Count>1);
Check(ambiguous.SelectedTemplateKey is null,"placement ambiguity remains independent");

var evidence=SourceNativeItemBaseScalarInitialWriteConfiguration.Current;
Check(ReferenceEquals(evidence.Declarations,SourceNativeItemTemplateKeyConfiguration.Current),"exact declaration owner reused");
Check(evidence.Rows.Count==30343 && evidence.InitialWriteRows==30216 && evidence.CanonicalInitialWriteRows==30132 && evidence.NativeOnlyInitialWriteRows==84 && evidence.UnsupportedKeyRows==127,"coverage with native-only distinction");
var selected=evidence.Rows.Where(r=>r.Declaration.ParsedInt32Tuple.HasValue && r.Declaration.CanonicalSourceKey is null)
    .GroupBy(r=>r.Declaration.Source.SourcePath).Select(g=>(label:"native-only:"+g.Key,row:g.First())).ToList();
Check(selected.Count==4,"four native-only source families");
selected.Add(("canonical-ambiguity",evidence.FindParsedDeclarations(new(2,0,1154)).Single()));
selected.Add(("column5-blank",evidence.Rows.First(r=>r.Column5?.RawText=="")));
selected.Add(("column6-blank",evidence.Rows.First(r=>r.Column6?.RawText=="")));
selected.Add(("column6-above-int16",evidence.Rows.First(r=>r.Column6?.GetterInt32>32767)));
var item=selected.Select(s=> {
    var key=s.row.Declaration.ParsedInt32Tuple!.Value;
    SourceNativeItemStoredKey? stored=key.Genre<=255 && key.Detail<=255 && key.Particular<=65535 ? new((byte)key.Genre,(byte)key.Detail,(ushort)key.Particular):null;
    var parsed=evidence.FindParsedDeclarations(key);
    Check(parsed.Any(r=>ReferenceEquals(r,s.row)),"selected declaration retained");
    Check(parsed.All(r=>ReferenceEquals(r,evidence.ForDeclaration(r.Declaration)) && !r.RuntimeEnabled && r.LaterFamilyHelperPreservation==SourceNativeItemUnprovenOutcome.Unknown),"owned initial writes, no later-preservation claim");
    return new {s.label,key,exactParsedDeclarationWrites=parsed,exactRepresentableStoredKey=stored,
        exactStoredDeclarationWrites=stored.HasValue ? evidence.FindStoredDeclarations(stored.Value):Array.Empty<SourceNativeItemBaseScalarInitialWriteRow>(),
        canonicalCandidates=SourceItemConfiguration.Current.FindAll(new(key.Genre,key.Detail,key.Particular))};
}).ToArray();
Check(item.Single(c=>c.label=="canonical-ambiguity").canonicalCandidates.Count==2,"canonical ambiguity retained separately from native declarations");
var unsupported=evidence.Rows.First(r=>r.Status==SourceNativeItemBaseScalarInitialWriteStatus.UnsupportedKeyDeclaration);
Check(unsupported.Column5 is null && unsupported.Column6 is null && ReferenceEquals(evidence.ForDeclaration(unsupported.Declaration),unsupported),"unsupported declaration retained with null fields");
rejected=false;try{_=evidence.ForDeclaration(selected[0].row.Declaration with{});}catch(InvalidDataException){rejected=true;}
Check(rejected,"structural copy not accepted as exact owner");
var output=new {status="PASS",checks,npc,item,ambiguousPlacement=new {ambiguous.SourceGsMapId,ambiguous.OriginKey,ambiguous.CandidateTemplateKeys,ambiguous.SelectedTemplateKey},
    duplicateNames=duplicate.Select(t=>new{t.RawTemplateName,t.SourceRowId}).ToArray(),
    originalExecuted=false,hostStarted=false,liveActorObserved=false,finalPriceWeightClaimed=false};
File.WriteAllText(args[1],JsonSerializer.Serialize(output,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,WriteIndented=true,Converters={new JsonStringEnumConverter()}}));
Console.WriteLine(JsonSerializer.Serialize(new {output.status,checks,npcCases=npc.Length,itemCases=item.Length}));
