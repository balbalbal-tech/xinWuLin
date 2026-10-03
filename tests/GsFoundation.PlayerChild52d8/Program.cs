using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Adaptations;
static class Program
{
 static int assertions;
 static void Check(bool x,string what){assertions++;if(!x)throw new Exception(what);}
 static void Throws<T>(Action action)where T:Exception{try{action();throw new Exception("missing "+typeof(T).Name);}catch(T){assertions++;}}
 static FieldInfo Field(Type t,string name)=>t.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)??throw new Exception(name);
 static void Writes(JsonElement e,New_Player52d8SourceWrite[] got)
 {var a=e.EnumerateArray().ToArray();Check(a.Length==got.Length,"write count");for(int i=0;i<a.Length;i++){var r=a[i];Check(got[i]==new New_Player52d8SourceWrite(r.GetProperty("site").GetInt32(),r.GetProperty("domain").GetString()!,r.GetProperty("offset").GetInt32(),r.GetProperty("width").GetInt32(),r.GetProperty("kind").GetString()!,r.GetProperty("value").GetInt64()),"write order mapping");}}
 static void Main()
 {
  using var document=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"construction-contract.json")));var evidence=document.RootElement;var success=evidence.GetProperty("profiles")[0];var nullProfile=evidence.GetProperty("profiles")[1];
  Check(New_Player52d8Profile.Id==evidence.GetProperty("managedProfile").GetString(),"explicit NEW profile");Check(New_Player52d8Profile.NativeObjectSize is null&&New_Player52d8Profile.NativeAllocatorUsableByteCount is null,"native sizes unknown");Check(!New_Player52d8Profile.NativeAllocatorBodyRecovered&&!New_Player52d8Profile.NativeAllocatorHooksRecovered&&!New_Player52d8Profile.NativeExceptionRoutingRecovered&&!New_Player52d8Profile.NativeLayoutEquivalent,"no native equivalence claims");
  Check(New_Player52d8Profile.OriginalMallocNullContinuesConstruction&&New_Player52d8Profile.OriginalHelperBooleanIgnored,"source null path explicit");Check(nullProfile.GetProperty("construction").GetProperty("writes").GetArrayLength()==5&&nullProfile.GetProperty("backingByteFacts").GetArrayLength()==0,"native null still root null store");
  Check(typeof(New_OwnedPlayer52d8).GetConstructors().Length==0&&typeof(New_Player52d8Backing).GetConstructors().Length==0,"private owned construction");
  for(int round=0;round<16;round++)
  {
   var recorder=new New_Player52d8Faults();var root=New_OwnedPlayer52d8.New_TestConstruct(recorder);var second=New_OwnedPlayer52d8.New_ConstructWithManagedBacking();var resource=root.BackingAt08;var h=root.CopyCurrentHeader();
   Check(h.RootPointerKnown&&h.RootPointer is null&&h.RootOrigin==New_Player52d8Origin.RootPointer868274,"root null after helper");Check(h.BackingPointerKnown&&ReferenceEquals(h.Backing,resource)&&h.BackingOrigin==New_Player52d8Origin.BackingPointerF61012WithNewAllocation,"typed backing provenance");Check(h.Capacity==40&&h.CapacityOrigin==New_Player52d8Origin.CapacityF61028&&h.Count==0&&h.CountOrigin==New_Player52d8Origin.HeaderCount4a27ce,"source field origins");
   Check(resource.NewPhysicalByteLength==320&&resource.SourceKnownByteCount==320,"owned exact bytes");Check(!ReferenceEquals(resource,second.BackingAt08),"independent resources");
   for(int i=0;i<40;i++)Check(resource.GetRecord(i)==(i,i),"both index DWORDs");
   foreach(var x in success.GetProperty("backingByteFacts").EnumerateArray())Check(resource.ObserveSourceByte(x[0].GetInt32())==x[1].GetByte(),"ELF-derived backing byte");
   for(int i=0;i<64;i++)
   {
    var x=root.ObserveRelativeByte(i);
    if(i>=24)Check(x.Kind==New_Player52d8ByteKind.Unknown&&x.RawValue is null&&x.Backing is null,"unknown inline tail");
    else if(i>=8&&i<16)Check(x.Kind==New_Player52d8ByteKind.NewManagedBackingIdentity&&x.RawValue is null&&ReferenceEquals(x.Backing,resource),"symbolic pointer not raw address");
    else Check(x.Kind==New_Player52d8ByteKind.Scalar&&x.RawValue==(i==16?40:0)&&x.Backing is null,"known header scalar");
   }
   var copy=resource.CopyBytes();copy[8]=0xff;Check(resource.GetRecord(1)==(1,1),"defensive owned backing copy");var headerCopy=root.CopyObjectObservations();headerCopy[0]=default;Check(root.ObserveRelativeByte(0).Kind==New_Player52d8ByteKind.Scalar,"defensive header copy");
   Writes(success.GetProperty("construction").GetProperty("writes"),root.CopySourceConstructionWrites());var sourceCalls=success.GetProperty("construction").GetProperty("calls").EnumerateArray().ToArray();var got=root.CopySourceConstructionCalls();Check(got.Length==sourceCalls.Length,"local source calls");for(int i=0;i<got.Length;i++)Check(got[i].Site==sourceCalls[i].GetProperty("site").GetInt32()&&got[i].Target==sourceCalls[i].GetProperty("target").GetInt32()&&got[i].ThisOffset==sourceCalls[i].GetProperty("thisOffset").GetInt32(),"call mapping");
   var events=recorder.CopyEvents();var expectedEvents=success.GetProperty("construction").GetProperty("writes").EnumerateArray().Select(x=>x.GetProperty("site").GetInt32()).ToList();expectedEvents.Insert(3,-1);Check(events.SequenceEqual(expectedEvents),"actual construction source order, allocator then late root write");
   Throws<ArgumentOutOfRangeException>(()=>root.ObserveRelativeByte(-1));Throws<ArgumentOutOfRangeException>(()=>resource.GetRecord(-1));Throws<ArgumentOutOfRangeException>(()=>resource.GetRecord(40));Throws<ArgumentOutOfRangeException>(()=>resource.ObserveSourceByte(320));
   var capacity=Field(root.GetType(),"capacity");capacity.SetValue(root,39);var before=resource.CopyBytes();Throws<InvalidOperationException>(root.Dispose);Check(!root.NewIsDisposed&&before.SequenceEqual(resource.CopyBytes())&&root.CopyNewReleaseSummary()==default,"preflight failure atomic");capacity.SetValue(root,40);
   var physical=recorder.PhysicalAlias!;root.Dispose();root.Dispose();var released=root.CopyNewReleaseSummary();
   Check(released==new New_Player52d8ReleaseSummary(true,true,true,true,true,1,2,3,4,5),"distinct clear/drop then source field stores");Check(physical.All(x=>x==0),"actual retired backing cleared");Check(Field(resource.GetType(),"bytes").GetValue(resource) is null,"actual backing reference dropped");
   h=root.CopyCurrentHeader();Check(h.NewDisposed&&h.RootPointerKnown&&h.RootOrigin==New_Player52d8Origin.RootPointer868274&&h.Backing is null&&h.BackingOrigin==New_Player52d8Origin.ReleasePointerF60fa3AfterNewDrop&&h.Capacity==0&&h.CapacityOrigin==New_Player52d8Origin.ReleaseCapacityF60fae&&h.Count==0&&h.CountOrigin==New_Player52d8Origin.ReleaseCountF60fb9,"current released source provenance");
   Writes(success.GetProperty("cleanup").GetProperty("writes"),root.CopySourceCleanupWrites());Throws<ObjectDisposedException>(()=>root.ObserveRelativeByte(0));Throws<ObjectDisposedException>(()=>{_=root.BackingAt08;});Throws<ObjectDisposedException>(()=>resource.CopyBytes());Throws<ObjectDisposedException>(()=>resource.GetRecord(0));Throws<ObjectDisposedException>(()=>resource.ObserveSourceByte(0));Check(second.BackingAt08.GetRecord(39)==(39,39),"other allocation unaffected");second.Dispose();
  }
  for(int round=0;round<4;round++)for(int point=0;point<=86;point++)
  {
   var f=new New_Player52d8Faults{Point=point};New_OwnedPlayer52d8? published=null;Throws<New_Player52d8InjectedFailure>(()=>published=New_OwnedPlayer52d8.New_TestConstruct(f));Check(published is null,"failure publishes no root");var h=f.HeaderAtFailure;
   Check(h.RootPointerKnown==(point==86),"late root null remains unknown until source store");Check(h.RootOrigin==(point==86?New_Player52d8Origin.RootPointer868274:New_Player52d8Origin.Unwritten),"root origin matches execution");
   Check(h.BackingPointerKnown==(point>=1),"initial pointer knownness");Check((h.Backing is not null)==(point>=3),"allocation ownership/store boundary");Check(h.Capacity==(point==0?null:point<4?0:40),"capacity current source stage");Check(h.Count==(point==0?null:0),"count current source stage");
   int dwords=point<5?0:Math.Min(point-4,80);Check(f.KnownBackingBytesAtFailure==dwords*4,"physical allocation does not imply source-known bytes");
   if(point>=2)
   {
    Check(f.SourceBytesAtFailure is not null&&f.PhysicalAlias is not null,"owned failure resource observed");for(int i=0;i<320;i++){byte? expected=i<dwords*4?unchecked((byte)((uint)(i/8)>>((i%4)*8))):null;Check(f.SourceBytesAtFailure![i]==expected,"unknown unwritten backing bytes preserved");}
    Check(f.PhysicalAlias!.All(x=>x==0),"failed resource actually cleared");Check(f.Release==new New_Player52d8ReleaseSummary(true,true,false,false,false,1,2,0,0,0),"NEW failure release not native field cleanup");Check(f.CopyEvents().TakeLast(2).SequenceEqual(new[]{-2,-3}),"failure clear then drop");
   }
   else Check(f.PhysicalAlias is null&&f.Release==default,"no allocation to release");
  }
  var oom=new New_Player52d8Faults{Point=1,SimulateClrAllocationException=true};New_OwnedPlayer52d8? absent=null;Throws<OutOfMemoryException>(()=>absent=New_OwnedPlayer52d8.New_TestConstruct(oom));Check(absent is null&&oom.PhysicalAlias is null&&!oom.HeaderAtFailure.RootPointerKnown,"simulated CLR exception is not source malloc-null success");
  Console.WriteLine($"PASS: {assertions} assertions; owned 40x8B NEW backing, source-order initialization, current provenance, 87 failure boundaries and actual clear/drop lifetime");
 }
}
