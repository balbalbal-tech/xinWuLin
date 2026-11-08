using System.Text.Json;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Client.Business;
string root=args[0],baseRoot=args[1],scratch=Path.Combine(Path.GetTempPath(),"map518-startup-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);int checks=0;
void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
void Reject(Action a){bool caught=false;try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException){caught=true;}Check(caught,"must reject");}
try
{
 var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
 var c=original with{Maps=original.Maps.Where(m=>m.ClientMapId is 1 or 518).ToArray()};
 string cfg=Path.Combine(scratch,"maps.json"),selection=Path.Combine(root,"tests/Map518SourceContract/selection.json"),pop=Path.Combine(baseRoot,"config/new-configured-world/population.packed.v1.json"),maps=Path.Combine(scratch,"assets/maps");
 File.WriteAllBytes(cfg,JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json));
 byte[] nav=File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps/10001_wulingmeng/navigation.json.gz"));
 Directory.CreateDirectory(Path.Combine(maps,"10001_wulingmeng"));File.WriteAllBytes(Path.Combine(maps,"10001_wulingmeng/navigation.json.gz"),nav);
 string[] common={"--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",cfg,"--configured-world-population",pop};
 var client=common.Concat(new[]{"--configured-world-token-file",Path.Combine(scratch,"not-read-token")}).ToArray();
 var server=common.Concat(new[]{"--configured-world-assets",scratch,"--data-dir",Path.Combine(scratch,"not-created-save")}).ToArray();
 string[] Opt(string[] a)=>a.Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,selection}).ToArray();
 Check(NewConfiguredWorldClientOptions.Parse(client).SourceContracts is null,"client default");Check(NewConfiguredWorldEntry.Parse(server).SourceContracts is null,"server default");
 var launch=NewConfiguredWorldEntry.Parse(Opt(server));Check(launch.SourceContracts==selection,"server selected");
 int reads=0;var input=NewConfiguredWorldClientInputs.Load(Opt(client),(row,name)=>{Check(row.ClientMapId==1&&name=="navigation.json.gz","only native-ready snapshot");reads++;return nav;});
 var catalog=NewConfiguredWorldCatalog.LoadWithSourceContracts(launch.Configuration,Path.Combine(launch.Assets,"assets/maps"),launch.SourceContracts!);
 Check(reads==1&&input.Options.SourceContracts==selection,"real client explicit inputs");Check(input.CatalogSha256==catalog.IdentitySha256,"real client/server startup agreement");
 var legacy=NewConfiguredWorldClientInputs.Load(client,(_,_)=>throw new Exception("legacy must not read navigation"));Check(legacy.CatalogSha256==NewConfiguredWorldCatalog.Load(cfg,maps).IdentitySha256,"legacy startup preserved");Check(legacy.CatalogSha256!=input.CatalogSha256,"one-sided opt-in rejected by existing join equality");
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",input.CatalogSha256,"");
 var decoded=JsonSerializer.Deserialize<NewConfiguredWorldJoinRequest>(JsonSerializer.SerializeToUtf8Bytes(join,NewConfiguredWorldContract.Json),NewConfiguredWorldContract.Json)!;
 Check(decoded.CatalogSha256==catalog.IdentitySha256,"existing join field carries selected identity");
 Reject(()=>catalog.RequirePlayable(518));Check(!Directory.Exists(Path.Combine(scratch,"not-created-save")),"no store created");
 foreach(var a in new[]{client,server})
 {
  bool isClient=ReferenceEquals(a,client);void Parse(string[] x){if(isClient)NewConfiguredWorldClientOptions.Parse(x);else NewConfiguredWorldEntry.Parse(x);}
  Reject(()=>Parse(Opt(a).Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,selection}).ToArray()));
  Reject(()=>Parse(a.Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,"relative.json"}).ToArray()));
  Reject(()=>Parse(Opt(a).Concat(new[]{NewConfiguredNpcReadProtocol.SourceOption,Path.Combine(scratch,"npc.json")}).ToArray()));
 }
 // Loopback identity-gate probe. It intentionally does not authenticate or grant entry.
 using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(10));
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start(1);
 try
 {
  int port=((IPEndPoint)listener.LocalEndpoint).Port;
  var requests=new[]{join,join with{CatalogSha256=legacy.CatalogSha256},join with{CatalogSha256=new string('0',64)},join with{Version=2},join with{Profile="wrong"}};
  foreach(var request in requests)
  {
   var accepted=listener.AcceptTcpClientAsync(deadline.Token).AsTask();
   using var clientSocket=new TcpClient();await clientSocket.ConnectAsync(IPAddress.Loopback,port,deadline.Token);
   using var serverSocket=await accepted;
   await FrameCodec.WriteJsonAsync(clientSocket.GetStream(),NewConfiguredWorldContract.JoinRequest,request,deadline.Token);
   var packet=await FrameCodec.ReadAsync(serverSocket.GetStream(),deadline.Token);Check(packet?.Opcode==NewConfiguredWorldContract.JoinRequest,"real framed request");
   var remote=JsonSerializer.Deserialize<NewConfiguredWorldJoinRequest>(packet!.Payload,NewConfiguredWorldContract.Json)!;
   bool compatible=NewConfiguredWorldIdentityGate.MatchesRequest(remote,catalog.IdentitySha256);
   Check(compatible==(request==join),"actual production identity gate over TCP");
   Check(compatible==(remote.Version==1&&remote.Profile==NewConfiguredWorldContract.Profile&&remote.CatalogSha256==catalog.IdentitySha256),"legacy predicate equivalence");
   // Always deny: this probe has no authentication/save/session authority.
   await FrameCodec.WriteJsonAsync(serverSocket.GetStream(),NewConfiguredWorldContract.JoinResult,new NewConfiguredWorldJoinResult(false,compatible?"identity_only_no_authority":"profile_or_access_rejected",catalog.IdentitySha256,null),deadline.Token);
   var response=await FrameCodec.ReadAsync(clientSocket.GetStream(),deadline.Token);Check(response?.Opcode==NewConfiguredWorldContract.JoinResult,"real framed result");
   var result=JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(response!.Payload,NewConfiguredWorldContract.Json)!;
   Check(!NewConfiguredWorldIdentityGate.MatchesResult(result,input.CatalogSha256),"identity success alone cannot mount");
  }
 }
 finally{listener.Stop();}
 var fixtureResult=new NewConfiguredWorldJoinResult(true,"fixture-only",input.CatalogSha256,catalog.Entry(1));
 Check(NewConfiguredWorldIdentityGate.MatchesResult(fixtureResult,input.CatalogSha256),"legacy valid result predicate");
 Check(!NewConfiguredWorldIdentityGate.MatchesResult(fixtureResult with{Accepted=false},input.CatalogSha256),"denied result");
 Check(!NewConfiguredWorldIdentityGate.MatchesResult(fixtureResult with{Position=null},input.CatalogSha256),"missing position");
 Check(!NewConfiguredWorldIdentityGate.MatchesResult(fixtureResult with{CatalogSha256=legacy.CatalogSha256},input.CatalogSha256),"wrong server identity");
 Check(!Directory.Exists(Path.Combine(scratch,"not-created-save")),"TCP probe creates no save");
 // Actual native store/travel source closure. Only fresh test data, never a player save.
 string storeRoot=Path.Combine(scratch,"native-store");string ownedToken;
 NewConfiguredWorldPosition committed;
 using(var store=new NewConfiguredWorldSave(storeRoot,catalog,1))
 {
  ownedToken=store.AccessToken;
  Check(store.Authorize(ownedToken),"native generated credential authenticates");
  Check(!store.Authorize("")&&!store.Authorize(new string('x',64)),"wrong native credentials denied");
  Check(store.Position.ClientMapId==1&&store.Position.RuntimeMapId==1000001,"native existing map admission");
  committed=store.Position with{Revision=store.Position.Revision+1};store.Commit(committed);
  Check(store.Position==committed,"actual native commit");
  var before=File.ReadAllBytes(Path.Combine(storeRoot,NewConfiguredWorldSave.StateFile));
  Reject(()=>store.Commit(committed with{ClientMapId=518,RuntimeMapId=1000518,MapEpoch=committed.MapEpoch+1,Revision=committed.Revision+1,X=26.525400161743164,Z=35.26380157470703}));
  Check(before.SequenceEqual(File.ReadAllBytes(Path.Combine(storeRoot,NewConfiguredWorldSave.StateFile)))&&store.Position==committed,"disabled518 rejection preserves actual state");
  var travel=new NewConfiguredWorldTravel(catalog,new[]{new NewConfiguredPortal("NEW-fixture-closed518",1,1,0,"test only",committed.X,committed.Z,518,759,26.525400161743164,35.26380157470703,"NEW-test-only-not-original-portal")},includeNewWorldGuides:false);
  Check(travel.Portals.Count==1&&!travel.Portals[0].Available,"actual travel cannot expose disabled518");
  bool blocked=false;try{travel.Prepare(committed,"NEW-fixture-closed518",committed.MapEpoch,committed.Revision);}catch(InvalidOperationException e){blocked=e.Message=="configured_world_travel_portal_unavailable";}Check(blocked,"actual travel proposal denied");
 }
 var protectedFiles=new[]{NewConfiguredWorldSave.Marker,NewConfiguredWorldSave.StateFile,NewConfiguredWorldSave.TokenFile}.ToDictionary(name=>name,name=>File.ReadAllBytes(Path.Combine(storeRoot,name)));
 var legacyCatalog=NewConfiguredWorldCatalog.Load(cfg,maps);
 Reject(()=>{using var wrong=new NewConfiguredWorldSave(storeRoot,legacyCatalog,1);});
 Check(protectedFiles.All(pair=>pair.Value.SequenceEqual(File.ReadAllBytes(Path.Combine(storeRoot,pair.Key)))),"legacy identity cannot rewrite selected store or credential");
 using(var cold=new NewConfiguredWorldSave(storeRoot,NewConfiguredWorldCatalog.LoadWithSourceContracts(cfg,maps,selection),1))
 {
  Check(cold.Position==committed,"actual cold state matches");
  Check(cold.Authorize(ownedToken)&&cold.AccessToken==ownedToken,"native cold credential remains valid");
 }
 Check(protectedFiles.All(pair=>pair.Value.SequenceEqual(File.ReadAllBytes(Path.Combine(storeRoot,pair.Key)))),"cold open is byte preserving");
 if(args.Length>2&&args[2].Length>0)
 {
  if(!Path.IsPathFullyQualified(args[2]))throw new Exception("receipt path must be absolute");
  using var receipt=new FileStream(args[2],FileMode.CreateNew,FileAccess.Write,FileShare.None);
  JsonSerializer.Serialize(receipt,new{catalogIdentity=input.CatalogSha256,legacyIdentity=legacy.CatalogSha256,populationIdentity=input.Population.IdentitySha256,configurationSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(cfg))).ToLowerInvariant(),navigationIdentity=input.NavigationIdentities[1],clientInputSourceSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Path.Combine(root,"client/Business/New_ConfiguredWorldClientInputs.cs")))).ToLowerInvariant()});
 }
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_NATIVE_SAVE_AUTH_COLD_OPEN_CLOSED518",checks,catalogIdentity=catalog.IdentitySha256,playableMaps=catalog.PlayableMaps.Select(x=>x.ClientMapId),mapOpened=false}));
}
finally{Directory.Delete(scratch,true);}
