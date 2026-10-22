using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

if(args.Length!=3)throw new ArgumentException("navigation-path complete-GS-template-path evidence-json");
int checks=0;var observations=new List<object>();
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
void Reject<T>(Action action,string why) where T:Exception
{try{action();}catch(T error){Check(true,why+" ["+error.Message+"]");return;}throw new Exception("Expected "+typeof(T).Name+": "+why);}
object Field(object owner,string name)=>owner.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(owner)!;
object? Invoke(object owner,string name,params object?[] values)
{
    try{return owner.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.Invoke(owner,values);}
    catch(TargetInvocationException error) when(error.InnerException is not null){ExceptionDispatchInfo.Capture(error.InnerException).Throw();throw;}
}
string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
uint NativeHash(byte[] name)
{
    unchecked{uint hash=0;int index=0;foreach(byte raw in name){byte b=raw is >=65 and <=90?(byte)(raw+32):raw;uint sum=hash+(uint)((sbyte)b*++index);if(sum>=0x8000000bu)sum-=0x8000000bu;hash=0u-sum*17u;}return hash^0x12345678u;}
}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
using var doc=JsonDocument.Parse(Assembly.GetExecutingAssembly().GetManifestResourceStream("SourceRows.json")!);
Check(Sha(File.ReadAllBytes(args[1]))==doc.RootElement.GetProperty("fullSourceSha256").GetString(),"complete GS original template file pinned, not partial fixture HP");
var seeds=new List<SourceStationaryNativeSeed>();
foreach(var row in doc.RootElement.GetProperty("rows").EnumerateArray())
{
    var bytes=Convert.FromBase64String(row.GetProperty("rawRowBase64").GetString()!);
    Check(Sha(bytes)==row.GetProperty("rawRowSha256").GetString(),"original complete row SHA "+row.GetProperty("name").GetString());
    string[] columns=Encoding.GetEncoding(936).GetString(bytes).TrimEnd('\r','\n').Split('\t');
    Check(columns.Length==54,"original 54 columns "+columns[0]);
    uint hash=NativeHash(Encoding.GetEncoding(936).GetBytes(columns[0]));
    Check(hash==row.GetProperty("lookupHash").GetUInt32(),"original GBK signed-byte hash "+columns[0]);
    int hp=int.Parse(columns[4]),level=int.Parse(columns[39]),kind=int.Parse(columns[1]),gate=columns[45].Length==0?1:int.Parse(columns[45]);
    Check(hp==row.GetProperty("initialHp").GetInt32()&&level==row.GetProperty("initialLevel").GetInt32()&&kind==0&&gate==1,"original HP/col40 WORD/col46-default1 "+columns[0]);
    seeds.Add(new(hash,level,hp,kind,gate));
}
Check(seeds.Select(x=>x.InitialHp).SequenceEqual(new[]{50,104,2415,144,385})&&seeds.Select(x=>(int)x.NativeTemplateInitialLevel).SequenceEqual(new[]{2,5,10,9,14}),"five canonical source HP and levels, same generic seed API");
// The new unpublished writer changes only the proven scalar fields and explicit
// NEW stationary closure. It does not convert other unknown source bytes to zero.
using(var fresh=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State!)
{
    fresh.Recovered_StoreIdentityAt4d4878(750000);fresh.Recovered_SetupIndexAt5ae3ee(1);
    var before=fresh.CopyCurrentRange(0,Recovered_NpcFreshConstruction.RepresentedExtent);
    Invoke(fresh,"NewInitializeUnpublishedSourceStationary",seeds[2],15,31,31744,31744,(sbyte)63,100,0);
    var after=fresh.CopyCurrentRange(0,Recovered_NpcFreshConstruction.RepresentedExtent);
    var ranges=new[]{(0x148,8),(0x158,1),(0x18c4,4),(0x18cc,4),(0x133c,4),(0x74,4),(0x7c,4),(0x80,4),(0x84,4),(0x8c,4),(0x90,4),(0x94,1),
        (0x12f0,24),(0x1308,24),(0x1320,24),(0x1380,4),(0xd6,2),(0x1808,4),(0x1c4,4),(0x1c8,4),(0x14d0,4),(0xc50,8),(0x1220,4)};
    Check(Enumerable.Range(0,before.Length).Where(o=>!ranges.Any(r=>o>=r.Item1&&o<r.Item1+r.Item2)).All(o=>before[o].Equals(after[o])),"writer preserves every byte/knownness/reference outside explicit proven/NEW ranges");
    Check(new[]{0xd4,0xd5,0xd8,0xd9}.All(o=>before[o].Equals(after[o])),"WORD+d6 does not widen or overwrite neighboring fields");
    Reject<InvalidOperationException>(()=>Invoke(fresh,"NewInitializeUnpublishedSourceStationary",seeds[0],0,0,0,0,(sbyte)0,100,0),"second initialization refuses already-initialized root");
    Check(after.SequenceEqual(fresh.CopyCurrentRange(0,Recovered_NpcFreshConstruction.RepresentedExtent)),"failed second initialization has no partial write");
}
Check(typeof(SourceStationaryNativeSeed).IsSealed&&typeof(SourceStationaryNativeSeed).GetProperties().All(x=>x.SetMethod is null),"sealed immutable scalar seed, no record-with forgery");
Check(!typeof(SourceStationaryNativeSeed).Assembly.GetReferencedAssemblies().Any(x=>x.Name=="Jianxia2.Shared"),"native seed assembly has no Shared/app-layer dependency");
var nativeNavigation=MetricNavigation.Load(Path.GetFullPath(args[0]));
var budget=NewMobilePopulationBudget.CreateExplicit(260,0,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes);
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(budget);
using var registry=pool.CreateRegistry(nativeNavigation);
using var other=pool.CreateRegistry(nativeNavigation);
var poolState=Field(pool,"state");var avatar=Field(poolState,"AvatarNpcs");var members=(Array)Field(avatar,"members");var poolGate=Field(poolState,"Gate");
int Count()=>members.Cast<object?>().Count(x=>x is not null);
uint uid=800000;
NewSourceStationaryNpcRuntime Create(SourceStationaryNativeSeed? seed=null,int x=520,int y=1039,sbyte direction=0,uint? id=null)
    =>NewSourceStationaryNpcRuntime.Create(id??uid++,seed??seeds[0],new object(),x,y,direction,registry);
void ExactRoot(SourceStationaryRootInspection i,SourceStationaryNativeSeed seed,string label)
{
    var root=(Recovered_NpcFreshConstruction)i.RootLifetime;
    Check(i.SourceTemplateLookupHash==seed.SourceTemplateLookupHash&&root.ReadKnownDword(0x1380)==seed.SourceTemplateLookupHash,label+" key+1380 exact uint32");
    Check(i.HpRecoveryGate==seed.HpRecoveryGate&&root.ReadKnownDword(0x14d0)==unchecked((uint)seed.HpRecoveryGate)&&i.SourceTemplateLookupHash!=root.ReadKnownDword(0x14d0),label+" regen+14d0 independent from key/prototype");
    Check(i.NativeTemplateInitialLevel==seed.NativeTemplateInitialLevel&&i.BaseHp==seed.InitialHp&&i.Hp==seed.InitialHp&&i.MaxHp==seed.InitialHp,label+" actual WORD level, base HP and attrs1/2");
    Check(i.PoolResolvesSame&&i.SameFifo&&i.AttributeOwnerIsSelf&&ReferenceEquals(root.CurrentOwnerAt118,root)&&ReferenceEquals(registry.InspectActualNpcPoolRoot(i.PoolIndex),root),label+" actual pool/self/FIFO/held owner");
    Check(root.ReadKnownDword(0x108)==i.PoolIndex&&root.ReadKnownDword(0x14d8)==i.PoolIndex&&root.ReadKnownDword(0x0c)==i.PoolIndex,label+" full int32 mirrored pool indexes");
    Check(i.PrivateShimWorld.RegionCount==1&&i.PrivateShimWorld.Map==NewSourceStationaryNpcRuntime.PrivateShimWorldSlot&&i.PrivateShimWorld.Region==0&&i.PrivateShimWorld.CopyStaticCells().All(x=>x is null)&&i.PrivateShimWorld.CopyTriggerCells().All(x=>x is null),label+" one PRIVATE shim, unknown terrain not original255-region map");
    Check(i.PrivateShimWorld.CopyOverlay(0x1170).Count(x=>x==1)==1&&i.PrivateShimWorld.CopyOverlay(0x1170).All(x=>x is 0 or 1)&&i.PrivateShimWorld.CopyOverlay(0x1370).All(x=>x==0)&&i.PrivateShimWorld.CopyOverlay(0x1570).All(x=>x==0),label+" actual isolated owned occupancy");
    Check(root.ReadKnownDword(0x1220)==2&&root.ReadKnownDword(0x18c0)==0&&root.ReadKnownDword(0x138)==0&&root.ReadKnownDword(0x1448)==0,label+" fixed no-drop/no-respawn fresh closure");
}
for(int index=0;index<seeds.Count;index++)
{
    var seed=seeds[index];var npc=Create(seed);var before=npc.Inspect();ExactRoot(before,seed,"template"+index);
    var authority=Field(npc,"authority");
    Check(!(bool)Field(authority,"ordinaryDeathEnabled")&&new[]{0xfa0,0xfa8}.All(offset=>((Recovered_NpcFreshConstruction)before.RootLifetime).CopyCurrentRange(offset,8).All(b=>b.IsKnown&&b.Value==0)),"source root has no death or original AI binding "+index);
    for(int frame=1;frame<=360;frame++)
    {
        var result=npc.Continue(AcceptedCoreFrame.From(new(true,frame),0));
        if(!result.FullHeartbeatCompleted)throw new Exception("heartbeat template="+index+" frame="+frame+" boundary="+result.BoundaryPc.ToString("x")+" reason="+result.Reason);
    }
    var after=npc.Inspect();
    Check(after.Completed==360&&after.Hp==seed.InitialHp&&after.MaxHp==seed.InitialHp,"actual finite idle/maintenance incl9/18/180/360 stays inert "+index);
    Check(npc.ReadSamplingState().Sample.NativeX==before.NativeX&&npc.ReadSamplingState().Sample.NativeY==before.NativeY,"read sampling from actual native root without metric inverse "+index);
    Reject<InvalidOperationException>(()=>npc.Continue(AcceptedCoreFrame.From(new(true,360),0)),"replayed frame rejected "+index);
    observations.Add(new{index,seed.SourceTemplateLookupHash,seed.NativeTemplateInitialLevel,seed.InitialHp,seed.HpRecoveryGate,before.RuntimeUid,before.PoolIndex,after.Completed,before.NativeX,before.NativeY,rootAccounting=((Recovered_NpcFreshConstruction)before.RootLifetime).ReadManagedAccounting()});
    npc.Dispose();npc.Dispose();
    Check(Count()==0&&((Recovered_NpcFreshConstruction)before.RootLifetime).ReadManagedAccounting().LiveLogicalBytes==0,"dispose releases actual pool and child accounting "+index);
    var retired=((FiniteWalkAuthority)authority).Snapshot();Check(retired.World.CopyOverlay(0x1170).All(x=>x==0),"dispose clears actual private occupancy "+index);
    Reject<ObjectDisposedException>(()=>npc.Inspect(),"retired source lifetime cannot be sampled "+index);
}
foreach(var pair in new[]{(0,0),(31,31),(32,32),(511,1023),(512,1024),(int.MaxValue,int.MaxValue),(int.MaxValue,0),(0,int.MaxValue)})
{
    using var npc=Create(x:pair.Item1,y:pair.Item2);var i=npc.Inspect();var l=i.PrivateShimLocation;
    Check((long)i.PrivateShimWorld.OriginX+l.CellX*32+(l.OffsetX>>10)==pair.Item1&&(long)i.PrivateShimWorld.OriginY+l.CellY*32+(l.OffsetY>>10)==pair.Item2,"lossless authoritative int32 point "+pair);
    Check(l.CellX is >=0 and <16&&l.CellY is >=0 and <32&&l.OffsetX is >=0 and <32768&&l.OffsetY is >=0 and <32768,"cell/Q10 finite domain "+pair);
    Check(npc.Continue(AcceptedCoreFrame.From(new(true,180),0)).FullHeartbeatCompleted,"stationary boundary native point supports180 closure "+pair);
}
foreach(int gate in new[]{0,1,-1,int.MinValue,int.MaxValue})
{
    using var npc=Create(new(uint.MaxValue,ushort.MaxValue,1_000_000,0,gate));var i=npc.Inspect();
    Check(i.SourceTemplateLookupHash==uint.MaxValue&&i.NativeTemplateInitialLevel==ushort.MaxValue&&i.HpRecoveryGate==gate,"key/level/regen exact scalar extremum "+gate);
    Check(npc.Continue(AcceptedCoreFrame.From(new(true,180),0)).FullHeartbeatCompleted&&npc.Inspect().Hp==1_000_000,"all int32 gate values inert with actual zero recovery attributes "+gate);
}
foreach(int level in new[]{-1,0,65536,int.MaxValue})Reject<ArgumentOutOfRangeException>(()=>new SourceStationaryNativeSeed(1,level,1,0,1),"invalid level rejected before WORD narrowing "+level);
foreach(int hp in new[]{int.MinValue,-1,0,1_000_001,int.MaxValue})Reject<ArgumentOutOfRangeException>(()=>new SourceStationaryNativeSeed(1,1,hp,0,1),"invalid HP rejected without clamp "+hp);
Reject<ArgumentOutOfRangeException>(()=>new SourceStationaryNativeSeed(0,1,1,0,1),"zero template hash rejected");
foreach(int kind in new[]{-1,1,3,int.MaxValue})Reject<NotSupportedException>(()=>new SourceStationaryNativeSeed(1,1,1,kind,1),"unsupported kind never rewritten to0 "+kind);
foreach(int value in new[]{-1,int.MinValue}){Reject<ArgumentOutOfRangeException>(()=>Create(x:value),"negative nativeX rejected "+value);Reject<ArgumentOutOfRangeException>(()=>Create(y:value),"negative nativeY rejected "+value);}
foreach(sbyte direction in new sbyte[]{-128,-1,64,127})Reject<ArgumentOutOfRangeException>(()=>Create(direction:direction),"invalid native facing rejected "+direction);
Reject<ArgumentOutOfRangeException>(()=>Create(id:0),"runtime uid0 rejected");
Reject<ArgumentNullException>(()=>NewSourceStationaryNpcRuntime.Create(1,null!,new object(),0,0,0,registry),"null seed rejected");
Reject<ArgumentNullException>(()=>NewSourceStationaryNpcRuntime.Create(1,seeds[0],null!,0,0,0,registry),"null shim owner rejected");
Reject<ArgumentNullException>(()=>NewSourceStationaryNpcRuntime.Create(1,seeds[0],new object(),0,0,0,null!),"null actual registry rejected");
using(var unbudgeted=new NewMobileRuntimeRegistry(nativeNavigation))Reject<InvalidOperationException>(()=>NewSourceStationaryNpcRuntime.Create(1,seeds[0],new object(),0,0,0,unbudgeted),"unbudgeted registry cannot fallback to fixture private slot");
Check(Count()==0,"invalid-domain attempts leave actual reservations zero");
Check(typeof(NewSourceStationaryNpcRuntime).GetMethods(BindingFlags.Public|BindingFlags.Instance).All(x=>x.Name is not ("SetHealth" or "QueueWalkDemoOnce" or "FaceIdleTarget" or "ApplyDamage" or "Respawn")),"source API exposes no combat/movement/respawn mutation");
var roots=new List<NewSourceStationaryNpcRuntime>();
try
{
    for(int n=0;n<260;n++)roots.Add(Create(seeds[n%5]));
    Check(Count()==260,"260 actual generic source roots occupy actual budgeted slots");
    var high=roots[255].Inspect();ExactRoot(high,seeds[0],"index256");Check(high.PoolIndex==256,"source index256 not byte-truncated");
    Reject<InvalidOperationException>(()=>Create(),"actual capacity+1 rejected");Check(Count()==260,"exhaustion leaves no reservation leak");
    Reject<InvalidOperationException>(()=>registry.Dispose(),"registry cannot close live source roots");
    Reject<InvalidOperationException>(()=>pool.Dispose(),"pool cannot close live source owners");
    var old=roots[0].Inspect();var staleToken=members.GetValue(old.PoolIndex)!;var oldRoot=(Recovered_NpcFreshConstruction)old.RootLifetime;
    lock(poolGate){Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleToken,other,oldRoot),"foreign registry release rejected");Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleToken,registry,high.RootLifetime),"wrong root release rejected");}
    roots[0].Dispose();roots.RemoveAt(0);Check(Count()==259&&registry.InspectActualNpcPoolRoot(old.PoolIndex) is null,"retired source slot cleared before reuse");
    uint duplicate=roots[0].Inspect().RuntimeUid;
    Reject<InvalidOperationException>(()=>Create(id:duplicate),"real duplicate-UID bind failure after fresh construction and pool acquire");
    Check(Count()==259&&registry.InspectActualNpcPoolRoot(old.PoolIndex) is null,"actual post-allocation failure releases reserved slot");
    var replacement=Create(id:old.RuntimeUid);roots.Add(replacement);var next=replacement.Inspect();
    Check(next.PoolIndex==old.PoolIndex&&!ReferenceEquals(next.RootLifetime,old.RootLifetime)&&next.RuntimeUid==old.RuntimeUid,"same UID/reused slot receives distinct root lifetime");
    lock(poolGate)Reject<InvalidOperationException>(()=>Invoke(avatar,"Release",staleToken,registry,oldRoot),"stale ABA token cannot release replacement");
    Check(ReferenceEquals(registry.InspectActualNpcPoolRoot(next.PoolIndex),next.RootLifetime)&&next.PoolResolvesSame,"ABA denial preserves actual replacement binding");
    observations.Add(new{realSourceRoots=260,highIndex=high.PoolIndex,duplicateUidFailureAfterAllocation=true,abaVerified=true});
}
finally
{
    var live=roots.Select(n=>(Root:(Recovered_NpcFreshConstruction)n.Inspect().RootLifetime,Authority:(FiniteWalkAuthority)Field(n,"authority"))).ToArray();
    foreach(var npc in roots)npc.Dispose();
    Check(live.All(x=>x.Root.ReadManagedAccounting().LiveLogicalBytes==0),"all260 child accounting ledgers clear on dispose");
    Check(live.All(x=>x.Authority.Snapshot().World.CopyOverlay(0x1170).All(v=>v==0)),"all260 actual private shim occupancies clear on dispose");
}
Check(Count()==0&&Enumerable.Range(0,members.Length).All(i=>registry.InspectActualNpcPoolRoot(i) is null),"actual complete pool table empty after lifecycle");
// Old fixture initializer is still its old finite profile, not silently corrected.
using(var legacy=new NewOrdinaryNpcRuntime(990001,1183,new object(),512,1024,0,playerRegistry:registry))
{
    var r=(Recovered_NpcFreshConstruction)legacy.Inspect().RootLifetime;
    Check(r.ReadKnownDword(0x14d0)==1183&&r.CopyCurrentRange(0x1380,4).All(b=>!b.IsKnown)&&r.ReadKnownDword(0x1808)==0,"legacy1183 initializer behavior unchanged");
    Check(legacy.Continue(AcceptedCoreFrame.From(new(true,180),0))!.FullHeartbeatCompleted,"legacy1183 finite maintenance still completes");
}
Check(Count()==0,"legacy comparison also retires cleanly");
File.WriteAllText(args[2],JsonSerializer.Serialize(new{checks,observations,scope="actual managed compact fresh roots and held finite stationary runtime; no original executable, no original map registration, no network/display admission",sourceMapActivated=false},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine("FINALPASS "+checks+" source stationary root checks");
