using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Exact original root and direct includes. Other verified catalogs supply its
// real recursive dependencies; this reader never removes an Include or handler.
public sealed class VerifiedPlayerLogoutEntries(string directory)
{
    public const string ModulePath=@"\script\global\playerlogout.lua";
    private static readonly Dictionary<string,(string File,int Size,string Sha)> Rows=new(StringComparer.Ordinal)
    {
        [@"\script\global\playerlogout.lua"]=("script__global__playerlogout.lua",1228,"7eba992ae36af24eb773291d83d6b006bc24e0af751dd0baf3b727784a9d092c"),
        [@"\script\ks2vng\global\playerlogout.lua"]=("script__ks2vng__global__playerlogout.lua",251,"a08663fa693ffa58f856400597387a4ee00e732d9b65056a1dc9d142cf528d81"),
        [@"\settings\static_script\exchg_server\exchange_server_func.lua"]=("settings__static_script__exchg_server__exchange_server_func.lua",17648,"ff894c95a9b85d2afd6e0ade09163856a9722a30c042b26bbe3884084ee2b08a"),
        [@"\settings\static_script\exchg_server\exchange_paycoin_head.lua"]=("settings__static_script__exchg_server__exchange_paycoin_head.lua",1183,"a1a796888db65c55e22376b440ff54f0e9b692d4161c970f3a72afeb0212b32f"),
        [@"\settings\static_script\global\tonginfo_task.lua"]=("settings__static_script__global__tonginfo_task.lua",2735,"9c16b12b3bd06c7cab17161b4a9685457a37d6ac98ca22fc20401516cfca32a8"),
    };
    public bool Contains(string path)=>Rows.ContainsKey(path);
    public byte[] Read(string path)
    {
        if(!Rows.TryGetValue(path,out var row))throw new NotSupportedException("playerlogout_source_unlisted");
        byte[] bytes=File.ReadAllBytes(Path.Combine(directory,row.File));
        if(bytes.Length!=row.Size||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(row.Sha,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("playerlogout_original_identity");
        if(path!=@"\settings\static_script\exchg_server\exchange_server_func.lua")return bytes;
        string text=Encoding.Latin1.GetString(bytes);
        text=Change(text,"for k,v in t[1] do","for k,v in pairs(t[1]) do",2);
        text=Change(text,"for _, tNpc in tNpcList do","for _, tNpc in pairs(tNpcList) do",1);
        return Encoding.Latin1.GetBytes(text);
    }
    private static string Change(string text,string from,string to,int expected)
    {
        int count=0,index=0;
        while((index=text.IndexOf(from,index,StringComparison.Ordinal))>=0){count++;index+=from.Length;}
        if(count!=expected)throw new InvalidDataException("playerlogout_fixed_transform");
        return text.Replace(from,to,StringComparison.Ordinal);
    }
}
