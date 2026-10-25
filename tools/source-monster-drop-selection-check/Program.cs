using Jianxia2.BusinessHost;
using System.Text.Json;
int rngCases=0, selectionCases=0;
using(var d=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"vectors.json"))))
foreach(var v in d.RootElement.EnumerateArray()) {
 var actual=SourceMonsterDropSelection.Draw(v.GetProperty("state").GetUInt32(),v.GetProperty("range").GetUInt32());
 if(actual.State!=v.GetProperty("next").GetUInt32()||actual.Draw!=v.GetProperty("draw").GetUInt32())throw new Exception("rng mismatch");
 rngCases++;
}
int[] weights=[500000,80000,5000,5000,5000,5000,0,5000,5000,5000,5000,5000];
void Check(int[] w,uint draw,int expected) {if(SourceMonsterDropSelection.SelectRow(w,draw)!=expected)throw new Exception("selector mismatch");selectionCases++;}
int total=0;
for(int i=0;i<weights.Length;i++) {
 if(weights[i]>0){Check(weights,(uint)total,i);Check(weights,(uint)(total+weights[i]-1),i);}
 total+=weights[i];
}
Check(weights,625000,-1);Check(weights,999999,-1);Check(weights,1000000,-1);
Check(weights,uint.MaxValue,-1);Check(weights,0x80000000u,-1);
Check([],0,-1);Check([0],0,-1);Check([-1,2],0,1);
Check([int.MaxValue,1],0x7fffffffu,-1);
Check([int.MaxValue,1,1],0x80000000u,2);
Check([int.MinValue,-1],0,1);
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",rngCases,selectionCases,scope="pure arithmetic only; no native or gameplay execution",weightsTotal=total,renormalized=false}));
