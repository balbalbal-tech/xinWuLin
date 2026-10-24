// Exact production directory controller source with minimal UI/time doubles.
// This is not native Godot input/rendering or full BusinessMain acceptance.
using Jianxia2.Shared;
Jianxia2.Client.Business.BusinessMain.Run();
namespace Godot{internal static class Time{internal static ulong Tick=100;public static ulong GetTicksMsec()=>Tick;}}
namespace Jianxia2.Client.Business
{
 internal static class AdventureEnvelope{internal static bool Object(System.Text.Json.JsonElement e,string[] keys)=>throw new NotSupportedException("not used by controller checks");}
 public partial class BusinessMain
 {
  bool _combatTestNpcWanted=true,CombatTestUiAlive=true,CombatTestContactCurrent=true,CombatTestForeignMutation=false,WorldSyncEnabled=false;
  bool Snapshot=true;bool CombatTestSnapshotCurrent(out string reason){reason="";return Snapshot;}
  CombatTestState? _combatTestState;object? _pendingCombatTest;ulong _combatTestNextStateRead;CombatTestPending? _combatTestRequest;
  sealed record CombatTestPending(Versioned Request);
  sealed class Sync{internal CombatTestWorldSyncRequest? Request(object o)=>null;} Sync _combatTestWorldSync=new();object CurrentWorldSyncOwner()=>new();
  sealed class Ui{internal bool CombatTestNpcOpen=true,Shown,Busy;internal void ResetEquipmentDirectory(){Shown=false;Busy=false;}internal void SetEquipmentDirectoryBusy(bool busy)=>Busy=busy;internal void ShowEquipmentDirectory(CombatTestState s)=>Shown=true;}
  Ui _ui=new();int DispatchCount;
  void CancelCombatTestRead(){_combatTestRequest=null;_pendingCombatTest=null;}
  void DispatchCombatTest(ushort op,Versioned request){DispatchCount++;_combatTestRequest=new(request);_pendingCombatTest=new object();}
  static CombatTestState State()=>new(){CharacterId=1,Generation=1,Map=100,MenuToken=new string('a',32),MenuExpiresUnixMs=DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeMilliseconds(),ActorRevision=1,PlayerRevision=1};
  public static void Run()
  {
   int checks=0;void Check(bool b,string text){if(!b)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
   var b=new BusinessMain{_combatTestState=State(),_combatTestNextStateRead=200};b.RequestEquipmentDirectory(0,"");Check(b.DispatchCount==0&&b._equipmentDirectoryQueued is not null,"throttled click remains queued");
   Godot.Time.Tick=200;b.ProcessEquipmentDirectory();Check(b.DispatchCount==1&&b._equipmentDirectoryQueued is null,"queued click dispatches on throttle release");
   b.RequestEquipmentDirectory(1,new string('b',64));b.RequestEquipmentDirectory(2,new string('b',64));Check(b._equipmentDirectoryQueued?.Page==2&&b.DispatchCount==1,"one-slot queue latest intent wins during in-flight read");
   b.CombatTestContactCurrent=false;b.ProcessEquipmentDirectory();Check(b._equipmentDirectoryQueued is null&&!b._ui.Shown,"leaving NPC contact clears queue and UI");
   b=new(){_combatTestState=State() with{MenuExpiresUnixMs=0}};b.RequestEquipmentDirectory(0,"");Check(b.DispatchCount==0&&b._equipmentDirectoryQueued is null,"expired lease queue never dispatches");
   b=new(){_combatTestState=State(),_combatTestNextStateRead=999};b.RequestEquipmentDirectory(0,"");b._combatTestState=State() with{MenuToken=new string('c',32)};b.ProcessEquipmentDirectory();Check(b.DispatchCount==0&&b._equipmentDirectoryQueued is null,"queued old token cleared after lease replacement");
   b=new(){_combatTestState=State(),_combatTestNextStateRead=999};b.RequestEquipmentDirectory(0,"");b._combatTestNpcWanted=false;b.ProcessEquipmentDirectory();Check(b._equipmentDirectoryQueued is null&&!b._ui.Shown,"closing NPC clears queued work");
   var page=new CombatTestEquipmentDirectoryPage(new string('b',64),new string('c',64),0,1,1,1,new[]{new CombatTestEquipmentDirectoryEntry(0,3,0,"test",1,1,0,0,0,0,"unproven",false)});
   var s=State() with{EquipmentDirectory=page};b=new(){_combatTestState=s};b._equipmentDirectoryWanted=false;b.ObserveEquipmentDirectoryState(s,true);Check(!b._ui.Shown,"late reply after directory close does not reopen");
   b._equipmentDirectoryWanted=true;b.ObserveEquipmentDirectoryState(s,true);Check(b._ui.Shown,"wanted current response shows directory");b.ObserveEquipmentDirectoryState(s with{ActorRevision=2},true);Check(!b._ui.Shown&&b._equipmentDirectoryOwner is null,"changed actor revision clears shown scope");
   var request=new CombatTestEquipmentDirectoryRequest(0,"",s.MenuToken);Check(DirectoryReplyMatches(new(new CombatTestStateRequest{EquipmentDirectory=request}),new(){Accepted=true,Saved=true,State=s}),"production controller correlates expected response");
   Check(!DirectoryReplyMatches(new(new CombatTestStateRequest()),new(){Accepted=true,Saved=true,State=s}),"unsolicited directory page rejected");
   Check(!DirectoryReplyMatches(new(new CombatTestStateRequest{EquipmentDirectory=request}),new(){Accepted=true,Saved=true,State=s with{EquipmentDirectory=null}}),"missing requested page rejected");
   // Reproduce close/reopen race against the exact production directory controller.
   var page1=page with{Page=1,PageCount=2,TotalDefinitions=2};var late=State() with{EquipmentDirectory=page1};
   b=new(){_combatTestState=State()};b.RequestEquipmentDirectory(1,page.DirectorySha256);var oldPending=b._combatTestRequest!;
   b.CancelEquipmentDirectory();Check(b._combatTestRequest is null&&b._pendingCombatTest is null,"close retires only directory read correlation");
   b.RequestEquipmentDirectory(0,"");
   var oldReply=new CombatTestReply{Accepted=true,Saved=true,State=late};
   bool oldAccepted=ReferenceEquals(b._combatTestRequest,oldPending)&&DirectoryReplyMatches(oldPending,oldReply);if(oldAccepted)b.ObserveEquipmentDirectoryState(late,true);
   Check(!oldAccepted&&!b._ui.Shown,"close/reopen late old page cannot override new intent");
   Console.WriteLine("RACE close/reopen old page accepted="+oldAccepted+" oldPageShown="+b._ui.Shown+" queuedNewPage="+b._equipmentDirectoryQueued?.Page);
   b=new(){_combatTestState=State()};var mutation=new CombatTestPending(new CombatTestActionRequest{Action="grant-equipment"});b._combatTestRequest=mutation;b._pendingCombatTest=new object();b.CancelEquipmentDirectory();Check(ReferenceEquals(b._combatTestRequest,mutation)&&b._pendingCombatTest is not null,"directory close preserves pending mutation");
   b=new(){_combatTestState=State()};var ordinaryRead=new CombatTestPending(new CombatTestStateRequest());b._combatTestRequest=ordinaryRead;b._pendingCombatTest=new object();b.CancelEquipmentDirectory();Check(ReferenceEquals(b._combatTestRequest,ordinaryRead),"directory close preserves unrelated ordinary read");
   b=new(){_combatTestState=State()};b.RequestEquipmentDirectory(0,"");b.CombatTestContactCurrent=false;b.ProcessEquipmentDirectory();Check(b._combatTestRequest is null&&!b._equipmentDirectoryWanted,"losing contact retires old directory read before return");
   Console.WriteLine($"PASS {checks} exact directory controller source component checks using UI/time test doubles; not native Godot or full controller acceptance.");
  }
 }
}
