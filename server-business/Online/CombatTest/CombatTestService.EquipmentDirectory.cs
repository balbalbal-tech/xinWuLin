using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;
internal sealed partial class CombatTestService
{
    internal CombatTestState? ViewEquipmentDirectory(CombatTestCaller caller,int skillPage,bool detached,CombatTestEquipmentDirectoryRequest? request)
    {
        if(request is null)return View(caller,skillPage,detached);
        if(!CombatTestEquipmentDirectoryContract.ValidRequest(request)||!otherSaved()||!Owned(caller,out var player,out _,out _)||player.Position.Map!=100||authorize(caller,true) is not null)return null;
        var view=View(caller,skillPage,detached);
        if(view is null||view.MenuToken!=request.MenuToken||view.MenuExpiresUnixMs<=Now||FreshProfileCode(store.State,caller.CharacterId).Length!=0)return null;
        var directory=ConfiguredEquipmentDirectory.Current;
        if(request.Page>=directory.PageCount||request.DirectorySha256!=""&&request.DirectorySha256!=directory.Identity)return null;
        var rows=directory.Page(request.Page).Select(d=>new CombatTestEquipmentDirectoryEntry(d.Genre,d.Detail,d.Particular,d.Name,d.RequiredLevel,d.Weight,d.PhysicalMin,d.PhysicalMax,d.MagicMin,d.MagicMax,directory.Presentation(d.Key),directory.GrantEligible(d.Key))).ToArray();
        var page=new CombatTestEquipmentDirectoryPage(directory.Identity,directory.DefaultPlan.Identity,request.Page,directory.PageSize,directory.PageCount,directory.Definitions.Count,Array.AsReadOnly(rows));
        if(!CombatTestEquipmentDirectoryContract.ValidPage(page)||WireJson.Encode(page).Length>CombatTestEquipmentDirectoryContract.MaximumPageBytes)throw new InvalidDataException("combat_test_equipment_directory_capacity");
        return view with{EquipmentDirectory=page};
    }
}
