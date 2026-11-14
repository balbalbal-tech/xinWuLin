using G=XinWuLin.GenericNewQuest;
using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence.Durability;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;

namespace XinWuLin.All31ManualLevel.Persistence;

/// <summary>Fresh-only append-only aggregate store with an explicit OS durability contract. No old-save import.</summary>
public sealed partial class FreshCombatQuestStore : IGuideQuestAggregate
{
    public const string GenericProfile="NEW-all31-generic-talk-root-fresh-v1";
    public const string Profile="NEW-all31-content-addressed-manual-level-quest1201-1203-fresh-v1";
    public const string FieldProfile="NEW-map3-field-runtime-hit-fresh-v1";
    public bool IsRuntimeFieldProfile=>marker.Profile==FieldProfile;
    private readonly PrototypeRuntimePolicy? prototypePolicy;
    public PrototypeRuntimePolicy? RuntimePrototypePolicy=>prototypePolicy;
    private bool HasRuntimeTargetPoses=>IsRuntimeFieldProfile||prototypePolicy is not null||mapPolicies is not null;
    private static string PrototypeCombatPolicySha256(PrototypeRuntimePolicy p)=>NewCombatPolicy.Hash(new{Base=CombatPolicySha256,p.PolicyId,PrototypeRuntimePolicy.MaximumLeash,RuntimeReset="source-spawn-idle-on-new-session-v1"});
    public static string FieldCombatPolicySha256=>NewCombatPolicy.Hash(new{Base=CombatPolicySha256,FieldRuntimeCombatPolicy.Id,FieldRuntimeCombatPolicy.Leash,RuntimeReset="source-spawn-idle-on-new-session-v1"});
    public const string MarkerName="combat-quest.profile.json";
    public const int MaximumAggregateBytes=24*1024*1024;
    public const int MaximumCommitCount=131072;
    public const long MaximumStoreBytes=512L*1024*1024;
    private const string ZeroHash="0000000000000000000000000000000000000000000000000000000000000000";
    private static readonly Regex CommitPattern=new(@"^commit-(\d{16})\.json$",RegexOptions.CultureInvariant);
    private static readonly Regex StatePattern=new(@"^state-[0-9a-f]{64}\.json$",RegexOptions.CultureInvariant);
    private static readonly Regex PendingPattern=new(@"^(pending|snapshot-pending)-[0-9a-f]{32}\.json$",RegexOptions.CultureInvariant);
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=64,Converters={new OrdinalInventoryConverter(),new MapPartitionConverter(),new MapHashConverter()}};
    private readonly object gate=new();
    private readonly string root;
    private readonly PinnedPolicy policy;
    private readonly G.Deployment? genericDeployment;
    private bool IsGenericProfile=>genericDeployment is not null;
    private readonly FileStream lease;
    private readonly IQuestStoreFaultInjector? faults;
    private readonly Marker marker;
    private CombatQuestSnapshot current;
    private string commitHash;
    private byte[] currentBytes;
    private ImmutableSortedDictionary<uint,string> currentMapHashes;
    private bool disposed;
    private bool levelOperationBusy;
    private LevelUpgradeAuthorization? levelAuthorization;
    private AggregateLease? activeLease;
    private Quest1202SubmitAuthorization? submitAuthorization;
    private readonly TimeProvider submitClock;
    private readonly All31Registry registry;
    public bool IsFaulted{get;private set;}
    public string DurabilityContract=>marker.DurabilityContract;

    private FreshCombatQuestStore(string directory,PinnedPolicy policy,FileStream lease,Marker marker,
        CombatQuestSnapshot current,string commitHash,byte[] bytes,IQuestStoreFaultInjector? faults,All31Registry registry,TimeProvider? clock=null,PrototypeRuntimePolicy? prototypePolicy=null,G.Deployment? deployment=null,MapScopedRuntimePolicySet? mapPolicies=null)
    {genericDeployment=deployment;this.prototypePolicy=prototypePolicy;this.mapPolicies=mapPolicies;root=directory;this.policy=policy;this.lease=lease;this.marker=marker;this.current=current;this.commitHash=commitHash;currentBytes=bytes;currentMapHashes=Parse<Aggregate>(bytes).MapHashes;this.faults=faults;this.registry=registry;submitClock=clock??TimeProvider.System;}

    public static FreshCombatQuestStore CreateGeneric(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,G.Deployment deployment,TimeProvider? clock=null,PrototypeRuntimePolicy? prototypePolicy=null)
    {RequireGenericRootDeployment(deployment);if(prototypePolicy is not null&&!prototypePolicy.OwnsRegistry(registry))throw new InvalidDataException("prototype_owned_policy_required");return CreateInternal(directory,policy,position,registry,clock,prototypePolicy is not null,prototypePolicy,deployment);}
    public static FreshCombatQuestStore OpenGeneric(string directory,PinnedPolicy policy,All31Registry registry,G.Deployment deployment,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null,PrototypeRuntimePolicy? prototypePolicy=null)
    {RequireGenericRootDeployment(deployment);if(prototypePolicy is not null&&!prototypePolicy.OwnsRegistry(registry))throw new InvalidDataException("prototype_owned_policy_required");return OpenInternal(directory,policy,registry,faults,clock,prototypePolicy is not null,prototypePolicy,deployment);}
    private static string SelectedProfile(bool field,PrototypeRuntimePolicy? p,G.Deployment? d,bool career2Test=false,MapScopedRuntimePolicySet? maps=null,GenericTalkFamilyFreshPolicy? family=null)=>family?.SaveProfile??(career2Test?GenericTalk1204Career2TestProfile:maps?.SaveProfile??(d is null?(p?.SaveProfile??(field?FieldProfile:Profile)):(p is null?GenericProfile:GenericProfile+"::"+p.SaveProfile)));
    private static string SelectedLevelSource(bool generic)=>generic?Levels.Value.ActualSourceSha256:XinWuLin.NewManualLevel.LevelTable.SourceSha256;
    private static void RejectGenericFieldsOnLegacy(byte[] bytes,params string[] names)
    {using var doc=JsonDocument.Parse(bytes);foreach(var name in names)if(doc.RootElement.TryGetProperty(name,out _))throw new InvalidDataException("generic_fields_not_legacy_schema");}

    public static FreshCombatQuestStore Create(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,TimeProvider? clock=null)=>CreateInternal(directory,policy,position,registry,clock,false);
    public static FreshCombatQuestStore CreateRuntimeField(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,TimeProvider? clock=null)=>CreateInternal(directory,policy,position,registry,clock,true);
    public static FreshCombatQuestStore CreateRuntimePrototypeField(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,PrototypeRuntimePolicy prototypePolicy,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(prototypePolicy);if(!prototypePolicy.OwnsRegistry(registry))throw new InvalidDataException("prototype_owned_policy_required");return CreateInternal(directory,policy,position,registry,clock,true,prototypePolicy);}
    private static FreshCombatQuestStore CreateInternal(string directory,PinnedPolicy policy,QuestWorldPosition position,All31Registry registry,TimeProvider? clock,bool field,PrototypeRuntimePolicy? prototypePolicy=null,G.Deployment? deployment=null,bool career2Test=false,MapScopedRuntimePolicySet? mapPolicies=null,GenericTalkFamilyFreshPolicy? family=null,bool ordinaryLife=false,OrdinaryGenericFreshCreationPolicy? ordinaryCreation=null,bool trainingEquipment=false,bool trainingDamage=false,bool multiPartEquipment=false,bool combinedGuide=false,GsFreshCreationPolicy? gsCreation=null,bool guideRebind=false,bool default1267=false,bool ordinaryGround=false,bool killExperience=false)
    {
        if(killExperience&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null||default1267||ordinaryGround))throw Conflict("kill_experience_creation_exclusive");
        if(ordinaryGround&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null||default1267))throw Conflict("ground23_creation_exclusive");if(default1267&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null))throw Conflict("default1267_creation_exclusive");if(guideRebind&&(!combinedGuide||gsCreation is not null))throw Conflict("guide_rebind_profile_exclusive");if(gsCreation is not null&&(!combinedGuide||!ReferenceEquals(gsCreation.Ordinary,ordinaryCreation)))throw Conflict("gs_fresh_creation_scope");if(combinedGuide&&(!multiPartEquipment||ordinaryCreation?.CreationPolicyId!=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId))throw Conflict("combined_creation_scope");ValidateOrdinaryCreation(ordinaryLife,deployment,ordinaryCreation,trainingDamage||combinedGuide);ValidateFamilyArguments(deployment,family,field,prototypePolicy,career2Test,mapPolicies);ValidateMapPolicyArguments(registry,prototypePolicy,deployment,mapPolicies);if(trainingDamage&&!trainingEquipment)throw Conflict("training_damage_requires_equipment");if(trainingEquipment&&(!ordinaryLife||deployment is null||ordinaryCreation is null))throw Conflict("training_equipment_creation_scope");if(multiPartEquipment&&(!ordinaryLife||deployment is null||ordinaryCreation is null||trainingEquipment||trainingDamage))throw Conflict("multipart_equipment_creation_scope");string profileName=killExperience?KillExperienceProfile:ordinaryGround?OrdinaryGroundProfile:default1267?Default1267Profile:guideRebind?CombinedGuideRebindProfile:gsCreation is not null?GsFreshBootstrapProfile:combinedGuide?CombinedGuideEquipmentProfile:multiPartEquipment?MultiPartEquipmentProfile:trainingDamage?TrainingDamageProfile:trainingEquipment?TrainingEquipmentProfile:ordinaryLife?OrdinaryPlayerLifeProfile:SelectedProfile(field,prototypePolicy,deployment,career2Test,mapPolicies,family);if(ordinaryLife&&(field||prototypePolicy is not null||mapPolicies is not null||family is not null||career2Test))throw Conflict("ordinary_life_profile_exclusive");RequireFieldMap(position.MapId,field,prototypePolicy,mapPolicies);
        if(family is not null&&!family.SourceMaps.Contains((uint)position.MapId))throw new InvalidDataException("talk_family_creation_source_map");_=Levels.Value.At(1);ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(policy);ValidatePosition(position);string root=CheckedRoot(directory);
        if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any())throw new InvalidDataException("quest_store_fresh_empty_directory_required_no_migration");
        QuestStoreDurability.PrepareNewDirectory(root);SyncDirectory(Path.GetDirectoryName(root)!);
        var lease=AcquireLease(root);
        try
        {
            if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!="combat-quest.lease"))throw new InvalidDataException("quest_store_creation_race");
            var quest=ordinaryCreation is not null?CreateOrdinarySeed(policy,ordinaryCreation):family is not null?CreateTalkFamilySeed(policy,family.CreatedCareer):career2Test?CreateCareer2TestSeed(policy):QuestModel.CreateFreshSeed(policy);string id=Guid.NewGuid().ToString("N");
            var inventory=ImmutableSortedDictionary.Create<string,int>(StringComparer.Ordinal);
            byte[] bytes=AggregateBytes(0,id,quest.Genesis.Name,position,inventory,quest,null,KillQuestProgress.Fresh,GuideQuestProgress.Fresh,ImmutableSortedDictionary<uint,CombatMutation>.Empty,0,profileName:profileName,genericDeployment:deployment,playerLife:ordinaryLife?OrdinaryPlayerLife.Fresh:null,equipment:trainingEquipment?TrainingEquipmentState.Fresh:null,multiEquipment:multiPartEquipment?MultiPartEquipmentPartition.Fresh:null,reviewedGuides1267:ordinaryGround||default1267?ReviewedGuides1267Partition.Fresh:guideRebind?FreshRebindingGuides:combinedGuide?ReviewedGuides1267Partition.Fresh:null,gsStarter:gsCreation is null?null:GsFreshPartition.Fresh(gsCreation.Bind(id)),ground:ordinaryGround?OrdinaryGroundPartition.Fresh:null,killExperience:killExperience?OrdinaryKillExperiencePartition.Fresh:null);
            string aggregateHash=Codec.Hash(bytes);var record=NewRecord(0,ZeroHash,aggregateHash,quest.CheckpointSha256,QuestModel.InventorySha256(inventory),profileName,deployment is not null);
            byte[] commitBytes=Bytes(record);var marker=new Marker{KillExperienceManifestSha256=killExperience?KillExperienceManifest:null,OrdinaryGroundManifestSha256=ordinaryGround?OrdinaryGroundManifest:null,Default1267ManifestSha256=default1267?Default1267Manifest:null,GsFreshManifestSha256=gsCreation is null?null:GsFreshBootstrapManifestSha256,GsFreshIdentity=gsCreation?.Bind(id),CombinedManifestSha256=guideRebind?CombinedGuideRebindManifestSha256:combinedGuide&&gsCreation is null?CombinedGuideEquipmentManifestSha256:null,OrdinaryCreationPolicyId=ordinaryCreation?.CreationPolicyId,OrdinaryCreatedName=ordinaryCreation?.Named==true?ordinaryCreation.Name:null,OrdinaryNamePolicyId=ordinaryCreation?.NamePolicyId,OrdinaryCreatedCareer=ordinaryCreation?.Career,GenericCreatedCareer=family?.CreatedCareer,GenericDeploymentSha256=deployment?.Sha256,GenericPolicyVersion=deployment is null?null:G.RootRecoveryRules.Version,SchemaVersion=SchemaFor(profileName,deployment is not null),Profile=profileName,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=policy.Sha256,Quest1202SourceSha256=Quest1202SourceSha256,Quest1203SourceSha256=Quest1203SourceSha256,Quest1203PolicyId=Quest1203PolicyId,CombatPolicySha256=trainingDamage?TrainingDamageCombatPolicySha256:ordinaryLife?OrdinaryPoseCombatPolicySha256:mapPolicies is not null?MapSetCombatPolicySha256(mapPolicies):(prototypePolicy is null?(field?FieldCombatPolicySha256:CombatPolicySha256):PrototypeCombatPolicySha256(prototypePolicy)),RegistrySha256=All31Registry.FileSha256,LevelTableSha256=SelectedLevelSource(deployment is not null),LevelPolicyVersion=XinWuLin.NewManualLevel.LevelTable.PolicyVersion,CharacterId=id,GenesisCommitSha256=Codec.Hash(commitBytes)};
            if(gsCreation is not null){ValidateGsMarker(marker,gsCreation);ValidateGsBootstrap(Parse<Aggregate>(bytes),marker);}WriteNew(root,MarkerName,Bytes(marker));WriteSnapshot(root,aggregateHash,bytes);PublishCommit(root,0,commitBytes,null);
            var snapshot=new CombatQuestSnapshot(0,aggregateHash,id,quest.Genesis.Name,position,inventory,quest,record.InventorySha256,null,KillQuestProgress.Fresh,GuideQuestProgress.Fresh,ImmutableSortedDictionary<uint,CombatMutation>.Empty,0){KillExperience=killExperience?OrdinaryKillExperiencePartition.Fresh:null,GsStarter=gsCreation is null?null:GsFreshPartition.Fresh(gsCreation.Bind(id)),PlayerLife=ordinaryLife?OrdinaryPlayerLife.Fresh:null,Equipment=trainingEquipment?TrainingEquipmentState.Fresh:null,MultiEquipment=multiPartEquipment?MultiPartEquipmentPartition.Fresh:null,Ground=ordinaryGround?OrdinaryGroundPartition.Fresh:null,ReviewedGuides1267=ordinaryGround||default1267?ReviewedGuides1267Partition.Fresh:guideRebind?FreshRebindingGuides:combinedGuide?ReviewedGuides1267Partition.Fresh:null};
            return new(root,policy,lease,marker,snapshot,marker.GenesisCommitSha256,bytes,null,registry,clock,prototypePolicy,deployment,mapPolicies);
        }
        catch{lease.Dispose();throw;}
    }

    public static FreshCombatQuestStore Open(string directory,PinnedPolicy policy,All31Registry registry,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)=>OpenInternal(directory,policy,registry,faults,clock,false);
    public static FreshCombatQuestStore OpenRuntimeField(string directory,PinnedPolicy policy,All31Registry registry,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)=>OpenInternal(directory,policy,registry,faults,clock,true);
    public static FreshCombatQuestStore OpenRuntimePrototypeField(string directory,PinnedPolicy policy,All31Registry registry,PrototypeRuntimePolicy prototypePolicy,IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(prototypePolicy);if(!prototypePolicy.OwnsRegistry(registry))throw new InvalidDataException("prototype_owned_policy_required");return OpenInternal(directory,policy,registry,faults,clock,true,prototypePolicy);}
    private static FreshCombatQuestStore OpenInternal(string directory,PinnedPolicy policy,All31Registry registry,IQuestStoreFaultInjector? faults,TimeProvider? clock,bool field,PrototypeRuntimePolicy? prototypePolicy=null,G.Deployment? deployment=null,bool career2Test=false,MapScopedRuntimePolicySet? mapPolicies=null,GenericTalkFamilyFreshPolicy? family=null,bool ordinaryLife=false,OrdinaryGenericFreshCreationPolicy? ordinaryCreation=null,bool trainingEquipment=false,bool trainingDamage=false,bool multiPartEquipment=false,bool combinedGuide=false,GsFreshCreationPolicy? gsCreation=null,bool guideRebind=false,bool default1267=false,bool ordinaryGround=false,bool killExperience=false)
    {
        if(killExperience&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null||default1267||ordinaryGround))throw Conflict("kill_experience_creation_exclusive");
        if(ordinaryGround&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null||default1267))throw Conflict("ground23_creation_exclusive");if(default1267&&(!trainingEquipment||!trainingDamage||!ordinaryLife||combinedGuide||guideRebind||multiPartEquipment||gsCreation is not null))throw Conflict("default1267_creation_exclusive");if(guideRebind&&(!combinedGuide||gsCreation is not null))throw Conflict("guide_rebind_profile_exclusive");if(gsCreation is not null&&(!combinedGuide||!ReferenceEquals(gsCreation.Ordinary,ordinaryCreation)))throw Conflict("gs_fresh_creation_scope");if(combinedGuide&&(!multiPartEquipment||ordinaryCreation?.CreationPolicyId!=OrdinaryGenericFreshCreationPolicy.CareersV2PolicyId))throw Conflict("combined_creation_scope");ValidateOrdinaryCreation(ordinaryLife,deployment,ordinaryCreation,trainingDamage||combinedGuide);ValidateFamilyArguments(deployment,family,field,prototypePolicy,career2Test,mapPolicies);ValidateMapPolicyArguments(registry,prototypePolicy,deployment,mapPolicies);if(trainingDamage&&!trainingEquipment)throw Conflict("training_damage_requires_equipment");if(trainingEquipment&&(!ordinaryLife||deployment is null||ordinaryCreation is null))throw Conflict("training_equipment_creation_scope");if(multiPartEquipment&&(!ordinaryLife||deployment is null||ordinaryCreation is null||trainingEquipment||trainingDamage))throw Conflict("multipart_equipment_creation_scope");string profileName=killExperience?KillExperienceProfile:ordinaryGround?OrdinaryGroundProfile:default1267?Default1267Profile:guideRebind?CombinedGuideRebindProfile:gsCreation is not null?GsFreshBootstrapProfile:combinedGuide?CombinedGuideEquipmentProfile:multiPartEquipment?MultiPartEquipmentProfile:trainingDamage?TrainingDamageProfile:trainingEquipment?TrainingEquipmentProfile:ordinaryLife?OrdinaryPlayerLifeProfile:SelectedProfile(field,prototypePolicy,deployment,career2Test,mapPolicies,family);if(ordinaryLife&&(field||prototypePolicy is not null||mapPolicies is not null||family is not null||career2Test))throw Conflict("ordinary_life_profile_exclusive");string combatPolicy=trainingDamage?TrainingDamageCombatPolicySha256:ordinaryLife?OrdinaryPoseCombatPolicySha256:mapPolicies is not null?MapSetCombatPolicySha256(mapPolicies):(prototypePolicy is null?(field?FieldCombatPolicySha256:CombatPolicySha256):PrototypeCombatPolicySha256(prototypePolicy));
        _=Levels.Value.At(1);ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(policy);string root=CheckedRoot(directory);
        if(!Directory.Exists(root))throw new InvalidDataException("quest_store_missing_not_auto_created");
        ValidateDirectory(root);byte[] preliminary=ReadFile(root,MarkerName,4096);if(deployment is null)RejectGenericFieldsOnLegacy(preliminary,"genericDeploymentSha256","genericPolicyVersion");if(family is null)RejectGenericFieldsOnLegacy(preliminary,"genericCreatedCareer");if(!combinedGuide)RejectGenericFieldsOnLegacy(preliminary,"combinedManifestSha256");if(gsCreation is null)RejectGenericFieldsOnLegacy(preliminary,"gsFreshManifestSha256","gsFreshIdentity");var preMarker=Parse<Marker>(preliminary);ValidateDefault1267Marker(preMarker,default1267);ValidateOrdinaryGroundMarker(preMarker,ordinaryGround);ValidateGsMarker(preMarker,gsCreation);if(preMarker.CombinedManifestSha256!=(guideRebind?CombinedGuideRebindManifestSha256:combinedGuide&&gsCreation is null?CombinedGuideEquipmentManifestSha256:null))throw Conflict("combined_manifest_pin");
        if(preMarker.KillExperienceManifestSha256!=(killExperience?KillExperienceManifest:null)||preMarker.OrdinaryCreationPolicyId!=ordinaryCreation?.CreationPolicyId||preMarker.OrdinaryCreatedName!=(ordinaryCreation?.Named==true?ordinaryCreation.Name:null)||preMarker.OrdinaryNamePolicyId!=ordinaryCreation?.NamePolicyId||preMarker.OrdinaryCreatedCareer!=ordinaryCreation?.Career||preMarker.GenericDeploymentSha256!=deployment?.Sha256||preMarker.GenericPolicyVersion!=(deployment is null?null:G.RootRecoveryRules.Version)||preMarker.LevelTableSha256!=SelectedLevelSource(deployment is not null)||preMarker.LevelPolicyVersion!=XinWuLin.NewManualLevel.LevelTable.PolicyVersion||preMarker.SchemaVersion!=SchemaFor(profileName,deployment is not null)||preMarker.Profile!=profileName||preMarker.DurabilityContract!=QuestStoreDurability.ContractId||preMarker.PolicySha256!=policy.Sha256||preMarker.Quest1202SourceSha256!=Quest1202SourceSha256||preMarker.Quest1203SourceSha256!=Quest1203SourceSha256||preMarker.Quest1203PolicyId!=Quest1203PolicyId||preMarker.CombatPolicySha256!=combatPolicy||preMarker.RegistrySha256!=All31Registry.FileSha256||!Id(preMarker.CharacterId)||!Hash(preMarker.GenesisCommitSha256))throw new InvalidDataException("quest_store_profile_no_legacy_or_backend_import");
        var lease=AcquireLease(root);
        try
        {
            ValidateDirectory(root);byte[] markerBytes=ReadFile(root,MarkerName,4096);if(!preliminary.AsSpan().SequenceEqual(markerBytes))throw new InvalidDataException("quest_store_marker_changed");var marker=Parse<Marker>(markerBytes);ValidateDefault1267Marker(marker,default1267);ValidateOrdinaryGroundMarker(marker,ordinaryGround);ValidateGsMarker(marker,gsCreation);if(marker.CombinedManifestSha256!=(guideRebind?CombinedGuideRebindManifestSha256:combinedGuide&&gsCreation is null?CombinedGuideEquipmentManifestSha256:null))throw Conflict("combined_manifest_pin");
            if(marker.KillExperienceManifestSha256!=(killExperience?KillExperienceManifest:null)||marker.OrdinaryCreationPolicyId!=ordinaryCreation?.CreationPolicyId||marker.OrdinaryCreatedName!=(ordinaryCreation?.Named==true?ordinaryCreation.Name:null)||marker.OrdinaryNamePolicyId!=ordinaryCreation?.NamePolicyId||marker.OrdinaryCreatedCareer!=ordinaryCreation?.Career||marker.GenericDeploymentSha256!=deployment?.Sha256||marker.GenericPolicyVersion!=(deployment is null?null:G.RootRecoveryRules.Version)||marker.LevelTableSha256!=SelectedLevelSource(deployment is not null)||marker.LevelPolicyVersion!=XinWuLin.NewManualLevel.LevelTable.PolicyVersion||marker.SchemaVersion!=SchemaFor(profileName,deployment is not null)||marker.Profile!=profileName||marker.DurabilityContract!=QuestStoreDurability.ContractId||marker.PolicySha256!=policy.Sha256||marker.Quest1202SourceSha256!=Quest1202SourceSha256||marker.Quest1203SourceSha256!=Quest1203SourceSha256||marker.Quest1203PolicyId!=Quest1203PolicyId||marker.CombatPolicySha256!=combatPolicy||marker.RegistrySha256!=All31Registry.FileSha256||!Id(marker.CharacterId)||!Hash(marker.GenesisCommitSha256))throw new InvalidDataException("quest_store_profile_no_legacy_or_backend_import");
            var files=Directory.EnumerateFiles(root).Select(Path.GetFileName).Where(n=>CommitPattern.IsMatch(n!)).Order(StringComparer.Ordinal).ToArray();
            if(files.Length is <1 or >MaximumCommitCount)throw new InvalidDataException("quest_store_incomplete_or_commit_budget");
            string previous=ZeroHash;CommitRecord? last=null;
            for(int i=0;i<files.Length;i++)
            {
                if(files[i]!=CommitName(i))throw new InvalidDataException("quest_store_commit_gap");
                byte[] raw=ReadFile(root,files[i]!,4096);var record=Parse<CommitRecord>(raw);string hash=Codec.Hash(raw);
                if(record.SchemaVersion!=marker.SchemaVersion||record.Profile!=profileName||record.DurabilityContract!=marker.DurabilityContract||record.PolicySha256!=policy.Sha256||record.Sequence!=i||record.PreviousCommitSha256!=previous||!Hash(record.AggregateSha256)||record.AggregateFile!="state-"+record.AggregateSha256+".json"||!Hash(record.QuestCheckpointSha256)||!Hash(record.InventorySha256))throw new InvalidDataException("quest_store_commit_chain");
                if(i==0&&hash!=marker.GenesisCommitSha256)throw new InvalidDataException("quest_store_genesis_anchor");
                if(!File.Exists(Path.Combine(root,record.AggregateFile)))throw new InvalidDataException("quest_store_missing_historical_aggregate");
                previous=hash;last=record;
            }
            byte[] bytes=ReadFile(root,last!.AggregateFile,MaximumAggregateBytes);
            if(Codec.Hash(bytes)!=last.AggregateSha256)throw new InvalidDataException("quest_store_aggregate_hash");
            // Invocation-local memo of successfully decoded, content-addressed roots.
            // Every history walk still reads and hashes its own commit/root bytes and
            // performs all transition checks. No cached object survives this Open.
            // Bounded independently of the durable store quota; larger roots merely
            // fall back to the complete original decode instead of growing memory.
            const int recoveryMemoLimit=512;
            var recoveryMemo=new Dictionary<(string Path,string Expected,string Record),CombatQuestSnapshot>();
            CombatQuestSnapshot DecodeRecovered(byte[] raw,CommitRecord record)
            {
                if(Codec.Hash(raw)!=record.AggregateSha256)throw Conflict("recovery_memo_payload_hash");
                var key=(Path.GetFullPath(Path.Combine(root,record.AggregateFile)),record.AggregateSha256,Codec.Hash(Bytes(record)));
                if(recoveryMemo.TryGetValue(key,out var validated))return validated;
                var decoded=DecodeAggregate(raw,marker,record,policy,registry,root,prototypePolicy:prototypePolicy,genericDeployment:deployment,mapPolicies:mapPolicies);
                if(recoveryMemo.Count<recoveryMemoLimit)recoveryMemo.Add(key,decoded);
                return decoded;
            }
            // Other profile decoders keep their original argument semantics.
            Func<byte[],CommitRecord,CombatQuestSnapshot>? decodeRecovery=ordinaryLife&&prototypePolicy is null&&mapPolicies is null&&family is null&&deployment is not null&&deployment.QuestIds.Contains(1206)&&deployment.Get(1206).Primitive=="Guide"?DecodeRecovered:null;
            var snapshot=decodeRecovery is null?DecodeAggregate(bytes,marker,last,policy,registry,root,prototypePolicy:prototypePolicy,genericDeployment:deployment,mapPolicies:mapPolicies):decodeRecovery(bytes,last);
            ValidateMultiPartEquipmentHistory(root,marker);ValidateTrainingDamageHistory(root,marker,registry,policy);ValidateKillExperienceHistory(root,marker);ValidateGroundHistory(root,marker);ValidateEquipmentHistory(root,marker);ValidatePlayerLifeHistory(root,marker);ValidateLevelHistory(root,marker,policy,registry,snapshot,prototypePolicy,deployment,mapPolicies,decodeRecovery);if(deployment is not null)ValidateGenericHistory(root,marker,policy,registry,snapshot,prototypePolicy,deployment,decodeRecovery);ValidateCombinedHistory(root,marker,policy,registry,decodeRecovery);
            // A process may have died after rename but before its directory sync. Make the surviving
            // canonical publication synced under the selected contract before exposing recovery.
            // Windows explicitly promises process-crash recovery only; directory sync is a no-op.
            SyncDirectory(root);
            return new(root,policy,lease,marker,snapshot,previous,bytes,faults,registry,clock,prototypePolicy,deployment,mapPolicies);
        }
        catch{lease.Dispose();throw;}
    }

    public CombatQuestSnapshot Read(){lock(gate){Ready();return current;}}
    public byte[] ReadCommittedBytes(){lock(gate){Ready();return currentBytes.ToArray();}}

    public CombatQuestSnapshot CommitQuest(CombatQuestSnapshot expected,ApplyResult proposal)
    {
        lock(gate)
        {
            Ready();CheckExpected(expected);
            if(proposal is null||!proposal.Success||proposal.ExpectedCheckpointSha256!=current.Quest.CheckpointSha256||proposal.ExpectedInventorySha256!=current.InventorySha256||proposal.Receipt is null)throw new QuestStoreConflictException("quest_store_proposal_precondition");
            if(proposal.WasReplay)
            {
                if(!QuestModel.Serialize(proposal.State).AsSpan().SequenceEqual(QuestModel.Serialize(current.Quest))||!current.Quest.Receipts.Any(r=>r.Sha256==proposal.Receipt.Sha256&&r.PayloadSha256==proposal.Receipt.PayloadSha256))throw new QuestStoreConflictException("quest_store_replay_not_existing_receipt");
                return current;
            }
            var ctx=proposal.Receipt.Context;
            if(ctx.MapId!=current.Position.MapId||ctx.Epoch!=current.Position.MapEpoch||ctx.PlayerPosition!=current.Position.Point||QuestModel.InventorySha256(ctx.Inventory)!=current.InventorySha256)throw new QuestStoreConflictException("quest_store_current_world_inventory_changed");
            var recomputed=QuestModel.Apply(policy,current.Quest,proposal.Receipt.Request,ctx);
            if(!recomputed.Success||recomputed.WasReplay!=proposal.WasReplay||!QuestModel.Serialize(recomputed.State).AsSpan().SequenceEqual(QuestModel.Serialize(proposal.State)))throw new QuestStoreConflictException("quest_store_untrusted_or_stale_proposal");
            return Commit(current.Position,current.Inventory,recomputed.State,current.Combat,current.KillQuest);
        }
    }

    /// <summary>Future trusted world adapter only; never a client position/inventory RPC. No XP or quest parameter.</summary>
    public CombatQuestSnapshot TrustedUpdateWorld(CombatQuestSnapshot expected,QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory)
    {
        lock(gate)
        {
            Ready();CheckExpected(expected);ValidatePosition(position);inventory=CheckedInventory(inventory);
            if(position.MapId!=current.Position.MapId||position.MapEpoch!=current.Position.MapEpoch)throw Conflict("travel_requires_atomic_partition_commit");
            if(position.MapEpoch<current.Position.MapEpoch||position.Revision<current.Position.Revision||position.MapEpoch==current.Position.MapEpoch&&position.MapId!=current.Position.MapId)throw new QuestStoreConflictException("quest_store_world_revision");
            return Commit(position,inventory,current.Quest,current.Combat,current.KillQuest);
        }
    }

    public void VerifyHistoryBytes()
    {
        lock(gate)
        {
            Ready();var checkedPayloads=new HashSet<string>(StringComparer.Ordinal);for(long i=0;i<=current.StoreRevision;i++)
            {var record=Parse<CommitRecord>(ReadFile(root,CommitName(i),4096));var raw=ReadFile(root,record.AggregateFile,MaximumAggregateBytes);if(Codec.Hash(raw)!=record.AggregateSha256)throw new InvalidDataException("quest_store_historical_aggregate_hash");var state=Parse<Aggregate>(raw);foreach(var h in state.MapHashes.Values)if(checkedPayloads.Add(h)&&Codec.Hash(ReadFile(root,"map-"+h+".json",MaximumAggregateBytes))!=h)throw new InvalidDataException("historical_map_payload_hash");}
        }
    }

    private CombatQuestSnapshot Commit(QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory,QuestState quest,CombatSnapshot? combat,KillQuestProgress killQuest,GuideQuestProgress? guideQuest=null,ImmutableSortedDictionary<uint,CombatMutation>? maps=null,long? connectionGeneration=null,LevelProgress? levelProgress=null,GenericRootProgress? genericRoot=null,OrdinaryPlayerLife? playerLife=null,bool allowDead=false,OrdinaryPosePartition? ordinaryPoses=null,TrainingEquipmentState? equipment=null,MultiPartEquipmentPartition? multiEquipment=null,ReviewedGuides1267Partition? reviewedGuides1267=null,OrdinaryGroundPartition? ground=null,OrdinaryKillExperiencePartition? killExperience=null)
    {
        if(marker.Profile==GsFreshBootstrapProfile)throw Conflict("gs_fresh_read_only_profile");if(!allowDead&&current.PlayerLife?.Hp==0&&playerLife is null)throw Conflict("ordinary_player_dead_action");equipment??=current.Equipment;ordinaryPoses??=current.OrdinaryPoses;playerLife??=current.PlayerLife;genericRoot??=current.GenericRoot;levelProgress??=current.LevelProgress;guideQuest??=current.GuideQuest;maps??=current.Maps;connectionGeneration??=current.ConnectionGeneration;
        long next=checked(current.StoreRevision+1);if(next>=MaximumCommitCount)throw new InvalidDataException("quest_store_commit_budget_requires_new_reviewed_profile_not_pruning");
        var mapHashes=maps.ToImmutableSortedDictionary(x=>x.Key,x=>current.Maps.TryGetValue(x.Key,out var old)&&ReferenceEquals(old,x.Value)?currentMapHashes[x.Key]:Codec.Hash(Bytes(x.Value)));
        byte[] bytes=AggregateBytes(next,current.CharacterId,current.Name,position,inventory,quest,combat,killQuest,guideQuest,maps,connectionGeneration.Value,mapHashes,levelProgress,marker.Profile,genericRoot,genericDeployment,playerLife,ordinaryPoses,equipment,multiEquipment??current.MultiEquipment,reviewedGuides1267??current.ReviewedGuides1267,ground:ground??current.Ground,killExperience:killExperience??current.KillExperience);ValidateKillExperienceTransition(Parse<Aggregate>(currentBytes),Parse<Aggregate>(bytes),current.Maps,maps);ValidateGroundTransition(Parse<Aggregate>(currentBytes),Parse<Aggregate>(bytes),maps);ValidateMultiPartEquipmentTransition(Parse<Aggregate>(currentBytes),Parse<Aggregate>(bytes));ValidateEquipmentTransition(Parse<Aggregate>(currentBytes),Parse<Aggregate>(bytes));ValidatePlayerLifeTransition(Parse<Aggregate>(currentBytes),Parse<Aggregate>(bytes));string aggregateHash=Codec.Hash(bytes),inventoryHash=QuestModel.InventorySha256(inventory);
        var record=NewRecord(next,commitHash,aggregateHash,quest.CheckpointSha256,inventoryHash,marker.Profile,IsGenericProfile);byte[] commitBytes=Bytes(record);
        // Verify every proposed complete aggregate can be decoded before any write becomes authoritative.
        var nextState=DecodeAggregate(bytes,marker,record,policy,registry,root,maps,current.Maps,currentMapHashes,prototypePolicy,genericDeployment,mapPolicies);
        var payloads=maps.Where(x=>!current.Maps.TryGetValue(x.Key,out var old)||!ReferenceEquals(old,x.Value)).Select(x=>Bytes(x.Value)).Select(b=>(Bytes:b,Hash:Codec.Hash(b))).ToArray();
        if(Directory.EnumerateFiles(root).Sum(f=>new FileInfo(f).Length)>MaximumStoreBytes-bytes.Length-commitBytes.Length-payloads.Where(p=>!File.Exists(Path.Combine(root,"map-"+p.Hash+".json"))).Sum(p=>(long)p.Bytes.Length))throw Conflict("aggregate_append_byte_budget");
        try
        {
            foreach(var payload in payloads)WriteMapPayload(root,payload.Hash,payload.Bytes,faults);
            WriteSnapshot(root,aggregateHash,bytes,faults);faults?.Hit(QuestStoreFaultPoint.AfterSnapshotDurable);
            PublishCommit(root,next,commitBytes,faults);
            ObserveOrdinaryTargetWatch(nextState);
            current=nextState;currentBytes=bytes;currentMapHashes=mapHashes;commitHash=Codec.Hash(commitBytes);submitAuthorization=null;guideAuthorization=null;levelAuthorization=null;genericCapability=null;genericGuideCapability=null;return current;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {RetireOrdinaryTargetWatch();IsFaulted=true;throw new QuestStoreFaultedException("quest_store_commit_outcome_unknown_reopen_required_no_success_ack",e);}
    }
    private void CheckExpected(CombatQuestSnapshot expected)
    {if(expected is null||expected.CharacterId!=current.CharacterId||expected.StoreRevision!=current.StoreRevision||expected.AggregateSha256!=current.AggregateSha256)throw new QuestStoreConflictException("quest_store_compare_and_swap_conflict");}
    private void Ready(){if(levelOperationBusy)throw Conflict("level_callback_reentrancy");ObjectDisposedException.ThrowIf(disposed,this);if(IsFaulted){RetireOrdinaryTargetWatch();throw new QuestStoreFaultedException("quest_store_fault_latched_dispose_and_reopen");}}
    public void Dispose(){lock(gate){if(levelOperationBusy)throw Conflict("level_callback_reentrancy");if(disposed)return;RetireOrdinaryTargetWatch();disposed=true;lease.Dispose();}}

    private static byte[] AggregateBytes(long revision,string id,string name,QuestWorldPosition position,ImmutableSortedDictionary<string,int> inventory,QuestState quest,CombatSnapshot? combat,KillQuestProgress killQuest,GuideQuestProgress guideQuest,ImmutableSortedDictionary<uint,CombatMutation> maps,long connectionGeneration,ImmutableSortedDictionary<uint,string>? mapHashes=null,LevelProgress? levelProgress=null,string profileName=Profile,GenericRootProgress? genericRoot=null,G.Deployment? genericDeployment=null,OrdinaryPlayerLife? playerLife=null,OrdinaryPosePartition? ordinaryPoses=null,TrainingEquipmentState? equipment=null,MultiPartEquipmentPartition? multiEquipment=null,ReviewedGuides1267Partition? reviewedGuides1267=null,GsFreshPartition? gsStarter=null,OrdinaryGroundPartition? ground=null,OrdinaryKillExperiencePartition? killExperience=null)
    {
        using var model=JsonDocument.Parse(QuestModel.Serialize(quest));
        byte[] bytes=Bytes(new Aggregate{KillExperience=killExperience,Ground=ground,GsStarter=gsStarter,ReviewedGuides1267=reviewedGuides1267,MultiEquipment=multiEquipment,Equipment=equipment,OrdinaryPoses=ordinaryPoses,PlayerLife=playerLife,SchemaVersion=SchemaFor(profileName,genericDeployment is not null),Profile=profileName,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=PinnedPolicy.RequiredSha256,StoreRevision=revision,CharacterId=id,Name=name,Position=position,Inventory=inventory,QuestSnapshot=model.RootElement.Clone(),KillQuest=killQuest,GuideQuest=guideQuest,MapHashes=mapHashes??maps.ToImmutableSortedDictionary(x=>x.Key,x=>Codec.Hash(Bytes(x.Value))),ConnectionGeneration=connectionGeneration,RegistrySha256=All31Registry.FileSha256,LevelProgress=levelProgress??LevelProgress.Fresh,GenericRoot=genericRoot});
        if(bytes.Length>MaximumAggregateBytes)throw new InvalidDataException("quest_store_aggregate_budget");return bytes;
    }
    private static CombatQuestSnapshot DecodeAggregate(byte[] bytes,Marker marker,CommitRecord record,PinnedPolicy policy,All31Registry registry,string directory,ImmutableSortedDictionary<uint,CombatMutation>? suppliedMaps=null,ImmutableSortedDictionary<uint,CombatMutation>? previousMaps=null,ImmutableSortedDictionary<uint,string>? previousHashes=null,PrototypeRuntimePolicy? prototypePolicy=null,G.Deployment? genericDeployment=null,MapScopedRuntimePolicySet? mapPolicies=null)
    {
        if(marker.Profile!=KillExperienceProfile)RejectGenericFieldsOnLegacy(bytes,"killExperience");if(marker.Profile!=OrdinaryGroundProfile)RejectGenericFieldsOnLegacy(bytes,"ground");if(marker.Profile!=GsFreshBootstrapProfile)RejectGenericFieldsOnLegacy(bytes,"gsStarter");if(marker.Profile is not(OrdinaryGroundProfile or Default1267Profile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile or GsFreshBootstrapProfile))RejectGenericFieldsOnLegacy(bytes,"reviewedGuides1267");if(marker.Profile is not(MultiPartEquipmentProfile or CombinedGuideEquipmentProfile or CombinedGuideRebindProfile or GsFreshBootstrapProfile))RejectGenericFieldsOnLegacy(bytes,"multiEquipment");if(!HasTrainingEquipmentProfile(marker.Profile))RejectGenericFieldsOnLegacy(bytes,"equipment");if(genericDeployment is null)RejectGenericFieldsOnLegacy(bytes,"genericRoot");var a=Parse<Aggregate>(bytes);if(a.SchemaVersion!=marker.SchemaVersion||a.Profile!=marker.Profile||a.DurabilityContract!=marker.DurabilityContract||a.PolicySha256!=policy.Sha256||a.StoreRevision!=record.Sequence||a.CharacterId!=marker.CharacterId||a.RegistrySha256!=All31Registry.FileSha256)throw new InvalidDataException("quest_store_aggregate_profile");
        ValidateKillExperienceShape(a,marker);ValidateGsBootstrap(a,marker);ValidateCombinedBootstrap(a);ValidateMultiPartEquipmentShape(a);ValidateEquipmentShape(a);ValidatePlayerLifeShape(a.PlayerLife,a.Profile);var maps=LoadMaps(directory,a.MapHashes,suppliedMaps,previousMaps,previousHashes);ValidateGroundShape(a,maps);var combat=maps.GetValueOrDefault((uint)a.Position.MapId)?.After;ValidateOrdinaryPoseShape(a.OrdinaryPoses,a.Profile,combat);var killQuest=a.KillQuest with{LastCombatMutation=maps.GetValueOrDefault((uint)a.Position.MapId)};
        ValidatePosition(a.Position);RequireFieldMap(a.Position.MapId,marker.Profile==FieldProfile||prototypePolicy is not null||mapPolicies is not null,prototypePolicy,mapPolicies);var inventory=CheckedInventory(a.Inventory);
        if(QuestModel.InventorySha256(inventory)!=record.InventorySha256)throw new InvalidDataException("quest_store_inventory_identity");
        var state=QuestModel.Restore(policy,System.Text.Encoding.UTF8.GetBytes(a.QuestSnapshot.GetRawText()),record.QuestCheckpointSha256);
        // Explicit fixed Career2 TEST or configured Talk-family creation selects the career.
        // No arbitrary fixture or covert XP/level/inventory import is admitted.
        if(marker.Profile==GsFreshBootstrapProfile&&(state.Revision!=0||state.Experience!=0))throw Conflict("gs_fresh_quest_progress_import");var g=state.Genesis;
        if(g.Name!=RequiredCreatedName(marker)||g.Level!=1||g.CareerEnum!=RequiredCreatedCareer(marker,genericDeployment)||g.Sect!=0||g.InitialExperience!=0||g.Inventory.Count!=0)throw new InvalidDataException("quest_store_fresh_genesis_seed_required_no_import");
        if(a.Name!=state.Genesis.Name)throw new InvalidDataException("quest_store_name_not_single_authority");
        if(a.ConnectionGeneration<0||maps.Count>0&&a.ConnectionGeneration<1)throw Conflict("saved_connection_fence");ValidatePartitions(maps,combat,a.Position,registry,a.CharacterId,previousMaps,marker.Profile==FieldProfile,prototypePolicy,mapPolicies,IsOrdinaryLifeProfile(marker.Profile),HasTrainingDamageProfile(marker.Profile));ValidateKillQuest(killQuest,combat,state,a.StoreRevision,policy,maps);
        ValidateGuideQuest(a.GuideQuest,killQuest,a.StoreRevision);
        if(genericDeployment is not null)ValidateGenericSnapshot(a.GenericRoot,a.StoreRevision,a.CharacterId,genericDeployment,ReadRootDeathHistory(directory,killQuest.Deaths,a.StoreRevision,a.CharacterId,registry,a.GenericRoot?.Transaction.After.Deaths.Select(d=>d.Evidence)??Enumerable.Empty<G.ConfirmedDeath>()));
        ValidateLevelProgress(a.LevelProgress,(a.KillExperience?.TotalEarned??0)+(a.ReviewedGuides1267?.TotalEarned??0)+(a.GenericRoot?.Transaction.After.TotalEarned??0)+state.Experience+(killQuest.RewardReceipt?.ExperienceDelta??0)+(a.GuideQuest.RewardReceipt?.ExperienceDelta??0),a.StoreRevision,a.CharacterId,genericDeployment is not null);
        return new(a.StoreRevision,Codec.Hash(bytes),a.CharacterId,a.Name,a.Position,inventory,state,record.InventorySha256,combat,killQuest,a.GuideQuest,maps,a.ConnectionGeneration){KillExperience=a.KillExperience,Ground=a.Ground,GsStarter=a.GsStarter,ReviewedGuides1267=a.ReviewedGuides1267,MultiEquipment=a.MultiEquipment,Equipment=a.Equipment,LevelProgress=a.LevelProgress,GenericRoot=a.GenericRoot,PlayerLife=a.PlayerLife,OrdinaryPoses=a.OrdinaryPoses};
    }
    private static ImmutableSortedDictionary<string,int> CheckedInventory(ImmutableSortedDictionary<string,int> value)
    {
        if(value is null||value.Count>4096||value.Any(p=>string.IsNullOrWhiteSpace(p.Key)||p.Key.Length>128||p.Key.Any(char.IsControl)||!ValidUtf16(p.Key)||p.Value<=0))throw new InvalidDataException("quest_store_inventory_shape");
        return value.ToImmutableSortedDictionary(StringComparer.Ordinal);
    }
    private static bool ValidUtf16(string s){for(int i=0;i<s.Length;i++){if(char.IsHighSurrogate(s[i])){if(++i>=s.Length||!char.IsLowSurrogate(s[i]))return false;}else if(char.IsLowSurrogate(s[i]))return false;}return true;}
    private static void ValidatePosition(QuestWorldPosition p)
    {if(p is null||!All31Registry.AllowedMaps.Contains((uint)p.MapId)||p.MapEpoch<=0||p.Revision<0||!p.Point.IsFinite)throw new InvalidDataException("quest_store_position_shape");}
    private static CommitRecord NewRecord(long sequence,string previous,string aggregate,string checkpoint,string inventory,string profileName=Profile,bool generic=false)=>new(){SchemaVersion=SchemaFor(profileName,generic),Profile=profileName,DurabilityContract=QuestStoreDurability.ContractId,PolicySha256=PinnedPolicy.RequiredSha256,Sequence=sequence,PreviousCommitSha256=previous,AggregateFile="state-"+aggregate+".json",AggregateSha256=aggregate,QuestCheckpointSha256=checkpoint,InventorySha256=inventory};
    private static string CommitName(long sequence)=>"commit-"+sequence.ToString("D16",System.Globalization.CultureInfo.InvariantCulture)+".json";
    private static bool Hash(string value)=>value is not null&&value.Length==64&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Id(string value)=>value is not null&&value.Length==32&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');

    private static void WriteSnapshot(string root,string hash,byte[] bytes,IQuestStoreFaultInjector? faults=null)
    {
        string name="state-"+hash+".json",path=Path.Combine(root,name);
        if(File.Exists(path)){if(!ReadFile(root,name,MaximumAggregateBytes).AsSpan().SequenceEqual(bytes))throw new InvalidDataException("quest_store_existing_snapshot_mismatch");return;}
        string pending="snapshot-pending-"+Guid.NewGuid().ToString("N")+".json";
        WriteNew(root,pending,bytes,()=>faults?.Hit(QuestStoreFaultPoint.AfterSnapshotHalfWritten));
        QuestStoreDurability.MoveNoReplace(Path.Combine(root,pending),path);SyncDirectory(root);
    }
    private static void WriteMapPayload(string root,string hash,byte[] bytes,IQuestStoreFaultInjector? faults)
    {
     string name="map-"+hash+".json",path=Path.Combine(root,name);
     if(File.Exists(path)){if(!ReadFile(root,name,MaximumAggregateBytes).AsSpan().SequenceEqual(bytes))throw Conflict("map_payload_collision");return;}
     string pending="snapshot-pending-"+Guid.NewGuid().ToString("N")+".json";WriteNew(root,pending,bytes,()=>faults?.Hit(QuestStoreFaultPoint.AfterSnapshotHalfWritten));File.Move(Path.Combine(root,pending),path,false);SyncDirectory(root);
    }
    private static ImmutableSortedDictionary<uint,CombatMutation> LoadMaps(string root,ImmutableSortedDictionary<uint,string> hashes,ImmutableSortedDictionary<uint,CombatMutation>? supplied,ImmutableSortedDictionary<uint,CombatMutation>? previous,ImmutableSortedDictionary<uint,string>? previousHashes)
    {
     if(hashes is null||hashes.Count>31||supplied is not null&&supplied.Count!=hashes.Count)throw Conflict("partition_manifest_shape");var b=ImmutableSortedDictionary.CreateBuilder<uint,CombatMutation>();
     foreach(var p in hashes){if(supplied is not null&&previous is not null&&previous.TryGetValue(p.Key,out var old)&&ReferenceEquals(old,supplied[p.Key])&&previousHashes![p.Key]==p.Value){b.Add(p.Key,old);continue;}if(!Hash(p.Value))throw Conflict("partition_content_address");byte[] bytes=supplied is null?ReadFile(root,"map-"+p.Value+".json",MaximumAggregateBytes):Bytes(supplied[p.Key]);if(Codec.Hash(bytes)!=p.Value)throw Conflict("partition_payload_hash");b.Add(p.Key,supplied is null?Parse<CombatMutation>(bytes):supplied[p.Key]);}return b.ToImmutable();
    }
    private static void PublishCommit(string root,long sequence,byte[] bytes,IQuestStoreFaultInjector? faults)
    {
        string pending="pending-"+Guid.NewGuid().ToString("N")+".json";WriteNew(root,pending,bytes,()=>faults?.Hit(QuestStoreFaultPoint.AfterPendingCommitHalfWritten));
        faults?.Hit(QuestStoreFaultPoint.AfterPendingCommitDurable);faults?.Hit(QuestStoreFaultPoint.BeforeCommitPublish);
        QuestStoreDurability.MoveNoReplace(Path.Combine(root,pending),Path.Combine(root,CommitName(sequence)));
        faults?.Hit(QuestStoreFaultPoint.AfterCommitPublish);SyncDirectory(root);faults?.Hit(QuestStoreFaultPoint.AfterCommitDirectorySync);
    }
    private static void WriteNew(string root,string name,byte[] bytes,Action? afterHalf=null)
    {
        using(var f=QuestStoreDurability.OpenFile(Path.Combine(root,name),FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough))
        {int half=bytes.Length/2;f.Write(bytes.AsSpan(0,half));afterHalf?.Invoke();f.Write(bytes.AsSpan(half));f.Flush(true);}SyncDirectory(root);
    }
    private static FileStream AcquireLease(string root)
    {var path=Path.Combine(root,"combat-quest.lease");if(File.Exists(path))NoLink(path);return QuestStoreDurability.OpenFile(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);}
    private static string CheckedRoot(string directory)
    {
        if(!Path.IsPathFullyQualified(directory))throw new InvalidDataException("quest_store_absolute_path_required");string root=Path.GetFullPath(directory);
        if(root==Path.GetPathRoot(root))throw new InvalidDataException("quest_store_filesystem_root_forbidden");
        QuestStoreDurability.EnsureSupportedRoot(root);
        for(string? p=root;p is not null;p=Path.GetDirectoryName(p))if(File.Exists(p)||Directory.Exists(p))NoLink(p);return root;
    }
    private static void NoLink(string path){if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("quest_store_symlink_forbidden");}
    private static void ValidateDirectory(string root)
    {
        int count=0;long total=0;foreach(string p in Directory.EnumerateFileSystemEntries(root))
        {if(++count>MaximumCommitCount*4+8)throw new InvalidDataException("quest_store_directory_budget");NoLink(p);total=checked(total+new FileInfo(p).Length);if(total>MaximumStoreBytes)throw new InvalidDataException("quest_store_total_byte_budget");string n=Path.GetFileName(p);if(Directory.Exists(p)||!(n==MarkerName||n=="combat-quest.lease"||CommitPattern.IsMatch(n)||StatePattern.IsMatch(n)||System.Text.RegularExpressions.Regex.IsMatch(n,@"^map-[0-9a-f]{64}\.json$")||PendingPattern.IsMatch(n)))throw new InvalidDataException("quest_store_foreign_file_no_old_save_import");}
    }
    private static byte[] ReadFile(string root,string name,int limit)
    {
        if(name!=Path.GetFileName(name))throw new InvalidDataException("quest_store_path_escape");string p=Path.Combine(root,name);NoLink(p);
        using var f=new FileStream(p,FileMode.Open,FileAccess.Read,FileShare.Read);if(f.Length is <1||f.Length>limit)throw new InvalidDataException("quest_store_file_budget");byte[] bytes=new byte[(int)f.Length];f.ReadExactly(bytes);if(f.ReadByte()!=-1)throw new InvalidDataException("quest_store_file_changed");return bytes;
    }
    private static byte[] Bytes<T>(T value)=>JsonSerializer.SerializeToUtf8Bytes(value,Json);
    private static T Parse<T>(byte[] bytes)
    {using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=64});Unique(d.RootElement);return JsonSerializer.Deserialize<T>(bytes,Json)??throw new InvalidDataException("quest_store_null_json");}
    private static void Unique(JsonElement e)
    {if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("quest_store_duplicate_json");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);}
    private static void SyncDirectory(string path)=>QuestStoreDurability.SyncDirectory(path);
    // JSON must preserve the exact same ordinal item-key identity used by the model and host.
    // Culture-sensitive default ImmutableSortedDictionary deserialization can merge distinct UTF16 keys.
    private sealed class OrdinalInventoryConverter:JsonConverter<ImmutableSortedDictionary<string,int>>
    {
        public override ImmutableSortedDictionary<string,int> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
        {
            if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException("quest_store_inventory_object_required");
            var values=ImmutableSortedDictionary.CreateBuilder<string,int>(StringComparer.Ordinal);
            while(reader.Read()&&reader.TokenType!=JsonTokenType.EndObject)
            {
                if(reader.TokenType!=JsonTokenType.PropertyName)throw new JsonException("quest_store_inventory_key_required");
                string key=reader.GetString()!;
                if(!reader.Read()||reader.TokenType!=JsonTokenType.Number||!reader.TryGetInt32(out int quantity))throw new JsonException("quest_store_inventory_integer_required");
                if(values.Count>=4096||values.ContainsKey(key))throw new JsonException("quest_store_inventory_duplicate_or_budget");
                values.Add(key,quantity);
            }
            if(reader.TokenType!=JsonTokenType.EndObject)throw new JsonException("quest_store_inventory_unclosed");
            return values.ToImmutable();
        }
        public override void Write(Utf8JsonWriter writer,ImmutableSortedDictionary<string,int> value,JsonSerializerOptions options)
        {
            writer.WriteStartObject();foreach(var item in value.OrderBy(p=>p.Key,StringComparer.Ordinal))writer.WriteNumber(item.Key,item.Value);writer.WriteEndObject();
        }
    }
    private sealed class MapHashConverter:JsonConverter<ImmutableSortedDictionary<uint,string>>
    {
     public override ImmutableSortedDictionary<uint,string> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options){if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException("map_hashes_object");var b=ImmutableSortedDictionary.CreateBuilder<uint,string>();while(reader.Read()&&reader.TokenType!=JsonTokenType.EndObject){if(reader.TokenType!=JsonTokenType.PropertyName)throw new JsonException("map_hash_key");string k=reader.GetString()!;if(!uint.TryParse(k,out var key)||key.ToString(System.Globalization.CultureInfo.InvariantCulture)!=k||b.ContainsKey(key)||b.Count>=31||!reader.Read()||reader.TokenType!=JsonTokenType.String)throw new JsonException("map_hash_duplicate_noncanonical_budget");b.Add(key,reader.GetString()!);}return b.ToImmutable();}
     public override void Write(Utf8JsonWriter w,ImmutableSortedDictionary<uint,string> value,JsonSerializerOptions o){w.WriteStartObject();foreach(var p in value)w.WriteString(p.Key.ToString(System.Globalization.CultureInfo.InvariantCulture),p.Value);w.WriteEndObject();}
    }
    private sealed class MapPartitionConverter:JsonConverter<ImmutableSortedDictionary<uint,CombatMutation>>
    {
     public override ImmutableSortedDictionary<uint,CombatMutation> Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
     {
      if(reader.TokenType!=JsonTokenType.StartObject)throw new JsonException("maps_object");var b=ImmutableSortedDictionary.CreateBuilder<uint,CombatMutation>();
      while(reader.Read()&&reader.TokenType!=JsonTokenType.EndObject){if(reader.TokenType!=JsonTokenType.PropertyName)throw new JsonException("map_key");string k=reader.GetString()!;if(!uint.TryParse(k,out var key)||key.ToString(System.Globalization.CultureInfo.InvariantCulture)!=k||b.ContainsKey(key)||b.Count>=31||!reader.Read())throw new JsonException("map_duplicate_noncanonical_budget");b.Add(key,JsonSerializer.Deserialize<CombatMutation>(ref reader,options)??throw new JsonException("map_null"));}return b.ToImmutable();
     }
     public override void Write(Utf8JsonWriter writer,ImmutableSortedDictionary<uint,CombatMutation> value,JsonSerializerOptions options){writer.WriteStartObject();foreach(var p in value){writer.WritePropertyName(p.Key.ToString(System.Globalization.CultureInfo.InvariantCulture));JsonSerializer.Serialize(writer,p.Value,options);}writer.WriteEndObject();}
    }
    private sealed record Marker
    {[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? KillExperienceManifestSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? OrdinaryGroundManifestSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? Default1267ManifestSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? GsFreshManifestSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public GsFreshIdentity? GsFreshIdentity{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? CombinedManifestSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? OrdinaryCreationPolicyId{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? OrdinaryCreatedName{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? OrdinaryNamePolicyId{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public int? OrdinaryCreatedCareer{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public int? GenericCreatedCareer{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? GenericDeploymentSha256{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public string? GenericPolicyVersion{get;init;}public required string LevelTableSha256{get;init;}public required string LevelPolicyVersion{get;init;}public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required string CharacterId{get;init;}public required string GenesisCommitSha256{get;init;}public required string Quest1202SourceSha256{get;init;}public required string Quest1203SourceSha256{get;init;}public required string Quest1203PolicyId{get;init;}public required string CombatPolicySha256{get;init;}public required string RegistrySha256{get;init;}}
    private sealed record CommitRecord
    {public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required long Sequence{get;init;}public required string PreviousCommitSha256{get;init;}public required string AggregateFile{get;init;}public required string AggregateSha256{get;init;}public required string QuestCheckpointSha256{get;init;}public required string InventorySha256{get;init;}}
    private sealed record Aggregate
    {[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryKillExperiencePartition? KillExperience{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryGroundPartition? Ground{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public GsFreshPartition? GsStarter{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public ReviewedGuides1267Partition? ReviewedGuides1267{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public MultiPartEquipmentPartition? MultiEquipment{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public TrainingEquipmentState? Equipment{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryPosePartition? OrdinaryPoses{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryPlayerLife? PlayerLife{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public GenericRootProgress? GenericRoot{get;init;}public required LevelProgress LevelProgress{get;init;}public required int SchemaVersion{get;init;}public required string Profile{get;init;}public required string DurabilityContract{get;init;}public required string PolicySha256{get;init;}public required long StoreRevision{get;init;}public required string CharacterId{get;init;}public required string Name{get;init;}public required QuestWorldPosition Position{get;init;}public required ImmutableSortedDictionary<string,int> Inventory{get;init;}public required JsonElement QuestSnapshot{get;init;}public required KillQuestProgress KillQuest{get;init;}public required GuideQuestProgress GuideQuest{get;init;}public required ImmutableSortedDictionary<uint,string> MapHashes{get;init;}public required long ConnectionGeneration{get;init;}public required string RegistrySha256{get;init;}}
}
