using System.Text.Json;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;
public static class BusinessEntry
{
    public static async Task<int> RunAsync(string[] args)
    {
        string? Value(string key){int i=Array.IndexOf(args,key);return i<0?null:i+1<args.Length?args[i+1]:throw new ArgumentException("missing_option_value:"+key);}
        if(args.Contains("--help")){Console.WriteLine("Business profile: --business-data SOURCE/npc-learning --maps VERIFIED/maps_s.pak --data-dir NEW_SAVE [--port 9001] [--import-characters TRUSTED.json]. Loopback only; no 3D map projection. New characters require trusted offline import; no production initial values guessed.");return 0;}
        string save=Value("--data-dir")??throw new ArgumentException("explicit_data_directory_required");
        if(Value("--import-characters") is string import)
        {
            using BusinessStore store=new(save);var input=JsonSerializer.Deserialize<TrustedCharacterImport>(BoundedFile.Read(import,512*1024),BusinessStore.Json)??throw new InvalidDataException("empty_import");var ids=store.Import(input);Console.WriteLine(JsonSerializer.Serialize(new{imported=ids,mode="trusted-offline-import",kind=input.ProvenanceKind}));return 0;
        }
        string data=Value("--business-data")??throw new ArgumentException("explicit_business_script_data_required"),maps=Value("--maps")??throw new ArgumentException("explicit_maps_required");int port=int.Parse(Value("--port")??"9001",System.Globalization.CultureInfo.InvariantCulture);
        using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
        using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
        await using BusinessServer server=new(new(data,save,maps,port));await server.StartAsync();Console.WriteLine($"business-ui listening 127.0.0.1:{server.Port}; real account/character ownership; GS 3D projection unavailable; local test credentials only");
        try{await Task.Delay(Timeout.Infinite,stop.Token);}catch(OperationCanceledException){}return 0;
    }
}
