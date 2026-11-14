global using System;
global using System.Linq;
global using System.Collections.Generic;
using Godot;
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewRecordedQuestLogRow(uint QuestId,string Category,string Primitive,int Progress,int TargetCount,string Reason,string DefinitionSourceSha256="source",bool RewardReceiptVerified=false);
 public sealed record Scope(string DeploymentSha256,long StoreRevision);
 public sealed record NewRecordedQuestLogReply(Scope? Scope,NewRecordedQuestLogRow[] Rows);
}
namespace Jianxia2.Client.UI
{
 using Jianxia2.Shared.ConfiguredWorld;
 public sealed class SourceFacade {public void SetText(string key,string text){} public Control? Object(string key)=>null;public void ReflowSourceTable(Control control){}}
 public sealed class ScrollFacade {public void RefreshBounds(){}public void SetOffset(float value){}}
 public enum NewRecordedQuestJournalFilterMode {All}
 public static class NewRecordedQuestJournalFilter {public static string EmptyDetail(NewRecordedQuestJournalFilterMode mode)=>"";}
 public static class NewRecordedQuestJournalPresentation {public static string RecordedPhase(string? category)=>category??"";public static string RecordOverview(IEnumerable<string>? categories,int count)=>"";}
 public partial class NewRecordedQuestJournalView
 {
  LineEdit? search;string searchText="";long generation;bool filterChanged,lastCanRead;string lastStatus="";Button? filterButton,refresh,closeButton;readonly List<Button> rowButtons=[];Func<bool> current=()=>true;void Present(string s,NewRecordedQuestLogReply? p,bool read){}
  SourceFacade? source;NewRecordedQuestLogReply? shown;uint? selected,detailQuest;long? shownSince;
  readonly List<(uint QuestId,Control Marker)> selectionMarkers=[];readonly List<Control> rows=[];
  Button? destination;ScrollFacade? detailScroll;NewRecordedQuestJournalFilterMode filterMode;string navigationHelp="";
  Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,bool> canNavigate=(_,_)=>false;
  Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string> rewardDescription=(_,_)=>"",unavailableReason=(_,_)=>"",destinationDescription=(_,_)=>"";
  Func<uint,string> title=_=>"";public bool IsOpen=>source is not null;
 }
}

namespace Jianxia2.Shared.ConfiguredWorld {
 public sealed record RewardDefinition(uint QuestId,string SourceSha256,long SourceExperience);
 public sealed record GuideRewardDefinition(uint QuestId,string SourceSha256,long Experience);
 public sealed class TalkInput {public RewardDefinition[] Definitions=[];}
 public sealed class FourTask {public TalkInput TalkInput=new();public RewardDefinition[] KillDefinitions=[];}
 public sealed class Binding {public string DeploymentIdentity="deployment";public FourTask FourTaskPresentation=new();public GuideRewardDefinition[] GuideDefinitions=[];}
}
namespace Jianxia2.Client.Business {
 using Jianxia2.Shared.ConfiguredWorld;
 public partial class NewConfiguredWorldMain {
  public object? RecordedQuestJournalContext=new();
  public sealed class Log {public bool Pending;public NewRecordedQuestLogReply? Snapshot;public NewRecordedQuestLogReply? Display(object owner)=>Snapshot;}
  public Log recordedQuestLog=new();public Binding? defaultGuide1206Binding=new();
  public string Describe(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>RecordedTaskRewardDescription(reply,row);
 }
}
