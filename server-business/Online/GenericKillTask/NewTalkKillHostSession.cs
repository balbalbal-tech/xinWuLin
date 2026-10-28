using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Host lifecycle adapter only. All task execution remains the frozen family
// Session -> actual same-root Store backend. Called under the shared host gate.
internal sealed class NewTalkKillHostSession:IDisposable
{
 private readonly object gate;private readonly NewConfiguredManualLevelWorldSave save;private readonly AggregateLease lease;private readonly NewTalkKillStartup startup;private readonly NewConfiguredWorldCatalog catalog;
 private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<NewConfiguredPopulationSnapshot> roster;private readonly Func<MapJournal> journal;private readonly Func<bool> live;private readonly string character;private readonly long connection;
 private readonly Clock clock=new();private NewTalkKillStoreBackend? backend;private NewTalkFamilySession? talk;private NewKillTaskSession? kill;private bool ready,disposed;
 internal NewTalkKillHostSession(object hostGate,NewConfiguredManualLevelWorldSave actualSave,NewTalkKillStartup source,NewConfiguredWorldCatalog nativeCatalog,Func<NewConfiguredWorldPosition> current,Func<NewConfiguredPopulationSnapshot> actualRoster,Func<MapJournal> actualJournal,Func<bool> currentConnection)
 {gate=hostGate;save=actualSave;startup=source;catalog=nativeCatalog;position=current;roster=actualRoster;journal=actualJournal;live=currentConnection;lease=save.OwnerLease??throw Bad("owner_required");character=save.Aggregate.Read().CharacterId;connection=save.ConnectionGeneration;}
 private bool Current()=>!disposed&&live()&&!save.IsFaulted&&ReferenceEquals(lease,save.OwnerLease)&&save.ConnectionGeneration==connection;
 internal void BeginRoster(){lock(gate){ready=false;talk?.Invalidate();kill?.Invalidate();}}
 internal void CompleteRosterAcknowledgement()
 {
  lock(gate)
  {
   if(!Current()||talk is not null||kill is not null||backend is not null)throw Bad("unexpected_entry_or_repeat_ACK");var p=position();var rows=roster();if(p.ClientMapId!=1||rows.ClientMapId!=p.ClientMapId||rows.MapEpoch!=p.MapEpoch)throw Bad("complete_roster_scope");
   var created=new NewTalkKillStoreBackend(gate,save.Aggregate,lease,journal(),startup.KillBinding,startup.TalkBinding,()=>new(character,save.ConnectionGeneration,NewConfiguredQuest1201Save.Stored(position()),Current(),roster()),(map,x,z)=>catalog.Contains(map,x,z),clock);
   try{created.CompleteRosterAcknowledgement();talk=new NewTalkFamilySession(gate,startup.TalkBinding,created,clock);kill=new NewKillTaskSession(gate,startup.KillBinding,created,clock);backend=created;ready=true;}catch{created.Dispose();throw;}
  }
 }
 internal NewTalkFamilyReply HandleTalk(NewTalkFamilyRequest request)
 {lock(gate){RequireReady();if(request.Operation==NewTalkFamilyOperation.Inspect&&request.BindingIdentity==startup.TalkBinding.Identity&&CurrentScope(request.Scope.CharacterId,request.Scope.ConnectionGeneration,request.Scope.MapId,request.Scope.MapEpoch,request.Scope.WorldRevision))kill!.Invalidate();return talk!.Handle(request);}}
 internal NewKillTaskReply HandleKill(NewKillTaskRequest request)
 {lock(gate){RequireReady();if(request.Operation==NewKillTaskOperation.Inspect&&request.BindingIdentity==startup.KillBinding.Identity&&CurrentScope(request.Scope.CharacterId,request.Scope.ConnectionGeneration,request.Scope.MapId,request.Scope.MapEpoch,request.Scope.WorldRevision))talk!.Invalidate();return kill!.Handle(request);}}
 private bool CurrentScope(string owner,long generation,uint map,long epoch,long revision)
 {var p=position();return owner==character&&generation==connection&&map==p.ClientMapId&&epoch==p.MapEpoch&&revision==p.Revision;}
 private void RequireReady(){if(!Current()||!ready||talk is null||kill is null||backend is null)throw Bad("final_roster_ACK_required");}
 // Caller invokes only after the actual ordinary attack response has been written,
 // outside the Combat journal publication callback, under this same host gate.
 internal void ReconcileAfterAttackAcknowledged(){lock(gate){RequireReady();backend!.ReconcileCommittedDeaths();}}
 internal void Invalidate(){lock(gate){talk?.Invalidate();kill?.Invalidate();}}
 public void Dispose(){lock(gate){if(disposed)return;ready=false;talk?.Dispose();kill?.Dispose();backend?.Dispose();disposed=true;}}
 private sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 private static InvalidOperationException Bad(string code)=>new("talk_family_host_"+code);
}
