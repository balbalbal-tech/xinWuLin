using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed record NewMotionReceiveLease(object Transport,int LocalGeneration,int ReceiveGeneration);
public enum NewMotionDispatch { Frame, StaleReceive, StaleScope, EntryUnavailable }
// Negotiation/receive fence only. Actor's frozen state remains sole lifecycle consumer.
public sealed class NewOrdinaryMotionWireClient
{
 public static bool ShouldRequest(bool enabled,bool manual,bool all31,bool field,bool separatePlayerHealth)=>enabled&&manual&&all31&&!field&&!separatePlayerHealth;
 private NewMotionReceiveLease? lease;private bool requested,joined,entryRetired;
 private long serverGeneration,revision;private object? actor;
 private NewConfiguredMotionOwner? owner;
 public bool Negotiated {get;private set;}
 public NewConfiguredMotionOwner? Owner=>!entryRetired?owner:null;
 public object? Actor=>!entryRetired?actor:null;
 public string? Begin(bool request,NewMotionReceiveLease receive)
 {
  RetireSession();if(receive.Transport is null||receive.LocalGeneration<1||receive.ReceiveGeneration<1)throw new InvalidDataException("ordinary_motion_receive_owner");
  lease=receive;requested=request;return request?NewConfiguredOrdinaryMotionTransport.Mode:null;
 }
 public bool Matches(NewMotionReceiveLease receive)=>lease is{} l&&ReferenceEquals(l.Transport,receive.Transport)&&l.LocalGeneration==receive.LocalGeneration&&l.ReceiveGeneration==receive.ReceiveGeneration;
 public void AdmitJoin(NewMotionReceiveLease receive,string? echo,long serverConnection)
 {
  if(!Matches(receive))throw new InvalidDataException("ordinary_motion_join_receive");
  if(joined)throw new InvalidDataException("ordinary_motion_join_duplicate");
  if(requested?echo!=NewConfiguredOrdinaryMotionTransport.Mode||serverConnection<1:echo is not null)throw new InvalidDataException("ordinary_motion_join_echo");
  joined=true;Negotiated=requested;serverGeneration=requested?serverConnection:0;
 }
 public NewConfiguredMotionOwner? BindEntry(NewMotionReceiveLease receive,uint map,long epoch,long worldRevision,object target,bool fullAcknowledged,bool alive)
 {
  if(!Matches(receive)||!Negotiated||!fullAcknowledged||!alive)return null;
  if(target is null||map is 0 or >65535||epoch<1||worldRevision<1)throw new InvalidDataException("ordinary_motion_entry_shape");
  var next=new NewConfiguredMotionOwner(serverGeneration,map,epoch);
  if(owner==next)
  {
   if(entryRetired||!ReferenceEquals(actor,target))throw new InvalidDataException("ordinary_motion_entry_rebind");
   if(worldRevision<revision)throw new InvalidDataException("ordinary_motion_entry_revision");revision=worldRevision;return null;
  }
  if(owner is{} old&&epoch<=old.MapEpoch)throw new InvalidDataException("ordinary_motion_entry_epoch");
  owner=next;revision=worldRevision;actor=target;entryRetired=false;return next;
 }
 public NewMotionDispatch Decode(NewMotionReceiveLease receive,ReadOnlyMemory<byte> bytes,out NewConfiguredMotionLifecycle? frame)
 {
  frame=null;if(!Matches(receive))return NewMotionDispatch.StaleReceive; // Before touching attacker/stale payload.
  if(!Negotiated)throw new InvalidDataException("ordinary_motion_not_negotiated");
  if(entryRetired||owner is null||actor is null)return NewMotionDispatch.EntryUnavailable;
  var parsed=NewConfiguredOrdinaryMotionTransport.Decode(bytes);
  if(parsed.Owner!=owner||parsed.WorldRevision!=revision)return NewMotionDispatch.StaleScope;
  frame=parsed;return NewMotionDispatch.Frame;
 }
 public void RetireEntry(){entryRetired=true;actor=null;}
 public void RetireSession(){lease=null;requested=joined=Negotiated=false;entryRetired=true;serverGeneration=revision=0;actor=null;owner=null;}
}
