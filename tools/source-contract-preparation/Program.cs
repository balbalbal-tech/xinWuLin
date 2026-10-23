using Jianxia2.BusinessHost;

if(args.Length is not (8 or 10))throw new ArgumentException("Expected --input ABS_ENVELOPE --maps ABS_PAK --navigation ABS_NAV --output ABS_NEW_DIRECTORY [--export-fixed-origins true]");
var allowed=new HashSet<string>(StringComparer.Ordinal){"--input","--maps","--navigation","--output","--export-fixed-origins"};
var options=new Dictionary<string,string>(StringComparer.Ordinal);
for(int i=0;i<args.Length;i+=2)
    if(!allowed.Contains(args[i])||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("Unknown or duplicate preparation option");
foreach(string required in new[]{"--input","--maps","--navigation","--output"})
    if(!options.ContainsKey(required))throw new ArgumentException("Missing preparation option: "+required);
bool exportFixedOrigins=options.TryGetValue("--export-fixed-origins",out var exportValue);
if(exportFixedOrigins&&exportValue!="true")throw new ArgumentException("--export-fixed-origins only accepts explicit true");
SourceWorldContractPreparation.PrepareBundle(options["--input"],options["--maps"],options["--navigation"],options["--output"],exportFixedOrigins);
Console.WriteLine("Contracts and launch bundle prepared from validated inputs. No game, listener, save or native roots were started. Normal Startup must revalidate before use.");
