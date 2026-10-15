using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessScripts;

/// <summary>Fixed baseHandler module for an actual shared-center pre-step1 initialization.</summary>
public static class VerifiedBaseHandlerRegistrationEntry
{
    public const string ModulePath = @"\settings\static_script\isolate\base\event_center\base_handler\main.lua";
    public const string EngName = "baseHandler";

    // The caller loads verified common Isolate initialization support in this same
    // VM first, then invokes its original __on_isolate_init with the real identity.
    // Native WatchEvent must retain this VM's original handler function references.
    // This fragment neither invokes initialization nor executes a business event.
    public static byte[] Read(string directory)
    {
        byte[] access = Pinned(directory,"task_access_code_def.lua","6c24f77ec30a431a418fee67ff80b85320e6cae190037c8640d887e32457e709");
        byte[] bit = Pinned(directory,"bit_task_support.lua","7960fa643c8ea68c84cb0b548f715fc8ac8e6cedc78dbaecee0eafe785b89ceb");
        byte[] main = Pinned(directory,"base_handler.lua","73b7aba175ac6203f8e11e8af79f59859768737eeb6cad26a002c098a14ab84c");
        const string accessImport = "Import(\"\\\\script\\\\task_access_code_def.lua\")";
        bit = ReplaceOnce(bit,accessImport,"-- exact task_access_code_def already loaded");
        main = ReplaceOnce(main,accessImport,"-- exact task_access_code_def already loaded");
        main = ReplaceOnce(main,"Include(\"\\\\settings\\\\static_script\\\\global\\\\bit_task_support.lua\")","-- exact bit_task_support already loaded");
        main = ReplaceOnce(main,"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\isolate_base.lua\")","-- verified common Isolate support is mandatory in this VM");
        return [..Ascii("assert(IsolateBase and IsolateTaskManager, 'base_handler_requires_verified_common_init')\n"),
            ..access,..Ascii("\n"),..bit,..Ascii("\n"),..main];
    }
    private static byte[] Ascii(string s) => Encoding.ASCII.GetBytes(s);
    private static byte[] Pinned(string directory,string name,string sha)
    {
        using var f = new FileStream(Path.Combine(directory,name),FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length>65536) throw new InvalidDataException("base_handler_source_budget");
        byte[] b=new byte[checked((int)f.Length)];f.ReadExactly(b);
        if(Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=sha)throw new InvalidDataException("base_handler_source_identity");
        return b;
    }
    private static byte[] ReplaceOnce(byte[] b,string from,string to)
    {
        byte[] old=Ascii(from);int p=b.AsSpan().IndexOf(old);
        if(p<0||b.AsSpan(p+old.Length).IndexOf(old)>=0)throw new InvalidDataException("base_handler_source_derivation");
        return [..b.AsSpan(0,p),..Ascii(to),..b.AsSpan(p+old.Length)];
    }
}
