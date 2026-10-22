using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.CombatTestMap;
if(args.Length!=1)throw new ArgumentException("resource directory required");
var root=args[0];var raw=File.ReadAllBytes(Path.Combine(root,"npcs.original.txt"));var ini=File.ReadAllBytes(Path.Combine(root,"quanzhou-west.ini.raw"));var spawn=File.ReadAllBytes(Path.Combine(root,"quanzhou-west-Npc_S.dat"));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
int checks=0;void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}void Reject(Action action){checks++;try{action();}catch(InvalidDataException){return;}throw new Exception("expected rejection");}
var rawLines=new List<byte[]>();int rawStart=0;for(int x=0;x<raw.Length;x++)if(raw[x]==10){rawLines.Add(raw.AsSpan(rawStart,x-rawStart-1).ToArray());rawStart=x+1;}if(rawStart<raw.Length)rawLines.Add(raw.AsSpan(rawStart).ToArray());
var table=GsNpcTemplateCatalog.Parse(raw);var lines=gbk.GetString(raw).Split("\r\n",StringSplitOptions.None);
Check(table.Rows.Count==4952,"all rows");Check(GsNpcTemplateCatalog.Parse(raw[..^2]).Rows.Count==4952,"optional final CRLF");
Reject(()=>GsNpcTemplateCatalog.Parse(gbk.GetBytes(gbk.GetString(raw)+"\r\n")));
Reject(()=>GsNpcTemplateCatalog.Parse(gbk.GetBytes(gbk.GetString(raw).Replace("\r\n","\n",StringComparison.Ordinal))));
Check(table.Headers.Count==54,"all columns");
Check(table.Rows.GroupBy(r=>r.TemplateKey).Count(g=>g.Count()>1)==27,"legal repeated names retained");
foreach(var row in table.Rows){Check(row.Cells.SequenceEqual(lines[row.PhysicalLine-1].Split('\t')),"all original cells unchanged");Check(row.RawRowSha256==Convert.ToHexString(SHA256.HashData(rawLines[row.PhysicalLine-1])).ToLowerInvariant(),"row bytes hash");}
var loaded=CombatTestMapCatalog.Load(root);Check(loaded.Definitions.Count==5,"real Load uses pinned source and unchanged navigation");
var definitions=CombatTestMapCatalog.Parse(raw,ini,spawn);Check(definitions.Length==5,"actual server five-sort consumption");
foreach(var d in definitions){var row=table.RequireUniqueSpawnTemplate(d.Template);Check(d.FullGsSource is not null&&d.FullGsSource.Cells.SequenceEqual(row.Cells),"complete source on consumed definition");Check(d.SourceLine==row.PhysicalLine,"line provenance");Check(d.MaxHp==int.Parse(row.Cells[4])&&d.SourceAiType==int.Parse(row.Cells[23])&&d.SourceSkillId==int.Parse(row.Cells[25]),"existing semantics unchanged");}
var reversed=string.Join("\r\n",new[]{lines[0]}.Concat(lines.Skip(1).Where(l=>l.Length>0).Reverse()))+"\r\n";
var reordered=CombatTestMapCatalog.Parse(gbk.GetBytes(reversed),ini,spawn);
for(int i=0;i<5;i++){Check(JsonSerializer.Serialize(definitions[i])==JsonSerializer.Serialize(reordered[i] with{SourceLine=definitions[i].SourceLine}),"row order cannot change selected semantics");Check(definitions[i].FullGsSource!.Cells.SequenceEqual(reordered[i].FullGsSource!.Cells),"all source fields preserved after reorder");}
var duplicate=gbk.GetBytes(gbk.GetString(raw)+lines[47]+"\r\n");var dup=GsNpcTemplateCatalog.Parse(duplicate);Check(dup.Rows.Count==4953,"duplicate not dropped");Reject(()=>dup.RequireUniqueSpawnTemplate("无赖"));Reject(()=>CombatTestMapCatalog.Parse(duplicate,ini,spawn));
Reject(()=>table.RequireUniqueSpawnTemplate("unknown"));Reject(()=>table.RequireUniqueSpawnTemplate(""));Reject(()=>table.RequireUniqueSpawnTemplate(null!));
var badHeader=lines.ToArray();badHeader[0]=badHeader[0].Replace("攻击速度","changed-header",StringComparison.Ordinal);Reject(()=>GsNpcTemplateCatalog.Parse(gbk.GetBytes(string.Join("\r\n",badHeader))));
Reject(()=>GsNpcTemplateCatalog.Parse([0x81]));Reject(()=>GsNpcTemplateCatalog.Parse(gbk.GetBytes(lines[0]+"\r\nmissing\r\n")));
var change=lines.ToArray();var fields=change[47].Split('\t');fields[52]="UNIMPLEMENTED_SCRIPT_MUST_NOT_EXECUTE";change[47]=string.Join('\t',fields);var modified=CombatTestMapCatalog.Parse(gbk.GetBytes(string.Join("\r\n",change)),ini,spawn);
Check(modified.Single(d=>d.Template=="无赖").FullGsSource!.Cells[52]==fields[52],"unimplemented script retained inert");Check(JsonSerializer.Serialize(definitions)==JsonSerializer.Serialize(modified),"inert field has no gameplay effect");
try{((IList<string>)table.Rows[0].Cells)[0]="mutated";throw new Exception("mutable cells");}catch(NotSupportedException){checks++;}
Console.WriteLine($"PASS full original GS catalog {checks} checks: 4952 rows x 54 cells, actual five-sort parser, reorder and ambiguity; no ordinary-mode authority change");
