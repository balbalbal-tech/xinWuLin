using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long ms=0;int checks=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNpcDialogue:true,monotonicMilliseconds:()=>ms);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableNpcDialogueTest:true)),clock);
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
T Wait<T>(string id)where T:Versioned{T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
T Call<T>(ushort op,Versioned r)where T:Versioned=>Wait<T>(client.SendControl(op,r));
void Ready(uint id){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"ready NPC82");}
void FreshRequest(){Check(client.TryRequestNpcMain(out var sn),"new241 admitted after successful lifecycle ACK");Until(()=>client.NpcDialogue.CompletedSequence==sn,"new41");Check(client.NpcDialogue.Error==1&&client.NpcDialogue.Text=="mobile_dialogue_out_of_range","actual fresh241 explicit source admission response");}
await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
var credentials=new AuthRequest{Username="fence"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
var auth=Call<AuthResult>(Op.AuthRegister,credentials);Check(auth.Success,"real auth");
var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="屏障甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(role.Accepted&&role.Saved,"real role");Ready(role.CharacterId);
foreach(bool resume in new[]{true,false})
{
 var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int once=0;
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op==41&&Interlocked.Exchange(ref once,1)==0){blocked.TrySetResult();return release.Task.WaitAsync(ct);}return Task.CompletedTask;};
 try{
  int before41=client.ObservedOpcodes.Count(x=>x==41);
  Check(client.TryRequestNpcMain(out var oldSn),"old241 admitted");Until(()=>blocked.Task.IsCompleted,"old41 at real writer barrier");
  ms+=5001;client.Pump();Check(!client.NpcDialogue.Pending&&!client.TryRequestNpcMain(out _),"timeout alone keeps old completion fence");
  ushort operation=resume?Op.Logout:Op.CharacterLeave;bool handled=false;host.BeforeHandle=p=>{if(p.Opcode==operation)handled=true;};
  string id=client.SendControl(operation,new EmptyRequest());
  Check(!client.TryRequestNpcMain(out _),"request initiation does not release fence");
  Until(()=>handled,"real lifecycle handler retires old authority");
  Check(client.ObservedOpcodes.Count(x=>x==41)==before41,"obsolete completion not delivered while writer held");
  release.TrySetResult();
  if(resume){
   Check(Wait<ActionResult>(id).Success,"successful Logout ACK permits actual same-socket login");
   Check(!Call<AuthResult>(Op.AuthLogin,credentials with {Password="wrong-password"}).Success,"failed actual AuthResult remains unsuccessful");
   auth=Call<AuthResult>(Op.AuthLogin,credentials);Check(auth.Success,"successful correlated AuthResult");
  }
  else Check(Wait<ActionResult>(id).Success,"successful correlated Leave ACK");
  Check(client.NpcDialogue.CompletedSequence is null&&!client.NpcDialogue.Active,"old dialogue remains retired after ACK");
  host.BeforeHandle=null;host.BeforeOutboundWriteForTest=null;Ready(role.CharacterId);FreshRequest();
 }finally{release.TrySetResult();host.BeforeHandle=null;host.BeforeOutboundWriteForTest=null;}
}
Console.WriteLine($"FINALPASS {checks} actual RPC41 AuthLogin/Leave retirement fence checks");
