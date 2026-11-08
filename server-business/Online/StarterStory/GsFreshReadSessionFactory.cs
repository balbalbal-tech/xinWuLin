using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G = XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.StarterStory;

// Trusted server composition, not account authentication or a gameplay factory.
// Deliberately cannot implement INewCharacterRootFactory: that contract has no Sex
// and exposes a runnable WorldSave. This factory exposes only pinned fresh reads.
internal sealed class GsFreshReadSessionFactory
{
 readonly PinnedPolicy policy;
 readonly All31Registry registry;
 readonly G.Deployment normal, reviewed;
 readonly byte[] main, conditions;
 internal GsFreshReadSessionFactory(PinnedPolicy policy, All31Registry registry,
  G.Deployment normal, G.Deployment reviewed, byte[] main, byte[] conditions)
 {
  this.policy=policy;this.registry=registry;this.normal=normal;this.reviewed=reviewed;
  G.ReviewedGuideDeployment.Require(normal);G.ReviewedGuide1267Admission.Require(reviewed);
  // Validate source bytes before any directory creation, then own immutable copies.
  ArgumentNullException.ThrowIfNull(main);ArgumentNullException.ThrowIfNull(conditions);
  this.main=(byte[])main.Clone();this.conditions=(byte[])conditions.Clone();
  GsFreshPrerequisiteReadService.ValidateSources(this.main,this.conditions);
 }
 internal GsFreshReadSession Create(string directory, QuestWorldPosition position, GsFreshCreationPolicy creation)
 {
  RequirePath(directory);
  if(Directory.Exists(directory)||File.Exists(directory))throw new InvalidDataException("gs_read_create_fresh_only");
  return Wrap(FreshCombatQuestStore.CreateGsFreshBootstrap(directory,policy,position,registry,normal,reviewed,creation));
 }
 internal GsFreshReadSession Open(string directory, GsFreshCreationPolicy creation)
 {
  RequirePath(directory);
  if(!Directory.Exists(directory))throw new InvalidDataException("gs_read_open_existing_only");
  return Wrap(FreshCombatQuestStore.OpenGsFreshBootstrap(directory,policy,registry,normal,reviewed,creation));
 }
 GsFreshReadSession Wrap(FreshCombatQuestStore store)
 {try{return new(store,new(store,main,conditions));}catch{store.Dispose();throw;}}
 static void RequirePath(string path)
 {if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("gs_read_absolute_directory");}
}

// A local disposable read capability. No Store/lease escapes, and close is
// serialized with queries so a completed close revokes every future read.
internal sealed class GsFreshReadSession : IDisposable
{
 readonly object gate=new();readonly FreshCombatQuestStore store;
 readonly GsFreshPrerequisiteReadService service;bool closed;
 internal GsFreshReadSession(FreshCombatQuestStore store,GsFreshPrerequisiteReadService service)
 {this.store=store;this.service=service;}
 internal (string Identity,string CharacterId,long Revision,string RootSha256) Describe()
 {lock(gate){Ready();var root=store.Read();return(service.Identity,root.CharacterId,root.StoreRevision,root.AggregateSha256);}}
 internal byte[] Query(ReadOnlySpan<byte> request)
 {lock(gate){Ready();return service.Query(request);}}
 void Ready(){ObjectDisposedException.ThrowIf(closed,this);}
 public void Dispose(){lock(gate){if(closed)return;store.Dispose();closed=true;}}
}
