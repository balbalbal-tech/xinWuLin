using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class New_FixedLuaModuleLoader
{
    internal NpcScriptMainResult ExecuteNpcScriptMainWithSay(VerifiedNpcScriptIdentity identity,int player,int world,
        IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive,Func<NpcTalkWorldPosition> readWorldPosition,
        Func<ReadOnlyMemory<byte>?> readTargetName,Func<int,int> readSubSystemOpen,Func<int,int,int> readLifeSkillLevel,Action<ReadOnlyMemory<byte>,IReadOnlyList<ReadOnlyMemory<byte>>> issueSay)
    {
        ArgumentNullException.ThrowIfNull(validateLive);ArgumentNullException.ThrowIfNull(readWorldPosition);ArgumentNullException.ThrowIfNull(readTargetName);ArgumentNullException.ThrowIfNull(readSubSystemOpen);ArgumentNullException.ThrowIfNull(readLifeSkillLevel);ArgumentNullException.ThrowIfNull(issueSay);
        lock(_gate)
        {
            RequireFunctionOwner();ValidateNpcScriptIdentity(identity);
            try{if(NpcSayReaderNative.Abi()!=1)throw new InvalidOperationException("npc_script_life_reader_native_abi");}
            catch(EntryPointNotFoundException error){throw new InvalidOperationException("npc_script_life_reader_native_abi_missing",error);}
            validateLive();
            if(token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||player<=0||player>=1800)
                throw new InvalidOperationException("npc_script_reader_invocation_contract");
            NpcSayReaderCallback reader=(IntPtr context,int op,int actualPlayer,int argument,int argument2,out int map,out int x,out int y,IntPtr output,nuint capacity,out nuint length,out int hasValue)=>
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
                    else if(op==4){map=readLifeSkillLevel(argument,argument2);hasValue=1;}
                    else throw new NotSupportedException("npc_script_reader_operation");
                    validateLive();return 0;
                }
                catch(Exception error){_failure=error;return 1;}
                finally{_npcReaderIdentity=null;}
            };
            NpcSayCallback say=(IntPtr context,int actualPlayer,IntPtr title,nuint titleLength,int count,IntPtr options,IntPtr lengths)=>
            {
                try
                {
                    if(context!=IntPtr.Zero||!_active||_npcReaderIdentity is not null||actualPlayer!=player||!ReferenceEquals(_npcScriptIdentity,identity)||count<0||count>50)
                        throw new InvalidOperationException("npc_say_callback_owner_or_count");
                    _npcReaderIdentity=identity;validateLive();
                    byte[] Copy(IntPtr pointer,nuint length)
                    {
                        if(length>int.MaxValue||length!=0&&pointer==IntPtr.Zero)throw new InvalidDataException("npc_say_callback_bytes");
                        var bytes=new byte[(int)length];if(bytes.Length!=0)Marshal.Copy(pointer,bytes,0,bytes.Length);return bytes;
                    }
                    var ownedTitle=Copy(title,titleLength);
                    if(count!=0&&(options==IntPtr.Zero||lengths==IntPtr.Zero))throw new InvalidDataException("npc_say_callback_options");
                    var ownedOptions=new ReadOnlyMemory<byte>[count];
                    for(int i=0;i<count;i++)
                    {
                        IntPtr pointer=Marshal.ReadIntPtr(options,checked(i*IntPtr.Size));
                        nuint length=unchecked((nuint)Marshal.ReadIntPtr(lengths,checked(i*IntPtr.Size)));
                        ownedOptions[i]=Copy(pointer,length);
                    }
                    issueSay(ownedTitle,Array.AsReadOnly(ownedOptions));validateLive();return 0;
                }
                catch(Exception error){_failure=error;return 1;}
                finally{_npcReaderIdentity=null;}
            };
            _active=true;_failure=null;
            try
            {
                int status=NpcSayReaderNative.Execute(_handle,identity.Module,VerifiedNpcScriptIdentity.FixedScriptId,identity.MainReference,
                    player,world,token,remaining,validator,reader,IntPtr.Zero,say,IntPtr.Zero,out int result,out int entered,out int unsupported);
                if(status!=0||_failure is not null)throw new InvalidOperationException("npc_script_reader_provider_failed",_failure);
                string? ordinaryError=result==0?Marshal.PtrToStringUTF8(Native.Error(_handle)):null;
                _active=false;validateLive();return new(result!=0,entered!=0,unsupported!=0){OrdinaryError=ordinaryError};
            }
            catch{_faulted=true;throw;}
            finally{_npcReaderIdentity=null;_active=false;GC.KeepAlive(reader);GC.KeepAlive(say);}
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcSayReaderCallback(IntPtr context,int op,int actualPlayer,int argument,int argument2,out int map,out int x,out int y,
        IntPtr output,nuint capacity,out nuint length,out int hasValue);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcSayCallback(IntPtr context,int actualPlayer,IntPtr title,nuint titleLength,int count,IntPtr options,IntPtr lengths);
    private static class NpcSayReaderNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_say_abi",CallingConvention=CallingConvention.Cdecl)]internal static extern int Abi();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_main_v4",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int player,int world,IntPtr token,IntPtr remaining,IntPtr validator,
            NpcSayReaderCallback reader,IntPtr context,NpcSayCallback say,IntPtr sayContext,out int result,out int entered,out int unsupported);
    }
}
