using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;

public sealed partial class New_FixedLuaModuleLoader
{
    private bool _itemPackingEnabled;
    // Explicit construction capability. No Player, item instance, or inventory access.
    public void EnableVerifiedItemPacking()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_handle == IntPtr.Zero, this);
            if (_active || _faulted || _itemPackingEnabled || Native.Count(_handle) != 0)
                throw new InvalidOperationException("module_item_packing_install_phase");
            if (InstallItemPacking(_handle) != 0)
            { _faulted = true; throw new InvalidOperationException("module_item_packing_install_failed"); }
            _itemPackingEnabled = true;
        }
    }
    [DllImport("fixed_module_lua", EntryPoint = "module_loader_install_item_packing", CallingConvention = CallingConvention.Cdecl)]
    private static extern int InstallItemPacking(IntPtr owner);
}
