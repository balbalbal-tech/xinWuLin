using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Component only: Host owns actual gate/session/connection, packet registration and ordered publication.
internal sealed class NewConfiguredPreparedStrikeRoute:IDisposable
{
 readonly object gate;readonly NewConfiguredManualLevelCombatSession session;readonly bool serverEnabled;readonly Func<NewPreparedStrikeHostFrame> readHost;readonly TimeProvider? clock;
 NewPreparedStrikeRouteRequest? lastRequest;NewPreparedStrikeScope? scope;
 long activePreparation,lastEventSequence;string? lastEventPhase;bool negotiated,retired,handling;
 internal NewConfiguredPreparedStrikeRoute(object gate,NewConfiguredManualLevelCombatSession session,bool serverEnabled,Func<NewPreparedStrikeHostFrame> readHost,TimeProvider? clock=null)
 {this.gate=gate;this.session=session;this.serverEnabled=serverEnabled;this.readHost=readHost;this.clock=clock;}
 internal NewPreparedStrikeRouteReply Handle(ReadOnlySpan<byte> bytes)
 {
  NewPreparedStrikeRouteRequest request;
  try{request=NewConfiguredPreparedStrikeRouteProtocol.Decode(bytes);}catch(InvalidDataException){return new(0,false,"Rejected:invalid_request",null,null);}
  lock(gate)
  {
   if(retired)return Reject(request,"retired");if(handling)return Reject(request,"busy");
   if(lastRequest is{} old&&request.RequestId<=old.RequestId)
    if(request!=old)return Reject(request,"sequence");
   handling=true;
   try
   {
    NewPreparedStrikeRouteReply reply;
    if(request.Operation==NewPreparedStrikeOperation.Open)
    {
     if(session.IsFaulted)reply=Reject(request,"owner_fault");
     else if(negotiated)reply=new(request.RequestId,true,"Opened",scope,null);
     else if(!serverEnabled)reply=Reject(request,"server_disabled");
     else
     {
      bool opening=true;
      NewPreparedStrikeHostFrame Observe(){var frame=readHost();if(opening&&(frame is null||!frame.RosterAcknowledged))throw new InvalidOperationException("prepared_roster_not_acknowledged");return frame is null?null!:frame with{ConnectionActive=frame.ConnectionActive&&!retired};}
      bool enabled=false;try{enabled=session.EnablePreparedStrike(gate,true,request.Mode,Observe,clock);}catch(InvalidOperationException){}finally{opening=false;}
      if(!enabled)reply=Reject(request,"owner_not_admitted");else{scope=session.PreparedStrikeScope;negotiated=true;reply=new(request.RequestId,true,"Opened",scope,null);}
     }
    }
    else if(!negotiated)reply=Reject(request,"not_negotiated");
    else
    {
     var result=request.Operation switch{NewPreparedStrikeOperation.Prepare=>session.StartPreparedStrike(request.Start!),NewPreparedStrikeOperation.Cancel=>session.CancelPreparedStrike(request.Control!),_=>session.ReadPreparedStrike(request.Control!)};
     reply=new(request.RequestId,result.Accepted,result.Code,scope,result.State);
     if(result.State is{} current)activePreparation=current.PreparationSequence;
     if(request.Operation==NewPreparedStrikeOperation.Cancel&&result.State is{Phase:"Cancelled"} cancelled)Mark(cancelled);
    }
    if(retired){RetirePending();reply=Reject(request,"retired");}
    lastRequest=request;return reply;
   }
   finally{handling=false;if(retired)RetirePending();}
  }
 }
 NewPreparedStrikeRouteReply Reject(NewPreparedStrikeRouteRequest request,string code)=>new(request.RequestId,false,"Rejected:"+code,scope,null);
 void Mark(NewPreparedStrikeState state){lastEventSequence=state.PreparationSequence;lastEventPhase=state.Phase;}
 internal NewPreparedStrikeRouteEvent? Advance()
 {
  lock(gate)
  {
   if(!negotiated||retired||handling)return null;handling=true;
   try
   {
    var state=session.AdvancePreparedStrike();if(state is null||state.Phase is "Preparing" or "Settling"||state.PreparationSequence==lastEventSequence&&state.Phase==lastEventPhase)return null;
    NewConfiguredPreparedStrikeProtocol.Validate(state);Mark(state);
    if(retired)return null; // A retirement during observation/settlement owns no outgoing event.
    // The Host must send/reconcile exactly this actual committed result. A network error retires the connection, not retries the settlement.
    return new(state,state.Phase=="Committed"&&state.AttackResult?.Code=="Committed");
   }
   finally{handling=false;if(retired)RetirePending();}
  }
 }
 void RetirePending()
 {
  if(negotiated&&activePreparation>0)session.CancelPreparedStrike(new(1,NewConfiguredPreparedStrikeProtocol.Mode,activePreparation,scope!));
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
