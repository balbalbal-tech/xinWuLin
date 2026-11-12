global using System;
global using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static readonly List<string> Labels=new();
 static void Need(bool b){if(!b)throw new InvalidDataException("oracle_failed");}
 static void Check(string s){Labels.Add(s);Console.WriteLine("CHECK "+s);}
 static void Equal(NewConfiguredMotionLifecycle? actual,NewConfiguredMotionLifecycle expected)
 {
  Need(actual is not null);
  Need(actual!.Owner is not null&&actual.Owner.ConnectionGeneration==expected.Owner.ConnectionGeneration&&actual.Owner.MapId==expected.Owner.MapId&&actual.Owner.MapEpoch==expected.Owner.MapEpoch);
  Need(actual.WorldRevision==expected.WorldRevision&&actual.MotionSequence==expected.MotionSequence&&actual.CommandSequence==expected.CommandSequence&&actual.Phase==expected.Phase&&actual.X==expected.X&&actual.Z==expected.Z);
 }
 static int Main(string[] args)
 {
  Need(args.Length==1);
  object transport=new object(),actor=new object(); // Identity tokens, not real connection/actor.
  var lease=new NewMotionReceiveLease(transport,1,1);var c=new NewOrdinaryMotionWireClient();
  Need(c.Begin(true,lease)==NewConfiguredOrdinaryMotionTransport.Mode);
  c.AdmitJoin(lease,NewConfiguredOrdinaryMotionTransport.Mode,7); // Simulated local echo.
  var owner=new NewConfiguredMotionOwner(7,25,10);
  Need(c.BindEntry(lease,25,10,20,actor,true,true)==owner);
  var v20=new NewConfiguredMotionLifecycle(owner,20,3,2,NewConfiguredMotionPhase.Active,12.25,-4.5);
  var v21=v20 with {WorldRevision=21};
  var options=new JsonSerializerOptions(JsonSerializerDefaults.Web);
  byte[] b20=JsonSerializer.SerializeToUtf8Bytes(v20,options),b21=JsonSerializer.SerializeToUtf8Bytes(v21,options);
  string h20=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b20));
  Equal(NewConfiguredOrdinaryMotionTransport.Decode(b20),v20);Equal(NewConfiguredOrdinaryMotionTransport.Decode(b21),v21);
  Check("both_payloads_real_transport_complete_dto");
  void Frame(byte[] bytes,NewConfiguredMotionLifecycle value){Need(c.Decode(lease,bytes,out var frame)==NewMotionDispatch.Frame);Equal(frame,value);}
  void Stale20(){Need(c.Decode(lease,b20,out var frame)==NewMotionDispatch.StaleScope&&frame is null);Need(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(b20))==h20);}
  Frame(b20,v20);Check("revision20_current_frame_nonnull");
  Need(c.BindEntry(lease,25,10,21,actor,true,true) is null&&c.Owner==owner&&ReferenceEquals(c.Actor,actor));
  Check("same_owner_revision21_no_new_owner");
  Stale20();Check("same_revision20_bytes_stale_scope_null");
  Frame(b21,v21);Check("revision21_current_frame_nonnull");
  string error="";
  try{c.BindEntry(lease,25,10,19,actor,true,true);}catch(InvalidDataException e){Need(e.Message=="ordinary_motion_entry_revision");error=e.Message;}
  Need(error=="ordinary_motion_entry_revision"&&c.Owner==owner&&ReferenceEquals(c.Actor,actor));
  Check("regression19_exact_revision_error");
  Frame(b21,v21);Stale20();Check("rejection_preserves_revision21_gate");
  Need(Labels.Count==7);
  File.WriteAllText(args[0],JsonSerializer.Serialize(new {labels=Labels,errors=new[]{error},accepted=new[]{v20,v21},shared_mvid=typeof(NewConfiguredMotionOwner).Module.ModuleVersionId.ToString(),fixture_tokens="System.Object",simulated_echo=true,authentication_proven=false,network_used=false}));
  Console.WriteLine("PASS ordinary_revision_handoff 7 1");return 0;
 }
}
