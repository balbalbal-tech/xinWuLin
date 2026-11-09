using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.SourceItems;

// Explicit single-session loopback listener. No certificate/account creation,
// protocol sniffing, automatic save bootstrap or default-port registration.
internal static class NewRebindUnifiedHostLaunch
{
 internal const string Option="--rebind-unified-host-config";
 internal const string Mode="NEW-rebind-unified-loopback-single-session-v1";
 internal sealed record Configuration(int Version,string Mode,string Deployment,string Catalog,string Assets,string Population,string QuestConfiguration,string NpcSource,string ReviewedSource,uint StartMap,[property:JsonRequired] NewConfiguredWorldNavigationUse NavigationUse,string CertificatePem,string PrivateKeyPem,int Port);
 internal static bool Requested(string[] args)=>args.Any(x=>x.StartsWith("--rebind-unified",StringComparison.Ordinal));
 internal static string ParseArguments(string[] args)
 {if(args.Length!=2||args[0]!=Option||!Path.IsPathFullyQualified(args[1]))throw new ArgumentException("rebind_listener_explicit_config_only");return args[1];}
 static byte[] Read(string path,int maximum)
 {
  if(string.IsNullOrWhiteSpace(path)||!Path.IsPathFullyQualified(path))throw new InvalidDataException("rebind_listener_absolute_input");
  using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(stream.Length is <1||stream.Length>maximum)throw new InvalidDataException("rebind_listener_input_size");
  byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);return bytes;
 }
 internal static Configuration Load(string path)
 {
  var bytes=Read(path,16384);using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});
  if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("rebind_listener_config_object");
  var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in doc.RootElement.EnumerateObject())if(!names.Add(p.Name))throw new InvalidDataException("rebind_listener_duplicate");
  var config=JsonSerializer.Deserialize<Configuration>(bytes,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=4})??throw new InvalidDataException("rebind_listener_config_required");
  if(config.Version!=1||config.Mode!=Mode||config.Port is <1024 or >65535||config.StartMap==0||!Enum.IsDefined(config.NavigationUse))throw new InvalidDataException("rebind_listener_mode_port_map");
  foreach(var input in new[]{config.Deployment,config.Catalog,config.Assets,config.Population,config.QuestConfiguration,config.NpcSource,config.ReviewedSource,config.CertificatePem,config.PrivateKeyPem})if(string.IsNullOrWhiteSpace(input)||!Path.IsPathFullyQualified(input))throw new InvalidDataException("rebind_listener_absolute_inputs");
  return config;
 }
 internal static async Task<int> RunAsync(string[] args,CancellationToken stop=default)
 {
  var config=Load(ParseArguments(args));stop.ThrowIfCancellationRequested();
  var catalog=NewConfiguredWorldCatalog.Load(config.Catalog,config.Assets,config.NavigationUse,true);
  var population=NewConfiguredPopulationCatalog.Load(config.Population,true);
  var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config.QuestConfiguration,config.NpcSource);
  var binding=NewGuide1267SourceBinding.Compile(Read(config.ReviewedSource,1024*1024),Read(config.NpcSource,16*1024*1024));
  var factory=new NewRebindCharacterWorldRootFactory(catalog,config.StartMap,Path.Combine(config.QuestConfiguration,"quest1201-new-policy.v1.json"),Path.Combine(config.QuestConfiguration,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,config.ReviewedSource);
  var deployment=NewRebindUnifiedHostEntry.ParseDeployment(Read(config.Deployment,16384));
  // Read operator-provided PEM only. Never export, persist, print or manufacture key material.
  using var certificate=X509Certificate2.CreateFromPem(System.Text.Encoding.UTF8.GetString(Read(config.CertificatePem,1024*1024)),System.Text.Encoding.UTF8.GetString(Read(config.PrivateKeyPem,1024*1024)));
  if(!certificate.HasPrivateKey||certificate.NotAfter.ToUniversalTime()<=DateTime.UtcNow||certificate.NotBefore.ToUniversalTime()>DateTime.UtcNow)throw new InvalidDataException("rebind_listener_certificate_invalid");
  using var host=NewRebindUnifiedHostEntry.Open(deployment,factory,catalog,population,binding,new Clock());
  using var listener=new TcpListener(IPAddress.Loopback,config.Port);
  stop.ThrowIfCancellationRequested();listener.Start(1);
  try
  {
   using var tcp=await listener.AcceptTcpClientAsync(stop);
   listener.Stop(); // One authenticated attempt, one directory owner, then exit.
   using var tls=new SslStream(tcp.GetStream(),false);
   using var handshake=CancellationTokenSource.CreateLinkedTokenSource(stop);handshake.CancelAfter(TimeSpan.FromSeconds(15));
   await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=certificate,EnabledSslProtocols=SslProtocols.Tls12|SslProtocols.Tls13,ClientCertificateRequired=false},handshake.Token);
   await host.ServeAsync(tls,stop);return 0;
  }
  finally{listener.Stop();}
 }
 internal static async Task<int> RunConsoleAsync(string[] args)
 {
  using var stop=new CancellationTokenSource();ConsoleCancelEventHandler cancel=(_,e)=>{e.Cancel=true;stop.Cancel();};Console.CancelKeyPress+=cancel;
  using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
  try{return await RunAsync(args,stop.Token);}catch(OperationCanceledException)when(stop.IsCancellationRequested){return 0;}finally{Console.CancelKeyPress-=cancel;}
 }
 sealed class Clock:XinWuLin.GenericNewQuest.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
}
