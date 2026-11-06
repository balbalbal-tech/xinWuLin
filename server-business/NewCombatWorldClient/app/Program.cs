using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.NewCombatWorldClient;
using XinWuLin.NewCombatWorldProcess;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

internal static class Program
{
    private static void Frame(string kind,WorldClientSession session,ClientAttempt? attempt=null)
    {Console.Out.WriteLine(JsonSerializer.Serialize(new{kind,current=session.Current,pending=session.Pending,canAct=session.CanAct,attempt}));Console.Out.Flush();}
    private static void Witness(string path,WorldClientSession session)
    {
        var assemblies=new[]{typeof(Program).Assembly,typeof(WorldClientSession).Assembly,typeof(WorldService).Assembly,typeof(WorldJournal).Assembly,typeof(SyntheticWorld).Assembly,typeof(NewTestProfile).Assembly,typeof(PhysicalDamageResolver).Assembly};
        var result=new{processId=Environment.ProcessId,serviceProcessId=session.ServiceProcessId,loaded=assemblies.Select(a=>new{name=a.GetName().Name,mvid=a.ManifestModule.ModuleVersionId,path=a.Location,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()})};
        using var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);stream.Write(JsonSerializer.SerializeToUtf8Bytes(result));stream.Flush(true);
    }
    public static int Main(string[] args)
    {
        if(args.Length!=7){Console.Error.WriteLine("interactive|test-exit-before-ack <dotnet> <service-App.dll> <NEW-world> <owned-client-parent> <new-client-witness> <new-service-witness>");return 2;}
        if(args[0] is not("interactive" or "test-exit-before-ack"))return 2;
        try
        {
            using var session=WorldClientSession.Open(args[1],args[2],args[3],args[4],args[6]);Witness(args[5],session);Frame("ready",session);
            if(args[0]=="test-exit-before-ack")WorldClientTestHooks.BeforeAcknowledgment=reply=>
            {
                if(reply.Kind!=WorldReplyKind.Committed)return;
                Console.Out.WriteLine(JsonSerializer.Serialize(new{kind="committed_before_ack",reply}));Console.Out.Flush();Environment.Exit(97);
            };
            while(true)
            {
                string? line=Console.ReadLine();if(line is null||line=="quit")break;
                ClientAttempt result=line switch
                {
                    "attack"=>session.Act(WorldAction.Attack),"left"=>session.Act(WorldAction.Left),"right"=>session.Act(WorldAction.Right),
                    "forward"=>session.Act(WorldAction.Forward),"back"=>session.Act(WorldAction.Back),"respawn"=>session.Act(WorldAction.Respawn),
                    "retry"=>session.Retry(),"read"=>session.ReadCurrent(),"reconnect"=>session.Reconnect(),
                    _=>new(false,session.Pending is not null,"unknown_command",null)
                };
                Frame(line,session,result);
            }
            return 0;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException or ArgumentException or TimeoutException)
        {Console.Error.WriteLine(e.GetType().Name+":"+e.Message);return 1;}
        finally{WorldClientTestHooks.BeforeAcknowledgment=null;}
    }
}
