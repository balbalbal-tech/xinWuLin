namespace Jianxia2.SourceComponents;
public interface INpcRegionCadenceObject
{
    int ReadDword(int offset);
    void WriteDword(int offset,int value);
}
public interface INpcRegionCadenceCalls
{
    int PlayerFlag4b9eee(INpcRegionCadenceObject npc);
    int ReadGlobalFrame1c();
    void Update5aa094(INpcRegionCadenceObject npc);
}
public static class NpcRegionCadence
{
    // True means the next original expiry branch must run, NOT that deletion has occurred.
    // Reached after the loop saved-next and resolved its NPC from the actual node index.
    public static bool ReachedPrimaryExpiry6ce725(INpcRegionCadenceObject npc,INpcRegionCadenceCalls calls)
    {
        if(calls.PlayerFlag4b9eee(npc)!=0)return false;
        return npc.ReadDword(0x1840)!=-1&&npc.ReadDword(0x1840)<calls.ReadGlobalFrame1c();
    }
    public static bool ReachedSecondaryExpiry6cea5d(INpcRegionCadenceObject npc,INpcRegionCadenceCalls calls)
        =>npc.ReadDword(0x1840)!=-1&&npc.ReadDword(0x1840)<calls.ReadGlobalFrame1c();
    // Reached 6cead5 AFTER expiry rejected and optional64abac notification completed.
    // Caller owns the original loop locals. No snapshot walk or synthetic frame is implied.
    public static void ReachedSecondaryUpdate6cead5(INpcRegionCadenceObject npc,
        INpcRegionCadenceCalls calls,ref int updates,ref int ordinal)
    {
        if(updates<=99&&npc.ReadDword(0x1340)<=0)
        {
            calls.Update5aa094(npc);
            npc.WriteDword(0x1340,18);
            updates=unchecked(updates+1);
        }
        npc.WriteDword(0x1340,unchecked(npc.ReadDword(0x1340)-1));
        ordinal=unchecked(ordinal+1);
    }
}
