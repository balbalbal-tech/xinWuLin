using System.Collections.Immutable;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

// Read-only bridge for ONE real equipped training instance. Staging cells are NEW
// candidate coordinates, never claims about the ordinary world's opaque inventory.
public sealed class TrainingEquipmentCandidateAnchor
{
    private readonly TrainingEquipmentStoreFence fence;
    public EquipmentPlanState Initial {get;}
    public string StoreAggregateSha256=>fence.AggregateSha256;
    private TrainingEquipmentCandidateAnchor(TrainingEquipmentStoreFence fence,int stagingCapacity)
    {
        this.fence=fence;var item=fence.Binding.ToCandidateInstance();
        Initial=new(fence.Binding.Instance.CharacterId,fence.StoreRevision,stagingCapacity,
            ImmutableDictionary<string,EquipmentPlanInstance>.Empty.Add(item.Id,item),
            ImmutableDictionary<string,EquipmentPlanLocation>.Empty.Add(item.Id,new EquipmentPlanWorn(item.NativePosition)));
        EquipmentLocationPlanner.Validate(Initial);
    }
    public static TrainingEquipmentCandidateAnchor CaptureEquipped(FreshCombatQuestStore store,
        ReadOnlySpan<byte> table,OriginalEquipmentPositions positions,int stagingCapacity)
    {
        if(stagingCapacity is <1 or >64)throw new InvalidDataException("training_anchor_staging_capacity");
        var fence=TrainingEquipmentStoreFence.Capture(store,table,positions);
        if(!fence.Equipped)throw new InvalidDataException("training_anchor_equipped_source_required");
        return new(fence,stagingCapacity);
    }
    public EquipmentPlanReceipt PreviewUnequip(FreshCombatQuestStore store,string operationId,int stagingCell)
    {
        fence.RequireCurrent(store);var instance=fence.Binding.Instance;
        var command=new EquipmentPlanCommand(EquipmentPlanAction.Unequip,Initial.Owner,Initial.Revision,
            instance.InstanceId,instance.Generation,stagingCell,null);
        return EquipmentPlanReceipts.Create(Initial,operationId,command);
    }
    public EquipmentPlanState ValidatePreview(FreshCombatQuestStore store,EquipmentPlanReceipt receipt)
    {
        fence.RequireCurrent(store);
        if(receipt is null||receipt.Command is null||receipt.Command.Action!=EquipmentPlanAction.Unequip)
            throw new InvalidDataException("training_anchor_preview_action");
        return EquipmentPlanReceipts.Replay(Initial,[receipt]);
    }
    // Intentionally no Commit. A staging location must not be persisted through
    // the existing single-weapon Store API or treated as multi-part authorization.
}
