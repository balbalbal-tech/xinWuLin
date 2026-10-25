using Jianxia2.BusinessHost;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
int checks=0;void Require(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
SourceMonsterReferenceContentResult Ref(SourceMonsterReferencedFile f)=>new("source-row:cell:37",f.RawReference,SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution,f);
var references=SourceMonsterReferencedContent.LoadIndex(Path.GetFullPath(args[0]),"751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d");
var source=references.Files.Values.Single(f=>f.SourceRepositoryPath=="settings/droprate/npcdroprate027.ini");
var table=SourceMonsterDropIniReader.ReadReference(Ref(source));var query=table.ReadItemReferences();
Require(query.Rows.Count==12&&!query.RuntimeEnabled&&ReferenceEquals(query.DropTable,table),"source retained");
Require(query.ItemCorpus.OpaqueTables==15&&query.ItemCorpus.UnavailableTables==0&&query.ItemCorpus.NumericDescriptorRows==38339,"canonical coverage");
var first=query.Rows[0];Require(first.Status==SourceDropItemReferenceStatus.AmbiguousDecodedCanonicalMatches&&first.Candidates.Count==2&&first.MultipleSourceTables,"ambiguity retained");
Require(first.Candidates.Select(c=>c.SourcePath).Order().SequenceEqual(new[]{"settings/item/other.txt","settings/item/other1.txt"}),"no duplicate table winner");
Require(query.Rows.Skip(1).All(r=>r.Status==SourceDropItemReferenceStatus.UniqueDecodedCanonicalMatch),"remaining unique");
Require(query.Rows[1].Candidates[0].SourcePath=="settings/item/usable.txt"&&query.Rows[1].Candidates[0].PhysicalLine==19,"exact usable tuple");
Require(query.Rows[6].DropRow.RandRate.Value==0&&query.Rows[6].Candidates[0].SourcePath=="settings/item/stone.txt","zero weight reference retained");
foreach(var row in query.Rows)foreach(var c in row.Candidates){var raw=c.RawConfiguration.GetProperty("sourceKey");Require(c.Key==row.Key&&raw.GetProperty("genre").GetInt32()==c.Key.Genre&&raw.GetProperty("detail").GetInt32()==c.Key.Detail&&raw.GetProperty("particular").GetInt32()==c.Key.Particular&&c.Columns.Count>0&&c.SourceSha256.Length==64&&c.GitBlobSha1.Length==40&&c.RawRowSha256.Length==64,"candidate full identity");}
SourceMonsterDropIniConfiguration Synthetic(string text){byte[] b=Encoding.ASCII.GetBytes(text);string path="settings/droprate/check.ini",reference="\\"+path.Replace('/','\\');var prefix=Encoding.ASCII.GetBytes("blob "+b.Length+"\0");string blob=Convert.ToHexString(SHA1.HashData(prefix.Concat(b).ToArray())).ToLowerInvariant();var bytes=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sourceRevisionSha1=SourceMonsterReferencedContent.EvidenceRevision,files=new[]{new{rawReference=reference,sourceRepositoryPath=path,bytes=b.Length,sha256=Hash(b),gitBlobSha1=blob,contentBase64=Convert.ToBase64String(b)}}});return SourceMonsterDropIniReader.ReadReference(Ref(SourceMonsterReferencedContent.Parse(bytes,Hash(bytes)).Files.Values.Single()));}
var missing=Synthetic("[Main]\nCount=1\n[1]\nGenre=258\nDetail=1\nParticular=11\n").ReadItemReferences();Require(missing.Rows[0].Status==SourceDropItemReferenceStatus.NoDecodedCanonicalMatch&&missing.Rows[0].Key!.Value.Genre==258&&missing.ItemCorpus.OpaqueTables==15,"no genre truncation or alias");
var blocked=Synthetic("[Main]\nCount=1\n[1]\nGenre=2\nGenre=1\nDetail=1\nParticular=11\n").ReadItemReferences();Require(blocked.Rows[0].Status==SourceDropItemReferenceStatus.TableUnsupported&&blocked.Rows[0].Candidates.Count==0&&blocked.DropTable.Entries.Count==5,"ambiguous ini preserved");
int files=0,available=0,unsupported=0,rows=0,unique=0,ambiguous=0,absent=0;var issues=new Dictionary<string,int>();var unmatched=new List<object>();int multipleTables=0,multipleLayouts=0;
foreach(var f in references.Files.Values.Where(f=>f.SourceRepositoryPath.StartsWith("settings/droprate/",StringComparison.Ordinal))) {
 files++;var v=SourceMonsterDropIniReader.ReadReference(Ref(f));if(!v.ArithmeticAvailable){unsupported++;foreach(var issue in v.UnsupportedReasons)issues[issue]=issues.GetValueOrDefault(issue)+1;continue;}
 available++;var result=v.ReadItemReferences();rows+=result.Rows.Count;
 foreach(var row in result.Rows){if(row.MultipleSourceTables)multipleTables++;if(row.MultipleHeaderLayouts)multipleLayouts++;if(row.Status==SourceDropItemReferenceStatus.UniqueDecodedCanonicalMatch)unique++;else if(row.Status==SourceDropItemReferenceStatus.AmbiguousDecodedCanonicalMatches)ambiguous++;else if(row.Status==SourceDropItemReferenceStatus.NoDecodedCanonicalMatch){absent++;unmatched.Add(new{dropSource=f.SourceRepositoryPath,dropSha256=f.Sha256,section=row.DropRow.SectionNumber,key=row.Key});}else throw new Exception("unexpected available join status");}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,pinnedDrop027=new{rows=12,unique=11,ambiguous=1,candidates=query.Rows.Sum(r=>r.Candidates.Count)},general=new{files,available,unsupported,rows,unique,ambiguous,absent,multipleTables,multipleLayouts,issues,unmatched},runtimeEnabled=false,scope="authenticated reference/canonical configuration joins only; no item allocation, native or gameplay execution"}));
