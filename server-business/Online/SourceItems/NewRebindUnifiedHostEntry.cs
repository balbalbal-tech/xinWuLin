using System.Net.Security;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Explicit opt-in dispatcher. The enclosing TLS host authenticates/encrypts the
// stream first; this component never listens, creates credentials or bootstraps saves.
internal sealed class NewRebindUnifiedHostEntry:IDisposable
{
 internal const string Mode="NEW-rebind-unified-host-existing-directory-v1";
 internal sealed record Deployment(int Version,string Mode,string DirectoryPath,string FactoryIdentity,string CatalogIdentity,string PopulationIdentity,string UnifiedIdentity,string TaskIdentity,string MovementIdentity,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? NpcIdentity=null);
 internal sealed record PublicContract(int Version,string Mode,string FactoryIdentity,string CatalogIdentity,string PopulationIdentity,string UnifiedIdentity,string TaskIdentity,string MovementIdentity,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? NpcIdentity=null);
 readonly NewOrdinaryCharacterDirectory directory;readonly NewRebindCharacterWorldRootFactory factory;
 readonly NewConfiguredWorldCatalog catalog;readonly NewConfiguredPopulationCatalog population;readonly NewGuide1267SourceBinding binding;readonly G.IMonotonicClock clock;
 readonly object gate=new();SslStream? owned;int state;
 internal PublicContract Contract{get;}
 NewRebindUnifiedHostEntry(NewOrdinaryCharacterDirectory directory,NewRebindCharacterWorldRootFactory factory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding,G.IMonotonicClock clock,PublicContract contract)
 {this.directory=directory;this.factory=factory;this.catalog=catalog;this.population=population;this.binding=binding;this.clock=clock;Contract=contract;}
 internal static Deployment ParseDeployment(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <1 or >16384)throw new InvalidDataException("rebind_host_deployment_size");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});
  if(doc.RootElement.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("rebind_host_deployment_object");
  var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var property in doc.RootElement.EnumerateObject())if(!names.Add(property.Name))throw new InvalidDataException("rebind_host_deployment_duplicate");
  return JsonSerializer.Deserialize<Deployment>(bytes.Span,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=4})??throw new InvalidDataException("rebind_host_deployment_missing");
 }
 internal static NewRebindUnifiedHostEntry Open(Deployment deployment,NewRebindCharacterWorldRootFactory factory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding,G.IMonotonicClock clock)
 {
  ArgumentNullException.ThrowIfNull(deployment);ArgumentNullException.ThrowIfNull(factory);ArgumentNullException.ThrowIfNull(catalog);ArgumentNullException.ThrowIfNull(population);ArgumentNullException.ThrowIfNull(binding);ArgumentNullException.ThrowIfNull(clock);
  bool roles=deployment.NpcIdentity==RebindNpcRoles.Identity(population,binding);
  var expected=new PublicContract(1,Mode,factory.Identity,catalog.IdentitySha256,population.IdentitySha256,deployment.NpcIdentity is null?RebindUnifiedFrameRoute.Identity(binding):roles?RebindUnifiedFrameRoute.IdentityWithRoles(binding,population):RebindUnifiedFrameRoute.IdentityWithNpc(binding,population),NewRebindGuideFrameRoute.Identity(binding),RebindMovementFrameRoute.IdentitySha256,deployment.NpcIdentity is null?null:roles?RebindNpcRoles.Identity(population,binding):RebindNpcCandidates.Identity(population,binding));
  var supplied=new PublicContract(deployment.Version,deployment.Mode,deployment.FactoryIdentity,deployment.CatalogIdentity,deployment.PopulationIdentity,deployment.UnifiedIdentity,deployment.TaskIdentity,deployment.MovementIdentity,deployment.NpcIdentity);
  if(supplied!=expected||!factory.MatchesTaskRuntime(catalog,population,binding))throw new InvalidDataException("rebind_host_deployment_identity");
  if(string.IsNullOrWhiteSpace(deployment.DirectoryPath)||!Path.IsPathFullyQualified(deployment.DirectoryPath)||!Directory.Exists(deployment.DirectoryPath))throw new InvalidDataException("rebind_host_existing_absolute_directory_required");
  for(string? path=Path.GetFullPath(deployment.DirectoryPath);path is not null;path=Path.GetDirectoryName(path))if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("rebind_host_directory_link");
  var directory=NewOrdinaryCharacterDirectory.Open(deployment.DirectoryPath,factory);
  try{if(directory.FactoryIdentity!=expected.FactoryIdentity||directory.RequiresColdReopen)throw new InvalidDataException("rebind_host_directory_identity_or_recovery");return new(directory,factory,catalog,population,binding,clock,expected);}
  catch{directory.Dispose();throw;}
 }
 internal async Task ServeAsync(SslStream stream,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(stream);
  if(!stream.IsAuthenticated||!stream.IsEncrypted||!stream.IsServer)throw new InvalidDataException("rebind_host_authenticated_server_tls_required");
  lock(gate){if(state!=0)throw new InvalidOperationException("rebind_host_already_owned_or_retired");state=1;owned=stream;}
  try
  {
   if(directory.RequiresColdReopen)throw new InvalidOperationException("rebind_host_directory_cold_reopen_required");
   using var selection=await NewRebindTaskTlsSelection.AcceptAsync(stream,directory,factory,stop);
   if(selection is null)return;
   using var route=await RebindUnifiedFrameRoute.AcceptAsync(stream,selection,catalog,population,binding,clock,stop,Contract.NpcIdentity is null?RebindNpcCapability.None:Contract.NpcIdentity==RebindNpcRoles.Identity(population,binding)?RebindNpcCapability.RolesV2:RebindNpcCapability.PublishersV1);
   while(await route.ProcessNextAsync(stop)){}
  }
  finally{Dispose();}
 }
 public void Dispose()
 {
  SslStream? stream;lock(gate){if(state==2)return;state=2;stream=owned;owned=null;}
  try{stream?.Dispose();}finally{directory.Dispose();}
 }
}
