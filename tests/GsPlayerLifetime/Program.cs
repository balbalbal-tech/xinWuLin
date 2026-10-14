using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.CheckerComposition;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

var passed=new List<string>();
void Check(bool value,string name){if(!value)throw new Exception(name);passed.Add(name);}
void Throws(Action action,string name){try{action();}catch(InvalidOperationException){passed.Add(name);return;}throw new Exception(name);}
Fixture F()=>new();
var f=F();Check(f.Read32(Fixture.P+0x8731c)==uint.MaxValue,"constructor actual -1 store");
Throws(f.Life.ApplyConstructorStore4d964d,"constructor event cannot repeat");
f.Set(0x8731c,2);f.Checker.FullReset(Fixture.P);Check(f.Read32(Fixture.P+0x8731c)==2,"actual checker owner reset preserves counter");f.SetSlot8();
Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&f.Read32(Fixture.P+0x8731c)==1&&f.Slot==9,"counter2 decrements then actual checker slot8 advances");
f=F();f.Set(0x8731c,1);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CounterRetiredLink&&f.Read32(Fixture.P+0x2fc)==uint.MaxValue&&f.Calls==0&&f.Slot==8,"counter1 retires link without checker progress");
f=F();Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&f.Slot==9,"constructor negative counter unchanged, actual checker runs");
f=F();f.Set(0x2fc,unchecked((uint)-2));Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&f.Last==CheckerTickOutcome.NegativeLink&&f.Slot==8,"link -2 reaches tail but checker rejects without progress");
f=F();f.Set(0x2fc,uint.MaxValue);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Calls==0&&f.Segments.Last()==New_PlayerSegment.OfflineExit4dc710To4dcea0,"link exactly -1 takes mandatory offline exit");
f=F();f.Npc=0;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Segments.Count==1,"null NPC exits before subsequent work");
f=F();f.Npc=null;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Unavailable&&f.Calls==0,"unknown NPC provider stops");
f=F();f.Set(0x8720c,0x10);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Segments.Count==2,"flag0x10 stops at actual gate");
foreach(var stage in new[]{New_PlayerSegment.Prefix4dc0c2To4dc257,New_PlayerSegment.Work4dc288To4dc353,New_PlayerSegment.Work4dc368To4dc640,New_PlayerSegment.Call51ec10At4dc79b})
{
 f=F();f.Unavailable=stage;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Unavailable&&f.Calls==0&&f.Slot==8,"missing mandatory boundary stops: "+stage);
}
f=F();f.Set(0x8720c,0x40000);f.Frame=10;f.Set(0x87208,10);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&!f.Segments.Contains(New_PlayerSegment.Call51ec10At4dc79b),"special frame equality reaches tail without ordinary callback");
f=F();f.Set(0x8720c,0x40000);f.Frame=11;f.Set(0x87208,10);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Calls==0&&f.Segments.Last()==New_PlayerSegment.SpecialExit4dc69fTo4dcea0,"strict greater special callback branch exits");
f=F();f.Set(0x8720c,0xc0000);f.Frame=11;f.Set(0x87208,10);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned,"already0x80000 reaches tail");
f=F();f.Set(0x8720c,0x40000);f.Frame=uint.MaxValue;f.Set(0x87208,0);Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned,"global frame comparison is signed");
f=F();f.Set(0x8720c,0x40000);f.Frame=11;f.Set(0x87208,10);f.Unavailable=New_PlayerSegment.SpecialExit4dc69fTo4dcea0;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Unavailable&&f.Calls==0,"missing special callback does not pass");
f=F();f.OnSegment=(s)=>{if(s==New_PlayerSegment.Call51ec10At4dc79b)f.Set(0x8731c,1);};Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CounterRetiredLink,"tail freshly observes callback counter change");
f=F();f.OnSegment=(s)=>{if(s==New_PlayerSegment.Call51ec10At4dc79b)f.Set(0x2fc,uint.MaxValue);};Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&f.Last==CheckerTickOutcome.NegativeLink&&f.Slot==8,"checker freshly observes callback link change");
f=F();f.OnSegment=(s)=>{if(s==New_PlayerSegment.Call51ec10At4dc79b)f.Set(0x178,uint.MaxValue);};Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.CheckerReturned&&f.Last==CheckerTickOutcome.MissingNpc&&f.Slot==8,"checker freshly resolves NPC after earlier resolution");
f=F();f.OnSegment=(s)=>{if(s==New_PlayerSegment.Work4dc288To4dc353)f.Set(0x8720c,0x10);};Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Calls==0,"gate freshly observes opaque prefix writes");
f=F();f.Rate=18;Check(f.Life.TryOfflineLiveAssignment()==New_PlayerBoundaryResult.ReachedEnd&&f.Read32(Fixture.P+0x8731c)==540,"explicit OfflineLive reached assignment uses rate18");f.Rate=30;f.Life.TryOfflineLiveAssignment();Check(f.Read32(Fixture.P+0x8731c)==900,"mutable rate reread");f.Rate=uint.MaxValue;f.Life.TryOfflineLiveAssignment();Check(f.Read32(Fixture.P+0x8731c)==unchecked(30u*uint.MaxValue),"OfflineLive low32 multiply wraps");
f=F();f.Unavailable=New_PlayerSegment.OfflineLivePreludeTo4dd146;Check(f.Life.TryOfflineLiveAssignment()==New_PlayerBoundaryResult.Unavailable&&f.Read32(Fixture.P+0x8731c)==uint.MaxValue,"missing OfflineLive gates never assign");
f=F();f.Set(0x8731c,2);f.Life.ApplyCleanupStore4db6e4();Check(f.Read32(Fixture.P+0x8731c)==uint.MaxValue,"cleanup reached store -1");Throws(()=>f.Life.Visit(123456789L),"cleaned lifetime cannot visit");
f=F();f.OnSegment=s=>{if(s==New_PlayerSegment.Call51ec10At4dc79b)throw new InvalidOperationException("fixture callback failed");};Throws(()=>f.Life.Visit(123456789L),"callback fault propagates");Check(f.Calls==0&&f.Slot==8,"callback fault no checker bypass");
f=F();f.OnSegment=s=>{if(s==New_PlayerSegment.Call51ec10At4dc79b)f.Life.Visit(123456789L);};Throws(()=>f.Life.Visit(123456789L),"reentry refused");
f=F();f.Set(0x2fc,uint.MaxValue);f.Unavailable=New_PlayerSegment.OfflineExit4dc710To4dcea0;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Unavailable&&f.Calls==0,"missing offline callback stops");
f=F();f.ForcedResult=New_PlayerBoundaryResult.Exited;Check(f.Life.Visit(123456789L)==New_PlayerVisitResult.Exited&&f.Segments.Count==1&&f.Calls==0,"explicit prefix exit cannot progress");
f=F();f.ForcedResult=(New_PlayerBoundaryResult)99;Throws(()=>f.Life.Visit(123456789L),"invalid boundary outcome rejected");
f=F();f.Life.Visit(123456789L);Check(f.Segments.SequenceEqual(new[]{New_PlayerSegment.Prefix4dc0c2To4dc257,New_PlayerSegment.Work4dc288To4dc353,New_PlayerSegment.Work4dc368To4dc640,New_PlayerSegment.Call51ec10At4dc79b}),"ordinary source segment ordering");
f=F();f.ForcedResult=New_PlayerBoundaryResult.Exited;Check(f.Life.TryOfflineLiveAssignment()==New_PlayerBoundaryResult.Exited&&f.Read32(Fixture.P+0x8731c)==uint.MaxValue,"OfflineLive declined prelude preserves counter");
f=F();f.Life.Visit(long.MinValue);var firstContext=f.Contexts[0].Context;
Check(f.Contexts.All(x=>ReferenceEquals(x.Context,firstContext)&&x.Context.RegionTimeSeconds==long.MinValue&&x.Context.Player==Fixture.P),"same immutable visit identity and exact signed64 Region sample across segments");
Check(f.Contexts[0].Npc is null&&f.Contexts.Skip(1).All(x=>x.Npc==0x600000),"saved NPC absent before resolution then carried through later segments");
f.SetSlot8();f.Life.Visit(long.MaxValue);var secondContext=f.Contexts[4].Context;Check(!ReferenceEquals(firstContext,secondContext)&&secondContext.RegionTimeSeconds==long.MaxValue&&firstContext.RegionTimeSeconds==long.MinValue,"new context per visit never reuses previous time or identity");
f=F();bool unavailableNpcThrows=false;f.OnContext=(s,c)=>{if(s==New_PlayerSegment.Prefix4dc0c2To4dc257){try{_=c.SavedNpcAt4dc274;}catch(InvalidOperationException){unavailableNpcThrows=true;}}};f.Life.Visit(55);Check(unavailableNpcThrows,"prefix cannot read an invented NPC");
f=F();f.OnSegment=s=>{if(s==New_PlayerSegment.Work4dc288To4dc353){f.Npc=0x700000;f.Set(0x178,uint.MaxValue);}};f.Life.Visit(77);Check(f.Contexts.Skip(1).All(x=>x.Npc==0x600000)&&f.Last==CheckerTickOutcome.MissingNpc,"saved NPC local survives pool change while checker independently re-resolves");
f=F();f.Unavailable=New_PlayerSegment.Prefix4dc0c2To4dc257;f.Life.Visit(-1);Check(f.Contexts.Count==1&&!f.Contexts[0].Context.HasSavedNpcAt4dc274,"unavailable prefix never manufactures resolved NPC");
f=F();f.Life.TryOfflineLiveAssignment();Check(f.Contexts.Count==0,"OfflineLive separate boundary gets no fabricated visit context");
Check(typeof(New_PlayerLifetime).GetMethod("Visit",Type.EmptyTypes) is null,"no parameterless compatibility Visit or implicit clock");
Check(typeof(New_PlayerVisitContext).GetProperty("SavedNpcAt4dc274")!.SetMethod is null&&typeof(New_PlayerVisitContext).GetProperty("RegionTimeSeconds")!.SetMethod is null,"provider context exposes no public setters");
Check(!typeof(New_PlayerLifetime).GetMethod("Visit")!.GetParameters().Single().HasDefaultValue,"timestamp argument has no optional default");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=passed.Count,passed,scope="NEW isolated lifetime/gate composition; real recovered tail and checker; fixture-only opaque boundaries; no Host or HP85 integration"}));

sealed class Fixture:IRecovered_PlayerCheckerRawMemory,IRecovered_CheckerRawMemory,IExternal_PlayerCheckerCall,INew_PlayerBoundaries,IExternal_CheckerRoutingBoundaries
{
 public const ulong P=0x100000;const ulong G=0x200000,Pool=0x400000,Table=0x500000,N=0x600000;
 readonly Dictionary<ulong,byte> bytes=new();public readonly byte[] CheckerBytes=new byte[448];
 public readonly Recovered_CheckerComposition Checker;public readonly New_PlayerLifetime Life;
 public readonly List<(New_PlayerSegment Segment,New_PlayerVisitContext Context,ulong? Npc)> Contexts=new();public readonly List<New_PlayerSegment> Segments=new();public New_PlayerSegment? Unavailable;public Action<New_PlayerSegment>? OnSegment;
 public Action<New_PlayerSegment,New_PlayerVisitContext>? OnContext;public New_PlayerBoundaryResult? ForcedResult;public ulong? Npc=N;public uint Frame,Rate;public int Calls;public CheckerTickOutcome? Last;
 public int Slot=>BinaryPrimitives.ReadInt32LittleEndian(CheckerBytes.AsSpan(0xa0));
 public Fixture()
 {
  Set(0x2fc,7);Set(0x178,0);Set(0x8720c,0);Set(0x87208,0);
  Write64(Recovered_CheckerRoutingSource.GlobalVariableGot,G);Write64(G+0x12a9e8,Pool);Write32(Pool+8,1);Write64(Pool,Table);Write64(Table,N);
  Checker=new(CheckerBytes,1,new New_RelationArena(0,1,Array.Empty<byte>()),this,this,
   new Recovered_RecordStore(Array.Empty<(byte[],int)>(),0,Array.Empty<ulong?>(),new Dictionary<ulong,Recovered_RelationRecord>()),new Recovered_RelationState(),n=>throw new Exception("unexpected pending"));
  Checker.FullReset(P);SetSlot8();Life=new(P,this,this,this);Life.ApplyConstructorStore4d964d();
 }
 public void SetSlot8()=>BinaryPrimitives.WriteInt32LittleEndian(CheckerBytes.AsSpan(0xa0),8);
 public void Set(ulong offset,uint value)=>Write32(P+offset,value);
 public byte Read8(ulong a)=>bytes.TryGetValue(a,out var v)?v:throw new InvalidOperationException("unknown byte "+a.ToString("x"));
 public ushort Read16(ulong a)=>(ushort)(Read8(a)|(Read8(a+1)<<8));
 public uint Read32(ulong a)=>(uint)(Read16(a)|((uint)Read16(a+2)<<16));
 public ulong Read64(ulong a)=>Read32(a)|((ulong)Read32(a+4)<<32);
 public void Write32(ulong a,uint v){for(int i=0;i<4;i++)bytes[a+(ulong)i]=(byte)(v>>(8*i));}
 void Write64(ulong a,ulong v){Write32(a,(uint)v);Write32(a+4,(uint)(v>>32));}
 public void CallChecker52f74e(ulong a){if(a!=P+0x5cf0)throw new Exception("wrong checker address");Calls++;Last=Checker.RunOnce();}
 public New_PlayerBoundaryResult Execute(New_PlayerSegment s,New_PlayerVisitContext context)
 {Contexts.Add((s,context,context.HasSavedNpcAt4dc274?context.SavedNpcAt4dc274:null));OnContext?.Invoke(s,context);return ExecuteCore(s,context.Player);}
 public New_PlayerBoundaryResult ExecuteOfflineLivePrelude(ulong p)=>ExecuteCore(New_PlayerSegment.OfflineLivePreludeTo4dd146,p);
 private New_PlayerBoundaryResult ExecuteCore(New_PlayerSegment s,ulong p)
 {if(p!=P)throw new Exception("wrong Player");Segments.Add(s);if(Unavailable==s)return default;OnSegment?.Invoke(s);return ForcedResult??New_PlayerBoundaryResult.ReachedEnd;}
 public ulong? ResolveNpc4bb42eFromGlobalPool(int index)=>Npc;
 public uint ReadGlobalFrame()=>Frame;
 public uint ReadTargetFrameRate()=>Rate;
 public int DirectSender130b20(ulong id,int link,ReadOnlySpan<byte> p,int n)=>throw new InvalidOperationException("unexpected sender; no packet fixture");
 public void Aoi64844a(ulong id,ulong npc,Span<byte> p,int n,int budget)=>throw new InvalidOperationException("unexpected AOI; no packet fixture");
}
