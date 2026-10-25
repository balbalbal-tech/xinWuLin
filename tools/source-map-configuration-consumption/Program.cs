using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;

if(args.Length!=2)throw new ArgumentException("CATALOG_GZIP CONFIG_ROOT");
byte[] bytes=File.ReadAllBytes(args[0]);
using var stream=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);
using var document=JsonDocument.Parse(stream);
int explicitBindings=0,blocked=0;
foreach(var row in document.RootElement.GetProperty("maps").EnumerateArray())
{
    string key=row.GetProperty("key").GetString()!;
    if(row.GetProperty("clientBinding").ValueKind==JsonValueKind.Null)
    {
        try{_=SourceMapConfigurationSelection.Select(bytes,key);throw new Exception("unknown binding accepted");}
        catch(InvalidDataException error) when(error.Message=="map_configuration_client_binding_unknown:"+key){blocked++;}
        continue;
    }
    var selected=SourceMapConfigurationSelection.Select(bytes,key);
    var binding=row.GetProperty("clientBinding");
    if(selected.ConfigurationSha256!=binding.GetProperty("configurationSha256").GetString()||
        selected.NavigationSha256!=binding.GetProperty("navigationSha256").GetString()||selected.ActivatesMap)
        throw new Exception("selection schema mismatch");
    // Find exact original configuration by its content digest, not by map ID or filename convention.
    var matching=Directory.EnumerateFiles(Path.Combine(args[1],"source-single-map"),"*.json")
        .Select(File.ReadAllBytes).Where(b=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()==selected.ConfigurationSha256).ToArray();
    if(matching.Length!=1)throw new Exception("original configuration witness missing or ambiguous");
    var witnesses=new Dictionary<string,ReadOnlyMemory<byte>>{[selected.ConfigurationSha256]=matching[0]};
    try{_=selected.ResolveSnapshots(witnesses,32768,64*1024*1024);throw new Exception("missing navigation accepted");}
    catch(InvalidDataException error) when(error.Message=="map_configuration_witness_missing:"+selected.NavigationSha256){}
    witnesses[selected.ConfigurationSha256]=new byte[]{1};
    try{_=selected.ResolveSnapshots(witnesses,32768,64*1024*1024);throw new Exception("altered profile accepted");}
    catch(InvalidDataException error) when(error.Message=="map_configuration_witness_pin"){}
    explicitBindings++;
}
if(explicitBindings!=2||blocked!=691)throw new Exception("pinned coverage drift");
foreach(string key in new[]{"100",SourceMapConfigurationSelection.SourceRevision+":0100","10997606fbcb870f23762487239e6a5fa9f7db72:100"})
{
    try{_=SourceMapConfigurationSelection.Select(bytes,key);throw new Exception("invalid key accepted");}
    catch(InvalidDataException error) when(error.Message=="map_configuration_full_source_key_required"){}
}
byte[] changed=bytes.ToArray();changed[^1]^=1;
try{_=SourceMapConfigurationSelection.Select(changed,SourceMapConfigurationSelection.SourceRevision+":100");throw new Exception("altered catalog accepted");}
catch(InvalidDataException error) when(error.Message=="map_configuration_catalog_pin"){}
Console.WriteLine(JsonSerializer.Serialize(new{status="configuration-schema-pass",sourceKeys=explicitBindings+blocked,explicitBindings,unknownBindingsBlocked=blocked,
    originalProfileWitnesses=explicitBindings,catalogSha256=SourceMapConfigurationSelection.CatalogSha256,
    runtimeActivation=false,fullHostBuild=false,gameplayTestsRun=false,navigationOrPackagePreparationRun=false}));
