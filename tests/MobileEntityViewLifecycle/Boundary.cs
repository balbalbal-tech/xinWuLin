using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
internal sealed record MobileBootstrapViewBinding(ObjGuid HeroGuid);
internal sealed class ActorView;
internal static class ProjectSettings { internal static string GlobalizePath(string path)=>path; }
// Engine-boundary doubles. The three lifecycle decision methods are generated
// verbatim from the selected production view by generate_view_methods.py.
internal partial class AdventureView
{
 private readonly Dictionary<ObjGuid,ActorView> _mobileActors=[];
 private readonly Dictionary<ObjGuid,object> _mobileActorCreations=[];
 private readonly Dictionary<ObjGuid,MobileActorLoad> _mobileActorLoads=[];
 private sealed record MobileActorLoad(CancellationTokenSource Cancellation,object Projection);
 private MobileBootstrapViewBinding? _mobileBinding;
 private MobileBootstrapSnapshot? _mobileSnapshot;
 private ActorView? _player;
 private bool _mobileNpcSeen;
 private int _activeLoads;
 private bool GeometryReady=>true;
 private bool MobileCurrent(MobileBootstrapViewBinding binding)=>binding==_mobileBinding;
 internal int Released,Started,Failures;
 private void FailMobilePresentation(MobileBootstrapViewBinding binding,string code,Exception error){if(MobileCurrent(binding))Failures++;}
 internal object CapturePending(ObjGuid guid)=>_mobileActorLoads[guid];
 internal void DeliverFailure(ObjGuid guid,object pending)=>HandleActorFailureForTest(_mobileBinding!,guid,(MobileActorLoad)pending,new IOException("synthetic late non-cancellation asset failure"));
 private void ReleaseScene(ActorView actor){Released++;}
 private Task LoadMobileActor(MobileBootstrapViewBinding binding,ObjGuid guid,MobileActorLoad pending,string project){Started++;return Task.CompletedTask;}
 internal void Seed(MobileBootstrapSnapshot snapshot,ObjGuid guid,object projection,bool pending){_mobileSnapshot=snapshot;_mobileBinding=new(snapshot.Map!.HeroGuid);if(pending)_mobileActorLoads.Add(guid,new(new(),projection));else{var actor=new ActorView();_mobileActors.Add(guid,actor);_mobileActorCreations.Add(guid,projection);if(guid==_mobileBinding.HeroGuid)_player=actor;}}
 internal bool PendingCurrent(ObjGuid guid)=>MobileActorCurrent(_mobileBinding!,guid,_mobileActorLoads[guid]);
 internal CancellationToken PendingToken(ObjGuid guid)=>_mobileActorLoads[guid].Cancellation.Token;
 internal void Apply(MobileBootstrapSnapshot snapshot){_mobileSnapshot=snapshot;ReconcileMobileActors();}
 internal void SnapshotOnly(MobileBootstrapSnapshot snapshot)=>_mobileSnapshot=snapshot;
 internal bool HasNpc=>_mobileNpcSeen;
 internal int ActiveLoads=>_activeLoads;
}
