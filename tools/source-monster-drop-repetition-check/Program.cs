using Jianxia2.BusinessHost;
using System.Text.Json;
using var document=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"vectors.json")));
int cases=0,consumed=0;
foreach(var v in document.RootElement.EnumerateArray()) {
 var actual=SourceMonsterDropRepetition.Calculate(v.GetProperty("packed").GetInt32(),v.GetProperty("state").GetUInt32());
 if(actual.State!=v.GetProperty("next").GetUInt32()||actual.Count!=v.GetProperty("count").GetInt32()||actual.DrawConsumed!=v.GetProperty("consumed").GetBoolean())throw new Exception("repetition arithmetic mismatch");
 if(actual.DrawConsumed)consumed++;cases++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",cases,consumed,scope="pure arithmetic only; no actor, drop or native execution"}));
