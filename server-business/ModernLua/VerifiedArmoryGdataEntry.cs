using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed source slices only. Seed assignment is deliberately outside the original
// set_gdata path, whose unconditional FireEvent is not available in this stage.
internal static class VerifiedArmoryGdataEntry
{
    internal static (byte[] Center,byte[] Module,byte[] Expression) Read(string directory)
    {
        byte[] impl=ReadPinned(directory,"gdata_impl.lua","689cfc827240a28e62ebd34065f162f6729241a1573f4137e3dad5fe0f65a4d0");
        byte[] defs=ReadPinned(directory,"gdata_def_ks.lua","92989fec46fbe8c44e392c66afb43521a3bbbf63ccff7438f4ba00f170335ada");
        byte[] isolate=ReadPinned(directory,"isolate_base.lua","a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        byte[] center=[..Lines(impl,14,60),..defs,..Encoding.ASCII.GetBytes("\nGdataImpl:define_all_gdata_ks()\n")];
        // This replaces only the owned registration-stage entry. Original task
        // initialization precedes step2; original watch registration follows it.
        // No step1, step3 completion, UpdateIsolateOpenTime, or Fire is claimed.
        byte[] module=[..Lines(isolate,155,157),..Lines(isolate,167,175),..Lines(isolate,290,293),..Lines(isolate,313,347),
            ..Encoding.ASCII.GetBytes("\nfunction __prepare_armory_watchers()\n IsolateTaskManager:init(t_isolate_task_list)\n IsolateBase:__on_isolate_step_init(2,3)\n IsolateBase:_init_sys_batch_watch_list()\nend\n")];
        return(center,module,VerifiedGDebugEntry.Read(directory));
    }
    private static byte[] ReadPinned(string directory,string name,string hash)
    {
        byte[] bytes=BoundedFile.Read(Path.Combine(directory,name),65536);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("gdata_source_identity");
        return bytes;
    }
    private static byte[] Lines(byte[] bytes,int first,int last)
    {
        int line=1,begin=-1;
        for(int i=0;i<bytes.Length;i++){if(line==first&&begin<0)begin=i;if(bytes[i]==10){if(line==last&&begin>=0)return bytes.AsSpan(begin,i+1-begin).ToArray();line++;}}
        throw new InvalidDataException("gdata_source_lines");
    }
}
