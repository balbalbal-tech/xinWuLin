using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class IsolatePreExportScope
{
    // Host owns the synchronous borrowed authority; no public callback-install API.
    internal int ReadCurrentPlayerBit(int playerIndex,int bitIndex,Func<int,int> readTask)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_firstThreeCompleted||_phaseFaulted||_current!=null||_importing||_exporting||_completing||_diagnosticRunning)
                throw new InvalidOperationException("isolate_player_bit_stage");
            Module target=_modules.Single(x=>x.Id==2);
            if(target.Path!=VerifiedBaseHandlerRegistrationEntry.ModulePath||target.Handle.IsClosed)
                throw new InvalidOperationException("isolate_player_bit_owner");
            Exception? failure=null;
            PlayerBitCallback callback=(IntPtr context,int key,out int value)=>
            {
                value=0;
                try
                {
                    if(context!=IntPtr.Zero||!Monitor.IsEntered(_gate)||_disposed||_current!=target||key!=3123)
                        throw new InvalidOperationException("isolate_player_bit_callback_scope");
                    value=readTask(key);return 0;
                }
                catch(Exception ex){failure=ex;return 1;}
            };
            _current=target;
            try
            {
                int status=PlayerBitNative.Read(target.Handle,playerIndex,bitIndex,callback,IntPtr.Zero,out int value);
                if(failure is not null)throw new InvalidOperationException("isolate_player_bit_authority",failure);
                Check(target,status);return value;
            }
            finally{_current=null;GC.KeepAlive(callback);}
        }
    }
    // Pure native API capability only. No Player mutation or arbitrary script entry.
    internal int CalculateSafeSetBit(params double[] arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        if(arguments.Length>3)throw new ArgumentOutOfRangeException(nameof(arguments));
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);GuardReceipts();
            if(!_firstThreeCompleted||_phaseFaulted||_current!=null||_importing||_exporting||_completing||_diagnosticRunning)
                throw new InvalidOperationException("isolate_player_bit_stage");
            Module target=_modules.Single(x=>x.Id==2);
            if(target.Path!=VerifiedBaseHandlerRegistrationEntry.ModulePath||target.Handle.IsClosed)
                throw new InvalidOperationException("isolate_player_bit_owner");
            _current=target;
            try { Check(target,PlayerBitNative.Calculate(target.Handle,arguments,arguments.Length,out int result));return result; }
            finally { _current=null; }
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]private delegate int PlayerBitCallback(IntPtr context,int key,out int value);
    private static class PlayerBitNative
    {
        [DllImport("business_lua",EntryPoint="isolate_init_calculate_set_bit",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Calculate(Vm vm,[In]double[] arguments,int count,out int value);
        [DllImport("business_lua",EntryPoint="isolate_init_read_player_bit",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Read(Vm vm,int player,int bit,PlayerBitCallback callback,IntPtr context,out int value);
    }
}
