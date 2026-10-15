using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private MkTimeCallback? _mkTimeCallback;
    // Scalar boundary only: LocalCalendarMkTime invokes the actual host CRT.
    public void EnableVerifiedMkTime()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_handle == IntPtr.Zero, this);
            if (_active || _faulted || _mkTimeCallback != null || Native.Count(_handle) != 0)
                throw new InvalidOperationException("module_mktime_install_phase");
            _mkTimeCallback = AccessMkTime;
            if (InstallMkTime(_handle, _mkTimeCallback, IntPtr.Zero) != 0)
            { _faulted = true; throw new InvalidOperationException("module_mktime_install_failed"); }
        }
    }
    private int AccessMkTime(IntPtr context, int count, IntPtr numbers, out double result)
    {
        result = 0;
        try
        {
            if (context != IntPtr.Zero || !_active || _handle == IntPtr.Zero || count is not (3 or 6) || numbers == IntPtr.Zero)
                throw new InvalidOperationException("module_mktime_owner");
            double[] values = new double[count];
            Marshal.Copy(numbers, values, 0, count);
            result = LocalCalendarMkTime.FromLuaNumbers(values) ?? throw new InvalidOperationException("module_mktime_arity");
            return 0;
        }
        catch (Exception e) { _failure = e; return 1; }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int MkTimeCallback(IntPtr context, int count, IntPtr numbers, out double result);
    [DllImport("fixed_module_lua", EntryPoint = "module_loader_install_mktime", CallingConvention = CallingConvention.Cdecl)]
    private static extern int InstallMkTime(IntPtr owner, MkTimeCallback callback, IntPtr context);
}
