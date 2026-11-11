using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewManualLevel;
namespace XinWuLin.All31ManualLevel.Authority;
public sealed record ManualLevelHostContext(string CharacterId,long Connection,bool Authenticated,bool Alive,QuestWorldPosition Position);
// Host must serialize this session, world, lifecycle and combat through the SAME gate.
public sealed class ManualLevelSession:IDisposable
{
 readonly object gate;readonly FreshCombatQuestStore store;readonly AggregateLease lease;readonly Func<ManualLevelHostContext?> context;readonly string character;readonly long connection;
 readonly bool genericTalk1204,genericTalkFamily,normalGeneric;readonly NewDefault1267Agreement? default1267;
 string Notice=>default1267 is not null?NewDefault1267Ledger.Notice:store.IsTrainingDamageProfile?NewTrainingEquipmentProtocol.TrainingLedgerNotice:genericTalkFamily?Jianxia2.BusinessHost.ConfiguredWorld.NewTalkFamilyStartup.ManualLevelNotice:genericTalk1204?NewGenericTalk1204Protocol.ManualLevelNotice:NewConfiguredManualLevelProtocol.Notice;
 bool closed,faulted,busy;long highest;Pending? pending;
 sealed record Pending(Guid Token,LevelUpgradeAuthorization Authorization,ManualLevelHostContext Context,CombatQuestSnapshot Snapshot);
 static readonly Lazy<LevelTable> table=new(()=>{using var s=typeof(FreshCombatQuestStore).Assembly.GetManifestResourceStream("level-table.bin")??throw new InvalidDataException("level_table_resource");using var m=new MemoryStream();s.CopyTo(m);return LevelTable.Load(m.ToArray(),LevelTable.PolicyVersion);});
 public bool IsFaulted=>faulted||store.IsFaulted;
 public ManualLevelSession(object gate,FreshCombatQuestStore store,AggregateLease lease,Func<ManualLevelHostContext?> context,string character,long connection,bool genericTalk1204=false,bool genericTalkFamily=false,bool normalGeneric=false,NewDefault1267Agreement? default1267=null)
 {this.gate=gate??throw new ArgumentNullException(nameof(gate));this.store=store??throw new ArgumentNullException(nameof(store));this.lease=lease??throw new ArgumentNullException(nameof(lease));this.context=context??throw new ArgumentNullException(nameof(context));if(string.IsNullOrWhiteSpace(character)||connection<1)throw new ArgumentException("authenticated_owner");this.character=character;this.connection=connection;if((genericTalk1204?1:0)+(genericTalkFamily?1:0)+(normalGeneric?1:0)>1)throw new ArgumentException("generic_manual_context_exclusive");if(default1267 is not null&&(!NewDefault1267Agreement.Shape(default1267)||!normalGeneric||!store.IsDefault1267Profile||store.StorageSchemaVersion!=22||store.StorageProfileId!=NewDefault1267Protocol.Profile||default1267.ManifestIdentity!=FreshCombatQuestStore.Default1267Manifest))throw new ArgumentException("default1267_manual_selected_root_required");this.default1267=default1267;if(normalGeneric&&(!((default1267 is not null&&store.StorageSchemaVersion==22&&store.StorageProfileId==NewDefault1267Protocol.Profile)||(store.StorageSchemaVersion==NewConfiguredManualLevelProtocol.NormalStorageSchemaVersion&&store.StorageProfileId==NewConfiguredManualLevelProtocol.NormalStorageProfile)||(store.StorageSchemaVersion==NewTrainingEquipmentProtocol.SchemaVersion&&store.StorageProfileId==NewTrainingEquipmentProtocol.StorageProfile))||store.Read().PlayerLife is null))throw new ArgumentException("normal_manual_ordinary_life_root_required");this.normalGeneric=normalGeneric;this.genericTalk1204=genericTalk1204;this.genericTalkFamily=genericTalkFamily;}
 public NewManualLevelReply Handle(NewManualLevelRequest r)
 {
  lock(gate){if(closed||IsFaulted||busy)return Reject(r?.RequestId??0,"session_closed");if(!NewConfiguredManualLevelProtocol.Shape(r))return Reject(r?.RequestId??0,"wire_shape");if(r.RequestId<=highest)return Reject(r.RequestId,"replayed_request");busy=true;bool acknowledged=false;
   try{
    var c=context();// Keep the busy guard around trusted context callbacks, but do not let a
    // foreign map/epoch/revision retire a current prompt or poison its sequence.
    if(!Valid(c)||c!.Position.MapId!=r.MapId||c.Position.MapEpoch!=r.MapEpoch||c.Position.Revision!=r.WorldRevision)return Reject(r.RequestId,"world_or_owner");
    highest=r.RequestId;
    var s=store.Read();if(!Readable(s,c)){Retire();return Reject(r.RequestId,"aggregate_read_scope");}
    if(r.Operation is NewManualLevelOperation.Read or NewManualLevelOperation.Cancel){if(r.Operation==NewManualLevelOperation.Cancel)Retire();return IsFaulted?Reject(r.RequestId,"cancel_uncertain"):new(r.RequestId,true,r.Operation==NewManualLevelOperation.Read?"state":"cancelled",View(s,c));}
    if(s.Position!=c.Position){Retire();return Reject(r.RequestId,"aggregate_pose");}
    if(r.Operation==NewManualLevelOperation.Open){if(s.DerivedLevel>=120||s.AvailableExperience<table.Value.Cost(s.DerivedLevel)){Retire();return Reject(r.RequestId,"max_level_or_insufficient_balance");}Retire();if(IsFaulted)return Reject(r.RequestId,"cancel_uncertain");var auth=store.PrepareLevelUpgrade(lease,s,new(c.Position,c.Connection,c.Alive));var preparedContext=context();if(preparedContext!=c||!Valid(preparedContext)||store.Read().AggregateSha256!=s.AggregateSha256){Retire();return Reject(r.RequestId,"changed_during_prepare");}var token=Guid.NewGuid();pending=new(token,auth,c,s);return new(r.RequestId,true,"prompt",View(s,c),new(token,10000,Notice));}
    var p=pending;pending=null;if(p is null||p.Token!=r.Capability||p.Context!=c||p.Snapshot.AggregateSha256!=s.AggregateSha256||p.Snapshot.StoreRevision!=s.StoreRevision){Retire();return Reject(r.RequestId,"stale_capability");}
    var after=store.ConfirmLevelUpgrade(lease,s,p.Authorization,new(c.Position,c.Connection,c.Alive));acknowledged=true;var committedContext=context();
    if(IsFaulted||committedContext!=c||!Valid(committedContext)||!Readable(after,c)||after.Position!=c.Position||after.StoreRevision!=s.StoreRevision+1||after.AggregateSha256==s.AggregateSha256||after.DerivedLevel!=s.DerivedLevel+1||after.TotalExperience!=s.TotalExperience||after.CreationSeedLevel!=1||after.LevelProgress.Receipts.Length!=s.LevelProgress.Receipts.Length+1){faulted=true;Retire();return Reject(r.RequestId,"commit_uncertain");}
    var receipt=after.LevelProgress.Receipts[^1];if(receipt.BeforeAggregateSha256!=s.AggregateSha256||receipt.CommittedAtStoreRevision!=after.StoreRevision||receipt.World.Position!=c.Position||receipt.World.ConnectionGeneration!=connection||receipt.Cost!=table.Value.Cost(s.DerivedLevel)||after.SpentExperience!=s.SpentExperience+receipt.Cost){faulted=true;Retire();return Reject(r.RequestId,"receipt_uncertain");}
    var view=View(after,c);return new(r.RequestId,true,"committed",view,null,new(view.Scope,receipt.OperationId,receipt.Sha256,receipt.FromLevel,receipt.ToLevel,receipt.Cost));
   }catch(QuestStoreConflictException){if(acknowledged)faulted=true;Retire();return Reject(r.RequestId,acknowledged?"commit_uncertain":"rejected_or_stale");}catch{faulted=true;Retire();return Reject(r.RequestId,"authority_uncertain");}finally{busy=false;}
  }
 }
 bool Valid(ManualLevelHostContext? c)=>!store.IsFaulted&&c is{Authenticated:true,Alive:true}&&c.CharacterId==character&&c.Connection==connection&&All31Registry.AllowedMaps.Contains((uint)c.Position.MapId)&&c.Position.MapEpoch>0&&c.Position.Revision>0&&double.IsFinite(c.Position.X)&&double.IsFinite(c.Position.Y)&&double.IsFinite(c.Position.Z);
 bool Readable(CombatQuestSnapshot s,ManualLevelHostContext c)=>s.CharacterId==character&&s.ConnectionGeneration==connection&&s.Position.MapId==c.Position.MapId&&s.Position.MapEpoch==c.Position.MapEpoch&&s.Position.Revision>0&&s.Position.Revision<=c.Position.Revision;
 NewManualLevelState View(CombatQuestSnapshot s,ManualLevelHostContext c)=>new(new(s.CharacterId,c.Connection,checked((uint)c.Position.MapId),c.Position.MapEpoch,c.Position.Revision,s.StoreRevision,s.AggregateSha256),normalGeneric?store.StorageSchemaVersion:(genericTalk1204||genericTalkFamily)?8:5,normalGeneric?store.StorageProfileId:genericTalkFamily?NewConfiguredTalkFamily.Mode:genericTalk1204?NewGenericTalk1204Protocol.Mode:NewConfiguredManualLevelProtocol.StorageProfile,normalGeneric?(default1267 is not null?NewDefault1267Ledger.UiContract:store.IsTrainingDamageProfile?NewTrainingEquipmentProtocol.LedgerUiContract:NewConfiguredManualLevelProtocol.NormalUiContractId):NewConfiguredManualLevelProtocol.UiContractId,LevelTable.PolicyVersion,LevelTable.SourceSha256,s.CreationSeedLevel,s.DerivedLevel,s.TotalExperience,s.SpentExperience,s.AvailableExperience,s.DerivedLevel<120?table.Value.Cost(s.DerivedLevel):null);
 static NewManualLevelReply Reject(long id,string code)=>new(id,false,code,null);
 void Retire(){pending=null;try{store.CancelLevelUpgrade(lease);}catch{faulted=true;}}
 public void Invalidate(){lock(gate){if(busy)throw new InvalidOperationException("reentrant_manual_invalidation");Retire();}}
 public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("reentrant_manual_dispose");closed=true;Retire();}}
}
