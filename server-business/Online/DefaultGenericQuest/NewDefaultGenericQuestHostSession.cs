using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One connection coordinator. Sessions are only current-map presentation and
// capability scopes: replacing them never attaches a second Core or reward store.
internal sealed class NewDefaultGenericQuestHostSession:IDisposable
{
 private readonly object gate;private readonly NewConfiguredManualLevelWorldSave save;private readonly AggregateLease lease;private readonly NewTalkFamilyBinding binding;private readonly NewKillTaskBinding killBinding;
 private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<NewConfiguredPopulationSnapshot> roster;private readonly Func<MapJournal> journal;private readonly Func<bool> connectionCurrent;
 private readonly string character;private readonly long connection;private readonly Clock clock=new();private readonly NewDefaultGenericQuestCoordinator coordinator;
 private NewTalkFamilySession? session;private NewKillTaskSession? kill;private bool ready,disposed;
 internal NewDefaultGenericQuestHostSession(object hostGate,NewConfiguredManualLevelWorldSave actualSave,NewTalkFamilyBinding source,NewKillTaskBinding killSource,NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> current,Func<NewConfiguredPopulationSnapshot> actualRoster,Func<MapJournal> actualJournal,Func<bool> currentConnection)
 {
  gate=hostGate;save=actualSave;binding=source;killBinding=killSource;position=current;roster=actualRoster;journal=actualJournal;connectionCurrent=currentConnection;
  lease=save.OwnerLease??throw Bad("owner_required");character=save.Aggregate.Read().CharacterId;connection=save.ConnectionGeneration;
  coordinator=new(gate,save.Aggregate,lease,binding,killBinding,()=>new(character,save.ConnectionGeneration,NewConfiguredQuest1201Save.Stored(position()),Current(),roster()),(map,x,z)=>catalog.Contains(map,x,z),clock);
 }
 // Life is checked from the actual held root inside coordinator; this predicate
 // only proves the connection/lease and must not read Store during its callback.
 private bool Current()=>!disposed&&connectionCurrent()&&!save.IsFaulted&&ReferenceEquals(lease,save.OwnerLease)&&save.ConnectionGeneration==connection;
 internal void BeginRoster(){lock(gate){ready=false;session?.Dispose();session=null;kill?.Dispose();kill=null;coordinator.BeginRoster();}}
 internal void CompleteRosterAcknowledgement()
 {
  lock(gate)
  {
   if(!Current()||ready||session is not null)throw Bad("unexpected_roster_ACK");var p=position();var rows=roster();
   if(rows.ClientMapId!=p.ClientMapId||rows.MapEpoch!=p.MapEpoch)throw Bad("complete_roster_scope");
   var view=coordinator.CompleteRosterAcknowledgement(journal());
   // Dead reconnect is valid gameplay. No capabilities until an alive entry ACK.
   if(view is null)return;
   session=new NewTalkFamilySession(gate,binding,view,clock);kill=new NewKillTaskSession(gate,killBinding,(INewKillTaskBackend)view,clock);ready=true;
  }
 }
 internal NewTalkFamilyReply Handle(NewTalkFamilyRequest request)
 {lock(gate){if(!Current()||!ready||session is null)throw Bad("alive_complete_roster_ACK_required");var reply=session.Handle(request);if(request.Operation==NewTalkFamilyOperation.Inspect&&reply.Status is "Capability" or "Snapshot")kill?.RetirePresentationOnly();return reply;}}
 internal NewKillTaskReply HandleKill(NewKillTaskRequest request)
 {lock(gate){if(!Current()||!ready||kill is null)throw Bad("alive_complete_roster_ACK_required");var reply=kill.Handle(request);if(request.Operation==NewKillTaskOperation.Inspect&&reply.Status is "Capability" or "Snapshot")session?.RetirePresentationOnly();return reply;}}
 internal void Invalidate(){lock(gate){session?.Invalidate();kill?.Invalidate();}}
 internal void ReconcileCommittedDeaths(){lock(gate){if(Current()&&ready){session?.Invalidate();kill?.Invalidate();coordinator.ReconcileCommittedDeaths();}}}
 public void Dispose(){lock(gate){if(disposed)return;ready=false;session?.Dispose();kill?.Dispose();coordinator.Dispose();disposed=true;}}
 private sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 private static InvalidOperationException Bad(string code)=>new("default_generic_host_"+code);
}
