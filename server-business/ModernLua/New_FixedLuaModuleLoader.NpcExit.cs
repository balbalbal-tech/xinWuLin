using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

internal sealed record NpcScriptExitResult(bool ReturnedNormally,bool Succeeded,bool Entered,int LuaStatus,
    string? OrdinaryError,Exception? ValidationFailure);

public sealed partial class New_FixedLuaModuleLoader
{
    internal NpcScriptExitResult ExecuteNpcScriptExit(VerifiedNpcScriptIdentity identity,int player,int playerId,int world,
        IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive)
    {
        ArgumentNullException.ThrowIfNull(validateLive);
        lock(_gate)
        {
            RequireFunctionOwner();ValidateNpcScriptIdentity(identity);
            try{if(NpcSayReaderNative.Abi()!=1)throw new InvalidOperationException("npc_script_exit_native_abi");}
            catch(EntryPointNotFoundException error){throw new InvalidOperationException("npc_script_exit_native_abi_missing",error);}
            validateLive();
            if(token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||player<=0||player>=1800)
                throw new InvalidOperationException("npc_script_exit_invocation_contract");
            // Only exact identity reads are allowed to the synchronous phase7 validator.
            // Execute/Load/Dispose still use their strict active-owner gates.
            _active=true;_failure=null;_npcReaderIdentity=identity;
            try
            {
                int status=NpcExitNative.Execute(_handle,identity.Module,VerifiedNpcScriptIdentity.FixedScriptId,identity.ExitReference,
                    player,playerId,world,token,remaining,validator,out int result,out int entered,out int luaStatus);
                if(status!=0)throw new InvalidOperationException("npc_script_exit_native_admission_failed");
                // Native status0 means pcall returned, even for a Lua error. Keep
                // that fact available for the caller's original P875 restoration.
                string? error=null;_npcReaderIdentity=null;_active=false;Exception? validation=null;
                try{if(result==0)error=Marshal.PtrToStringUTF8(Native.Error(_handle));validateLive();}
                catch(Exception failure){validation=failure;_faulted=true;}
                return new(true,result!=0,entered!=0,luaStatus,error,validation);
            }
            catch{_faulted=true;throw;}
            finally{_npcReaderIdentity=null;_active=false;}
        }
    }
    private static class NpcExitNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_exit_v4",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int player,int playerId,int world,
            IntPtr token,IntPtr remaining,IntPtr validator,out int result,out int entered,out int luaStatus);
    }
}
