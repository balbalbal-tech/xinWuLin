using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private string RecoveryQiRuntimeMode=>EnableBladeRootEndurance?MobileBladeRootEnduranceContract.RuntimeMode:EnableBladeRootField?MobileBladeRootFieldContract.RuntimeMode:EnableBladeRootCombat?MobileBladeRootCombatContract.RuntimeMode:"";
    public MobileAggregatedQiView? AggregatedQi => CanUseBladeRootPresentation ? _tumoState?.AggregatedQi : null;
    private void ValidateAggregatedQiTransition(MobileTumoDemoState state)
    {
        if(!BladeRootMode)return;
        var after=state.AggregatedQi;
        if(!MobileAggregatedQiRecoveryContract.IsMonotonic(_tumoState?.AggregatedQi,after))
            throw new InvalidDataException("aggregated_qi_public_regression");
        if(_tumoState is not{} before||before.AggregatedQi==after)return;
        if(_tumoRoot is not{} held||held.Instance==0||!state.Saved||state.PlayerRevision<=before.PlayerRevision||
            !MobileAggregatedQiRecoveryContract.IsResourceDefinition(held.Definition.DefinitionId))
            throw new InvalidDataException("aggregated_qi_public_parent_missing");
        bool accepted=state.PendingCastSerial==held.Serial&&state.PendingCastInstance==held.Instance&&
            state.PendingDefinitionId==held.Definition.DefinitionId&&state.NextCastSequence==before.NextCastSequence+1&&state.RootImpact is null;
        bool gain=held.Definition.DefinitionId is MobileAggregatedQiRecoveryContract.YangyanDefinitionId or MobileAggregatedQiRecoveryContract.MeihuaDefinitionId&&
            state.NextCastSequence==before.NextCastSequence&&state.RootImpact is{Ordinal:1} hit&&hit.CastSerial==held.Serial&&
            hit.CastInstance==held.Instance&&hit.DefinitionId==held.Definition.DefinitionId;
        var old=before.AggregatedQi!;
        if(!old.Activated)
        {
            int debit=held.Definition.AggregatedQiCost?.Amount??0;
            if(!accepted||after!.Current!=MobileAggregatedQiRecoveryContract.Initial-debit||after.Revision!=(debit>0?1:0))
                throw new InvalidDataException("aggregated_qi_public_activation");
        }
        else if(after!.Revision!=old.Revision+1||
            !(accepted&&held.Definition.AggregatedQiCost is{} cost&&old.Current>=cost.Amount&&after.Current==old.Current-cost.Amount||
              gain&&after.Current==Math.Min(MobileAggregatedQiRecoveryContract.Capacity,old.Current!.Value+1)))
            throw new InvalidDataException("aggregated_qi_public_unwitnessed_change");
    }
}
