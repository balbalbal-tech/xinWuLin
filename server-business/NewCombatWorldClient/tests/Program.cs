using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using XinWuLin.NewCombatWorldClient;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static string clientApp="",serviceApp="",fixtures="";private static int checks,groups;
    private static readonly List<string> names=new();private static readonly List<object> children=new();
    private static void Check(bool b,string n){if(!b)throw new InvalidOperationException(n);checks++;names.Add(n);Console.WriteLine("PASS "+n);}
    private static string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))).ToLowerInvariant();
    private static WorldJournal Fresh()
    {var r=WorldJournal.CreateNew(fixtures,new(Guid.NewGuid(),1,1,Guid.NewGuid(),1,Guid.NewGuid(),1,0));if(!r.Accepted||r.Store is null)throw new IOException(r.Code);return r.Store;}
    private static Process Start(string mode,string world,string clientParent,string tag)
    {
        var p=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        foreach(string a in new[]{clientApp,mode,Environment.ProcessPath!,serviceApp,world,clientParent,Path.Combine(fixtures,tag+".client-witness.json"),Path.Combine(fixtures,tag+".service-witness.json")})p.ArgumentList.Add(a);
        return Process.Start(p)??throw new IOException("client_start_failed");
    }
    private static JsonElement Frame(Process p,List<string> log)
    {string? line=p.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(7)).GetAwaiter().GetResult();if(line is null)throw new IOException("client_output_ended");log.Add(line);using var d=JsonDocument.Parse(line);return d.RootElement.Clone();}
    private static JsonElement Send(Process p,string command,List<string> log)
    {p.StandardInput.WriteLine(command);p.StandardInput.Flush();return Frame(p,log);}
    private static int Hp(JsonElement frame)=>frame.GetProperty("current").GetProperty("Target").GetProperty("Hp").GetInt32();
    private static bool Pending(JsonElement frame)=>frame.GetProperty("pending").ValueKind!=JsonValueKind.Null;
    private static void Finish(Process p,int expected,string tag,List<string> transcript,bool closeInput)
    {
        if(closeInput)p.StandardInput.Close();if(!p.WaitForExit(7000)){p.Kill(true);throw new TimeoutException("client_exit");}
        string tail=p.StandardOutput.ReadToEnd(),error=p.StandardError.ReadToEnd();if(tail.Length>0)transcript.Add(tail);
        File.WriteAllLines(Path.Combine(fixtures,tag+".transcript.jsonl"),transcript);File.WriteAllText(Path.Combine(fixtures,tag+".stderr"),error);children.Add(new{tag,exit=p.ExitCode,stderr=error});Check(p.ExitCode==expected,"actual client "+tag+" exit "+expected);p.Dispose();
    }
    private static void AwaitOldServiceExit(string clientWitness)
    {
        using var doc=JsonDocument.Parse(File.ReadAllBytes(clientWitness));int pid=doc.RootElement.GetProperty("serviceProcessId").GetInt32();bool ended=false;
        for(int n=0;n<100;n++)
        {
            try{using var p=Process.GetProcessById(pid);if(p.HasExited){ended=true;break;}}
            catch(ArgumentException){ended=true;break;}
            Thread.Sleep(20);
        }
        // Some container init processes retain zombies. The next real service lease/open is decisive.
        File.WriteAllText(Path.Combine(fixtures,"old-service-observation.json"),JsonSerializer.Serialize(new{pid,observedExited=ended,scope="PID observation only; later exclusive service open verifies lease release"}));
    }
    private static void Run()
    {
        groups++;var world=Fresh();string clientParent=Path.Combine(fixtures,"client");Directory.CreateDirectory(clientParent);var initial=world.Read().Current!;
        string outbox=Path.Combine(clientParent,WorldOutbox.Prefix+initial.WorldId.ToString("N"));var firstLog=new List<string>();Process first=Start("test-exit-before-ack",world.StorePath,clientParent,"first");Guid original;
        try
        {
            var ready=Frame(first,firstLog);Check(Hp(ready)==100&&!Pending(ready)&&ready.GetProperty("canAct").GetBoolean(),"first real client ready with fresh world");
            var committed=Send(first,"attack",firstLog);Check(committed.GetProperty("kind").GetString()=="committed_before_ack","real client receives committed reply before deliberate exit");
            var reply=committed.GetProperty("reply");original=reply.GetProperty("RequestId").GetGuid();Check(reply.GetProperty("Current").GetProperty("Target").GetProperty("Hp").GetInt32()==80,"real service committed actual damage20 before ack");
        }
        finally{Finish(first,97,"first",firstLog,false);}
        AwaitOldServiceExit(Path.Combine(fixtures,"first.client-witness.json"));
        Check(File.Exists(Path.Combine(outbox,"000001.request.json"))&&!File.Exists(Path.Combine(outbox,"000001.reply.json")),"disk retains exact unacknowledged request after client exit");
        Check(world.Read().Current!.Target.Hp==80&&world.Read().Current!.Revision==1,"one actual world commit survived client exit");
        string preserved=Path.Combine(fixtures,"AFTER-EXIT-BEFORE-REOPEN");Directory.CreateDirectory(preserved);var evidence=new List<object>();
        foreach(var item in new[]{(world.StorePath,"manifest.json","world-manifest.json"),(world.StorePath,"00000000000000000001.json","world-commit1.json"),(outbox,"manifest.json","outbox-manifest.json"),(outbox,"000001.request.json","outbox-request1.json")})
        {string source=Path.Combine(item.Item1,item.Item2),target=Path.Combine(preserved,item.Item3);File.Copy(source,target,false);evidence.Add(new{source,preserved=target,sha256=Hash(source)});}
        File.WriteAllText(Path.Combine(fixtures,"INTERMEDIATE-PREFIX.json"),JsonSerializer.Serialize(new{original,files=evidence,ackAbsent=!File.Exists(Path.Combine(outbox,"000001.reply.json"))}));

        groups++;var secondLog=new List<string>();Process second=Start("interactive",world.StorePath,clientParent,"second");
        try
        {
            var ready=Frame(second,secondLog);Check(Hp(ready)==80&&Pending(ready)&&ready.GetProperty("pending").GetProperty("RequestId").GetGuid()==original&&!ready.GetProperty("canAct").GetBoolean(),"second real client restores pending original ID and currentHP80");
            var blocked=Send(second,"attack",secondLog);Check(Pending(blocked)&&!blocked.GetProperty("canAct").GetBoolean()&&!File.Exists(Path.Combine(outbox,"000002.request.json")),"new attack blocked while original ID unresolved");
            using(var hold=new FileStream(Path.Combine(world.StorePath,"writer.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {var busy=Send(second,"retry",secondLog);Check(Pending(busy)&&!busy.GetProperty("canAct").GetBoolean()&&!File.Exists(Path.Combine(outbox,"000001.reply.json")),"transient real writer busy keeps original pending identity");}
            var read=Send(second,"read",secondLog);Check(Hp(read)==80&&Pending(read)&&!read.GetProperty("canAct").GetBoolean(),"successful read does not abandon unresolved request");
            var retry=Send(second,"retry",secondLog);var a=retry.GetProperty("attempt");Check(!Pending(retry)&&retry.GetProperty("canAct").GetBoolean()&&Hp(retry)==80&&a.GetProperty("Reply").GetProperty("Kind").GetInt32()==(int)WorldReplyKind.Replay,"same ID replay acknowledged with no second damage");
            Check(a.GetProperty("Reply").GetProperty("RequestId").GetGuid()==original&&File.Exists(Path.Combine(outbox,"000001.reply.json")),"original request identity is the persisted acknowledgment");
            Thread.Sleep(800);var next=Send(second,"attack",secondLog);Check(Hp(next)==60&&!Pending(next)&&next.GetProperty("attempt").GetProperty("Reply").GetProperty("Kind").GetInt32()==(int)WorldReplyKind.Committed,"new request only after ack and cooldown changesHP80to60");
            var nothing=Send(second,"retry",secondLog);Check(Hp(nothing)==60&&!Pending(nothing),"retry after completion makes no new operation");
        }
        finally{Finish(second,0,"second",secondLog,true);}
        Check(world.Read().Current!.Revision==2&&world.Read().Current!.Target.Hp==60,"actual client chain ends exactly two world commits");
        using(var recovered=WorldOutbox.OpenOrCreate(clientParent,world.Read().Current!))Check(recovered.Pending is null&&recovered.LastReply!.Current!.Target.Hp==60,"complete outbox reopens acknowledged current state");

        groups++;var isolated=Fresh();string directParent=Path.Combine(fixtures,"direct-client");Directory.CreateDirectory(directParent);var observed=isolated.Read().Current!;var request=WorldWire.Request(observed,WorldAction.Left);var service=WorldService.Open(isolated.StorePath);Check(service.Accepted,"direct correlation service opens");
        using(service.Service!)using(var box=WorldOutbox.OpenOrCreate(directParent,observed))
        {
            box.Prepare(observed,request);var reply=service.Service!.Handle(request);Check(reply.Kind==WorldReplyKind.Committed,"actual move reply for outbox correlation");
            bool wrong=false;try{box.Acknowledge(reply with{RequestId=Guid.NewGuid()});}catch(InvalidOperationException){wrong=true;}
            Check(wrong&&box.Pending==request,"wrong response ID never acknowledges");
            bool unavailable=false;try{box.Acknowledge(reply with{Kind=WorldReplyKind.Pending,Receipt=null,Current=null});}catch(InvalidOperationException){unavailable=true;}
            Check(unavailable&&box.Pending==request,"pending response never acknowledges");
            box.Acknowledge(reply);Check(box.Pending is null&&box.LastReply!.Current!.OwnerPosition.X==-.5,"matching stored direction acknowledges once");
            bool reused=false;try{box.Prepare(reply.Current!,WorldWire.Request(reply.Current!,WorldAction.Right,request.RequestId));}catch(InvalidOperationException){reused=true;}
            Check(reused,"completed request ID cannot be reused for another direction");
        }

        groups++;var corruptWorld=Fresh();string corruptParent=Path.Combine(fixtures,"corrupt-client");Directory.CreateDirectory(corruptParent);var cs=corruptWorld.Read().Current!;string root;
        using(var b=WorldOutbox.OpenOrCreate(corruptParent,cs)){b.Prepare(cs,WorldWire.Request(cs,WorldAction.Attack));root=b.RootPath;}
        string file=Path.Combine(root,"000001.request.json");File.Copy(file,Path.Combine(fixtures,"corrupt-original-request-preserved.json"),false);File.WriteAllText(file,File.ReadAllText(file)+" ");
        bool denied=false;try{using var b=WorldOutbox.OpenOrCreate(corruptParent,cs);}catch(JsonException){denied=true;}
        Check(denied&&!File.Exists(Path.Combine(root,"000001.reply.json")),"noncanonical outbox refuses reopen rather than discarding pending");
        Check(corruptWorld.Read().Current!.Revision==0&&corruptWorld.Read().Current!.Target.Hp==100,"invalid local outbox made no world attack");
    }
    public static int Main(string[] args)
    {
        if(args.Length!=4)throw new ArgumentException("Client App, service App, fresh fixtures, RESULT required");clientApp=Path.GetFullPath(args[0]);serviceApp=Path.GetFullPath(args[1]);fixtures=Path.GetFullPath(args[2]);Directory.CreateDirectory(fixtures);bool passed=false;string? failure=null;
        try{Run();passed=true;}catch(Exception e){failure=e.ToString();Console.Error.WriteLine(e);}
        var loaded=new[]{typeof(Program).Assembly,typeof(WorldClientSession).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly}.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Hash(a.Location)});
        File.WriteAllText(args[3],JsonSerializer.Serialize(new{passed,groups,assertions=checks,names,failure,children,loaded,scope="Explicit NEW local client/outbox and real pipe service only. No current game/old saves/authentication/power-loss guarantee."},new JsonSerializerOptions{WriteIndented=true}));return passed?0:1;
    }
}
