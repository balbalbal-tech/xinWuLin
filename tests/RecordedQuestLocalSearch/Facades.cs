global using System;
global using System.Linq;
global using System.Collections.Generic;
using Godot;
namespace Jianxia2.Shared.ConfiguredWorld
{
 public sealed record NewRecordedQuestLogRow(uint QuestId,string Category,string Primitive,int Progress,int TargetCount,string Reason);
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
  Func<NewRecordedQuestLogReply,NewRecordedQuestLogRow,string> unavailableReason=(_,_)=>"",destinationDescription=(_,_)=>"";
  Func<uint,string> title=_=>"";public bool IsOpen=>source is not null;
 }
}
