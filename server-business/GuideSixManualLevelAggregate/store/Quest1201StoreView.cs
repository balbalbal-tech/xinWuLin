using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.GuideSixManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 /// <summary>Reuses the existing1201 authority with the SAME aggregate, never creates a second save.</summary>
 public IQuestStateStore Quest1201View(AggregateLease owner)
 {lock(gate){RequireLease(owner);return new QuestView(this,owner);}}
 private sealed class QuestView(FreshCombatQuestStore owner,AggregateLease lease):IQuestStateStore
 {
  public QuestStoreSnapshot Read(){lock(owner.gate){owner.RequireLease(lease);return Project(owner.current);}}
  public QuestStoreSnapshot CommitQuest(QuestStoreSnapshot expected,ApplyResult proposal)
  {
   lock(owner.gate)
   {
    owner.RequireLease(lease);var current=owner.current;
    if(expected is null||expected.CharacterId!=current.CharacterId||expected.StoreRevision!=current.StoreRevision||expected.AggregateSha256!=current.AggregateSha256)throw Conflict("quest_adapter_cas");
    return Project(owner.CommitQuest(current,proposal));
   }
  }
  private static QuestStoreSnapshot Project(CombatQuestSnapshot x)=>new(x.StoreRevision,x.AggregateSha256,x.CharacterId,x.Name,x.Position,x.Inventory,x.Quest,x.InventorySha256);
 }
}
