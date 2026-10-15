using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

/// <summary>Verified single-key export fragment. Does not certify a full export graph or an empty event registry.</summary>
public static class VerifiedExportGDebugEntry
{
    public const string ModulePath = @"\settings\static_script\isolate\base\gdata_center\base_export\export_main.lua";
    public const string EventName = "event_gdata_change";
    public const string EventArgument = "gDebug";

    // Caller must bind real ExecuteScript, SetGdataAccessCode, SetGdata and FireEvent;
    // isolate_access_code must belong to this actual module initialization identity.
    // Fire may not be replaced by a no-op based on this fragment's source metadata.
    public static (byte[] ExportModule, byte[] CenterOperations) Read(string directory)
    {
        byte[] export = Pinned(directory,"export_base.lua","b32b2f743ce712e39bf7d52f2905fedbadd1b316f7fc168e32be24e200784359");
        byte[] debug = Pinned(directory,"g_debug.lua","3c80004ea4c42d58fd7baf7482fd572daa7d7822d3bedcc0c41f9f7f5039390e");
        byte[] val = Pinned(directory,"g_val2string.lua","4ec614e6d23a2bcc3da6876c52e2231178fdc764280e3b48bb68c12b119c1537");
        byte[] isolate = Pinned(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        byte[] impl = Pinned(directory,"gdata_impl.lua","689cfc827240a28e62ebd34065f162f6729241a1573f4137e3dad5fe0f65a4d0");
        const string include = "Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\gdata_center\\\\export_base.lua\")";
        export = ReplaceOnce(export,"for k,v in value do","for k,v in pairs(value) do");
        debug = ReplaceOnce(debug,include,"-- verified export_base already loaded");
        val = ReplaceOnce(ReplaceOnce(val,include,"-- verified export_base already loaded"),"for k,v in value do","for k,v in pairs(value) do");
        byte[] batch = ReplaceOnce(Lines(isolate,159,166),"for k,v in tBatch do","for k,v in pairs(tBatch) do");
        // gVal2String is compiled locally first, just as original Include does. Its
        // center export is deliberately outside this bounded gDebug-only fragment.
        byte[] module = [..Ascii("-- NEW single-key source fragment; not full Isolate init.\nt_isolate_batch_export_gdata = nil\n"),
            ..export,..Ascii("\n"),..val,..Ascii("\nt_isolate_batch_export_gdata = {}\n"),..debug,..Ascii("\n"),..batch,
            ..Ascii("\nfunction __export_verified_gdebug()\n assert(t_isolate_batch_export_gdata.gDebug == _gDebug)\n isolate_batch_export(t_isolate_batch_export_gdata)\nend\n")];
        byte[] center = Lines(impl,62,102);
        return (module,center);
    }
    private static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);
    private static byte[] Pinned(string directory,string name,string hash)
    {
        using var f=new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length>65536)throw new InvalidDataException("verified_export_source_budget");
        byte[] b=new byte[checked((int)f.Length)];f.ReadExactly(b);
        if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=hash)throw new InvalidDataException("verified_export_source_identity");
        return b;
    }
    private static byte[] ReplaceOnce(byte[] b,string oldText,string newText)
    {
        byte[] old=Ascii(oldText);int p=b.AsSpan().IndexOf(old);
        if(p<0 || b.AsSpan(p+old.Length).IndexOf(old)>=0)throw new InvalidDataException("verified_export_derivation");
        return [..b.AsSpan(0,p),..Ascii(newText),..b.AsSpan(p+old.Length)];
    }
    private static byte[] Lines(byte[] b,int first,int last)
    {
        int line=1,start=-1;
        for(int i=0;i<b.Length;i++){if(line==first&&start<0)start=i;if(b[i]==10){if(line==last&&start>=0)return b.AsSpan(start,i+1-start).ToArray();line++;}}
        throw new InvalidDataException("verified_export_source_lines");
    }
}
