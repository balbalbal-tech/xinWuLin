using System.Text.Json;
using Jianxia2.Server.GS.Actors;
static class Program
{
    static int cases;static long checks;
    static void Check(bool x,string why="assertion"){checks++;if(!x)throw new Exception(why);}
    static void Run(string name,Action a){a();cases++;Console.WriteLine("PASS "+name);}
    static Recovered_NpcChild1928 Fresh()=>Recovered_NpcChild1928.Recovered_ConstructAtCc1df8();
    static Recovered_FreshTreeHeader[] Headers(Recovered_NpcChild1928 s)=>[s.HeaderAt10,s.HeaderAt40,s.HeaderAt70];
    static void Header(Recovered_FreshTreeHeader h)
    {
        Check(h.DwordAt08==0&&h.RootAt10 is null&&h.CountAt28==0);
        Check(ReferenceEquals(h.HeaderAt08,h.LeftAt18)&&ReferenceEquals(h.HeaderAt08,h.RightAt20));
        Check(h.Recovered_CopyUnwrittenPrefix00To07().Length==8&&h.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null));
        Check(h.Recovered_CopyUnwrittenPadding0cTo0f().Length==4&&h.Recovered_CopyUnwrittenPadding0cTo0f().All(x=>x is null));
    }
    static int Main()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"1928-construction-contract.json")));
        var proof=doc.RootElement.GetProperty("proof");
        Run("all 39 ordered writes match independent source proof",()=>{
            var actual=Fresh().Recovered_CopySourceWrites();var expected=proof.GetProperty("writes");Check(actual.Length==39&&expected.GetArrayLength()==39);
            for(int i=0;i<39;i++){var a=actual[i];var e=expected[i];var val=e.GetProperty("value");bool rel=val.ValueKind==JsonValueKind.Array;
                Check(a.SourceSite==e.GetProperty("site").GetInt32());Check(a.Offset==e.GetProperty("offset").GetInt32());Check(a.Width==e.GetProperty("width").GetInt32());Check(a.ThisRelative==rel&&a.Value==(rel?val[1].GetInt32():val.GetInt32()));}
        });
        Run("three constructions precede all ascending fresh clears",()=>{
            var s=Fresh();var a=s.Recovered_CopySourceCalls();Check(a.Length==6);
            for(int i=0;i<3;i++){Check(a[i]==new Recovered_Npc1928Call(0xcc1e21,0xcc893e,0x10+i*0x30));Check(a[i+3]==new Recovered_Npc1928Call(0xcc1eaa,0xcc89d6,0x10+i*0x30));}
            Check(a.All(x=>x.TargetEntry!=0x4f3ebe),"managed representation name must not replace original call history");
        });
        Run("same three distinct header/sentinel identities survive clears",()=>{
            var s=Fresh();var hs=Headers(s);foreach(var h in hs)Header(h);
            Check(hs.Distinct().Count()==3&&hs.Select(x=>x.HeaderAt08).Distinct().Count()==3);
            _=s.Recovered_CopySourceWrites();Check(ReferenceEquals(hs[0],s.HeaderAt10)&&ReferenceEquals(hs[1],s.HeaderAt40)&&ReferenceEquals(hs[2],s.HeaderAt70));
            var writes=s.Recovered_CopySourceWrites();for(int i=0;i<3;i++)Check(writes.Skip(27+i*4).Take(4).Where(w=>w.ThisRelative).All(w=>w.Value==0x18+i*0x30));
        });
        Run("all first 16 bytes stay unknown; bounded total is 52",()=>{
            var s=Fresh();var prefix=s.Recovered_CopyUnwrittenPrefix00To0f();Check(prefix.Length==16&&prefix.All(x=>x is null));
            var actual=s.Recovered_CopyUnwrittenByteOffsets();var expected=proof.GetProperty("unknownOffsets").EnumerateArray().Select(x=>x.GetInt32()).ToArray();Check(actual.SequenceEqual(expected)&&actual.Length==52);
            Check(Recovered_NpcChild1928.RepresentedExtent==0xa0&&actual.All(x=>x>=0&&x<0xa0));Check(s.Recovered_CopySourceWrites().All(w=>w.Offset>=0x10&&w.Offset+w.Width<=0xa0));
        });
        Run("owned outputs cannot mutate held construction or unknown bytes",()=>{
            var s=Fresh();var a=s.Recovered_CopySourceWrites();a[0]=default;Check(s.Recovered_CopySourceWrites()[0].SourceSite==0xcc96e5);
            var c=s.Recovered_CopySourceCalls();c[0]=default;Check(s.Recovered_CopySourceCalls()[0].TargetEntry==0xcc893e);
            var p=s.Recovered_CopyUnwrittenPrefix00To0f();Array.Fill<byte?>(p,0);Check(s.Recovered_CopyUnwrittenPrefix00To0f().All(x=>x is null));
            var u=s.Recovered_CopyUnwrittenByteOffsets();Array.Fill(u,-1);Check(s.Recovered_CopyUnwrittenByteOffsets()[0]==0);
            var h=s.HeaderAt10.Recovered_CopyUnwrittenPrefix00To07();Array.Fill<byte?>(h,77);Header(s.HeaderAt10);
        });
        Run("unrelated prior fresh representations remain independent",()=>{
            var prior=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();var own=Fresh();Header(prior);Check(Headers(own).All(h=>!ReferenceEquals(prior,h)&&!ReferenceEquals(prior.HeaderAt08,h.HeaderAt08)));
            var other=Fresh();Check(Headers(own).Zip(Headers(other)).All(p=>!ReferenceEquals(p.First,p.Second)));
        });
        Run("no arbitrary clear/owner/root-store/reset or pool facade",()=>{
            Check(typeof(Recovered_NpcChild1928).GetConstructors().Length==0);Check(!typeof(Recovered_NpcChild1928).GetProperties().Any(p=>p.SetMethod?.IsPublic==true));
            foreach(var m in typeof(Recovered_NpcChild1928).GetMethods())Check(!m.Name.Contains("Reset")&&!m.Name.Contains("Clear")&&!m.Name.Contains("Owner")&&!m.Name.Contains("Ready")&&!m.Name.Contains("1a28"));
        });
        Run("repeated construction retains exact knownness and separate identities",()=>{
            var expected=Fresh().Recovered_CopySourceWrites();object? previous=null;
            for(int n=0;n<3000;n++){var s=Fresh();var w=s.Recovered_CopySourceWrites();for(int i=0;i<w.Length;i++)Check(w[i]==expected[i]);foreach(var h in Headers(s))Header(h);foreach(var b in s.Recovered_CopyUnwrittenPrefix00To0f())Check(b is null);Check(!ReferenceEquals(previous,s.HeaderAt10.HeaderAt08));previous=s.HeaderAt10.HeaderAt08;}
        });
        Console.WriteLine($"PASS {cases} scenarios / {checks} assertions");return 0;
    }
}
