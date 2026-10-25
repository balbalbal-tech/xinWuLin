using Jianxia2.BusinessHost;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
int checks=0;void Require(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
SourceMonsterReferenceContentResult Ref(SourceMonsterReferencedFile f)=>new("source-row:cell:46",f.RawReference,SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution,f);
var references=SourceMonsterReferencedContent.LoadIndex(Path.GetFullPath(args[0]),"751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d");
int files=0,rows=0;var issues=new Dictionary<string,int>();var counts=new Dictionary<string,int>();var missing=new List<object>();object? pilot=null;
foreach(var f in references.Files.Values.Where(f=>f.SourceRepositoryPath.Contains("/boss_setting/",StringComparison.Ordinal)))
{
 files++;var view=SourceBossSkillReferenceReader.ReadReference(Ref(f));Require(ReferenceEquals(view.Reference.Content,f)&&!view.RuntimeEnabled,"reference retained");
 Require(view.BytePreservingText is not null&&Encoding.Latin1.GetBytes(view.BytePreservingText).SequenceEqual(f.CopyRawBytes()),"raw bytes reversible");
 foreach(var issue in view.UnsupportedReasons)issues[issue]=issues.GetValueOrDefault(issue)+1;
 foreach(var row in view.Declarations)
 {
  rows++;Require(!row.RuntimeEnabled&&row.SkillId.NativeDefault==0&&row.SkillLevel.NativeDefault==0,"defaults and execution");
  counts[row.DeclaredIntegerMatch.Status.ToString()]=counts.GetValueOrDefault(row.DeclaredIntegerMatch.Status.ToString())+1;
  if(row.DeclaredIntegerMatch.Status==SourceMonsterSkillMatchStatus.MissingMasterId)missing.Add(new{f.SourceRepositoryPath,row.SectionNumber,row.SkillId.Value});
  foreach(var c in row.DeclaredIntegerMatch.Candidates)Require(c.SourceSkillId==row.SkillId.Value&&c.Cells.Count==61&&c.RawRowSha256.Length==64,"master identity");
 }
 if(f.SourceRepositoryPath=="settings/npc/boss_setting/武松.ini")
 {
  Require(view.UnsupportedReasons.Count==0&&view.Declarations.Select(x=>x.SkillId.Value).SequenceEqual(new int?[]{711,623,624,622}),"pilot ids");
  Require(view.Declarations.Select(x=>x.SkillLevel.Value).SequenceEqual(new int?[]{1,4,2,4})&&view.Declarations.All(x=>x.StoredIdMatch.Status==SourceMonsterSkillMatchStatus.UniqueMasterId),"pilot levels/joins");
  pilot=view.Declarations.Select(x=>new{x.SectionNumber,id=x.SkillId.Value,level=x.SkillLevel.Value,candidates=x.DeclaredIntegerMatch.Candidates.Select(c=>new{c.SourceSkillId,c.SourceLine,c.RawRowSha256})}).ToArray();
 }
}
SourceBossSkillReferences Synthetic(string text){byte[] b=Encoding.Latin1.GetBytes(text);string path="settings/npc/boss_setting/check.ini",reference="\\"+path.Replace('/','\\');var prefix=Encoding.ASCII.GetBytes("blob "+b.Length+"\0");string blob=Convert.ToHexString(SHA1.HashData(prefix.Concat(b).ToArray())).ToLowerInvariant();var bytes=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sourceRevisionSha1=SourceMonsterReferencedContent.EvidenceRevision,files=new[]{new{rawReference=reference,sourceRepositoryPath=path,bytes=b.Length,sha256=Hash(b),gitBlobSha1=blob,contentBase64=Convert.ToBase64String(b)}}});return SourceBossSkillReferenceReader.ReadReference(Ref(SourceMonsterReferencedContent.Parse(bytes,Hash(bytes)).Files.Values.Single()));}
var duplicate=Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId=701\nSkillId=702\nSkillLevel=1");Require(duplicate.Declarations[0].SkillId.Status==SourceDropIniValueStatus.Ambiguous&&duplicate.Declarations[0].DeclaredIntegerMatch.Candidates.Count==0&&duplicate.Declarations[0].SkillId.Occurrences.Count==2,"duplicate key preserved");
var section=Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId=701\n[Spring1]\nSkillLevel=1");Require(section.UnsupportedReasons.Contains("duplicate_or_colliding_sections_preserved")&&section.Declarations[0].DeclaredIntegerMatch.Candidates.Count==0,"duplicate section no winner");
var defaults=Synthetic("[Main]\nSpringTypeNum=1");Require(defaults.Declarations[0].SkillId.Value==0&&defaults.Declarations[0].SkillId.Status==SourceDropIniValueStatus.NativeDefault,"native defaults");
Require(Synthetic("[Main]\nSpringTypeNum=97").Declarations.Count==0,"count safety fence");
Require(Synthetic("[Main]\nSpringTypeNum=-1").Declarations.Count==0,"signed nonpositive loop");
var narrowed=Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId=66237\nSkillLevel=65537").Declarations[0];Require(narrowed.StoredSkillId==701&&narrowed.StoredSkillLevel==1&&narrowed.DeclaredIntegerMatch.Status==SourceMonsterSkillMatchStatus.MissingMasterId&&narrowed.StoredIdMatch.Status==SourceMonsterSkillMatchStatus.UniqueMasterId,"narrowed separate");
foreach(var value in new[]{"2147483648","-2147483649"})Require(Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId="+value).Declarations[0].DeclaredIntegerMatch.Status==SourceMonsterSkillMatchStatus.UnsupportedId,"bounded numeric domain");
foreach(var value in new[]{"701junk"," 701","701\t\t"})Require(Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId="+value).Declarations[0].SkillId.Value==701,"proven atoi prefixes");
Require(Synthetic("[Main]\nSpringTypeNum=1\n[Spring1]\nSkillId="+new string('0',31)+"701").Declarations[0].SkillId.Value==0,"native31byte prefix");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,files,rows,counts,issues,missing,pilot,runtimeEnabled=false,scope="authenticated declaration joins; no native or gameplay execution"}));
