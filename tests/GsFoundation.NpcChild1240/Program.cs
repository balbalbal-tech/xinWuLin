using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static long checks; static int cases;
    static void Check(bool x,string text="assertion") {checks++;if(!x)throw new Exception(text);}
    static void Run(string name,Action a){a();cases++;Console.WriteLine("PASS "+name);}
    static void Throws<T>(Action a)where T:Exception{try{a();}catch(T){Check(true);return;}throw new Exception(typeof(T).Name);}
    static Recovered_NpcChild1240 Fresh()=>Recovered_NpcChild1240.Recovered_ConstructAt5e0904();
    static void Tree(Recovered_FreshTreeHeader t)
    {
        Check(t.DwordAt08==0&&t.RootAt10 is null&&t.CountAt28==0);
        Check(ReferenceEquals(t.LeftAt18,t.HeaderAt08)&&ReferenceEquals(t.RightAt20,t.HeaderAt08));
        Check(t.Recovered_CopyUnwrittenPrefix00To07().Length==8&&t.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null));
        Check(t.Recovered_CopyUnwrittenPadding0cTo0f().Length==4&&t.Recovered_CopyUnwrittenPadding0cTo0f().All(x=>x is null));
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"child-construction-contract.json")));
        var evidence=doc.RootElement.GetProperty("proof");
        Run("all 35 child writes equal independently decoded source",()=>{
            var actual=Fresh().Recovered_CopySourceWrites();var expected=evidence.GetProperty("writes").EnumerateArray().Skip(3).ToArray();Check(actual.Length==35&&expected.Length==35);
            for(int i=0;i<actual.Length;i++)
            {
                var a=actual[i];var e=expected[i];Check(a.SourceSite==e.GetProperty("site").GetInt32());Check(a.Offset==e.GetProperty("offset").GetInt32()-24);Check(a.Width==e.GetProperty("width").GetInt32());
                var v=e.GetProperty("value");bool relative=v.ValueKind==JsonValueKind.Array;Check(a.Kind==(relative?Recovered_Child1240ValueKind.ThisRelative:Recovered_Child1240ValueKind.Constant));
                Check(a.Value==(relative?v[1].GetInt32()-24:v.GetInt32()));
            }
        });
        Run("source phases: both constructors, scalar helper, reverse header clears",()=>{
            var actual=Fresh().Recovered_CopySourceSteps();int[] targets=[0x5e8802,0x5e8802,0x5e2022,0x5e889a,0x5e889a];int[] offsets=[0x18,0x48,0,0x48,0x18];int[] sites=[0x5e091e,0x5e092e,0x5e093a,0x5e094a,0x5e095a];
            Check(actual.Length==5);for(int i=0;i<5;i++)Check(actual[i]==new Recovered_Child1240Step(sites[i],targets[i],offsets[i]));
            var w=Fresh().Recovered_CopySourceWrites();Check(w.Take(18).All(x=>x.SourceSite>=0x5e9151));Check(w[18].SourceSite==0x5e2032&&w[26].SourceSite==0x5e20ca);Check(w[27].Offset==0x60&&w[31].Offset==0x30);
        });
        Run("two independent preserved header/sentinel identities",()=>{
            var s=Fresh();Tree(s.TreeAt18);Tree(s.TreeAt48);Check(!ReferenceEquals(s.TreeAt18,s.TreeAt48));Check(!ReferenceEquals(s.TreeAt18.HeaderAt08,s.TreeAt48.HeaderAt08));
            var a=s.TreeAt18;var b=s.TreeAt48;_ = s.Recovered_CopySourceWrites();_ = s.Recovered_CopyScalarObservations();Check(ReferenceEquals(a,s.TreeAt18)&&ReferenceEquals(b,s.TreeAt48));
            var w=s.Recovered_CopySourceWrites();foreach(var x in w.Where(x=>x.Kind==Recovered_Child1240ValueKind.ThisRelative))Check(x.Value==(x.Offset<0x48?0x20:0x50));
        });
        Run("31 source-unwritten bytes in bounded a2 prefix",()=>{
            var s=Fresh();var expected=evidence.GetProperty("unknownOffsets").EnumerateArray().Select(x=>x.GetInt32()-24).ToArray();var actual=s.Recovered_CopyUnwrittenByteOffsets();Check(actual.SequenceEqual(expected)&&actual.Length==31);Check(Recovered_NpcChild1240.RepresentedExtent==0xa2);
            Check(actual.All(x=>x>=0&&x<0xa2));
            var obs=s.Recovered_CopyScalarObservations();Check(obs.Length==66&&obs.Count(x=>x.Value is null)==7);
            foreach(var x in obs)Check(x.Offset is >=0x11 and <0x18?x.Value is null:x.Value==0);
        });
        Run("bounded memsets cover exactly 12,12,12,6 bytes",()=>{
            var s=Fresh();for(int i=0x78;i<0xa2;i++)Check(s.Recovered_ReadScalarByte(i)==0);
            for(int i=0;i<0x11;i++)Check(s.Recovered_ReadScalarByte(i)==0);
            for(int i=0x11;i<0x18;i++)Check(s.Recovered_ReadScalarByte(i)is null);
            var ranges=s.Recovered_CopySourceWrites().Where(x=>x.SourceSite is 0x5e2076 or 0x5e2092 or 0x5e20ae or 0x5e20ca).ToArray();Check(ranges.Select(x=>x.Width).SequenceEqual(new[]{12,12,12,6}));
        });
        Run("typed fields and out-of-range raw reads rejected",()=>{
            var s=Fresh();foreach(int i in new[]{-1,int.MinValue,0xa2,int.MaxValue})Throws<ArgumentOutOfRangeException>(()=>s.Recovered_ReadScalarByte(i));
            for(int i=0x18;i<0x78;i++)Throws<ArgumentException>(()=>s.Recovered_ReadScalarByte(i));
        });
        Run("owned write/step/unknown/scalar outputs cannot mutate held state",()=>{
            var s=Fresh();var a=s.Recovered_CopySourceWrites();a[0]=default;Check(s.Recovered_CopySourceWrites()[0].SourceSite==0x5e9151);
            var b=s.Recovered_CopySourceSteps();b[0]=default;Check(s.Recovered_CopySourceSteps()[0].SourceSite==0x5e091e);
            var c=s.Recovered_CopyScalarObservations();Array.Fill(c,new(0,123));Check(s.Recovered_ReadScalarByte(0)==0&&s.Recovered_ReadScalarByte(0x11)is null);
            var d=s.Recovered_CopyUnwrittenByteOffsets();Array.Fill(d,-1);Check(s.Recovered_CopyUnwrittenByteOffsets()[0]==0x11);
            var p=s.TreeAt18.Recovered_CopyUnwrittenPrefix00To07();Array.Fill<byte?>(p,77);Check(s.TreeAt18.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null));
        });
        Run("independent vector factory invokes no fabricated attribute ownership",()=>{
            var a=Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a();var b=Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a();Check(!ReferenceEquals(a,b));
            Check(a.SourceConstructorEntry==0x4f501a&&a.PointerAt00 is null&&a.PointerAt08 is null&&a.PointerAt10 is null);
            var attribute=Recovered_AttributeConstruction.Recovered_ConstructAt60633c();Check(attribute.Vectors.Values.All(v=>!ReferenceEquals(v,a)));
        });
        Run("source-order group owns fresh siblings",()=>{
            var a=Recovered_NpcChildren1228And1240.Recovered_ConstructSourceOrder();var b=Recovered_NpcChildren1228And1240.Recovered_ConstructSourceOrder();
            Check(a.VectorAt1228.SourceConstructorEntry==0x4f501a&&a.VectorAt1228.PointerAt10 is null);Tree(a.ChildAt1240.TreeAt18);
            Check(!ReferenceEquals(a.VectorAt1228,b.VectorAt1228)&&!ReferenceEquals(a.ChildAt1240,b.ChildAt1240));
        });
        Run("existing tree factories remain unchanged and independent",()=>{
            var a=Recovered_FreshTreeHeader.Recovered_ConstructAtD8cd74();var b=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();var c=Recovered_FreshTreeHeader.Recovered_ConstructAt5e8802();
            Tree(a);Tree(b);Tree(c);Check(!ReferenceEquals(a.HeaderAt08,c.HeaderAt08)&&!ReferenceEquals(b.HeaderAt08,c.HeaderAt08));
        });
        Run("no public reset/destructor/nonempty or broader actor readiness",()=>{
            Check(typeof(Recovered_NpcChild1240).GetConstructors().Length==0&&typeof(Recovered_NpcChildren1228And1240).GetConstructors().Length==0);
            foreach(var m in typeof(Recovered_NpcChild1240).GetMethods())Check(!m.Name.Contains("Reset")&&!m.Name.Contains("Clear")&&!m.Name.Contains("Dispose")&&!m.Name.Contains("Ready"));
            Check(!typeof(Recovered_NpcChild1240).GetProperties().Any(p=>p.SetMethod?.IsPublic==true));
        });
        Run("repeat construction preserves every scalar unknown and distinct sentinels",()=>{
            var expected=Fresh().Recovered_CopyScalarObservations();object? last=null;
            for(int n=0;n<2000;n++){var s=Fresh();var actual=s.Recovered_CopyScalarObservations();for(int i=0;i<actual.Length;i++)Check(actual[i]==expected[i]);Tree(s.TreeAt18);Tree(s.TreeAt48);Check(!ReferenceEquals(last,s.TreeAt18.HeaderAt08));last=s.TreeAt18.HeaderAt08;}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
