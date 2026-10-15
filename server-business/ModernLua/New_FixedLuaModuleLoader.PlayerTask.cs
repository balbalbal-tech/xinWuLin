using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class New_FixedLuaModuleLoader
{
    // Internal synchronous Host capability. No public provider-install API and no
    // retained callback: the caller owns the exact current lease throughout.
    internal int ReadCurrentPlayerTask(int module,int playerIndex,int key,Func<int,int> read)
    =>ReadCurrentPlayerValue(module,playerIndex,key,read,false);
    internal int ReadCurrentPlayerTeam(int module,int playerIndex,Func<int,int> read)
    =>ReadCurrentPlayerValue(module,playerIndex,0,read,true);
    private int ReadCurrentPlayerValue(int module,int playerIndex,int key,Func<int,int> read,bool team)
    {
        lock(_gate)
        {
            RequireFunctionOwner();
            if(!_loadedRoots.ContainsKey(module)||playerIndex<=0||playerIndex>=1800||key<0||key>65535)
                throw new InvalidOperationException("player_task_query_domain");
            Exception? failure=null;
            PlayerTaskCallback callback=(IntPtr context,int requested,out int value)=>
            {
                value=0;
                try{if(context!=IntPtr.Zero||!_active)throw new InvalidOperationException("player_task_callback_scope");value=read(requested);return 0;}
                catch(Exception ex){failure=ex;return 1;}
            };
            _active=true;
            try
            {
                int value;
                int status=team?PlayerTaskNative.ReadTeam(_handle,module,playerIndex,callback,IntPtr.Zero,out value):PlayerTaskNative.Read(_handle,module,playerIndex,key,callback,IntPtr.Zero,out value);
                if(failure is not null)throw new InvalidOperationException("player_task_authority_rejected",failure);
                if(status!=0)throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)));
                return value;
            }
            finally{_active=false;GC.KeepAlive(callback);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int PlayerTaskCallback(IntPtr context,int key,out int value);
    private static class PlayerTaskNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_read_player_team",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int ReadTeam(IntPtr vm,int module,int playerIndex,PlayerTaskCallback callback,IntPtr context,out int value);
        [DllImport("fixed_module_lua",EntryPoint="module_loader_read_player_task",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Read(IntPtr vm,int module,int playerIndex,int key,PlayerTaskCallback callback,IntPtr context,out int value);
    }
}
