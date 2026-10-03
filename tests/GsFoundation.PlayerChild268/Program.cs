using System.Text.Json;
using Jianxia2.Server.GS.Actors;
int checks=0;
void Check(bool yes,string why){checks++;if(!yes)throw new Exception(why);}
void Throws(Action action){checks++;try{action();}catch(ArgumentOutOfRangeException){return;}throw new Exception("negative guard");}
using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"player-child-268-contract.json")));
var evidence=json.RootElement;var owner=new OwnerWithForbiddenAccess();
var state=Recovered_PlayerChild268<OwnerWithForbiddenAccess>.Recovered_ConstructAtAdd244(owner);
Check(state.ByteAt00==0 && state.ByteAt01==0,"two actual owned scalar bytes");
Check(state.OwnerAt08.IsKnown && ReferenceEquals(state.OwnerAt08.Value,owner),"same typed parameter identity retained");
var unknown=Recovered_OwnerObservation<OwnerWithForbiddenAccess>.Unknown;
Check(!unknown.IsKnown,"existing unknown owner observation is distinct");
var nullState=Recovered_PlayerChild268<OwnerWithForbiddenAccess>.Recovered_ConstructAtAdd244(null);
Check(nullState.OwnerAt08.IsKnown && nullState.OwnerAt08.Value is null,"callee-known null distinct from unknown");
Check(nullState.ByteAt00==0 && nullState.ByteAt01==0,"null does not skip prefix writes");
var scalarCount=0;var unknownCount=0;var ownerCount=0;
for(int i=0;i<16;i++)
{
 var b=state.Recovered_ObserveRelativeByte(i);var k=i<2?Recovered_PlayerChild268ByteKind.Scalar:i<8?Recovered_PlayerChild268ByteKind.Unknown:Recovered_PlayerChild268ByteKind.OwnerReference;
 Check(b.Kind==k,"full independent byte classification");Check(b.RawSourceByte==(i<2?(byte?)0:null),"no padding/pointer zeros invented");
 Check(state.Recovered_ObservePlayerRelativeByte(0x268+i)==b,"exact callsite placement");
 if(k==Recovered_PlayerChild268ByteKind.Scalar)scalarCount++;else if(k==Recovered_PlayerChild268ByteKind.Unknown)unknownCount++;else ownerCount++;
}
Check(scalarCount==2 && unknownCount==6 && ownerCount==8,"exact bounded footprint");
var writes=state.Recovered_CopySourceWrites();var proof=evidence.GetProperty("normal").GetProperty("writes").EnumerateArray().ToArray();
Check(writes.Length==2 && proof.Length==2,"two source writes");
for(int i=0;i<2;i++)
{
 Check(writes[i].SourceSite==proof[i].GetProperty("site").GetInt32(),"source order/site");Check(writes[i].Offset==proof[i].GetProperty("offset").GetInt32(),"source offset");Check(writes[i].Width==proof[i].GetProperty("width").GetInt32(),"source width");Check(writes[i].CopiesSecondArgument==(i==1),"literal versus argument-identity write");
}
foreach(int i in new[]{16,17,0x18,0x100,int.MaxValue})Check(state.Recovered_ObserveRelativeByte(i)==default,"out of represented extent unknown");
foreach(int i in new[]{0,8,12,0x178,0x180,0x267,0x278,0x27c,0x280,0x284,int.MaxValue})Check(state.Recovered_ObservePlayerRelativeByte(i)==default,"no later Player-root stores included");
foreach(int i in new[]{-1,int.MinValue}){Throws(()=>state.Recovered_ObserveRelativeByte(i));Throws(()=>state.Recovered_ObservePlayerRelativeByte(i));}
var before=state.Recovered_CopyByteObservations();var copy=state.Recovered_CopyByteObservations();Array.Fill(copy,new(Recovered_PlayerChild268ByteKind.Scalar,0x55));writes[0]=default;
Check(state.Recovered_CopyByteObservations().SequenceEqual(before),"snapshot mutation isolation");Check(state.Recovered_CopySourceWrites()[0].SourceSite==0xadd265,"source metadata isolation");
var same=Recovered_PlayerChild268<OwnerWithForbiddenAccess>.Recovered_ConstructAtAdd244(owner);
Check(!ReferenceEquals(state,same) && ReferenceEquals(state.OwnerAt08.Value,same.OwnerAt08.Value),"independent state may retain same association");
var other=new OwnerWithForbiddenAccess();var separate=Recovered_PlayerChild268<OwnerWithForbiddenAccess>.Recovered_ConstructAtAdd244(other);
Check(ReferenceEquals(separate.OwnerAt08.Value,other) && !ReferenceEquals(separate.OwnerAt08.Value,state.OwnerAt08.Value),"different identities never conflated");
Check(evidence.GetProperty("normal").GetProperty("objectReadCount").GetInt32()==0 && evidence.GetProperty("normal").GetProperty("ownerDereferenceCount").GetInt32()==0,"no owner-read prerequisite erased");
Check(!evidence.GetProperty("boundaries").GetProperty("ownerValidated").GetBoolean(),"owner identity is not validation");
Check(!evidence.GetProperty("boundaries").GetProperty("playerConstructed").GetBoolean(),"no ready Player");
Console.WriteLine($"PASS: {checks} assertions; same typed owner identity, known-null versus unknown, two exact scalar bytes, six unknown bytes, no owner calls, source order, snapshots and guards");
sealed class OwnerWithForbiddenAccess
{
 public int UnprovedField => throw new Exception("owner property read");
 public override bool Equals(object? obj) => throw new Exception("owner equality called");
 public override int GetHashCode() => throw new Exception("owner hash called");
 public override string ToString() => throw new Exception("owner formatting called");
}
