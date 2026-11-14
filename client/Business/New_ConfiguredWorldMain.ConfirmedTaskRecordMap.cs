using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 long confirmedRecordMapRevision;
 // Only a location for a previously confirmed Ready record, never present eligibility.
 static (uint Entity,uint Spawn,uint Prototype,string Hash)? ConfirmedRecordVerifier(NewConfirmedTaskRecord value)=>
  value.Phase!="Ready"?null:value.QuestId switch
  {
   1201=>(100013420u,13420u,1002u,NewQuest1201ViewSource.VerifierRecordSha256),
   1202=>(100013420u,13420u,1002u,NewQuest1202ViewSource.NpcRecordSha256),
   1203=>(100013548u,13548u,1067u,NewQuest1203ViewSource.VerifierSha256),
   _=>null
  };
 bool CanPreviewConfirmedTaskRecordMap(NewConfirmedTaskRecord value)=>
  ObserveConfirmedRecordOwner() is not null&&ReferenceEquals(confirmedTaskRecords.Current,value)&&
  ConfirmedRecordVerifier(value) is not null&&worldMapRuntimeCatalog is not null;
 void PreviewConfirmedTaskRecordMap(NewConfirmedTaskRecord value,Func<bool> selected)
 {
  if(!selected()||!CanPreviewConfirmedTaskRecordMap(value)||ObserveConfirmedRecordOwner() is not{} owner||
   ConfirmedRecordVerifier(value) is not{} target||worldMapRuntimeCatalog is not{} catalog||position is not{} at||
   confirmedTaskRecordsView is not{} view)return;
  long revision=++confirmedRecordMapRevision;
  bool Current()=>revision==confirmedRecordMapRevision&&ReferenceEquals(view,confirmedTaskRecordsView)&&
   ReferenceEquals(catalog,worldMapRuntimeCatalog)&&ReferenceEquals(owner,ObserveConfirmedRecordOwner())&&
   ReferenceEquals(confirmedTaskRecords.Current,value)&&selected();
  if(!worldMap.TryCaptureSourcePointIntent(catalog,at.MapEpoch,1,target.Spawn,target.Entity,target.Prototype,target.Hash,Current,out var intent)||intent is null)return;
  // SourcePoint verifies the exact catalog row and calibrated point again.
  // The existing map opens readonly; no NPC Inspect, navigation or task mutation.
  if(Current())worldMap.TryOpenSourcePoint(intent);
 }
}
