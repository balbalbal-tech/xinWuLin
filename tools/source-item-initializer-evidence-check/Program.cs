using Jianxia2.BusinessHost;
using System.Text.Json;
int checks=0;void Require(bool ok,string why){if(!ok)throw new Exception(why);checks++;}
SourceMonsterReferenceContentResult Ref(SourceMonsterReferencedFile f)=>new("source-row:cell:37",f.RawReference,SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution,f);
var references=SourceMonsterReferencedContent.LoadIndex(Path.GetFullPath(args[0]),"751b45eee5d4a10c1c442fe0d3c3b18f6797ba6ce8b5a00c5a17d1f4ab90936d");
var calls=SourceDropItemInitializerReader.Calls;
Require(calls.Count==30&&calls.Select(c=>c.Order).SequenceEqual(Enumerable.Range(0,30)),"all initializer calls in order");
Require(calls.Count(c=>c.LoaderAddress==0x78a288)==29&&calls.Single(c=>c.LoaderAddress!=0x78a288).SourcePath=="settings/item/surface.txt","separate loader retained");
Require(calls.All(c=>c.SourcePath!="settings/item/other1.txt"),"other1 not listed in this initializer");
var other=calls.Single(c=>c.SourcePath=="settings/item/other.txt");Require(other.CallAddress==0x78a0df&&other.LiteralAddress==0x13eef0f&&other.LoaderAddress==0x78a288,"other native path chain");
int files=0,rows=0,candidates=0,common=0,different=0,unlisted=0;
object? pinned=null;
foreach(var f in references.Files.Values.Where(f=>f.SourceRepositoryPath.StartsWith("settings/droprate/",StringComparison.Ordinal)))
{
 var exact=SourceMonsterDropIniReader.ReadReference(Ref(f)).ReadItemReferences();var evidence=exact.ReadInitializerEvidence();files++;
 Require(ReferenceEquals(evidence.ExactQuery,exact)&&!evidence.RuntimeEnabled&&evidence.Rows.Count==exact.Rows.Count,"query retained");
 for(int i=0;i<exact.Rows.Count;i++)
 {
  var row=evidence.Rows[i];rows++;
  Require(ReferenceEquals(row.ExactReference,exact.Rows[i])&&row.Candidates.Count==exact.Rows[i].Candidates.Count,"row candidates retained");
  for(int j=0;j<row.Candidates.Count;j++)
  {
   var c=row.Candidates[j];candidates++;Require(ReferenceEquals(c.Candidate,exact.Rows[i].Candidates[j])&&!c.RuntimeEnabled,"candidate identity preserved");
   Require(c.Calls.SequenceEqual(calls.Where(x=>x.SourcePath==c.Candidate.SourcePath)),"exact literal path relation");
   switch(c.Participation){case SourceItemInitializerParticipation.ListedCommonTemplateLoader:common++;break;case SourceItemInitializerParticipation.ListedDifferentLoader:different++;break;default:unlisted++;break;}
  }
 }
 if(f.SourceRepositoryPath=="settings/droprate/npcdroprate027.ini")
 {
  var first=evidence.Rows[0];Require(first.ExactReference.Status==SourceDropItemReferenceStatus.AmbiguousDecodedCanonicalMatches&&first.Candidates.Count==2,"raw ambiguity remains");
  Require(first.Candidates.Single(c=>c.Candidate.SourcePath=="settings/item/other.txt").Participation==SourceItemInitializerParticipation.ListedCommonTemplateLoader&&first.Candidates.Single(c=>c.Candidate.SourcePath=="settings/item/other1.txt").Participation==SourceItemInitializerParticipation.NotListedInThisInitializer,"other vs other1 evidence no winner");
  pinned=first.Candidates.Select(c=>new{c.Candidate.SourcePath,c.Candidate.PhysicalLine,c.Candidate.SourceSha256,participation=c.Participation.ToString(),calls=c.Calls}).ToArray();
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,files,rows,candidates,common,different,unlisted,pinnedDrop027=pinned,runtimeEnabled=false,scope="static initializer path annotation; no native/gameplay execution or item admission"}));
