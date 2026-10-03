using System.Text.Json;
using Jianxia2.Server.GS.Actors;
int checks=0;
void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
void Throws(Action action){checks++;try{action();}catch(ArgumentOutOfRangeException){return;}throw new Exception("negative guard");}
using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"player-child-2e0-contract.json")));
var e=json.RootElement;var state=Recovered_PlayerChild2e0.Recovered_ConstructAt4f4032();
Check(state.Header.SourceConstructorEntry==0x4f4032,"exact independent source entry");
Check(state.Header.PointerAt00 is null && state.Header.PointerAt08 is null && state.Header.PointerAt10 is null,"actual shared typed header state");
Check(Recovered_PlayerChild2e0.SourcePlayerOffset==e.GetProperty("playerOffset").GetInt32(),"placement");
var native=e.GetProperty("normal").GetProperty("writes").EnumerateArray().ToArray();var writes=state.Recovered_CopySourceWrites();
Check(writes.Length==3 && native.Length==3,"three ordered writes");
for(int i=0;i<3;i++)
{
 Check(writes[i].SourceSite==native[i].GetProperty("site").GetInt32(),"source store site");Check(writes[i].Offset==native[i].GetProperty("offset").GetInt32(),"source offset");Check(writes[i].Width==8 && writes[i].Width==native[i].GetProperty("width").GetInt32(),"QWORD width");Check(writes[i].RawValue==0 && native[i].GetProperty("value").GetInt32()==0,"source null bits");
}
for(int i=0;i<24;i++){Check(state.Recovered_ObserveRelativeByte(i)==0,"every byte proven");Check(state.Recovered_ObservePlayerRelativeByte(0x2e0+i)==0,"placed knownness");}
foreach(int i in new[]{24,25,0x70,int.MaxValue})Check(state.Recovered_ObserveRelativeByte(i) is null,"outside extent unknown");
foreach(int i in new[]{0,8,12,0x178,0x180,0x2df,0x2f8,0x2fc,0x300,0x350,0x35c,int.MaxValue})Check(state.Recovered_ObservePlayerRelativeByte(i) is null,"no neighboring fields or skipped string dependency");
foreach(int i in new[]{-1,int.MinValue}){Throws(()=>state.Recovered_ObserveRelativeByte(i));Throws(()=>state.Recovered_ObservePlayerRelativeByte(i));}
var copy=state.Recovered_CopyByteObservations();Array.Fill<byte?>(copy,0x55);writes[0]=default;
Check(state.Recovered_CopyByteObservations().All(x=>x==0),"owned snapshot mutation isolation");Check(state.Recovered_CopySourceWrites()[0].SourceSite==0x4f9bc8,"source map mutation isolation");
var second=Recovered_PlayerChild2e0.Recovered_ConstructAt4f4032();Check(!ReferenceEquals(state.Header,second.Header),"fresh distinct typed header identity");
Check(Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a().SourceConstructorEntry==0x4f501a,"old factory preserved");
var next=e.GetProperty("nextSourceOrderBoundary");Check(next.GetProperty("symbol").GetString()=="_ZNSsC1Ev" && next.GetProperty("playerOffset").GetInt32()==0x350,"next import remains explicit");
Check(next.GetProperty("symbolAddress").GetInt32()==0 && next.GetProperty("symbolSize").GetInt32()==0,"undefined implementation boundary");Check(!next.GetProperty("implementationProvided").GetBoolean() && next.GetProperty("next35cDoesNotBypassThis").GetBoolean(),"no skipped std::string/no-op completion");
Check(e.GetProperty("normal").GetProperty("reads").GetArrayLength()==0 && e.GetProperty("normal").GetProperty("calls").GetArrayLength()==4,"complete normal closure");
Console.WriteLine($"PASS: {checks} assertions; exact typed header state, 24 known source bytes, unknown surroundings, ownership/guards and explicit next +350 std::string boundary");
