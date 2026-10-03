using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Npcs;
using Recovered.GS.Configuration;

static class Program
{
    static int checks, categories;
    static readonly Recovered_TableInputForm Plain = Recovered_TableInputForm.ConfirmedPlainBytes;
    static byte[] A(string s) => Encoding.ASCII.GetBytes(s);
    static byte[] H(string s) => Convert.FromHexString(s);
    static string Hex(byte[] b) => Convert.ToHexString(b).ToLowerInvariant();
    static string Sha(byte[] b) => Hex(SHA256.HashData(b));
    static void Check(bool b, string label) { checks++; if (!b) throw new Exception(label); }
    static void Throws<T>(Action a, string label) where T : Exception
    { try { a(); } catch(T) { checks++; return; } throw new Exception(label); }
    static void Test(Action a) { a(); categories++; }
    static byte[] Table(params (string Name, string Resource)[] names)
    {
        var result = new StringBuilder("name\t2\t3\t4\t5\t6\t7\t8\t9\t10\tNpcResType\n");
        foreach(var (n,r) in names) result.Append(n).Append(new string('\t',10)).Append(r).Append('\n');
        return A(result.ToString());
    }
    static Recovered_NpcDefinitions Def(byte[] t) => new(t, A("key\tmodel\tmaterial\tanimation\nR\t001.mesh\t001.Mtl\t001.Ani\n"), Plain);
    static void Main(string[] args)
    {
        Test(() => { var d=Def(Table(("T","R"))); var r=d.FindTemplateCandidates(A("T")); Check(r.Count==1 && r[0].SourceRow==2,"row metadata"); Check(r[0].NameHash!=2,"row is not lookup key"); });
        Test(() => Check(Recovered_NpcDefinitions.TemplateNameHash(A("aBc"))==Recovered_NpcDefinitions.TemplateNameHash(A("AbC")),"ASCII lowercase"));
        Test(() => Check(Recovered_NpcDefinitions.TemplateNameHash(A("a/b"))!=Recovered_NpcDefinitions.TemplateNameHash(A("a\\b")),"name hash does not normalize slash"));
        Test(() => { Check(Recovered_NpcDefinitions.TemplateNameHash([])==0,"empty global name"); Check(Recovered_NpcDefinitions.TemplateNameHash(H("80"))==0x92345f43,"signed high byte"); });
        Test(() => { var d=Def(Table((new string('a',63),"R"),(new string('b',64),"R"),("","R"))); Check(d.Templates.Count==1 && d.SkippedOverlongRows==1 && d.SkippedEmptyRows==1,"name capacities"); });
        Test(() => { var d=Def(Table(("Name","R"),("NAME","R"))); Check(d.AmbiguousHashCount==1 && d.FindTemplateCandidates(A("name")).Count==2,"collision exposes candidates"); });
        Test(() => { var t=Table(("T","R"));var d=Def(t);Array.Fill(t,(byte)'x');Check(Hex(d.FindTemplateCandidates(A("T"))[0].CopyName())=="54","owned input");var copy=d.Templates[0].CopyName();copy[0]=0;Check(d.Templates[0].CopyName()[0]=='T',"owned output"); });
        Test(() => { var d=Def(Table(("T","R")));var r=d.FindResourceReference(A("R"));Check(r?.SourceRow==2 && Hex(r.CopyCell(2))==Hex(A("001.mesh")),"resource reference"); Check(d.FindResourceReference(A("r")) is null,"resource exact bytes"); });
        Test(() => { var d=Def(Table(("T","missing")));Check(d.FindResourceReference(d.Templates[0].CopyNpcResTypeCell()) is null,"missing reference explicit");Check(d.FindTemplateCandidates(A("unknown")).Count==0,"missing template explicit"); });
        Test(() => { var r=Def(Table(("T","R"))).FindResourceReference(A("R"))!;var b=r.CopyCell(2);b[0]=0;Check(r.CopyCell(2)[0]=='0',"resource copy");Throws<ArgumentOutOfRangeException>(()=>r.CopyCell(0),"column lower bound");Throws<ArgumentOutOfRangeException>(()=>r.CopyCell(11),"column upper bound"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("name\ttemp\nD\tT\n"),A("name\ttemp\nE\tU\n"),Plain).Resolve(A("D"),A("T"));Check(r.ReplacementSourceRow==2 && Hex(r.CopyDisplayName())=="45" && Hex(r.CopyTemplateName())=="55","paired replacement"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("name\ttemp\nD\tT\n"),A("name\ttemp\nE\tU\n"),Plain);Check(r.Resolve(A("d"),A("T")).ReplacementSourceRow is null,"strcmp after hash");Check(r.Resolve(A("D"),A("Q")).ReplacementSourceRow is null,"both names required"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\nD\tT\nD\tT\n"),A("n\tt\nE\tU\nF\tV\n"),Plain);Check(Hex(r.Resolve(A("D"),A("T")).CopyTemplateName())=="55","first replacement row"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\nD\tT\nF\tV\n"),A("n\tt\nE\tU\n"),Plain);Check(r.PairCount==1,"min table heights"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\nD\tT\n"),A("n\tt\n"+new string('X',40)+"\t"+new string('Y',40)+"\n"),Plain).Resolve(A("D"),A("T"));Check(r.CopyDisplayName().Length==31 && r.CopyTemplateName().Length==31,"source cap32 getter"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\nD\tT\n"),A("n\tt\nD\tT\n"),Plain).Resolve(A("D"),A("T"));Check(r.ReplacementSourceRow==2 && Hex(r.CopyTemplateName())=="54","identity still matched"); });
        Test(() => { Throws<ArgumentException>(()=>Recovered_NpcDefinitions.TemplateNameHash([65,0]),"NUL name");Throws<ArgumentException>(()=>Recovered_NpcDefinitions.TemplateNameHash(new byte[64]),"max63");Throws<ArgumentException>(()=>Def([0]),"NUL table"); });
        Test(() => { Throws<NotSupportedException>(()=>new Recovered_NpcDefinitions([],[],Recovered_TableInputForm.Unknown),"unknown selector");Throws<NotSupportedException>(()=>new Recovered_NpcNameReplacement([],[],Recovered_TableInputForm.RequiresOriginalPreTransformation),"transform unsupported"); });
        Test(() => { var s=A("n\tt\n"+string.Concat(Enumerable.Repeat("D\tT\n",3001)));Throws<ArgumentException>(()=>new Recovered_NpcNameReplacement(s,s,Plain),"pair limit"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\nA/B\tT\n"),A("n\tt\nE\tU\n"),Plain);Check(r.Resolve(A("A/B"),A("T")).ReplacementSourceRow is null,"stored/query slash difference"); });
        Test(() => { var old=A("n\tt\nD\tT\n"); var next=A("n\tt\nE\tU\n"); var r=new Recovered_NpcNameReplacement(old,next,Plain); Array.Fill(old,(byte)'X'); Array.Fill(next,(byte)'X');var names=r.Resolve(A("D"),A("T")); var copy=names.CopyTemplateName();copy[0]=0;Check(Hex(names.CopyTemplateName())=="55","replacement owns input and output"); });
        Test(() => { var r=new Recovered_NpcNameReplacement(A("n\tt\n"),A("n\tt\n"),Plain);Check(r.Resolve(A(new string('A',31)),A("T")).ReplacementSourceRow is null,"31-byte fixed name allowed");Throws<ArgumentException>(()=>r.Resolve(A(new string('A',32)),A("T")),"32-byte nonterminated fixed name rejected");Throws<ArgumentException>(()=>r.Resolve([0],A("T")),"embedded NUL fixed name"); });
        Console.WriteLine($"Synthetic categories: {categories}; assertions: {checks}");
        if(args.Length!=3) throw new ArgumentException("settings_s.pak loose-root evidence-directory required");
        Real(args[0],args[1],args[2]);
        Console.WriteLine($"PASS: {categories} synthetic categories; {checks} total assertions; two profiles x 38 original NPC references");
    }
    static void Real(string pakPath,string looseRoot,string evidence)
    {
        var pakBytes=File.ReadAllBytes(pakPath);Check(Sha(pakBytes)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","settings identity");
        var pak=new Recovered_KapkArchive(pakBytes);
        var selector=pak.Read(A("\\settings\\xx_config.ini"));
        Check(Sha(selector)=="56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5","selector identity");
        var sw=new KIniFile(selector).Recovered_GetInteger(A("Main"),A("Switch"));Check(sw.Status==1 && sw.Value==0,"fixed cold plain selection");
        using var inputs=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(evidence,"source-inputs.json")));
        using var report=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(evidence,"quanzhou-definition-chain.json")));
        int start=0;
        foreach(string label in new[]{"PackOnly","ExplicitPinnedLoose"})
        {
            byte[][] tables=new byte[4][];
            for(int i=0;i<4;i++)
            {
                var input=inputs.RootElement[start+i];
                tables[i]=start==0 ? pak.Read(H(input.GetProperty("pathHex").GetString()!)) : File.ReadAllBytes(Path.Combine(looseRoot,input.GetProperty("path").GetString()!));
                Check(Sha(tables[i])==input.GetProperty("sha256").GetString(),"table hash");Check(tables[i].Length==input.GetProperty("bytes").GetInt32(),"table bytes");
            }
            var definitions=new Recovered_NpcDefinitions(tables[0],tables[1],Plain);var replacement=new Recovered_NpcNameReplacement(tables[2],tables[3],Plain);
            Check(definitions.AmbiguousHashCount==(start==0?36:26),"all-table ambiguous hash groups");
            int seen=0;
            foreach(var expected in report.RootElement.GetProperty(label).EnumerateArray())
            {
                seen++;var names=replacement.Resolve(H(expected.GetProperty("rawDisplayHex").GetString()!),H(expected.GetProperty("rawTemplateHex").GetString()!));
                Check(names.ReplacementSourceRow==expected.GetProperty("replacementSourceRow").GetInt32(),"replacement source row");
                Check(Hex(names.CopyDisplayName())==expected.GetProperty("effectiveDisplayHex").GetString(),"display bytes");
                Check(Hex(names.CopyTemplateName())==expected.GetProperty("effectiveTemplateHex").GetString(),"template bytes");
                var c=definitions.FindTemplateCandidates(names.CopyTemplateName());Check(c.Count==1,"unique query candidate");var t=c[0];var x=expected.GetProperty("templateCandidates")[0];
                Check(t.NameHash.ToString("x8")==expected.GetProperty("templateNameHash").GetString(),"name hash");
                Check(t.SourceRow==x.GetProperty("templateRow").GetInt32(),"template row");
                Check(Hex(t.CopyName())==x.GetProperty("templateNameHex").GetString(),"template row name");
                Check(Hex(t.CopyNpcResTypeCell())==x.GetProperty("npcResTypeHex").GetString(),"resource key bytes");
                Check(Hex(t.CopyColumn48ScriptCell())==x.GetProperty("column48ScriptHex").GetString(),"raw col48");
                Check(Hex(t.CopyInitScriptCell())==x.GetProperty("initScriptHex").GetString(),"raw col53");
                var r=definitions.FindResourceReference(t.CopyNpcResTypeCell());Check(r is not null && r.SourceRow==x.GetProperty("resourceRow").GetInt32(),"resource row");
                for(int cidx=1;cidx<=10;cidx++)Check(Hex(r!.CopyCell(cidx))==x.GetProperty("resourceCellsHex")[cidx-1].GetString(),"resource cell");
            }
            Check(seen==38,"38 records");Console.WriteLine($"{label}: 38 pairs -> templates -> resource references verified; {definitions.Templates.Count} loaded template rows; {definitions.AmbiguousHashCount} ambiguous hash groups");start+=4;
        }
    }
}
