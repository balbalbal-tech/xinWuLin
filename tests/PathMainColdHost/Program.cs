using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("root maps output port required");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);int port=int.Parse(args[3]);
Directory.CreateDirectory(output);string save=Path.Combine(output,"private-save");int generation=0,replaceFaults=0,shutdownRefusals=0;
var events=new List<object>();BusinessServer? host=null;
void Atomic(string name,string value){string path=Path.Combine(output,name);File.WriteAllText(path+".tmp",value);File.Move(path+".tmp",path,true);}
void WriteTrace()=>Atomic("host-trace.json",JsonSerializer.Serialize(new{generation,replaceFaults,shutdownRefusals,events},new JsonSerializerOptions{WriteIndented=true}));
void Fault(string phase)
{
    var store=host!.Store;var proposed=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(store.State,BusinessStore.Json),BusinessStore.Json)!;
    bool reached=false;store.AfterWholeTransitionReplace=()=>{reached=true;throw new IOException("path_main_live_publication_fault");};
    try{store.WritePreparedWholeTransition(proposed,PreparedWholeTransition.Fingerprint(store.State));}catch(IOException){}finally{store.AfterWholeTransitionReplace=null;}
    if(!reached||!store.WholeTransitionUnpublished)throw new Exception("fault_not_reached");replaceFaults++;events.Add(new{kind="fault",phase,generation});WriteTrace();
}
async Task Start()
{
    host=new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,port,
        AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),AdventurePathEnabled:true));
    host.BeforeHandle=p=>
    {
        if(p.Opcode is >=PathMovementOp.Negotiate and <=PathMovementOp.HeartbeatAck||p.Opcode==AdventureMovementOp.Move)
        {events.Add(new{kind="request",opcode=p.Opcode,id=p.Json<Versioned>().RequestId,generation});WriteTrace();}
        if(p.Opcode!=Op.Ping)return;
        var id=p.Json<EmptyRequest>().RequestId;
        if(id=="main_cold_fault_heartbeat")Fault("before-heartbeat");
        if(id=="main_cold_arm_intent")host.AfterPathCommandForTest=()=>{host.AfterPathCommandForTest=null;Fault("inside-intent");};
    };
    await host.StartAsync();generation++;WriteTrace();Atomic("ready.json",JsonSerializer.Serialize(new{generation,port}));
}
async Task Stop()
{
    if(host is null)return;
    try{await host.DisposeAsync();}catch(Exception e)when(e.ToString().Contains("unpublished_snapshot",StringComparison.Ordinal)){shutdownRefusals++;}
    host=null;WriteTrace();
}
await Start();
try
{
    while(!File.Exists(Path.Combine(output,"stop.request")))
    {
        if(File.Exists(Path.Combine(output,"restart.request")))
        {File.Delete(Path.Combine(output,"restart.request"));await Stop();await Start();}
        await Task.Delay(25);
    }
}
finally{await Stop();File.WriteAllText(Path.Combine(output,"host-stopped.json"),JsonSerializer.Serialize(new{generation,replaceFaults,shutdownRefusals,stopped=true}));}
