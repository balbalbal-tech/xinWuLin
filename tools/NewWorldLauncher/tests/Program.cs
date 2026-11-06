using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using XinWuLin.NewWorldLauncher;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;
internal static class Program
{
    private static string app="",godot="",service="",project="",fixtures="";private static int checks,groups;private static readonly List<string> names=new();private static readonly List<object> children=new();
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Check(bool b,string n){if(!b)throw new InvalidOperationException(n);checks++;names.Add(n);Console.WriteLine("PASS "+n);}
    private sealed record Reply(int Exit,string Stdout,string Stderr);
    private static Reply Run(string tag,string mode,string subject,params string[] tail)
    {
        var info=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(string a in new[]{app,mode,fixtures,Environment.ProcessPath!,godot,service,project,subject}.Concat(tail))info.ArgumentList.Add(a);
        using var p=Process.Start(info)??throw new IOException("launcher_start_failed");var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
        if(!p.WaitForExit(15000)){p.Kill(true);throw new TimeoutException("launcher_test_exit");}var r=new Reply(p.ExitCode,output.GetAwaiter().GetResult(),error.GetAwaiter().GetResult());
        File.WriteAllText(Path.Combine(fixtures,tag+".stdout.jsonl"),r.Stdout);File.WriteAllText(Path.Combine(fixtures,tag+".stderr"),r.Stderr);children.Add(new{tag,process=p.Id,exit=r.Exit,stdout=tag+".stdout.jsonl",stderr=tag+".stderr"});return r;
    }
    private static JsonElement[] Frames(Reply r)=>r.Stdout.Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(line=>{using var d=JsonDocument.Parse(line);return d.RootElement.Clone();}).ToArray();
    private static void Test()
    {
        groups++;var create=Run("create","create","1","1","0","120");Check(create.Exit==0&&create.Stderr.Length==0,"actual launcher create and default GUI exit0");var frames=Frames(create);Check(frames.Length==2&&frames[0].GetProperty("stage").GetString()=="verified_NEW_session"&&frames[1].GetProperty("stage").GetString()=="gui_exit","launcher records verified session before actual GUI exit");
        Guid id=frames[0].GetProperty("sessionId").GetGuid();string session=frames[0].GetProperty("sessionDirectory").GetString()!;var paths=new LaunchPaths(Environment.ProcessPath!,godot,service,project);var selection=WorldLauncher.Resume(fixtures,id,paths);
        Check(selection.Current.Revision==0&&selection.Current.Target.Hp==100&&selection.Current.Owner.Level==1,"created NEW world is expected fresh profile");
        string box=Path.Combine(selection.ClientDirectory,"new-world-client-outbox-v1-"+selection.Descriptor.WorldId.ToString("N"));Check(File.Exists(Path.Combine(box,"manifest.json"))&&!Directory.EnumerateFiles(box,"*.request.json").Any(),"default GUI initialized exact same empty NEW outbox");
        string guiError=frames[1].GetProperty("StandardErrorFile").GetString()!;Check(File.ReadAllText(guiError).Length==0,"normal default GUI emitted no stderr");
        byte[] descriptor=File.ReadAllBytes(Path.Combine(session,"session.json"));byte[] initialBox=File.ReadAllBytes(Path.Combine(box,"manifest.json"));
        var live=WorldService.Open(selection.WorldDirectory);using(live.Service!)
        {Check(live.Accepted,"real local service opens created world for explicit test mutation");var hit=live.Service!.Handle(WorldWire.Request(live.Current!,WorldAction.Attack));Check(hit.Kind==WorldReplyKind.Committed&&hit.Current!.Target.Hp==80,"actual NEW service test hit commits20 before resume");}
        byte[] commit=File.ReadAllBytes(Path.Combine(selection.WorldDirectory,"00000000000000000001.json"));
        groups++;var resume=Run("resume","resume",id.ToString(),"120");Check(resume.Exit==0&&resume.Stderr.Length==0,"second actual launcher resumes and exits GUI0");var reopened=Frames(resume);Check(reopened[0].GetProperty("sessionId").GetGuid()==id&&reopened[0].GetProperty("worldId").GetGuid()==selection.Descriptor.WorldId,"resume keeps exact session and world identities");
        Check(reopened[0].GetProperty("revision").GetInt64()==1&&reopened[0].GetProperty("hp").GetInt32()==80,"resume reads damaged HP80 rather than fresh reset");
        Check(File.ReadAllBytes(Path.Combine(session,"session.json")).AsSpan().SequenceEqual(descriptor)&&File.ReadAllBytes(Path.Combine(box,"manifest.json")).AsSpan().SequenceEqual(initialBox),"descriptor and outbox header remain exact on resume");
        Check(File.ReadAllBytes(Path.Combine(selection.WorldDirectory,"00000000000000000001.json")).AsSpan().SequenceEqual(commit)&&Directory.GetFiles(selection.WorldDirectory,"000*.json").Length==1,"GUI resume creates no combat transaction");
        Check(Directory.GetDirectories(fixtures,WorldLauncher.Prefix+"*").Length==1,"resume creates no replacement session");
        groups++;int roots=Directory.GetDirectories(fixtures,WorldLauncher.Prefix+"*").Length;var missing=Run("missing","resume",Guid.NewGuid().ToString(),"120");Check(missing.Exit==1&&missing.Stdout.Length==0,"missing session fails before verified launch without create fallback");
        var invalidSmoke=Run("invalid-smoke","create","1","1","0","1");Check(invalidSmoke.Exit==1&&Directory.GetDirectories(fixtures,WorldLauncher.Prefix+"*").Length==roots,"invalid smoke argument is rejected before NEW creation");
        string record=Path.Combine(session,"session.json");File.WriteAllBytes(Path.Combine(fixtures,"descriptor-original-preserved.json"),descriptor);
        try
        {
            File.WriteAllBytes(record,descriptor.Concat(new byte[]{32}).ToArray());var noncanonical=Run("noncanonical","resume",id.ToString(),"120");Check(noncanonical.Exit==1&&noncanonical.Stdout.Length==0,"noncanonical descriptor fails closed without GUI");
            var d=WorldWire.Decode<LaunchDescriptor>(descriptor,16384);File.WriteAllBytes(record,WorldWire.Encode(d with{ServiceFingerprint=new string('0',64)}));var incompatible=Run("fingerprint","resume",id.ToString(),"120");Check(incompatible.Exit==1&&incompatible.Stdout.Length==0,"changed service fingerprint fails closed rather than silently upgrading");
            File.WriteAllBytes(record,WorldWire.Encode(d with{OwnerId=Guid.NewGuid()}));var wrongOwner=Run("owner","resume",id.ToString(),"120");Check(wrongOwner.Exit==1&&wrongOwner.Stdout.Length==0,"descriptor owner mismatch against real service fails before GUI");
        }
        finally{File.WriteAllBytes(record,descriptor);}
        Check(File.ReadAllBytes(Path.Combine(selection.WorldDirectory,"00000000000000000001.json")).AsSpan().SequenceEqual(commit)&&WorldLauncher.Resume(fixtures,id,paths).Current.Target.Hp==80,"all negative cases retain world and restored original descriptor");
        Check(Directory.GetDirectories(fixtures,WorldLauncher.Prefix+"*").Length==roots,"negative resume never adds a fresh session");
    }
    private static object[] Loaded()=>new[]{typeof(Program).Assembly,typeof(WorldLauncher).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>(object)new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Hash(File.ReadAllBytes(a.Location))}).ToArray();
    public static int Main(string[] args)
    {
        if(args.Length!=6)throw new ArgumentException("launcher App, Godot, service App, existing exact UI project, fresh fixtures, RESULT required");app=Path.GetFullPath(args[0]);godot=Path.GetFullPath(args[1]);service=Path.GetFullPath(args[2]);project=Path.GetFullPath(args[3]);fixtures=Path.GetFullPath(args[4]);Directory.CreateDirectory(fixtures);bool passed=false;string? failure=null;
        try{Test();passed=true;}catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        File.WriteAllText(args[5],JsonSerializer.Serialize(new{passed,groups,assertions=checks,names,failure,children,loaded=Loaded(),scope="NEW real launcher/service/default GUI initialization only; no actual game or old save access; negative tests mutate only newly created descriptor and restore original."},new JsonSerializerOptions{WriteIndented=true}));return passed?0:1;
    }
}
