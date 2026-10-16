using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private VerifiedNpcScriptIdentity? _npcScriptIdentity;
    private VerifiedNpcScriptIdentity? _npcReaderIdentity;
    internal VerifiedNpcScriptIdentity PrepareNpcScriptIdentity(byte[] exactPath,Func<int,int,int[],VerifiedNpcScriptIdentity> create)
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
                var references=new int[5];
                for(int i=0;i<references.Length;i++)
                    if(FunctionNative.Capture(_handle,module,VerifiedNpcScriptIdentity.NamedCallbackName(i+1),out references[i])!=0)
                        throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                var result=create(module,reference,references);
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
            // Native has checked the exact phase6 token immediately before this
            // synchronous managed provider. Only identity reads are permitted;
            // Execute/Load/Dispose retain their ordinary active-owner rejection.
            if(_active&&ReferenceEquals(_npcReaderIdentity,identity)&&ReferenceEquals(_npcScriptIdentity,identity)&&_handle!=IntPtr.Zero&&!_faulted)return;
            RequireFunctionOwner();
            if(!ReferenceEquals(_npcScriptIdentity,identity))throw new InvalidOperationException("npc_script_owner_identity");
            _active=true;
            try
            {
                if(FunctionNative.Validate(_handle,identity.Module,"main",identity.MainReference)!=0)
                    throw new InvalidOperationException("npc_script_main_identity_changed");
                for(int id=1;id<=5;id++)
                    if(FunctionNative.Validate(_handle,identity.Module,VerifiedNpcScriptIdentity.NamedCallbackName(id),identity.NamedReference(id))!=0)
                        throw new InvalidOperationException("npc_script_named_identity_changed");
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
            RequireFunctionOwner();ValidateNpcScriptIdentity(identity);validateLive();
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
    internal NpcScriptMainResult ExecuteNpcScriptMainWithReaders(VerifiedNpcScriptIdentity identity,int player,int world,
        IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive,Func<NpcTalkWorldPosition> readWorldPosition,
        Func<ReadOnlyMemory<byte>?> readTargetName,Func<int,int> readSubSystemOpen)
    {
        ArgumentNullException.ThrowIfNull(validateLive);ArgumentNullException.ThrowIfNull(readWorldPosition);ArgumentNullException.ThrowIfNull(readTargetName);ArgumentNullException.ThrowIfNull(readSubSystemOpen);
        lock(_gate)
        {
            RequireFunctionOwner();ValidateNpcScriptIdentity(identity);
            try{if(NpcScriptReaderNative.Abi()!=1)throw new InvalidOperationException("npc_script_reader_native_abi");}
            catch(EntryPointNotFoundException error){throw new InvalidOperationException("npc_script_reader_native_abi_missing",error);}
            validateLive();
            if(token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||player<=0||player>=1800)
                throw new InvalidOperationException("npc_script_reader_invocation_contract");
            NpcScriptReaderCallback reader=(IntPtr context,int op,int actualPlayer,int argument,out int map,out int x,out int y,IntPtr output,nuint capacity,out nuint length,out int hasValue)=>
            {
                map=x=y=hasValue=0;length=0;
                try
                {
                    if(context!=IntPtr.Zero||!_active||_npcReaderIdentity is not null||actualPlayer!=player||!ReferenceEquals(_npcScriptIdentity,identity))
                        throw new InvalidOperationException("npc_script_reader_callback_owner");
                    _npcReaderIdentity=identity;validateLive();
                    if(op==1)
                    {
                        var value=readWorldPosition();map=value.MapId;x=value.X;y=value.Y;hasValue=1;
                    }
                    else if(op==2)
                    {
                        var value=readTargetName();
                        if(value.HasValue)
                        {
                            byte[] bytes=value.Value.ToArray();
                            if(bytes.Length>31||bytes.Contains((byte)0)||(nuint)bytes.Length>capacity||output==IntPtr.Zero)
                                throw new InvalidDataException("npc_script_target_name_domain");
                            Marshal.Copy(bytes,0,output,bytes.Length);length=(nuint)bytes.Length;hasValue=1;
                        }
                    }
                    else if(op==3){map=readSubSystemOpen(argument);hasValue=1;}
                    else throw new NotSupportedException("npc_script_reader_operation");
                    validateLive();return 0;
                }
                catch(Exception error){_failure=error;return 1;}
                finally{_npcReaderIdentity=null;}
            };
            _active=true;_failure=null;
            try
            {
                int status=NpcScriptReaderNative.Execute(_handle,identity.Module,VerifiedNpcScriptIdentity.FixedScriptId,identity.MainReference,
                    player,world,token,remaining,validator,reader,IntPtr.Zero,out int result,out int entered,out int unsupported);
                if(status!=0||_failure is not null)throw new InvalidOperationException("npc_script_reader_provider_failed",_failure);
                string? ordinaryError=result==0?Marshal.PtrToStringUTF8(Native.Error(_handle)):null;
                _active=false;validateLive();return new(result!=0,entered!=0,unsupported!=0){OrdinaryError=ordinaryError};
            }
            catch{_faulted=true;throw;}
            finally{_npcReaderIdentity=null;_active=false;GC.KeepAlive(reader);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcScriptReaderCallback(IntPtr context,int op,int actualPlayer,int argument,out int map,out int x,out int y,
        IntPtr output,nuint capacity,out nuint length,out int hasValue);
    private static class NpcScriptReaderNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_reader_abi",CallingConvention=CallingConvention.Cdecl)]internal static extern int Abi();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_main_v2",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int player,int world,IntPtr token,IntPtr remaining,IntPtr validator,
            NpcScriptReaderCallback reader,IntPtr context,out int result,out int entered,out int unsupported);
    }
    private static class NpcScriptNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_main",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int player,int world,
            IntPtr token,IntPtr remaining,IntPtr validator,out int result,out int entered,out int unsupported);
    }

}
