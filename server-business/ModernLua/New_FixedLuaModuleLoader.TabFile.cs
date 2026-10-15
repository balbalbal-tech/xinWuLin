using System.Runtime.InteropServices;
using System.Text;
using Recovered.GS.Configuration;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private TabFileCallback? _tabFileCallback;
    private New_GTaskTabFileCache? _tabFileCache;
    // Borrow the shared cache. VM disposal does not invent script Unload calls.
    public void EnableVerifiedTabFile(New_GTaskTabFileCache cache)
    {
        ArgumentNullException.ThrowIfNull(cache);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_handle == IntPtr.Zero, this);
            if (_active || _faulted || _tabFileCallback != null || Native.Count(_handle) != 0)
                throw new InvalidOperationException("module_tabfile_install_phase");
            _tabFileCache = cache; _tabFileCallback = AccessTabFile;
            if (InstallTabFile(_handle, _tabFileCallback, IntPtr.Zero) != 0)
            { _faulted = true; throw new InvalidOperationException("module_tabfile_install_failed"); }
        }
    }
    private int AccessTabFile(IntPtr context, int operation, IntPtr path, nuint pathLength,
        int row, int column, IntPtr columnName, nuint columnLength, IntPtr defaultValue,
        nuint defaultLength, int encoding, IntPtr output, nuint capacity, out nuint written, out int result)
    {
        written = 0; result = 0;
        try
        {
            if (context != IntPtr.Zero || !_active || _handle == IntPtr.Zero || _tabFileCache == null)
                throw new InvalidOperationException("module_tabfile_owner");
            byte[] name = ReadBytes(path, pathLength, 511);
            if (name.Any(x => x is 0 or > 127)) throw new NotSupportedException("module_tabfile_path_domain");
            string key = Encoding.ASCII.GetString(name);
            switch (operation)
            {
                case 0: result = _tabFileCache.Load(key); return 0;
                case 1: result = _tabFileCache.Unload(key); return 0;
                case 2: result = _tabFileCache.GetRowCount(key); return 0;
                case 3: result = _tabFileCache.GetColumnCount(key); return 0;
                case 4: result = _tabFileCache.InspectReferenceCount(key) > 0 ? 1 : 0; return 0;
            }
            if (operation is not (5 or 6)) throw new InvalidOperationException("module_tabfile_operation");
            byte[] fallback = ReadBytes(defaultValue, defaultLength, 1023);
            byte[] value = operation == 5
                ? _tabFileCache.GetData(key, row, column, fallback, encoding)
                : _tabFileCache.GetData(key, row, ReadBytes(columnName, columnLength, 1023), fallback, encoding);
            if (output == IntPtr.Zero || value.Length > 1023 || (nuint)value.Length > capacity)
                throw new InvalidDataException("module_tabfile_output_budget");
            Marshal.Copy(value, 0, output, value.Length); written = (nuint)value.Length; return 0;
        }
        catch (Exception ex) { _failure = ex; return 1; }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int TabFileCallback(IntPtr context, int operation, IntPtr path, nuint pathLength,
        int row, int column, IntPtr columnName, nuint columnLength, IntPtr defaultValue,
        nuint defaultLength, int encoding, IntPtr output, nuint capacity, out nuint written, out int result);
    [DllImport("fixed_module_lua", EntryPoint = "module_loader_install_tabfile", CallingConvention = CallingConvention.Cdecl)]
    private static extern int InstallTabFile(IntPtr owner, TabFileCallback callback, IntPtr context);
}
