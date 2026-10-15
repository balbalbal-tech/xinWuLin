using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

// Registration-stage extraction only; no complete Isolate init/Gdata loading.
internal static class VerifiedArmoryWatcherEntry
{
    internal const string ModulePath = @"\script\isolate\functions\armory\main.lua";
    internal static (byte[] Center, byte[] Module) Read(string directory)
    {
        byte[] center = ReadPinned(directory, "event_impl.lua", "49dc111b839d506015b33f4542dd8e80698105ef13a0ade75229927e2b0d23d6");
        byte[] armory = ReadPinned(directory, "armory.lua", "fde4a654ba1ff12724070877d589feb61da56d0a3fc4e02a32958b035b914646");
        byte[] isolate = ReadPinned(directory, "isolate_base.lua", "a2c273f336c2fc04ce6641aa91ff3473bfc8df4624cf3ab0feb6806f88478cb2");
        byte[] task = ReadPinned(directory, "isolate_task_mgr.lua", "40f52377f506a642730bdc8ca74f7263274872c60559c8fbc3574f1191aa604e");
        byte[] batch = ReadPinned(directory, "batch_watch_list.lua", "74bd7158355c6e2ce7856c149f0d399ef3322de9b2d59d2047cae5ef9a726b73");
        byte[] support = [..Lines(center,144,157),..Lines(center,361,378),..Lines(center,469,561)];
        armory = ReplaceOnce(armory, "Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\isolate_base.lua\")", "-- verified registration-stage base follows");
        task = ReplaceOnce(Lines(task,62,134), "for k,v in tClear do", "for k,v in pairs(tClear) do");
        batch = Lines(batch,15,131);
        batch = ReplaceOnce(batch,"return %base[i]","return base[i]");
        batch = ReplaceOnce(batch,"settag(derive,newtag())\r\n\tsettagmethod(tag(derive),\"index\",foo)","setmetatable(derive,{__index=foo})");
        batch = ReplaceOnce(batch,"for i,v in base do","for i,v in pairs(base) do");
        byte[] module = [..armory,..Lines(isolate,51,66),..Lines(isolate,94,96),..batch,..task,..Lines(isolate,246,273),
            ..Encoding.ASCII.GetBytes("\n-- NEW owned VM identity, not __on_isolate_init completion.\nIsolateBase.main_script_file = \"\\\\script\\\\isolate\\\\functions\\\\armory\\\\main.lua\"\nfunction __prepare_armory_watchers()\n IsolateTaskManager:init(t_isolate_task_list)\n IsolateBase:_init_sys_batch_watch_list()\nend\n")];
        Verify(support, CenterSha); Verify(module, ModuleSha); return (support, module);
    }
    internal const string CenterSha = "76e6d741869761d4cc4ef97c867d5b113e1f8b731630583cb396f68403437105";
    internal const string ModuleSha = "70b874a2b0b34e7874704389e4051c1af5d0f53a44ee3ac61cd69bfa28849d8b";
    private static byte[] ReadPinned(string directory,string name,string sha)
    { byte[] bytes=BoundedFile.Read(Path.Combine(directory,name),65536);Verify(bytes,sha);return bytes; }
    private static void Verify(byte[] bytes,string sha)
    { if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=sha)throw new InvalidDataException("armory_verified_source_identity"); }
    private static byte[] Lines(byte[] bytes,int first,int last)
    {
        int line=1,begin=-1;
        for(int i=0;i<bytes.Length;i++) { if(line==first&&begin<0)begin=i;if(bytes[i]==10){if(line==last&&begin>=0)return bytes.AsSpan(begin,i+1-begin).ToArray();line++;} }
        throw new InvalidDataException("armory_source_lines");
    }
    private static byte[] ReplaceOnce(byte[] bytes,string oldText,string newText)
    {
        byte[] oldBytes=Encoding.ASCII.GetBytes(oldText),newBytes=Encoding.ASCII.GetBytes(newText);int at=bytes.AsSpan().IndexOf(oldBytes);
        if(at<0||bytes.AsSpan(at+oldBytes.Length).IndexOf(oldBytes)>=0)throw new InvalidDataException("armory_source_derivation");
        return [..bytes.AsSpan(0,at),..newBytes,..bytes.AsSpan(at+oldBytes.Length)];
    }
}
