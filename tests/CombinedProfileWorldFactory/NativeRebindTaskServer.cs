using System.Net;using System.Net.Sockets;using System.Net.Security;using System.Security.Cryptography;using System.Security.Cryptography.X509Certificates;using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.ConfiguredWorld;using Jianxia2.BusinessHost.SourceItems;using G=XinWuLin.GenericNewQuest;
internal static class NativeRebindTaskServer
{
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 internal static async Task Run(string repo,string baseline,string fresh,string maps,string portFile,int expectedFrames=3)
 {
  if(Directory.Exists(fresh)||File.Exists(portFile))throw new IOException("fresh_fixture");Directory.CreateDirectory(fresh);
  string config=Path.Combine(baseline,"config/new-configured-world");var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(baseline,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  string reviewed=Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json");var binding=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(reviewed),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));
  var factory=new NewRebindCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,reviewed);
  using var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"directory"),factory,new string('a',64)); // Disposable test-only credential.
  using var rsa=RSA.Create(2048);var request=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);using var cert=request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddMinutes(5));using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(70));
  using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();File.WriteAllText(portFile+".ready",JsonSerializer.Serialize(new{Port=((IPEndPoint)listener.LocalEndpoint).Port,Pin=Convert.ToHexString(cert.GetCertHash(HashAlgorithmName.SHA256)),Factory=factory.Identity,Map=RebindTaskSelectedMapJoin.IdentitySha256,Task=NewRebindGuideFrameRoute.Identity(binding)}));File.Move(portFile+".ready",portFile);
  using var socket=await listener.AcceptTcpClientAsync(stop.Token);listener.Stop();using var tls=new SslStream(socket.GetStream(),false);await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=cert},stop.Token);
  using var selected=await NewRebindTaskTlsSelection.AcceptAsync(tls,directory,factory,stop.Token)??throw new Exception("selection");var save=selected.Game.WorldSave;
  using var joined=await RebindTaskSelectedMapJoin.AcceptAsync(tls,selected,catalog,population,stop.Token)??throw new Exception("join");var before=save.Aggregate.Read();var bytes=save.Aggregate.ReadCommittedBytes();
  using var channel=await joined.AcceptTaskChannelAsync(catalog,binding,new Clock(),stop.Token);int frames=0;while(await channel.ProcessNextAsync(stop.Token)){if(++frames>8)throw new Exception("frame_budget");if(!save.Aggregate.ReadCommittedBytes().SequenceEqual(bytes)||save.Aggregate.Read().AggregateSha256!=before.AggregateSha256)throw new Exception("read_mutated_root");}
  if(frames!=expectedFrames)throw new Exception("readonly_ui_mutated_root_or_frame_count");Console.WriteLine($"PASS {frames} actual UI readonly/rejected/cancel frames preserve exact Store root and bytes");
  selected.Dispose();using var cold=factory.Open(Path.Combine(fresh,"directory","characters",directory.List(directory.Authenticate(new string('a',64))).Rows.Single().SlotId),factory.CreatePolicy("任务控件",3));if(!cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(bytes))throw new Exception("cold_changed");Console.WriteLine("PASS actual UI read cold root unchanged");
 }
}
