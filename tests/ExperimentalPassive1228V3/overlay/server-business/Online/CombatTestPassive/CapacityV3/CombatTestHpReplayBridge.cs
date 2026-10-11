using Jianxia2.BusinessHost.CombatTestPassive;

namespace Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Callback seam inside the ORIGINAL combat replay. It supplies only the HP at
// independently verified passive boundaries; RNG, damage and original receipts
// remain owned by CombatTestCombatService.ReplayOriginalReceipt.
internal interface ICombatTestHpReplayCursor
{
    int BeforeReceipt(long ordinal,int hp,int maxHp,int map);
    void AfterReceipt(long ordinal,int hp,int maxHp,int map);
    int FinishHp(int hp,int maxHp,int map);
    void OriginalLedgerCompleted();
}
internal sealed class CombatTestV2HpReplayAdapter(Passive1228HostHpCursor cursor):ICombatTestHpReplayCursor
{
    internal Passive1228HostHpCursor Original=>cursor;
    public int BeforeReceipt(long ordinal,int hp,int maxHp,int map)=>cursor.BeforeReceipt(ordinal,hp,maxHp,map);
    public void AfterReceipt(long ordinal,int hp,int maxHp,int map)=>cursor.AfterReceipt(ordinal,hp,maxHp,map);
    public int FinishHp(int hp,int maxHp,int map)=>cursor.FinishHp(hp,maxHp,map);
    public void OriginalLedgerCompleted()=>cursor.OriginalLedgerCompleted();
}
