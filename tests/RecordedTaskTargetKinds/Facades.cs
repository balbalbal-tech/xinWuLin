global using System;
global using System.Linq;
global using System.IO;
global using System.Collections.Generic;
namespace Jianxia2.Shared.ConfiguredWorld
{
 // DTO/binding facades only; no deployment loader, network or store is executed.
 public sealed record NewRecordedQuestLogRow(uint QuestId,string Category,string Primitive,int Progress,int TargetCount,string DefinitionSourceSha256,bool RewardReceiptVerified=false,bool ExecutionEnabled=false);
 public sealed record Scope(string DeploymentSha256);
 public sealed record NewRecordedQuestLogReply(Scope? Scope,NewRecordedQuestLogRow[] Rows);
 public sealed record NewGuide1206Target(uint LandmarkId,uint MapId,uint MapType,string SourceIdentity,double X,double Y,double Z);
 public sealed record NewGuide1206DisplayDefinition(uint QuestId,string SourceSha256,NewGuide1206Target Target);
 public sealed record KillDefinition(uint QuestId,string SourceSha256,uint TargetPrototypeId);
 public sealed class FourTask {public KillDefinition[] KillDefinitions=[];}
 public sealed class NewGuide1206BindingInput {public string DeploymentIdentity="deployment";public NewGuide1206DisplayDefinition[] GuideDefinitions=[];public FourTask FourTaskPresentation=new();}
}
namespace Jianxia2.Client.Business
{
 using Jianxia2.Shared.ConfiguredWorld;
 public partial class NewConfiguredWorldMain
 {
  public object? RecordedQuestJournalContext=new();
  public sealed class Log {public bool Pending;public NewRecordedQuestLogReply? Snapshot;public NewRecordedQuestLogReply? Display(object owner)=>Snapshot;}
  public Log recordedQuestLog=new();public NewGuide1206BindingInput? defaultGuide1206Binding=new();
  public sealed record Npc(string Name,uint MapId,double X,double Z);public Npc? NpcTarget;
  Npc? ResolveRecordedTaskNavigationTarget(NewRecordedQuestLogRow row,out string hash){hash="known";return NpcTarget;}
  public string Describe(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>RecordedTaskNavigationDestinationDescription(reply,row);
 }
}
