using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var cells=new HashSet<(int,int)>();
for(int id=1;id<=1240;id++)
{
 var c=GsTaskCompletionBitmap.Map(id)!;Check(c.Variable==3008+(id-1)/31&&c.BitOrdinal==(id-1)%31+1);Check(cells.Add((c.Variable,c.BitOrdinal)));
 Check(GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>()).Completed is null);
 Check(GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>{{c.Variable,0}}).Completed==false);
 Check(GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>{{c.Variable,c.Mask}}).Completed==true);
 Check(GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>{{c.Variable,-1}}).Completed==true);
 Check(GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>{{c.Variable,int.MinValue}}).Completed==false);
}
foreach(int id in new[]{int.MinValue,-1,0,1241,1780,int.MaxValue})Check(GsTaskCompletionBitmap.Map(id) is null&&GsTaskCompletionBitmap.Observe(id,new Dictionary<int,long>()).Kind==GsTaskCompletionObservationKind.OutsideSourceDomain);
foreach(long word in new[]{long.MinValue,(long)int.MinValue-1,(long)int.MaxValue+1,long.MaxValue})Check(GsTaskCompletionBitmap.Observe(249,new Dictionary<int,long>{{3016,word}}).Kind==GsTaskCompletionObservationKind.InvalidWord);
var rows=new List<GsTaskSourceRow>{new("main",2,249,Array.Empty<string>(),"source")};var keys=new List<int>{3016};var projected=GsTaskCompletionBitmap.Project(rows,keys);rows.Clear();keys.Clear();Check(projected.Count==1&&projected[0].CurrentFreshProfileWordInitialized);
try{GsTaskCompletionBitmap.Project(new[]{new GsTaskSourceRow("condition",1,1,Array.Empty<string>(),"x")},keys);throw new Exception("not rejected");}catch(InvalidDataException){checks++;}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var catalog=StarterStoryMobileV2Catalog.Load(args[0]);
var view=catalog.Story.SourceAdmission!.CompletionBitmapBindings;
Check(view.Count==1272);Check(view.Count(x=>x.Cell is not null)==971);Check(view.Count(x=>x.CurrentFreshProfileWordInitialized)==31);
File.WriteAllText(args[1],JsonSerializer.Serialize(view,new JsonSerializerOptions{WriteIndented=true})+"\n");
File.WriteAllText(args[2],JsonSerializer.Serialize(new{catalog.Identity,catalog.SourceIdentity,Definitions=catalog.Story.Definitions.Keys.OrderBy(x=>x).ToArray(),Denied=catalog.Denied.OrderBy(x=>x.Key).Select(x=>new{x.Key,x.Value}).ToArray()})+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{checks,rows=view.Count,mapped=971,unmapped=301,initialized=31,gameplayExecuted=false}));
