using Jianxia2.SourcePresentationAuthoring;
if(args.Length!=6)throw new ArgumentException("--input ABS_REQUEST --input-sha256 REVIEWED_SHA256 --output ABS_NEW_DIRECTORY");
var options=new Dictionary<string,string>(StringComparer.Ordinal);
for(int i=0;i<args.Length;i+=2)
 if(args[i] is not ("--input" or "--input-sha256" or "--output")||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("authoring_option");
SourcePresentationAuthor.Run(options["--input"],options["--input-sha256"],options["--output"]);
Console.WriteLine("Offline presentation bundle prepared and revalidated. READY is not game acceptance; no process was started.");
