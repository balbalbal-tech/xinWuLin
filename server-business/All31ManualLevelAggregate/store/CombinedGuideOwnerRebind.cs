using System.Collections.Immutable;
using G=XinWuLin.GenericNewQuest;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;
public sealed record ReviewedGuideOwnerBinding(int Version,string Policy,string OperationId,long RootRevision,string BeforeRootSha256,string BeforeBusinessSha256,G.Aggregate BoundState,string ReceiptSha256);
public sealed class ReviewedGuideRebindCapability
{
 internal ReviewedGuideRebindCapability(AggregateLease owner,CombatQuestSnapshot root,string operation,G.ITrustedWorld world,G.IMonotonicClock clock,long expires){Owner=owner;Root=root;Operation=operation;World=world;Clock=clock;Expires=expires;}
 internal AggregateLease Owner;internal CombatQuestSnapshot Root;internal string Operation;internal G.ITrustedWorld World;internal G.IMonotonicClock Clock;internal long Expires;
}
public sealed partial class FreshCombatQuestStore
{
 public const string CombinedGuideRebindProfile="NEW-all31-multipart-reviewed-guides-rebind-fresh-v2";
 public const int MaximumReviewedOwnerBindings=64;
 public static string CombinedGuideRebindManifestSha256=>G.Policy.Hash(new{Version=2,Profile=CombinedGuideRebindProfile,Schema=18,BaseManifest=CombinedGuideEquipmentManifestSha256,QuestVersion=2,OwnerBinding=G.QuestEngine.ReviewedGuideOwnerBindingVersion,MaximumReviewedOwnerBindings,BusinessTransactions=10,Migration="none-fresh-only",EquipmentActions="disabled-in-first-rebind-slice"});
 public bool IsCombinedGuideRebindProfile=>marker.Profile==CombinedGuideRebindProfile;
 bool IsCombinedReviewedRuntimeProfile=>IsDefault1267ReviewedFamily(marker.Profile)||IsCombinedGuideEquipmentProfile||IsCombinedGuideRebindProfile;
 static ReviewedGuides1267Partition FreshRebindingGuides=>ReviewedGuides1267Partition.Fresh with{Version=2,OwnerBindings=ImmutableArray<ReviewedGuideOwnerBinding>.Empty};
 public static FreshCombatQuestStore CreateCombinedGuideRebinding(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
 {RequireCombined(reviewed,creation);G.ReviewedGuideDeployment.Require(normal);return CreateInternal(directory,policy,position,registry,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true,combinedGuide:true,guideRebind:true);}
 public static FreshCombatQuestStore OpenCombinedGuideRebinding(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment normal,G.Deployment reviewed,OrdinaryGenericFreshCreationPolicy creation,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
 {RequireCombined(reviewed,creation);G.ReviewedGuideDeployment.Require(normal);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:normal,ordinaryLife:true,ordinaryCreation:creation,multiPartEquipment:true,combinedGuide:true,guideRebind:true);}
 static void ValidateReboundReady(G.Deployment d,G.Aggregate before)
 {
  if(before.GuideVisits.IsDefault||before.GuideVisits.Length!=1)throw Conflict("rebind_original_visit_required");
  // Validate the unchanged original visit against its original world. Only the
  // separately acknowledged binding may advance the runtime owner context.
  var original=before with{World=before.GuideVisits[0].Observation.World};G.GuideOnly1267Resume.Ready(d,original);
  if(before.World!=original.World)G.RootRecoveryRules.ResumeScope(original.World,before.World);
 }
 static string BindingHash(ReviewedGuideOwnerBinding b)=>G.Policy.Hash(b with{ReceiptSha256=""});
 static void ValidateRebindingPartition(Aggregate a)
 {
  var p=a.ReviewedGuides1267;if(!Bytes(a.MultiEquipment).AsSpan().SequenceEqual(Bytes(MultiPartEquipmentPartition.Fresh)))throw Conflict("rebind_first_slice_equipment_disabled");if(a.SchemaVersion!=18||a.Equipment is not null||p is null||p.Version!=2||p.OwnerBindings is not{} bindings||bindings.IsDefault||bindings.Length>MaximumReviewedOwnerBindings||!CombinedPartitionShape(p with{Version=1,OwnerBindings=null}))throw Conflict("rebind_partition_shape");
  long last=0;var ids=new HashSet<string>(StringComparer.Ordinal);
  foreach(var b in bindings)
  {if(b is null||b.Version!=1||b.Policy!=CombinedGuideRebindManifestSha256||!Id(b.OperationId)||!ids.Add(b.OperationId)||b.RootRevision<=last||b.RootRevision>a.StoreRevision||!Hash(b.BeforeRootSha256)||!Hash(b.BeforeBusinessSha256)||b.BoundState is null||b.BoundState.DeploymentSha256!=CombinedGuideDeploymentSha256||b.BoundState.CharacterId!=a.CharacterId||b.BoundState.Revision is <0 or >9||b.ReceiptSha256!=BindingHash(b))throw Conflict("rebind_binding_shape");last=b.RootRevision;}
 }
 static G.Aggregate? EffectiveReviewedState(ReviewedGuides1267Partition p)
 {
  if(p.Transactions.IsEmpty)return null;var state=p.Transactions[^1].Transaction.After;
  if(p.Version==2&&p.OwnerBindings is{Length:>0} bindings){var b=bindings[^1];if(b.RootRevision>p.Transactions[^1].RootRevision)return b.BoundState;}
  return state;
 }
 static void ValidateBinding(CombatQuestSnapshot root,G.Aggregate before,ReviewedGuideOwnerBinding binding)
 {
  var current=Projection(root);G.RootRecoveryRules.ResumeScope(before.World,current);
  if(binding.Version!=1||binding.Policy!=CombinedGuideRebindManifestSha256||!Id(binding.OperationId)||binding.RootRevision!=root.StoreRevision+1||binding.BeforeRootSha256!=root.AggregateSha256||binding.BeforeBusinessSha256!=G.Policy.Hash(before)||G.Policy.Hash(binding.BoundState)!=G.Policy.Hash(before with{World=current})||binding.ReceiptSha256!=BindingHash(binding))throw Conflict("rebind_exact_source_root_and_business");
 }
 static bool ValidateOwnerBindingTransition(Aggregate oldWire,Aggregate wire,CombatQuestSnapshot before,CombatQuestSnapshot after)
 {
  var old=before.ReviewedGuides1267!;var p=after.ReviewedGuides1267!;
  if(wire.Profile!=CombinedGuideRebindProfile)return false;
  if(old.Version!=2||p.Version!=2)throw Conflict("rebind_no_implicit_partition_upgrade");
  if(G.Policy.Hash(old.OwnerBindings)==G.Policy.Hash(p.OwnerBindings))return false;
  if(old.OwnerBindings is not{} prior||p.OwnerBindings is not{} next||next.Length!=prior.Length+1||G.Policy.Hash(next.RemoveAt(next.Length-1))!=G.Policy.Hash(prior)||p.Revision!=old.Revision||G.Policy.Hash(p.Transactions)!=G.Policy.Hash(old.Transactions)||CombinedPreserved(oldWire)!=CombinedPreserved(wire))throw Conflict("rebind_single_root_preservation");
  var recovered=EffectiveReviewedState(old)??throw Conflict("rebind_requires_business_genesis");ValidateBinding(before,recovered,next[^1]);return true;
 }
 G.WorldContext ReadRebindWorld(G.ITrustedWorld world){levelOperationBusy=true;try{return world.Read();}finally{levelOperationBusy=false;}}
 long ReadRebindClock(G.IMonotonicClock clock){levelOperationBusy=true;try{return clock.Milliseconds;}finally{levelOperationBusy=false;}}
 ReviewedGuideRebindCapability? pendingReviewedRebind;
 public ReviewedGuideRebindCapability PrepareReviewedGuideRebind(AggregateLease owner,CombatQuestSnapshot expected,string operationId,G.ITrustedWorld world,G.IMonotonicClock clock)
 {
  lock(gate){RequireLease(owner);CheckExpected(expected);_=RequireGenericMapOwner(owner);pendingReviewedRebind=null;
   if(!IsCombinedGuideRebindProfile||!Id(operationId)||current.PlayerLife?.Hp is not >0||combinedSession?.Owner==owner)throw Conflict("rebind_profile_owner_scope");
   ArgumentNullException.ThrowIfNull(world);ArgumentNullException.ThrowIfNull(clock);var p=current.ReviewedGuides1267!;var before=EffectiveReviewedState(p)??throw Conflict("rebind_business_required");
   if(p.OwnerBindings!.Value.Length>=MaximumReviewedOwnerBindings||p.OwnerBindings.Value.Any(b=>b.OperationId==operationId)||ReadRebindWorld(world)!=Projection(current))throw Conflict("rebind_exact_world_or_budget");G.RootRecoveryRules.ResumeScope(before.World,Projection(current));long now=ReadRebindClock(clock);if(now<0)throw Conflict("rebind_clock");return pendingReviewedRebind=new(owner,current,operationId,world,clock,checked(now+10000));}
 }
 public ReviewedGuideOwnerBinding ConfirmReviewedGuideRebind(AggregateLease owner,CombatQuestSnapshot expected,ReviewedGuideRebindCapability cap)
 {
  lock(gate){RequireLease(owner);var issued=pendingReviewedRebind;pendingReviewedRebind=null;CheckExpected(expected);_=RequireGenericMapOwner(owner);
   if(!IsCombinedGuideRebindProfile||issued is null||!ReferenceEquals(issued,cap)||!ReferenceEquals(owner,cap.Owner)||cap.Root.AggregateSha256!=current.AggregateSha256||cap.Root.StoreRevision!=current.StoreRevision)throw Conflict("rebind_single_use_current_root");
   long now=ReadRebindClock(cap.Clock);if(now<cap.Expires-10000||now>=cap.Expires||ReadRebindWorld(cap.World)!=Projection(current))throw Conflict("rebind_deadline_current_world");
   var p=current.ReviewedGuides1267!;var before=EffectiveReviewedState(p)??throw Conflict("rebind_business_required");var b=new ReviewedGuideOwnerBinding(1,CombinedGuideRebindManifestSha256,cap.Operation,current.StoreRevision+1,current.AggregateSha256,G.Policy.Hash(before),before with{World=Projection(current)},"");b=b with{ReceiptSha256=BindingHash(b)};ValidateBinding(current,before,b);long commitNow=ReadRebindClock(cap.Clock);if(commitNow<now||commitNow>=cap.Expires)throw Conflict("rebind_expired_before_commit");
   levelOperationBusy=true;try{Commit(current.Position,current.Inventory,current.Quest,current.Combat,current.KillQuest,reviewedGuides1267:p with{OwnerBindings=p.OwnerBindings!.Value.Add(b)});
    var session=new CombinedGuideSession(this,owner,cap.World){BoundResume=b,BoundResumeRoot=current.AggregateSha256};combinedSession=session;
    try{session.Core=G.QuestEngine.RestoreReviewedGuideBinding(CombinedReviewedDeployment.Value,session,session,cap.Clock,session);}catch{combinedSession=null;throw;}return b;
   }finally{levelOperationBusy=false;}}
 }
 public ReviewedGuideOwnerBinding? ReadReviewedGuideRebind(AggregateLease owner,CombatQuestSnapshot expected,string operationId)
 {lock(gate){RequireLease(owner);CheckExpected(expected);if(!IsCombinedGuideRebindProfile||!Id(operationId))throw Conflict("rebind_outcome_scope");return current.ReviewedGuides1267!.OwnerBindings!.Value.SingleOrDefault(b=>b.OperationId==operationId);}}
}
