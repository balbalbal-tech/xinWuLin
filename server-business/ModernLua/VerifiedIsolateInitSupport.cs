using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Actual common pre-step1 initialization body. No runtime business dispatch.
internal static class VerifiedIsolateInitSupport
{
    internal static byte[] Read(string directory)
    {
        byte[] isolate=Pinned(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        byte[] task=Pinned(directory,"isolate_task_mgr.lua","40f52377f506a642730bdc8ca74f7263274872c60559c8fbc3574f1191aa604e");
        byte[] init=Replace(Lines(task,53,134),"for k,v in tClear do","for k,v in pairs(tClear) do");
        return [..Lines(isolate,51,66),..Lines(isolate,76,96),..Lines(task,248,248),..init,..Lines(isolate,296,312)];
    }
    internal static byte[] Steps(string directory)
    {
        byte[] isolate=Pinned(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        return [..Lines(isolate,155,157),..Replace(Lines(isolate,159,175),"for k,v in tBatch do","for k,v in pairs(tBatch) do"),..Lines(isolate,286,293),..Lines(isolate,313,347)];
    }
    internal static byte[] Armory(string directory)
    {return Replace(Pinned(directory,"armory.lua","fde4a654ba1ff12724070877d589feb61da56d0a3fc4e02a32958b035b914646"),"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\isolate_base.lua\")","-- actual common support already loaded");}
    internal static byte[] ExportConfiguration(string directory)
    {
        byte[] module=Pinned(directory,"export_main.lua",ExportMainHash);
        // Only its actual fixed configuration is needed before step1. Exports
        // themselves are installed by VerifiedExportGDebugEntry after all four
        // real module preinitializations. Their full graph remains incomplete.
        return Lines(module,6,14);
    }
    internal const string ExportMainHash="7f6b0afa25d4c1c4866448f59e24999c4a7da5731a442c7f2ffdb4392bc2e437";
    internal static byte[] Center(string directory)
    {
        byte[] impl=Pinned(directory,"gdata_impl.lua","689cfc827240a28e62ebd34065f162f6729241a1573f4137e3dad5fe0f65a4d0");
        byte[] defs=Pinned(directory,"gdata_def_ks.lua","92989fec46fbe8c44e392c66afb43521a3bbbf63ccff7438f4ba00f170335ada");
        return [..Lines(impl,14,60),..defs,..Encoding.ASCII.GetBytes("\nGdataImpl:define_all_gdata_ks()\n"),..VerifiedExportGDebugEntry.Read(directory).CenterOperations];
    }
    private static byte[] Pinned(string directory,string name,string hash)
    {byte[] b=BoundedFile.Read(Path.Combine(directory,name),65536);if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=hash)throw new InvalidDataException("isolate_init_source_identity");return b;}
    private static byte[] Replace(byte[] b,string from,string to)
    {byte[] old=Encoding.ASCII.GetBytes(from);int n=b.AsSpan().IndexOf(old);if(n<0||b.AsSpan(n+old.Length).IndexOf(old)>=0)throw new InvalidDataException("isolate_init_source_transform");return [..b.AsSpan(0,n),..Encoding.ASCII.GetBytes(to),..b.AsSpan(n+old.Length)];}
    private static byte[] Lines(byte[] b,int first,int last)
    {int line=1,start=-1;for(int i=0;i<b.Length;i++){if(line==first&&start<0)start=i;if(b[i]==10){if(line==last&&start>=0)return b.AsSpan(start,i+1-start).ToArray();line++;}}throw new InvalidDataException("isolate_init_source_lines");}
}
