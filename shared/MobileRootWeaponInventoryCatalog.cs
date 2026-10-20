namespace Jianxia2.Shared;

// Finite source-backed NEW inventory identity proposal, not a skill/ownership
// admission. Public callers must possess the exact independent capability.
public sealed record MobileRootWeaponInventoryEntry(uint Type,int SourceInstanceId,int Detail,int Particular,int Weight,string Name,uint WirePrefix);
public static class MobileRootWeaponInventoryCatalog
{
    public const string PolicyId="NEW-root-stick-spear-source-inventory-v1";
    public static IReadOnlyList<MobileRootWeaponInventoryEntry> Entries{get;}=Array.AsReadOnly(new[]{
        new MobileRootWeaponInventoryEntry(1009,8,5,29,50,"水火棍",0x6B000000),
        new MobileRootWeaponInventoryEntry(1006,9,6,97,20,"铁枪",0x6C000000)});
    public static MobileRootWeaponInventoryEntry? Find(uint type)=>Entries.SingleOrDefault(e=>e.Type==type);
    public static uint WireGuid(uint character,uint type)
    {
        if(character is 0 or >0xFFFFFF||Find(type) is not{} e)throw new InvalidDataException("root_weapon_inventory_identity");
        return e.WirePrefix|character;
    }
    public static uint KnownWire(uint character,uint type,bool extension)=>type switch
    {
        1001=>MobileTumoWeaponCatalog.WireGuid(character),1005=>MobileLuohanWeaponCatalog.WireGuid(character),1010=>MobileFuhuWeaponCatalog.WireGuid(character),
        1009 or 1006 when extension=>WireGuid(character,type),_=>0
    };
    public static long KnownInstance(uint type,bool extension)=>type switch{1001=>1,1005=>2,1010=>3,1009 when extension=>8,1006 when extension=>9,_=>0};
    public static bool CompleteInitialSet(IEnumerable<uint> types,bool extension)
    {
        var actual=types.Order().ToArray();return actual.SequenceEqual(new uint[]{1001,1005,1010})||extension&&actual.SequenceEqual(new uint[]{1001,1005,1006,1009,1010});
    }
}
