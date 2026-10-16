using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using System.Reflection;
using System.Collections;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;long clientMs=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>clientMs);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42 and56");}
var handles=new List<(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
host.BeforeMobilePlayerPublishForTest=(r,h)=>handles.Add((r,h));
void CloseActualPeer()
{
 object gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 lock(gate){var peers=(IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 foreach(object peer in peers.Values){var client=(System.Net.Sockets.TcpClient)peer.GetType().GetField("Client",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(peer)!;client.Client.Shutdown(System.Net.Sockets.SocketShutdown.Both);}}
}
try
{
 host.StartAsync().GetAwaiter().GetResult();var old=NewClient();Check(old.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");
 var auth=Call<AuthResult>(old,Op.AuthRegister,new AuthRequest{Username="r"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"register");
 var created=Call<AdventureCreateResult>(old,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="重连甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real creation");uint id=created.CharacterId;
 Check(Call<ActionResult>(old,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"first select");Ready(old);
 var oldScope=old.OrdinaryScope!;var oldPresentation=old.Presentation.Map!;var priorHandle=handles.Single();
 var state=new NewMobileReconnectState();state.RememberLogin(auth.Username,auth.Token);state.RememberCharacter(id);
 CloseActualPeer();Until(()=>old.Phase==MobileBootstrapPhase.Disconnected,"actual EOF");
 Check(state.Begin(clientMs,old.Failure),"production reason starts bounded recovery");Check(!state.StartDue(clientMs+499),"500ms boundary");
 Until(()=>!priorHandle.Registry.IsLive(priorHandle.Handle),"old lease retirement");
 Check(old.OrdinaryScope is null&&old.HeroGuid==default,"old scope retired");Check(!state.Begin(clientMs,old.Failure),"duplicate loss no extra attempt");
 clientMs+=500;Check(state.StartDue(clientMs),"reconnect now");var fresh=NewClient();Check(fresh.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"fresh socket");
 var resumed=Call<AuthResult>(fresh,Op.AuthResume,new ResumeRequest{Token=state.TicketForAuthentication});Check(resumed.Success,"real Host resume");
 Check(state.AcceptAuthentication(resumed.Username,resumed.Token,resumed.Characters.Any(c=>c.Id==id)),"same authenticated account and owned role");
 Check(fresh.Phase==MobileBootstrapPhase.Authenticated&&fresh.OrdinaryScope is null,"resume not old world");
 Check(Call<ActionResult>(fresh,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=state.CharacterId}).Success,"new selection");state.SelectionComplete();Ready(fresh);
 Check(handles.Count==2&&!ReferenceEquals(priorHandle.Handle,handles[1].Handle),"new server lease");
 Check(!ReferenceEquals(oldScope,fresh.OrdinaryScope)&&!ReferenceEquals(oldPresentation,fresh.Presentation.Map),"fresh client view identity");
 Check(fresh.HeroGuid==ObjGuid.Create(id,11),"same character stable GUID is not old scope");
 Check(!old.Connection.Connected&&!old.CompleteMapLoad(old.ScopeEpoch),"old facade cannot ready replacement");
 Check(fresh.ObservedOpcodes.Contains((ushort)1002)&&fresh.ObservedOpcodes.Contains((ushort)44)&&fresh.ObservedOpcodes.Contains((ushort)42),"resume and full new bootstrap received");
 Check(!fresh.ObservedOpcodes.Contains((ushort)23),"NEW mapping not fake original login wire");
 Check(Call<ActionResult>(fresh,Op.Logout,new EmptyRequest()).Success,"explicit Host logout");state.Clear();Check(!state.Begin(clientMs,"peer_closed"),"no automatic reconnect after logout");
 var denied=NewClient();Check(denied.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"after logout socket");
 var rejection=Call<AuthResult>(denied,Op.AuthResume,new ResumeRequest{Token=resumed.Token});Check(!rejection.Success&&denied.Phase==MobileBootstrapPhase.Connected,"revoked ticket denied without selection");
 Check(handles.Count==2,"no replayed select or created role after denial");
 var wrong=new NewMobileReconnectState();wrong.RememberLogin("different-account",auth.Token);wrong.RememberCharacter(id);wrong.Begin(0,"peer_closed");wrong.StartDue(500);
 Check(!wrong.AcceptAuthentication(auth.Username,auth.Token,true)&&!wrong.CanRetry,"wrong account clears capability");
 Console.WriteLine($"FINALPASS {checks} actual Host TCP plus production facade/state checks; Godot UI is separately tested");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
