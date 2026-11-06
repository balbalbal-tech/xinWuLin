using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatJournal;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;
using XinWuLin.NewCombatProcess;

internal static class Program
{
    private static void Witness(string file)
    {
        var assemblies=new[]{typeof(Program).Assembly,typeof(LocalService).Assembly,typeof(JournalStore).Assembly,typeof(TestArena).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly};
        File.WriteAllText(file,JsonSerializer.Serialize(assemblies.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,
            path=a.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()})));
    }
    public static async Task<int> Main(string[] args)
    {
        try
        {
            if(args.Length<2){Console.Error.WriteLine("Usage: App client EXISTING_OWNED_PARENT | App serve EXISTING_OWNED_PARENT");return 2;}
            if(args[0]=="serve")return await Serve(args);
            if(args[0]=="client"&&args.Length==2)return await Interactive(args[1]);
            if(args[0]=="test-client-exit-after-reply"&&args.Length==3)return await TestClientExitAfterReply(args[1],args[2]);
            Console.Error.WriteLine("Unknown mode.");return 2;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetType().Name+": "+e.Message);return 1;}
    }
    private static async Task<int> Serve(string[] args)
    {
        string fault="";
        for(int i=2;i<args.Length;i++)
        {
            if(args[i]=="--witness"&&i+1<args.Length)Witness(args[++i]);
            else if(args[i]=="--test-exit-before-attack")fault="before";
            else if(args[i]=="--test-exit-after-attack")fault="after";
            else throw new ArgumentException("unknown_service_argument");
        }
        var service=new LocalService(args[1]);Stream input=Console.OpenStandardInput(),output=Console.OpenStandardOutput();
        while(true)
        {
            byte[]? line=await Protocol.ReadLine(input,Protocol.MaximumRequestBytes);if(line is null)return 0;
            Request request=Protocol.Decode<Request>(line,Protocol.MaximumRequestBytes);
            if(fault=="before"&&request.Operation==Operation.Attack)Environment.Exit(90);
            Reply reply=service.Handle(request);
            if(fault=="after"&&request.Operation==Operation.Attack&&reply.Kind==ReplyKind.Committed)Environment.Exit(91);
            await Protocol.WriteLine(output,reply,Protocol.MaximumReplyBytes);
        }
    }
    private static void Show(Reply reply)
    {
        Console.WriteLine($"{reply.Kind}: {reply.Code}; scenario {reply.ScenarioId}");
        if(reply.Snapshot is { } s)Console.WriteLine($"A {s.Actors[0].CurrentHp}/{s.Actors[0].MaximumHp} HP | B {s.Actors[1].CurrentHp}/{s.Actors[1].MaximumHp} HP | revision {s.Revision}");
        if(reply.Receipt is { } r)Console.WriteLine($"{(reply.Kind==ReplyKind.Replay?"Historical replay, no new damage":"Committed attack")}: {r.Arithmetic.Outcome}, damage {r.Arithmetic.Damage}, HP {r.Arithmetic.HpBefore}->{r.Arithmetic.HpAfter}, request {r.Command.CommandId}");
    }
    private static async Task<int> Interactive(string parent)
    {
        if(!string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath),"dotnet",StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Launch this explicit demo with dotnet App.dll client PARENT.");
        using var outbox=ClientOutbox.OpenOrCreate(parent);
        using var pipe=PipeClient.Start(Environment.ProcessPath!,typeof(Program).Assembly.Location,parent);
        ArenaSnapshot? snapshot=null;
        Guid? serviceScenario=null;
        Console.WriteLine("NEW isolated local client/service. Temporary synthetic stats; existing game25/27 and old saves are unchanged.");
        Console.WriteLine("Commands: new LEVEL_A LEVEL_B SEED | open SCENARIO_GUID | read | a | b | retry | quit. Real local elapsed cooldown: 750ms, conservative after reopen.");
        async Task<bool> Resolve()
        {
            Request request=outbox.Pending??throw new InvalidOperationException("no_pending_request");
            if((request.Operation is Operation.Attack or Operation.Read)&&serviceScenario!=request.ScenarioId)
            {
                Reply? opened=await pipe.Exchange(new(Protocol.Version,Guid.NewGuid(),Operation.Open,request.ScenarioId));
                if(opened is null||opened.Kind!=ReplyKind.Opened){Console.WriteLine("Cannot verify matching service journal. Original request remains pending.");return false;}
                serviceScenario=request.ScenarioId;
            }
            Reply? reply=await pipe.Exchange(request);
            if(reply is null){Console.WriteLine("Service outcome unknown. Original request remains on disk; restart and retry.");return false;}
            Show(reply);
            if(!reply.Terminal){Console.WriteLine("Retryable/unresolved; no new request admitted.");return false;}
            outbox.Acknowledge(reply);
            if(reply.Snapshot is not null){snapshot=reply.Snapshot;serviceScenario=reply.ScenarioId;}
            return true;
        }
        if(outbox.Pending is { } pending)Console.WriteLine($"Retained unresolved {pending.Operation} request {pending.RequestId}. Type retry.");
        else if(outbox.LastReply?.Snapshot is { } prior)snapshot=prior;
        Stream commands=Console.OpenStandardInput();
        while(await Protocol.ReadLine(commands,Protocol.MaximumRequestBytes) is { } rawLine)
        {
            string line=System.Text.Encoding.UTF8.GetString(rawLine);
            string[] p=line.Split(' ',StringSplitOptions.RemoveEmptyEntries);if(p.Length==0)continue;
            if(p[0]=="quit")return 0;
            if(outbox.Pending is not null){if(p[0]=="retry")await Resolve();else Console.WriteLine("Resolve the retained request first; only retry or quit is available.");continue;}
            Request? request=null;
            if(p.Length==4&&p[0]=="new"&&int.TryParse(p[1],out int a)&&int.TryParse(p[2],out int b)&&uint.TryParse(p[3],out uint seed))
            {Guid id=Guid.NewGuid();request=new(Protocol.Version,id,Operation.Create,id,a,b,seed);}
            else if(p.Length==2&&p[0]=="open"&&Guid.TryParse(p[1],out Guid scenario))request=new(Protocol.Version,Guid.NewGuid(),Operation.Open,scenario);
            else if(p.Length==1&&p[0]=="read"&&snapshot is not null)request=new(Protocol.Version,Guid.NewGuid(),Operation.Read,snapshot.ScenarioId);
            else if(p.Length==1&&p[0] is "a" or "b"&&snapshot is not null)
            {
                int slot=p[0]=="a"?0:1;request=new(Protocol.Version,Guid.NewGuid(),Operation.Attack,snapshot.ScenarioId,AttackerSlot:slot,
                    ExpectedArenaRevision:snapshot.Revision,ExpectedAttackerRevision:snapshot.Actors[slot].Revision,ExpectedTargetRevision:snapshot.Actors[1-slot].Revision);
            }
            if(request is null||!Protocol.ShapeValid(request)){Console.WriteLine("Invalid command or no current scenario. No request sent.");continue;}
            outbox.Prepare(request);await Resolve();
        }
        return 0;
    }
    private static async Task<int> TestClientExitAfterReply(string parent,string witness)
    {
        Witness(witness);
        using var outbox=ClientOutbox.OpenOrCreate(parent);
        using var pipe=PipeClient.Start(Environment.ProcessPath!,typeof(Program).Assembly.Location,parent);
        Guid scenario=Guid.NewGuid();var create=new Request(Protocol.Version,scenario,Operation.Create,scenario,1,1,0);
        outbox.Prepare(create);Reply created=await pipe.Exchange(create)??throw new IOException("test_create_no_reply");outbox.Acknowledge(created);
        var attack=new Request(Protocol.Version,Guid.NewGuid(),Operation.Attack,scenario);
        outbox.Prepare(attack);Reply committed=await pipe.Exchange(attack)??throw new IOException("test_attack_no_reply");
        if(committed.Kind!=ReplyKind.Committed)throw new InvalidOperationException("test_attack_not_committed");
        // Intent remains durable. The app exits before recording the acknowledgment, not after
        // manufacturing a receipt or applying damage locally.
        Environment.Exit(92);return 3;
    }
}
