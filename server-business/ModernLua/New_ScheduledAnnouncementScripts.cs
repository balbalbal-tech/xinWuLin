using System.Security.Cryptography;
namespace Jianxia2.BusinessScripts;

// Four exact original scripts, no resource inference or UTF8 path conversion.
// Not a general script execution API. Caller owns the real online broadcast.
public sealed class New_ScheduledAnnouncementScripts : IDisposable
{
    private sealed record Pin(uint Id,string Hex,string File,int Length,string Sha);
    private static readonly Pin[] Pins=[
        new(1962429649u,"5c7363726970745cb9abb8e65cb1b1c2ccc1d6c3cbd6f7b5c4b9abb8e62e6c7561","announcement-1.lua",169,"97eb9ec2c65d495100e1dcc9e12bdef9c203493e8219d3286ab30879b4699f56"),
        new(943680673u,"5c7363726970745cb9abb8e65cc7b9c9f1d3aeccecb5c4b9abb8e62e6c7561","announcement-2.lua",173,"ad0b0677a353624b440850f0f7fb4ceb39cc38fdf68649eb6a6b9ecf261cb2bc"),
        new(976442872u,"5c7363726970745cb9abb8e65cd5bdb3a12e6c7561","announcement-3.lua",159,"eb1f02e0b83a13e216ce1b77649dae4a456566aff7c5ed60aa907eb36b9370cc"),
        new(404902687u,"5c7363726970745cb9abb8e65cd5bdb3a1424f53532e6c7561","announcement-4.lua",181,"43e8af1f1a3fcefca0bb2056048fdc5c5e0ac8ccbebee17c4390f0c4c209b732"),
    ];
    private readonly New_FreshTaskGlobalValues globals=new();
    private readonly New_FixedLuaModuleLoader loader;
    private readonly Dictionary<uint,ScheduledByteFunction> functions=[];
    private readonly Action<byte[]> broadcast;
    private readonly Action<string> logFailure;
    private bool disposed;
    public New_ScheduledAnnouncementScripts(string directory,Action<byte[]> broadcast,Action<string> logFailure)
    {
        this.broadcast=broadcast??throw new ArgumentNullException(nameof(broadcast));
        this.logFailure=logFailure??throw new ArgumentNullException(nameof(logFailure));
        var sources=new Dictionary<string,byte[]>(StringComparer.Ordinal);
        foreach(var pin in Pins)
        {
            byte[] raw=File.ReadAllBytes(Path.Combine(directory,pin.File));
            if(raw.Length!=pin.Length||!Convert.ToHexString(SHA256.HashData(raw)).Equals(pin.Sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("scheduled_source_pin_mismatch");
            sources.Add(pin.Hex,raw);
        }
        loader=New_FixedLuaModuleLoader.CreateFixedByteCatalog(path=>sources.TryGetValue(Convert.ToHexString(path).ToLowerInvariant(),out var raw)?(byte[])raw.Clone():throw new NotSupportedException("scheduled_source_not_admitted"),globals);
        try {foreach(var pin in Pins)functions.Add(pin.Id,loader.PrepareScheduledAnnouncement(Convert.FromHexString(pin.Hex),pin.Id));}
        catch{loader.Dispose();globals.Dispose();throw;}
    }
    public void Execute7eda68(uint scriptId,string function,ReadOnlyMemory<byte> argument,int rawEcx)
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        if(function!="main"||!argument.IsEmpty||rawEcx!=-1||!functions.TryGetValue(scriptId,out var actual))throw new NotSupportedException("scheduled_task_domain_not_recovered");
        // Original scheduler ignores normal Lua success/failure result, but NEW
        // mandatory external provider faults retire the whole finite owner.
        try{_ = loader.ExecuteScheduledAnnouncement(actual,broadcast,logFailure);}
        catch{Dispose();throw;}
    }
    public void Dispose(){if(disposed)return;loader.Dispose();globals.Dispose();disposed=true;}
}
