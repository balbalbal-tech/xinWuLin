using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class CombatTestEquipmentDirectoryView
{
    internal static bool ValidJson(JsonElement value)
    {
        if(Encoding.UTF8.GetByteCount(value.GetRawText())>CombatTestEquipmentDirectoryContract.MaximumPageBytes||!AdventureEnvelope.Object(value,"directorySha256 planSha256 page pageSize pageCount totalDefinitions entries".Split(' ')))return false;
        var entries=value.GetProperty("entries");if(entries.ValueKind!=JsonValueKind.Array||entries.GetArrayLength()>CombatTestEquipmentDirectoryContract.MaximumPageSize)return false;
        return entries.EnumerateArray().All(e=>AdventureEnvelope.Object(e,"genre detail particular name requiredLevel weight physicalMin physicalMax magicMin magicMax presentation inDefaultGrantPlan".Split(' ')));
    }
    internal static bool Accept(CombatTestState current,CombatTestEquipmentDirectoryRequest request,CombatTestEquipmentDirectoryPage page,long now)=>current.Map==100&&current.MenuToken==request.MenuToken&&current.MenuExpiresUnixMs>now&&CombatTestEquipmentDirectoryContract.Matches(request,page);
    internal static string RowText(CombatTestEquipmentDirectoryEntry row)=>$"{row.Name}  等级{row.RequiredLevel}  重量{row.Weight}  外功{row.PhysicalMin}–{row.PhysicalMax}  内功{row.MagicMin}–{row.MagicMax}\n{(row.InDefaultGrantPlan?"默认测试计划成员，实际领取资格由服务器核验":"仅目录查看，不开放领取")} · {(row.Presentation=="unproven"?"展示未证":row.Presentation=="new-type-fallback"?"NEW类型外观替代，非原映射":"已登记展示绑定")}";
}
