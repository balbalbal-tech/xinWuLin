global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business
{
 public record NewRecordedQuestJournalContext(object Transport,long LocalGeneration,long ReceiveGeneration,NewRecordedQuestLogOwner Owner);
 public static class NewRecordedQuestJournalClientState {public static bool SameEntry(NewRecordedQuestJournalContext a,NewRecordedQuestJournalContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&NewRecordedQuestLogProtocol.SameEntry(a.Owner,b.Owner);}
 public record Target(uint MapId,uint SpawnId,uint EntityId,uint PrototypeId,string SourceSha256);
 public sealed class Journal {public long ViewGeneration=1;public bool IsOpen=true,Pending;public NewRecordedQuestLogReply? Reply;public bool Observe(NewRecordedQuestJournalContext? owner)=>true;public string Title(uint id)=>"";public NewRecordedQuestLogReply? Display(NewRecordedQuestJournalContext c)=>IsOpen?Reply:null;}
 public sealed class MapIntent {public Func<bool> Current;public MapIntent(Func<bool> c){Current=c;}}
 public sealed class MapFacade
 {
  public int Captured,Opened;public MapIntent? Last;
  public bool TryCaptureSourcePointIntent(object catalog,long epoch,uint map,uint spawn,uint entity,uint prototype,string hash,Func<bool> current,out MapIntent? intent){intent=null;if(!current())return false;Captured++;intent=new(current);Last=intent;return true;}
  public bool TryOpenSourcePoint(MapIntent intent){if(!intent.Current())return false;Opened++;return true;}
 }
 public partial class NewConfiguredWorldMain
 {
  public NewRecordedQuestJournalContext? RecordedQuestJournalContext;
  public readonly Journal recordedQuestLog=new();public readonly MapFacade worldMap=new();public object? worldMapRuntimeCatalog=new(),defaultGuide1206Binding=new();
  public Target? Target;public Action? Closing;
  bool CanNavigateRecordedTask(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>RecordedQuestJournalContext is{} owner&&ReferenceEquals(recordedQuestLog.Display(owner),reply)&&reply.Rows.Contains(row)&&!recordedQuestLog.Pending;
  Target? ResolveRecordedTaskNavigationTarget(NewRecordedQuestLogRow row,out string hash){hash=row.DefinitionSourceSha256;return Target;}
  void CloseRecordedQuestJournal(){recordedQuestLog.IsOpen=false;recordedQuestLog.ViewGeneration++;Closing?.Invoke();}
  public void Preview(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)=>PreviewRecordedTaskMap(reply,row);
 }
}
