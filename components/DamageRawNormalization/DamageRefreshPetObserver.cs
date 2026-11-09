namespace Jianxia2.SourceComponents;

// Explicit reached objects; neither installs native subscriptions nor creates live NPCs.
public interface IRefreshEventVector
{
    int ReadCountLow32(int type);
    Action<int,int,int> ReadHandler(int type,int index);
}
public interface IRefreshPetPlayer { int Identity4b9eca(); }
public interface IRefreshPetNpc
{
    int Kind15c(); int OwnerIdentityEc(); void Refresh60a824();
}
public interface IRefreshPetCalls
{
    IRefreshPetPlayer? LookupPlayer4d4f3c(int index);
    IRefreshPetNpc? LookupNpc4bb42e(int index);
    // Exact existing-owner lookup. Null is a missing key, not a newly created row.
    IRefreshPetSlots? FindOwner(int uid);
}
public interface IRefreshPetSlots { int ReadIndex(int slot); }
public static class DamageRefreshPetObserver
{
    public static void DispatchB101da(IRefreshEventVector vector,int type,int argument,int third)
    {
        for(int index=0;vector.ReadCountLow32(type)>index;index=unchecked(index+1))
            vector.ReadHandler(type,index)(type,argument,third);
    }
    public static int NextB36710(IRefreshPetCalls calls,int uid,ref int cursor)
    {
        var slots=calls.FindOwner(uid);
        if(slots is null||cursor<0||cursor>3)return 0;
        while(cursor<=3)
        {
            if(slots.ReadIndex(cursor)>0)
            {
                int result=slots.ReadIndex(cursor);cursor++;return result;
            }
            cursor++;
        }
        return 0;
    }
    public static void Event1B2e9fe(IRefreshPetCalls calls,int playerIndex)
    {
        var player=calls.LookupPlayer4d4f3c(playerIndex);
        if(player is null)return;
        int cursor=0;
        while(true)
        {
            int index=NextB36710(calls,player.Identity4b9eca(),ref cursor);
            if(index<=0)return;
            var npc=calls.LookupNpc4bb42e(index);
            if(npc is not null&&npc.Kind15c()==7&&npc.OwnerIdentityEc()==player.Identity4b9eca())
                npc.Refresh60a824();
        }
    }
}
