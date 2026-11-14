using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 readonly NewTravelResultClientState travelResults=new();
 string? RequestedTravelResultMode=>options?.TravelResultEnabled==true?NewConfiguredTravelResultProtocol.Mode:null;
 bool TravelResultAllowsDispatch=>options?.TravelResultEnabled!=true||travelResults.Agreement is not null&&!travelResults.Blocked;
 string TravelResultNotice=>travelResults.Latest is not{} a?"":a.State switch
 {
  NewTravelResultClientState.Phase.SendUnconfirmed=>"传送请求发送结果未确认；不自动重发或取消。",
  NewTravelResultClientState.Phase.OutcomeUnknown=>"服务端报告传送结果未知；仅同次确切提交回执可更新，不重试。",
  NewTravelResultClientState.Phase.NotCommitted=>"服务端确认本次未提交目的地；不自动重试。",
  _=>"服务端确认本次目的地提交；实际入场仍以位置与完整名单为准。"
 };
 void AdmitTravelResultJoin(NewConfiguredWorldJoinResult join)
 {
  if(options?.TravelResultEnabled!=true)
  {if(join.TravelResultAgreement is not null)throw new InvalidDataException("travel_result_unsolicited_agreement");return;}
  if(options.Default1267 is not null)throw new InvalidDataException("travel_result_default1267_not_supported");
  var a=join.TravelResultAgreement??throw new InvalidDataException("travel_result_agreement_missing");
  NewConfiguredTravelResultProtocol.Validate(a);
  if(a.CatalogSha256!=catalogHash||a.PopulationSha256!=populationInfo?.IdentitySha256||a.RegistrySha256!=ExpectedCombatRegistry||
   a.CharacterId!=lobbyJoining?.Character.CharacterId||a.CharacterId!=join.OrdinaryPlayerLifeCharacterId||
   a.ConnectionGeneration!=join.OrdinaryPlayerLifeConnectionGeneration||a.ConnectionGeneration!=join.GuideConnectionGeneration)
   throw new InvalidDataException("travel_result_agreement_identity");
  var lease=connection.CaptureReceiveLease();
  if(!lease.CanDrain)throw new InvalidDataException("travel_result_join_transport");
  travelResults.Admit(connection,generation,lease.Generation,a);
 }
 void TickTravelResult()
 {
  if(travelResults.Agreement is null)return;
  var lease=connection.CaptureReceiveLease();
  if(gracefulExitStarted||exiting||!connection.Connected||!travelResults.Matches(connection,generation,lease.Generation))
  {travelResults.Retire();return;}
  // A normal map replacement does not retire the immutable attempt. Death does.
  if(ordinaryLife.State is{} life)
  {
   if(life.Scope.CharacterId!=travelResults.Agreement.CharacterId||life.Scope.ConnectionGeneration!=travelResults.Agreement.ConnectionGeneration)
   {Fail("travel_result_owner_changed");return;}
   travelResults.ObserveLife(life.LifeSequence);
  }
 }
 async Task SendTravelResultOrLegacy(Jianxia2.Client.Networking.GameConnection transport,int own,int receive,NewConfiguredWorldTravelRequest legacy,Action retireIssuedNavigation)
 {
  if(options?.TravelResultEnabled!=true){await transport.SendAsync(NewConfiguredWorldContract.TravelRequest,legacy);return;}
  TickTravelResult();
  if(!ReferenceEquals(transport,connection)||own!=generation||!transport.IsReceiveGeneration(receive)||
   position is not{} p||ordinaryLife.State is not{Hp:>0} life||life.Scope.MapId!=p.ClientMapId||life.Scope.RuntimeMapId!=p.RuntimeMapId||
   life.Scope.MapEpoch!=p.MapEpoch||legacy.MapEpoch!=p.MapEpoch||legacy.Revision!=p.Revision)
   throw new InvalidDataException("travel_result_dispatch_owner");
  var rows=portals.Where(s=>s.Available&&s.Portal.Key==legacy.PortalKey&&FieldPortalMemberAllowed(s.Portal)).Take(2).ToArray();
  if(rows.Length!=1)throw new InvalidDataException("travel_result_dispatch_portal");
  var portal=rows[0].Portal;
  if(portal.SourceClientMapId!=p.ClientMapId)throw new InvalidDataException("travel_result_dispatch_map");
  var q=travelResults.Begin(transport,own,receive,life.Scope,life.LifeSequence,p.Revision,
   new(portal.Key,portal.SpawnId,portal.PrototypeId,portal.TargetClientMapId,NewConfiguredWorldContract.RuntimeMapId(portal.TargetClientMapId),portal.TeleportPointId));
  // Record SendUnconfirmed BEFORE transport entry, including a synchronous throw.
  // Task completion means neither socket write nor server outcome.
  retireIssuedNavigation(); // Retire only the captured local continuation; never cancel this travel.
  status.Text=TravelResultNotice;
  await transport.SendAsync(NewConfiguredTravelResultProtocol.Request,q);
 }
 void AcceptTravelResult(NewTravelCorrelatedResult result)
 {
  if(options?.TravelResultEnabled!=true)throw new InvalidDataException("travel_result_not_requested");
  TickTravelResult();var lease=connection.CaptureReceiveLease();
  var accepted=travelResults.Accept(connection,generation,lease.Generation,result);if(accepted is null)return;
  // A result describes only its own attempt. It cannot publish Position/roster,
  // mount a map, execute a task, or advance a navigation segment.
  if(ReferenceEquals(accepted,travelResults.Latest)&&accepted.State==NewTravelResultClientState.Phase.NotCommitted&&position is{} p&&
   p.MapEpoch==accepted.Request.Owner.MapEpoch&&p.Revision==accepted.Request.WorldRevision)
  {
   RejectOrdinaryPlayerLifeTravel(new("travel_not_committed",p.MapEpoch,p.Revision));
   travelSent=false;pendingPortal=null;
  }
  if(ReferenceEquals(accepted,travelResults.Latest))status.Text=TravelResultNotice;
  worldMap?.RefreshReadOnlyItinerary();
 }
}
