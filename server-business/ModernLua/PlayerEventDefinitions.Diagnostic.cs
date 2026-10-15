using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class PlayerEventDefinitions
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]internal delegate int DiagnosticCallback(IntPtr context,int operation,IntPtr text,nuint length,long argument,IntPtr budget,out long result);
    private DiagnosticCallback? _diagnosticCallback;
    private bool _diagnosticActive;
    internal void PrepareFiveHourDiagnostic(string directory,DiagnosticCallback callback)
    {
        lock(_gate)
        {
            Guard();if(_diagnosticCallback!=null)throw new InvalidOperationException("diagnostic_repeated_prepare");
            byte[] source=VerifiedIsolateDiagnosticEntry.Read(directory,InspectStoredGdata("gVal2String").Expression);
            _diagnosticCallback=callback;
            Check(DiagnosticNative.Prepare(_handle,source,(nuint)source.Length,callback,IntPtr.Zero));
        }
    }
    internal void RunFiveHourDiagnostic()
    {
        lock(_gate)
        {
            Guard();if(_diagnosticCallback==null||_diagnosticActive)throw new InvalidOperationException("diagnostic_stage");
            _diagnosticActive=true;try{Check(DiagnosticNative.Fire(_handle));}finally{_diagnosticActive=false;GC.KeepAlive(_diagnosticCallback);}
        }
    }
    internal (int Status,string Error) ShowReachedDiagnostic(int kind)
    {
        lock(_gate){Guard();if(!_diagnosticActive)throw new InvalidOperationException("diagnostic_reentry_outside_fire");int status=DiagnosticNative.Show(_handle,kind);return(status,status==0?string.Empty:Marshal.PtrToStringUTF8(Native.Error(_handle))??"diagnostic_center_error");}
    }
    internal long ReadDiagnosticTime(){lock(_gate){Guard();if(!_diagnosticActive)throw new InvalidOperationException("diagnostic_clock_outside_fire");return _readTime();}}
    private static class DiagnosticNative
    {
        [DllImport("business_lua",EntryPoint="event_lua_diagnostic_prepare",CallingConvention=CallingConvention.Cdecl)]internal static extern int Prepare(Handle vm,byte[] source,nuint length,DiagnosticCallback callback,IntPtr context);
        [DllImport("business_lua",EntryPoint="event_lua_diagnostic_fire",CallingConvention=CallingConvention.Cdecl)]internal static extern int Fire(Handle vm);
        [DllImport("business_lua",EntryPoint="event_lua_diagnostic_show",CallingConvention=CallingConvention.Cdecl)]internal static extern int Show(Handle vm,int kind);
    }
}
