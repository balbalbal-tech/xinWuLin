using System.Security.Cryptography;
namespace Jianxia2.BusinessScripts;

// Complete fixed module bodies. Business functions are defined, never invoked by this reader.
public sealed class VerifiedOfflineLiveEntries(string directory)
{
    public const string ModulePath = @"\script\global\offlinelive.lua";
    private static readonly IReadOnlyDictionary<string,(string File,int Size,string Sha)> Sources =
        new Dictionary<string,(string,int,string)>(StringComparer.Ordinal)
        {
            [@"\script\global\offlinelive.lua"]=("script__global__offlinelive.lua",3712,"371b4e0540313f6eb4748018de64720922347d45504023478b525f4882f880e5"),
            [@"\script\online\viet_event\ip_bonus\ip_head.lua"]=("script__online__viet_event__ip_bonus__ip_head.lua",6506,"7cc00023fc3f1d6feacdee8cf7fd981259e0bf7ee5d6cd06de0bcbf92d83d279"),
            [@"\settings\static_script\meridian\item_julingwan.lua"]=("settings__static_script__meridian__item_julingwan.lua",8600,"ff97eea3da412a15a36a2f476923e487dd42e5b1386353cfada911569bedf9b4"),
            [@"\script\lib\awardtemplet.lua"]=("script__lib__awardtemplet.lua",28878,"a17e860c826835f36a43a8f43f01afd642b789b80d9c80352ab84765f2d4dbfa"),
        };
    public bool Contains(string path) => Sources.ContainsKey(path);
    public byte[] Read(string path)
    {
        if (!Sources.TryGetValue(path, out var source)) throw new NotSupportedException("offlinelive_fixed_source_path");
        byte[] bytes = File.ReadAllBytes(Path.Combine(directory, source.File));
        if (bytes.Length != source.Size || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != source.Sha)
            throw new InvalidDataException("offlinelive_fixed_source_identity");
        return bytes;
    }
}
