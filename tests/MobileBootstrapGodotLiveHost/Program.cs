using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost;

// NEW finite test controller for the REAL production TCP Host. The file controls
// advance an explicit test clock or retire the fixed subject; they are not GS
// behavior and do not introduce commands into the production network protocol.
if(args.Length!=4)throw new ArgumentException("SOURCE_ROOT MAPS_PACKAGE GODOT_PROJECTION_JSON FRESH_ABSOLUTE_QA_DIRECTORY");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),projectionPath=Path.GetFullPath(args[2]);
if(!Path.IsPathRooted(args[3]))throw new ArgumentException("absolute_qa_directory_required");
string output=Path.GetFullPath(args[3]);
if(Directory.Exists(output)||File.Exists(output))throw new IOException("fresh_qa_directory_required");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
Directory.CreateDirectory(output);
if(Directory.EnumerateFileSystemEntries(output).Any())throw new IOException("qa_directory_appeared_during_startup");
string commands=Path.Combine(output,"commands"),save=Path.Combine(output,"private-save");
Directory.CreateDirectory(commands);
MobileBootstrapLaunch.PrepareSaveDirectory(save);
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,MaxDepth=4};
var clock=new TestClock();
using var stop=new CancellationTokenSource();
Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
// NEW QA process watchdog. It prevents an unattended test helper becoming a
// persistent server. A fresh run is needed for tests longer than thirty minutes.
stop.CancelAfter(TimeSpan.FromMinutes(30));
BusinessServer? host=null;string outcome="stopped";int next=1;
void Publish(string filename,object data)
{
    string path=Path.Combine(output,filename);
    string pending=path+".pending";
    using(var file=new FileStream(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None))
    {JsonSerializer.Serialize(file,data,json);file.Flush(true);}
    File.Move(pending,path,false);
}
object Diagnostics()
{
    var d=host!.MobileBootstrapDiagnostics;
    return new{d.Accepted,d.Rejected,d.Samples,d.NpcUpdates,d.Cursor,d.Receivers,d.LegacyTickerActive};
}
Publish("owner.json",new{schema="mobile-bootstrap-qa-owned-output-v1",processId=Environment.ProcessId,
    purpose="temporary real Host acceptance only",freshPrivateSave=true,commandTransport="test-only local files; never production network commands"});
try
{
    host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
        AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
        MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotStaticBootstrap)),clock);
    await host.StartAsync();
    Task hostExit=host.WaitForBackgroundExit();
    Publish("ready.json",new{schema="mobile-bootstrap-godot-live-host-v1",profile=MobileBootstrapLaunch.Profile,host="127.0.0.1",port=host.Port,
        processId=Environment.ProcessId,commandDirectory="commands",nextSequence=next,watchdogSeconds=1800,
        productionHost=true,originalGsExecuted=false,clockPolicy="NEW explicit QA logical-clock advance",diagnostics=Diagnostics()});
    Console.WriteLine(JsonSerializer.Serialize(new{status="READY",port=host.Port,report=Path.Combine(output,"ready.json")}));
    while(!stop.IsCancellationRequested)
    {
        string name=next.ToString("D6",System.Globalization.CultureInfo.InvariantCulture);
        string command=Path.Combine(commands,name+".json");
        if(File.Exists(command))
        {
            byte[] bytes=new byte[1025];int count=0;
            using(var file=new FileStream(command,FileMode.Open,FileAccess.Read,FileShare.Read))
                while(count<bytes.Length){int read=file.Read(bytes.AsSpan(count));if(read==0)break;count+=read;}
            if(count>1024)throw new InvalidDataException("qa_command_size_limit");
            using var document=JsonDocument.Parse(bytes.AsMemory(0,count),new JsonDocumentOptions{MaxDepth=4});
            if(document.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("qa_command_object_required");
            var fields=new HashSet<string>(StringComparer.Ordinal);
            foreach(var field in document.RootElement.EnumerateObject())if(!fields.Add(field.Name))throw new InvalidDataException("qa_command_duplicate_field");
            var request=JsonSerializer.Deserialize<Command>(bytes.AsSpan(0,count),json)??throw new InvalidDataException("qa_command_missing");
            var before=host.MobileBootstrapDiagnostics;
            long acceptedBefore=before.Accepted,pollsBefore=before.Accepted+before.Rejected;
            switch(request.Action)
            {
                case "advance":
                    if(request.Milliseconds is <1 or >5000||fields.Count!=2)throw new InvalidDataException("qa_advance_range");
                    clock.Advance(request.Milliseconds);break;
                case "retire":
                    if(request.Milliseconds!=0||fields.Count!=1)throw new InvalidDataException("qa_retire_shape");
                    host.RetireMobileBootstrapObject();break;
                case "stop":
                    if(request.Milliseconds!=0||fields.Count!=1)throw new InvalidDataException("qa_stop_shape");
                    stop.Cancel();break;
                default:throw new InvalidDataException("qa_command_unknown_action");
            }
            // Let the production poll driver observe the logical clock. The
            // sample gate itself, including no-catchup behavior, is unchanged.
            if(request.Action=="advance")
            {
                long deadline=Environment.TickCount64+2000;
                while(host.MobileBootstrapDiagnostics.Accepted+host.MobileBootstrapDiagnostics.Rejected<=pollsBefore)
                {
                    if(Environment.TickCount64>=deadline)throw new TimeoutException("qa_production_poll_not_observed");
                    await Task.Delay(5,stop.Token);
                }
            }
            Publish(Path.Combine("commands",name+".result.json"),new{sequence=next,action=request.Action,
                logicalMilliseconds=clock.ElapsedMilliseconds,acceptedFramesBefore=acceptedBefore,diagnostics=Diagnostics()});
            next=checked(next+1);
        }
        if(stop.IsCancellationRequested)break;
        var delay=Task.Delay(10,stop.Token);
        if(await Task.WhenAny(delay,hostExit)!=delay)
        {await hostExit;throw new IOException("production_host_background_exit");}
        await delay;
    }
}
catch(OperationCanceledException)when(stop.IsCancellationRequested){}
catch(Exception error){outcome="failed";Console.Error.WriteLine(error);throw;}
finally
{
    try{if(host is not null)await host.DisposeAsync();}
    catch{outcome="failed";throw;}
    finally
    {
        if(Directory.Exists(save))Directory.Delete(save,true);
        Publish("stopped.json",new{status=outcome,processedCommands=next-1,logicalMilliseconds=clock.ElapsedMilliseconds,privateSaveRemoved=!Directory.Exists(save),
            productionHost=true,godotVisualAcceptance=false});
    }
}

internal sealed record Command
{
    public required string Action{get;init;}
    public long Milliseconds{get;init;}
}
internal sealed class TestClock:TimeProvider
{
    private long _ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal long ElapsedMilliseconds=>GetTimestamp()/TimeSpan.TicksPerMillisecond;
    internal void Advance(long milliseconds)=>Interlocked.Add(ref _ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));
}
