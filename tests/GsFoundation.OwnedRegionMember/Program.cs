using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Maps;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionArrayLayout;
using Jianxia2.Server.GS.RegionConstruction;
using Jianxia2.Server.GS.RegionMemberLoading;
using Jianxia2.Server.GS.PackFileRelease;
using Jianxia2.Server.GS.OwnedRegionMember;
using R=Jianxia2.Server.GS.RegionConstruction.Recovered_RegionConstructionState;
using L=Jianxia2.Server.GS.RegionMemberLoading.Recovered_RegionMemberLoading;
using P=Jianxia2.Server.GS.RegionMemberLoading.Recovered_RegionMemberPhase;
using S=Jianxia2.Server.GS.OwnedRegionMember.New_OwnedRegionMemberState;
using O=Jianxia2.Server.GS.OwnedRegionMember.New_OwnedRegionMemberOwner;
using Session=Jianxia2.Server.GS.OwnedRegionMember.New_OwnedRegionMemberSession;
using Pool=Jianxia2.Server.GS.PackFileRelease.Recovered_ExclusivePackFilePool;

internal static class Program
{
    static int checks;static readonly List<string> passed=[];static readonly JsonSerializerOptions Json=new(){WriteIndented=true};
    static void Check(bool b,string s){checks++;if(!b)throw new Exception(s);}
    static void Test(string s,Action a){a();passed.Add(s);Console.WriteLine("PASS "+s);}
    static void Reject<T>(Action a)where T:Exception{checks++;try{a();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[]b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Put(byte[]b,int at,uint v)=>BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at),v);
    static Recovered_PathContext C(string prefix="maps/test/")=>new(new("root\0"u8),new([..A(prefix),0,..new byte[200]]));
    static byte[] Trap(uint x=1,uint y=2,uint id=99){byte[] b=new byte[20];Put(b,0,1);b[12]=(byte)x;b[13]=(byte)y;b[14]=1;Put(b,16,id);return b;}
    static byte[] Region(byte[]?barrier=null,byte[]?trap=null,byte[]?npc=null,byte[]?obj=null){byte[][]ss=[barrier??new byte[2048],trap??[],npc??[],obj??[],[],[]];byte[] b=new byte[52+ss.Sum(v=>v.Length)];Put(b,0,6);int p=52;for(int i=0;i<6;i++){Put(b,4+8*i,(uint)(p-52));Put(b,8+8*i,(uint)ss[i].Length);ss[i].CopyTo(b,p);p+=ss[i].Length;}return b;}
    static byte[] Count(uint n){byte[] b=new byte[12];Put(b,0,n);return b;}
    static Recovered_FileRead Read(byte[]b,Recovered_PathContext?c=null,int x=2,int y=3){byte[]p=L.Recovered_FormatFilenameAt6cdf81(c??C(),x,y);string h=Convert.ToHexString(p);return new(b,new(Recovered_FileOriginKind.Package,"explicit-package-observation",h,h,false,0,3,Recovered_KapkArchive.FilenameHash(p)));}
    static R Dirty(){var r=R.Recovered_ConstructAt6cdbfc();r.Recovered_LoadObservedBarrierAt6ce2e8(true,2048,Enumerable.Repeat((byte)0x55,2048).ToArray());r.Recovered_LoadObservedMapTrapAt6ce362(true,20,Trap());return r;}
    static uint Word(R r,int at){Check(r.TryReadUInt32(at,out uint v),"known DWORD");return v;}
    static object? Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o);
    static Recovered_OwnedPackFileLease Lease(Session s)=>(Recovered_OwnedPackFileLease)Field(s,"lease")!;
    static void Dropped(Session s){foreach(string f in new[]{"loader","lease","holder","region"})Check(Field(s,f)is null,"private reference dropped "+f);Check(!s.Snapshot.RetainsLoader&&s.Snapshot.LeaseOwnedBytes==0&&s.Snapshot.ObservationOwnedBytes==0,"zero session ownership only");}
    static Session Begin(O o,R r,byte[]b)=>o.NewBeginPackage(r,C(),-123,2,3,Read(b));
    static void Unrelated(R r,Recovered_RegionByteObservation[]before){for(int i=0;i<before.Length;i++)if(i<0x170||i>=0x1170)Check(r.ReadByteObservation(i)==before[i],"non-grid state preserved");}
    static byte[] Words(uint[]v){byte[]b=new byte[v.Length*4];for(int i=0;i<v.Length;i++)Put(b,i*4,v[i]);return b;}
    public static void Main(string[]args)
    {
        if(args.Length!=2)throw new ArgumentException("Original PAK directory and runtime output required");string output=args[1];Directory.CreateDirectory(output);
        Test("positive prefix requires explicit real release and keeps source result separate",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();var lists=new[]{r.ListAt08,r.ListAt38,r.ListAt68,r.ListAt98,r.ListAtC8,r.ListAtF8};var b=Region(trap:Trap(3,4,123));var s=Begin(o,r,b);var lease=Lease(s);var identity=lease.ManagedObjectIdentity;
            Check(o.ActiveSessions==1&&o.SteadyOwnedInputBytes==2*b.Length&&p.OwnedBufferBytes==b.Length,"two backing layers counted");Reject<InvalidOperationException>(()=>s.NewCompleteManagedRelease(o,p));
            var pending=s.NewRunToSourceBoundary(o);Check(pending.State==S.PendingManagedRelease&&pending.SourcePhase==P.PendingFileReleaseAt6ce270&&pending.OriginalOuterReturn is null,"native outer result pending");Check(pending.WorldField08Operand==-123,"world08 raw explicit operand");Check(pending.RetainsLoader&&p.ActiveLeaseCount==1&&lease.NewCopyOwnedBytes().SequenceEqual(b),"no premature release");
            var result=s.NewCompleteManagedRelease(o,p);Check(result.State==S.ManagedAdaptedCompletion&&result.SourcePhase==P.PendingFileReleaseAt6ce270&&result.OriginalOuterReturn is null,"adapted only completion");Check(result.ManagedReleaseReceipt is{ManagedBufferOwnershipEnded:true,NativeCodeExecuted:false,ClosePasses:1},"concrete release receipt");Check(ReferenceEquals(p.CopySlotIdentities()[0],identity)&&p.ActiveLeaseCount==0&&o.ActiveSessions==0&&o.SteadyOwnedInputBytes==0,"same real identity recycled");Dropped(s);Reject<ObjectDisposedException>(()=>lease.NewCopyOwnedBytes());Check(r.ReadKnownMapTrap(3,4)==123,"held source writes survive release");Unrelated(r,before);Check(ReferenceEquals(lists[0],r.ListAt08)&&ReferenceEquals(lists[5],r.ListAtF8),"list identities preserved");
        });
        Test("two copies are distinct consistent owned snapshots and both references end",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var b=Region();var hash=Sha(b);var s=Begin(o,Dirty(),b);var lease=Lease(s);object loader=Field(s,"loader")!,observation=Field(loader,"observation")!;byte[] ob=(byte[])Field(observation,"data")!,lb=(byte[])Field(lease.ManagedObjectIdentity,"Bytes")!;
            Check(!ReferenceEquals(ob,lb)&&!ReferenceEquals(ob,b)&&!ReferenceEquals(lb,b)&&ob.SequenceEqual(lb),"exactly separate snapshots");b[52]=99;Check(lease.NewCopyOwnedBytes()[52]==0&&ob[52]==0&&s.Snapshot.ContentSha256==hash,"caller edit does not change either owned copy");s.NewRunToSourceBoundary(o);s.NewCompleteManagedRelease(o,p);Check(Field(lease.ManagedObjectIdentity,"Bytes")is null,"actual lease buffer ownership ended");Dropped(s);Check(ob.Length>0,"diagnostic caller-held reference survives: no global/GC-free claim");
        });
        Test("NPC boundary cancellation releases only after preserving source-earlier writes",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var b=Region(Enumerable.Repeat((byte)0x33,2048).ToArray(),Trap(2,3,456),Count(1));var s=Begin(o,r,b);var result=s.NewRunToSourceBoundary(o);Check(result.State==S.PendingNpcRecord&&result.PendingNpcCount==1&&result.OriginalNpcLoaderReturn is null&&result.OriginalObjectLoaderReturn is null,"nonempty callback remains pending");Check(p.ActiveLeaseCount==1&&o.SteadyOwnedInputBytes==2*b.Length,"pending data stays live");Reject<InvalidOperationException>(()=>s.NewCompleteManagedRelease(o,p));var before=r.CopyByteObservations();s.NewCancel(o,p);Check(s.Snapshot.State==S.Cancelled&&s.Snapshot.SourcePhase==P.PendingNpcRecordAt6ce51e&&s.Snapshot.OriginalOuterReturn is null,"cancel not native completion");Check(r.CopyByteObservations().SequenceEqual(before)&&Word(r,0x170)==0x33333333&&r.ReadKnownMapTrap(2,3)==456,"cancel preserves partial effects");Dropped(s);
        });
        Test("object unsigned positive boundary keeps resources including high bit",()=>{
            foreach(uint n in new uint[]{1,0x80000000,uint.MaxValue}){var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var s=Begin(o,Dirty(),Region(obj:Count(n)));s.NewRunToSourceBoundary(o);Check(s.Snapshot.State==S.PendingObjectRecord&&s.Snapshot.PendingObjectCount==n&&s.Snapshot.OriginalNpcLoaderReturn==0&&s.Snapshot.OriginalObjectLoaderReturn is null,"unsigned object count and exact prior return");Check(p.ActiveLeaseCount==1,"pending object resource live");s.Dispose();Dropped(s);}
        });
        Test("signed empty NPC and zero objects are explicitly adapted without entities",()=>{
            foreach(uint n in new uint[]{0,0x80000000,uint.MaxValue}){var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var s=Begin(o,Dirty(),Region(npc:Count(n),obj:Count(0)));var q=s.NewRunToSourceBoundary(o);Check(q.OriginalNpcLoaderReturn==1&&q.OriginalObjectLoaderReturn==1&&q.State==S.PendingManagedRelease,"source empty branches");s.NewCompleteManagedRelease(o,p);Check(s.Snapshot.OriginalOuterReturn is null,"still no native outer return");}
        });
        Test("all0..51 short positive files preserve trap and require lease release",()=>{
            for(int n=0;n<=51;n++){var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var s=Begin(o,r,new byte[n]);var q=s.NewRunToSourceBoundary(o);Check(q.State==S.PendingManagedRelease&&q.OriginalBarrierLoaderReturn is null&&q.OriginalTrapLoaderReturn is null&&Word(r,0x170)==0&&r.ReadKnownMapTrap(1,2)==99,"short source writes and unknown helper returns");Check(p.ActiveLeaseCount==1,"even zero byte positive resource live");s.NewCompleteManagedRelease(o,p);Dropped(s);}
        });
        Test("unobserved and known whole-open failure have distinct terminal source results",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();var a=o.NewBeginUnobserved(r,C(),int.MinValue,2,3,"partial-profile");var q=a.NewRunToSourceBoundary(o);Check(q.State==S.SuppliedSourceUnobserved&&q.OriginalOuterReturn is null&&q.WorldField08Operand==int.MinValue,"unobserved not completed load");Check(r.CopyByteObservations().SequenceEqual(before)&&p.ActiveLeaseCount==0,"no source writes/no resource");Dropped(a);
            var s=o.NewBeginObservedWholeOpenFailure(r,C(),int.MaxValue,2,3,"explicit-complete-open-failure");s.NewAdvanceSourcePrefix(o);s.NewAdvanceSourcePrefix(o);Check(Word(r,0x170)==0&&r.ReadKnownMapTrap(1,2)==99&&s.Snapshot.OriginalOuterReturn is null,"first helper only");s.NewAdvanceSourcePrefix(o);Check(r.ReadKnownMapTrap(1,2)==0&&s.Snapshot.OriginalOuterReturn is null,"second helper before outer return");q=s.NewAdvanceSourcePrefix(o);Check(q.State==S.SourceReturnedAfterObservedOpenFailure&&q.OriginalOuterReturn==1&&q.OriginalBarrierLoaderReturn==0&&q.OriginalTrapLoaderReturn==0&&q.ManagedReleaseReceipt is null,"native null-release source branch independent");Dropped(s);
        });
        Test("unsupported reads retain partial writes and both resources until cancel",()=>{
            foreach(string mode in new[]{"bad-trap-seek","short-trap-header","late-npc-header","short-barrier"}){
                byte[] b=mode switch{"short-trap-header"=>Region(trap:new byte[3]),"late-npc-header"=>Region(Enumerable.Repeat((byte)0x22,2048).ToArray(),Trap(2,3,555)),"short-barrier"=>Region(new byte[10]),_=>Region(Enumerable.Repeat((byte)0x66,2048).ToArray())};
                if(mode=="bad-trap-seek")Put(b,12,uint.MaxValue);if(mode=="short-trap-header")Put(b,16,12);if(mode=="late-npc-header")Put(b,24,12);if(mode=="short-barrier")Put(b,8,2048);
                var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();var s=Begin(o,r,b);var q=s.NewRunToSourceBoundary(o);Check(q.State==S.UnsupportedSourceInput&&q.OriginalOuterReturn is null&&q.RetainsLoader&&p.ActiveLeaseCount==1&&q.ObservationOwnedBytes==b.Length,"unsupported retains exact boundary and resources");
                if(mode=="bad-trap-seek")Check(q.UnsupportedSourceBoundary==0x6ce193&&Word(r,0x170)==0x66666666&&r.ReadKnownMapTrap(1,2)==99,"seek before trap clear");
                if(mode=="short-trap-header")Check(q.UnsupportedSourceBoundary==0x6ce3c6&&r.ReadKnownMapTrap(1,2)==0,"clear before trap header fault");
                if(mode=="late-npc-header")Check(q.UnsupportedSourceBoundary==0x6ce510&&r.ReadKnownMapTrap(2,3)==555&&Word(r,0x170)==0x22222222,"earlier grids survive");
                if(mode=="short-barrier")Check(q.UnsupportedSourceBoundary==0x6ce353&&r.CopyByteObservations().SequenceEqual(before),"no synthesized short memcpy");
                Reject<InvalidOperationException>(()=>s.NewCompleteManagedRelease(o,p));before=r.CopyByteObservations();s.NewCancel(o,p);Check(r.CopyByteObservations().SequenceEqual(before),"cancel no rollback");Dropped(s);
            }
        });
        Test("foreign owner and actual holder wrong-pool release are nonmutating failures",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var foreign=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var other=new O(foreign);var s=Begin(o,Dirty(),Region());var before=s.Snapshot;Reject<InvalidOperationException>(()=>s.NewAdvanceSourcePrefix(other));Check(s.Snapshot==before&&p.ActiveLeaseCount==1,"foreign owner preflight");s.NewRunToSourceBoundary(o);before=s.Snapshot;var lease=Lease(s);Reject<InvalidOperationException>(()=>s.NewCompleteManagedRelease(o,foreign));Check(s.Snapshot==before&&lease.NewCopyOwnedBytes().Length>0&&p.ActiveLeaseCount==1&&o.ActiveSessions==1,"concrete holder rejection retains all ownership");Reject<InvalidOperationException>(()=>s.NewCancel(o,foreign));Check(s.Snapshot==before,"foreign cancellation pool rejected");s.NewCompleteManagedRelease(o,p);
        });
        Test("stale sessions and recycled lease identities never gain later byte access",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var s=Begin(o,r,Region());var lease=Lease(s);s.NewRunToSourceBoundary(o);s.NewCompleteManagedRelease(o,p);var prior=s.Snapshot;var next=Begin(o,r,Region(npc:Count(1)));Check(ReferenceEquals(lease.ManagedObjectIdentity,Lease(next).ManagedObjectIdentity),"same pool body reused");Reject<ObjectDisposedException>(()=>lease.NewReadOwnedRange(0,1));Reject<ObjectDisposedException>(()=>s.NewCancel(o,p));Reject<ObjectDisposedException>(()=>s.NewCompleteManagedRelease(o,p));Reject<ObjectDisposedException>(()=>s.NewAdvanceSourcePrefix(o));Reject<ObjectDisposedException>(()=>s.Dispose());Check(s.Snapshot==prior&&p.ActiveLeaseCount==1,"stale operations leave newer session intact");next.Dispose();
        });
        Test("all five releases use actual four slots and full-pool double close",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var ss=Enumerable.Range(0,5).Select(_=>Begin(o,Dirty(),Region())).ToArray();for(int i=0;i<5;i++){ss[i].NewRunToSourceBoundary(o);var r=ss[i].NewCompleteManagedRelease(o,p);Check(r.ManagedReleaseReceipt!.Value.ClosePasses==(i==4?2:1),"actual known destructor close count");Check(r.ManagedReleaseReceipt.Value.State==(i==4?Recovered_ManagedPackLeaseState.RetiredAfterFullPool:Recovered_ManagedPackLeaseState.ReturnedToPool),"source-backed concrete resource state");}Check(o.SteadyOwnedInputBytes==0&&o.ActiveSessions==0&&p.ActiveLeaseCount==0,"all backing ownership ended");
        });
        Test("path origin and dual-copy limits reject before leases or held writes",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();var good=Read(Region());foreach(var bad in new[]{good with{Origin=good.Origin with{Kind=Recovered_FileOriginKind.LooseMemory}},good with{Origin=good.Origin with{PackageFileId=0}},good with{Origin=good.Origin with{RequestedPathHex="00"}},good with{Origin=good.Origin with{SourceId=new string('x',257)}}})Reject<ArgumentException>(()=>o.NewBeginPackage(r,C(),7,2,3,bad));
            Reject<ArgumentException>(()=>o.NewBeginPackage(r,C(new string('x',80)),7,2,3,good));Check(p.ActiveLeaseCount==0&&o.ActiveSessions==0&&r.CopyByteObservations().SequenceEqual(before),"all predictable admission failures precede mutation");
            foreach(var limit in new[]{new New_OwnedRegionMemberLimits(MaximumMemberBytes:good.Bytes.Length-1),new New_OwnedRegionMemberLimits(MaximumSteadyInputBytes:2L*good.Bytes.Length-1),new New_OwnedRegionMemberLimits(MaximumAdmissionInputBytes:3L*good.Bytes.Length-1)}){var bounded=new O(p,limit);Reject<InvalidOperationException>(()=>bounded.NewBeginPackage(r,C(),7,2,3,good));Check(p.ActiveLeaseCount==0&&bounded.ActiveSessions==0,"individual payload limit before acquiring");}
            var exact=new O(p,new(good.Bytes.Length,4L*good.Bytes.Length,5L*good.Bytes.Length,2));var a=exact.NewBeginPackage(r,C(),7,2,3,good);Reject<InvalidOperationException>(()=>exact.NewBeginPackage(r,C(),7,2,3,good));var b=Begin(exact,Dirty(),good.Bytes);Reject<InvalidOperationException>(()=>Begin(exact,Dirty(),good.Bytes));Check(exact.SteadyOwnedInputBytes==4L*good.Bytes.Length,"aggregate counts both sessions");a.Dispose();b.Dispose();
        });
        Test("pool acquisition failure drops prospective observation and has no region effects",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var held=new List<Recovered_OwnedPackFileLease>();var read=Read([]);for(int i=0;i<Pool.MaximumActiveLeases;i++)held.Add(p.NewOwnPackageBytes(read));var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();Reject<InvalidOperationException>(()=>Begin(o,r,Region()));Check(o.ActiveSessions==0&&o.SteadyOwnedInputBytes==0&&p.ActiveLeaseCount==Pool.MaximumActiveLeases&&r.CopyByteObservations().SequenceEqual(before),"failed constructor publishes nothing and does not alter old resources");foreach(var l in held)l.Dispose();
        });
        Test("cancel during source phase or no-input phase does not fabricate later effects",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var o=new O(p);var r=Dirty();var before=r.CopyByteObservations();var s=Begin(o,r,Region());s.Dispose();Check(s.Snapshot.SourcePhase==P.ClassifyObservation&&s.Snapshot.OriginalBarrierLoaderReturn is null&&r.CopyByteObservations().SequenceEqual(before),"pre-read cancel");var n=o.NewBeginObservedWholeOpenFailure(r,C(),7,2,3,"explicit-failure");n.NewAdvanceSourcePrefix(o);n.NewAdvanceSourcePrefix(o);n.Dispose();Check(n.Snapshot.State==S.Cancelled&&n.Snapshot.OriginalBarrierLoaderReturn==0&&n.Snapshot.OriginalTrapLoaderReturn is null&&n.Snapshot.OriginalOuterReturn is null&&r.ReadKnownMapTrap(1,2)==99,"null-resource cancellation retains program point");
        });
        byte[] packed=File.ReadAllBytes(Path.Combine(args[0],"maps_s.pak"));Check(Sha(packed)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","actual immutable PAK input");var pak=new Recovered_KapkArchive(packed);var map=Recovered_MapInputs.DescribeMap(100,pak.Read("\\maps\\map_list.ini"u8),pak.Read(Recovered_MapInputs.WorldsetPath(1)),pak.Read(Convert.FromHexString("5c6d6170735cbdadc4cfc7f85cc8aad6dd2e776f72")),1,[1]);
        var layout=Recovered_RegionArrayLayout.Recovered_BeginNormalLayoutAt6da8f8(map,new("root\0"u8),new(new byte[256]));layout.Recovered_RunToLayoutBoundary();var context=layout.GetHeldPathContextAtTerminalBoundary();var source=new Recovered_GsFileSource([new(3,"original-maps-package-only",pak)],[]);var pool=Pool.Recovered_ConstructAtF59dc2();var owner=new O(pool);var pendingSessions=new List<Session>();var rows=new List<object>();int present=0,absent=0,adapted=0,pending=0;Recovered_FileRead? sample=null;int sx=0,sy=0;
        Test("actual Map100301 package members and239 unobserved requests on actual layout",()=>{
            foreach(var c in map.EnumerateRegions()){
                int index=(c.Y-map.Rect.Top)*map.Rect.Width+c.X-map.Rect.Left;var r=layout.GetHeldRegionAtTerminalBoundary(index);var before=r.CopyByteObservations();byte[]path=L.Recovered_FormatFilenameAt6cdf81(context,c.X,c.Y);Session s;Recovered_FileRead? read=null;
                if(source.TryRead(path,out read)){present++;s=owner.NewBeginPackage(r,context,7,c.X,c.Y,read!);}else{absent++;s=owner.NewBeginUnobserved(r,context,7,c.X,c.Y,"only-supplied-package-profile");}
                var q=s.NewRunToSourceBoundary(owner);
                if(read is null){Check(q.State==S.SuppliedSourceUnobserved&&q.OriginalOuterReturn is null&&r.CopyByteObservations().SequenceEqual(before),"missing source not failure/creation/zero grid");Dropped(s);continue;}
                Check(q.WorldField08Operand==7&&map.MapId==100,"explicit raw operand not MapId");Check(r.TryCopyGridSnapshot(out var grid),"actual held grid planes known");var expected=Recovered_RegionGrid.DescribePresent(Recovered_MapInputs.ParseRegion(read.Bytes)).Apply(new(new uint[512],new uint[512]));Check(grid!.CopyBarrierAt170().SequenceEqual(expected.CopyBarrierAt170())&&grid.CopyTrapAt970().SequenceEqual(expected.CopyTrapAt970()),"independent frozen grid agrees");Unrelated(r,before);
                if(q.State==S.PendingManagedRelease){s.NewCompleteManagedRelease(owner,pool);adapted++;if(sample is null){sample=read;sx=c.X;sy=c.Y;}}
                else {Check(q.State==S.PendingNpcRecord,"only true NPC callback boundary");pending++;pendingSessions.Add(s);}
                var result=s.Snapshot;Check(result.OriginalOuterReturn is null,"no positive original return manufactured");rows.Add(new{x=c.X,y=c.Y,pathHex=Convert.ToHexString(path),fileId=read.Origin.PackageFileId!.Value.ToString("x8"),memberSha256=Sha(read.Bytes),sourcePhase=result.SourcePhase.ToString(),state=result.State.ToString(),pendingNpcCount=result.PendingNpcCount,barrierSha256=Sha(Words(grid.CopyBarrierAt170())),trapWordsSha256=Sha(Words(grid.CopyTrapAt970())),leaseBytes=result.LeaseOwnedBytes,observationBytes=result.ObservationOwnedBytes,originalOuterReturn=result.OriginalOuterReturn,nativeCodeExecuted=result.ManagedReleaseReceipt?.NativeCodeExecuted});
            }
            Check(present==301&&absent==239&&adapted==265&&pending==36,"source evidence distribution");Check(owner.ActiveSessions==36&&pool.ActiveLeaseCount==36&&owner.SteadyOwnedInputBytes==2*pool.OwnedBufferBytes,"all unresolved callbacks still live");foreach(var s in pendingSessions){Check(s.Snapshot.RetainsLoader,"pending loader retained");s.NewCancel(owner,pool);Dropped(s);}Check(owner.ActiveSessions==0&&owner.SteadyOwnedInputBytes==0&&pool.ActiveLeaseCount==0,"explicit cancellations close all own resources");
        });
        object? editResult=null;
        Test("modified actual package observation changes held grid hash and completion boundary",()=>{
            var original=sample!;var changed=(byte[])original.Bytes.Clone();int h=checked(4+(int)BinaryPrimitives.ReadUInt32LittleEndian(changed)*8);int at=checked(h+(int)BinaryPrimitives.ReadUInt32LittleEndian(changed.AsSpan(4)));Put(changed,at,0x12345678);var editedRead=new Recovered_FileRead(changed,original.Origin with{SourceId="explicit-edited-package-observation-not-original-archive"});var r=R.Recovered_ConstructAt6cdbfc();var s=owner.NewBeginPackage(r,context,7,sx,sy,editedRead);s.NewRunToSourceBoundary(owner);s.NewCompleteManagedRelease(owner,pool);Check(Word(r,0x170)==0x12345678&&s.Snapshot.ContentSha256==Sha(changed)&&Sha(changed)!=Sha(original.Bytes),"source edit reaches actual held object");editResult=new{x=sx,y=sy,originalSha256=Sha(original.Bytes),editedSha256=Sha(changed),byteOffset=at,barrierWord0=Word(r,0x170),explicitEditedObservation=true,originalArchiveClaimed=false};
            // Deliberately edited original directory: append an object header and point section3 to it.
            byte[] withObject=[..changed,..Count(1)];Put(withObject,28,(uint)(changed.Length-h));Put(withObject,32,12);var t=owner.NewBeginPackage(r,context,7,sx,sy,new(withObject,editedRead.Origin));t.NewRunToSourceBoundary(owner);Check(t.Snapshot.State==S.PendingObjectRecord&&t.Snapshot.PendingObjectCount==1&&pool.ActiveLeaseCount==1,"edited source enters unresolved object callback instead of completed facade");t.Dispose();
        });
        File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=passed.Count,checks,passed,originalGsExecuted=false,sourceModulesModified=false,managedReleaseIsOriginalOuterReturn=false},Json)+"\n");
        File.WriteAllText(Path.Combine(output,"map100-owned-members.json"),JsonSerializer.Serialize(new{packageSha256=Sha(packed),present,absent,adapted,pendingNpc=pending,explicitCancelled=pending,finalActiveSessions=owner.ActiveSessions,finalOwnedInputBytes=owner.SteadyOwnedInputBytes,editResult,members=rows},Json)+"\n");Console.WriteLine($"OWNED_REGION_MEMBER_PASS scenarios={passed.Count} checks={checks}");
    }
}
