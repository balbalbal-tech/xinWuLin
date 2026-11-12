using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;

// Runs ONLY as an independent native harness node, never as the Main scene.
// Actual Main is deliberately never added to a SceneTree: _Ready calls Connect.
public partial class MainLifecycleProbe : Node
{
 const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 int checks;readonly List<string> cases=[];
 static FieldInfo Field(object x,string n)=>x.GetType().GetField(n,F)??throw new Exception("field:"+n);
 static object? Get(object x,string n)=>Field(x,n).GetValue(x);
 static void Set(object x,string n,object? v)=>Field(x,n).SetValue(x,v);
 static object? Call(object x,string n,params object?[] args)
 {try{return (x.GetType().GetMethod(n,F)??throw new Exception("method:"+n)).Invoke(x,args);}catch(TargetInvocationException e){throw e.InnerException??e;}}
 static bool Prop(object x,string n)=>(bool)(x.GetType().GetProperty(n,F)!.GetValue(x)??false);
 void Need(bool b,string n){if(!b)throw new Exception(n);checks++;}
 void Done(string n){cases.Add(n);GD.Print(JsonSerializer.Serialize(new{kind="main_method_case",name=n,assertions=checks}));}
 static string H(char c)=>new(c,64);
 static NewDefault1267Negotiation N(string character,long generation)=>new(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,H('a'),H('b'),character,generation,21);
 void Admit(NewDefault1267ClientState s,NewDefault1267Negotiation n)
 {s.Admit(new(1,n.Mode,22,n.Profile,n.ManifestIdentity,n.BindingIdentity),new(n,"AwaitingRosterAck",null,null));s.Observe(new(n,"Ready",7,H('c')));Need(s.Open(100013548,true),"controlled_state_open");}
 public override void _Ready()
 {
  NewConfiguredWorldMain? m=null;var detached=new List<Node>();bool success=false;
  try
  {
   m=new NewConfiguredWorldMain();Need(!m.IsInsideTree(),"Main_not_in_tree");
   var connection=(GameConnection)Get(m,"connection")!;Need(!connection.Connected&&!connection.CaptureReceiveLease().CanDrain,"actual_transport_never_connected");
   // Actual closed providers, not copied IsOpen booleans. None enters a tree.
   foreach(string name in new[]{"worldMap","npcView","questClient","quest1202","guide1203","manualLevel"})
   {var node=(Node)Activator.CreateInstance(Field(m,name).FieldType,nonPublic:true)!;Set(m,name,node);detached.Add(node);}
   var s=(NewDefault1267ClientState)Get(m,"default1267State")!;
   Need(!Prop(m,"BasicAttackModalOpen")&&!Prop(m,"NpcApproachModalOpen"),"closed_actual_provider_baseline");
   var a=N("fixture-A",11);Admit(s,a);
   Need(Prop(m,"BasicAttackModalOpen")&&Prop(m,"NpcApproachModalOpen"),"real_Main_modal_properties");
   // Sentinel proves SourceHud's new leading modal gate, NOT a ready-world HUD test.
   Set(m,"connection",null);try{Need(!Prop(m,"SourceHudVisible"),"SourceHud_short_circuits_before_transport");}finally{Set(m,"connection",connection);}
   Done("modal_open_actual_Main_properties");
   var inspect=s.Request("Inspect")!;Need(inspect is not null,"inspect_created_no_send");
   Call(m,"CloseDefault1267");Need(!s.IsOpen&&ReferenceEquals(s.Pending?.Request,inspect),"Main_Close_preserves_pending");
   Call(m,"ClearDefault1267World");Need(ReferenceEquals(s.Pending?.Request,inspect)&&!s.Open(100013548,true),"Main_Clear_scope_preserves_flight");Done("close_clear_pending");
   Call(m,"RetireDefault1267Session");Need(s.Pending is null&&!s.IsOpen&&Get(m,"admittedDefault1267")is null,"Main_Retire_clears_owner");
   Admit(s,a);inspect=s.Request("Inspect")!;
   var reply=new NewDefault1267Reply(1,a.Mode,1267,a.ManifestIdentity,a.BindingIdentity,a.CharacterId,a.ConnectionGeneration,a.MapEpoch,inspect.RequestId,"Snapshot","fixture",7,H('c'),"NotAccepted",0,71,"",false,"",0,null);
   s.Receive(NewDefault1267ReplyCodec.Encode(reply,a,inspect.RequestId));var mutation=s.Request("BeginAccept")??throw new InvalidOperationException("mutation_prepared_no_wire");Need(true,"mutation_prepared_no_wire");
   s.SendFailed(mutation);Need(s.OutcomeUnknown,"actual_State_unknown");Call(m,"CloseDefault1267");Call(m,"ClearDefault1267World");Need(s.OutcomeUnknown,"Main_close_clear_do_not_unlock");
   Call(m,"RetireDefault1267Session");Admit(s,N("fixture-B",12));Need(!s.OutcomeUnknown&&s.Pending is null,"new_admission_clears_old_unknown");Done("unknown_and_new_State_admission");
   var method=m.GetType().GetMethod("ReceiveDefault1267OrOther",F)!;var leaseType=method.GetParameters()[0].ParameterType;
   var payload=new Packet(NewDefault1267Protocol.Response,new byte[]{0xff});
   var stale=Activator.CreateInstance(leaseType,new object[]{connection,-1,connection.CaptureReceiveLease().Generation})!;
   Call(m,"ReceiveDefault1267OrOther",stale,payload);Need(s.IsOpen,"stale_local_lease_ignored_before_decode");
   var alien=new GameConnection();try{var other=Activator.CreateInstance(leaseType,new object[]{alien,0,0})!;Call(m,"ReceiveDefault1267OrOther",other,payload);Need(s.IsOpen,"alien_transport_ignored");}finally{alien.Dispose();}
   Set(m,"gracefulExitStarted",true);var same=Activator.CreateInstance(leaseType,new object[]{connection,0,connection.CaptureReceiveLease().Generation})!;Call(m,"ReceiveDefault1267OrOther",same,payload);Need(s.IsOpen,"graceful_receive_fence");Set(m,"gracefulExitStarted",false);Done("actual_receive_negative_fences");
   Need(!m.IsInsideTree()&&!connection.Connected&&!connection.CaptureReceiveLease().CanDrain,"no_Main_Ready_or_transport");
   success=true;
  }
  catch(Exception e){GD.PrintErr("NPC1267_DETACHED_MAIN_METHOD_FAIL "+e);GetTree().Quit(1);}
  finally
  {
   try
   {
    if(m is not null){Need(!m.IsInsideTree(),"Main_still_detached_before_free");(Get(m,"connection")as GameConnection)?.Dispose();m.Free();Need(!GodotObject.IsInstanceValid(m),"Main_freed");}
    foreach(var n in detached){n.Free();Need(!GodotObject.IsInstanceValid(n),"provider_freed");}
   }
   catch(Exception e){success=false;GD.PrintErr("NPC1267_DETACHED_MAIN_CLEANUP_FAIL "+e);GetTree().Quit(1);}
  }
  if(success)
  {
   GD.Print(JsonSerializer.Serialize(new{kind="main_cleanup",mainFreed=true,providersFreed=detached.Count,transportDisposed=true,assertions=checks}));
   GD.Print(JsonSerializer.Serialize(new{kind="NPC1267_DETACHED_MAIN_METHOD_PASS",cases,assertions=checks,actualMainMethods=true,syntheticStateAdmission=true,MainReady=false,WorldStateDispatch=false,admitted63076=false,HostNetwork=false,actualHudPresentation=false}));GetTree().Quit(0);
  }
 }
}
