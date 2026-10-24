using System.Text.Json;using System.Security.Cryptography;using Jianxia2.BusinessHost;using Jianxia2.Shared;using Jianxia2.Shared.SourceWorld;using Jianxia2.Shared.SourceVisuals;using Jianxia2.Client.Networking.MobileBootstrap;using Jianxia2.Client.Networking.OrdinaryObjects;
if(args.Length!=7)throw new ArgumentException("launch maps nav25 nav8 bootstrap-projection business-data fresh-save");
if(Directory.Exists(args[6]))throw new IOException("fresh save required");
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}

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
 byte[] shopBytes=SourceFixedShopPreviewWire.Encode(startup.ShopPreview!.PublicContract);var shopConfig=new MobileFixedShopPreviewConfiguration(shopBytes,Convert.ToHexString(SHA256.HashData(shopBytes)).ToLowerInvariant(),fixedConfig.Identity);
 using var client=new MobileBootstrapClient(fixedShopPreviewConfiguration:shopConfig,monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,fixedTextPreviewConfiguration:textConfig);
 var pair=BoundedDuplex.Pair();Task run=host.AttachOwnedStreamAsync(pair.A);client.AttachOwnedStream(pair.B);
 void PumpUntil(Func<bool> done,string name){long until=Environment.TickCount64+20000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(name+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure);if(Environment.TickCount64>until)throw new Exception("timeout:"+name+":"+client.Phase+":"+client.Failure);Thread.Sleep(2);}}
 T Call<T>(ushort op,Versioned request){string id=client.SendControl(op,request);MobileControlReply? found=null;PumpUntil(()=>{while(client.ControlReplies.TryDequeue(out var reply)){if(reply.RequestId==id){found=reply;return true;}}return false;},"control "+op);return (T)(object)found!.Value;}
 var credentials=new AuthRequest{Username="text"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
 var registered=Call<AuthResult>(Op.AuthRegister,credentials);Check(registered.Success&&client.SourceWorldAccepted&&client.SourceFixedAccepted,"facade real registration and dual source negotiation");
 var catalog=Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());Check(catalog.Enabled&&catalog.CanCreate,"facade real creation catalog");var choice=catalog.Choices.First();
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原文预览",AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=catalog.PolicyId,PolicyVersion=catalog.PolicyVersion});Check(created.Accepted&&created.Saved,"facade real fresh character creation");
 var selection=Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId});Check(selection.Success,"facade real selection");PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"facade actual ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true&&client.FixedShopPreview?.Accepted==true,"committed dual rosters and text capability");
 Check(client.SourceFixedRoster!.Entries.Count()==38,"actual 38 fixed runtime roster consumers");
 var guard=client.SourceFixedRoster.Entries.First(e=>e.Instance.OriginIdentitySha256==startup.ShopPreview!.PublicContract.Capabilities.Single(c=>c.SaleArgument==30).OriginIdentitySha256);
 PumpUntil(()=>client.OrdinaryScope?.Registry.FindController(guard.Guid) is {Alive:true},"guard actual 82 snapshot");
 Check(client.TryOpenFixedShopPreview(client.OrdinaryScope!.Registry.FindController(guard.Guid)!),"facade opens actual known target");PumpUntil(()=>client.FixedShopPreview?.Pending==false,"text response");Check(client.FixedShopPreview!.Status=="target_or_contact_unavailable"&&client.FixedShopPreview.Page is null,"real far contact refused");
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
 Check(client.TryOpenFixedShopPreview(client.OrdinaryScope!.Registry.FindController(guard.Guid)!),"near target open queued through facade");
 PumpUntil(()=>client.FixedShopPreview?.Pending==false,"near text response");
 var position=host.MobileLastMetricHeartbeatResult!.Snapshot.State.Position;
 double dx=position.X-guard.Instance.X,dz=position.Z-guard.Instance.Z;
 Check(dx*dx+dz*dz<=4&&!host.MobileLastMetricHeartbeatResult.Snapshot.State.Moving,"real authoritative shop contact position and idle");
 var page=client.FixedShopPreview!.Page;
 Check(page is {PageIndex:0,TotalOffers:24,CanTransact:false}&&page.Offers.Count==SourceFixedShopPreviewWire.OffersPerPage,"near shared pharmacy opens first read-only page");
 var slots=page!.Offers.Select(o=>o.SourceSlot).ToList();
 Check(!client.TryPageFixedShopPreview(1,new object()),"wrong UI owner cannot page");
 Check(client.TryPageFixedShopPreview(1,page.ViewIdentity),"current UI owner queues page two");
 PumpUntil(()=>client.FixedShopPreview?.Pending==false,"shop second page");
 var second=client.FixedShopPreview!.Page;
 Check(second is {PageIndex:1,TotalOffers:24,CanTransact:false}&&second.MenuToken==page.MenuToken,"same authenticated menu returns second read-only page");
 slots.AddRange(second!.Offers.Select(o=>o.SourceSlot));
 Check(slots.Count==24&&slots.Distinct().Count()==24,"all 24 source offers consumed without duplicates");
 client.CloseFixedShopPreview(second.ViewIdentity);
 Check(client.FixedShopPreview.Page is null,"current UI close retires page");
 client.Disconnect();long until=Environment.TickCount64+5000;while(!run.IsCompleted&&Environment.TickCount64<until){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}run.GetAwaiter().GetResult();
 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,farRejected=true,nearValidAccepted=true,actualHostAndFacade=true,listenerOpened=false,guiRun=false}));
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
