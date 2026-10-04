using System.Numerics;
using System.Text;
using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;

static class Program
{
    static int assertions, scenarios;
    static readonly int[] Cols=[2,3,4,5,6,7,8,9,10,13,14,15], Offs=[0x44,0x4c,0x4d,0x48,0x4e,0x4f,0x50,0x51,0x54,0x60,0x62,0x64], Widths=[1,1,1,4,1,1,1,1,4,2,2,2];
    static readonly New_TemplateQueryLimits Limits=new(8192,8193*364);
    static readonly New_TemplateObservationLimits Obs=new(8192*336);
    static readonly Recovered_TableInputForm Plain=Recovered_TableInputForm.ConfirmedPlainBytes;
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Check(bool b,string why){assertions++;if(!b)throw new Exception(why);}
    static void Test(Action action){action();scenarios++;}
    static void Throws<T>(Action a)where T:Exception{try{a();}catch(T){assertions++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static string[] Row(string name,int value=0){var r=Enumerable.Repeat(value.ToString(System.Globalization.CultureInfo.InvariantCulture),16).ToArray();r[0]=name;return r;}
    static byte[] Table(params string[][] rows)=>A(string.Join('\t',Enumerable.Range(1,16).Select(i=>"c"+i))+"\n"+string.Join("\n",rows.Select(r=>string.Join('\t',r)))+"\n");
    static New_TemplateIntegerBuildResult Build(byte[] input,New_TemplateQueryLimits? limits=null,New_TemplateObservationLimits? obs=null)=>New_NpcTemplateQueryFragment.New_ImportTwelveIntegerFragmentWithAsciiEqualsTail8192(input,Plain,limits??Limits,obs??Obs);
    static New_NpcTemplateQueryFragment Owner(byte[] b,New_TemplateQueryLimits? l=null,New_TemplateObservationLimits? ob=null){var r=Build(b,l,ob);Check(r.Owner is not null,r.NewFailure??"No owner");return r.Owner!;}
    static void NoOwner(New_TemplateIntegerBuildResult r)
    {
        Check(r.Owner is null&&r.NewFailure is not null,"failure has no partial owner");
        Check(r.StorageAfterNormalCleanup.LiveValueLogicalBytes==0,"all source values released");
        Check(r.StorageAfterNormalCleanup.PrivateNewIndex.LiveLogicalBytes==0,"all owned nodes released");
        Check(r.ObservationsAfterNormalCleanup.LivePayloadBytes==0,"all owned observation arrays released");
    }
    static (int Value,New_TabIntegerReferenceRoute Route) Oracle(byte[] source)
    {
        var b=source.Take(31).ToArray();bool high=b.Any(x=>x>=128);int p=0;bool negative=false;
        if(!high){while(p<b.Length&&(b[p]==32||b[p]>=9&&b[p]<=13))p++;if(p<b.Length&&(b[p]==43||b[p]==45))negative=b[p++]==45;}
        int start=p;BigInteger value=0;while(p<b.Length&&b[p]>=48&&b[p]<=57)value=value*10+(b[p++]-48);
        if(high&&(p==start||p>=b.Length||b[p]!=61))throw new NotSupportedException();
        if(negative)value=-value;if(value<int.MinValue||value>int.MaxValue)throw new OverflowException();
        return((int)value,high?New_TabIntegerReferenceRoute.NewAsciiDigitEqualsTail:New_TabIntegerReferenceRoute.ExistingStrictGetter);
    }
    static void Verify(New_NpcTemplateQueryFragment.Value v,int row,byte[] name,int[] values,int[] statuses,New_TabIntegerReferenceRoute[] routes)
    {
        var bytes=v.CopySourceObservations();var reads=v.New_CopyInitialIntegerObservations();
        Check(bytes.Length==364&&bytes.Count(x=>x.HasValue)==89,"89 known bytes within bounded 364");
        Check(v.RequireKnownDword(0)==row&&v.CopyNameBytes().SequenceEqual(name),"actual source name/row");Check(reads.Length==12,"fixed owned observation count");
        var known=Enumerable.Range(0,68).ToHashSet();
        for(int i=0;i<12;i++)
        {
            Check(reads[i]==new New_TemplateIntegerObservation(row,Cols[i],Offs[i],Widths[i],statuses[i],values[i],routes[i]),"exact getter observation and source order");
            for(int n=0;n<Widths[i];n++){known.Add(Offs[i]+n);Check(bytes[Offs[i]+n]==unchecked((byte)((uint)values[i]>>(8*n))),"low-width source store");}
        }
        for(int i=0;i<364;i++)Check(bytes[i].HasValue==known.Contains(i),"exact known/unknown prefix mask");
        Check(!v.ReadDword(0x44).Known&&!v.ReadDword(0x64).Known,"unwritten neighbors never padded");Throws<NotSupportedException>(()=>v.RequireKnownDword(0x68));
    }
    static New_TabIntegerReferenceRoute[] Strict()=>Enumerable.Repeat(New_TabIntegerReferenceRoute.ExistingStrictGetter,12).ToArray();
    static void Main(string[] args)
    {
        Test(()=>{Check(Unsafe.SizeOf<New_TemplateIntegerObservation>()==28,"seven DWORD managed struct payload");Check(New_NpcTemplateQueryFragment.New_ObservationPayloadBytesPerValue==336,"336 payload not 364 native value");Check(typeof(New_TemplateIntegerBuildResult).IsValueType,"no required result-object allocation after publication");});
        Test(()=>{int[] n=[int.MinValue,int.MaxValue,-1,0,255,256,65535,65536,-65537,32768,-1,int.MaxValue];var row=Row("Alpha");for(int i=0;i<12;i++)row[Cols[i]-1]=n[i].ToString();using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A("alpha")).HeldValue,2,A("Alpha"),n,Enumerable.Repeat(1,12).ToArray(),Strict());Check(o.FirstIntegerFieldAvailable&&o.FirstIntegerContinuationAddress==0x5f7122,"historical first-store boundary");Check(o.TwelveIntegerFragmentAvailable&&o.TwelveIntegerContinuationAddress==0x5f73e0,"actual new endpoint");Check(!o.OriginalLoaderCompleted&&!o.FullTemplateFieldsAvailable&&!o.OriginalGlobalStartupCompleted,"fragment grants no readiness");});
        Test(()=>{foreach(int n in new[]{int.MinValue,-65537,-65536,-257,-256,-255,-1,0,1,127,128,255,256,257,65535,65536,65537,int.MaxValue}){using var o=Owner(Table(Row("limits",n)));Verify(o.Recovered_GetByNameAt5f8128(A("limits")).HeldValue,2,A("limits"),Enumerable.Repeat(n,12).ToArray(),Enumerable.Repeat(1,12).ToArray(),Strict());}});
        Test(()=>{using var o=Owner(A("name\nShort\n"));Verify(o.Recovered_GetByNameAt5f8128(A("short")).HeldValue,2,A("Short"),new int[12],new int[12],Strict());});
        Test(()=>{var row=Row("Empty");foreach(int c in Cols)row[c-1]="";using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A("empty")).HeldValue,2,A("Empty"),new int[12],Enumerable.Repeat(-1,12).ToArray(),Strict());});
        Test(()=>{string[] cells=["  ","word","0x80","-2147483648","+17x","1.25","-0","+",new string('0',30)+"9",new string(' ',31)+"7","-65537","65536"];var row=Row("Ascii");for(int i=0;i<12;i++)row[Cols[i]-1]=cells[i];using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A("ascii")).HeldValue,2,A("Ascii"),cells.Select(x=>Oracle(A(x)).Value).ToArray(),Enumerable.Repeat(1,12).ToArray(),Strict());});
        Test(()=>{var a=Row("same",17);var b=Row("SAME",99);using var o=Owner(Table(a,b));var v=o.Recovered_GetByNameAt5f8128(A("same")).HeldValue;Verify(v,2,A("same"),Enumerable.Repeat(17,12).ToArray(),Enumerable.Repeat(1,12).ToArray(),Strict());Check(o.Count==1&&o.ImportHistory.DuplicateKeys==1,"first value retained after duplicate reads");Check(ReferenceEquals(v,o.Recovered_GetByNameAt5f8128(A("SAME")).HeldValue),"same actual held value");Check(o.New_ReadObservationAccounting().SuccessfulRequests==1,"no duplicate observation allocation");});
        Test(()=>{foreach(int col in Cols){var a=Row("same",1);var b=Row("same",2);b[col-1]="50000000000";var r=Build(Table(a,b));NoOwner(r);Check(r.NewFailure!.Contains($"row 3 column {col}: SignedDecimalOverflow"),"every duplicate field evaluated before key lookup");Check(r.StorageAfterNormalCleanup.SuccessfulValueRequests==2&&r.ObservationsAfterNormalCleanup.SuccessfulRequests==1,"fallback/prior actual value cleaned");}});
        Test(()=>{var rows=Enumerable.Range(0,30).Select(i=>Row("n"+i,i)).ToArray();var late=Row("N0",1);late[14]="2147483648";var r=Build(Table([..rows,late]));NoOwner(r);Check(r.NewFailure!.Contains("row 32 column 15"),"late duplicate failure not skipped");Check(r.ObservationsAfterNormalCleanup.SuccessfulRequests==30,"all earlier private arrays existed then released");});
        Test(()=>{var invalid=Row("",0);invalid[1]="50000000000";var overlong=(string[])invalid.Clone();overlong[0]=new string('n',64);using var o=Owner(Table(invalid,overlong,Row("ok")));Check(o.Count==1&&o.ImportHistory.SkippedEmpty==1&&o.ImportHistory.SkippedOverlong==1,"only original name guards precede numbers");});
        Test(()=>{var row=Row("pending",7);row[10]="50000000000";row[11]="-99999999999";row[15]="unknown;resource";using var o=Owner(Table(row));Check(o.Count==1,"columns 11,12 and next16 not executed");Check(o.ZeroFallback.CopySourceObservations().All(x=>x==0)&&o.ZeroFallback.New_CopyInitialIntegerObservations().Length==0,"specific zero fallback has no fabricated getter record");Check(ReferenceEquals(o.ZeroFallback,o.Recovered_GetAt5f816a(0xfefefefe).HeldValue),"one actual fallback");});
        Test(()=>{var input=Table(Row("owned",8));var o=Owner(input);Array.Fill(input,(byte)0);var v=o.Recovered_GetByNameAt5f8128(A("owned")).HeldValue;var copy=v.New_CopyInitialIntegerObservations();copy[0]=default;Check(v.New_CopyInitialIntegerObservations()[0].ParsedValue==8,"copy cannot mutate held provenance");var b=v.CopySourceObservations();b[0x44]=0;Check(v.ReadByte(0x44)==8,"owned scalar observation");using var other=Owner(Table(Row("other")));Throws<InvalidOperationException>(()=>other.New_CopyOwnedValue(v));o.Dispose();Check(o.New_ReadObservationAccounting().LivePayloadBytes==0&&o.ReadAccounting().LiveValueLogicalBytes==0,"normal disposal accounts real held resources");var field=typeof(New_NpcTemplateQueryFragment.Value).GetField("integerObservations",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;Check(field.GetValue(v) is null,"released value no longer owns array reference");Throws<ObjectDisposedException>(()=>v.New_CopyInitialIntegerObservations());Throws<ObjectDisposedException>(()=>o.Dispose());Check(copy.Length==12,"caller-owned prior copy survives independently");});
        Test(()=>{var input=Table(Enumerable.Range(0,20).Select(i=>Row("n"+i,i)).ToArray());for(int i=1;i<=21;i++)NoOwner(Build(input,new(20,21*364,i)));for(int i=1;i<=20;i++){var a=Build(input,new(20,21*364,0,i));NoOwner(a);Check(a.ObservationsAfterNormalCleanup.SuccessfulRequests==i,"allocated current array released on index refusal");var b=Build(input,new(20,21*364),new(20*336,i));NoOwner(b);Check(b.ObservationsAfterNormalCleanup.AttemptedRequests==i&&b.ObservationsAfterNormalCleanup.SuccessfulRequests==i-1,"observation failure before publication");}NoOwner(Build(input,new(19,21*364)));NoOwner(Build(input,new(20,21*364-1)));NoOwner(Build(input,new(20,21*364),new(20*336-1)));using var exact=Owner(input,new(20,21*364),new(20*336));Check(exact.New_ReadObservationAccounting().LivePayloadBytes==20*336,"exact independent observation budget");});
        Test(()=>{using var empty=Owner(A("name\n"),new(0,364),new(0));Check(empty.Count==0&&empty.New_ReadObservationAccounting()==default,"zero unique domain only fallback");NoOwner(Build(Table(Row("one")),new(1,728),new(0)));Throws<ArgumentOutOfRangeException>(()=>Build(A("name\n"),new(8193,364)));Throws<ArgumentOutOfRangeException>(()=>Build(A("name\n"),Limits,new(-1)));Throws<ArgumentOutOfRangeException>(()=>Build(A("name\n"),Limits,new(8192*336+1)));Throws<ArgumentOutOfRangeException>(()=>Build(A("name\n"),new(1,728),new(336,2)));Throws<ArgumentNullException>(()=>Build(null!));});
        Test(()=>{var random=new Random(0x5f73e0);for(int k=0;k<240;k++){var row=Row("r"+k);var n=new int[12];for(int i=0;i<12;i++){n[i]=unchecked((int)(uint)random.NextInt64(0,1L<<32));row[Cols[i]-1]=n[i].ToString();}using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A(row[0])).HeldValue,2,A(row[0]),n,Enumerable.Repeat(1,12).ToArray(),Strict());}});
        Test(()=>{byte[] Raw(string prefix){var r=Table(Row("raw",0));int nl=Array.IndexOf(r,(byte)'\n');int start=nl+1+4;var list=r.ToList();list.RemoveAt(start);list.InsertRange(start,[..A(prefix),0xe1]);return list.ToArray();}using var accepted=Owner(Raw("4="));var v=accepted.Recovered_GetByNameAt5f8128(A("raw")).HeldValue;Check(v.ReadByte(0x44)==4&&v.New_CopyInitialIntegerObservations()[0].Route==New_TabIntegerReferenceRoute.NewAsciiDigitEqualsTail,"explicit high-byte equals route retained");foreach(string s in new[]{"+4="," 4=","-4=","4x=","4 ","2147483648="})NoOwner(Build(Raw(s)));using var truncated=Owner(Raw(new string('0',30)+"4="));Check(truncated.New_ReadObservationAccounting().NewCompatibilityReads==0,"high tail outside31 uses strict route");});
        Test(()=>{var raw=Table(Row("same",1),Row("SAME",2));int second=Array.IndexOf(raw,(byte)'\n',Array.IndexOf(raw,(byte)'\n')+1)+1+5;var list=raw.ToList();list.RemoveAt(second);list.InsertRange(second,[52,61,0xe1]);using var o=Owner(list.ToArray(),new(1,728),new(336));Check(o.New_ReadObservationAccounting().NewCompatibilityReads==1&&o.New_ReadObservationAccounting().SuccessfulRequests==1,"duplicate NEW read executed without new observation array");Check(o.Recovered_GetByNameAt5f8128(A("same")).HeldValue.New_CopyInitialIntegerObservations()[0].Route==New_TabIntegerReferenceRoute.ExistingStrictGetter,"duplicate provenance cannot overwrite first retained value");});
        Test(()=>{byte[] b=Table(Row("Legacy",123));foreach(int mode in new[]{0,1,2}){var r=mode==0?New_NpcTemplateQueryFragment.New_ImportNameRowFragment(b,Plain,new(4096,4097*364)):mode==1?New_NpcTemplateQueryFragment.New_ImportNameRowFragment8192(b,Plain,Limits):New_NpcTemplateQueryFragment.New_ImportFirstIntegerFragment8192(b,Plain,Limits);using var o=r.Owner!;Check(!o.TwelveIntegerFragmentAvailable&&o.TwelveIntegerContinuationAddress is null,"old APIs no new fragment mode");Check(o.New_ReadObservationAccounting()==default,"old APIs no observation allocation");var v=o.Recovered_GetByNameAt5f8128(A("legacy")).HeldValue;Check(v.New_CopyInitialIntegerObservations().Length==0&&v.CopySourceObservations().Count(x=>x.HasValue)==(mode==2?69:68),"old knownness unchanged");}});
        if(args.Length!=4)throw new ArgumentException("settings_s.pak, loose npcs.txt, pack output, memory output");
        var package=File.ReadAllBytes(args[0]);Check(Sha(package)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","source package pin");var pack=new Recovered_KapkArchive(package).Read(A("\\settings\\npcs.txt"));File.WriteAllBytes(args[2],pack);
        Test(()=>RealPack(pack));Test(()=>RealLoose(File.ReadAllBytes(args[1])));Test(()=>Memory(pack,args[3]));
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions; actual held twelve-field fragment, explicit NEW getter provenance, full Pack success and full loose refusal cleanup");
    }
    static void RealPack(byte[] input)
    {
        Check(Sha(input)=="2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a","Pack pin");using var owner=Owner(input);Check(owner.Count==3811,"complete actual Pack held key count");var table=new KTabFile(input,Plain);var first=new HashSet<uint>();int eligible=0,newReads=0;
        for(int row=2;row<=table.Recovered_RowCount;row++){
            var name=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(name.Length==0||name.Length>63)continue;eligible++;
            var nums=new int[12];var statuses=new int[12];var routes=Strict();
            for(int i=0;i<12;i++){var cell=table.Recovered_GetString(row,Cols[i],capacity:32);statuses[i]=cell.Status;if(cell.Status==1)(nums[i],routes[i])=Oracle(cell.Recovered_CopyBytes());if(routes[i]==New_TabIntegerReferenceRoute.NewAsciiDigitEqualsTail){newReads++;Check(row==6&&(Cols[i]==3||Cols[i]==4)&&nums[i]==4,"two exact anomaly conversions");}}
            uint key=Recovered_NpcDefinitions.TemplateNameHash(name);if(first.Add(key))Verify(owner.Recovered_GetAt5f816a(key).HeldValue,row,name,nums,statuses,routes);
        }
        Check(eligible==3855&&owner.ImportHistory.DuplicateKeys==44&&newReads==2,"complete Pack row accounting");Check(owner.New_ReadObservationAccounting().SuccessfulRequests==3811&&owner.New_ReadObservationAccounting().LivePayloadBytes==3811*336&&owner.New_ReadObservationAccounting().NewCompatibilityReads==2,"actual owned bounded records");Console.WriteLine($"Full Pack: {owner.Count} held keys; {eligible*12} reads; 2 NEW conversions; 89 known bytes/value; observation payload {3811*336} bytes");
    }
    static void RealLoose(byte[] input)
    {
        Check(Sha(input)=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47","loose pin");var table=new KTabFile(input,Plain);Check(table.Recovered_GetString(4948,5,capacity:32).Recovered_CopyBytes().SequenceEqual(A("50000000000")),"unchanged original HP text");var prior=new HashSet<uint>();for(int row=2;row<4948;row++){var n=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(n.Length>0&&n.Length<=63)prior.Add(Recovered_NpcDefinitions.TemplateNameHash(n));}
        var result=Build(input);NoOwner(result);Check(result.NewFailure=="NEW twelve integers row 4948 column 5: SignedDecimalOverflow; source cell status 1","exact full loose stop");Check(result.StorageAfterNormalCleanup.SuccessfulValueRequests==prior.Count+1&&result.ObservationsAfterNormalCleanup.SuccessfulRequests==prior.Count,"all actual prior values existed and cleaned");Console.WriteLine($"Full loose refusal: row 4948 column 5; {prior.Count} earlier unique values/arrays and fallback released; no returned owner, no HP wrap or row filtering");
        var late=Build(input,Limits,new(8192*336,prior.Count));NoOwner(late);Check(late.NewFailure=="NEW deterministic observation request failure"&&late.ObservationsAfterNormalCleanup.SuccessfulRequests==prior.Count-1,"real table late allocation failure cleanup");
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static New_TemplateIntegerObservation[] ArraySample()=>new New_TemplateIntegerObservation[12];
    static void Memory(byte[] input,string output)
    {
        _=ArraySample();long start=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<1000;i++)GC.KeepAlive(ArraySample());long per=(GC.GetAllocatedBytesForCurrentThread()-start)/1000;Check(per>=336,"actual CLR array includes payload");
        using(var warm=Owner(input)){};GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();long before=GC.GetTotalMemory(true),allocated=GC.GetAllocatedBytesForCurrentThread();var owner=Owner(input);long construction=GC.GetAllocatedBytesForCurrentThread()-allocated;long held=GC.GetTotalMemory(true)-before;var accounting=owner.New_ReadObservationAccounting();var storage=owner.ReadAccounting();owner.Dispose();Check(owner.New_ReadObservationAccounting().LivePayloadBytes==0,"memory measurement cleanup");
        var report=new{runtime=Environment.Version.ToString(),knownValueBytes=89,representedValueBytes=364,uniqueValues=3811,newObservationStructBytes=Unsafe.SizeOf<New_TemplateIntegerObservation>(),newObservationPayloadBytesPerValue=336,measuredClrArrayBytesPerValue=per,sourceLogicalValueBytes=storage.LiveValueLogicalBytes,privateIndexLogicalBytes=storage.PrivateNewIndex.LiveLogicalBytes,newObservationPayloadBytes=accounting.LivePayloadBytes,measuredWholeFactoryAllocatedBytes=construction,measuredWholeHeldManagedDeltaBytes=held,note="CLR measurements include runtime effects, source value bytes and NEW observation payload are separate budgets; no native allocation equivalence or absolute heap bound"};File.WriteAllText(output,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine($"Memory: NEW observation payload {accounting.LivePayloadBytes}; actual 12-entry CLR array {per} bytes; whole factory allocations {construction}; measured held managed delta {held}");GC.KeepAlive(owner);
    }
}
