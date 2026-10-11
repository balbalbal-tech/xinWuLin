using System.Text.Json;

// Original in-process Host executors + serializer/file/cold bridge tests.
// No BusinessServer, TCP, client, authentication, or user-facing v3 feature.
if(args.Length!=4){Console.Error.WriteLine("USAGE: COMPOSED_SOURCE_ROOT MAPS_PAK FRESH_REPORT_DIRECTORY HISTORICAL_V2_SAVE");return 2;}
if(Directory.Exists(args[2])||File.Exists(args[2])){Console.Error.WriteLine("FAIL fresh_report_directory");return 2;}
Directory.CreateDirectory(args[2]);int checks=0;string current="initialization";var labels=new List<string>();
void Check(bool okay,string label)
{
    current=label;if(!okay)throw new InvalidOperationException(label);
    if(labels.Contains(label,StringComparer.Ordinal))throw new InvalidOperationException("duplicate_test_label");
    checks++;labels.Add(label);Console.WriteLine("PASS "+label);
}
try
{
    BridgeCases.Run(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),Path.GetFullPath(args[3]),Check);
    var report=new{schemaVersion=1,success=true,scope="original-inprocess-executors-and-file-cold-bridge",checks,labels,
        actualTcp=false,actualAuthentication=false,clientIntegrated=false,requestTriggeredCloseEnabled=false};
    File.WriteAllText(Path.Combine(args[2],"RESULT.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
    Console.WriteLine("PASS v3_host_bridge_suite");return 0;
}
catch(Exception e)
{
    // This directory is private execution evidence. Public summary has no save,
    // caller, account or authentication stand-in payload.
    File.WriteAllText(Path.Combine(args[2],"PRIVATE_FAILURE.txt"),e.ToString());
    File.WriteAllText(Path.Combine(args[2],"RESULT.json"),JsonSerializer.Serialize(new{schemaVersion=1,success=false,checks,labels,lastCheckLabel=current,exceptionType=e.GetType().FullName},new JsonSerializerOptions{WriteIndented=true}));
    Console.Error.WriteLine("FAIL "+current);return 1;
}
