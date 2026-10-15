using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private New_InitializationWithoutPlayerContext? _constructionPlayer;
    private ConstructionPlayerCallback? _constructionPlayerCallback;

    // Optional and explicit: no functions are installed for existing callers.
    // This owner borrows context; disposing one VM does not close other VMs'
    // construction phase. There is deliberately no runtime-player fallback.
    public void EnableInitializationWithoutPlayer(New_InitializationWithoutPlayerContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_handle==IntPtr.Zero,this);
            if(_active||_faulted||_constructionPlayer!=null||Native.Count(_handle)!=0)
                throw new InvalidOperationException("construction_player_install_phase");
            context.Require(1);_constructionPlayer=context;
            _constructionPlayerCallback=RequireConstructionPlayer;
            _active=true;
            try
            {
                if(ConstructionPlayerNative.Enable(_handle,_constructionPlayerCallback,IntPtr.Zero)!=0)
                {
                    _faulted=true;
                    throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                }
            }
            finally{_active=false;GC.KeepAlive(_constructionPlayerCallback);}
        }
    }
    private int RequireConstructionPlayer(IntPtr context,int operation)
    {
        try
        {
            if(context!=IntPtr.Zero||!_active||_handle==IntPtr.Zero||_constructionPlayer==null)
                throw new InvalidOperationException("construction_player_callback_lifetime");
            _constructionPlayer.Require(operation);return 0;
        }
        catch(Exception ex){_failure=ex;return 1;}
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int ConstructionPlayerCallback(IntPtr context,int operation);
    private static class ConstructionPlayerNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_enable_initialization_without_player",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Enable(IntPtr vm,ConstructionPlayerCallback callback,IntPtr context);
    }
}
