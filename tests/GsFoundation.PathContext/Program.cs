using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.PathContext;
using C=Jianxia2.Server.GS.PathContext.Recovered_PathContext;
using P=Jianxia2.Server.GS.PathContext.Recovered_ObservedPath;

internal static class Program
{
    private static int checks;
    private static readonly List<string> tests=[];
    private static readonly List<object> vectors=[];
    private static byte[] Raw(string s)=>Encoding.Latin1.GetBytes(s);
    private static byte[] Buffer(string s,int capacity=96,byte tail=0xa5)
    {var b=Enumerable.Repeat(tail,capacity).ToArray();var p=Raw(s);p.CopyTo(b,0);b[p.Length]=0;return b;}
    private static P Path(string s)=>new([..Raw(s),0]);
    private static C Context(string prefix="Maps/Zone/",string root="/GAME",int capacity=96,byte tail=0xa5)=>new(Path(root),new P(Buffer(prefix,capacity,tail)));
    private static void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
    private static void Test(string name,Action action){action();tests.Add(name);}
    private static void Equal(P p,string s)=>Check(p.CopyCStringBytes().AsSpan().SequenceEqual(Raw(s)),"CString expected "+s);
    private static void Throws<T>(Action action)where T:Exception{try{action();}catch(T){Check(true,typeof(T).Name);return;}throw new Exception("Expected "+typeof(T).Name);}
    private static void Vector(string kind,C context,P input,byte[] prior,Action action,Func<byte[]> output)
    {var root=context.CopyRootObservation().CopyStorage();var prefix=context.CopyPrefixObservation().CopyStorage();action();vectors.Add(new{kind,root=Convert.ToHexString(root),prefix=Convert.ToHexString(prefix),input=Convert.ToHexString(input.CopyStorage()),prior=Convert.ToHexString(prior),output=Convert.ToHexString(output())});}
    public static void Main(string[] args)
    {
        Test("owned explicit observations and no implicit startup state",()=>{
            var root=Buffer("ROOT",32);var prefix=Buffer("OLD/",32);var rp=new P(root);var pp=new P(prefix);var c=new C(rp,pp);Array.Clear(root);Array.Clear(prefix);Equal(c.CopyRootObservation(),"ROOT");Equal(c.CopyPrefixObservation(),"OLD/");var copy=c.CopyPrefixObservation().CopyStorage();Array.Clear(copy);Equal(c.CopyPrefixObservation(),"OLD/");
        });
        Test("prefix strips exactly one leading separator",()=>{
            foreach(var(s,expected)in new[]{("ABC","ABC/"),("/ABC","ABC/"),("\\ABC","ABC/"),("//ABC","/ABC/"),("\\\\ABC","/ABC/"),("/",""),("\\",""),("","")}){var c=Context();c.Recovered_SetPrefixAtF55fa3(Path(s));Equal(c.CopyPrefixObservation(),expected);}
        });
        Test("source parent then dot reduction before slash normalization",()=>{
            foreach(var(s,expected)in new[]{("a/../b","/b/"),("a/b/../c","a/c/"),("a/./b","a/b/"),("a/./../b","a/b/"),("a\\..\\b","a/../b/"),("../x","../x/"),("a\\b/../c","a/c/"),("a/../../b","/b/")}){var c=Context();c.Recovered_SetPrefixAtF55fa3(Path(s));Equal(c.CopyPrefixObservation(),expected);}
        });
        Test("setter preserves case and original high bytes",()=>{
            var c=Context();c.Recovered_SetPrefixAtF55fa3(new P([0x81,0x5c,0xe9,(byte)'A',0]));Check(c.CopyPrefixObservation().CopyCStringBytes().AsSpan().SequenceEqual(new byte[]{0x81,47,0xe9,65,47}),"byte-wise separator including high-byte sequence");
        });
        Test("prefix warm tail participates in source memmove",()=>{
            var a=Context("",tail:0xa5);var b=Context("",tail:0x5a);a.Recovered_SetPrefixAtF55fa3(Path("A/./"));b.Recovered_SetPrefixAtF55fa3(Path("A/./"));Equal(a.CopyPrefixObservation(),"A/");Equal(b.CopyPrefixObservation(),"A/");Check(a.CopyPrefixObservation().CopyStorage()[3]==0xa5&&b.CopyPrefixObservation().CopyStorage()[3]==0x5a,"NUL-following observed byte copied");
        });
        Test("missing NUL-following observation rejects atomic prefix update",()=>{
            var c=Context("OLD",capacity:5);var before=c.CopyPrefixObservation().CopyStorage();Throws<Recovered_PathContextException>(()=>c.Recovered_SetPrefixAtF55fa3(Path("A/./")));Check(c.CopyPrefixObservation().CopyStorage().SequenceEqual(before),"no partial native overflow masquerade");var d=Context("OLD",capacity:6);d.Recovered_SetPrefixAtF55fa3(Path("A/./"));Equal(d.CopyPrefixObservation(),"A/");
        });
        Test("no source truncation replaced by NEW bounded rejection",()=>{
            var c=Context("OLD",capacity:8);var before=c.CopyPrefixObservation().CopyStorage();Throws<Recovered_PathContextException>(()=>c.Recovered_SetPrefixAtF55fa3(Path("1234567")));Check(c.CopyPrefixObservation().CopyStorage().SequenceEqual(before),"append capacity atomic");c.Recovered_SetPrefixAtF55fa3(Path("123456/"));Equal(c.CopyPrefixObservation(),"123456/");
            Throws<Recovered_PathContextException>(()=>new P(new byte[4097]));Throws<Recovered_PathContextException>(()=>new P([]));Throws<Recovered_PathContextException>(()=>new P([1,2,3]));
        });
        Test("max4096 owned observation is supported",()=>{
            var prior=Enumerable.Repeat((byte)0xa5,4096).ToArray();prior[0]=0;var c=new C(Path("root"),new P(prior));var text=new string('x',4094)+"/";c.Recovered_SetPrefixAtF55fa3(Path(text));Check(c.CopyPrefixObservation().CopyCStringBytes().Length==4095,"bounded maximum no-dot existing slash");
        });
        Test("null setter is a NEW refusal and empty CString clears",()=>{
            var c=Context();var before=c.CopyPrefixObservation().CopyStorage();Throws<ArgumentNullException>(()=>c.Recovered_SetPrefixAtF55fa3(null!));Check(c.CopyPrefixObservation().CopyStorage().SequenceEqual(before),"null no changes");c.Recovered_SetPrefixAtF55fa3(new P([0]));Equal(c.CopyPrefixObservation(),"");Check(c.CopyPrefixObservation().CopyStorage()[1]==before[1],"empty copies onlyNUL");
        });
        Test("embedded NUL ends CString without consuming following path text",()=>{
            var c=Context();c.Recovered_SetPrefixAtF55fa3(new P([65,0,46,46,47,66,0]));Equal(c.CopyPrefixObservation(),"A/");
        });
        Test("loose raw drive and double-backslash bypass branches",()=>{
            var c=Context();foreach(var s in new[]{"C:FILE","c:/File","1:Odd","\\\\server\\File"})Equal(c.Recovered_ResolveLooseAtF560df(Path(s),Buffer("prior")),s);
        });
        Test("loose single slash paths use observed game root",()=>{
            var c=Context();Equal(c.Recovered_ResolveLooseAtF560df(Path("/Settings/X"),Buffer("prior")),"/GAME/Settings/X");Equal(c.Recovered_ResolveLooseAtF560df(Path("\\Settings\\X"),Buffer("prior")),"/GAME\\Settings\\X");Equal(c.Recovered_ResolveLooseAtF560df(Path("//server/X"),Buffer("prior")),"/GAME//server/X");
        });
        Test("loose relative prefix and only leading dot separator removal",()=>{
            var c=Context();foreach(var s in new[]{"File","./File",".\\File"})Equal(c.Recovered_ResolveLooseAtF560df(Path(s),Buffer("prior")),"/GAME/Maps/Zone/File");Equal(c.Recovered_ResolveLooseAtF560df(Path("../File"),Buffer("prior")),"/GAME/Maps/Zone/../File");Equal(c.Recovered_ResolveLooseAtF560df(Path("A/../File"),Buffer("prior")),"/GAME/Maps/Zone/A/../File");
        });
        Test("unproved warm root and prefix formatting is preserved",()=>{
            Equal(Context("SUB","ROOT/").Recovered_ResolveLooseAtF560df(Path("file"),Buffer("prior")),"ROOT//SUBfile");Equal(Context("/SUB/","ROOT").Recovered_ResolveLooseAtF560df(Path("file"),Buffer("prior")),"ROOT/SUB/file");Equal(Context("","ROOT").Recovered_ResolveLooseAtF560df(Path("file"),Buffer("prior")),"ROOT/file");
        });
        Test("loose empty input requires actual byte1 observation",()=>{
            var c=Context();Throws<Recovered_PathContextException>(()=>c.Recovered_ResolveLooseAtF560df(new P([0]),Buffer("prior")));Equal(c.Recovered_ResolveLooseAtF560df(new P([0,0]),Buffer("prior")),"/GAME/Maps/Zone/");Equal(c.Recovered_ResolveLooseAtF560df(new P([0,58]),Buffer("prior")),"");Throws<ArgumentNullException>(()=>c.Recovered_ResolveLooseAtF560df(null!,Buffer("prior")));
        });
        Test("PAK helper uses prefix not loose root and lowercases ASCII",()=>{
            var c=Context();Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path("FILE"),Buffer("prior")),"maps/zone/file");Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path("/Settings/X"),Buffer("prior")),"settings/x");Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path("C:File"),Buffer("prior")),"maps/zone/c:file");Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path("\\\\Srv\\FILE"),Buffer("prior")),"\\srv\\file");
        });
        Test("PAK helper reduction and final hash input preserve slash order",()=>{
            var c=Context();Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path("./File"),Buffer("prior")),"maps/zone/file");Equal(c.Recovered_ResolvePackageRelativeAtF56292(Path(".\\File"),Buffer("prior")),"maps/zone/.\\file");var p=c.Recovered_PreparePackageLookupAtF5e850(Path("FILE"),Buffer("prior"));Check(p.Status==Recovered_PackagePathStatus.PreparedHashInputOnly,"prepared only");Equal(p.Buffer!,"/maps/zone/file");Equal(c.Recovered_PreparePackageLookupAtF5e850(Path("/A/../B"),Buffer("prior")).Buffer!,"//b");
        });
        Test("PAK outer null empty guard precedes helper and destination",()=>{
            var c=Context();foreach(var p in new P?[]{null,new P([0])}){var r=c.Recovered_PreparePackageLookupAtF5e850(p,[]);Check(r.Status==Recovered_PackagePathStatus.OriginalNoLookupForNullOrEmpty&&r.Buffer is null,"native no lookup guard");}Equal(c.Recovered_ResolvePackageRelativeAtF56292(new P([0]),Buffer("prior")),"maps/zone/");
        });
        Test("PAK ASCII lowercase does not transcode high bytes",()=>{
            var c=Context("");var p=c.Recovered_ResolvePackageRelativeAtF56292(new P([0x81,65,0xe9,90,0]),Buffer("prior"));Check(p.CopyCStringBytes().SequenceEqual(new byte[]{0x81,97,0xe9,122}),"opaque high bytes");
        });
        Test("resolver destination prior is owned and unmodified on failure",()=>{
            var c=Context();var prior=Buffer("old",32);var before=(byte[])prior.Clone();var p=c.Recovered_ResolveLooseAtF560df(Path("/x"),prior);Check(prior.SequenceEqual(before),"destination input unchanged");var copy=p.CopyStorage();Array.Clear(copy);Equal(p,"/GAME/x");Throws<Recovered_PathContextException>(()=>c.Recovered_ResolveLooseAtF560df(Path("FILE"),new byte[2]));Equal(c.CopyPrefixObservation(),"Maps/Zone/");
        });
        Test("instance contexts do not share global mutable prefix",()=>{
            var a=Context();var b=Context();a.Recovered_SetPrefixAtF55fa3(Path("Changed"));Equal(b.CopyPrefixObservation(),"Maps/Zone/");Equal(a.CopyRootObservation(),"/GAME");
        });
        Test("frozen FileSource canonical absolute subset stays consistent",()=>{
            var c=Context();byte[] absolute=Raw("\\Settings\\ASCII.TXT");var original=new P([..absolute,0]);var prepared=c.Recovered_PreparePackageLookupAtF5e850(original,Buffer("prior"));Check(Recovered_KapkArchive.FilenameHash(prepared.Buffer!.CopyCStringBytes())==Recovered_KapkArchive.FilenameHash(absolute),"original canonical path hash equivalence");
            var fs=new Recovered_GsFileSource([],new[]{new Recovered_LooseMemoryFile(absolute,new byte[]{1,2,3},"explicit fixture")});Check(fs.TryRead(absolute,out var read)&&read!.Bytes.SequenceEqual(new byte[]{1,2,3}),"unchanged supplied-source domain");
            Throws<Recovered_KapkException>(()=>fs.Read(Raw("relative.txt")));Throws<Recovered_KapkException>(()=>fs.Read(Raw("/A/../File")));Equal(c.Recovered_ResolveLooseAtF560df(original,Buffer("prior")),"/GAME\\Settings\\ASCII.TXT");
        });
        Test("independent full-buffer vectors including explicit warm tails",()=>{
            string[] paths=["","/","\\","A","/A","\\A","//A","A/./","A/../B","/A/../B","A/./../B","A\\..\\B","../A","./A",".\\A","C:FILE","\\\\S\\F","//S/F","A/B/../../C","A/.././B","A\\B/../C"];
            foreach(var s in paths){var c=Context(tail:0xd3);var p=Path(s);Vector("set",c,p,[],()=>c.Recovered_SetPrefixAtF55fa3(p),()=>c.CopyPrefixObservation().CopyStorage());}
            foreach(var s in paths){var p=new P([..Raw(s),0,0x7a]);foreach(var op in new[]{"loose","relative","lookup"}){var c=Context();var prior=Buffer("DEST",128,0x6e);P? output=null;Vector(op,c,p,prior,()=>{output=op=="loose"?c.Recovered_ResolveLooseAtF560df(p,prior):op=="relative"?c.Recovered_ResolvePackageRelativeAtF56292(p,prior):c.Recovered_PreparePackageLookupAtF5e850(p,prior).Buffer;},()=>output?.CopyStorage()??[]);}}
            var random=new Random(555);var atoms=new[]{"A","B",".","..","X", "\\", "/", "\u0081"};for(var i=0;i<160;i++){var path=string.Concat(Enumerable.Range(0,random.Next(1,14)).Select(_=>atoms[random.Next(atoms.Length)]));var c=Context();var p=Path(path);Vector("set",c,p,[],()=>c.Recovered_SetPrefixAtF55fa3(p),()=>c.CopyPrefixObservation().CopyStorage());}
        });
        Test("no host I/O native imports or shared static context",()=>{
            var assembly=typeof(C).Assembly;Check(assembly.GetReferencedAssemblies().All(x=>x.Name!.StartsWith("System.",StringComparison.Ordinal)),"BCL only");foreach(var type in assembly.GetTypes())foreach(var method in type.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance))Check(method.GetCustomAttribute<DllImportAttribute>()is null,"no native imports");Check(typeof(C).GetFields(BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic).Length==0,"no static warm prefix");
        });
        var output=args.Length==1?args[0]:throw new ArgumentException("output required");Directory.CreateDirectory(output);File.WriteAllText(System.IO.Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new{status="PASS",scenarios=tests.Count,assertions=checks,passed=tests,originalGsExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");File.WriteAllText(System.IO.Path.Combine(output,"path-vectors.json"),JsonSerializer.Serialize(vectors)+"\n");Console.WriteLine($"PATH_CONTEXT_PASS scenarios={tests.Count} assertions={checks} vectors={vectors.Count}");
    }
}
