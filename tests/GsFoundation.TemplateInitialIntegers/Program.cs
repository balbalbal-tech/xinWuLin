using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;

static class Program
{
    static int assertions, scenarios;
    static readonly int[] Columns=[2,3,4,5,6,7,8,9,10,13,14,15];
    static readonly int[] Offsets=[0x44,0x4c,0x4d,0x48,0x4e,0x4f,0x50,0x51,0x54,0x60,0x62,0x64];
    static readonly int[] Widths=[1,1,1,4,1,1,1,1,4,2,2,2];
    static readonly Recovered_TableInputForm Plain=Recovered_TableInputForm.ConfirmedPlainBytes;
    static readonly New_TemplateQueryLimits Limits=new(8192,8193*364);
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Check(bool b,string msg){assertions++;if(!b)throw new Exception(msg);}
    static void Test(Action f){f();scenarios++;}
    static void Throws<T>(Action f)where T:Exception{try{f();}catch(T){assertions++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static byte[] Table(params string[][] rows)=>A(string.Join('\t',Enumerable.Range(1,16).Select(i=>"c"+i))+"\n"+string.Join("\n",rows.Select(r=>string.Join('\t',r)))+"\n");
    static string[] Row(string name,int n=0){var r=Enumerable.Repeat(n.ToString(System.Globalization.CultureInfo.InvariantCulture),16).ToArray();r[0]=name;return r;}
    static New_TemplateQueryBuildResult Build(byte[] b,New_TemplateQueryLimits? l=null)=>New_NpcTemplateQueryFragment.New_ImportFirstIntegerFragment8192(b,Plain,l??Limits);
    static New_NpcTemplateQueryFragment Owner(byte[] b,New_TemplateQueryLimits? l=null){var r=Build(b,l);Check(r.Owner is not null,r.NewFailure??"owner missing");return r.Owner!;}
    static int Oracle(byte[] original)
    {
        var b=original.Take(31).ToArray();if(b.Any(x=>x>=128))throw new NotSupportedException();int p=0;while(p<b.Length&&(b[p]==32||b[p]>=9&&b[p]<=13))p++;
        bool neg=false;if(p<b.Length&&(b[p]==43||b[p]==45)){neg=b[p]==45;p++;}BigInteger n=0;while(p<b.Length&&b[p]>=48&&b[p]<=57)n=n*10+b[p++]-48;
        if(neg)n=-n;if(n<int.MinValue||n>int.MaxValue)throw new OverflowException();return(int)n;
    }
    static void Verify(New_NpcTemplateQueryFragment.Value v,int[] numbers,int row,string name)
    {
        var b=v.CopySourceObservations();Check(b.Count(x=>x.HasValue)==69,"exact 69 known bytes, not temp memset");Check(v.RequireKnownDword(0)==row,"actual first row");Check(v.CopyNameBytes().SequenceEqual(A(name)),"name");
        var known=Enumerable.Range(0,68).ToHashSet();for(int i=0;i<1;i++)for(int j=0;j<Widths[i];j++){
            known.Add(Offsets[i]+j);Check(b[Offsets[i]+j]==unchecked((byte)((uint)numbers[i]>>(8*j))),"source low-width store");}
        for(int i=0;i<364;i++)Check(b[i].HasValue==known.Contains(i),"knowledge mask");
        Check(v.ReadDword(0x44).Known==false,"byte field never padded to dword zero");Throws<NotSupportedException>(()=>v.RequireKnownDword(0x68));
    }
    static void NoPublished(New_TemplateQueryBuildResult r){Check(r.Owner is null&&r.NewFailure is not null,"failure no owner");Check(r.AccountingAfterNormalCleanup.LiveValueLogicalBytes==0,"all held values released");Check(r.AccountingAfterNormalCleanup.PrivateNewIndex.LiveLogicalBytes==0,"all index nodes released");}
    static void Main(string[] args)
    {
        Test(()=>{var values=new[]{int.MinValue,int.MaxValue,-1,0,255,256,65535,65536,-12345,32768,-65537,2147483647};var row=Row("Alpha");for(int i=0;i<12;i++)row[Columns[i]-1]=values[i].ToString();using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A("alpha")).HeldValue,values,2,"Alpha");Check(o.FirstIntegerFieldAvailable&&o.FirstIntegerContinuationAddress==0x5f7122,"explicit boundary");Check(!o.OriginalLoaderCompleted&&!o.FullTemplateFieldsAvailable&&!o.OriginalGlobalStartupCompleted,"partial only");});
        Test(()=>{using var o=Owner(A("name\nShort\n"));Verify(o.Recovered_GetByNameAt5f8128(A("short")).HeldValue,new int[12],2,"Short");});
        Test(()=>{var r=Row("Blank");foreach(int c in Columns)r[c-1]="";using var o=Owner(Table(r));Verify(o.Recovered_GetByNameAt5f8128(A("blank")).HeldValue,new int[12],2,"Blank");});
        Test(()=>{var r=Row("Space");string[] cells=["  ","word","0x80","-2147483648","+17x","1.25","-0","+",new string('0',30)+"9",new string(' ',31)+"7","-65537","65536"];for(int i=0;i<12;i++)r[Columns[i]-1]=cells[i];using var o=Owner(Table(r));Verify(o.Recovered_GetByNameAt5f8128(A("space")).HeldValue,cells.Select(s=>Oracle(A(s))).ToArray(),2,"Space");});
        Test(()=>{var a=Row("Same",17);var b=Row("sAME",99);using var o=Owner(Table(a,b));Check(o.Count==1&&o.ImportHistory.DuplicateKeys==1,"first key retained");var v=o.Recovered_GetByNameAt5f8128(A("same")).HeldValue;Verify(v,Enumerable.Repeat(17,12).ToArray(),2,"Same");Check(ReferenceEquals(v,o.Recovered_GetByNameAt5f8128(A("SAME")).HeldValue),"same held object");});
        Test(()=>{foreach(int c in new[]{2}){var a=Row("same",1);var b=Row("same",2);b[c-1]="2147483648";var r=Build(Table(a,b));NoPublished(r);Check(r.NewFailure!.Contains($"row 3 column {c}: SignedDecimalOverflow"),"duplicates still execute numeric prefix");Check(r.AccountingAfterNormalCleanup.SuccessfulValueRequests==2,"fallback and first value only");}});
        Test(()=>{var r=Row("Bad");r[1]="2147483648";NoPublished(Build(Table(r)));var first=Row("Order",7);foreach(int c in Columns.Skip(1))first[c-1]="50000000000";using var o=Owner(Table(first));Check(o.Recovered_GetByNameAt5f8128(A("order")).HeldValue.ReadByte(0x44)==7,"later columns remain unexecuted, not guessed or clamped");});
        Test(()=>{var bad=Row("",1);bad[1]="2147483648";var longName=(string[])bad.Clone();longName[0]=new string('N',64);using var o=Owner(Table(bad,longName,Row("ok",3)));Check(o.Count==1&&o.ImportHistory.SkippedEmpty==1&&o.ImportHistory.SkippedOverlong==1,"source name guards precede numbers");});
        Test(()=>{var r=Row("OpaqueTail",5);r[10]="2147483648";r[11]="-2147483649";r[15]="nonempty;string";using var o=Owner(Table(r));Verify(o.Recovered_GetByNameAt5f8128(A("opaquetail")).HeldValue,Enumerable.Repeat(5,12).ToArray(),2,"OpaqueTail");Check(o.Recovered_GetByNameAt5f8128(A("missing")).HeldValue.CopySourceObservations().All(x=>x==0),"specific source fallback remains all zero");Check(ReferenceEquals(o.ZeroFallback,o.Recovered_GetAt5f816a(0xfefefefe).HeldValue),"same fallback");});
        Test(()=>{byte[] b=Table(Row("Immutable",7));var o=Owner(b);Array.Fill(b,(byte)0);var v=o.Recovered_GetByNameAt5f8128(A("immutable")).HeldValue;var bytes=v.CopySourceObservations();bytes[0x44]=99;Check(v.ReadByte(0x44)==7,"owned output");using var another=Owner(Table(Row("other")));Throws<InvalidOperationException>(()=>another.New_CopyOwnedValue(v));o.Dispose();Throws<ObjectDisposedException>(()=>v.ReadByte(0x44));Throws<ObjectDisposedException>(()=>o.Dispose());});
        Test(()=>{var b=Table(Row("bad",0));int at=Array.IndexOf(b,(byte)'\n')+1+4;b[at]=0x80;var r=Build(b);NoPublished(r);Check(r.NewFailure!.Contains("row 2 column 2: NonAsciiBuffer; source cell status 1"),"NEW domain not source getter failure");});
        Test(()=>{var b=Table(Enumerable.Range(0,8).Select(i=>Row("a"+i,i)).ToArray());for(int i=1;i<=9;i++)NoPublished(Build(b,new(8,9*364,i)));for(int i=1;i<=8;i++)NoPublished(Build(b,new(8,9*364,0,i)));NoPublished(Build(b,new(7,9*364)));NoPublished(Build(b,new(8,9*364-1)));using var ok=Owner(b,new(8,9*364));Check(ok.Count==8,"exact logical budget");});
        Test(()=>{var random=new Random(7114);for(int n=0;n<200;n++){var row=Row("Random"+n);var nums=new int[12];for(int i=0;i<12;i++){nums[i]=unchecked((int)(uint)random.NextInt64(0,1L<<32));row[Columns[i]-1]=nums[i].ToString();}using var o=Owner(Table(row));Verify(o.Recovered_GetByNameAt5f8128(A(row[0])).HeldValue,nums,2,row[0]);}});
        Test(()=>{byte[] b=Table(Row("Legacy",123));foreach(bool wide in new[]{false,true}){var r=wide?New_NpcTemplateQueryFragment.New_ImportNameRowFragment8192(b,Plain,Limits):New_NpcTemplateQueryFragment.New_ImportNameRowFragment(b,Plain,new(4096,4097*364));using var o=r.Owner!;Check(!o.FirstIntegerFieldAvailable&&o.FirstIntegerContinuationAddress is null,"legacy mode unchanged");Check(o.Recovered_GetByNameAt5f8128(A("legacy")).HeldValue.CopySourceObservations().Count(x=>x.HasValue)==68,"legacy unknown bytes preserved");}});
        Test(()=>{foreach(int n in new[]{int.MinValue,-65537,-257,-256,-255,-1,0,1,127,128,255,256,257,65535,65536,int.MaxValue}){using var o=Owner(Table(Row("Boundary",n)));var v=o.Recovered_GetByNameAt5f8128(A("boundary")).HeldValue;Check(v.ReadByte(0x44)==unchecked((byte)n),"all low-byte boundaries without game-range clamp");Check(v.ReadByte(0x45) is null,"adjacent padding unknown");}});
        if(args.Length!=3)throw new ArgumentException("settings_s.pak, loose npcs.txt, and pack output required");
        byte[] pak=File.ReadAllBytes(args[0]);Check(Sha(pak)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","package source hash");var pack=new Recovered_KapkArchive(pak).Read(A("\\settings\\npcs.txt"));File.WriteAllBytes(args[2],pack);
        Test(()=>Real(pack,"2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a",3811));
        Test(()=>Real(File.ReadAllBytes(args[1]),"914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47",4672));
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions; held first-integer fragment, no complete loader/template readiness");
    }
    static void Real(byte[] input,string hash,int expectedCount)
    {
        Check(Sha(input)==hash,"real plain source pin");using var o=Owner(input);Check(o.Count==expectedCount,"complete real table actual held key count");
        bool pack=expectedCount==3811;var table=new KTabFile(input,Plain);var first=new HashSet<uint>();int eligible=0,defaults=0,refusals=0,firstDefaults=0;
        for(int row=2;row<=table.Recovered_RowCount;row++){
            var name=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(name.Length==0||name.Length>63)continue;eligible++;
            var nums=new int[12];
            // These direct diagnostic getter calls cover the later inventory,
            // independently of the production factory, which executes column 2 only.
            for(int i=0;i<12;i++){
                var cell=table.Recovered_GetString(row,Columns[i],capacity:32);
                try{
                    nums[i]=cell.Status==1?Oracle(cell.Recovered_CopyBytes()):0;if(cell.Status!=1){defaults++;if(i==0)firstDefaults++;}
                    var actual=table.Recovered_GetInteger(row,Columns[i],0);Check(actual.Status==cell.Status&&actual.Value==nums[i],"actual table diagnostic getter call");
                }catch(NotSupportedException){refusals++;Throws<Recovered_TabIntegerDomainException>(()=>table.Recovered_GetInteger(row,Columns[i],0));Check(pack&&row==6&&(Columns[i]==3||Columns[i]==4),"exact Pack strict-ASCII diagnostic refusal");}
                catch(OverflowException){refusals++;Throws<Recovered_TabIntegerDomainException>(()=>table.Recovered_GetInteger(row,Columns[i],0));Check(!pack&&row==4948&&Columns[i]==5,"exact loose signed32 diagnostic refusal");Check(cell.Recovered_CopyBytes().SequenceEqual(A("50000000000")),"unmodified original numeric text");}
            }
            uint key=Recovered_NpcDefinitions.TemplateNameHash(name);var v=o.Recovered_GetAt5f816a(key).HeldValue;if(!first.Add(key))continue;
            Check(v.RequireKnownDword(0)==row,"real first row survives collision");Check(v.CopyNameBytes().SequenceEqual(name),"original name bytes");var b=v.CopySourceObservations();Check(b.Count(x=>x.HasValue)==69,"real first-field known mask");Check(b[0x44]==unchecked((byte)nums[0]),"real column2 byte");
            for(int offset=0x45;offset<364;offset++)Check(b[offset] is null,"every remaining byte remains unmodeled, even later numeric zeros");
        }
        Check(refusals==(pack?2:1),"complete diagnostic domain count");Check(eligible==o.ImportHistory.AcceptedNameRows,"all eligible rows parsed");
        Console.WriteLine($"Real {hash[..12]}: complete {o.Count}-key first-integer import succeeded; {eligible} column2 calls, {firstDefaults} defaults; separate twelve-column inventory checked {eligible*12} calls, {defaults} defaults, {refusals} explicit NEW-domain refusals");
    }
}
