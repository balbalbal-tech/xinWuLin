using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.MovementOccupancy;

internal static class Program
{
    // Frozen independent fixture digest, not captured candidate output.
    const string FixtureSha256 = "3ac377161e2fb0d91346b472f07c01bf4fb398528d139e63f52c18642250f175";
    static readonly int[] Bases = [0x1170, 0x1370, 0x1570];
    static int checks;
    static void Require(bool condition, string message)
    { checks++; if (!condition) throw new InvalidOperationException(message); }
    static int? N(JsonElement e) => e.ValueKind == JsonValueKind.Null ? null : e.GetInt32();
    static byte? Byte(JsonElement e) => N(e) is int v ? checked((byte)v) : null;
    static void Keys(JsonElement e, params string[] keys)
    {
        var actual = e.EnumerateObject().Select(p => p.Name).ToArray();
        Require(actual.Length == keys.Length && actual.ToHashSet().SetEquals(keys), "Exact field membership");
    }
    static (int plane,int index) Locate(int offset)
    {
        for (int p=0;p<3;p++) if (offset>=Bases[p] && offset<Bases[p]+512) return (p,offset-Bases[p]);
        throw new InvalidOperationException("Offset outside three projected planes");
    }
    static void Main(string[] args)
    {
        Require(args.Length <= 1, "Usage: runner [fixtures.json]");
        var bytes = File.ReadAllBytes(args.Length==0 ? Path.Combine(AppContext.BaseDirectory,"fixtures.json") : args[0]);
        Require(Convert.ToHexString(SHA256.HashData(bytes)).Equals(FixtureSha256,StringComparison.OrdinalIgnoreCase), "Fixture digest mismatch");
        using var doc=JsonDocument.Parse(bytes);
        var root=doc.RootElement; Keys(root,"schema","scope","cases");
        Require(root.GetProperty("schema").GetInt32()==1,"Schema");
        var ids=new HashSet<string>(); int steps=0;
        foreach(var c in root.GetProperty("cases").EnumerateArray())
        {
            Keys(c,"id","missingState","defaults","initial","steps");
            string id=c.GetProperty("id").GetString()!; Require(ids.Add(id),"Duplicate case");
            var defaults=c.GetProperty("defaults").EnumerateArray().Select(Byte).ToArray();
            Require(defaults.Length==3,"Three planes");
            byte?[][] expected=defaults.Select(v=>Enumerable.Repeat(v,512).ToArray()).ToArray();
            var offsets=new HashSet<int>();
            foreach(var cell in c.GetProperty("initial").EnumerateArray())
            {
                Keys(cell,"offset","value"); int off=cell.GetProperty("offset").GetInt32();
                Require(offsets.Add(off),"Duplicate input offset"); var (p,i)=Locate(off); expected[p][i]=Byte(cell.GetProperty("value"));
            }
            var state=c.GetProperty("missingState").GetBoolean() ? null : new New_OwnedOccupancyState(expected[0],expected[1],expected[2],"Synthetic independently authored ASM fixture: "+id);
            foreach(var s in c.GetProperty("steps").EnumerateArray())
            {
                Keys(s,"op","x","y","mode","value","status","sourceReturn","unknownOffset","accesses");
                string op=s.GetProperty("op").GetString()!;
                int x=s.GetProperty("x").GetInt32(),y=s.GetProperty("y").GetInt32(),mode=s.GetProperty("mode").GetInt32();
                Require(op is "add" or "remove","Operation");
                var result=op=="add" ? Recovered_MovementOccupancy.AddAt6cfab6(state,x,y,mode,s.GetProperty("value").GetInt32()) : Recovered_MovementOccupancy.RemoveAt6d048c(state,x,y,mode);
                Require(result.Status.ToString()==s.GetProperty("status").GetString(),id+": status");
                Require(result.SourceReturn==N(s.GetProperty("sourceReturn")),id+": source return");
                Require(result.UnknownRegionByteOffset==N(s.GetProperty("unknownOffset")),id+": unknown offset");
                var trace=s.GetProperty("accesses").EnumerateArray().ToArray();
                Require(result.Accesses.Count==trace.Length,id+": exact trace length");
                for(int n=0;n<trace.Length;n++)
                {
                    var t=trace[n]; Keys(t,"kind","offset","before","after");
                    var a=result.Accesses[n]; string kind=t.GetProperty("kind").GetString()!;
                    int off=t.GetProperty("offset").GetInt32(); byte? before=Byte(t.GetProperty("before")),after=Byte(t.GetProperty("after"));
                    Require(a.Kind.ToString()==kind && a.RegionByteOffset==off && a.Before==before && a.After==after,id+": ordered access "+n);
                    var (p,i)=Locate(off); Require(expected[p][i]==before,id+": expected trace self-consistency");
                    if(kind=="Write") expected[p][i]=after;
                    else Require(kind=="Read" && before==after,id+": read does not change state");
                }
                if(state!=null) for(int p=0;p<3;p++)
                    Require(state.CopyPlane(Bases[p]).SequenceEqual(expected[p]),id+": ALL 512 plane cells including unknowns and untouched sentinels");
                steps++;
            }
        }
        Require(ids.Count==94 && steps==100,"Exact case/step membership count");
        var seed=Enumerable.Repeat<byte?>(8,512).ToArray();
        var copy=new New_OwnedOccupancyState(seed,seed,seed,"Synthetic defensive-copy test");
        seed[50]=255;
        var returned=copy.CopyPlane(0x1170); returned[50]=255;
        Require(copy.CopyPlane(0x1170)[50]==8,"Input and returned arrays must not alias storage");
        _=Recovered_MovementOccupancy.AddAt6cfab6(copy,2,3,0,0);
        Require(copy.CopyPlane(0x1370)[50]==8 && copy.CopyPlane(0x1570)[50]==8,"Planes cannot alias");
        foreach(int length in new[]{0,511,513})
        {
            bool threw=false;
            try { _=new New_OwnedOccupancyState(new byte?[length],new byte?[512],new byte?[512],"Synthetic malformed projection"); }
            catch(ArgumentException){threw=true;}
            Require(threw,"Reject malformed plane length");
        }
        Console.WriteLine($"PASS {ids.Count} independent cases / {steps} mutation steps / {checks} checks; no original GS execution or live integration");
    }
}
