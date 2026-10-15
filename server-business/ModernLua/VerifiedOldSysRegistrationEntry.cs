using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed module construction only. The owner must load real common IsolateBase /
// TaskManager support first and invoke original __on_isolate_init afterwards.
// No callback business, step1/2/3, or module completion is performed here.
public static class VerifiedOldSysRegistrationEntry
{
    public const string ModulePath = @"\script\isolate\functions\old_sys\main.lua";
    public const string EngName = "oldSys";
    public static byte[] Read(string directory)
    {
        byte[] module=ReadPinned(Path.Combine(directory,"old_sys.lua"),"3dbe3484028888460a212bf7e0d099120002cdd0eb072d553010914a4cd42479");
        byte[] config=ReadPinned(Path.Combine(directory,"system_switch_config.lua"),"e8aba782e0b8e3dff1ef18374d0c37ef51e5c0de6151c321ce139b78ca981eee");
        module=ReplaceOnce(module,"Include(\"\\\\settings\\\\static_script\\\\isolate\\\\base\\\\isolate_base.lua\")",Encoding.ASCII.GetBytes("-- fixed common IsolateBase support is supplied by the owned VM loader"));
        module=ReplaceOnce(module,"Include(\"\\\\script\\\\system_switch_config.lua\")",config);
        // Preserve the dormant original function body with only its Lua4 table
        // iterator syntax adapted. Initialization never calls pet_bug_fix_2019.
        module=ReplaceOnce(module,"for k, v in tPetSkills do",Encoding.ASCII.GetBytes("for k, v in pairs(tPetSkills) do"));
        return module;
    }
    private static byte[] ReadPinned(string path,string hash)
    {
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        byte[] data=new byte[65537];int count=0;
        while(count<data.Length){int read=file.Read(data.AsSpan(count));if(read==0)break;count+=read;}
        if(count>65536)throw new InvalidDataException("oldsys_source_size");
        byte[] bytes=data.AsSpan(0,count).ToArray();
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("oldsys_source_identity");
        return bytes;
    }
    private static byte[] ReplaceOnce(byte[] bytes,string text,byte[] replacement)
    {
        byte[] token=Encoding.ASCII.GetBytes(text);int at=bytes.AsSpan().IndexOf(token);
        if(at<0||bytes.AsSpan(at+token.Length).IndexOf(token)>=0)throw new InvalidDataException("oldsys_source_derivation");
        return [..bytes.AsSpan(0,at),..replacement,..bytes.AsSpan(at+token.Length)];
    }
}
