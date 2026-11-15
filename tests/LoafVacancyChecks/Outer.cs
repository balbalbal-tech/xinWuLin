// Explicit structural/admission doubles, not root, HP, source ownership, Store or Host validation.
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost {
 internal static class BusinessStore {internal static readonly System.Text.Json.JsonSerializerOptions Json=new();}
 internal sealed class OnlineState {public Gameplay Gameplay=new();}
 internal sealed class Gameplay {public Dictionary<uint,Actor> Actors=[];}
 internal sealed class Actor {public long Revision;}
}
namespace Jianxia2.BusinessHost.Adventure {
 internal sealed class StoredAdventureItem {public long InstanceId;public int Generation=1;public int EquipmentSlot;}
 internal sealed class Inventory {public List<long> BagSlots=Enumerable.Repeat(0L,64).ToList();public List<long>? StorageSlots=Enumerable.Repeat(0L,24).ToList();public Dictionary<long,StoredAdventureItem> Items=[];public Dictionary<int,long> Equipment=[];}
 internal sealed class Completion {public int Task;public long Revision;public List<StoredAdventureItem> Consumed=[];}
 internal sealed class Novice {public Dictionary<int,Completion> Completions=[];}
 internal sealed class HeadgearUse {public long ExpectedPlayerRevision;public StoredAdventureItem Consumed=new();public int BagCell;}
 internal sealed record EquipCommand(long InstanceId,bool Equip);
 internal sealed record EquipReceipt(long PlayerRevisionAfter,EquipCommand Command,int BagCell);
 internal sealed class Focus {public List<EquipReceipt> Receipts=[];}
 internal sealed class StoredAdventurePlayer {public uint CharacterId=1;public int CharacterGeneration=1;public long Revision;public Inventory Inventory=new();public OrdinaryStorage.StoredOrdinaryStorage? OrdinaryStorage=new();public Novice? NoviceHunting=new();public HeadgearUse? HeadgearUse;public Focus? HeadgearFocus;public OrdinaryBandageUse.StoredBandageUses? BandageUses;public OrdinaryStorage.Discards? BandageDiscards;public OrdinaryLoafDiscard.StoredLoafDiscards? LoafDiscards;}
}
namespace Jianxia2.BusinessHost.Headgear {internal static class HeadgearPolicy {internal static Adventure.StoredAdventureItem? Consumed(Adventure.StoredAdventurePlayer p,long id)=>p.HeadgearUse?.Consumed.InstanceId==id?p.HeadgearUse.Consumed:null;}}
namespace Jianxia2.BusinessHost.OrdinaryCrafting {internal static class OrdinaryCraftingPolicy {internal static bool RequestValid(string id)=>throw new NotSupportedException("full policy validation is outside this check");}}
namespace Jianxia2.BusinessHost.OrdinaryBandageUse {
 internal sealed record BandageUseReceipt(string RequestId,OrdinaryBandageUseCommand Command,Adventure.StoredAdventureItem Consumed);
 internal sealed class StoredBandageUses {public List<BandageUseReceipt> Receipts=[];}
 internal static class OrdinaryBandageUsePolicy {internal static Adventure.StoredAdventureItem? Consumed(Adventure.StoredAdventurePlayer p,long id)=>p.BandageUses?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==id)?.Consumed;}
}
namespace Jianxia2.BusinessHost.OrdinaryStorage {
 internal sealed record StorageReceipt(string RequestId,int Generation,long ExpectedActorRevision,long ExpectedPlayerRevision,long InstanceId,int ItemGeneration,bool Deposit,int BagSlot,int StorageSlot);
 internal sealed record Move(string RequestId,OrdinaryBagMoveCommand Command);
 internal sealed class Ledger {public List<Move> Receipts=[];}
 internal sealed class StoredOrdinaryStorage {public List<StorageReceipt> Receipts=[];public Ledger? BagMoves=new();public StoredEmptyMoveLedger? EmptyMoves;}
 internal sealed record Discard(string RequestId,OrdinaryBandageDiscardCommand Command,Adventure.StoredAdventureItem Consumed);
 internal sealed class Discards {public List<Discard> Receipts=[];}
 internal static class OrdinaryBandageDiscardPolicy {internal static Adventure.StoredAdventureItem? Consumed(Adventure.StoredAdventurePlayer p,long id)=>p.BandageDiscards?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==id)?.Consumed;}
 internal static class OrdinaryBagMovePolicy {internal static bool OrdinaryOwner(OnlineState s,Adventure.StoredAdventurePlayer p)=>throw new NotSupportedException("root validation excluded");}
 internal static class OrdinaryStoragePolicy {
  internal static bool Admitted(Adventure.StoredAdventurePlayer p,Adventure.StoredAdventureItem i)=>i.InstanceId>0;
  internal static void ValidateItemTimeline(Adventure.StoredAdventurePlayer p,StorageReceipt r)=>throw new NotSupportedException("timeline admission excluded");
 }
}

namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard {
 internal sealed record LoafDiscardReceipt(string RequestId,OrdinaryLoafDiscardCommand Command,Adventure.StoredAdventureItem Consumed);
 internal sealed class StoredLoafDiscards {public List<LoafDiscardReceipt> Receipts=[];}
 internal static class OrdinaryLoafDiscardPolicy {internal static Adventure.StoredAdventureItem? Consumed(Adventure.StoredAdventurePlayer p,long id)=>p.LoafDiscards?.Receipts.SingleOrDefault(x=>x.Command.InstanceId==id)?.Consumed;}
}
