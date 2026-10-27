using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldGuide1203.Aggregate;
sealed class Clock:TimeProvider{long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(long ms)=>now+=ms;}
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment s)=>true;}
sealed class RealJournal(FreshCombatQuestStore store,AggregateLease lease):ICombatJournal
{
 public bool CaptureOnly=false;public CombatMutation? Last;
 public JournalAcknowledgement Commit(CombatMutation p){Last=p;if(CaptureOnly)return new(JournalStatus.Rejected,"","");try{return store.CommitCombat(lease,store.Read(),p).Acknowledgement;}catch(QuestStoreConflictException){return new(JournalStatus.Rejected,"","");}catch{return new(JournalStatus.OutcomeUnknown,"","");}}
}
sealed class Fixture:IDisposable
{
 public string Path;public FreshCombatQuestStore Store;public AggregateLease Lease;public WorldCombatCore? Core;public WorldCombatCore.OwnerHandle? Owner;public Clock Time=new();public RealJournal? Journal;readonly PinnedPolicy policy;readonly VerifiedMonsterRegistry registry;long sequence;int targetIndex;
 public TargetState Target=>Core!.Snapshot().Targets[targetIndex];
 public Fixture(string path,PinnedPolicy policy,VerifiedMonsterRegistry registry,bool complete){Path=path;this.policy=policy;this.registry=registry;Store=FreshCombatQuestStore.Create(path,policy,Pose(policy.Publisher.Position,1),registry,Time);Lease=Store.BindAuthenticatedOwner(Store.Read().CharacterId);if(complete){Apply(QuestAction.Accept);Move(policy.Verifier.Position);Apply(QuestAction.Talk);Apply(QuestAction.Submit);}}
 QuestWorldPosition Pose(Position p,long revision)=>new(1,2,revision,p.X,p.Y,p.Z);
 public void Move(Position p){var s=Store.Read();Store.UpdateWorld(Lease,s,Pose(p,s.Position.Revision+1));if(Core is not null&&Owner is not null){s=Store.Read();if(!Core.UpdateOwner(Owner,1,2,s.Position.Revision,p.X,p.Z,true))throw new Exception("ownerupdate");}}
 public void Apply(QuestAction action){var s=Store.Read();var n=action==QuestAction.Accept?policy.Publisher:policy.Verifier;var req=new Request{SchemaVersion=1,QuestId=1201,Action=action,OperationId=Guid.NewGuid().ToString("N"),ExpectedRevision=s.Quest.Revision,MapId=1,Epoch=2,Generation=1,EntityId=n.EntityId,SpawnId=n.SpawnId,PrototypeId=n.PrototypeId,SourceRecordSha256=n.SourceRecordSha256,ConditionIndex=action==QuestAction.Talk?0:-1,DialogueGroupId=action==QuestAction.Talk?1201200u:0};var ctx=new TrustedWorldContext(1,2,1,s.Position.Point,n,s.Inventory);var p=QuestModel.Apply(policy,s.Quest,req,ctx);if(!p.Success)throw new Exception("questmodel "+p.Failure);Store.CommitQuest(s,p);}
 public TrustedQuest1202Activation Activation()=>new(Guid.NewGuid().ToString("N"),FreshCombatQuestStore.Quest1202SourceSha256,policy.Verifier,1,2);
 public void Activate()=>Store.ActivateQuest1202(Lease,Store.Read(),Activation());
 public static RuntimeMonsterObservation[] Roster(VerifiedMonsterRegistry r)=>r.Monsters.Values.Select(x=>new RuntimeMonsterObservation(x.EntityId,x.SpawnId,x.MapId,x.PrototypeId,x.Role,x.SourceTable,x.BinarySpawnRowSha256,x.X,x.Y,x.Z,1,true)).ToArray();
 public void Start(){Journal=new(Store,Lease);Core=WorldCombatCore.CreateFresh(registry,Roster(registry),2,Store.Read().CharacterId,Journal,new Geometry(),Time);Owner=Core.BindAuthenticatedOwner(Store.Read().CharacterId);Select(0);}
 public void Select(int index){targetIndex=index;var t=Target.Identity;Move(new(t.X,t.Y,t.Z));}
 public AttackOutcome Hit(){var t=Target;var s=Store.Read();return Core!.Attack(Owner!,new(++sequence,2,s.Position.Revision,t.Identity.EntityId,t.Generation,t.Revision));}
 public WorldCombatCore.DeathReceipt Kill(){WorldCombatCore.DeathReceipt? d=null;for(int i=0;i<4;i++){var r=Hit();if(r.Code!="Committed")throw new Exception(r.Code);d=r.Death;if(i<3)Time.Advance(750);}return d??throw new Exception("no death");}
 public void Dispose(){Core?.Dispose();Store.Dispose();}
}
