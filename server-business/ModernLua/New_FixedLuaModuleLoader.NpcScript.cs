using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private VerifiedNpcScriptIdentity? _npcScriptIdentity;
    internal VerifiedNpcScriptIdentity PrepareNpcScriptIdentity(byte[] exactPath,Func<int,int,VerifiedNpcScriptIdentity> create)
    {
        lock(_gate)
        {
            RequireFunctionOwner();
            if(!exactPath.AsSpan().SequenceEqual(Convert.FromHexString("5c7363726970745cd6d0d4adb6fec7f85cb3c9b6bc5c6e70635ccad5b8fbd1a7cfb02e6c7561")))
                throw new NotSupportedException("npc_script_exact_root_required");
            if(_npcScriptIdentity is not null)throw new InvalidOperationException("npc_script_already_prepared");
            _active=true;_failure=null;
            try
            {
                byte[] terminated=new byte[exactPath.Length+1];exactPath.CopyTo(terminated,0);
                // Existing verified announcement byte-load leaf; no announcement execution grant.
                if(ScheduledNative.Load(_handle,terminated,out int module)!=0)
                    throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                if(FunctionNative.Capture(_handle,module,"main",out int reference)!=0)
                    throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                var result=create(module,reference);
                _npcScriptIdentity=result;return result;
            }
            catch{_faulted=true;throw;}
            finally{_active=false;}
        }
    }
    internal void ValidateNpcScriptIdentity(VerifiedNpcScriptIdentity identity)
    {
        lock(_gate)
        {
            RequireFunctionOwner();
            if(!ReferenceEquals(_npcScriptIdentity,identity))throw new InvalidOperationException("npc_script_owner_identity");
            _active=true;
            try
            {
                if(FunctionNative.Validate(_handle,identity.Module,"main",identity.MainReference)!=0)
                    throw new InvalidOperationException("npc_script_main_identity_changed");
            }
            finally{_active=false;}
        }
    }
    internal IntPtr NpcScriptNativeHandle(VerifiedNpcScriptIdentity identity)
    {lock(_gate){ValidateNpcScriptIdentity(identity);return _handle;}}
    internal NpcScriptMainResult ExecuteNpcScriptMain(VerifiedNpcScriptIdentity identity,int player,int world,
        IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive)
    {
        ArgumentNullException.ThrowIfNull(validateLive);
        lock(_gate)
        {
            ValidateNpcScriptIdentity(identity);validateLive();
            if(token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||player<=0||player>=1800)
                throw new InvalidOperationException("npc_script_invocation_contract");
            _active=true;_failure=null;
            try
            {
                int status=NpcScriptNative.Execute(_handle,identity.Module,VerifiedNpcScriptIdentity.FixedScriptId,
                    identity.MainReference,player,world,token,remaining,validator,out int result,out int entered,out int unsupported);
                if(status!=0||_failure is not null)throw new InvalidOperationException("npc_script_borrow_rejected",_failure);
                _active=false;validateLive();
                return new(result!=0,entered!=0,unsupported!=0);
            }
            catch{_faulted=true;throw;}
            finally{_active=false;}
        }
    }
    private static class NpcScriptNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_main",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int player,int world,
            IntPtr token,IntPtr remaining,IntPtr validator,out int result,out int entered,out int unsupported);
    }

}
