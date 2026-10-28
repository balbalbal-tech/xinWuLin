using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Host lifecycle adapter only. All task execution remains the frozen family
// Session -> actual same-root Store backend. Called under the shared host gate.
internal sealed class NewTalkFamilyHostSession:IDisposable
{
 private readonly object gate;private readonly NewConfiguredManualLevelWorldSave save;private readonly AggregateLease lease;private readonly NewTalkFamilyBinding binding;private readonly NewConfiguredWorldCatalog catalog;
 private readonly Func<NewConfiguredWorldPosition> position;private readonly Func<NewConfiguredPopulationSnapshot> roster;private readonly Func<MapJournal> journal;private readonly Func<bool> live;private readonly string character;private readonly long connection;
 private readonly Clock clock=new();private NewTalkFamilyStoreBackend? backend;private NewTalkFamilySession? session;private bool ready,disposed;
 internal NewTalkFamilyHostSession(object hostGate,NewConfiguredManualLevelWorldSave actualSave,NewTalkFamilyBinding source,NewConfiguredWorldCatalog nativeCatalog,Func<NewConfiguredWorldPosition> current,Func<NewConfiguredPopulationSnapshot> actualRoster,Func<MapJournal> actualJournal,Func<bool> currentConnection)
 {gate=hostGate;save=actualSave;binding=source;catalog=nativeCatalog;position=current;roster=actualRoster;journal=actualJournal;live=currentConnection;lease=save.OwnerLease??throw Bad("owner_required");character=save.Aggregate.Read().CharacterId;connection=save.ConnectionGeneration;}
 private bool Current()=>!disposed&&live()&&!save.IsFaulted&&ReferenceEquals(lease,save.OwnerLease)&&save.ConnectionGeneration==connection;
 internal void BeginRoster(){lock(gate){ready=false;session?.Invalidate();}}
 internal void CompleteRosterAcknowledgement()
 {
  lock(gate)
  {
   if(!Current()||session is not null||backend is not null)throw Bad("unexpected_entry_or_repeat_ACK");var p=position();var rows=roster();if(p.ClientMapId!=1||rows.ClientMapId!=p.ClientMapId||rows.MapEpoch!=p.MapEpoch)throw Bad("complete_roster_scope");
   var created=new NewTalkFamilyStoreBackend(gate,save.Aggregate,lease,journal(),binding,()=>new(character,save.ConnectionGeneration,NewConfiguredQuest1201Save.Stored(position()),Current(),roster()),(map,x,z)=>catalog.Contains(map,x,z),clock);
   try{created.CompleteRosterAcknowledgement();var next=new NewTalkFamilySession(gate,binding,created,clock);backend=created;session=next;ready=true;}catch{created.Dispose();throw;}
  }
 }
 internal NewTalkFamilyReply Handle(NewTalkFamilyRequest request)
 {
  lock(gate)
  {
   if(!Current()||!ready||session is null)throw Bad("final_roster_ACK_required");
   // No stop/commit merely because a request arrived. Backend requires live
   // position already equal to the actual persisted root. A moving, distant,
   // stale or foreign request cannot mutate the player's route to make contact.
   return session.Handle(request);
  }
 }
 internal void Invalidate(){lock(gate){session?.Invalidate();}}
 public void Dispose(){lock(gate){if(disposed)return;ready=false;session?.Dispose();backend?.Dispose();disposed=true;}}
 private sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 private static InvalidOperationException Bad(string code)=>new("talk_family_host_"+code);
}
