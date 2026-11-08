using System.Diagnostics;
using System.Net.Security;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.BusinessHost.SourceItems;
using G=XinWuLin.GenericNewQuest;
internal static class RebindMovementChecks
{
 internal static async Task<int> Run(SslStream server,SslStream peer,NewRebindTaskTlsSelection selected,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population)
 {
  int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine($"MOVE PASS {++checks} {name}");}
  void Reject(Action action,string name){try{action();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException){Check(true,name);return;}throw new Exception("accepted_"+name);}
  var save=selected.Game.WorldSave;var before=save.Aggregate.Read();string id=selected.Authorization.Result.SelectionId;
  Reject(()=>RebindMobileMapSession.Enter(server,save,selected.Authorization,id,RebindTaskSelectedMapJoin.IdentitySha256,catalog,population),"old_join_identity_not_mobile_authority");
  Reject(()=>RebindMobileMapSession.Enter(peer,save,selected.Authorization,id,RebindMobileMapSession.IdentitySha256,catalog,population),"client_tls_cannot_own_server_movement");
  Check(save.OwnerLease is null&&save.Aggregate.Read().AggregateSha256==before.AggregateSha256,"rejected_mobile_authority_does_not_consume_selection");
  using var mobile=RebindMobileMapSession.Enter(server,save,selected.Authorization,id,RebindMobileMapSession.IdentitySha256,catalog,population);var entered=mobile.ReadCurrent();
  Check(entered.Position.MapEpoch==before.Position.MapEpoch+1&&entered.Position.X==before.Position.X&&entered.Position.Z==before.Position.Z,"actual_authorized_entry_uses_saved_spawn");
  var p=save.Position;Jianxia2.Shared.ConfiguredWorld.NewConfiguredWorldPathPoint? target=null;
  foreach(var offset in new[]{(3.0,0.0),(-3.0,0.0),(0.0,3.0),(0.0,-3.0)})
   if(catalog.FindAuthoritativePath(p.ClientMapId,p.X,p.Z,p.X+offset.Item1,p.Z+offset.Item2) is{} path&&path.Count>0){target=path[^1];break;}
  Check(target is not null,"actual_source_navigation_has_nearby_destination");var destination=target??throw new Exception("destination");
  Check(!mobile.RequestDestination(entered.StoreRevision-1,entered.AggregateSha256,destination.X,destination.Z)&&!mobile.RequestDestination(entered.StoreRevision,entered.AggregateSha256,double.NaN,destination.Z),"stale_cas_and_nonfinite_destination_rejected");
  string tasks=G.Policy.Hash(entered.ReviewedGuides1267),equipment=G.Policy.Hash(entered.MultiEquipment);
  Check(mobile.RequestDestination(entered.StoreRevision,entered.AggregateSha256,destination.X,destination.Z),"source_destination_accepted_without_pose_write");
  Check(mobile.ReadCurrent().AggregateSha256==entered.AggregateSha256,"planning_does_not_teleport_or_write_root");
  await Task.Delay(310);Check(mobile.Advance(),"real_elapsed_server_tick_commits_movement");var first=mobile.ReadCurrent();double dx=first.Position.X-p.X,dz=first.Position.Z-p.Z;
  Check(Math.Sqrt(dx*dx+dz*dz)<=1.500001&&first.Position.Revision==entered.Position.Revision+1,"server_tick_caps_elapsed_and_advances_world_revision");
  var timer=Stopwatch.StartNew();while(mobile.Moving&&timer.ElapsedMilliseconds<3000){await Task.Delay(30);mobile.Advance();}
  var arrived=mobile.ReadCurrent();Check(!mobile.Moving&&Math.Abs(arrived.Position.X-destination.X)<.001&&Math.Abs(arrived.Position.Z-destination.Z)<.001,"actual_navigation_arrives_without_client_pose");
  Check(arrived.TotalExperience==entered.TotalExperience&&arrived.DerivedLevel==entered.DerivedLevel&&G.Policy.Hash(arrived.ReviewedGuides1267)==tasks&&G.Policy.Hash(arrived.MultiEquipment)==equipment,"movement_keeps_xp_level_tasks_and_equipment");
  Check(mobile.RequestDestination(arrived.StoreRevision,arrived.AggregateSha256,p.X,p.Z),"return_destination_accepted");
  var interleaved=save.Aggregate.UpdateWorld(save.OwnerLease!,arrived,arrived.Position);
  Check(!mobile.Advance()&&!mobile.Moving&&mobile.ReadCurrent().AggregateSha256==interleaved.AggregateSha256,"interleaved_same_pose_root_cas_stops_old_route_without_write");
  Check(mobile.RequestDestination(interleaved.StoreRevision,interleaved.AggregateSha256,p.X,p.Z),"new_explicit_root_can_plan_after_conflict");
  save.Aggregate.UpdateWorld(save.OwnerLease!,interleaved,interleaved.Position with{Revision=interleaved.Position.Revision+1});
  // An external world mutation violates the owning live-pose fence: it must
  // retire, not continue moving using stale local authority.
  Reject(()=>mobile.Advance(),"external_world_pose_invalidates_live_owner");
  mobile.Dispose();Reject(()=>mobile.ReadCurrent(),"disposed_mobile_owner_cannot_continue");save.Aggregate.VerifyHistoryBytes();return checks;
 }
}
