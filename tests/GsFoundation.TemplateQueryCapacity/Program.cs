using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;

static class Program
{
    const int W=364; static int checks,scenarios;
    static readonly Recovered_TableInputForm Plain=Recovered_TableInputForm.ConfirmedPlainBytes;
    static void Check(bool b,string message){checks++;if(!b)throw new Exception(message);}
    static void Test(Action body){body();scenarios++;}
    static void Throws<T>(Action body)where T:Exception{try{body();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static New_TemplateQueryLimits L(int n)=>new(n,(n+1)*W);
    static byte[] Table(int n)=>Encoding.ASCII.GetBytes("name\n"+string.Join('\n',Enumerable.Range(0,n).Select(i=>"capacity_key_"+i))+"\n");
    static New_TemplateQueryBuildResult Build(byte[] input,New_TemplateQueryLimits limits)=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment8192(input,Plain,limits);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static uint Hash(ReadOnlySpan<byte> b){if(b.IsEmpty)return 0;long x=0;for(int i=0;i<b.Length;i++){int ch=b[i];if(ch is >=65 and <=90)ch+=32;if(ch>=128)ch-=256;x=(x+(i+1)*ch)&0xffffffffL;if(x>=0x8000000bL)x-=0x8000000bL;x=(-17*x)&0xffffffffL;}return(uint)(x^0x12345678L);}
    static Dictionary<uint,(int Row,byte[] Name)> Oracle(byte[] input)
    {
        var table=new KTabFile(input,Plain);var result=new Dictionary<uint,(int,byte[])>();
        for(int row=2;row<=table.Recovered_RowCount;row++){var n=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(n.Length is >0 and <=63)result.TryAdd(Hash(n),(row,n));}return result;
    }
    static void CheckAll(New_NpcTemplateQueryFragment q,Dictionary<uint,(int Row,byte[] Name)> oracle)
    {
        Check(q.Count==oracle.Count,"full count");
        foreach(var(k,v)in oracle){var result=q.Recovered_GetAt5f816a(k);Check(result.FoundInFragment&&q.Recovered_ContainsAt5d7a66(k),"actual key");
            var value=result.HeldValue;Check(value.SourceKey==k&&value.RequireKnownDword(0)==v.Row,"first source value");Check(value.CopyNameBytes().SequenceEqual(v.Name),"exact raw source bytes");
            Check(ReferenceEquals(value,q.Recovered_GetByNameAt5f8128(v.Name).HeldValue),"same actual held value");
            var observations=value.CopySourceObservations();Check(observations.Length==W,"bounded value");for(int i=68;i<W;i++)Check(observations[i] is null,"every deferred field unknown");
        }
        Check(!q.OriginalLoaderCompleted&&!q.OriginalGlobalStartupCompleted&&!q.FullTemplateFieldsAvailable,"not full loader/startup");
        uint missing=0;while(oracle.ContainsKey(missing))missing++;
        var miss=q.Recovered_GetAt5f816a(missing);Check(!miss.FoundInFragment&&ReferenceEquals(miss.HeldValue,q.ZeroFallback),"same distinct absent fallback");
        foreach(var b in miss.HeldValue.CopySourceObservations())Check(b==0,"fallback all known zero");
    }
    static void ValidateTree(Recovered_IdentityRegistry t,int expected)
    {
        var h=t.ReadCurrentHeader();Check(h.Count==(ulong)expected,"tree count");var seen=new HashSet<Recovered_IdentityRegistry.Entry>();
        int Walk(Recovered_IdentityRegistry.Entry? n,Recovered_IdentityRegistry.Position parent,ulong low,ulong high)
        {
            if(n is null)return 1;Check(seen.Add(n),"no cycle");var link=n.ReadManagedLinks();uint key=n.CurrentPair.Key;
            Check(ReferenceEquals(link.Parent,parent)&&key>=low&&(ulong)key<high,"parent and unsigned ordering");
            if(link.NewManagedIsRed){Check(link.Left is null||!link.Left.ReadManagedLinks().NewManagedIsRed,"red left");Check(link.Right is null||!link.Right.ReadManagedLinks().NewManagedIsRed,"red right");}
            int left=Walk(link.Left,n,low,key),right=Walk(link.Right,n,(ulong)key+1,high);Check(left==right,"black height");return left+(link.NewManagedIsRed?0:1);
        }
        if(h.Root is not null)Check(!h.Root.ReadManagedLinks().NewManagedIsRed,"black root");Walk(h.Root,t.EndSentinel,0,1UL<<32);Check(seen.Count==expected,"actual nodes");
    }
    static void Main(string[] args)
    {
        if(args.Length!=2)throw new ArgumentException("Pinned original loose npcs.txt and output-memory-report.json required");
        byte[] loose=File.ReadAllBytes(args[0]);Check(Sha(loose)=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47","original loose pin");var oracle=Oracle(loose);Check(oracle.Count==4672,"actual complete loose keys");
        Test(()=>{using var q=Build(loose,L(8192)).Owner!;Check(q is not null,"actual full loose owner");CheckAll(q!,oracle);Check(q!.ImportHistory.TableRows==4953&&q.ImportHistory.DuplicateKeys==273&&q.ImportHistory.SkippedEmpty==7,"exact raw profile");});
        Test(()=>{
            Throws<ArgumentOutOfRangeException>(()=>new Recovered_IdentityNodeArena(new(4097*40,4097*40,4097)));
            Throws<ArgumentOutOfRangeException>(()=>Recovered_IdentityRegistry.Recovered_ConstructAt4d4e8a(new(4097*40,4097*40,4097)));
            Throws<ArgumentOutOfRangeException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment(loose,Plain,L(4097)));
            var rejected=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(loose,Plain,L(4096));Check(rejected.Owner is null&&rejected.NewFailure=="NEW unique-value bound","old real loose rejection unchanged");Check(rejected.AccountingAfterNormalCleanup.PrivateNewIndex.LiveNodes==0,"old cleanup unchanged");
        });
        Test(()=>{
            foreach(int n in new[]{0,1,4096,4097,4672,8192}){
                using var arena=Recovered_IdentityNodeArena.New_ForTemplateQuery8192(new(n*40,n*40,n));Check(arena.ReadAccounting().LiveNodes==0,"new finite arena");
            }
            Throws<ArgumentOutOfRangeException>(()=>Recovered_IdentityNodeArena.New_ForTemplateQuery8192(new(8193*40,8193*40,8193)));
            Throws<ArgumentOutOfRangeException>(()=>Recovered_IdentityRegistry.New_ForTemplateQuery8192(new(8193*40,8193*40,8193)));
            Throws<ArgumentOutOfRangeException>(()=>Build(loose,L(8193)));Throws<ArgumentOutOfRangeException>(()=>Build(loose,L(8192)with{MaximumValueLogicalBytes=2982253}));
        });
        Test(()=>{
            byte[] input=Table(8192);var expected=Oracle(input);Check(expected.Count==8192,"synthetic capacity fixture really unique");using var q=Build(input,L(8192)).Owner!;Check(q is not null,"8192 succeeds");CheckAll(q!,expected);
            var a=q!.ReadAccounting();Check(a.LiveValueLogicalBytes==2982252&&a.PrivateNewIndex.LiveLogicalBytes==327680,"independent payload limits");
            var extra=Build(Table(8193),L(8192));Check(extra.Owner is null&&extra.NewFailure=="NEW unique-value bound","8193 input fails whole");Check(extra.AccountingAfterNormalCleanup.LiveValueLogicalBytes==0&&extra.AccountingAfterNormalCleanup.PrivateNewIndex.LiveNodes==0,"8193 cleanup");
        });
        Test(()=>{
            foreach(int n in new[]{4095,4096,4097,4671,4672,4673,8192,8193}){
                var result=Build(Table(8192),L(8192)with{FailBeforeValueRequest=n});Check(result.Owner is null&&result.NewFailure is not null,"back-half value failure");var a=result.AccountingAfterNormalCleanup;
                Check(a.AttemptedValueRequests==n&&a.SuccessfulValueRequests==n-1,"exact value ordinal");Check(a.CumulativeValueLogicalBytes==(n-1)*W&&a.LiveValueLogicalBytes==0,"value history/release");Check(a.PrivateNewIndex.LiveNodes==0,"node cleanup after value failure");
            }
        });
        Test(()=>{
            foreach(int n in new[]{4095,4096,4097,4671,4672,8191,8192}){
                var result=Build(Table(8192),L(8192)with{FailBeforeIndexRequest=n});Check(result.Owner is null&&result.NewFailure is not null,"back-half index failure");var a=result.AccountingAfterNormalCleanup;
                Check(a.PrivateNewIndex.AttemptedRequests==n&&a.PrivateNewIndex.SuccessfulRequests==n-1,"exact index ordinal");Check(a.SuccessfulValueRequests==n+1&&a.CumulativeValueLogicalBytes==(n+1)*W,"actual unpublished value counted");Check(a.LiveValueLogicalBytes==0&&a.PrivateNewIndex.LiveNodes==0,"actual cleanup");
            }
        });
        Test(()=>{
            foreach(int n in new[]{4096,4097,4672,8192})foreach(int delta in new[]{-1,0,1}){
                int budget=(n+1)*W+delta;if(budget>2982252)continue;var result=Build(Table(n),L(n)with{MaximumValueLogicalBytes=budget});
                Check((result.Owner is not null)==(delta>=0),"boundary byte budget");if(result.Owner is not null)result.Owner.Dispose();else Check(result.AccountingAfterNormalCleanup.LiveValueLogicalBytes==0&&result.AccountingAfterNormalCleanup.PrivateNewIndex.LiveNodes==0,"boundary cleanup");
            }
        });
        Test(()=>{
            for(int mode=0;mode<3;mode++){
                using var t=Recovered_IdentityRegistry.New_ForTemplateQuery8192(new(8192*40,8192*40,8192));
                for(int i=0;i<8192;i++){uint k=(uint)(mode==0?i:mode==1?8191-i:i%2==0?i/2:8191-i/2);var r=t.Recovered_GetOrInsertAt4d4c58(k);Check(r.Inserted&&r.Entry is not null,"new actual node");if(i is 4095 or 4096 or 8191)ValidateTree(t,i+1);}
                var first=t.Recovered_GetOrInsertAt4d4c58(4096);Check(!first.Inserted&&ReferenceEquals(first.Entry,t.Recovered_GetOrInsertAt4d4c58(4096).Entry),"duplicate same actual node");
                var before=t.ReadCurrentHeader();var full=t.Recovered_GetOrInsertAt4d4c58(uint.MaxValue);Check(full.Entry is null&&t.ReadCurrentHeader()==before,"tree failure leaves shape unchanged");
            }
        });
        Test(()=>{
            var q=Build(loose,L(8192)).Owner!;var key=oracle.Keys.First();var v=q.Recovered_GetAt5f816a(key).HeldValue;var copy=v.CopySourceObservations();copy[0]=0;Check(v.RequireKnownDword(0)==oracle[key].Row,"copy ownership unchanged");
            Throws<NotSupportedException>(()=>v.RequireKnownDword(68));using var other=Build(Table(1),L(1)).Owner!;Throws<InvalidOperationException>(()=>other.New_CopyOwnedValue(v));
            q.Dispose();Check(q.ReadAccounting().LiveValueLogicalBytes==0&&q.ReadAccounting().PrivateNewIndex.LiveNodes==0,"release complete new profile");Throws<ObjectDisposedException>(()=>v.ReadByte(0));Throws<ObjectDisposedException>(()=>q.Dispose());
        });
        Test(()=>{
            var q=Build(loose,L(8192)).Owner!;var index=(Recovered_IdentityRegistry)typeof(New_NpcTemplateQueryFragment).GetField("index",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(q)!;
            ValidateTree(index,4672);Check(index.ReadAccounting().LiveNodes==4672,"one actual RB tree for complete loose input");q.Dispose();
        });
        Test(()=>{
            foreach(int n in new[]{4097,4672}){
                var result=Build(loose,L(8192)with{FailBeforeIndexRequest=n});Check(result.Owner is null&&result.AccountingAfterNormalCleanup.PrivateNewIndex.AttemptedRequests==n,"real input failure in back half");Check(result.AccountingAfterNormalCleanup.LiveValueLogicalBytes==0&&result.AccountingAfterNormalCleanup.PrivateNewIndex.LiveNodes==0,"real input no partial publication");
            }
        });
        var metrics=Measure(loose);File.WriteAllText(args[1],JsonSerializer.Serialize(metrics,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine(JsonSerializer.Serialize(metrics));Console.WriteLine($"PASS {scenarios} scenarios / {checks} assertions; explicit NEW single-tree8192; complete loose4672");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static object Measure(byte[] input)
    {
        GC.Collect();GC.WaitForPendingFinalizers();long before=GC.GetTotalMemory(true);long allocated=GC.GetAllocatedBytesForCurrentThread();long stamp=Stopwatch.GetTimestamp();
        var result=Build(input,L(8192));var owner=result.Owner!;Check(owner is not null&&owner.Count==4672,"measured actual real owner");long elapsed=Stopwatch.GetTimestamp()-stamp;long newlyAllocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
        long held=GC.GetTotalMemory(true);var accounting=owner!.ReadAccounting();Check(accounting.LiveValueLogicalBytes==4673*W&&accounting.PrivateNewIndex.LiveLogicalBytes==4672*40,"measured logical accounting");
        GC.KeepAlive(owner);owner.Dispose();long disposedHeld=GC.GetTotalMemory(true);GC.KeepAlive(owner);Check(owner.ReadAccounting().LiveValueLogicalBytes==0,"measured actual release");
        return new{runtime=Environment.Version.ToString(),inputSha256=Sha(input),keys=4672,profile="NEW single-tree8192",newMaximumUniqueValues=8192,
            liveValueLogicalBytes=accounting.LiveValueLogicalBytes,privateIndexLogicalBytes=accounting.PrivateNewIndex.LiveLogicalBytes,
            elapsedMilliseconds=elapsed*1000.0/Stopwatch.Frequency,threadAllocatedBytesDuringFactory=newlyAllocated,
            managedBytesBefore=before,managedBytesWithOwnerHeld=held,managedHeldDelta=held-before,
            managedBytesAfterDisposeWithOwnerStillHeld=disposedHeld,processPeakWorkingSetBytes=Process.GetCurrentProcess().PeakWorkingSet64,
            note="Actual CLR observations for this run, not native allocation budgets or leak-free/OOM guarantees. Input bytes preexist baseline; disposed owner metadata remains held."};
    }
}
