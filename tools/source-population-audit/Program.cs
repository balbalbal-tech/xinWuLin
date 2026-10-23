using Jianxia2.BusinessHost;
if(args.Length is not (4 or 5)||args[0]!="--input"||args[2]!="--output"||(args.Length==5&&args[4]!="--report-only"))throw new ArgumentException("--input ABS_SPEC --output ABS_NEW_DIRECTORY [--report-only]");
int rejected=SourcePopulationAudit.Prepare(args[1],args[3]);
Console.WriteLine($"source maps rejected: {rejected}; report written; runtime not enabled");
return rejected>0&&args.Length==4?2:0;
