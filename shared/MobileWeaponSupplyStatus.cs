namespace Jianxia2.Shared;

// Optional rows on the existing supplier state, only after explicit catalog
// version admission. The old absent/default claim still means iron spear1006.
public sealed record MobileWeaponSupplyStatus
{
    public int Ordinal{get;init;}
    public uint Type{get;init;}
    public bool Claimed{get;init;}
    public bool CanClaim{get;init;}
    public uint WireGuid{get;init;}
    public int BagSlot{get;init;}=-2;
}
