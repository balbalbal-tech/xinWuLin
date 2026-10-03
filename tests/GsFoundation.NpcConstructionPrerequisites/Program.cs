using System.Text.Json;
using Jianxia2.Server.GS.Actors;
internal static class Program
{
    private static long assertions;
    private static readonly int[] MainWords=[0xa0,0xa4,0xb4,0xa8,0xac,0xb0];
    private static void Check(bool x,string m){assertions++;if(!x)throw new Exception(m);}
    private static void Throws<T>(Action run) where T:Exception {try{run();}catch(T){assertions++;return;}throw new Exception("Expected "+typeof(T).Name);}
    private static byte?[] Known(byte b)=>Enumerable.Repeat<byte?>(b,0xbd).ToArray();
    private static void ZeroWord(byte?[] b,int o){for(int i=0;i<4;i++)b[o+i]=0;}
    private static void MainOracle(byte?[] b){b[0]=0;b[0x50]=0;foreach(var o in MainWords)ZeroWord(b,o);}
    private static void StateOracle(byte?[] b){ZeroWord(b,0xb8);b[0xbc]=0;}
    private static void Same(Recovered_NpcChild1058 s,byte?[] expected)
    {var actual=s.Recovered_CopyByteObservations();Check(actual.Length==189,"extent");for(int i=0;i<189;i++)Check(actual[i]==expected[i],"byte oracle");}
    private static void Main()
    {
        var tests=new(string,Action)[]{("ELF contract and no broad completion",Evidence),("Default constructor retains unknown tails",UnknownTails),
        ("Known buffer tails are preserved",KnownTails),("Constructor exact call ordering result",Constructor),
        ("Reuse reset does not reset state bytes",Reuse),("State reset does not reset other fields",StateOnly),
        ("Mixed knownness and DWORD assembly",Partial),("Input/output ownership",Ownership),
        ("Bounds and invalid extents",Bounds),("Repeated reset and commuting independent write sets",Repeat),
        ("Independent instances",Isolation),("Seeded byte-level oracle",Fuzz)};
        foreach(var(n,f)in tests){f();Console.WriteLine("PASS "+n);}Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"npc-construction-prerequisites-contract.json")));var r=d.RootElement;
        Check(r.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","pin");
        var c=r.GetProperty("child1058");Check(c.GetProperty("completePureClosureImplemented").GetBoolean(),"complete closure");
        Check(c.GetProperty("externalCalls").GetArrayLength()==0,"no external calls");Check(c.GetProperty("uniqueConstructorWrittenBytes").GetInt32()==31,"31 written bytes");
        Check(c.GetProperty("resetAt5f086c")[4].GetProperty("offset").GetInt32()==0xb4,"b4 before a8");
        Check(c.GetProperty("laterNpcResetCall").GetProperty("target").GetInt32()==0x5f086c,"later reuse target");
        Check(r.GetProperty("npcChildConstructionOrder").GetArrayLength()==9,"nine children");
        foreach(var b in r.GetProperty("boundaries").EnumerateObject())Check(!b.Value.GetBoolean(),b.Name);
    }
    private static void UnknownTails()
    {
        var c=Recovered_NpcChild1058.Recovered_ConstructAt5f0830();var b=c.Recovered_CopyByteObservations();
        Check(b.Count(x=>x.HasValue)==31,"only 31 known bytes");Check(b[0]==0 && b[0x50]==0 && b[0xbc]==0,"three source byte stores");
        for(int i=1;i<0x50;i++)Check(b[i] is null,"first tail unknown");for(int i=0x51;i<0xa0;i++)Check(b[i] is null,"second tail unknown");
        foreach(var o in new[]{0xa0,0xa4,0xa8,0xac,0xb0,0xb4,0xb8})Check(c.Recovered_ReadDword(o)==0,"seven known dwords");
    }
    private static void KnownTails()
    {
        var b=Known(0xa5);var c=Recovered_NpcChild1058.Recovered_ConstructAt5f0830(b);var expected=(byte?[])b.Clone();MainOracle(expected);StateOracle(expected);Same(c,expected);
        Check(c.Recovered_ReadByte(0x4f)==0xa5 && c.Recovered_ReadByte(0x9f)==0xa5,"last tail bytes retained");
    }
    private static void Constructor()
    {
        var b=Enumerable.Range(0,189).Select(x=>(byte?)(byte)x).ToArray();var expected=(byte?[])b.Clone();expected[0]=0;ZeroWord(expected,0xa0);StateOracle(expected);MainOracle(expected);
        Same(Recovered_NpcChild1058.Recovered_ConstructAt5f0830(b),expected);
    }
    private static void Reuse()
    {
        var b=Known(0xff);var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);c.Recovered_ResetAt5f086c();MainOracle(b);Same(c,b);
        Check(c.Recovered_ReadDword(0xb8)==uint.MaxValue && c.Recovered_ReadByte(0xbc)==255,"state survives main reset");
        var unknown=Recovered_NpcChild1058.Recovered_FromByteObservations(new byte?[189]);unknown.Recovered_ResetAt5f086c();
        Check(unknown.Recovered_ReadDword(0xb8) is null && unknown.Recovered_ReadByte(0xbc) is null,"unknown state not guessed zero");
    }
    private static void StateOnly()
    {
        var b=Known(0x7e);var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);c.Recovered_ResetAt5f0a9a();StateOracle(b);Same(c,b);
        Check(c.Recovered_ReadByte(0)==0x7e && c.Recovered_ReadByte(0x50)==0x7e,"buffer first bytes preserved by separate state reset");
        Check(c.Recovered_ReadDword(0xa0)==0x7e7e7e7e,"other dword retained");
    }
    private static void Partial()
    {
        var b=new byte?[189];b[0xa0]=0x78;b[0xa1]=0x56;b[0xa2]=0x34;
        var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);Check(c.Recovered_ReadDword(0xa0) is null,"unknown constituent");
        b[0xa3]=0x12;c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);Check(c.Recovered_ReadDword(0xa0)==0x12345678,"little endian");
        c.Recovered_ResetAt5f0a9a();Check(c.Recovered_ReadDword(0xa0)==0x12345678 && c.Recovered_ReadDword(0xb8)==0,"independent state write");
        Check(c.Recovered_ReadByte(1) is null,"unknown not materialized");
    }
    private static void Ownership()
    {
        var input=Known(17);var c=Recovered_NpcChild1058.Recovered_FromByteObservations(input);input[1]=99;Check(c.Recovered_ReadByte(1)==17,"owned input");
        var output=c.Recovered_CopyByteObservations();output[2]=99;Check(c.Recovered_ReadByte(2)==17,"owned output");
        var before=c.Recovered_CopyByteObservations();c.Recovered_ResetAt5f086c();Check(before[0]==17 && before[0xa0]==17,"old snapshot preserved");
    }
    private static void Bounds()
    {
        foreach(var len in new[]{0,1,188,190,464})Throws<ArgumentException>(()=>Recovered_NpcChild1058.Recovered_ConstructAt5f0830(new byte?[len]));
        Throws<ArgumentNullException>(()=>Recovered_NpcChild1058.Recovered_FromByteObservations(null!));
        var c=Recovered_NpcChild1058.Recovered_ConstructAt5f0830();
        foreach(var i in new[]{int.MinValue,-1,189,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>c.Recovered_ReadByte(i));
        foreach(var i in new[]{int.MinValue,-1,0,0x9c,0xa1,0xb9,0xbc,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>c.Recovered_ReadDword(i));
    }
    private static void Repeat()
    {
        var b=Known(76);var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);c.Recovered_ResetAt5f086c();c.Recovered_ResetAt5f0a9a();var expected=c.Recovered_CopyByteObservations();
        for(int n=0;n<20;n++){c.Recovered_ResetAt5f0a9a();c.Recovered_ResetAt5f086c();Same(c,expected);}
        Same(Recovered_NpcChild1058.Recovered_ConstructAt5f0830(b),expected);
    }
    private static void Isolation()
    {
        var b=Known(92);var a=Recovered_NpcChild1058.Recovered_FromByteObservations(b);var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);
        a.Recovered_ResetAt5f086c();Check(c.Recovered_ReadByte(0)==92 && c.Recovered_ReadDword(0xa0)==0x5c5c5c5c,"no state alias");
    }
    private static void Fuzz()
    {
        var r=new Random(0x5f0830);
        for(int n=0;n<2000;n++)
        {
            var b=new byte?[189];for(int i=0;i<b.Length;i++)b[i]=r.Next(4)==0?null:(byte)r.Next(256);
            var expected=(byte?[])b.Clone();MainOracle(expected);StateOracle(expected);Same(Recovered_NpcChild1058.Recovered_ConstructAt5f0830(b),expected);
            var c=Recovered_NpcChild1058.Recovered_FromByteObservations(b);var main=(byte?[])b.Clone();MainOracle(main);c.Recovered_ResetAt5f086c();Same(c,main);
            var state=(byte?[])b.Clone();StateOracle(state);var d=Recovered_NpcChild1058.Recovered_FromByteObservations(b);d.Recovered_ResetAt5f0a9a();Same(d,state);
            c.Recovered_ResetAt5f0a9a();Same(c,expected);
        }
    }
}
