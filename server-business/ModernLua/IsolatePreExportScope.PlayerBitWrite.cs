using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    private sealed class PlayerBitWriteBorrow(Module target,object lease,int player)
    {
        internal readonly Module Target=target;
        internal readonly object Lease=lease;
        internal readonly int Player=player;
        internal bool Read,Writing,Wrote,EventObserved;
        internal int OldValue,Requested;
    }
    private PlayerBitWriteBorrow? _playerBitWriteBorrow;

    // Executes only the exact already-loaded original bt_SetBitTask(2,0|1).
    // The Host retains and revalidates its actual lease in each synchronous callback.
    internal void WriteCurrentPlayerBit(int playerIndex,int bitIndex,int bitValue,object callerLease,
        Func<int,int,int> readTask,Action<int,int,int,int> writeTask)
    {
        ArgumentNullException.ThrowIfNull(callerLease);ArgumentNullException.ThrowIfNull(readTask);ArgumentNullException.ThrowIfNull(writeTask);
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(playerIndex<=0||playerIndex>=1800||bitIndex!=2||bitValue is not (0 or 1))
                throw new NotSupportedException("isolate_bit_write_domain");
            if(!_originalInitializationQualified||!_completed||!_oldSysCompleted||_phaseFaulted||_current!=null||
                _originalInitializing||_importing||_exporting||_completing||_oldSysCompleting||_diagnosticRunning||
                _calendarAdvancing||_newdayFiring||_newdayLifecycle||_playerBitWriteBorrow!=null)
                throw new InvalidOperationException("isolate_bit_write_stage");
            // Probe before acquiring callback authority: an old DLL cannot start a write.
            try{if(PlayerBitWriteNative.Abi()!=1)throw new InvalidOperationException("isolate_bit_write_native_abi");}
            catch(EntryPointNotFoundException ex){throw new InvalidOperationException("isolate_bit_write_native_abi_missing",ex);}
            VerifyPlayerBitWriteOwners();
            Module target=_modules.Single(x=>x.Id==2);
            if(target.Path!=VerifiedBaseHandlerRegistrationEntry.ModulePath||target.Handle.IsClosed)
                throw new InvalidOperationException("isolate_bit_write_owner");
            var borrow=new PlayerBitWriteBorrow(target,callerLease,playerIndex);
            Exception? failure=null;
            BitWriteReadCallback read=(IntPtr context,int key,int player,out int value)=>
            {
                value=0;
                try
                {
                    ValidatePlayerBitWriteBorrow(borrow,context,player);
                    if(key!=3123||borrow.Read||borrow.Writing)throw new InvalidOperationException("isolate_bit_write_read_contract");
                    value=readTask(key,player);borrow.OldValue=value;borrow.Read=true;return 0;
                }
                catch(Exception ex){failure=ex;return 1;}
            };
            BitWriteSetCallback write=(IntPtr context,int key,int value,int access,int player)=>
            {
                try
                {
                    ValidatePlayerBitWriteBorrow(borrow,context,player);
                    int expected=bitValue==1?borrow.OldValue|2:borrow.OldValue&~2;
                    if(key!=3123||access!=11||!borrow.Read||borrow.Writing||borrow.Wrote||value!=expected)
                        throw new InvalidOperationException("isolate_bit_write_set_contract");
                    borrow.Requested=value;borrow.Writing=true;
                    try{writeTask(key,value,access,player);borrow.Wrote=true;}finally{borrow.Writing=false;}
                    return 0;
                }
                catch(Exception ex){failure=ex;return 1;}
            };
            bool entered=false;
            try
            {
                _playerBitWriteBorrow=borrow;_current=target;entered=true;
                int status;
                try{status=PlayerBitWriteNative.Write(target.Handle,playerIndex,bitIndex,bitValue,read,write,IntPtr.Zero);}
                finally{_current=null;_playerBitWriteBorrow=null;GC.KeepAlive(read);GC.KeepAlive(write);}
                if(failure is not null)throw new InvalidOperationException("isolate_bit_write_authority",failure);
                Check(target,status);
                if(!borrow.Read||!borrow.Wrote||borrow.EventObserved!=(borrow.OldValue!=borrow.Requested))
                    throw new InvalidOperationException("isolate_bit_write_missing_source_callback");
                VerifyPlayerBitWriteOwners();
            }
            catch
            {
                // Source failure retains committed task state; only after native
                // unwind may the whole borrowed script owner be retired.
                if(entered){_phaseFaulted=true;Dispose();}
                throw;
            }
        }
    }
    private void ValidatePlayerBitWriteBorrow(PlayerBitWriteBorrow borrow,IntPtr context,int player)
    {
        if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||_disposed||
            !ReferenceEquals(_playerBitWriteBorrow,borrow)||!ReferenceEquals(_current,borrow.Target)||
            borrow.Target.Id!=2||player!=borrow.Player)
            throw new InvalidOperationException("isolate_bit_write_callback_scope");
    }
    private void VerifyPlayerBitWriteOwners()
    {
        GuardReceipts();ValidateExternalRoutes();
        if(_phase3Host==null)throw new InvalidOperationException("isolate_bit_write_phase_host_missing");
        _=_phase3Host.LastUpdate;
        foreach(Module module in _modules)
        {Check(module,Native.Inspect(module.Handle,out int count,out _));if(count!=module.WatchCount)throw new InvalidOperationException("isolate_bit_write_watch_changed");}
        _=_center!.Inspect();_=_center.InspectInitCounts();
    }
    internal TaskValueChangeFilteredReceipt DispatchTaskValueChangeFromBitWrite(object callerLease,int key,int oldValue,int requested)
    {
        lock(_gate)
        {
            var borrow=_playerBitWriteBorrow??throw new InvalidOperationException("isolate_bit_write_event_borrow_missing");
            ValidatePlayerBitWriteBorrow(borrow,IntPtr.Zero,borrow.Player);
            if(!ReferenceEquals(callerLease,borrow.Lease)||!borrow.Writing||borrow.EventObserved||
                key!=3123||oldValue!=borrow.OldValue||requested!=borrow.Requested||oldValue==requested)
                throw new InvalidOperationException("isolate_bit_write_event_contract");
            borrow.EventObserved=true;
            return DispatchTaskValueChangeZeroWatch("sddd","event_player_taskvalue_change",key,oldValue,requested,borrow);
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int BitWriteReadCallback(IntPtr context,int key,int player,out int value);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int BitWriteSetCallback(IntPtr context,int key,int value,int access,int player);
    private static class PlayerBitWriteNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_player_bit_write_abi",CallingConvention=CallingConvention.Cdecl)]internal static extern int Abi();
        [DllImport("business_lua",EntryPoint="isolate_init_write_player_bit",CallingConvention=CallingConvention.Cdecl)]internal static extern int Write(Vm vm,int player,int bit,int value,BitWriteReadCallback read,BitWriteSetCallback write,IntPtr context);
    }
}
