using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
internal partial class FakeInventoryView
{
 private static bool SameIconOwner(NewInventoryClientOwner a,NewInventoryClientOwner b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.Source.CharacterId==b.Source.CharacterId&&a.Source.ConnectionGeneration==b.Source.ConnectionGeneration&&a.Source.MapId==b.Source.MapId&&a.Source.MapEpoch==b.Source.MapEpoch;
 public void Close(){ClearDetailRows();state.Retire();Hide();ReleaseIcons();close();}
 internal Action BagCallback()=>()=>{var bag=state.Display(current());if(IsVisibleInTree()&&!TrainingOutcomeBlocked&&trainingEnabled()&&NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,bag))trainingOpen?.Invoke();};
 internal Action DetailCallback(string key)
 {
  long own=detailGeneration;var snapshot=detailSnapshot!;return ()=>
  {
    var actual=current();var shown=state.Display(actual);
    if(!IsVisibleInTree()||TrainingOutcomeBlocked||!state.IsOpen||own!=detailGeneration||detail is null||!detail.IsVisibleInTree()||actual is null||detailOwner is null||!SameIconOwner(detailOwner,actual)||page!=detailPage||!ReferenceEquals(shown,detailSnapshot)||!ReferenceEquals(shown,snapshot)||!trainingEnabled()||!NewTrainingEquipmentInventoryEntry.CanOpen(state.Status,shown,key))return;
    if(NewTrainingInventoryRootReadout.Join(state.Status,shown,trainingSnapshot(),key,TrainingOutcomeBlocked,false,false) is null&&trainingReadRefresh is not null)
    {
     if(trainingReadBlock().Length!=0)return;
     // Retire this exact detail generation before the callback; old signals cannot replay it.
     CloseDetail();trainingReadRefresh();return;
    }
    trainingOpen?.Invoke();
  };
 }
}
