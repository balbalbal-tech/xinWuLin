using System.Text.Json;
using Jianxia2.Server.GS.Actors;

int checks = 0;
void Check(bool yes, string why) { checks++; if (!yes) throw new Exception(why); }
void Throws(Action action) { checks++; try { action(); } catch (ArgumentOutOfRangeException) { return; } throw new Exception("missing negative-offset guard"); }
using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"player-child-c0-contract.json")));
var evidence = json.RootElement;
var normal = evidence.GetProperty("normal");
var state = Recovered_PlayerChildC0.Recovered_ConstructAt63016c();
Check(state.VectorAt08.SourceConstructorEntry == 0x6379d0, "first exact factory provenance");
Check(state.VectorAt30.SourceConstructorEntry == 0x6379ea, "second exact factory provenance");
Check(!ReferenceEquals(state.VectorAt08, state.VectorAt30), "independent headers");
foreach (var v in new[] { state.VectorAt08, state.VectorAt30 })
    Check(v.PointerAt00 is null && v.PointerAt08 is null && v.PointerAt10 is null, "actual typed null header state");
var writes = state.Recovered_CopySourceWrites();
var source = normal.GetProperty("writes").EnumerateArray().ToArray();
Check(writes.Length == 15 && source.Length == 15, "exact store count");
byte?[] oracle = new byte?[0x6c];
for (int i=0; i<writes.Length; i++)
{
    Check(writes[i].SourceSite == source[i].GetProperty("site").GetInt32(), "site order");
    Check(writes[i].Offset == source[i].GetProperty("offset").GetInt32(), "offset");
    Check(writes[i].Width == source[i].GetProperty("width").GetInt32(), "width");
    Check(writes[i].FillValue == 0 && source[i].GetProperty("value").GetInt32() == 0, "proved zero value");
    Array.Fill<byte?>(oracle,0,writes[i].Offset,writes[i].Width);
}
Check(state.Recovered_CopySourceByteObservations().SequenceEqual(oracle), "actual held byte/knownness state");
Check(oracle.Count(x=>x is null)==8 && oracle.Count(x=>x==0)==100, "known and unknown counts");
for (int i=0;i<0x6c;i++)
{
    Check(state.Recovered_ObserveRelativeByte(i)==(i<8 ? null : (byte?)0), "independent full footprint");
    Check(state.Recovered_ObservePlayerRelativeByte(0xc0+i)==oracle[i], "source placement");
}
var steps=state.Recovered_CopySourceSteps();
Check(steps.SequenceEqual(new Recovered_PlayerChildC0Step[] {new(0x630186,0x6379d0,8),new(0x630196,0x6379ea,0x30),new(0x6301a2,0x4f29fc,0)}), "constructor source order");
Check(writes.Count(w=>w.Offset==0x49)==2, "memset then repeated byte store preserved");
Check(writes[6].Offset==0x10 && writes[7].Offset==0x38, "vector end resets remain ordered");
foreach(int x in new[] {0x6c,0x70,0x178,0x180,int.MaxValue}) Check(state.Recovered_ObserveRelativeByte(x) is null,"unknown outside represented window");
foreach(int x in new[] {0,8,12,0xbf,0xc0,0xc7,0x12c,0x178,0x180,0x35c,0x68f8,int.MaxValue}) Check(state.Recovered_ObservePlayerRelativeByte(x) is null,"no default whole-Player fields");
foreach(int x in new[] {-1,int.MinValue}) { Throws(()=>state.Recovered_ObserveRelativeByte(x)); Throws(()=>state.Recovered_ObservePlayerRelativeByte(x)); }
var copied=state.Recovered_CopySourceByteObservations();Array.Fill<byte?>(copied,0x55);writes[0]=new(0,0,1,0x77);steps[0]=new(0,0,0);
Check(state.Recovered_CopySourceByteObservations().SequenceEqual(oracle),"byte/knownness mutation isolation");
Check(state.Recovered_CopySourceWrites()[0].SourceSite==0x638600,"write map mutation isolation");
Check(state.Recovered_CopySourceSteps()[0].TargetEntry==0x6379d0,"step mutation isolation");
var second=Recovered_PlayerChildC0.Recovered_ConstructAt63016c();
Check(!ReferenceEquals(state.VectorAt08,second.VectorAt08) && !ReferenceEquals(state.VectorAt30,second.VectorAt30),"independent owned header identities");
Check(second.Recovered_CopySourceByteObservations().SequenceEqual(oracle),"independent knownness state");
for(int i=0;i<0x200;i++) Check(state.Recovered_ObservePlayerRelativeByte(i).HasValue==(i>=0xc8 && i<0x12c),"placed knownness boundary scan");
Check(normal.GetProperty("reads").GetArrayLength()==4,"all source read preconditions captured");
Check(normal.GetProperty("calls").GetArrayLength()==25,"full normal transitive calls");
Check(evidence.GetProperty("functionRanges").GetArrayLength()==25,"finite transitive closure");
Check(evidence.GetProperty("boundaries").GetProperty("sourceAllocationCalls").GetInt32()==0,"no native allocation claim");
Check(!evidence.GetProperty("boundaries").GetProperty("playerConstructed").GetBoolean(),"no constructed Player claim");
Check(Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a().SourceConstructorEntry==0x4f501a,"existing factory unchanged");
Console.WriteLine($"PASS: {checks} assertions; complete +c0 owned state, 2 typed vector headers, 15 exact stores, 100 known/8 unknown bytes, source ordering, mutation/instance isolation and guards");
