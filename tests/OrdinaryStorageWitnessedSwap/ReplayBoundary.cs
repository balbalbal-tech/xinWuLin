// Explicit structural/source-admission doubles. Only the actual Replay and Shared
// command rules are executed; this is not source ownership, Store, or Host QA.
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Adventure {
internal sealed class StoredAdventureItem {public long InstanceId;public int EquipmentSlot;}
internal sealed class Inventory {public List<long> BagSlots=Enumerable.Repeat(0L,64).ToList();public List<long>? StorageSlots=Enumerable.Repeat(0L,24).ToList();public Dictionary<long,StoredAdventureItem> Items=[];public Dictionary<int,long> Equipment=[];}
internal sealed class Completion {public int Task;public long Revision;public List<StoredAdventureItem> Consumed=[];}
internal sealed class Novice {public Dictionary<int,Completion> Completions=[];}
internal sealed class HeadgearUse {public long ExpectedPlayerRevision;public StoredAdventureItem Consumed=new();public int BagCell;}
internal sealed record EquipCommand(long InstanceId,bool Equip);
internal sealed record EquipReceipt(long PlayerRevisionAfter,EquipCommand Command,int BagCell);
internal sealed class Focus {public List<EquipReceipt> Receipts=[];}
internal sealed class StoredAdventurePlayer {public long Revision;public Inventory Inventory=new();public OrdinaryStorage.StoredStorage? OrdinaryStorage=new();public Novice? NoviceHunting=new();public HeadgearUse? HeadgearUse;public Focus? HeadgearFocus;}
}
namespace Jianxia2.BusinessHost.Headgear {
internal static class HeadgearPolicy {internal static Adventure.StoredAdventureItem? Consumed(Adventure.StoredAdventurePlayer p,long id)=>p.HeadgearUse?.Consumed.InstanceId==id?p.HeadgearUse.Consumed:null;}
}
namespace Jianxia2.BusinessHost.OrdinaryStorage {
internal sealed record Transfer(long ExpectedPlayerRevision,bool Deposit,long InstanceId,int BagSlot,int StorageSlot);
internal sealed record Move(OrdinaryBagMoveCommand Command);
internal sealed class Ledger {public List<Move> Receipts=[];}
internal sealed class StoredStorage {public List<Transfer> Receipts=[];public Ledger? BagMoves=new();}
internal static class OrdinaryStoragePolicy {internal static bool Admitted(Adventure.StoredAdventurePlayer p,Adventure.StoredAdventureItem item)=>item.InstanceId>0;}
}
