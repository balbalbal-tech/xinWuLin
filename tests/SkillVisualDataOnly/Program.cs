using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.SkillVisual.Weituo;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);Console.WriteLine("PASS "+label);checks++;}
bool Refused(Action action){try{action();return false;}catch(InvalidDataException){return true;}}
byte[] Space(byte[] bytes)=>Encoding.UTF8.GetBytes("\n "+Encoding.UTF8.GetString(bytes)+"\n");
byte[] WrongVersion(byte[] bytes){var node=JsonNode.Parse(bytes)!.AsObject();node["Version"]=2;return Encoding.UTF8.GetBytes(node.ToJsonString());}
byte[] ready=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"ready.json"));
Check(WeituoSourceData.Parse(ready).Tracks.Count==123,"ready_original_schema_123_tracks");
Check(!ready.AsSpan().SequenceEqual(Space(ready))&&WeituoSourceData.Parse(Space(ready)).Tracks.Count==123,"ready_valid_changed_whitespace_admitted");
Check(Refused(()=>WeituoSourceData.Parse(WrongVersion(ready))),"ready_schema_version_still_refused");
Check(Refused(()=>WeituoSourceData.Parse(new byte[1_500_001])),"ready_size_bound_still_refused");
byte[] hit=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"hit.json"));
int layers=WeituoHitSourceData.Parse(hit).Layers.Count;
Check(layers==8,"hit_original_schema_eight_layers");
Check(!hit.AsSpan().SequenceEqual(Space(hit))&&WeituoHitSourceData.Parse(Space(hit)).Layers.Count==layers,"hit_valid_changed_whitespace_admitted");
Check(Refused(()=>WeituoHitSourceData.Parse(WrongVersion(hit))),"hit_schema_version_still_refused");
Check(Refused(()=>WeituoHitSourceData.Parse(new byte[1_500_001])),"hit_size_bound_still_refused");
Console.WriteLine("SKILL_VISUAL_DATA_ONLY_PASS "+checks);
