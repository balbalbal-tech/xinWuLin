using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public MobileAggregatedQiView? AggregatedQi => CanUseBladeRootPresentation ? _tumoState?.AggregatedQi : null;
    private void ValidateAggregatedQiTransition(MobileTumoDemoState state)
    {
        if(!BladeRootMode)return;
        var after=state.AggregatedQi;
        if(!MobileAggregatedQiRootContract.IsMonotonic(_tumoState?.AggregatedQi,after))
            throw new InvalidDataException("aggregated_qi_public_regression");
        if(_tumoState is not{} before||before.AggregatedQi==after)return;
        if(_tumoRoot is not{} held||held.Instance==0||!state.Saved||state.PlayerRevision<=before.PlayerRevision||
            !MobileAggregatedQiRootContract.IsResourceDefinition(held.Definition.DefinitionId))
            throw new InvalidDataException("aggregated_qi_public_parent_missing");
        bool accepted=state.PendingCastSerial==held.Serial&&state.PendingCastInstance==held.Instance&&
            state.PendingDefinitionId==held.Definition.DefinitionId&&state.NextCastSequence==before.NextCastSequence+1&&state.RootImpact is null;
        bool gain=held.Definition.DefinitionId==MobileAggregatedQiRootContract.YangyanDefinitionId&&
            state.NextCastSequence==before.NextCastSequence&&state.RootImpact is{Ordinal:1} hit&&hit.CastSerial==held.Serial&&
            hit.CastInstance==held.Instance&&hit.DefinitionId==held.Definition.DefinitionId;
        var old=before.AggregatedQi!;
        if(!old.Activated)
        {
            int debit=MobileAggregatedQiRootContract.IsLieyang(held.Definition.DefinitionId)?1:0;
            if(!accepted||after!.Current!=MobileAggregatedQiRootContract.Initial-debit||after.Revision!=debit)
                throw new InvalidDataException("aggregated_qi_public_activation");
        }
        else if(after!.Revision!=old.Revision+1||
            !(accepted&&MobileAggregatedQiRootContract.IsLieyang(held.Definition.DefinitionId)&&old.Current>0&&after.Current==old.Current-1||
              gain&&after.Current==Math.Min(MobileAggregatedQiRootContract.Capacity,old.Current!.Value+1)))
            throw new InvalidDataException("aggregated_qi_public_unwitnessed_change");
    }
}
