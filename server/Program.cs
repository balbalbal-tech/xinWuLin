using Jianxia2.Server;
if(args.Contains("--business-runtime")){Environment.ExitCode=await Jianxia2.BusinessHost.BusinessEntry.RunAsync(args);return;}
string? Value(string option){int i=Array.IndexOf(args,option);return i>=0&&i+1<args.Length?args[i+1]:null;}
if(args.Contains("--help")){Console.WriteLine("Jianxia2 legacy demo server v1 (loopback only)\n--listen 127.0.0.1 [--allow-insecure-network] --port 9001 --data-dir PATH --rules PATH --map PATH --catalog PATH --world-rules PATH --economy-rules PATH --dungeon-rules PATH --unity-runtime --unity-data PATH [--unity-combat --native-combat-rules PATH]\nHistorical demo fixture; the full GS reconstruction startup has not been validated.\nRules and extension opcodes are a new design. No original game service is contacted.");return;}
int port=int.TryParse(Value("--port"),out int parsed)?parsed:9001;
if(port<0||port>65535)throw new ArgumentException("invalid_port");
string rules=Value("--rules")??Path.Combine(AppContext.BaseDirectory,"data","game_rules.json");
var options=new ServerOptions{UnityRuntime=args.Contains("--unity-runtime"),UnityCombat=args.Contains("--unity-combat"),NativeCombatRulesPath=Value("--native-combat-rules"),UnityDataDirectory=Value("--unity-data"),Port=port,ListenAddress=Value("--listen")??"127.0.0.1",AllowInsecureNetwork=args.Contains("--allow-insecure-network"),DataDirectory=Value("--data-dir")??Path.Combine(AppContext.BaseDirectory,"runtime"),RulesPath=rules,NavigationPath=Value("--map"),CatalogPath=Value("--catalog"),WorldRulesPath=Value("--world-rules"),EconomyRulesPath=Value("--economy-rules"),DungeonRulesPath=Value("--dungeon-rules")};
using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
using var termination=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,context=>{context.Cancel=true;stop.Cancel();});
await using var server=new GameServer(options);await server.StartAsync(stop.Token);
if(options.AllowInsecureNetwork)Console.WriteLine("WARNING: legacy demo insecure transport explicitly enabled; no TLS. Use local test credentials only. This is not production-secure hosting.");
Console.WriteLine($"Jianxia2 legacy demo v1 ready: {options.ListenAddress}:{server.Port}; map={server.Rules.MapId}; rules={server.Rules.Ruleset}; legacy demo only; not a GS reconstruction readiness result");
Console.WriteLine("Legacy demo: local test credentials only. Passwords and session tickets are never logged. Press Ctrl+C for atomic save and shutdown.");
try{await Task.Delay(Timeout.Infinite,stop.Token);}catch(OperationCanceledException){}
await server.StopAsync();Console.WriteLine("Server stopped; state saved. (legacy demo)");
