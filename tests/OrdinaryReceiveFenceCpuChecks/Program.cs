global using System;
global using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static readonly List<string> Labels=new(); static readonly List<string> Errors=new();
 static void Require(bool b){if(!b)throw new Exception("oracle_failed");}
 static void Check(string s){Labels.Add(s);Console.WriteLine("CHECK "+s);}
 static void Reject(Action a,string message){try{a();}catch(InvalidDataException e){Require(e.Message==message);Errors.Add(message);return;}throw new Exception("expected_rejection_missing");}
 static int Main(string[] args)
 {
  Require(args.Length==1);
  // Ordinary object identity tokens, not connections, authentication, or actors.
  object transport=new object(), actor=new object();
  var lease=new NewMotionReceiveLease(transport,1,1);
  var c=new NewOrdinaryMotionWireClient();
  Require(c.Begin(true,lease)==NewConfiguredOrdinaryMotionTransport.Mode);
  c.AdmitJoin(lease,NewConfiguredOrdinaryMotionTransport.Mode,7); // Simulated echo only.
  var owner=c.BindEntry(lease,25,10,20,actor,true,true);
  Require(owner==new NewConfiguredMotionOwner(7,25,10)&&ReferenceEquals(c.Actor,actor));
  ReadOnlyMemory<byte> bad=ReadOnlyMemory<byte>.Empty;
  void BadCurrent(){Reject(()=>{c.Decode(lease,bad,out _);},"ordinary_motion_frame_budget");}
  void Dispatch(NewMotionReceiveLease l,NewMotionDispatch expected){Require(c.Decode(l,bad,out var frame)==expected&&frame is null);}
  BadCurrent();Check("current_bad_payload_reaches_decoder");
  Dispatch(new(new object(),1,1),NewMotionDispatch.StaleReceive);Check("stale_transport_before_payload");
  Dispatch(new(transport,2,1),NewMotionDispatch.StaleReceive);Check("stale_local_generation_before_payload");
  Dispatch(new(transport,1,2),NewMotionDispatch.StaleReceive);Check("stale_receive_generation_before_payload");
  Require(c.Owner==owner&&ReferenceEquals(c.Actor,actor));
  c.RetireEntry();Require(c.Owner is null&&c.Actor is null&&c.Negotiated);
  Dispatch(lease,NewMotionDispatch.EntryUnavailable);Check("retired_entry_before_payload");
  Reject(()=>c.BindEntry(lease,25,10,20,actor,true,true),"ordinary_motion_entry_rebind");
  Require(c.Owner is null&&c.Actor is null);Check("same_retired_epoch_rejected");
  Reject(()=>c.BindEntry(lease,25,9,20,actor,true,true),"ordinary_motion_entry_epoch");
  Require(c.Owner is null&&c.Actor is null);Check("older_retired_epoch_rejected");
  var next=c.BindEntry(lease,25,11,21,actor,true,true);
  Require(next==new NewConfiguredMotionOwner(7,25,11)&&c.Owner==next&&ReferenceEquals(c.Actor,actor));
  BadCurrent();Check("newer_epoch_restores_decoder");
  Reject(()=>c.BindEntry(lease,25,11,21,new object(),true,true),"ordinary_motion_entry_rebind");
  Require(c.Owner==next&&ReferenceEquals(c.Actor,actor));Check("different_actor_identity_rejected");
  c.RetireSession();Require(!c.Negotiated&&c.Owner is null&&c.Actor is null&&!c.Matches(lease));
  Dispatch(lease,NewMotionDispatch.StaleReceive);Check("session_retired_before_payload");
  Require(Labels.Count==10&&Errors.Count==5);
  File.WriteAllText(args[0],JsonSerializer.Serialize(new {labels=Labels,errors=Errors,shared_mvid=typeof(NewConfiguredMotionOwner).Module.ModuleVersionId.ToString(),fixture_tokens="System.Object",simulated_echo=true,authentication_proven=false,network_used=false}));
  Console.WriteLine("PASS ordinary_receive_fence 10 5");return 0;
 }
}
