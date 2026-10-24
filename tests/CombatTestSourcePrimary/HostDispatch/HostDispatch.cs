using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
internal sealed class HostDispatch
{
 const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
 internal BusinessServer Host {get;}
 internal object Peer {get;}
 internal CombatTestService Service {get;}
 internal AdventureMovementService Movement {get;}
 internal string Session=>Movement.State(1,1)!.Session;
 internal List<byte[]> Frames {get;}=[];
 internal static void Set(object o,string n,object? v)=>o.GetType().GetField(n,F)!.SetValue(o,v);
 internal static object? Get(object o,string n)=>o.GetType().GetField(n,F)!.GetValue(o);
 internal static object? Call(object o,string n,params object?[] a){try{return o.GetType().GetMethod(n,F)!.Invoke(o,a);}catch(TargetInvocationException e){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException!).Throw();throw;}}
 static object Empty(Type t)
 {
  var o=RuntimeHelpers.GetUninitializedObject(t);
  foreach(var f in t.GetFields(F))
  {
   var ft=f.FieldType;
   if(ft==typeof(object))f.SetValue(o,new object());
   else if(ft==typeof(CancellationTokenSource))f.SetValue(o,new CancellationTokenSource());
   else if(ft==typeof(string))f.SetValue(o,"");
   else if(ft.IsGenericType && (ft.GetGenericTypeDefinition()==typeof(Dictionary<,>)||ft.GetGenericTypeDefinition()==typeof(HashSet<>)||ft.GetGenericTypeDefinition()==typeof(List<>)||ft.GetGenericTypeDefinition()==typeof(LinkedList<>)))f.SetValue(o,Activator.CreateInstance(ft));
   else if(ft.IsGenericType && ft.GetGenericTypeDefinition()==typeof(Channel<>))f.SetValue(o,typeof(Channel).GetMethods().Single(x=>x.Name=="CreateBounded"&&x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(int)).MakeGenericMethod(ft.GenericTypeArguments).Invoke(null,[128]));
   else if(ft==typeof(Func<bool>))f.SetValue(o,(Func<bool>)(()=>false));
   else if(ft==typeof(Func<long>))f.SetValue(o,(Func<long>)(()=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
  }
  return o;
 }
 internal HostDispatch(Fixture f,string root)
 {
  Host=(BusinessServer)Empty(typeof(BusinessServer));Set(Host,"_store",f.Store);Set(Host,"_time",f.Clock);
  var npcField=typeof(BusinessServer).GetField("_npc",F)!;var npc=Empty(npcField.FieldType);Set(npc,"_state",f.Store.State.Gameplay);Set(Host,"_npc",npc);
  Set(Host,"_worlds",Activator.CreateInstance(typeof(Jianxia2.BusinessScripts.TransferWorldCatalog),true));
  var navigation=AdventureNavigation.Load(Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"));
  Set(Host,"_adventureNavigation",navigation);Set(Host,"_adventureMaps",QaEnvironment.Maps);
  if(!AdventureNavigation.TryQuantize(76,79,out var point))throw new Exception("npc quantize");
  Movement=new(f.Store.State,navigation,f.Store.Save,_=>null,f.Clock,QaEnvironment.Maps);Set(Host,"_adventureMovement",Movement);Movement.Bind(1,1);
  var initial=Movement.State(1,1)!;var moved=Movement.Move(1,1,new(){CharacterId=1,CharacterGeneration=1,Session=initial.Session,Sequence=initial.LastSequence+1,PolicyId=initial.PolicyId,PolicyVersion=initial.PolicyVersion,TargetX=76,TargetZ=79});
  if(!moved.Accepted)throw new Exception("initial move "+moved.Code);
  for(int i=0;i<1000&&Movement.State(1,1)!.Moving;i++){f.Clock.Advance(100);Movement.Tick(new HashSet<uint>{1});}
  if(!Movement.Checkpoint()||Movement.State(1,1)!.Moving)throw new Exception("NPC approach checkpoint");
  Peer=Empty(typeof(BusinessServer).GetNestedType("Peer",BindingFlags.NonPublic)!);Set(Peer,"Id",1L);Set(Peer,"Account","testowner");Set(Peer,"TokenHash","fixture-ticket");Set(Peer,"Character",(uint?)1);Set(Peer,"Capture",Frames);Set(Peer,"Quest283PublicationFrames",null);
  ((IDictionary)Get(Host,"_peers")!).Add(1L,Peer);((IDictionary)Get(Host,"_selected")!).Add((uint)1,1L);
  var ticket=Activator.CreateInstance(typeof(BusinessServer).GetNestedType("Ticket",BindingFlags.NonPublic)!,F,null,["testowner",long.MaxValue],null)!;((IDictionary)Get(Host,"_tickets")!).Add("fixture-ticket",ticket);
  Service=new(f.Store,true,(c,m)=>(string?)Call(Host,"CombatTestAuthority",c,m),c=>(string?)Call(Host,"CombatTestContact",c),()=>(bool)Call(Host,"TravelSourcesSaved")!,f.Clock);QaEnvironment.HookService(Service,f.Rules,f.Clock);Set(Host,"_combatTest",Service);Service.DecorateSkill=(state,id,view)=>BusinessServer.DecorateCombatTestSkill(state,id,view,f.Rules);
  // Invoke the real initializer without constructing/listening on a server. Reuse
  // its actual publication decorator, not a hand-authored field menu in this fixture.
  Set(Host,"_combatTestMap",QaEnvironment.Catalog);
  Call(Host,"InitializeCombatTest",new BusinessServerOptions("","","",CombatTestEnabled:true,CombatTestItemRoot:QaEnvironment.ItemsRoot));
  var initialized=(CombatTestService)Get(Host,"_combatTest")!;
  Service.DecorateState=initialized.DecorateState;Service.SourcePrimaryAdmission=initialized.SourcePrimaryAdmission;
  Set(Host,"_combatTest",Service);

 }
 internal string? Authority()=> (string?)Call(Host,"CombatTestAuthority",new CombatTestCaller(1,1,"testowner",1),true);
 internal CombatTestReply Send(ushort op,Versioned request)
 {
  Set(Peer,"_queuedBytes",0);
  var outField=Peer.GetType().GetField("_out",F)!;outField.SetValue(Peer,typeof(Channel).GetMethods().Single(x=>x.Name=="CreateBounded"&&x.GetParameters().Length==1&&x.GetParameters()[0].ParameterType==typeof(int)).MakeGenericMethod(outField.FieldType.GenericTypeArguments).Invoke(null,[128]));
  Frames.Clear();Call(Host,"HandleCombatTest",Peer,new Packet(op,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),WireJson.Options)),request.RequestId);
  if(Frames.Count!=1)throw new Exception("expected one frame got "+Frames.Count);
  var reviewPacket=new Packet(CombatTestOp.Reply,Frames[0].AsSpan(4).ToArray());
  var reviewRaw=WireJson.Decode<CombatTestReply>(Frames[0].AsSpan(4));
  if(reviewRaw.Accepted)
  {
   if(!Jianxia2.Client.Business.CombatTestEnvelope.TryReply(reviewPacket,out _))throw new Exception("review client full envelope rejected accepted Host reply "+op);
   Console.WriteLine("REVIEW_ACCEPTED_ENVELOPE_PASS "+op);
  }
  else Console.WriteLine("REVIEW_DENIED_ENVELOPE_ADMISSION "+Jianxia2.Client.Business.CombatTestEnvelope.TryReply(reviewPacket,out _)+" "+reviewRaw.Code);
  return WireJson.Decode<CombatTestReply>(Frames[0].AsSpan(4));
 }
 internal CombatTestSkillSyncReply Skills(string requestId)
 {
  Frames.Clear();var q=new CombatTestSkillSyncRequest{RequestId=requestId,CatalogSha256=CombatTestCatalog.Sha256};
  Call(Host,"HandleCombatTest",Peer,new Packet(CombatTestSkillSyncOp.Query,WireJson.Encode(q)),q.RequestId);
  return WireJson.Decode<CombatTestSkillSyncReply>(Frames.Single().AsSpan(4));
 }
 internal void Ready()
 {
  var state=(FactionTravelState)Call(Host,"TravelState",Peer,(uint)1,"","")!;
  var q=new FactionTravelReadyRequest{RequestId="ready",Generation=state.Generation,MapLoadToken=state.MapLoadToken,MapEpoch=state.MapEpoch,MovementSession=state.MovementSession,GsMap=state.GsMap,ClientMap=state.ClientMap,ProfileId=state.ProfileId,ProfileRevision=state.ProfileRevision,ProfileSemanticSha256=state.ProfileSemanticSha256,NavigationSha256=state.NavigationSha256};
  Frames.Clear();Call(Host,"HandleFactionTravel",Peer,(uint)1,new Packet(FactionTravelOp.Ready,WireJson.Encode(q)),q.RequestId);
  var reply=WireJson.Decode<FactionTravelReply>(Frames.Single().AsSpan(4));if(!reply.Accepted)throw new Exception("real ready "+reply.Code);
 }

}
