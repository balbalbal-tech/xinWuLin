using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Recovered.GS.Configuration;

static class Program
{
    static int checks,scenarios;
    static readonly Recovered_TableInputForm Plain=Recovered_TableInputForm.ConfirmedPlainBytes;
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Check(bool b,string s){checks++;if(!b)throw new Exception(s);}
    static void Test(Action f){f();scenarios++;}
    static void Throws<T>(Action f)where T:Exception{try{f();}catch(T){checks++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static KTabFile Cell(string s)=>new(A("header\tother\n"+s+"\t7\n"),Plain);
    static void Match(KTabFile t,int row,int col,int def,int status,int value){var r=t.Recovered_GetInteger(row,col,def);Check(r.Status==status&&r.Value==value,$"r{row}/c{col}: ({r.Status},{r.Value}) != ({status},{value})");}
    static Recovered_TabIntegerDomainException Refusal(Action f,string reason)
    {
        try{f();}catch(Recovered_TabIntegerDomainException e){Check(e.SourceCellStatus==1&&e.NewReason==reason,"source success separate from NEW refusal");return e;}
        throw new Exception("Expected domain refusal");
    }
    static int ParseOracle(byte[] cell)
    {
        byte[] b=cell.Take(31).ToArray();if(b.Any(x=>x>=128))throw new NotSupportedException();
        int p=0;while(p<b.Length&&(b[p]==32||b[p]>=9&&b[p]<=13))p++;
        bool negative=false;if(p<b.Length&&(b[p]==43||b[p]==45)){negative=b[p]==45;p++;}
        BigInteger result=0;while(p<b.Length&&b[p]>=48&&b[p]<=57){result=result*10+(b[p]-48);p++;}
        if(negative)result=-result;if(result<int.MinValue||result>int.MaxValue)throw new OverflowException();return(int)result;
    }
    static void Main(string[] args)
    {
        Test(()=>{var t=Cell("");foreach(int def in new[]{int.MinValue,-1,0,1,int.MaxValue}){
            Match(t,2,1,def,-1,def);Match(t,0,1,def,0,def);Match(t,2,0,def,0,def);Match(t,3,1,def,0,def);Match(t,1,3,def,0,def);
            Match(Cell("   "),2,1,def,1,0);Match(Cell("xyz"),2,1,def,1,0);
        }});
        Test(()=>{foreach(var(s,n)in new (string,int)[]{("0",0),("-0",0),("+0",0),("-2147483648",int.MinValue),("2147483647",int.MaxValue),("\v\f  +0042end",42),("1.75",1),("0x20",0),("--1",0),("+",0),("-",0),("7-2",7),("\u007f42",0)})Match(Cell(s),2,1,987654,1,n);});
        Test(()=>{foreach(string s in new[]{"2147483648","-2147483649","999999999999999999999999999999999"}){
            var t=Cell(s);Check(t.Recovered_GetString(2,1,capacity:32).Status==1,"original cell readable");var e=Refusal(()=>t.Recovered_GetInteger(2,1,17),"SignedDecimalOverflow");Check(e.InnerException is ArgumentException,"defined-parser refusal cause");
        }});
        Test(()=>{Match(Cell(new string(' ',30)+"7"),2,1,-1,1,7);Match(Cell(new string(' ',31)+"7"),2,1,-1,1,0);Match(Cell(new string('0',30)+"9"),2,1,-1,1,9);Match(Cell(new string('0',31)+"9"),2,1,-1,1,0);});
        Test(()=>{
            foreach(int offset in new[]{0,1,15,30}){
                var b=A("header\n"+new string(' ',offset)).Concat(new byte[]{0x80,10}).ToArray();var t=new KTabFile(b,Plain);
                Refusal(()=>t.Recovered_GetInteger(2,1,9),"NonAsciiBuffer");Check(t.Recovered_GetString(2,1,capacity:32).Status==1,"NEW high byte rejection not read failure");
            }
            var tail=A("header\n123"+new string(' ',28)).Concat(new byte[]{0xff,10}).ToArray();Match(new(tail,Plain),2,1,-1,1,123);
            var early=A("header\n123"+new string(' ',27)).Concat(new byte[]{0xff,10}).ToArray();Refusal(()=>new KTabFile(early,Plain).Recovered_GetInteger(2,1,-1),"NonAsciiBuffer");
        });
        Test(()=>{
            var t=new KTabFile(A("1\t2\n3\n\t4\n"),Plain);
            foreach(int row in new[]{int.MinValue,int.MinValue+1,-100,-1,0,1,2,3,4,int.MaxValue-1,int.MaxValue})
            foreach(int col in new[]{int.MinValue,int.MinValue+1,-100,-1,0,1,2,3,int.MaxValue-1,int.MaxValue}){
                int rawRow=unchecked(row-1),rawCol=unchecked(col-1);int status=(rawRow<0||rawRow>=3||rawCol<0||rawCol>=2)?0:(row==2&&col==2||row==3&&col==1)?-1:1;
                int value=status==1?(row==1?col:row==2?3:4):int.MinValue;
                Match(t,row,col,int.MinValue,status,value);
            }
        });
        Test(()=>{
            var random=new Random(71231);var t=Cell("-123");
            for(int i=0;i<20000;i++){
                int row=unchecked((int)(uint)random.NextInt64(0,1L<<32)),col=unchecked((int)(uint)random.NextInt64(0,1L<<32));
                int r=unchecked(row-1),c=unchecked(col-1);if(r>=0&&r<2&&c>=0&&c<2)continue;
                Match(t,row,col,i,0,i);
            }
        });
        Test(()=>{
            var t=new KTabFile(A("a\tb\tc\n5\n6\t\n"),Plain);Match(t,2,2,9,-1,9);Match(t,2,3,10,-1,10);Match(t,3,2,11,-1,11);Match(t,3,3,12,-1,12);
            Match(new KTabFile(A("123\t"),Plain),1,2,44,0,44);Match(new KTabFile(A("123\t\n"),Plain),1,2,44,-1,44);
            Match(new KTabFile([],Plain),1,1,91,0,91);
        });
        Test(()=>{
            var random=new Random(3167);string alphabet="  \v\f+-0123456789abcXYZ._/!";
            for(int i=0;i<10000;i++){
                int n=random.Next(1,80);var b=A(new string(Enumerable.Range(0,n).Select(_=>alphabet[random.Next(alphabet.Length)]).ToArray()));var t=new KTabFile(A("h\n").Concat(b).Append((byte)10).ToArray(),Plain);
                try{int value=ParseOracle(b);Match(t,2,1,141,1,value);}catch(OverflowException){Refusal(()=>t.Recovered_GetInteger(2,1,141),"SignedDecimalOverflow");}
            }
        });
        Test(()=>{
            var t=Cell("2147483648");Refusal(()=>t.Recovered_GetInteger(2,1,77),"SignedDecimalOverflow");
            Check(t.Recovered_GetString(2,1,capacity:32).Recovered_CopyBytes().SequenceEqual(A("2147483648")),"rejection never mutates table");Match(t,2,2,9,1,7);
        });
        Test(()=>{
            byte[] raw=A("a\tb\n42\t-7\n");var t=new KTabFile(raw,Plain);Array.Fill(raw,(byte)'X');var b=t.Recovered_GetString(2,1).Recovered_CopyBytes();Array.Fill(b,(byte)'9');
            Match(t,2,1,-1,1,42);Match(t,2,2,0,1,-7);var failures=new System.Collections.Concurrent.ConcurrentQueue<string>();
            Parallel.For(0,1000,i=>{var r=t.Recovered_GetInteger(2,i%2+1,i);if(r.Status!=1||r.Value!=(i%2==0?42:-7))failures.Enqueue("bad");});Check(failures.IsEmpty,"concurrent immutable reads");
        });
        Test(()=>{var method=typeof(KTabFile).GetMethod(nameof(KTabFile.Recovered_GetInteger))!;Check(method.ReturnType==typeof(Recovered_IntegerResult)&&method.GetParameters().All(p=>!p.IsOptional),"explicit caller default and value result");Check(typeof(Recovered_IntegerResult).IsValueType,"owned result has no mutable output pointer");});
        if(args.Length!=2)throw new ArgumentException("Pinned settings_s.pak and loose npcs.txt required");
        var pakBytes=File.ReadAllBytes(args[0]);Check(Sha(pakBytes)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package pin");
        var pack=new Recovered_KapkArchive(pakBytes).Read(A("\\settings\\npcs.txt"));
        Test(()=>Real(pack,"2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a"));
        Test(()=>Real(File.ReadAllBytes(args[1]),"914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47"));
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} assertions; exact Tab statuses, ASCII defined numeric domain; no NPC-field assignment");
    }
    static void Real(byte[] input,string sha)
    {
        Check(Sha(input)==sha,"original table pin");var t=new KTabFile(input,Plain);
        // Independent physical-line/field extraction for these pinned CRLF/LF inputs.
        var lines=input.Split((byte)10);if(lines.Count>0&&lines[^1].Length==0)lines.RemoveAt(lines.Count-1);
        Check(lines.Count==t.Recovered_RowCount,"real line count");int parsed=0,empty=0,refused=0,eligibleParsed=0,eligibleEmpty=0,eligibleRefused=0;var refusedRows=new List<int>();
        for(int r=1;r<lines.Count;r++){
            var line=lines[r];if(line.Length>0&&line[^1]==13)line=line[..^1];var cells=line.Split((byte)9);byte[] cell=cells.Count>1?cells[1]:[];
            bool eligible=cells[0].Length>0&&Math.Min(cells[0].Length,127)<=63;
            int status=cell.Length==0?-1:1;
            try{int value=status==1?ParseOracle(cell):-1729;Match(t,r+1,2,-1729,status,value);if(status==1){parsed++;if(eligible)eligibleParsed++;}else{empty++;if(eligible)eligibleEmpty++;}}
            catch(NotSupportedException){Refusal(()=>t.Recovered_GetInteger(r+1,2,-1729),"NonAsciiBuffer");Check(t.Recovered_GetString(r+1,2,capacity:32).Status==1,"real readable non-ASCII cell");refused++;if(eligible)eligibleRefused++;refusedRows.Add(r+1);}
            catch(OverflowException){Refusal(()=>t.Recovered_GetInteger(r+1,2,-1729),"SignedDecimalOverflow");Check(t.Recovered_GetString(r+1,2,capacity:32).Status==1,"real readable overflow cell");refused++;if(eligible)eligibleRefused++;refusedRows.Add(r+1);}
        }
        Console.WriteLine($"Real {sha[..12]}: {parsed} nonempty column-2 calls, {empty} empty/default calls, {refused} explicit domain refusals (rows {string.Join(',',refusedRows)}); all source rows covered");
        Console.WriteLine($"Name-filter-qualified rows: {eligibleParsed} successful, {eligibleEmpty} default, {eligibleRefused} domain refusals; these are column-2 getter calls only, not complete loader");
        Check(eligibleRefused==0,"these pinned name-qualified column2 rows all lie within supported numeric domain");
    }
    static List<byte[]> Split(this byte[] b,byte delimiter){var result=new List<byte[]>();int start=0;for(int i=0;i<b.Length;i++)if(b[i]==delimiter){result.Add(b[start..i]);start=i+1;}result.Add(b[start..]);return result;}
}
