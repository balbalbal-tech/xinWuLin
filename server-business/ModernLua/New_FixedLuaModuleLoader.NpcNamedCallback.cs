using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

internal sealed record NpcScriptNamedResult(bool ReturnedNormally,bool Succeeded,bool Entered,int LuaStatus,
    bool Unsupported,string? OrdinaryError,Exception? ValidationFailure);

public sealed partial class New_FixedLuaModuleLoader
{
    internal NpcScriptNamedResult ExecuteNpcNamedCallback(VerifiedNpcScriptIdentity identity,int callbackId,
        int player,int playerId,int world,IntPtr token,IntPtr remaining,IntPtr validator,Action validateLive,
        Func<int> readPlayerLevel,Action<ReadOnlyMemory<byte>,IReadOnlyList<ReadOnlyMemory<byte>>> issueSay,
        Action<int,ReadOnlyMemory<byte>,ReadOnlyMemory<byte>> issueTalk)
    {
        ArgumentNullException.ThrowIfNull(validateLive);ArgumentNullException.ThrowIfNull(readPlayerLevel);
        ArgumentNullException.ThrowIfNull(issueSay);ArgumentNullException.ThrowIfNull(issueTalk);
        lock(_gate)
        {
            RequireFunctionOwner();ValidateNpcScriptIdentity(identity);
            int reference=identity.NamedReference(callbackId);
            try{if(NpcNamedNative.Abi()!=1)throw new InvalidOperationException("npc_named_native_abi");}
            catch(EntryPointNotFoundException error){throw new InvalidOperationException("npc_named_native_abi_missing",error);}
            validateLive();
            if(token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||player<=0||player>=1800)
                throw new InvalidOperationException("npc_named_invocation_contract");
            bool providerActive=false;
            void Begin(IntPtr context,int actualPlayer)
            {
                if(context!=IntPtr.Zero||!_active||providerActive||actualPlayer!=player||
                   !ReferenceEquals(_npcScriptIdentity,identity)||!ReferenceEquals(_npcReaderIdentity,identity))
                    throw new InvalidOperationException("npc_named_provider_owner");
                providerActive=true;validateLive();
            }
            static byte[] Copy(IntPtr pointer,nuint length,int maximum)
            {
                if(length>(nuint)maximum||length!=0&&pointer==IntPtr.Zero)throw new InvalidDataException("npc_named_provider_bytes");
                byte[] bytes=new byte[(int)length];if(bytes.Length!=0)Marshal.Copy(pointer,bytes,0,bytes.Length);return bytes;
            }
            NpcNamedReaderCallback reader=(IntPtr context,int op,int actualPlayer,int argument,int argument2,
                out int map,out int x,out int y,IntPtr output,nuint capacity,out nuint length,out int has)=>
            {
                map=x=y=has=0;length=0;
                try
                {
                    Begin(context,actualPlayer);
                    if(op!=5||argument!=player||argument2!=0)throw new NotSupportedException("npc_named_reader_domain");
                    map=readPlayerLevel();has=1;validateLive();return 0;
                }
                catch(Exception error){_failure??=error;return 1;}
                finally{providerActive=false;}
            };
            NpcNamedSayCallback say=(IntPtr context,int actualPlayer,IntPtr title,nuint titleLength,int count,IntPtr options,IntPtr lengths)=>
            {
                try
                {
                    Begin(context,actualPlayer);
                    if(count<0||count>50||count!=0&&(options==IntPtr.Zero||lengths==IntPtr.Zero))throw new InvalidDataException("npc_named_say_options");
                    byte[] ownedTitle=Copy(title,titleLength,2047);var ownedOptions=new ReadOnlyMemory<byte>[count];
                    for(int i=0;i<count;i++)ownedOptions[i]=Copy(Marshal.ReadIntPtr(options,checked(i*IntPtr.Size)),
                        unchecked((nuint)Marshal.ReadIntPtr(lengths,checked(i*IntPtr.Size))),255);
                    issueSay(ownedTitle,Array.AsReadOnly(ownedOptions));validateLive();return 0;
                }
                catch(Exception error){_failure??=error;return 1;}
                finally{providerActive=false;}
            };
            NpcNamedTalkCallback talk=(IntPtr context,int actualPlayer,int count,IntPtr callback,nuint callbackLength,IntPtr text,nuint textLength)=>
            {
                try
                {
                    Begin(context,actualPlayer);
                    if(count!=1||callbackLength!=0)throw new NotSupportedException("npc_named_talk_domain");
                    issueTalk(count,Copy(callback,callbackLength,0),Copy(text,textLength,2046));validateLive();return 0;
                }
                catch(Exception error){_failure??=error;return 1;}
                finally{providerActive=false;}
            };
            // Phase7 validator may read this exact identity throughout the call;
            // providerActive separately guards callbacks from recursive entry.
            _active=true;_failure=null;_npcReaderIdentity=identity;
            try
            {
                int status=NpcNamedNative.Execute(_handle,identity.Module,VerifiedNpcScriptIdentity.FixedScriptId,reference,callbackId,
                    player,playerId,world,token,remaining,validator,reader,IntPtr.Zero,say,IntPtr.Zero,talk,IntPtr.Zero,
                    out int result,out int entered,out int luaStatus,out int unsupported);
                if(status!=0)throw new InvalidOperationException("npc_named_native_admission_failed",_failure);
                _npcReaderIdentity=null;_active=false;Exception? failure=_failure;string? ordinaryError=null;
                try{if(result==0)ordinaryError=Marshal.PtrToStringUTF8(Native.Error(_handle));validateLive();}
                catch(Exception error){failure??=error;}
                if(failure is not null)_faulted=true;
                return new(true,result!=0,entered!=0,luaStatus,unsupported!=0,ordinaryError,failure);
            }
            catch{_faulted=true;throw;}
            finally
            {
                _npcReaderIdentity=null;_active=false;
                GC.KeepAlive(reader);GC.KeepAlive(say);GC.KeepAlive(talk);
            }
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcNamedReaderCallback(IntPtr context,int op,int actualPlayer,int argument,int argument2,
        out int map,out int x,out int y,IntPtr bytes,nuint capacity,out nuint length,out int has);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcNamedSayCallback(IntPtr context,int actualPlayer,IntPtr title,nuint titleLength,int count,IntPtr options,IntPtr lengths);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcNamedTalkCallback(IntPtr context,int actualPlayer,int count,IntPtr callback,nuint callbackLength,IntPtr text,nuint textLength);
    private static class NpcNamedNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_named_abi",CallingConvention=CallingConvention.Cdecl)]internal static extern int Abi();
        [DllImport("fixed_module_lua",EntryPoint="module_loader_npc_named_v5",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Execute(IntPtr vm,int module,uint hash,int reference,int callbackId,int player,int playerId,int world,
            IntPtr token,IntPtr remaining,IntPtr validator,NpcNamedReaderCallback reader,IntPtr readerContext,
            NpcNamedSayCallback say,IntPtr sayContext,NpcNamedTalkCallback talk,IntPtr talkContext,
            out int result,out int entered,out int luaStatus,out int unsupported);
    }
}
