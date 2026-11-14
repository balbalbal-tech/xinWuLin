using Godot;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 readonly NewConfirmedTaskRecords confirmedTaskRecords=new();
 NewConfirmedTaskRecordsView? confirmedTaskRecordsView;
 object? confirmedRecordOwner,confirmedRecordTransport;
 int confirmedRecordGeneration,confirmedRecordReceive;
 long confirmedRecordEpoch;
 void CreateConfirmedTaskRecords(CanvasLayer canvas)
 {
  var view=new NewConfirmedTaskRecordsView();confirmedTaskRecordsView=view;
  view.Configure(confirmedTaskRecords,()=>ObserveConfirmedRecordOwner() is not null&&
   !worldMap.IsOpen&&!npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!GenericTalkOpen&&!manualLevel.IsOpen&&!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!InventoryOpen,CanPreviewConfirmedTaskRecordMap,PreviewConfirmedTaskRecordMap);
  canvas.AddChild(view);
  void Record(NewConfirmedTaskRecord value)
  {if(ObserveConfirmedRecordOwner() is{} owner)confirmedTaskRecords.Admit(owner,value);}
  questClient.RecordConfirmed+=Record;quest1202.RecordConfirmed+=Record;guide1203.RecordConfirmed+=Record;
  view.TreeExiting+=()=>
  {
   questClient.RecordConfirmed-=Record;quest1202.RecordConfirmed-=Record;guide1203.RecordConfirmed-=Record;
   confirmedTaskRecords.Observe(null);confirmedRecordOwner=confirmedRecordTransport=null;confirmedTaskRecordsView=null;
  };
 }
 object? ObserveConfirmedRecordOwner()
 {
  if(exiting||gracefulExitStarted||!IsInsideTree()||!connection.Connected||!ready||travelSent||options?.QuestPolicy is null||position is not{ClientMapId:1} p)
  {confirmedTaskRecords.Observe(null);confirmedRecordOwner=confirmedRecordTransport=null;confirmedTaskRecordsView?.Retire(null);return null;}
  var lease=connection.CaptureReceiveLease();
  if(!lease.CanDrain)
  {confirmedTaskRecords.Observe(null);confirmedRecordOwner=confirmedRecordTransport=null;confirmedTaskRecordsView?.Retire(null);return null;}
  if(confirmedRecordOwner is null||!ReferenceEquals(confirmedRecordTransport,connection)||confirmedRecordGeneration!=generation||confirmedRecordReceive!=lease.Generation||confirmedRecordEpoch!=p.MapEpoch)
  {
   confirmedRecordOwner=new();confirmedRecordTransport=connection;confirmedRecordGeneration=generation;confirmedRecordReceive=lease.Generation;confirmedRecordEpoch=p.MapEpoch;
   confirmedTaskRecords.Observe(confirmedRecordOwner);confirmedTaskRecordsView?.Retire(confirmedRecordOwner);
  }
  confirmedTaskRecords.ObserveSource(1201,questClient.ConfirmedRecordOwner);
  confirmedTaskRecords.ObserveSource(1202,quest1202.ConfirmedRecordOwner);
  confirmedTaskRecords.ObserveSource(1203,guide1203.ConfirmedRecordOwner);
  return confirmedRecordOwner;
 }
}
