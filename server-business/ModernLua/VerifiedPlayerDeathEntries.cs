using System.Security.Cryptography;
namespace Jianxia2.BusinessScripts;

// Full original root and complete construction dependencies, without gameplay invocation.
public sealed class VerifiedPlayerDeathEntries(string directory)
{
    public const string ModulePath = @"\script\global\player_death_punish.lua";
    private static readonly IReadOnlyDictionary<string,(string File,int Size,string Sha)> Sources =
        new Dictionary<string,(string,int,string)>(StringComparer.Ordinal)
        {
            [@"\script\global\player_death_punish.lua"]=("script__global__player_death_punish.lua",6714,"2ac294353f2d20a0b000fd22aad648ffd0c06669631048020eb921f58b33d99c"),
            [@"\script\global\battlefield_callback.lua"]=("script__global__battlefield_callback.lua",3015,"0720e0ee0d67ea5e36e72220a4d88793dcb6dc4ce543ca60037572c2f90043c9"),
            [@"\script\online\zgc_public_fun.lua"]=("script__online__zgc_public_fun.lua",25859,"a275a80b3d0fe3cd004abae4a927f53e73928846fddbb4700a4e4b3897a31849"),
            [@"\script\online\jpz_event\first_tong\first_tong_func.lua"]=("script__online__jpz_event__first_tong__first_tong_func.lua",1845,"d5289d0c927b83fff77832b347db4d81f7afa33bcf815ccee240ad39dcd7f261"),
            [@"\script\online\zgc_public_virable.lua"]=("script__online__zgc_public_virable.lua",11422,"d359c806bf92fdeb0418f4d4f1531c598edd27eea988f253717f4bd8cb590440"),
            [@"\script\online\jpz_event\first_tong\first_tong_head.lua"]=("script__online__jpz_event__first_tong__first_tong_head.lua",848,"45ac694e100093232776dacf5e65f39dd501bdfe40388dcd880635ef637b4f6b"),
        };
    public byte[] Read(string path)
    {
        if (!Sources.TryGetValue(path, out var source)) throw new NotSupportedException("player_death_fixed_source_path");
        byte[] bytes = File.ReadAllBytes(Path.Combine(directory, source.File));
        if (bytes.Length != source.Size || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != source.Sha)
            throw new InvalidDataException("player_death_fixed_source_identity");
        return bytes;
    }
}
