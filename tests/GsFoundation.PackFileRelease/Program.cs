using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.PackFileRelease;
using Pool=Jianxia2.Server.GS.PackFileRelease.Recovered_ExclusivePackFilePool;
using Lease=Jianxia2.Server.GS.PackFileRelease.Recovered_OwnedPackFileLease;
using Holder=Jianxia2.Server.GS.PackFileRelease.Recovered_OwnedFileHolder;
using State=Jianxia2.Server.GS.PackFileRelease.Recovered_ManagedPackLeaseState;

internal static class Program
{
    static int checks;static readonly List<string> passed=[];static readonly List<object> trace=[];static readonly JsonSerializerOptions Json=new(){WriteIndented=true};
    static void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
    static void Test(string label,Action action){action();passed.Add(label);Console.WriteLine("PASS "+label);}
    static void Reject<T>(Action action)where T:Exception{checks++;try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    static string Sha(byte[]b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static Recovered_FileRead Read(byte[]?data=null,Recovered_FileOriginKind kind=Recovered_FileOriginKind.Package,uint?fileId=123)=>new(data??new byte[]{1,2,3},new(kind,"explicit-source","5C66696C65","5C66696C65",false,0,3,fileId));
    static void Cleared(Lease l,ushort?c,uint?ten,uint?tail,int closes,State state){var r=l.ReleaseReceipt!.Value;Check(l.ManagedState==state&&l.OwnedByteCount==0&&r.State==state&&r.ClosePasses==closes,"actual disposed state");Check(r.ManagedBufferOwnershipEnded&&!r.NativeCodeExecuted,"NEW release scope explicit");Check(r.ClosedNumerics==new Recovered_PackFileNumerics(0,c,ushort.MaxValue,ten,0,0,tail),"exact fields and retained unknowns/observations");Reject<ObjectDisposedException>(()=>l.NewCopyOwnedBytes());}
    public static void Main(string[]args)
    {
        if(args.Length!=2)throw new ArgumentException("Require GS package directory and runtime output");Directory.CreateDirectory(args[1]);
        Test("explicit fresh pool mode1 has four null identities",()=>{var p=Pool.Recovered_ConstructAtF59dc2();Check(p.ModeAt20==1&&p.CopySlotIdentities().Count==4&&p.CopySlotIdentities().All(v=>v is null)&&p.ActiveLeaseCount==0&&p.OwnedBufferBytes==0,"source constructor plus NEW ownership");});
        Test("owned source copy and complete original fresh numerical constructor",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();byte[]b=[1,2,3];var l=p.NewOwnPackageBytes(Read(b));b[0]=9;l.NewCopyOwnedBytes()[1]=9;Check(l.NewCopyOwnedBytes().SequenceEqual(new byte[]{1,2,3})&&l.OriginalOwnedContentSha256==Sha([1,2,3]),"owned source data");
            Check(l.AcquiredFromRecycleSlot is null&&l.AcquiredNumericalObservation==new Recovered_PackFileNumerics(0,0,ushort.MaxValue,0,0,0,null),"source fresh ctor snapshot distinct from NEW byte adoption");
            Check(l.NumericalObservation.WordAt0c is null&&l.NumericalObservation.DwordAt10 is null,"unavailable original open fields not guessed");l.Dispose();Cleared(l,null,null,null,1,State.ReturnedToPool);
        });
        Test("actual private buffer ownership ends without zeroing external copies",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var read=Read();var l=p.NewOwnPackageBytes(read);var field=l.ManagedObjectIdentity.GetType().GetField("Bytes",BindingFlags.Instance|BindingFlags.NonPublic)!;var owned=(byte[])field.GetValue(l.ManagedObjectIdentity)!;
            Check(!ReferenceEquals(owned,read.Bytes)&&owned.SequenceEqual(read.Bytes),"actual separate private allocation");var copy=l.NewCopyOwnedBytes();l.Dispose();Check(field.GetValue(l.ManagedObjectIdentity)is null,"actual body drops buffer reference");Check(copy.SequenceEqual(read.Bytes)&&read.Bytes.SequenceEqual(new byte[]{1,2,3}),"no upstream/caller copy invalidation");
        });
        Test("close retains explicit opaque words and returns exact identity slot0",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var l=p.NewOwnPackageBytes(Read(),new(0x1234,0x89abcdef,0x10203040));object id=l.ManagedObjectIdentity;var copy=l.NewCopyOwnedBytes();l.Dispose();Cleared(l,0x1234,0x89abcdef,0x10203040,1,State.ReturnedToPool);Check(ReferenceEquals(p.CopySlotIdentities()[0],id)&&l.ReleaseReceipt!.Value.RecycleSlot==0,"real body in slot0");Check(copy.SequenceEqual(new byte[]{1,2,3})&&p.OwnedBufferBytes==0&&p.ActiveLeaseCount==0,"caller-owned copy survives");
        });
        Test("four cache entries then fifth uses concrete deleting destructor closure",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var leases=Enumerable.Range(0,5).Select(i=>p.NewOwnPackageBytes(Read(),new((ushort)i,(uint)i,null))).ToArray();foreach(var l in leases)l.Dispose();
            for(int i=0;i<4;i++){Cleared(leases[i],(ushort)i,(uint)i,null,1,State.ReturnedToPool);Check(ReferenceEquals(p.CopySlotIdentities()[i],leases[i].ManagedObjectIdentity),"first-empty insertion order");}
            Cleared(leases[4],4,4,null,2,State.RetiredAfterFullPool);Check(leases[4].ReleaseReceipt!.Value.FinalTypeObservation=="IFile"&&leases[4].ReleaseReceipt!.Value.RecycleSlot is null,"base destructor before NEW tombstone");Check(p.CopySlotIdentities().All(v=>!ReferenceEquals(v,leases[4].ManagedObjectIdentity)),"retired identity not cached");
        });
        Test("acquisition takes first nonempty slot and preserves old words before adoption",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var a=Enumerable.Range(0,4).Select(i=>p.NewOwnPackageBytes(Read(),new((ushort)(10+i),(uint)(20+i),(uint)(30+i)))).ToArray();foreach(var l in a)l.Dispose();
            for(int i=0;i<4;i++){var b=p.NewOwnPackageBytes(Read([9]));Check(ReferenceEquals(b.ManagedObjectIdentity,a[i].ManagedObjectIdentity)&&b.AcquiredFromRecycleSlot==i,"first occupied pop identity");Check(b.AcquiredNumericalObservation==a[i].ReleaseReceipt!.Value.ClosedNumerics,"acquisition does not reset opaque words");Reject<ObjectDisposedException>(()=>a[i].NewCopyOwnedBytes());Check(a[i].ManagedState==State.ReturnedToPool,"old lease never resurrects");}
        });
        Test("holder positive release consumes real owned lease then clears holder",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var h=Holder.Recovered_ConstructAt6d869e(p);Check(h.HeldLease is null,"fresh holder null");var l=p.NewOwnPackageBytes(Read());Check(ReferenceEquals(h.Recovered_AssignAt6d86ce(l,p),l),"assignment result identity");
            Reject<InvalidOperationException>(()=>l.Dispose());Check(ReferenceEquals(h.HeldLease,l)&&l.OwnedByteCount==3,"NEW exclusive holder guard leaves source state intact");h.Recovered_ReleaseAt6d8722(p);Check(h.HeldLease is null&&l.ManagedState==State.ReturnedToPool,"clear follows concrete release");h.Recovered_DestroyAt6d86b4(p);Check(p.CopySlotIdentities().Count(v=>v is not null)==1,"null destructor branch no extra release");
        });
        Test("holder replacement releases old before storing new",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var h=Holder.Recovered_ConstructAt6d869e(p);var a=p.NewOwnPackageBytes(Read([1]));var b=p.NewOwnPackageBytes(Read([2]));h.Recovered_AssignAt6d86ce(a,p);h.Recovered_AssignAt6d86ce(b,p);Check(a.ReleaseReceipt.HasValue&&ReferenceEquals(p.CopySlotIdentities()[0],a.ManagedObjectIdentity)&&ReferenceEquals(h.HeldLease,b)&&b.NewCopyOwnedBytes()[0]==2,"old disposed and next held");h.Recovered_AssignAt6d86ce(null,p);Check(h.HeldLease is null&&b.ReleaseReceipt.HasValue,"assign null releases old");
        });
        Test("failed explicit pool release preserves holder and readable old resource",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var q=Pool.Recovered_ConstructAtF59dc2();var h=Holder.Recovered_ConstructAt6d869e(p);var l=p.NewOwnPackageBytes(Read());h.Recovered_AssignAt6d86ce(l,p);
            Reject<InvalidOperationException>(()=>h.Recovered_ReleaseAt6d8722(q));Check(ReferenceEquals(h.HeldLease,l)&&l.ReleaseReceipt is null&&l.NewCopyOwnedBytes().Length==3&&p.CopySlotIdentities().All(v=>v is null),"no future holder null store on failure");h.Recovered_ReleaseAt6d8722(p);
        });
        Test("foreign duplicate stale assignment all reject before releasing old",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var q=Pool.Recovered_ConstructAtF59dc2();var h=Holder.Recovered_ConstructAt6d869e(p);var a=p.NewOwnPackageBytes(Read());h.Recovered_AssignAt6d86ce(a,p);var foreign=q.NewOwnPackageBytes(Read());var stale=p.NewOwnPackageBytes(Read());stale.Dispose();
            Reject<InvalidOperationException>(()=>h.Recovered_AssignAt6d86ce(foreign,p));Reject<InvalidOperationException>(()=>h.Recovered_AssignAt6d86ce(a,p));Reject<ObjectDisposedException>(()=>h.Recovered_AssignAt6d86ce(stale,p));Check(ReferenceEquals(h.HeldLease,a)&&a.ReleaseReceipt is null&&a.OwnedByteCount==3,"NEW preflight preserves previous held resource");
            var second=Holder.Recovered_ConstructAt6d869e(p);Reject<InvalidOperationException>(()=>second.Recovered_AssignAt6d86ce(a,p));h.Recovered_ReleaseAt6d8722(p);foreign.Dispose();
        });
        Test("duplicate disposal rejects without duplicate cache identity",()=>{var p=Pool.Recovered_ConstructAtF59dc2();var l=p.NewOwnPackageBytes(Read());l.Dispose();Reject<ObjectDisposedException>(()=>l.Dispose());Check(p.CopySlotIdentities().Count(v=>v is not null)==1&&p.ActiveLeaseCount==0,"no duplicated released body");});
        Test("bounded range reads and wrong origin reject without pool mutation",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var l=p.NewOwnPackageBytes(Read());Check(l.NewReadOwnedRange(1,2).SequenceEqual(new byte[]{2,3}),"actual bounded range");foreach(var v in new[]{(-1,0),(0,-1),(3,1),(int.MaxValue,int.MaxValue)})Reject<ArgumentOutOfRangeException>(()=>l.NewReadOwnedRange(v.Item1,v.Item2));
            Reject<ArgumentException>(()=>p.NewOwnPackageBytes(Read(kind:Recovered_FileOriginKind.LooseMemory)));Reject<ArgumentException>(()=>p.NewOwnPackageBytes(Read(fileId:null)));Check(p.ActiveLeaseCount==1&&p.OwnedBufferBytes==3,"admission unchanged");l.Dispose();
        });
        Test("per-member and aggregate owned byte budgets are independent",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();Reject<ArgumentException>(()=>p.NewOwnPackageBytes(Read(new byte[Pool.MaximumMemberBytes+1])));var leases=new List<Lease>();for(int i=0;i<8;i++)leases.Add(p.NewOwnPackageBytes(Read(new byte[Pool.MaximumMemberBytes])));Check(p.OwnedBufferBytes==Pool.MaximumTotalOwnedBytes,"exact aggregate bound");Reject<InvalidOperationException>(()=>p.NewOwnPackageBytes(Read([1])));foreach(var l in leases)l.Dispose();Check(p.OwnedBufferBytes==0,"all private bytes dropped");
        });
        Test("active lease count budget includes zero-byte resources",()=>{var p=Pool.Recovered_ConstructAtF59dc2();var all=Enumerable.Range(0,Pool.MaximumActiveLeases).Select(_=>p.NewOwnPackageBytes(Read([]))).ToArray();Reject<InvalidOperationException>(()=>p.NewOwnPackageBytes(Read([])));foreach(var l in all)l.Dispose();Check(p.ActiveLeaseCount==0&&p.OwnedBufferBytes==0,"empty resources retain lifetime accounting");});
        Test("NEW generation bound rejects before exchange",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var l=p.NewOwnPackageBytes(Read());l.Dispose();var field=l.ManagedObjectIdentity.GetType().GetField("Generation",BindingFlags.Instance|BindingFlags.NonPublic)!;field.SetValue(l.ManagedObjectIdentity,long.MaxValue);
            Reject<InvalidOperationException>(()=>p.NewOwnPackageBytes(Read()));Check(ReferenceEquals(p.CopySlotIdentities()[0],l.ManagedObjectIdentity)&&p.ActiveLeaseCount==0,"slot ownership retained on NEW bound failure");
        });
        Test("5000 exclusive lifecycle operations against independent identity model",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var random=new Random(92063);var live=new List<(int Id,Lease Lease)>();var model=new int?[4];var ids=new Dictionary<object,int>();int nextId=0;
            for(int step=0;step<5000;step++){
                if(live.Count==0||live.Count<12&&random.Next(2)==0){int?slot=Array.FindIndex(model,x=>x.HasValue);if(slot<0)slot=null;int expected=slot.HasValue?model[slot.Value]!.Value:nextId++;
                    var l=p.NewOwnPackageBytes(Read([(byte)(step%256)]),new((ushort)step,(uint)step,null));if(!ids.TryGetValue(l.ManagedObjectIdentity,out int id)){id=ids.Count;ids.Add(l.ManagedObjectIdentity,id);}Check(id==expected&&l.AcquiredFromRecycleSlot==slot,"independent acquisition identity");if(slot.HasValue)model[slot.Value]=null;live.Add((id,l));trace.Add(new{op="open",id,slot});
                }else{int at=random.Next(live.Count);var item=live[at];live.RemoveAt(at);int slot=Array.FindIndex(model,x=>!x.HasValue);item.Lease.Dispose();Check(item.Lease.ReleaseReceipt!.Value.RecycleSlot==(slot<0?null:slot),"independent first-empty recycle");if(slot>=0)model[slot]=item.Id;trace.Add(new{op="release",id=item.Id,slot=slot<0?(int?)null:slot});}
                var slots=p.CopySlotIdentities();for(int i=0;i<4;i++)Check(slots[i]is null?!model[i].HasValue:ids[slots[i]!] ==model[i],"entire pool identity model");Check(p.ActiveLeaseCount==live.Count&&p.OwnedBufferBytes==live.Count,"owned resource accounting each operation");
            }
            foreach(var item in live)item.Lease.Dispose();
        });
        Test("NEW serialized callers have no simultaneously shared live identity",()=>{
            var p=Pool.Recovered_ConstructAtF59dc2();var live=new ConcurrentDictionary<object,byte>();Parallel.For(0,200,i=>{var l=p.NewOwnPackageBytes(Read([(byte)(i%256)]));if(!live.TryAdd(l.ManagedObjectIdentity,0))throw new Exception("shared live body");if(l.NewCopyOwnedBytes()[0]!=(byte)(i%256))throw new Exception("crossed contents");live.TryRemove(l.ManagedObjectIdentity,out _);l.Dispose();});Check(live.IsEmpty&&p.ActiveLeaseCount==0&&p.OwnedBufferBytes==0&&p.CopySlotIdentities().Count(v=>v is not null)<=4,"serialized managed race domain only");
        });
        Test("actual original PAK member copy closes without changing immutable source",()=>{
            byte[]b=File.ReadAllBytes(Path.Combine(args[0],"maps_s.pak"));Check(Sha(b)=="97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585","fixed original package");var pak=new Recovered_KapkArchive(b);var files=new Recovered_GsFileSource([new(3,"maps-fixture",pak)],[]);var read=files.Read("\\maps\\map_list.ini"u8);var p=Pool.Recovered_ConstructAtF59dc2();var l=p.NewOwnPackageBytes(read);string hash=Sha(read.Bytes);Check(l.OriginalOwnedContentSha256==hash,"owned exact original member");var h=Holder.Recovered_ConstructAt6d869e(p);h.Recovered_AssignAt6d86ce(l,p);h.Recovered_DestroyAt6d86b4(p);Check(h.HeldLease is null&&Sha(files.Read("\\maps\\map_list.ini"u8).Bytes)==hash&&Sha(read.Bytes)==hash,"upstream source and caller bytes survive NEW dispose");
            File.WriteAllText(Path.Combine(args[1],"source-input.json"),JsonSerializer.Serialize(new{packageSha256=Sha(b),memberPathHex=read.Origin.RequestedPathHex,read.Origin.PackageFileId,memberSha256=hash,bytes=read.Bytes.Length,nativeCodeExecuted=false,managedLeaseState=l.ManagedState.ToString()},Json)+"\n");
        });
        File.WriteAllText(Path.Combine(args[1],"identity-trace.json"),JsonSerializer.Serialize(trace)+"\n");File.WriteAllText(Path.Combine(args[1],"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=passed.Count,checks,passed,nativeCodeExecuted=false,memberLoadingPendingUnchanged=true},Json)+"\n");Console.WriteLine($"PACKFILE_RELEASE_PASS scenarios={passed.Count} checks={checks}");
    }
}
