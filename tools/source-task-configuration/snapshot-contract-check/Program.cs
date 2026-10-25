using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
var words=new Dictionary<int,long>();var empty=GsTaskSnapshotDiagnostics.Inspect(words);
Check(!empty.HasAllCompletionWords&&!empty.HasAllActiveSlotWords&&!empty.HasAllRequiredWords);
Check(empty.CompletionWords.Count==40&&empty.ActiveSlotWords.Count==40);
Check(empty.CompletionWords.All(x=>x.Presence==GsTaskWordPresence.Missing&&x.SignedValue is null));
for(int key=2968;key<=3047;key++)words[key]=0;
var all=GsTaskSnapshotDiagnostics.Inspect(words);Check(all.HasAllRequiredWords);Check(all.CompletionWords.Select(x=>x.Variable).SequenceEqual(Enumerable.Range(3008,40)));Check(all.ActiveSlotWords.Select(x=>x.Variable).SequenceEqual(Enumerable.Range(2968,40)));
for(int key=2968;key<=3047;key++)
{
 words.Remove(key);var missing=GsTaskSnapshotDiagnostics.Inspect(words);Check(!missing.HasAllRequiredWords);Check(missing.HasAllCompletionWords==(key<3008));Check(missing.HasAllActiveSlotWords==(key>=3008));
 foreach(long bad in new[]{long.MinValue,(long)int.MinValue-1,(long)int.MaxValue+1,long.MaxValue})
 {words[key]=bad;var invalid=GsTaskSnapshotDiagnostics.Inspect(words);Check(!invalid.HasAllRequiredWords);Check(invalid.CompletionWords.Concat(invalid.ActiveSlotWords).Single(x=>x.Variable==key).Presence==GsTaskWordPresence.InvalidSigned32);}
 foreach(long good in new[]{(long)int.MinValue,-1,0,int.MaxValue}){words[key]=good;Check(GsTaskSnapshotDiagnostics.Inspect(words).HasAllRequiredWords);}words[key]=0;
}
words.Clear();Check(all.HasAllRequiredWords&&all.CompletionWords.All(x=>x.SignedValue==0));
foreach(int key in Enumerable.Range(3008,40))words[key]=0;Check(GsTaskSnapshotDiagnostics.Inspect(words).HasAllCompletionWords&&!GsTaskSnapshotDiagnostics.Inspect(words).HasAllRequiredWords);
words.Clear();foreach(int key in Enumerable.Range(2968,40).Append(3016))words[key]=0;
var current=GsTaskSnapshotDiagnostics.Inspect(words);Check(!current.HasAllCompletionWords&&current.HasAllActiveSlotWords);Check(current.CompletionWords.Count(x=>x.Presence==GsTaskWordPresence.Missing)==39);
words[1000000]=long.MaxValue;Check(GsTaskSnapshotDiagnostics.Inspect(words).CompletionWords.Count(x=>x.Presence==GsTaskWordPresence.Missing)==39);
Console.WriteLine(JsonSerializer.Serialize(new{checks,currentDeclaredProfile=new{current.HasAllCompletionWords,current.HasAllActiveSlotWords,current.HasAllRequiredWords,current.CompletionWords,current.ActiveSlotWords},gameplayExecuted=false},new JsonSerializerOptions{IncludeFields=true}));
