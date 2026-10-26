using System.Globalization;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewConfiguredWorldClientOptions(string Configuration,string Population,string TokenFile,int Port,NewConfiguredWorldNavigationUse NavigationUse=NewConfiguredWorldNavigationUse.NativeOnly,string? NpcSource=null)
{
    public static bool Requested(string[] args)=>args.Any(a=>a.StartsWith("--configured-world",StringComparison.Ordinal));
    public static NewConfiguredWorldClientOptions Parse(string[] args)
    {
        var allowed=new HashSet<string>(StringComparer.Ordinal){NewConfiguredWorldNavigationUseParser.Option,NewConfiguredNpcReadProtocol.SourceOption,"--configured-world-profile","--configured-world-config","--configured-world-population","--configured-world-token-file","--port"};
        var values=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
            if(!allowed.Contains(args[i])||i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal)||!values.TryAdd(args[i],args[i+1]))throw new InvalidDataException("configured_world_client_option");
        string Required(string key)=>values.GetValueOrDefault(key)??throw new InvalidDataException("configured_world_client_required:"+key);
        if(Required("--configured-world-profile")!=NewConfiguredWorldContract.Profile)throw new InvalidDataException("configured_world_client_profile");
        string config=Required("--configured-world-config"),population=Required("--configured-world-population"),token=Required("--configured-world-token-file");
        if(!Path.IsPathFullyQualified(config)||!Path.IsPathFullyQualified(population)||!Path.IsPathFullyQualified(token))throw new InvalidDataException("configured_world_client_absolute");
        if(!int.TryParse(values.GetValueOrDefault("--port","9007"),NumberStyles.None,CultureInfo.InvariantCulture,out int port)||port is <1024 or >65535)throw new InvalidDataException("configured_world_client_port");
        return new(config,population,token,port,NewConfiguredWorldNavigationUseParser.Parse(values.GetValueOrDefault(NewConfiguredWorldNavigationUseParser.Option)),values.TryGetValue(NewConfiguredNpcReadProtocol.SourceOption,out var source)?Path.IsPathFullyQualified(source)?source:throw new InvalidDataException("configured_npc_source_absolute"):null);
    }
}
