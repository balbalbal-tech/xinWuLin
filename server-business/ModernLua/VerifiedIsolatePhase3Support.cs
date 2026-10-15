using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Load once in a fresh phase3-capable VM, before module initialization/step1.
// Existing IsolateBase and module tables are never reassigned here.
public static class VerifiedIsolatePhase3Support
{
    public static byte[] Read(string directory)
    {
        byte[] isolate = Pinned(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        byte[] batch = Pinned(directory,"batch_watch_list.lua","74bd7158355c6e2ce7856c149f0d399ef3322de9b2d59d2047cae5ef9a726b73");
        // Its two Include dependencies are executed by ReadDependencies for
        // non-export VMs; the exporter has already executed those exact sources.
        batch = Lines(batch,15,131);
        batch = Replace(batch,"return %base[i]","return base[i]");
        batch = Replace(batch,"settag(derive,newtag())\r\n\tsettagmethod(tag(derive),\"index\",foo)","setmetatable(derive,{__index=foo})");
        batch = Replace(batch,"for i,v in base do","for i,v in pairs(base) do");
        byte[] watch = Lines(isolate,104,106);
        watch = Replace(watch,"\n\treturn WatchEvent", "\n\tlocal arg = table.pack(...)\n\treturn WatchEvent");
        watch = Replace(watch,"unpack(arg)","unpack(arg, 1, arg.n)");
        // Existing Steps supplies the complete original step dispatcher. These
        // are its real dependencies, including unused-date branches unchanged.
        return [..batch,..Ascii("\n"),..Lines(isolate,98,101),..watch,
            ..Lines(isolate,143,146),..Lines(isolate,177,199),..Lines(isolate,235,273)];
    }

    // Non-export VMs only, BEFORE step1. Original fn_export_gdata compiles both
    // real values locally; an absent export batch remains absent. Step2 later
    // replaces gDebug with the actual current center value in that same VM.
    public static byte[] ReadDependencies(string directory)
    {
        byte[] export = Pinned(directory,"export_base.lua","b32b2f743ce712e39bf7d52f2905fedbadd1b316f7fc168e32be24e200784359");
        byte[] val = Pinned(directory,"g_val2string.lua","4ec614e6d23a2bcc3da6876c52e2231178fdc764280e3b48bb68c12b119c1537");
        byte[] debug = Pinned(directory,"g_debug.lua","3c80004ea4c42d58fd7baf7482fd572daa7d7822d3bedcc0c41f9f7f5039390e");
        const string include = "Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\gdata_center\\\\export_base.lua\")";
        export = Replace(export,"for k,v in value do","for k,v in pairs(value) do");
        val = Replace(Replace(val,include,"-- exact export_base loaded immediately above"),"for k,v in value do","for k,v in pairs(value) do");
        debug = Replace(debug,include,"-- exact export_base already loaded");
        return [..export,..Ascii("\n"),..val,..Ascii("\n"),..debug,..Ascii("\n")];
    }
    private static byte[] Ascii(string value)=>Encoding.ASCII.GetBytes(value);
    private static byte[] Pinned(string directory,string name,string sha)
    {
        using var file = new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length>65536)throw new InvalidDataException("phase3_source_budget");
        byte[] bytes = new byte[checked((int)file.Length)];file.ReadExactly(bytes);
        if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("phase3_source_identity");
        return bytes;
    }
    private static byte[] Replace(byte[] bytes,string oldText,string newText)
    {
        byte[] old=Ascii(oldText);int at=bytes.AsSpan().IndexOf(old);
        if(at<0||bytes.AsSpan(at+old.Length).IndexOf(old)>=0)throw new InvalidDataException("phase3_source_transform");
        return [..bytes.AsSpan(0,at),..Ascii(newText),..bytes.AsSpan(at+old.Length)];
    }
    private static byte[] Lines(byte[] bytes,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<bytes.Length;i++){if(line==first&&start<0)start=i;if(bytes[i]==10){if(line==last&&start>=0)return bytes.AsSpan(start,i+1-start).ToArray();line++;}}
        throw new InvalidDataException("phase3_source_lines");
    }
}
