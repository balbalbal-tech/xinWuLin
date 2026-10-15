using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    private bool _gdataSeeded;
    internal void PrepareGdataSeed(byte[] source,byte[] expression)
    {
        lock(_gate)
        {
            Guard();if(_gdataSeeded)throw new InvalidOperationException("gdata_seed_repeated");
            Check(GdataNative.Support(_handle,source,(nuint)source.Length,expression,(nuint)expression.Length));
            _gdataSeeded=true;
        }
    }
    internal byte[] GetVerifiedGdata(string name,string target)
    {
        lock(_gate)
        {
            Guard();if(!_gdataSeeded)throw new InvalidOperationException("gdata_seed_missing");
            byte[] code=new byte[8192];
            Check(GdataNative.Get(_handle,name,target,code,(nuint)code.Length,out nuint count));
            if(count==0||count>(nuint)code.Length)throw new InvalidDataException("gdata_code_length");
            return code.AsSpan(0,(int)count).ToArray();
        }
    }
    private static class GdataNative
    {
        [DllImport("business_lua",EntryPoint="event_lua_gdata_support",CallingConvention=CallingConvention.Cdecl)] internal static extern int Support(Handle vm,byte[] source,nuint length,byte[] expression,nuint expressionLength);
        [DllImport("business_lua",EntryPoint="event_lua_gdata_get",CallingConvention=CallingConvention.Cdecl)] internal static extern int Get(Handle vm,[MarshalAs(UnmanagedType.LPUTF8Str)]string name,[MarshalAs(UnmanagedType.LPUTF8Str)]string target,[Out]byte[] code,nuint capacity,out nuint length);
    }
}
