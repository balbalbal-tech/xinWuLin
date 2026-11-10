using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Component only: Host owns actual gate/session/connection, packet registration and ordered publication.
internal sealed class NewConfiguredObservedPreparedStrikeRoute:IDisposable
{
 readonly object gate;readonly NewConfiguredManualLevelCombatSession session;readonly bool serverEnabled;readonly Func<NewObservedPreparedStrikeHostFrame> readHost;readonly TimeProvider? clock;
 NewObservedPreparedStrikeRouteRequest? lastRequest;NewObservedPreparedStrikeScope? scope;
 long activePreparation,lastEventSequence;string? lastEventPhase;bool negotiated,retired,handling;
 internal NewConfiguredObservedPreparedStrikeRoute(object gate,NewConfiguredManualLevelCombatSession session,bool serverEnabled,Func<NewObservedPreparedStrikeHostFrame> readHost,TimeProvider? clock=null)
 {this.gate=gate;this.session=session;this.serverEnabled=serverEnabled;this.readHost=readHost;this.clock=clock;}
 internal NewObservedPreparedStrikeRouteReply Handle(ReadOnlySpan<byte> bytes)
 {
  NewObservedPreparedStrikeRouteRequest request;
  try{request=NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(bytes);}catch(InvalidDataException){return new(0,false,"Rejected:invalid_request",null,null);}
  lock(gate)
  {
   if(retired)return Reject(request,"retired");if(handling)return Reject(request,"busy");
   if(lastRequest is{} old&&request.RequestId<=old.RequestId)
    if(request!=old)return Reject(request,"sequence");
   handling=true;
   try
   {
    NewObservedPreparedStrikeRouteReply reply;
    if(request.Operation==NewObservedPreparedStrikeOperation.Open)
    {
     if(session.IsFaulted)reply=Reject(request,"owner_fault");
     else if(negotiated)reply=new(request.RequestId,true,"Opened",scope,null);
     else if(!serverEnabled)reply=Reject(request,"server_disabled");
     else
     {
      bool opening=true;
      NewObservedPreparedStrikeHostFrame Observe(){var frame=readHost();if(opening&&(frame is null||!frame.RosterAcknowledged))throw new InvalidOperationException("prepared_roster_not_acknowledged");return frame is null?null!:frame with{ConnectionActive=frame.ConnectionActive&&!retired};}
      bool enabled=false;try{enabled=session.EnableObservedPreparedStrike(gate,true,request.Mode,Observe,clock);}catch(InvalidOperationException){}finally{opening=false;}
      if(!enabled)reply=Reject(request,"owner_not_admitted");else{scope=session.ObservedPreparedStrikeScope;negotiated=true;reply=new(request.RequestId,true,"Opened",scope,null);}
     }
    }
    else if(!negotiated)reply=Reject(request,"not_negotiated");
    else
    {
     var result=request.Operation switch{NewObservedPreparedStrikeOperation.Prepare=>session.StartObservedPreparedStrike(request.Start!),NewObservedPreparedStrikeOperation.Cancel=>session.CancelObservedPreparedStrike(request.Control!),_=>session.ReadObservedPreparedStrike(request.Control!)};
     reply=new(request.RequestId,result.Accepted,result.Code,scope,result.State);
     if(result.State is{} current)activePreparation=current.PreparationSequence;
     if(request.Operation==NewObservedPreparedStrikeOperation.Cancel&&result.State is{Phase:"Cancelled"} cancelled)Mark(cancelled);
    }
    if(retired){RetirePending();reply=Reject(request,"retired");}
    lastRequest=request;return reply;
   }
   finally{handling=false;if(retired)RetirePending();}
  }
 }
 NewObservedPreparedStrikeRouteReply Reject(NewObservedPreparedStrikeRouteRequest request,string code)=>new(request.RequestId,false,"Rejected:"+code,scope,null);
 void Mark(NewObservedPreparedStrikeState state){lastEventSequence=state.PreparationSequence;lastEventPhase=state.Phase;}
 internal NewObservedPreparedStrikeRouteEvent? Advance()
 {
  lock(gate)
  {
   if(!negotiated||retired||handling)return null;handling=true;
   try
   {
    var state=session.AdvanceObservedPreparedStrike();if(state is null||state.Phase is "Preparing" or "Settling"||state.PreparationSequence==lastEventSequence&&state.Phase==lastEventPhase)return null;
    NewConfiguredObservedPreparedStrikeProtocol.Validate(state);Mark(state);
    if(retired)return null; // A retirement during observation/settlement owns no outgoing event.
    // The Host must send/reconcile exactly this actual committed result. A network error retires the connection, not retries the settlement.
    return new(state,state.Phase=="Committed"&&state.AttackResult?.Code=="Committed");
   }
   finally{handling=false;if(retired)RetirePending();}
  }
 }
 void RetirePending()
 {
  if(negotiated&&activePreparation>0)session.CancelObservedPreparedStrike(new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,activePreparation,scope!));
 }
 public void Dispose()
 {
  lock(gate)
  {
   if(retired)return;retired=true;
   if(!handling)RetirePending();
  }
 }
}
