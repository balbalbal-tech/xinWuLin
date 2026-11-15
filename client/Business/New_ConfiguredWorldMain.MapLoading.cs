using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Opt-in until native entry/timeout/exit acceptance is performed.
 // The explicit validated client launch flag is the only switch; no Inspector bypass.
 private sealed record NativeMapLoadTicket(long Serial,object Transport,int LocalGeneration,int ReceiveGeneration,object Configuration,object Population,string CatalogHash,string PopulationHash,string SnapshotIdentity,string ExpectedNavigationIdentity,string Character,long? LifeSequence,object? LifeScope,NewConfiguredWorldPosition Position,NewConfiguredWorldRosterPage FinalPage,NewMapPreparationAttempt Attempt,Action<NewPreparedNativeMap> Install,Action<MapLoader.NewStagedNativeInstallation,NativeMapActors> InstallStaged);
 private MapLoader.NewStagedNativeInstallation? nativeMapInstallation;
 private NativeMapActors? nativeMapActors;
 private long nativeMapLoadSerial;private NativeMapLoadTicket? nativeMapLoad;
 private string? nativeMapLoadingNotice,nativeMapLoadingPriorNotice;
 // Own only the exact text written here. A later diagnostic always wins.
 private void SetNativeMapLoadingNotice(NativeMapLoadTicket t,string stage)
 {
  if(!NativeMapLoadCurrent(t)||status is null||!GodotObject.IsInstanceValid(status))return;
  if(nativeMapLoadingNotice is not null&&status.Text!=nativeMapLoadingNotice)return;
  if(nativeMapLoadingNotice is null)nativeMapLoadingPriorNotice=status.Text;
  string next=$"地图 {t.Position.ClientMapId} · {stage}；尚未确认入场";
  if(status.Text!=next)status.Text=next;
  nativeMapLoadingNotice=next;
 }
 private void ClearNativeMapLoadingNotice()
 {
  if(nativeMapLoadingNotice is not null&&status is not null&&GodotObject.IsInstanceValid(status)&&status.Text==nativeMapLoadingNotice)
   status.Text=nativeMapLoadingPriorNotice??"";
  nativeMapLoadingNotice=null;nativeMapLoadingPriorNotice=null;
 }
 private void RetireNativeMapLoading()
 {
  ClearNativeMapLoadingNotice();
  nativeMapLoadSerial++;var old=nativeMapLoad;nativeMapLoad=null;var install=nativeMapInstallation;nativeMapInstallation=null;var actors=nativeMapActors;nativeMapActors=null;try{actors?.Dispose();}finally{try{install?.Dispose();}finally{old?.Attempt.Retire();}}
 }
 // Called only after final-page identity/duplicates validation, before any ACK.
 private bool TryStartNativeMapLoading(NewConfiguredWorldRosterPage page,Action<NewPreparedNativeMap> install,Action<MapLoader.NewStagedNativeInstallation,NativeMapActors> installStaged)
 {
  // A mode without ordinary-life negotiation stays on its existing synchronous path.
  // Active protocol with no admitted new life is distinct: capture nullable prior state, never mint life 0.
  if(options is not {BackgroundNativeMapPreparationEnabled:true,BackgroundNativeMapPreparationModeAllowed:true}||!OrdinaryPlayerLifeEnabled||configuration is null||populationInfo is null||position is not{} p)return false;
  var row=configuration.Maps.Single(m=>m.ClientMapId==p.ClientMapId);
  if(row.ExperimentalNavigation is not null)return false;
  if(nativeMapLoad is not null)throw new InvalidDataException("map_preparation_duplicate_final_page");
  if(!playable.Contains(p.ClientMapId)||nextPage!=pages||page.Page!=pages-1||page.MapEpoch!=p.MapEpoch)throw new InvalidDataException("map_preparation_roster_scope");
  NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,options.NavigationUse);
  if(!navigationIdentities.TryGetValue(row.ClientMapId,out var expected))throw new InvalidDataException("configured_world_navigation_identity_missing");
  var lease=connection.CaptureReceiveLease();if(!lease.CanDrain||!connection.Connected)throw new InvalidDataException("map_preparation_disconnected");
  // Global nonqueueing permit is acquired before allocating any snapshot.
  var input=MapLoader.CaptureConfiguredNative(row.ResourceDirectory+"/map.json",expected);
  var attempt=new NewMapPreparationAttempt(input);var life=ordinaryLife.State;
  nativeMapLoad=new(++nativeMapLoadSerial,connection,generation,lease.Generation,configuration,populationInfo,catalogHash,populationInfo.IdentitySha256,input.SnapshotIdentity,expected,ordinaryLifeCharacter,life?.LifeSequence,life?.Scope,p,page,attempt,install,installStaged);
  ready=false;SetNativeMapLoadingNotice(nativeMapLoad,"正在准备地图数据");return true;
 }
 private bool NativeMapLoadCurrent(NativeMapLoadTicket t)
 =>!exiting&&!gracefulExitStarted&&t.Serial==nativeMapLoadSerial&&ReferenceEquals(connection,t.Transport)&&connection.Connected&&generation==t.LocalGeneration&&connection.IsReceiveGeneration(t.ReceiveGeneration)&&ReferenceEquals(configuration,t.Configuration)&&ReferenceEquals(populationInfo,t.Population)&&catalogHash==t.CatalogHash&&populationInfo?.IdentitySha256==t.PopulationHash&&navigationIdentities.TryGetValue(t.Position.ClientMapId,out var expected)&&expected==t.ExpectedNavigationIdentity&&ordinaryLifeCharacter==t.Character&&ordinaryLife.State?.LifeSequence==t.LifeSequence&&Equals(ordinaryLife.State?.Scope,t.LifeScope)&&position==t.Position&&nextPage==pages&&pages==t.FinalPage.Pages;
 // Main-thread polling after receive/disconnect dispatch, before gameplay ticks.
 // True means remain in entry wait and skip pre-ready gameplay tick dispatch.
 private bool PumpNativeMapLoading()
 {
  if(nativeMapLoad is not{} t)return false;
  if(!NativeMapLoadCurrent(t))
  {
   bool sameConnection=!exiting&&!gracefulExitStarted&&generation==t.LocalGeneration&&ReferenceEquals(connection,t.Transport)&&connection.Connected;
   RetireNativeMapLoading();if(sameConnection)Fail("地图准备范围已改变；未确认入场，请显式重连");return true;
  }
  if(System.Environment.TickCount64-t.Attempt.Started>=100_000)
  {RetireNativeMapLoading();Fail("地图CPU准备超时；未发送最终入场确认，请显式重连");return true;}
  if(nativeMapInstallation is not null)return PumpStagedNativeMap(t);
  if(!t.Attempt.Completed)return true;
  try
  {
   var prepared=t.Attempt.Take();bool transferred=false;
   try
   {
   if(!NativeMapLoadCurrent(t))return true;
   if(!ReferenceEquals(prepared.Input,t.Attempt.Input)||prepared.Input.SnapshotIdentity!=t.SnapshotIdentity||prepared.Input.ExpectedNavigationIdentity!=t.ExpectedNavigationIdentity)throw new InvalidDataException("map_preparation_snapshot_changed");
   if(options?.StagedNativeMapPreparationEnabled==true)
   {
    nativeMapInstallation=MapLoader.CreateStagedNative(prepared,prepared.Input.MapPath,t.ExpectedNavigationIdentity);
    transferred=true;SetNativeMapLoadingNotice(t,"正在分步安装地图");return true;
   }
   SetNativeMapLoadingNotice(t,"正在挂载地图与角色");
   nativeMapLoad=null;
   t.Install(prepared); // Godot work only on this caller/main thread.
   if(!NativeMapLoadCurrent(t)||!ready||System.Environment.TickCount64-t.Attempt.Started>=100_000)throw new InvalidDataException("map_preparation_install_retired_or_timeout");
   ClearNativeMapLoadingNotice();
   _=AcknowledgeRoster(t.FinalPage); // same existing ACK writer and admission gates
   return false;
   }finally{if(!transferred)prepared.Dispose();}
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)||e is OperationCanceledException)
  {if(t.Serial==nativeMapLoadSerial&&generation==t.LocalGeneration&&ReferenceEquals(connection,t.Transport))Fail("地图准备失败："+e.Message);return true;}
 }
 private bool PumpStagedNativeMap(NativeMapLoadTicket t)
 {
  var install=nativeMapInstallation!;
  try
  {
   bool complete=install.Step();
   if(!NativeMapLoadCurrent(t)||System.Environment.TickCount64-t.Attempt.Started>=100_000)throw new InvalidDataException("staged_map_scope_or_timeout");
   if(!complete)return true;
   if(nativeMapActors is null){nativeMapActors=new NativeMapActors(this,t,install);SetNativeMapLoadingNotice(t,"正在分步准备角色");return true;}
   bool actorsComplete=nativeMapActors.Step();
   if(!NativeMapLoadCurrent(t)||System.Environment.TickCount64-t.Attempt.Started>=100_000)throw new InvalidDataException("staged_actor_scope_or_timeout");
   if(!actorsComplete)return true;
   SetNativeMapLoadingNotice(t,"正在挂载地图与角色");
   var actors=nativeMapActors;nativeMapActors=null;nativeMapInstallation=null;nativeMapLoad=null;
   using(install)
   using(actors)
   {
    t.InstallStaged(install,actors);
    if(!NativeMapLoadCurrent(t)||!ready||System.Environment.TickCount64-t.Attempt.Started>=100_000)throw new InvalidDataException("staged_map_mount_retired_or_timeout");
   }
   ClearNativeMapLoadingNotice();
   _=AcknowledgeRoster(t.FinalPage);return false;
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)||e is OperationCanceledException)
  {if(t.Serial==nativeMapLoadSerial&&generation==t.LocalGeneration&&ReferenceEquals(connection,t.Transport))Fail("分帧地图安装失败："+e.Message);return true;}
 }

}
