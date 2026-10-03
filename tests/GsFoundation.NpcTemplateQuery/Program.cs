using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;

static class Program
{
    static int checks, scenarios;
    const int Width = 364;
    static readonly Recovered_TableInputForm Plain = Recovered_TableInputForm.ConfirmedPlainBytes;
    static void Check(bool b,string s){checks++;if(!b)throw new Exception(s);}
    static void Test(Action f){f();scenarios++;}
    static void Throws<T>(Action f) where T:Exception {try{f();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static byte[] Table(params string[] names)=>A("name\tother\n"+string.Join("\n",names.Select(n=>n+"\t199999999999999999999"))+"\n");
    static New_TemplateQueryLimits L(int n)=>new(n,(n+1)*Width);
    static New_NpcTemplateQueryFragment Build(byte[] b,int n=4096){var r=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(b,Plain,L(n));Check(r.Owner is not null&&r.NewFailure is null,"actual owner: "+r.NewFailure);return r.Owner!;}
    static uint Hash(ReadOnlySpan<byte> b)
    {
        if(b.IsEmpty)return 0;long value=0;
        for(int i=0;i<b.Length;i++){
            int ch=b[i];if(ch>=65&&ch<=90)ch+=32;if(ch>=128)ch-=256;
            value=(value+(i+1)*ch)&0xffffffffL;if(value>=0x8000000bL)value-=0x8000000bL;
            value=(-17*value)&0xffffffffL;
        }return (uint)(value^0x12345678L);
    }
    static void Main(string[] args)
    {
        Test(()=>{
            using var q=Build(Table("Alpha"),1);var k=Hash(A("Alpha"));var v=q.Recovered_GetAt5f816a(k);
            Check(v.FoundInFragment&&q.Recovered_ContainsAt5d7a66(k),"contains exact");
            Check(ReferenceEquals(v.HeldValue,q.Recovered_GetByNameAt5f8128(A("aLPHA")).HeldValue),"case hash same held value");
            Check(v.HeldValue.RequireKnownDword(0)==2&&v.HeldValue.SourceKey==k,"row/key separated");
            Check(v.HeldValue.CopyNameBytes().SequenceEqual(A("Alpha")),"exact original bytes retained");
            Check(!q.OriginalLoaderCompleted&&!q.OriginalGlobalStartupCompleted&&!q.FullTemplateFieldsAvailable,"bounded flags");
        });
        Test(()=>{
            using var q=Build(Table("Alpha","alpha","Beta"),2);
            Check(q.Count==2&&q.ImportHistory.DuplicateKeys==1,"unique insert");
            var a=q.Recovered_GetByNameAt5f8128(A("ALPHA")).HeldValue;
            Check(a.RequireKnownDword(0)==2&&a.CopyNameBytes().SequenceEqual(A("Alpha")),"first value retained");
            Check(!ReferenceEquals(a,q.Recovered_GetByNameAt5f8128(A("Beta")).HeldValue),"distinct storage");
            Check(q.ReadAccounting().PrivateNewIndex.SuccessfulRequests==2&&q.ReadAccounting().SuccessfulValueRequests==3,"duplicates allocate no new value/node");
        });
        Test(()=>{
            using var q=Build(A("name\n"),0);var a=q.Recovered_GetAt5f816a(0);var b=q.Recovered_GetAt5f816a(uint.MaxValue);
            Check(!a.FoundInFragment&&!b.FoundInFragment&&!q.Recovered_ContainsAt5d7a66(0),"absent not valid zero template");
            Check(ReferenceEquals(a.HeldValue,b.HeldValue)&&ReferenceEquals(a.HeldValue,q.ZeroFallback),"one actual fallback");
            Check(a.HeldValue.IsZeroFallback&&a.HeldValue.SourceKey is null,"fallback has no fabricated key");
            foreach(var x in a.HeldValue.CopySourceObservations())Check(x==0,"fallback exact memset");
        });
        Test(()=>{
            using var q=Build(Table("X"));var v=q.Recovered_GetByNameAt5f8128(A("X")).HeldValue;var b=v.CopySourceObservations();
            Check(b.Length==Width,"bounded value size");for(int i=0;i<68;i++)Check(b[i].HasValue,"row/name known");
            for(int i=68;i<Width;i++)Check(b[i] is null,"numeric remainder unknown");
            for(int i=0;i<=Width-4;i++){var r=v.ReadDword(i);Check(r.Known==(i<=64),"cross-boundary knowledge");if(!r.Known)Check(r.Value is null,"unknown has no numeric default");}
            Throws<NotSupportedException>(()=>v.RequireKnownDword(0x44));Throws<NotSupportedException>(()=>v.RequireKnownDword(0xf0));
            Throws<ArgumentOutOfRangeException>(()=>v.ReadByte(-1));Throws<ArgumentOutOfRangeException>(()=>v.ReadByte(Width));
            Throws<ArgumentOutOfRangeException>(()=>v.ReadDword(Width-3));
        });
        Test(()=>{
            byte[] input=Table("Original");using var q=Build(input);string sha=q.SourcePlainBytesSha256;Array.Fill(input,(byte)'!');
            var v=q.Recovered_GetByNameAt5f8128(A("Original")).HeldValue;var b=v.CopySourceObservations();b[4]=99;
            var name=v.CopyNameBytes();name[0]=0;var owned=q.New_CopyOwnedValue(v);owned[0]=0;
            Check(v.RequireKnownDword(0)==2&&v.CopyNameBytes().SequenceEqual(A("Original")),"all ownership copies");
            Check(sha==Convert.ToHexString(SHA256.HashData(Table("Original"))).ToLowerInvariant(),"exact input digest");
        });
        Test(()=>{
            using var q=Build(Table("",new string('Q',63),new string('R',64),new string('S',127),new string('T',200)),1);
            Check(q.Count==1&&q.ImportHistory.SkippedEmpty==1&&q.ImportHistory.SkippedOverlong==3,"exact name filtering");
            var v=q.Recovered_GetByNameAt5f8128(A(new string('Q',63))).HeldValue;
            Check(v.RequireKnownDword(0)==3&&v.ReadByte(67)==0,"source row and final terminator");
        });
        Test(()=>{
            byte[] t=[110,10,0x80,9,49,10,65,47,66,10,65,92,66,10];using var q=Build(t,3);
            Check(Hash([0x80])==0x92345f43,"independent signed-byte hash fixture");
            Check(q.Recovered_ContainsAt5d7a66(0x92345f43),"unsigned high key");
            Check(!ReferenceEquals(q.Recovered_GetByNameAt5f8128(A("A/B")).HeldValue,q.Recovered_GetByNameAt5f8128(A("A\\B")).HeldValue),"slashes not normalized");
            Check(q.Recovered_GetByNameAt5f8128([0x80]).HeldValue.CopyNameBytes().SequenceEqual(new byte[]{0x80}),"no codepage conversion");
        });
        Test(()=>{
            foreach(uint key in new uint[]{0,1,0x7fffffff,0x80000000,uint.MaxValue}){
                var input=new byte?[Width];for(int i=0;i<input.Length;i++)if(i%3!=0)input[i]=(byte)(i&255);
                var a=Recovered_TemplatePairCopy.Recovered_CopyAt5fe23c(key,input);var b=a.Recovered_CopyAt5fe2e4();
                Array.Fill<byte?>(input,7);var outA=a.CopyPairObservations();outA[4]=9;var outB=b.CopyValueObservations();outB[0]=2;
                Check(a.Key==key&&b.Key==key,"exact uint32 pair key");
                for(int i=0;i<Width;i++){byte? expected=i%3==0?null:(byte)(i&255);Check(a.CopyValueObservations()[i]==expected&&b.CopyValueObservations()[i]==expected,"copy preserves unknowns and ownership");}
            }
            Throws<ArgumentException>(()=>Recovered_TemplatePairCopy.Recovered_CopyAt5fe23c(0,new byte?[Width-1]));
            Throws<ArgumentException>(()=>Recovered_TemplatePairCopy.Recovered_CopyAt5fe23c(0,new byte?[Width+1]));
        });
        Test(()=>{
            for(int f=1;f<=5;f++){
                var r=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A","B","C","D"),Plain,L(4)with{FailBeforeValueRequest=f});
                Check(r.Owner is null&&r.NewFailure is not null,"no partial publication value failure");
                var a=r.AccountingAfterNormalCleanup;Check(a.AttemptedValueRequests==f&&a.SuccessfulValueRequests==f-1,"value failure ordinal");
                Check(a.LiveValueLogicalBytes==0&&a.PrivateNewIndex.LiveNodes==0&&a.PrivateNewIndex.LiveLogicalBytes==0,"actual complete normal cleanup");
                Check(a.CumulativeValueLogicalBytes==(f-1)*Width,"no fabricated refund");
            }
        });
        Test(()=>{
            for(int f=1;f<=4;f++){
                var r=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A","B","C","D"),Plain,L(4)with{FailBeforeIndexRequest=f});
                Check(r.Owner is null&&r.NewFailure is not null,"no partial publication index failure");var a=r.AccountingAfterNormalCleanup;
                Check(a.PrivateNewIndex.AttemptedRequests==f&&a.PrivateNewIndex.SuccessfulRequests==f-1,"index failure ordinal");
                Check(a.SuccessfulValueRequests==f+1&&a.CumulativeValueLogicalBytes==(f+1)*Width,"unpublished candidate counted and released");
                Check(a.LiveValueLogicalBytes==0&&a.PrivateNewIndex.LiveNodes==0,"candidate/prior actual cleanup");
            }
        });
        Test(()=>{
            for(int bytes=0;bytes<=3*Width;bytes++){
                var r=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A","B"),Plain,new(2,bytes));
                Check((r.Owner is not null)==(bytes==3*Width),"every logical budget boundary");
                if(r.Owner is not null){Check(r.Owner.ReadAccounting().LiveValueLogicalBytes==3*Width,"exact logical total");r.Owner.Dispose();}
                else Check(r.AccountingAfterNormalCleanup.LiveValueLogicalBytes==0&&r.AccountingAfterNormalCleanup.PrivateNewIndex.LiveNodes==0,"budget fail clears");
            }
            var fail=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A","B"),Plain,L(1));Check(fail.Owner is null,"unique bound");
            using var dup=Build(Table("A","a","A"),1);Check(dup.Count==1,"duplicates allowed at capacity");
        });
        Test(()=>{
            Throws<NotSupportedException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A"),Recovered_TableInputForm.Unknown,L(1)));
            Throws<NotSupportedException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A"),Recovered_TableInputForm.RequiresOriginalPreTransformation,L(1)));
            Throws<ArgumentException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment([1,0],Plain,L(1)));
            foreach(var l in new[]{new New_TemplateQueryLimits(-1,0),new(4097,0),new(1,-1),new(1,1491309),new(1,728,3),new(1,728,0,2)})Throws<ArgumentOutOfRangeException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment(Table("A"),Plain,l));
            Throws<ArgumentException>(()=>New_NpcTemplateQueryFragment.New_ImportNameRowFragment(new byte[8*1024*1024+1],Plain,L(1)));
        });
        Test(()=>{
            var q=Build(Table("A"));using var other=Build(Table("B"));var held=q.Recovered_GetByNameAt5f8128(A("A")).HeldValue;var zero=q.ZeroFallback;
            Throws<InvalidOperationException>(()=>other.New_CopyOwnedValue(held));q.Dispose();
            Check(q.ReadAccounting().LiveValueLogicalBytes==0&&q.ReadAccounting().PrivateNewIndex.LiveNodes==0,"normal owner cleanup");
            Throws<ObjectDisposedException>(()=>held.CopyNameBytes());Throws<ObjectDisposedException>(()=>zero.ReadByte(0));
            Throws<ObjectDisposedException>(()=>q.Recovered_GetAt5f816a(0));Throws<ObjectDisposedException>(()=>q.Recovered_ContainsAt5d7a66(0));Throws<ObjectDisposedException>(()=>q.Dispose());
        });
        Test(()=>{
            Check(typeof(New_TemplateQueryBuildResult).IsValueType&&typeof(Recovered_TemplateQueryResult).IsValueType,"no result heap allocation after publication");
            Check(typeof(New_NpcTemplateQueryFragment).GetConstructors().Length==0&&typeof(New_NpcTemplateQueryFragment.Value).GetConstructors().Length==0,"private real held construction");
            Check(!typeof(New_NpcTemplateQueryFragment).GetMethods().Any(m=>m.GetParameters().Any(p=>p.ParameterType==typeof(bool)||typeof(Delegate).IsAssignableFrom(p.ParameterType))),"no caller success token/callback");
            Check(typeof(New_NpcTemplateQueryFragment).GetFields(BindingFlags.Instance|BindingFlags.Public).Length==0,"no exposed mutable index");
        });
        Test(()=>{
            var random=new Random(34119);
            for(int trial=0;trial<20;trial++){
                var names=Enumerable.Range(0,150).Select(i=>"n"+random.Next(80).ToString()).ToArray();using var q=Build(Table(names),150);
                var oracle=new Dictionary<uint,(int Row,byte[] Name)>();for(int i=0;i<names.Length;i++)oracle.TryAdd(Hash(A(names[i])),(i+2,A(names[i])));
                Check(q.Count==oracle.Count,"random unique count");foreach(var (k,v) in oracle){var r=q.Recovered_GetAt5f816a(k);Check(r.FoundInFragment&&r.HeldValue.RequireKnownDword(0)==v.Row&&r.HeldValue.CopyNameBytes().SequenceEqual(v.Name),"random first-wins oracle");}
                for(int i=0;i<200;i++){uint k=(uint)random.NextInt64(0,1L<<32);Check(q.Recovered_ContainsAt5d7a66(k)==oracle.ContainsKey(k),"all unsigned query domain");}
            }
        });
        Test(()=>{
            using var q=Build(Table(Enumerable.Range(0,4096).Select(i=>"unique"+i).ToArray()),4096);
            Check(q.Count==4096,"full supported capacity");Check(q.ReadAccounting().LiveValueLogicalBytes==1491308,"fallback plus values");
            Check(q.ReadAccounting().PrivateNewIndex.LiveLogicalBytes==163840,"private index separate budget");
        });
        if(args.Length!=2)throw new ArgumentException("Provide pinned loose npcs.txt and extracted pack npcs.txt");
        Test(()=>Real(args[0],"914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47",false));
        Test(()=>Real(args[1],"2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a",true));
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} assertions; partial owned template queries; full loader remains pending");
    }
    static void Real(string path,string hash,bool expectWithinBound)
    {
        var bytes=File.ReadAllBytes(path);Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==hash,"pinned original table");
        var table=new KTabFile(bytes,Plain);var oracle=new Dictionary<uint,(int Row,byte[] Name)>();int duplicates=0,empty=0,longs=0;
        for(int row=2;row<=table.Recovered_RowCount;row++){
            var n=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(n.Length==0){empty++;continue;}if(n.Length>63){longs++;continue;}
            if(!oracle.TryAdd(Hash(n),(row,n)))duplicates++;
        }
        Check((oracle.Count<=4096)==expectWithinBound,"expected real supported domain");
        var built=New_NpcTemplateQueryFragment.New_ImportNameRowFragment(bytes,Plain,L(4096));
        if(!expectWithinBound){
            Check(built.Owner is null&&built.NewFailure=="NEW unique-value bound","whole loose table rejected, no silent truncation");
            var a=built.AccountingAfterNormalCleanup;
            Check(a.SuccessfulValueRequests==4097&&a.PrivateNewIndex.SuccessfulRequests==4096,"exact capacity reached before rejection");
            Check(a.LiveValueLogicalBytes==0&&a.PrivateNewIndex.LiveNodes==0&&a.PrivateNewIndex.LiveLogicalBytes==0,"all private values/nodes released without partial owner");
            Console.WriteLine($"Real profile {hash[..12]}: {table.Recovered_RowCount} parseable rows / {oracle.Count} distinct keys exceed 4096; correctly rejected; {duplicates} duplicate rows");return;
        }
        using var q=built.Owner!;Check(q is not null,"real pack actual owner");
        Check(q!.Count==oracle.Count&&q.ImportHistory.DuplicateKeys==duplicates&&q.ImportHistory.SkippedEmpty==empty&&q.ImportHistory.SkippedOverlong==longs,"real source profile counters");
        foreach(var (k,v) in oracle){var result=q.Recovered_GetAt5f816a(k);Check(result.FoundInFragment,"real key");Check(result.HeldValue.RequireKnownDword(0)==v.Row,"real collision first row");Check(result.HeldValue.CopyNameBytes().SequenceEqual(v.Name),"real raw bytes");Check(result.HeldValue.ReadByte(0x44) is null,"real numeric remains unknown");}
        Console.WriteLine($"Real profile {hash[..12]}: {q.Count} held fragments, {duplicates} duplicate rows, {empty} empty, {longs} overlong");
    }
}
