using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Authority;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldCombat.Persistence;
sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(now);public void Advance(long ms)=>now+=ms;}
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment s)=>true;}
sealed class DiskJournal(FreshCombatQuestStore store,AggregateLease lease):ICombatJournalRecovery
{public bool Capture=false;public CombatMutation? Last;public QuestWorldPosition? ResumeWorld=null;public CombatMutation ReadCurrent()=>store.Read().LastCombatMutation??throw new InvalidDataException("no current combat");public JournalAcknowledgement Commit(CombatMutation p){Last=p;if(Capture)return new(JournalStatus.Rejected,"","");try{return (p.Kind=="Resume"?store.CommitResume(lease,store.Read(),ResumeWorld??throw new InvalidOperationException("no trusted resume world"),p):store.CommitCombat(lease,store.Read(),p)).Acknowledgement;}catch(QuestStoreConflictException){return new(JournalStatus.Rejected,"","");}catch{return new(JournalStatus.OutcomeUnknown,"","");}}}
sealed class Boundary(Fixture f):ITrustedAuthorityBoundary
{public AuthorityReply WithCurrent(TransportHandle h,long target,Func<TrustedAuthorityContext,AuthorityReply> body){lock(f.Gate){if(h!=f.Handle)return AuthorityReply.Reject(AuthorityDenial.SessionUnavailable);var npc=target==f.Policy.Publisher.EntityId?f.Policy.Publisher:target==f.Policy.Verifier.EntityId?f.Policy.Verifier:null;if(npc is null)return AuthorityReply.Reject(AuthorityDenial.WrongNpc);var s=f.Store.Read();return body(new(new("owned-test-session",s.CharacterId,1,true,true),s.Position,1,npc));}}}
sealed class Fixture:IDisposable
{
 public readonly object Gate=new();public readonly PinnedPolicy Policy;readonly VerifiedMonsterRegistry registry;public FreshCombatQuestStore Store;public AggregateLease Lease;public readonly Clock Time=new();public WorldCombatCore? Core;public WorldCombatCore.OwnerHandle? Owner;public DiskJournal? Journal;public QuestAuthority Authority;public readonly TransportHandle Handle=new("owned-test-handle");long sequence;int target;
 public TargetState Target=>Core!.Snapshot().Targets[target];
 public Fixture(string path,PinnedPolicy policy,VerifiedMonsterRegistry registry,bool complete){Policy=policy;this.registry=registry;Store=FreshCombatQuestStore.Create(path,policy,new(1,2,1,policy.Publisher.Position.X,0,policy.Publisher.Position.Z),registry,Time);Lease=Store.BindAuthenticatedOwner(Store.Read().CharacterId);Authority=new(policy,Store.Quest1201View(Lease),new Boundary(this),Time);if(complete)Complete();}
 public IntentFence Fence(NpcIdentity npc){var s=Store.Read();return new(){RequestId=Guid.NewGuid().ToString("N"),SchemaVersion=1,PolicySha256=Policy.Sha256,QuestId=1201,ExpectedQuestRevision=s.Quest.Revision,ExpectedQuestCheckpoint=s.Quest.CheckpointSha256,MapId=1,MapEpoch=s.Position.MapEpoch,EntityGeneration=1,TargetEntityId=npc.EntityId};}
 public AuthorityReply Apply(QuestAction a)=>Authority.ApplyIntent(Handle,new(){Fence=Fence(a==QuestAction.Accept?Policy.Publisher:Policy.Verifier),Action=a,OperationId=Guid.NewGuid().ToString("N")});
 void Complete(){if(Apply(QuestAction.Accept).Status!=AuthorityStatus.Committed)throw new Exception("Accept failed");Move(Policy.Verifier.Position);var page=Authority.BeginTalk(Handle,Fence(Policy.Verifier));if(page.Status!=AuthorityStatus.PageIssued||page.Page is null)throw new Exception("BeginTalk failed");var ack=new LastPageAck{SchemaVersion=1,DeliveryId=page.Page.DeliveryId,PageIndex=0,CompletionNonce=page.Page.CompletionNonce};if(Authority.AcknowledgeLastPage(Handle,ack).Status!=AuthorityStatus.Committed)throw new Exception("Ack failed");if(Apply(QuestAction.Submit).Status!=AuthorityStatus.Committed||Store.Read().Quest.Experience!=70)throw new Exception("Submit failed");}
 public void Move(Position p){lock(Gate){var s=Store.Read();Store.UpdateWorld(Lease,s,s.Position with{Revision=s.Position.Revision+1,X=p.X,Y=p.Y,Z=p.Z});if(Core is not null&&Owner is not null){s=Store.Read();if(!Core.UpdateOwner(Owner,1,s.Position.MapEpoch,s.Position.Revision,p.X,p.Z,true))throw new Exception("combat owner update");}}}
 public TrustedQuest1202Activation Activation()=>new(Guid.NewGuid().ToString("N"),FreshCombatQuestStore.Quest1202SourceSha256,Policy.Verifier,1,Store.Read().Position.MapEpoch);
 public void Activate(){lock(Gate){Store.ActivateQuest1202(Lease,Store.Read(),Activation());}}
 public void Start(){lock(Gate){Journal=new(Store,Lease);var roster=registry.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x.EntityId,x.SpawnId,x.MapId,x.PrototypeId,x.Role,x.SourceTable,x.BinarySpawnRowSha256,x.X,x.Y,x.Z,1,true)).ToArray();Core=WorldCombatCore.CreateFresh(registry,roster,2,Store.Read().CharacterId,Journal,new Geometry(),Time);Owner=Core.BindAuthenticatedOwner(Store.Read().CharacterId);Select(0);}}
 public void Select(int i){target=i;var t=Target.Identity;Move(new(t.X,t.Y,t.Z));}
 public AttackOutcome Hit(){lock(Gate){var t=Target;var s=Store.Read();return Core!.Attack(Owner!,new(++sequence,s.Position.MapEpoch,s.Position.Revision,t.Identity.EntityId,t.Generation,t.Revision));}}
 public WorldCombatCore.DeathReceipt Kill(){WorldCombatCore.DeathReceipt? receipt=null;for(int i=0;i<4;i++){var r=Hit();if(r.Code!="Committed")throw new Exception("damage "+r.Code);receipt=r.Death;if(i<3)Time.Advance(750);}return receipt??throw new Exception("missing death");}
 public void Ready(){Activate();Start();for(int i=0;i<3;i++){Select(i);Time.Advance(750);Kill();}}
 public void Dispose(){Core?.Dispose();Store.Dispose();}
}

