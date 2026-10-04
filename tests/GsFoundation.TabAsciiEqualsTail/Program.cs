using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.GS;
using Recovered.GS.Configuration;

static class Program
{
    static int assertions,scenarios;
    static readonly Recovered_TableInputForm Plain=Recovered_TableInputForm.ConfirmedPlainBytes;
    static readonly New_TabIntegerReferenceRoute Strict=New_TabIntegerReferenceRoute.ExistingStrictGetter, Tail=New_TabIntegerReferenceRoute.NewAsciiDigitEqualsTail;
    static byte[] A(string s)=>Encoding.ASCII.GetBytes(s);
    static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    static void Check(bool b,string message){assertions++;if(!b)throw new Exception(message);}
    static void Test(Action f){f();scenarios++;}
    static void Throws<T>(Action f)where T:Exception{try{f();}catch(T){assertions++;return;}throw new Exception("Expected "+typeof(T).Name);}
    static KTabFile Cell(byte[] b)=>new(A("header\n").Concat(b).Append((byte)10).ToArray(),Plain);
    static KTabFile Cell(string s)=>Cell(A(s));
    static void Match(KTabFile t,int row,int column,int d,int status,int value,New_TabIntegerReferenceRoute route)
    {var r=t.New_GetIntegerWithAsciiEqualsTail(row,column,d);Check(r.CellStatus==status&&r.Value==value&&r.Route==route,$"Actual {r}, expected {status}/{value}/{route}");}
    static void Reject(Action f,string reason)
    {try{f();}catch(Recovered_TabIntegerDomainException e){Check(e.NewReason==reason&&e.SourceCellStatus==1,"explicit NEW refusal after readable cell");return;}throw new Exception("Expected domain refusal "+reason);}
    static (int Value,New_TabIntegerReferenceRoute Route,string? Error) Oracle(byte[] raw)
    {
        byte[] b=raw.Take(31).ToArray();bool high=b.Any(x=>x>=128);int length=b.Length;
        if(high){int n=0;while(n<b.Length&&b[n]>=48&&b[n]<=57)n++;if(n==0||n==b.Length||b[n]!=61)return(0,Tail,"NonAsciiBuffer");length=n;}
        int p=0;while(p<length&&(b[p]==32||b[p]>=9&&b[p]<=13))p++;
        bool negative=false;if(p<length&&(b[p]==43||b[p]==45)){negative=b[p]==45;p++;}
        BigInteger value=0;while(p<length&&b[p]>=48&&b[p]<=57)value=value*10+b[p++]-48;
        if(negative)value=-value;if(value<int.MinValue||value>int.MaxValue)return(0,high?Tail:Strict,"SignedDecimalOverflow");return((int)value,high?Tail:Strict,null);
    }
    static void Probe(byte[] b)
    {
        var t=Cell(b);var oracle=Oracle(b);
        if(oracle.Error is not null)Reject(()=>t.New_GetIntegerWithAsciiEqualsTail(2,1,77),oracle.Error);
        else Match(t,2,1,77,b.Length==0?-1:1,b.Length==0?77:oracle.Value,oracle.Route);
    }
    static void Main(string[] args)
    {
        Test(()=>{foreach(int d in new[]{int.MinValue,-1,0,1,int.MaxValue}){var t=Cell("");Match(t,2,1,d,-1,d,Strict);Match(t,0,1,d,0,d,Strict);Match(t,2,0,d,0,d,Strict);Match(t,int.MinValue,int.MaxValue,d,0,d,Strict);Match(Cell(" "),2,1,d,1,0,Strict);}});
        Test(()=>{foreach(string s in new[]{"0","-2147483648","2147483647","  -12x","+17=tail","-4=H","0x20","abc","\v\f +19","2147483648","50000000000"}){var t=Cell(s);try{var old=t.Recovered_GetInteger(2,1,8);Match(t,2,1,8,old.Status,old.Value,Strict);}catch(Recovered_TabIntegerDomainException e){Reject(()=>t.New_GetIntegerWithAsciiEqualsTail(2,1,8),e.NewReason);}}});
        Test(()=>{byte[] source=[0x34,0x3d,0x48,0xe1,0x61];var t=Cell(source);Match(t,2,1,88,1,4,Tail);Reject(()=>t.Recovered_GetInteger(2,1,88),"NonAsciiBuffer");Check(t.Recovered_GetString(2,1,capacity:32).Recovered_CopyBytes().SequenceEqual(source),"actual anomalous cell unchanged");});
        Test(()=>{foreach(int value in new[]{0,1,4,255,256,65535,65536,int.MaxValue})foreach(byte high in new byte[]{128,129,161,225,255}){byte[] b=A(value.ToString(System.Globalization.CultureInfo.InvariantCulture)+"=").Concat(new[]{high}).ToArray();Match(Cell(b),2,1,-1,1,value,Tail);}});
        Test(()=>{foreach(string prefix in new[]{"","="," 4=","+4=","-4=","\v4=","\f4=","4 =","4x=","4.0=","4,=","4;=","4/","0x4=","++4="}){byte[] b=A(prefix).Append((byte)225).ToArray();Reject(()=>Cell(b).New_GetIntegerWithAsciiEqualsTail(2,1,0),"NonAsciiBuffer");}});
        Test(()=>{for(int x=128;x<=255;x++){byte high=(byte)x;Match(Cell(new byte[]{52,61,high}),2,1,0,1,4,Tail);Reject(()=>Cell(new byte[]{high,52,61}).New_GetIntegerWithAsciiEqualsTail(2,1,0),"NonAsciiBuffer");Reject(()=>Cell(new byte[]{52,high,61}).New_GetIntegerWithAsciiEqualsTail(2,1,0),"NonAsciiBuffer");}});
        Test(()=>{foreach(byte terminator in A(" !\"#$%&'()*+,-./:;<>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~")){var b=new byte[]{52,terminator,225};Reject(()=>Cell(b).New_GetIntegerWithAsciiEqualsTail(2,1,0),"NonAsciiBuffer");}});
        Test(()=>{
            Match(Cell(A(new string('0',29)+"=").Append((byte)255).ToArray()),2,1,17,1,0,Tail);
            Match(Cell(A(new string('0',30)+"=").Append((byte)255).ToArray()),2,1,17,1,0,Strict);
            Match(Cell(A(new string('0',31)+"=").Append((byte)255).ToArray()),2,1,17,1,0,Strict);
            Match(Cell(A("4="+new string('X',28)).Append((byte)255).ToArray()),2,1,17,1,4,Tail);
            Match(Cell(A("4="+new string('X',29)).Append((byte)255).ToArray()),2,1,17,1,4,Strict);
            Reject(()=>Cell(A(new string('9',29)+"=").Append((byte)255).ToArray()).New_GetIntegerWithAsciiEqualsTail(2,1,17),"SignedDecimalOverflow");
        });
        Test(()=>{foreach(string text in new[]{"2147483648","50000000000","99999999999999999999999999999"}){Reject(()=>Cell(A(text+"=").Append((byte)225).ToArray()).New_GetIntegerWithAsciiEqualsTail(2,1,0),"SignedDecimalOverflow");Reject(()=>Cell(text).New_GetIntegerWithAsciiEqualsTail(2,1,0),"SignedDecimalOverflow");}Match(Cell(A("000000000000000000000000004=").Append((byte)225).ToArray()),2,1,0,1,4,Tail);});
        Test(()=>{var random=new Random(6238498);byte[] alphabet=A(" 0123456789=+-abc.,;").Concat(new byte[]{11,12,128,161,225,255}).ToArray();for(int k=0;k<10000;k++){byte[] b=Enumerable.Range(0,random.Next(1,80)).Select(_=>alphabet[random.Next(alphabet.Length)]).ToArray();Probe(b);}});
        Test(()=>{var random=new Random(500000);for(int k=0;k<3000;k++){long n=random.NextInt64(0,50000000001);string text=n.ToString(System.Globalization.CultureInfo.InvariantCulture);var suffix=Enumerable.Range(0,random.Next(1,20)).Select(_=>(byte)random.Next(128,256)).ToArray();Probe(A(text+"=").Concat(suffix).ToArray());}});
        Test(()=>{byte[] b=A("head\n4=").Concat(new byte[]{225,97,10}).ToArray();var t=new KTabFile(b,Plain);Array.Fill(b,(byte)'X');var copy=t.Recovered_GetString(2,1).Recovered_CopyBytes();Array.Fill(copy,(byte)'9');for(int i=0;i<10;i++)Match(t,2,1,i,1,4,Tail);Reject(()=>t.Recovered_GetInteger(2,1,1),"NonAsciiBuffer");var results=new System.Collections.Concurrent.ConcurrentQueue<New_TabReferenceIntegerResult>();Parallel.For(0,1000,i=>results.Enqueue(t.New_GetIntegerWithAsciiEqualsTail(2,1,i)));Check(results.All(x=>x.CellStatus==1&&x.Value==4&&x.Route==Tail),"immutable concurrent observations");});
        Test(()=>{var t=new KTabFile(A("a\tb\n1\n\t2\n"),Plain);foreach(int r in new[]{int.MinValue,-1,0,1,2,3,4,int.MaxValue})foreach(int c in new[]{int.MinValue,-1,0,1,2,3,int.MaxValue}){var old=t.Recovered_GetInteger(r,c,int.MinValue);Match(t,r,c,int.MinValue,old.Status,old.Value,Strict);}});
        Test(()=>{var method=typeof(KTabFile).GetMethod(nameof(KTabFile.New_GetIntegerWithAsciiEqualsTail))!;Check(method.ReturnType==typeof(New_TabReferenceIntegerResult)&&method.GetParameters().All(x=>!x.IsOptional),"typed NEW result and required caller default");Check(typeof(New_TabReferenceIntegerResult).IsValueType,"owned value result");Check(!typeof(New_TabReferenceIntegerResult).GetProperties().Any(x=>x.Name.Contains("Native")||x.Name.Contains("Ready")),"no native readiness marker");});
        if(args.Length!=3)throw new ArgumentException("settings_s.pak, loose npcs.txt, pack output required");
        byte[] pak=File.ReadAllBytes(args[0]);Check(Sha(pak)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original pack pin");byte[] pack=new Recovered_KapkArchive(pak).Read(A("\\settings\\npcs.txt"));File.WriteAllBytes(args[2],pack);
        Test(()=>Real(pack,"2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a",true));
        Test(()=>Real(File.ReadAllBytes(args[1]),"914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47",false));
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions; explicit NEW digits-equals-tail route, old strict getter unchanged; no overflow/HP policy");
    }
    static void Real(byte[] raw,string sha,bool pack)
    {
        Check(Sha(raw)==sha,"plain source hash");var table=new KTabFile(raw,Plain);int routes=0,refusals=0,calls=0;int[] columns=[2,3,4,5,6,7,8,9,10,13,14,15];
        for(int row=2;row<=table.Recovered_RowCount;row++){
            byte[] name=table.Recovered_GetString(row,1,capacity:128).Recovered_CopyBytes();if(name.Length==0||name.Length>63)continue;
            foreach(int c in columns){calls++;var cell=table.Recovered_GetString(row,c,capacity:32);byte[] b=cell.Recovered_CopyBytes();var o=Oracle(b);
                if(o.Error is not null){refusals++;Reject(()=>table.New_GetIntegerWithAsciiEqualsTail(row,c,71),o.Error);Check(!pack&&row==4948&&c==5&&b.SequenceEqual(A("50000000000")),"exact retained loose overflow");Reject(()=>table.Recovered_GetInteger(row,c,71),"SignedDecimalOverflow");continue;}
                Match(table,row,c,71,cell.Status,cell.Status==1?o.Value:71,o.Route);
                if(o.Route==Tail){routes++;Check(pack&&row==6&&(c==3||c==4)&&b.SequenceEqual(new byte[]{52,61,72,225,97}),"only real anomaly takes compatibility route");Reject(()=>table.Recovered_GetInteger(row,c,71),"NonAsciiBuffer");}
                else{var old=table.Recovered_GetInteger(row,c,71);Check(old.Status==cell.Status&&old.Value==(cell.Status==1?o.Value:71),"real legacy results unchanged");}
            }
        }
        Check(routes==(pack?2:0)&&refusals==(pack?0:1),"complete source routing counts");
        Console.WriteLine($"Real {sha[..12]}: {calls} eligible diagnostic calls; {routes} explicit NEW compatibility conversions, {refusals} retained domain refusals; source bytes unchanged; no template import added");
    }
}
