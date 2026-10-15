using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;
public sealed class VerifiedYpServerStartEntries(string directory)
{
    public const string ModulePath=@"\script\missions\yp\vn\server_start.lua";
    private static readonly Dictionary<string,(string File,int Size,string Sha)> Rows=new(StringComparer.Ordinal)
    {
        // Original Git blob 6123caaab683a8a5685e1ddc5ab27b07bcfe70f3
        [@"\script\missions\yp\vn\server_start.lua"]=("server_start.lua",5257,"434c4471c4797335ed74c449b28c48b18810228c51eb1fd4d5f5c8afe7a46c05"),
        // Original Git blob 696fab74ee0b6f503f7f5488ee89e6871f93dfaf
        [@"\script\missions\yp\yp_head.lua"]=("yp_head.lua",31767,"1cdce3b7a1f4aec60802c5bb7482cf7805b3760b34d48c451888394afcedceb5"),
        // Original Git blob 219797d8185e4c91e3b09884d2564956cf9314dd
        [@"\script\lib\floyd.lua"]=("floyd.lua",777,"c990b0d9a81647f7318e1773a8a6baa6e5ede2ed846f9b5974ec134c41b42655"),
        // Original Git blob 62e9a8e0c2df615e013d52e589d3645b1e54a917
        [@"\script\lib\globalvalue.lua"]=("globalvalue.lua",3718,"ce20ee9a01ff38668a29fd24237e483b57ae3d465b71f72ca6d8f332d0b01a7a"),
    };
    public bool Contains(string path)=>Rows.ContainsKey(path);
    public byte[] Read(string path)
    {
        if(!Rows.TryGetValue(path,out var row))throw new NotSupportedException("yp_server_source_unlisted");
        byte[] b=File.ReadAllBytes(Path.Combine(directory,row.File));
        if(b.Length!=row.Size||!Convert.ToHexString(SHA256.HashData(b)).Equals(row.Sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("yp_server_source_identity");
        string s=Encoding.Latin1.GetString(b);
        if(path==ModulePath)s=Change(s,"for _, tNpc in tNpcList do","for _, tNpc in pairs(tNpcList) do");
        if(path==@"\script\lib\floyd.lua")s=Change(s,"\tfor k,v in s do","\tfor k,v in pairs(s) do");
        return Encoding.Latin1.GetBytes(s);
    }
    private static string Change(string s,string from,string to)
    {int at=s.IndexOf(from,StringComparison.Ordinal);if(at<0||s.IndexOf(from,at+from.Length,StringComparison.Ordinal)>=0)throw new InvalidDataException("yp_server_fixed_transform");return s.Replace(from,to,StringComparison.Ordinal);}
}
