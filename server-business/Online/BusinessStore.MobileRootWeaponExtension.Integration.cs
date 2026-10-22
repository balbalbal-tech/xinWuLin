using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal static partial class MobileRootWeaponExtensionPolicy
{
    // Include historical grant rows, not only live stacks. The base identity
    // enumeration intentionally excludes Root medicine; callers union once.
    internal static IEnumerable<MobileWeaponWireIdentity> AllMedicineGrantIdentities(OnlineState state)=>
        state.MobileMetricRecords.Values.Where(m=>m.RootMedicine is not null)
            .SelectMany(m=>m.RootMedicine!.Grant.Items.Concat(m.RootMedicine.ConfiguredV3 is{} v?new[]{v.Grant.Item}:Array.Empty<MobileRootMedicineItem>())).Select(i=>new MobileWeaponWireIdentity(i.WireGuid,i.SerialNumber));

    internal static long CommittedTimeHighWatermark(OnlineState state,uint id)
    {
        var p=state.AdventurePlayers[id];var m=state.MobileMetricRecords[id];
        long high=p.CreatedUtc.ToUnixTimeMilliseconds();
        void Include(long? time){if(time is long value)high=Math.Max(high,value);}
        var weapons=MobileTumoEquipmentPolicy.Find(state,id)!;
        foreach(var item in MobileTumoEquipmentPolicy.Instances(weapons))Include(item.Grant.AcceptedMs);
        if(weapons.RootWeaponExtension is{} extension)Include(extension.Grant.AcceptedMs);
        var ledger=state.MobileTumoCasts![id];
        foreach(var c in ledger.Casts)
        {
            Include(c.AcceptedMs);Include(c.EndedMs);
            foreach(var impact in MobileBladeRootCombatPolicy.Impacts(c))Include(impact.ResolvedMs);
            Include(c.OrdinaryMissile?.ActivatedMs);Include(c.OrdinaryMissile?.RetiredMs);
        }
        foreach(var g in ledger.GasSupplies??[])Include(g.AcceptedMs);
        if(m.SelfSupport is{} support)foreach(var c in support.Casts){Include(c.AcceptedMs);Include(c.EndedMs);}
        if(m.RootMedicine is{} medicine){Include(medicine.Grant.AcceptedMs);Include(medicine.ConfiguredV3?.Grant.AcceptedMs);foreach(var u in MobileRootMedicinePolicy.AllUses(medicine))Include(u.AcceptedMs);}
        if(m.RootEnemyCombat is{} enemy)
        {foreach(var c in enemy.Counters)Include(c.AcceptedMs);foreach(var d in enemy.Deaths)Include(d.AcceptedMs);foreach(var r in enemy.Revives)Include(r.AcceptedMs);}
        return high;
    }
}
