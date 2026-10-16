using System.Runtime.InteropServices;
using System.Text;
namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    private void PrepareNpcTalkModules(string directory)
    {
        byte[] source=VerifiedNpcTaskManagerExecution.Read(directory);
        foreach(Module module in _modules)
            Check(module,NpcTalkModuleNative.Prepare(module.Handle,source,(nuint)source.Length));
    }
    private long RunNpcTalkModule(Module module,byte[] code,NpcTalkBorrow borrow)
    {
        if(_current!=null||borrow.Phase!=NpcTalkPhase.CenterDate||borrow.ModuleId!=0)
            throw new InvalidOperationException("npc_talk_module_already_active");
        Check(module,Native.Inspect(module.Handle,out int watches,out _));
        if(watches!=module.WatchCount)throw new InvalidOperationException("npc_talk_module_watch_changed");
        NpcTalkHistoryCallback history=CreateNpcTalkHistoryCallback(module,error=>borrow.Failure??=error);
        NpcTalkOpenTimeCallback open=(IntPtr context,int moduleId,int player,IntPtr path,nuint length,out uint value)=>
        {
            value=0;
            try
            {
                if(context!=IntPtr.Zero||_current!=module||moduleId!=module.Id||length>255||path==IntPtr.Zero)
                    throw new InvalidOperationException("npc_talk_open_time_callback");
                _=RequireNpcTalkPlayer(player,NpcTalkPhase.NewDayModule,moduleId);
                byte[] bytes=new byte[checked((int)length)];Marshal.Copy(path,bytes,0,bytes.Length);
                if(bytes.Any(b=>b==0||b>127))throw new InvalidOperationException("npc_talk_open_time_path");
                string actualPath=Encoding.ASCII.GetString(bytes);
                if(actualPath!=module.Path&&actualPath!=VerifiedBaseHandlerRegistrationEntry.ModulePath)
                    throw new NotSupportedException("npc_talk_open_time_foreign_module");
                value=(_phase3Host??throw new InvalidOperationException("npc_talk_phase_host_missing")).GetOpenTime(actualPath);
                _=RequireNpcTalkPlayer(player,NpcTalkPhase.NewDayModule,moduleId);
                return 0;
            }
            catch(Exception error){borrow.Failure??=error;return 1;}
        };
        _current=module;
        bool entered=false;
        try
        {
            _center!.EnterNpcTalkModule(borrow.Token,module.Id,module.Handle.DangerousGetHandle());entered=true;
            int status=NpcTalkModuleNative.Call(module.Handle,module.Id,borrow.Player.ReadPlayerIndex(),borrow.Player.ReadSubWorldIndex(),
                code,(nuint)code.Length,borrow.Token,borrow.Remaining,borrow.Validator,history,open,IntPtr.Zero);
            if(borrow.Failure is not null)System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(borrow.Failure).Throw();
            Check(module,status);
            Check(module,Native.Inspect(module.Handle,out int after,out _));
            if(after!=module.WatchCount)throw new InvalidOperationException("npc_talk_module_watch_changed");
            return 1;
        }
        finally
        {
            // Native protected call has unwound before phase restoration. The
            // source Send leaves the copied two Player globals in this target VM.
            _current=null;
            if(entered)_center!.LeaveNpcTalkModule(borrow.Token);
            GC.KeepAlive(history);GC.KeepAlive(open);
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int NpcTalkOpenTimeCallback(IntPtr context,int module,int player,IntPtr path,nuint length,out uint value);
    private static class NpcTalkModuleNative
    {
        [DllImport("business_lua",EntryPoint="isolate_npc_talk_module_prepare",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Prepare(Vm vm,byte[] source,nuint length);
        [DllImport("business_lua",EntryPoint="isolate_npc_talk_module_call",CallingConvention=CallingConvention.Cdecl)]
        internal static extern int Call(Vm vm,int module,int player,int world,byte[] code,nuint length,IntPtr token,IntPtr remaining,
            IntPtr validator,NpcTalkHistoryCallback history,NpcTalkOpenTimeCallback open,IntPtr context);
    }
}
