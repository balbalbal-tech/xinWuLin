using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Full original center lifecycle functions. The two existing export definitions
// are supplied from their pinned bodies; the four list Includes remain actual
// source loads at their original locations (finite textual Include expansion).
internal static class VerifiedOriginalIsolateInitialization
{
    private static readonly (string Path,string File,int Length,string Hash)[] Lists =
    [
        (@"\script\isolate\function_list.lua","function_list.lua",1142,"148dd79ca7e3f3aaf805b669a9fd6e841834cdcf43702ddf4d4969a606a7791c"),
        (@"\script\isolate\online_activity_list.lua","online_activity_list.lua",757,"9b1d69f4614cbee4ea094a53b04c29ffaff7617a1d38e419f85f4c3f116282bc"),
        (@"\settings\static_script\isolate\base\base_isolate_list.lua","base_isolate_list.lua",369,"87f9b8eed8310b18240441e8865bb4dcc9b5e980f922dfcf9c774c2d58fa4e31"),
        (@"\script\ks2vng\isolate\isolate_list_vng.lua","isolate_list_vng.lua",650,"741d08b4d35ac8eb21d024df2d12fb3ec75a0128bd2ad139aa05ce476e55e400")
    ];
    internal static byte[] Center(string directory)
    {
        byte[] raw=Pin(Path.Combine(directory,"isolate_center_impl.lua"),"d8f04035979ac16903e5e88345500cd5a03cd1dda92dee08f52a8714f71f9e1c");
        // First two Includes install gVal2String/gDebug. gDebug already belongs
        // to the same center; install the exact gVal2String body before _init.
        string value=Encoding.Latin1.GetString(Pin(Path.Combine(directory,"g_val2string.lua"),"4ec614e6d23a2bcc3da6876c52e2231178fdc764280e3b48bb68c12b119c1537"));
        const string marker="_gVal2String = [[@";
        int start=value.IndexOf(marker,StringComparison.Ordinal),end=value.IndexOf("]]",start+marker.Length,StringComparison.Ordinal);
        if(start<0||end<0||value.IndexOf(marker,start+marker.Length,StringComparison.Ordinal)>=0)throw new InvalidDataException("isolate_lifecycle_value_body");
        string body=Change(value[(start+marker.Length)..end],"for k,v in value do","for k,v in pairs(value) do");
        string center=Encoding.Latin1.GetString(Lines(raw,4,224));
        foreach(var pin in Lists)
        {
            byte[] bytes=Pin(Path.Combine(directory,"original-isolate-init",pin.File),pin.Hash);
            if(bytes.Length!=pin.Length)throw new InvalidDataException("isolate_lifecycle_list_length");
            string include="Include(\""+pin.Path.Replace("\\","\\\\",StringComparison.Ordinal)+"\")";
            center=Change(center,include,"do\n"+Encoding.Latin1.GetString(bytes)+"\nend");
        }
        return Encoding.Latin1.GetBytes("gVal2String="+body+"\n"+center);
    }
    internal static byte[] Registration(string directory)
        =>Lines(Pin(Path.Combine(directory,"isolate_base.lua"),"a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2"),349,405);
    private static byte[] Pin(string file,string hash)
    {
        byte[] raw=BoundedFile.Read(file,65536);
        if(!Convert.ToHexString(SHA256.HashData(raw)).Equals(hash,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("isolate_lifecycle_source_identity");
        return raw;
    }
    private static string Change(string text,string old,string replacement)
    {
        int at=text.IndexOf(old,StringComparison.Ordinal);
        if(at<0||text.IndexOf(old,at+old.Length,StringComparison.Ordinal)>=0)throw new InvalidDataException("isolate_lifecycle_source_transform");
        return text[..at]+replacement+text[(at+old.Length)..];
    }
    private static byte[] Lines(byte[] raw,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<raw.Length;i++){if(line==first&&start<0)start=i;if(raw[i]==10){if(line==last&&start>=0)return raw.AsSpan(start,i+1-start).ToArray();line++;}}
        throw new InvalidDataException("isolate_lifecycle_source_lines");
    }
}
