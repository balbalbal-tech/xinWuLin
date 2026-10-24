using System.Text.Json;using System.Security.Cryptography;using Jianxia2.BusinessHost;using Jianxia2.Shared;using Jianxia2.Shared.SourceWorld;using Jianxia2.Shared.SourceVisuals;using Jianxia2.Client.Networking.MobileBootstrap;using Jianxia2.Client.Networking.OrdinaryObjects;
if(args.Length is not(7 or 8))throw new ArgumentException("launch maps nav25 nav8 bootstrap-projection business-data fresh-save");
if(Directory.Exists(args[6]))throw new IOException("fresh save required");
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
LifecycleChecks.Facade(Check);LifecycleChecks.LateRead(Check);if(args.Length==8&&args[7]=="--once-localhost-zero")LifecycleChecks.LateConnect(Check);
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);var launch=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(File.ReadAllBytes(args[0]),json)!;var startup=SourceWorldStartup.Load(args[0],args[1],args[2]);
string[] flags=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",args[4],"--mobile-source-world-config",args[0],"--business-data",args[5],"--maps",args[1],"--data-dir",args[6],"--adventure-navigation",args[2],"--mobile-navigation",args[3],"--mobile-map","25"];
var options=MobileBootstrapLaunch.Parse(flags)!;
var clock=new TestClock();using var initialization=BusinessServer.CreateUninitialized(new(args[5],args[6],args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:options),clock);
var host=initialization.Initialize();
try
{
 host.InitializeMobileCoreForOfflineTransportTest();Check(host.Port==0,"offline Core Init without listener");
 try{host.InitializeMobileCoreForOfflineTransportTest();throw new Exception("duplicate core init");}catch(InvalidOperationException){checks++;}
 try{host.StartAsync().GetAwaiter().GetResult();throw new Exception("offline listener started");}catch(InvalidOperationException){Check(host.Port==0,"offline profile cannot start TCP listener");}
 var fixedInput=launch.FixedPopulation!;var fixedCatalog=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(fixedInput.VisualCatalogPath),File.ReadAllBytes(fixedInput.VisualEvidencePath),fixedInput.VisualEvidenceSha256);
 var fixedConfig=new SourceFixedClientConfiguration(startup.FixedPublicContract!,fixedCatalog);
 var dynamicCatalog=SourceVisualCatalog.LoadForFixedWorldV2(File.ReadAllBytes(launch.VisualCatalogPath),File.ReadAllBytes(launch.VisualEvidencePath),launch.VisualEvidenceSha256!);
 var dynamicConfig=new SourceNpcClientConfiguration(startup.PublicContract,dynamicCatalog,fixedConfig);
 byte[] textBytes=SourceFixedTextPreviewWire.Encode(startup.TextPreview!.PublicContract);var textConfig=new MobileFixedTextPreviewConfiguration(textBytes,Convert.ToHexString(SHA256.HashData(textBytes)).ToLowerInvariant(),fixedConfig.Identity);
 using var client=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,fixedTextPreviewConfiguration:textConfig);
 var pair=BoundedDuplex.Pair();var tap=new TextReplyTap(pair.A);Task run=host.AttachOwnedStreamAsync(tap);client.AttachOwnedStream(pair.B);
 void PumpUntil(Func<bool> done,string name){long until=Environment.TickCount64+20000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(name+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure);if(Environment.TickCount64>until)throw new Exception("timeout:"+name+":"+client.Phase+":"+client.Failure);Thread.Sleep(2);}}
 T Call<T>(ushort op,Versioned request){string id=client.SendControl(op,request);MobileControlReply? found=null;PumpUntil(()=>{while(client.ControlReplies.TryDequeue(out var reply)){if(reply.RequestId==id){found=reply;return true;}}return false;},"control "+op);return (T)(object)found!.Value;}
 var credentials=new AuthRequest{Username="text"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
 var registered=Call<AuthResult>(Op.AuthRegister,credentials);Check(registered.Success&&client.SourceWorldAccepted&&client.SourceFixedAccepted,"facade real registration and dual source negotiation");
 var catalog=Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());Check(catalog.Enabled&&catalog.CanCreate,"facade real creation catalog");var choice=catalog.Choices.First();
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原文预览",AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=catalog.PolicyId,PolicyVersion=catalog.PolicyVersion});Check(created.Accepted&&created.Saved,"facade real fresh character creation");
 var selection=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId});Check(selection.Success,"facade real selection");PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"facade actual ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true&&client.FixedTextPreview?.Accepted==true,"committed dual rosters and text capability");
 Check(client.SourceFixedRoster!.Entries.Count()==38,"actual 38 fixed runtime roster consumers");
 var guard=client.SourceFixedRoster.Entries.First(e=>e.Instance.OriginIdentitySha256==startup.TextPreview.PublicContract.Capabilities[0].OriginIdentitySha256);
 PumpUntil(()=>client.OrdinaryScope?.Registry.FindController(guard.Guid) is {Alive:true},"guard actual 82 snapshot");
 Check(client.TryOpenFixedTextPreview(client.OrdinaryScope!.Registry.FindController(guard.Guid)!),"facade opens actual known target");PumpUntil(()=>client.FixedTextPreview?.Pending==false,"text response");Check(client.FixedTextPreview!.Status=="target_or_contact_unavailable"&&client.FixedTextPreview.Page is null,"real far contact refused");
 void WalkToGuard()
 {
 var navigation=NavigationMesh.Load(args[2]);client.RepeatedPath!.SetNavigation(navigation);
 var origin=client.RepeatedPath.Motion.Position;var destination=new Vec3(guard.Instance.X,0,guard.Instance.Z);
 var route=navigation.FindPath(new(origin.X,0,origin.Z),destination)??throw new Exception("guard unreachable on actual navigation");
 Console.WriteLine($"ACTUAL_ROUTE {origin.X},{origin.Z} -> {destination.X},{destination.Z}; corners={route.Count}");
 foreach(var point in route)
 {
  Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual navigation segment queued");
  // A bounded render stall lets the authoritative transport consume 47 before local prediction advances.
  for(int receive=0;receive<12;receive++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}
  PumpUntil(()=>{client.AdvanceRepeated(.02);return client.RepeatedPath?.ActiveOperation is null;},"actual movement segment");
  for(int settle=0;settle<4;settle++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}
 }
 }
 WalkToGuard();
 Check(client.TryOpenFixedTextPreview(client.OrdinaryScope!.Registry.FindController(guard.Guid)!),"near target open queued through facade");
 PumpUntil(()=>client.FixedTextPreview?.Pending==false,"near text response");
 Console.WriteLine("NEAR_STATUS "+client.FixedTextPreview!.Status);
 Check(client.FixedTextPreview!.Page is { } page&&page.Body==startup.TextPreview.Body(guard.Instance.OriginIdentitySha256)&&!page.CanTransact&&!page.CanExecuteCallbacks,"real Host distance admission delivers pinned literal text to facade");
 var originalPage=client.FixedTextPreview.Page!;
 client.CloseFixedTextPreview(client.FixedTextPreview.Page!.ViewIdentity);Check(client.FixedTextPreview.Page is null,"real facade local close");

 SourceFixedTextPreviewScope CurrentScope()=>new(client.SourceFixedRoster!.WorldEpoch!,client.SourceFixedRoster.SelectionEpoch!.Value,client.SourceFixedRoster.Instance.Raw);
 SourceFixedTextPreviewTarget CurrentTarget()=>new(guard.Instance.RuntimeUid,guard.Instance.Generation,guard.Instance.OriginIdentitySha256);
 long sequence=1000;
 SourceFixedTextPreviewPage Raw(SourceFixedTextPreviewRequest request)
 {
  while(tap.Pages.TryDequeue(out _)){}client.Connection.SendPacketAsync(new(SourceFixedTextPreviewWire.Open,SourceFixedTextPreviewWire.Encode(request))).GetAwaiter().GetResult();
  SourceFixedTextPreviewPage? response=null;PumpUntil(()=>{while(tap.Pages.TryDequeue(out var value)){if(value.Sequence==request.Sequence){response=value;return true;}}return false;},"actual raw text response");return response!;
 }
 void Refused(SourceFixedTextPreviewRequest request,string name){var response=Raw(request);Check(response.Status=="refused"&&response.Body==""&&!response.CanTransact&&!response.CanExecuteCallbacks,name);}
 var valid=new SourceFixedTextPreviewRequest(textConfig.Identity,CurrentScope(),CurrentTarget(),sequence++,"");
 Refused(valid with{Sequence=sequence++,Identity=textConfig.Identity with{CatalogSha256=new string('0',64)}},"Host rejects mismatched catalog digest");
 Refused(valid with{Sequence=sequence++,Scope=valid.Scope with{WorldEpoch=Guid.NewGuid().ToString("N")}},"Host rejects wrong world epoch");
 Refused(valid with{Sequence=sequence++,Scope=valid.Scope with{SelectionEpoch=valid.Scope.SelectionEpoch+1}},"Host rejects wrong selection epoch");
 Refused(valid with{Sequence=sequence++,Scope=valid.Scope with{InstanceRaw=valid.Scope.InstanceRaw+1}},"Host rejects wrong instance");
 Refused(valid with{Sequence=sequence++,Target=valid.Target with{Generation=valid.Target.Generation+1}},"Host rejects wrong fixed generation");
 Refused(valid with{Sequence=sequence++,Target=valid.Target with{OriginIdentitySha256=new string('0',64)}},"Host rejects unknown origin");
 Refused(valid with{Sequence=sequence++,Target=valid.Target with{RuntimeUid=uint.MaxValue}},"Host rejects unknown runtime UID");
 Refused(valid with{Sequence=sequence++,MenuToken=originalPage.MenuToken},"Host closed menu token cannot reopen");
 var fresh=valid with{Sequence=sequence++};var refreshed=Raw(fresh);Check(refreshed.Status=="open"&&refreshed.Body==originalPage.Body,"real raw current request still admitted after refusals");
 Refused(fresh,"Host rejects replayed sequence");
 void DisconnectAndDrain(Task current)
 {
  client.Disconnect();long until=Environment.TickCount64+5000;while(!current.IsCompleted&&Environment.TickCount64<until){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}
  current.GetAwaiter().GetResult();Check(!client.Connection.Connected,"facade disconnect retires actual Host peer");
 }
 var retiredPage=refreshed;DisconnectAndDrain(run);
 var replacement=BoundedDuplex.Pair();tap=new TextReplyTap(replacement.A);run=host.AttachOwnedStreamAsync(tap);client.AttachOwnedStream(replacement.B);
 var login=Call<AuthResult>(Op.AuthLogin,credentials);Check(login.Success,"facade real login after prior owner retirement");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"facade reselects real saved test character");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"second load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"second real ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true&&client.FixedTextPreview?.Accepted==true,"second committed rosters");
 guard=client.SourceFixedRoster!.Entries.First(e=>e.Instance.OriginIdentitySha256==retiredPage.Target.OriginIdentitySha256);PumpUntil(()=>client.OrdinaryScope?.Registry.FindController(guard.Guid) is {Alive:true},"second guard actual82");WalkToGuard();
 Check(client.TryOpenFixedTextPreview(client.OrdinaryScope!.Registry.FindController(guard.Guid)!),"new lease opens actual target");PumpUntil(()=>client.FixedTextPreview?.Pending==false,"new lease text");
 var newPage=client.FixedTextPreview!.Page??throw new Exception("new lease page missing");Check(newPage.MenuToken!=retiredPage.MenuToken,"new owner receives distinct menu capability");
 valid=new(textConfig.Identity,CurrentScope(),CurrentTarget(),sequence++,newPage.MenuToken);
 Refused(valid with{Sequence=sequence++,MenuToken=retiredPage.MenuToken},"old owner token rejected despite real reauthentication");
 Check(Raw(valid with{Sequence=sequence++}).Status=="open","stale owner token cannot revoke current menu");DisconnectAndDrain(run);

 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,actualHostAndFacade=true,listenerOpened=false,guiRun=false}));
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}

LifecycleChecks.CoreFailure(new(args[5],args[6]+"-fault",args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:options),Check);
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,lifecycleFaultCases=true}));
