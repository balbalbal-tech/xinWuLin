using Jianxia2.BusinessHost;
if(args.Length!=4||args[0]!="--input"||args[2]!="--output")throw new ArgumentException("--input ABS_SOURCE_SPEC --output ABS_NEW_DIRECTORY");
SourceJoinExclusionPreparation.Prepare(args[1],args[3]);
Console.WriteLine("Source-pinned NEW join exclusion candidates written; no launch, native entity, listener, game or deployment.");
