using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Jianxia2.BusinessScripts;

// NEW verified seed expression, not completion of original export/init.
// Only these three pinned original function bodies may bypass pure-data encoding.
public static class VerifiedGDebugEntry
{
    private static readonly (string Name,string Hash)[] Functions =
    [
        ("is_debug","088a20dc39404d3042c09d8ecaa9ba6810feaa7ff4be554c8304ff327fd97d1b"),
        ("show_msg","465d9efabc029d51bf6ba149a6478c1cb068ee428be114268b09ef31da8ed872"),
        ("show_debug_msg","745615bec432cdb674d1d780d9d4f8eed9743607d30acb5837353c78af060828")
    ];
    public static byte[] Read(string resourceDirectory)
    {
        byte[] original=ReadPinned(Path.Combine(resourceDirectory,"g_debug.lua"),"3c80004ea4c42d58fd7baf7482fd572daa7d7822d3bedcc0c41f9f7f5039390e");
        _=ReadPinned(Path.Combine(resourceDirectory,"g_val2string.lua"),"4ec614e6d23a2bcc3da6876c52e2231178fdc764280e3b48bb68c12b119c1537");
        string source=Encoding.Latin1.GetString(original); var result=new StringBuilder("{[\"enableDebug\"]=0,");
        foreach(var entry in Functions)
        {
            var matches=Regex.Matches(source,Regex.Escape(entry.Name)+@" = \[\[@(.*?)\]\]",RegexOptions.Singleline);
            if(matches.Count!=1)throw new InvalidDataException("gdebug_function_identity");
            byte[] body=Encoding.Latin1.GetBytes(matches[0].Groups[1].Value);Verify(body,entry.Hash);
            if(body.Any(b=>b>127))throw new InvalidDataException("gdebug_function_encoding");
            result.Append('[').Append(Encoding.ASCII.GetString(New_GdataDataTree.Serialize(entry.Name))).Append("]=").Append(Encoding.ASCII.GetString(body)).Append(',');
        }
        result.Append('}');return Encoding.ASCII.GetBytes(result.ToString());
    }
    private static byte[] ReadPinned(string path,string hash)
    {
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        byte[] bytes=new byte[65537]; int n=0;
        while(n<bytes.Length) {int read=file.Read(bytes.AsSpan(n));if(read==0)break;n+=read;}
        if(n>65536)throw new InvalidDataException("gdebug_source_budget");
        byte[] result=bytes.AsSpan(0,n).ToArray();Verify(result,hash);return result;
    }
    private static void Verify(byte[] bytes,string hash)
    { if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("gdebug_source_identity"); }
}
