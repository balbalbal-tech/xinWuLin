using Jianxia2.BusinessHost;

if(args.Length!=8)throw new ArgumentException("Expected --input ABS_ENVELOPE --maps ABS_PAK --navigation ABS_NAV --output ABS_NEW_DIRECTORY");
var allowed=new HashSet<string>(StringComparer.Ordinal){"--input","--maps","--navigation","--output"};
var options=new Dictionary<string,string>(StringComparer.Ordinal);
for(int i=0;i<args.Length;i+=2)
    if(!allowed.Contains(args[i])||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("Unknown or duplicate preparation option");
SourceWorldContractPreparation.PrepareBundle(options["--input"],options["--maps"],options["--navigation"],options["--output"]);
Console.WriteLine("Contracts and launch bundle prepared from validated inputs. No game, listener, save or native roots were started. Normal Startup must revalidate before use.");
