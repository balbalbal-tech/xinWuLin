using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

internal static class VerifiedLearningEntry
{
    private static readonly Dictionary<string,string> Sources=new()
    {
        ["learning"]="9d1d8115ab55358d39b7bd02e52681e77f9e9248", ["switch"]="860467f047e1d1417d237bb230b218ddc4008504",
        ["functions"]="8063c166c9cc29c7b1d22303fa834d90ea6df49c", ["old-system"]="42ea386696bfe070c64bd3a5b3be68941803f20a",
        ["autoexec"]="26e3f989b54f5ad4ca2ca7d38303f9180d98a5a7", ["gather-skills"]="de50c940d1eadd015edcc704caea5094406458f7"
    };
    internal static byte[] Read(string directory)
    {
        byte[]? source=null;
        foreach(var pair in Sources)
        {
            byte[] bytes=Base64(directory,pair.Key+".source.base64");
            string blob=Convert.ToHexString(SHA1.HashData([..Encoding.ASCII.GetBytes($"blob {bytes.Length}\0"),..bytes])).ToLowerInvariant();
            if(blob!=pair.Value)throw new InvalidDataException("npc_source_hash_mismatch: "+pair.Key);
            if(pair.Key=="learning")source=bytes;
        }
        byte[] marker="Include(\"\\\\script\\\\system_switch_config.lua\")"u8.ToArray();
        int start=source!.AsSpan().IndexOf(marker);
        if(start<0 || source.AsSpan(start+marker.Length).IndexOf(marker)>=0)throw new InvalidDataException("npc_derivation_contract");
        byte[] derived=[.."-- DERIVED: only the verified Gather query replaces the Include.\r\nlocal function IsGatherSystemOpen() return IsSubSystemOpen(22) end\r\n"u8,
            ..source.AsSpan(0,start),.."-- Include replaced by the verified Gather query above."u8,..source.AsSpan(start+marker.Length)];
        byte[] module=Base64(directory,"learning.module.base64");
        if(!module.AsSpan().SequenceEqual(derived) || Convert.ToHexString(SHA256.HashData(module)).ToLowerInvariant()!="c3dc3bc5985602ad5e2a5924b2671293de3b2af9aaff8e4d6e4a6ea93c0a8af0")
            throw new InvalidDataException("npc_module_hash_mismatch");
        return module;
    }
    private static byte[] Base64(string directory,string name)=>Convert.FromBase64String(Encoding.ASCII.GetString(BoundedFile.Read(Path.Combine(directory,name),262144)));
}
