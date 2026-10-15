using System.Runtime.InteropServices;
namespace Jianxia2.BusinessScripts;
public sealed partial class New_FixedLuaModuleLoader
{
    // Executes only the fixed equip_shop root's pure source table lookup.
    // The returned original slot is not a mobile inventory/equipment slot mapping.
    public int? ReadEquipPosition(FixedLuaFunctionReference reference,int? detail)
    {
        ArgumentNullException.ThrowIfNull(reference);
        lock(_gate)
        {
            RequireFunctionOwner();
            if(reference.ModulePath!=VerifiedEquipShopEntries.ModulePath||reference.Function!="get_equip_pos")
                throw new InvalidOperationException("equip_query_function_domain");
            ValidateFunction(reference);
            _active=true;
            try
            {
                if(EquipQueryNative.Read(_handle,reference.Module,reference.Reference,detail.HasValue?1:0,detail.GetValueOrDefault(),out int hasValue,out int value)!=0)
                    throw new InvalidOperationException(Marshal.PtrToStringUTF8(Native.Error(_handle)),_failure);
                return hasValue==0?null:value;
            }
            finally{_active=false;}
        }
    }
    private static class EquipQueryNative
    {
        [DllImport("fixed_module_lua",EntryPoint="module_loader_equip_position",CallingConvention=CallingConvention.Cdecl)]internal static extern int Read(IntPtr vm,int module,int reference,int hasDetail,int detail,out int hasValue,out int value);
    }
}
