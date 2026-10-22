using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
internal static class TaskFlowSafety
{
 internal static int Run(Func<MobileBootstrapClient> factory,AuthResult original,MobileTaskFlowExperienceDomain domain)
 {
  int checks=0;void Check(bool b,string text){if(!b)throw new Exception(text);checks++;Console.WriteLine("PASS "+text);}
  var t=typeof(MobileBootstrapClient);const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
  object? Call(MobileBootstrapClient c,string method,params object?[] args)=>t.GetMethod(method,flags)!.Invoke(c,args);
  object? Field(MobileBootstrapClient c,string name)=>t.GetField(name,flags)!.GetValue(c);
  void Reject(Action action,string label){try{action();throw new Exception("not rejected: "+label);}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){Check(true,label);}catch(InvalidDataException){Check(true,label);}}
  using var c=factory();
  var decision=Call(c,"PreflightTaskFlowAuthentication",original);
  Check(Field(c,"_taskFlowIdentity")is null&&Field(c,"_taskFlowDomain")is null,"client valid preflight has no field writes");
  Call(c,"CommitTaskFlowAuthentication",decision);
  var identity=Field(c,"_taskFlowIdentity");var priorDomain=Field(c,"_taskFlowDomain");
  var changed=original with{TaskFlowCatalogIdentity=new string('a',64),TaskFlowExperienceDomain=new(10,50)};
  _=Call(c,"PreflightTaskFlowAuthentication",changed);
  Check(Equals(identity,Field(c,"_taskFlowIdentity"))&&Equals(priorDomain,Field(c,"_taskFlowDomain")),"second accepted decision stays temporary");
  const string notificationError="mobile_task_notification_capability_unsupported";
  bool notificationRejected=false;
  try{Call(c,"PreflightAuthentication",changed with{TaskValueNotificationsAccepted=true});}
  catch(TargetInvocationException e)when(e.InnerException is InvalidDataException inner&&inner.Message==notificationError){notificationRejected=true;}
  Check(notificationRejected,"whole authentication preflight rejects exact unsupported notification domain");
  Check(Equals(identity,Field(c,"_taskFlowIdentity"))&&Equals(priorDomain,Field(c,"_taskFlowDomain")),"rejected pure preflight cannot commit changed task identity or domain");
  // Exercise the public receive loop over a real loopback connection. HandleControl
  // deliberately throws to Pump; a direct reflective call is not the failure boundary.
  using(var received=factory())
  {
   var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
   try
   {
    var accept=listener.AcceptTcpClientAsync();
    Check(received.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"task auth rejection uses real TCP client");
    using var peer=accept.GetAwaiter().GetResult();
    string request=received.SendControl(Op.AuthLogin,new AuthRequest{Username="task-auth-test",Password="test-only-password"});
    using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5));
    var outbound=FrameCodec.ReadAsync(peer.GetStream(),timeout.Token).GetAwaiter().GetResult();
    // This production profile sends one native clock ping from ConnectAsync,
    // before its JSON authentication request. Validate that exact preamble.
    if(outbound is{Opcode:3})
    {
     MobileWorldCodec.DecodePing(new Jianxia2.MobileWorldProtocol.Packet(outbound.Opcode,outbound.Payload));
     outbound=FrameCodec.ReadAsync(peer.GetStream(),timeout.Token).GetAwaiter().GetResult();
    }
    Check(outbound is{Opcode:Op.AuthLogin}&&outbound.Json<AuthRequest>() is{TaskFlowVersion:2} sent&&sent.RequestId==request,"real task auth request and correlation reach peer before invalid reply");
    Call(received,"CommitAuthentication",Call(received,"PreflightAuthentication",original));
    Check(received.AcceptedTaskFlowVersion==2&&original.TaskFlowCatalogIdentity is not null&&Equals(original.TaskFlowCatalogIdentity,Field(received,"_taskFlowIdentity"))&&Equals(domain,Field(received,"_taskFlowDomain")),"synthetic prior non-null task identity and domain initialized by production preflight/commit, not a prior TCP login");
    long generation=received.AuthenticationGeneration;
    FrameCodec.WriteJsonAsync(peer.GetStream(),Op.AuthResult,changed with{RequestId=request,TaskValueNotificationsAccepted=true}).GetAwaiter().GetResult();
    long until=Environment.TickCount64+5000;
    while(received.Phase!=MobileBootstrapPhase.Failed&&Environment.TickCount64<until){received.Pump();Thread.Sleep(2);}
    Check(received.Phase==MobileBootstrapPhase.Failed&&received.Failure==notificationError,"actual Pump rejects exact notification capability and enters Failed");
    var acceptedFields=t.GetFields(flags).Where(f=>f.FieldType==typeof(bool)&&f.Name.EndsWith("Accepted",StringComparison.Ordinal)&&f.Name is not("_selectionAccepted" or "_testSupplyAccepted" or "_preparationCombatAccepted"));
    Check(acceptedFields.All(f=>!(bool)f.GetValue(received)!)&&received.AcceptedTaskFlowVersion==0&&Field(received,"_taskFlowIdentity")is null&&Field(received,"_taskFlowDomain")is null&&Field(received,"_gsNpcHealthDomain")is null&&Field(received,"_configuredEquipmentView")is null&&(int)Field(received,"_rootMedicineVersion")! ==1,"actual Pump failure clears every authentication domain rather than retaining stale task authority");
    Check(received.ControlReplies.Count==0&&received.AuthenticationGeneration==generation,"failed task authentication publishes no success reply or authentication generation");
    received.Pump();Check(received.ControlReplies.Count==0&&received.AuthenticationGeneration==generation,"later Pump cannot republish failed task authentication");
   }
   finally{listener.Stop();}
  }
  Reject(()=>Call(c,"PreflightTaskFlowAuthentication",original with{TaskFlowVersionAccepted=0}),"v2 client rejects old version authentication");
  Reject(()=>Call(c,"PreflightTaskFlowAuthentication",original with{TaskFlowExperienceDomain=null}),"v2 client rejects missing source domain");
  Reject(()=>Call(c,"PreflightTaskFlowAuthentication",original with{TaskFlowExperienceDomain=new(0,30)}),"v2 client rejects invalid source domain");
  using var old=new MobileBootstrapClient();
  Reject(()=>Call(old,"PreflightTaskFlowAuthentication",new AuthResult{TaskFlowCatalogIdentity=new string('a',64),TaskFlowExperienceDomain=domain}),"v1 client rejects mixed v2 authentication fields");
  using var negotiated=factory();
  Call(negotiated,"CommitAuthentication",Call(negotiated,"PreflightAuthentication",original));
  Check(negotiated.AcceptedTaskFlowVersion==2&&Equals(original.TaskFlowExperienceDomain,negotiated.TaskFlowDomain),"reply-negative fixture has separate valid negotiated task authority");
  Call(negotiated,"ValidateTaskFlowReply",new StarterStoryReply{TaskFlowVersion=2,TaskFlowCatalogIdentity=original.TaskFlowCatalogIdentity});
  Check(true,"matching v2 reply is accepted before mixed-domain negative tests");
  Reject(()=>Call(negotiated,"ValidateTaskFlowReply",new StarterStoryReply()),"v2 client rejects late v1 task reply");
  Reject(()=>Call(negotiated,"ValidateTaskFlowReply",new StarterStoryReply{TaskFlowVersion=2,TaskFlowCatalogIdentity=new string('f',64)}),"v2 client rejects different catalog reply");
  Reject(()=>Call(old,"ValidateTaskFlowReply",new StarterStoryReply{TaskFlowVersion=2,TaskFlowCatalogIdentity=original.TaskFlowCatalogIdentity}),"v1 client rejects late v2 reply");
  Reject(()=>Call(old,"ValidateTaskFlowReply",new StarterStoryReply{TaskFlowCatalogIdentity=original.TaskFlowCatalogIdentity}),"v1 client rejects mixed v2 reply identity");
  var guid=ObjGuid.Create(1,1);var shape=AttributeCodec.GetShape(85,ObjectPropertyType.Hero);
  var initial=new long[shape.ValueCount];initial[3]=100;initial[4]=100;
  var state=new MobileAttributeState(new(Guid.NewGuid(),1,1,guid,new object()),ObjectPropertyType.Hero,initial,new int[38]);
  AttributeUpdate Update(ulong experience,bool pair=false){byte[] mask=new byte[shape.MaskBytes];mask[22/8]|=(byte)(1<<(22%8));if(pair)mask[0]|=8;return new(85,guid,ObjectPropertyType.Hero,pair?new[]{new AttributeValue(3,7),new AttributeValue(22,experience)}:new[]{new AttributeValue(22,experience)},mask);}
  Reject(()=>state.ApplyPlayerLimited(Update(20),allowGrowth:true),"unnegotiated v1 attributes retain EXP10 boundary");
  Reject(()=>state.ApplyPlayerLimited(Update((ulong)(domain.Maximum+1),true),allowGrowth:true,taskFlowDomain:domain),"source domain rejects over-budget EXP before any attribute mutation");
  Check(state.ReadRaw(3)==100&&state.ReadRaw(22)==0&&state.AppliedMessages==0,"mixed HP/EXP failure is atomic");
  Reject(()=>state.ApplyPlayerLimited(Update((ulong)(domain.Maximum+domain.Quantum)),allowGrowth:true,taskFlowDomain:domain),"source-derived total budget enforced");
  Reject(()=>state.ApplyPlayerLimited(Update(10),allowGrowth:true,taskFlowDomain:new(0,30)),"invalid negotiated domain does not weaken attribute validation");
  long accepted=Math.Min(37,domain.Maximum);state.ApplyPlayerLimited(Update((ulong)accepted),allowGrowth:true,taskFlowDomain:domain);
  Check(state.ReadRaw(22)==(ulong)accepted,"negotiated source balance accepted without fixed ID branch");
  return checks;
 }
}
