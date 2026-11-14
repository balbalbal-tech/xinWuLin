using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewQuest1201.Persistence.Durability;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Fresh explicit combat envelope. The existing readonly/1201/ordinary/Blade stores are never opened here.
public sealed class NewConfiguredManualLevelWorldSave:INewConfiguredWorldPersistence,INewConfiguredQuestPersistence
{
    public const string TokenFile="all31manuallevel.access-token",Marker="all31manuallevel-world.profile.json";
    internal NewDefault1267WorldSelection? Default1267Selection{get;}
    public FreshCombatQuestStore Aggregate{get;}public PinnedPolicy Policy{get;}public All31Registry Registry{get;}
    public IQuestStateStore QuestStore=>Aggregate.Quest1201View(OwnerLease??throw new InvalidOperationException("all31manuallevel_owner_required"));public AggregateLease? OwnerLease{get;private set;}
    private readonly FileStream lease;private readonly string token;private readonly NewConfiguredWorldCatalog catalog;
    internal NewGenericTalk1204SourceBinding? GenericTalkBinding{get;}
    internal NewTalkFamilyBinding? TalkFamilyBinding{get;}
    internal NewTalkFamilyBinding? DefaultGenericBinding{get;}
    internal NewKillTaskBinding? DefaultGenericKillBinding{get;}
    internal NewGuide1206Binding? DefaultGenericGuideBinding{get;}
    internal string? DefaultGenericIdentity{get;}
    internal NewTalkKillStartup? TalkKill{get;}
    internal NewFieldProactiveConfiguration? ProactiveConfiguration{get;}
    internal NewConfiguredOrdinaryProximityPolicy? OrdinaryProximityPolicy{get;}
    public bool IsFaulted=>Aggregate.IsFaulted;
    public bool IsRuntimeFieldProfile=>Aggregate.IsRuntimeFieldProfile;
    public bool IsRuntimePrototypeProfile=>Aggregate.RuntimePrototypePolicy is not null||Aggregate.RuntimeMapPolicies is not null;
    internal NewFieldPrototypePolicySet? PrototypeFieldConfiguration{get;}
    public bool IsRuntimeFullRosterProfile=>Aggregate.RuntimePrototypePolicy?.IsFullRosterV3==true;
    internal NewFieldV3PolicySet? FullRosterFieldConfiguration{get;}
    public bool IsRuntimeMapScopedProfile=>Aggregate.RuntimeMapPolicies is not null;
    internal NewMapScopedFieldPolicyBundle? MapScopedFieldConfiguration{get;}
    internal NewFieldMonsterSkillConfiguration? FieldConfiguration{get;private set;}
    internal void ConfigureField(NewFieldMonsterSkillConfiguration value){if(!IsRuntimeFieldProfile||!value.Enabled||FieldConfiguration is not null)throw new InvalidOperationException("field_explicit_enabled_configuration_once");FieldConfiguration=value;}
    internal NewFieldPlayerHealthConfiguration? PlayerHealthConfiguration{get;private set;}
    internal void ConfigurePlayerHealth(NewFieldPlayerHealthConfiguration value){if(value.IsMapOwned){value.RequireBundle(MapScopedFieldConfiguration??throw new InvalidOperationException("player_health_owned_bundle_required"));_=MapScopedFieldConfiguration.RequireMap(Position.ClientMapId);}if(value.IsMapOwned!=IsRuntimeMapScopedProfile||(!IsRuntimeFieldProfile&&!IsRuntimePrototypeProfile)||(FieldConfiguration is null&&PrototypeFieldConfiguration is null&&FullRosterFieldConfiguration is null&&MapScopedFieldConfiguration is null)||!value.Enabled||PlayerHealthConfiguration is not null)throw new InvalidOperationException("player_health_explicit_enabled_field_once");PlayerHealthConfiguration=value;}
    public long ConnectionGeneration{get;private set;}
    public NewConfiguredWorldPosition Position=>NewConfiguredQuest1201Save.World(Aggregate.Read().Position);
    public NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,false){}
    public NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,bool runtimeField):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,runtimeField,null,null){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewFieldPrototypeStartup prototype):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,true,prototype,null){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewFieldV3Startup fullRoster):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,true,null,fullRoster){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewMapScopedFieldStartup mapScoped,NewFieldPlayerHealthConfiguration? mapHealth=null,NewFieldProactiveConfiguration? proactive=null):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,true,null,null,mapScoped,null,mapHealth,proactive:proactive){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewGenericTalk1204Startup generic):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,false,null,null,null,generic){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewTalkFamilyStartup family):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,false,null,null,family:family){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewTalkKillStartup composite):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,false,null,null,composite:composite){}
    internal NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,NewDefaultGenericQuestStartup normal,OrdinaryGenericFreshCreationPolicy? creation=null,NewConfiguredOrdinaryProximityPolicy? proximity=null,bool trainingEquipment=false,bool trainingDamage=false,bool multiPartEquipment=false,XinWuLin.GenericNewQuest.Deployment? combinedReviewed=null,bool combinedRebind=false,NewDefault1267WorldSelection? default1267=null,bool killExperience=false):this(directory,catalog,start,policyFile,registryFile,populationSha,npcSha,false,null,null,normal:normal,normalCreation:creation,trainingEquipment:trainingEquipment,trainingDamage:trainingDamage,multiPartEquipment:multiPartEquipment,combinedReviewed:combinedReviewed,combinedRebind:combinedRebind,default1267:default1267,killExperience:killExperience){OrdinaryProximityPolicy=proximity;}
    private NewConfiguredManualLevelWorldSave(string directory,NewConfiguredWorldCatalog catalog,uint start,string policyFile,string registryFile,string populationSha,string npcSha,bool runtimeField,NewFieldPrototypeStartup? prototype,NewFieldV3Startup? fullRoster,NewMapScopedFieldStartup? mapScoped=null,NewGenericTalk1204Startup? generic=null,NewFieldPlayerHealthConfiguration? mapHealth=null,NewTalkFamilyStartup? family=null,NewTalkKillStartup? composite=null,NewFieldProactiveConfiguration? proactive=null,NewDefaultGenericQuestStartup? normal=null,OrdinaryGenericFreshCreationPolicy? normalCreation=null,bool trainingEquipment=false,bool trainingDamage=false,bool multiPartEquipment=false,XinWuLin.GenericNewQuest.Deployment? combinedReviewed=null,bool combinedRebind=false,NewDefault1267WorldSelection? default1267=null,bool killExperience=false)
    {
        bool combined=combinedReviewed is not null;
        if(default1267 is not null){default1267.Require(normal);if(trainingEquipment||trainingDamage||multiPartEquipment||combined||combinedRebind||runtimeField||normalCreation?.Named!=true)throw new InvalidDataException("default1267_world_explicit_exclusive");}
        Default1267Selection=default1267;
        if(killExperience&&(default1267 is not null||trainingEquipment||trainingDamage||multiPartEquipment||combined||combinedRebind||runtimeField||normal is null||normalCreation?.Named!=true))throw new InvalidDataException("kill_experience_world_explicit_exclusive");
        if(combinedRebind&&!combined)throw new InvalidDataException("rebind_world_reviewed_required");
        if(combined){XinWuLin.GenericNewQuest.ReviewedGuide1267Admission.Require(combinedReviewed!);if(combinedReviewed!.Sha256!=FreshCombatQuestStore.CombinedGuideDeploymentSha256)throw new InvalidDataException("combined_world_reviewed_source");}
        if((trainingEquipment?1:0)+(trainingDamage?1:0)+(multiPartEquipment?1:0)+(combined?1:0)>1)throw new InvalidDataException("training_profile_exclusive");
        if((trainingEquipment||trainingDamage||multiPartEquipment||combined)&&(normal is null||normalCreation?.Named!=true||runtimeField))throw new InvalidDataException("training_equipment_normal_named_fresh_only");
        if(proactive?.Enabled==true&&(mapScoped is null||mapHealth is null||!mapHealth.Enabled||!mapHealth.IsMapOwned||!mapHealth.WindupImpactEnabled))throw new InvalidDataException("NEW_proactive_v4_owned_windup_health_required");
        ProactiveConfiguration=proactive?.Enabled==true?proactive:null;
        if(mapHealth is not null&&(mapScoped is null||!mapHealth.IsMapOwned))throw new InvalidDataException("player_health_owned_bundle_constructor_required");
        if((prototype is not null?1:0)+(fullRoster is not null?1:0)+(mapScoped is not null?1:0)>1)throw new InvalidDataException("field_mode_mutually_exclusive");
        if(generic is not null){if(runtimeField||start!=1||prototype is not null||fullRoster is not null||mapScoped is not null)throw new InvalidDataException("generic1204_explicit_fresh_map1_nonfield_only");GenericTalkBinding=generic.Binding;}
        if(composite is not null){if(runtimeField||start!=1||prototype is not null||fullRoster is not null||mapScoped is not null||generic is not null||family is not null||mapHealth is not null)throw new InvalidDataException("talk_kill_fresh_map1_ordinary_only");TalkKill=composite;}
        if(family is not null){if(runtimeField||start!=1||prototype is not null||fullRoster is not null||mapScoped is not null||generic is not null)throw new InvalidDataException("talk_family_fresh_map1_nonfield_only");TalkFamilyBinding=family.Binding;}
        if(normal is not null){if(runtimeField||prototype is not null||fullRoster is not null||mapScoped is not null||generic is not null||family is not null||composite is not null||mapHealth is not null)throw new InvalidDataException("default_generic_ordinary_root_only");DefaultGenericBinding=normal.Binding;DefaultGenericKillBinding=normal.KillBinding;DefaultGenericIdentity=normal.Identity;DefaultGenericGuideBinding=normal.GuideBinding;normalCreation??=OrdinaryGenericFreshCreationPolicy.Create();}
        uint fieldMap=mapScoped is null?3u:start;
        if(runtimeField&&(start!=fieldMap||catalog.RequirePlayable(fieldMap).ExperimentalNavigation is not null||mapScoped is not null&&!catalog.RequirePlayable(fieldMap).IsWild))throw new InvalidDataException(mapScoped is null?"field_profile_native_map3_only":"field_profile_native_map93_only");
        if(!Path.IsPathFullyQualified(directory)||!Path.IsPathFullyQualified(policyFile)||!Path.IsPathFullyQualified(registryFile))throw new InvalidDataException("all31manuallevel_map1_absolute_profile");
        var actualMaps=catalog.PlayableMaps.Select(m=>m.ClientMapId).Order().ToArray();
        if(!actualMaps.SequenceEqual(All31Registry.AllowedMaps))
            throw new InvalidDataException($"all31_exact_catalog_population_scope:catalogHistoricalId={All31Registry.MapConfigurationSha256};catalogContentIdentity={catalog.IdentitySha256};populationHistoricalId={All31Registry.PopulationSha256};populationContentIdentity={populationSha};mapIdsExpected=[{string.Join(",",All31Registry.AllowedMaps)}];mapIdsActual=[{string.Join(",",actualMaps)}];missingMapIds=[{string.Join(",",All31Registry.AllowedMaps.Except(actualMaps))}];extraMapIds=[{string.Join(",",actualMaps.Except(All31Registry.AllowedMaps))}]");
        string root=Path.GetFullPath(directory);NewFieldProactiveConfiguration.PreflightRoot(root,ProactiveConfiguration);if(prototype is null&&fullRoster is null&&mapScoped is null)QuestStoreDurability.EnsureSupportedRoot(root);this.catalog=catalog;
        Policy=PinnedPolicy.Load(ReadBytes(policyFile,65536));byte[] registryBytes=ReadBytes(registryFile,8*1024*1024);Registry=All31Registry.Load(registryBytes);
        PrototypeRuntimePolicy? domain=null;MapScopedRuntimePolicySet? domainSet=null;
        if(prototype is not null)
        {
            PrototypeFieldConfiguration=prototype.Bind(Registry);
            domain=PrototypeRuntimePolicy.Create(Registry,PrototypeFieldConfiguration.Identity,PrototypeFieldConfiguration.Actors.Values.Select(x=>new PrototypeRuntimeRule(x.Rule.PrototypeId,x.Rule.SourceModelId,x.Rule.LeashRange)).Distinct().ToArray());
            QuestStoreDurability.EnsureSupportedRoot(root);
        }
        if(fullRoster is not null)
        {
            FullRosterFieldConfiguration=fullRoster.Bind(Registry);
            domain=PrototypeRuntimePolicy.CreateFullRosterV3(Registry,FullRosterFieldConfiguration.Identity,FullRosterFieldConfiguration.Actors.Values.Select(x=>new FullRosterRuntimeRule(x.Rule.PrototypeId,x.Rule.SourceModelId,x.Rule.MotionKind,x.Rule.Attack is not null,x.Rule.LeashRange)).Distinct().ToArray());
            QuestStoreDurability.EnsureSupportedRoot(root);
        }
        if(mapScoped is not null)
        {
            MapScopedFieldConfiguration=mapScoped.Bind(Registry);
            mapHealth?.BindBundle(MapScopedFieldConfiguration);
            ProactiveConfiguration?.BindBundle(MapScopedFieldConfiguration,mapHealth!);
            _=MapScopedFieldConfiguration.RequireMap(start);domainSet=MapScopedFieldConfiguration.Domain;
            foreach(uint member in MapScopedFieldConfiguration.Maps.Keys)
                if(catalog.RequirePlayable(member).ExperimentalNavigation is not null||!catalog.RequirePlayable(member).IsWild)
                    throw new InvalidDataException("field_bundle_native_wild_members_required");
            QuestStoreDurability.EnsureSupportedRoot(root);
        }
        // Historical All31 resource IDs preserve existing schema markers, not verified file digests.
        // Actual parsed inputs are negotiated separately; no marker or commit is rewritten.
        string identity=JsonSerializer.Serialize(new{version=1,profile=domainSet?.SaveProfile??domain?.SaveProfile??(runtimeField?FreshCombatQuestStore.FieldProfile:FreshCombatQuestStore.OrdinaryPlayerLifeProfile),durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,registrySha256=All31Registry.FileSha256,catalogSha256=All31Registry.MapConfigurationSha256,populationSha256=All31Registry.PopulationSha256,npcSourceSha256=npcSha})+"\n";
        if(generic is not null)identity=JsonSerializer.Serialize(new{version=1,profile=NewGenericTalk1204Protocol.Mode,durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,registryIdentity=NewConfiguredJsonInput.SemanticIdentity(registryBytes,32),catalogIdentity=catalog.IdentitySha256,populationIdentity=populationSha,genericBindingIdentity=generic.Binding.Identity})+"\n";
        if(family is not null)identity=JsonSerializer.Serialize(new{version=1,profile=family.Creation.SaveProfile,durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,registryIdentity=NewConfiguredJsonInput.SemanticIdentity(registryBytes,32),catalogIdentity=catalog.IdentitySha256,populationIdentity=populationSha,npcSourceIdentity=npcSha,genericBindingIdentity=family.Binding.Identity,creationIdentity=family.Creation.Identity,createdCareer=family.Creation.CreatedCareer})+"\n";
        if(composite is not null)identity=JsonSerializer.Serialize(new{version=1,profile=composite.Creation.SaveProfile,mode=NewConfiguredKillTask.Mode,durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,registryIdentity=NewConfiguredJsonInput.SemanticIdentity(registryBytes,32),catalogIdentity=catalog.IdentitySha256,populationIdentity=populationSha,npcSourceIdentity=npcSha,genericBindingIdentity=composite.Input.Identity,talkBindingIdentity=composite.TalkBinding.Identity,creationIdentity=composite.Creation.Identity,createdCareer=composite.Creation.CreatedCareer})+"\n";
        if(normal is not null)identity=JsonSerializer.Serialize(new{version=normalCreation!.Named?3:2,schemaVersion=killExperience?24:default1267 is not null?22:combinedRebind?18:combined?16:multiPartEquipment?15:trainingDamage?14:trainingEquipment?13:12,profile=killExperience?FreshCombatQuestStore.KillExperienceProfile:default1267 is not null?FreshCombatQuestStore.Default1267Profile:combinedRebind?FreshCombatQuestStore.CombinedGuideRebindProfile:combined?FreshCombatQuestStore.CombinedGuideEquipmentProfile:multiPartEquipment?FreshCombatQuestStore.MultiPartEquipmentProfile:trainingDamage?FreshCombatQuestStore.TrainingDamageProfile:trainingEquipment?FreshCombatQuestStore.TrainingEquipmentProfile:FreshCombatQuestStore.OrdinaryPlayerLifeProfile,durabilityContract=QuestStoreDurability.ContractId,policySha256=Policy.Sha256,registryIdentity=NewConfiguredJsonInput.SemanticIdentity(registryBytes,32),catalogIdentity=catalog.IdentitySha256,populationIdentity=populationSha,npcSourceIdentity=npcSha,genericBindingIdentity=normal.Identity,creation=normalCreation!.Named?(object)new{normalCreation.Career,normalCreation.Name,normalCreation.NamePolicyId}:new{normalCreation.Career}})+"\n";
        if(killExperience)identity=JsonSerializer.Serialize(new{version=11,schemaVersion=24,profile=FreshCombatQuestStore.KillExperienceProfile,manifest=FreshCombatQuestStore.KillExperienceManifest,worldIdentity=identity})+"\n";
        if(trainingDamage)identity=JsonSerializer.Serialize(new{version=4,schemaVersion=14,profile=FreshCombatQuestStore.TrainingDamageProfile,damagePolicySha256=FreshCombatQuestStore.TrainingDamagePolicySha256,worldIdentity=identity})+"\n";
        if(multiPartEquipment)identity=JsonSerializer.Serialize(new{version=7,schemaVersion=15,profile=FreshCombatQuestStore.MultiPartEquipmentProfile,sessionIdentity=Jianxia2.BusinessHost.SourceItems.MultiPartEquipmentSessionFactory.IdentitySha256,worldIdentity=identity})+"\n";
        if(combined&&!combinedRebind)identity=JsonSerializer.Serialize(new{version=8,schemaVersion=16,profile=FreshCombatQuestStore.CombinedGuideEquipmentProfile,manifest=FreshCombatQuestStore.CombinedGuideEquipmentManifestSha256,sessionIdentity=Jianxia2.BusinessHost.SourceItems.CombinedProfileSessionIdentity.IdentitySha256,reviewed=combinedReviewed!.Sha256,worldIdentity=identity})+"\n";
        if(combinedRebind)identity=JsonSerializer.Serialize(new{version=9,schemaVersion=18,profile=FreshCombatQuestStore.CombinedGuideRebindProfile,manifest=FreshCombatQuestStore.CombinedGuideRebindManifestSha256,sessionIdentity=Jianxia2.BusinessHost.SourceItems.RebindExecutionSessionIdentity.IdentitySha256,reviewed=combinedReviewed!.Sha256,worldIdentity=identity})+"\n";
        if(default1267 is not null)identity=JsonSerializer.Serialize(new{version=10,schemaVersion=22,profile=FreshCombatQuestStore.Default1267Profile,manifest=FreshCombatQuestStore.Default1267Manifest,selection=default1267.Identity,reviewed=default1267.Reviewed.Identity,worldIdentity=identity})+"\n";
        // A new creation policy is an independent root identity; null preserves old marker bytes.
        if(normalCreation?.CreationPolicyId is not null)
        {
            if((!trainingDamage&&!killExperience&&!combined&&default1267 is null)||!normalCreation.Named||normalCreation.CreationPolicyId!=NewOrdinaryCharacterDirectoryContract.CareersV2CreationPolicyId)throw new InvalidDataException("ordinary_creation_policy_domain");
            identity=JsonSerializer.Serialize(new{version=5,creationPolicyId=normalCreation.CreationPolicyId,worldIdentity=identity})+"\n";
        }
        // Source deployment/domain change is not a migration: its exact independent
        // identity rejects old five-task markers before opening any aggregate.
        if(normal?.GuideBinding is not null)
        {
            if(!normal.GuideBinding.QuestIds.SequenceEqual(new uint[]{1206,1209})||!normal.Binding.Deployment.QuestIds.SequenceEqual(new uint[]{1204,1205,1206,1207,1208,1209}))throw new InvalidDataException("ordinary_reviewed_six_guide_domain");
            identity=JsonSerializer.Serialize(new{version=6,guidePolicy=NewGuide1206Policy.Version,guideBindingIdentity=normal.GuideBinding.Identity,worldIdentity=identity})+"\n";
        }
        if(ProactiveConfiguration is not null)identity=ProactiveConfiguration.WrapIdentity(identity);
        var allowed=new HashSet<string>{Marker,TokenFile,"all31manuallevel-world.lease","aggregate"};bool existing=Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any();
        if(existing){foreach(var p in Directory.EnumerateFileSystemEntries(root)){NoLink(p);if(!allowed.Contains(Path.GetFileName(p)))throw new InvalidDataException("all31manuallevel_foreign_save_no_import");}if(!File.Exists(Path.Combine(root,Marker)))throw new InvalidDataException("all31manuallevel_incomplete_no_reset");}
        QuestStoreDurability.PrepareNewDirectory(root);lease=QuestStoreDurability.OpenFile(Path.Combine(root,"all31manuallevel-world.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        try
        {
            if(existing)
            {
                if(Encoding.UTF8.GetString(ReadBytes(Path.Combine(root,Marker),4096))!=identity)throw new InvalidDataException("all31manuallevel_profile_pin");token=Encoding.ASCII.GetString(ReadBytes(Path.Combine(root,TokenFile),128)).Trim();if(token.Length!=64||token.Any(c=>!char.IsAsciiHexDigit(c)))throw new InvalidDataException("all31manuallevel_token_shape");Aggregate=killExperience?FreshCombatQuestStore.OpenKillExperienceFresh(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,normalCreation!):default1267 is not null?FreshCombatQuestStore.OpenDefault1267Fresh(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,default1267.Reviewed.Deployment,normalCreation!):combinedRebind?FreshCombatQuestStore.OpenCombinedGuideRebinding(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,combinedReviewed!,normalCreation!):combined?FreshCombatQuestStore.OpenCombinedGuideEquipment(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,combinedReviewed!,normalCreation!):multiPartEquipment?FreshCombatQuestStore.OpenMultiPartEquipmentGeneric(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,normalCreation!):trainingDamage?FreshCombatQuestStore.OpenTrainingDamageGeneric(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,normalCreation!):trainingEquipment?FreshCombatQuestStore.OpenTrainingEquipmentGeneric(Path.Combine(root,"aggregate"),Policy,Registry,normal!.Binding.Deployment,normalCreation!):normal is not null?FreshCombatQuestStore.OpenOrdinaryGeneric(Path.Combine(root,"aggregate"),Policy,Registry,normal.Binding.Deployment,normalCreation!):composite is not null?FreshCombatQuestStore.OpenGenericTalkFamily(Path.Combine(root,"aggregate"),Policy,Registry,composite.Deployment,composite.Creation):family is not null?FreshCombatQuestStore.OpenGenericTalkFamily(Path.Combine(root,"aggregate"),Policy,Registry,family.Binding.Deployment,family.Creation):generic is not null?FreshCombatQuestStore.OpenGenericTalk1204Career2Test(Path.Combine(root,"aggregate"),Policy,Registry,generic.Binding.Deployment):domainSet is not null?FreshCombatQuestStore.OpenRuntimeMapFields(Path.Combine(root,"aggregate"),Policy,Registry,domainSet):domain is not null?FreshCombatQuestStore.OpenRuntimePrototypeField(Path.Combine(root,"aggregate"),Policy,Registry,domain):runtimeField?FreshCombatQuestStore.OpenRuntimeField(Path.Combine(root,"aggregate"),Policy,Registry):FreshCombatQuestStore.OpenOrdinaryPlayerLife(Path.Combine(root,"aggregate"),Policy,Registry);
            }
            else
            {
                if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!="all31manuallevel-world.lease"))throw new InvalidDataException("all31manuallevel_creation_race");token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
                Aggregate=killExperience?FreshCombatQuestStore.CreateKillExperienceFresh(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,normalCreation!):default1267 is not null?FreshCombatQuestStore.CreateDefault1267Fresh(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,default1267.Reviewed.Deployment,normalCreation!):combinedRebind?FreshCombatQuestStore.CreateCombinedGuideRebinding(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,combinedReviewed!,normalCreation!):combined?FreshCombatQuestStore.CreateCombinedGuideEquipment(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,combinedReviewed!,normalCreation!):multiPartEquipment?FreshCombatQuestStore.CreateMultiPartEquipmentGeneric(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,normalCreation!):trainingDamage?FreshCombatQuestStore.CreateTrainingDamageGeneric(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,normalCreation!):trainingEquipment?FreshCombatQuestStore.CreateTrainingEquipmentGeneric(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal!.Binding.Deployment,normalCreation!):normal is not null?FreshCombatQuestStore.CreateOrdinaryGeneric(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,normal.Binding.Deployment,normalCreation!):composite is not null?FreshCombatQuestStore.CreateGenericTalkFamily(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,composite.Deployment,composite.Creation):family is not null?FreshCombatQuestStore.CreateGenericTalkFamily(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,family.Binding.Deployment,family.Creation):generic is not null?FreshCombatQuestStore.CreateGenericTalk1204Career2Test(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,generic.Binding.Deployment):domainSet is not null?FreshCombatQuestStore.CreateRuntimeMapFields(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,domainSet):domain is not null?FreshCombatQuestStore.CreateRuntimePrototypeField(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry,domain):runtimeField?FreshCombatQuestStore.CreateRuntimeField(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry):FreshCombatQuestStore.CreateOrdinaryPlayerLife(Path.Combine(root,"aggregate"),Policy,NewConfiguredQuest1201Save.Stored(catalog.Entry(start)),Registry);Write(root,TokenFile,token+"\n");Write(root,Marker,identity);QuestStoreDurability.SyncDirectory(root);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(root)!);
            }
            if(!catalog.Contains(Position.ClientMapId,Position.X,Position.Z))throw new InvalidDataException("all31manuallevel_saved_map1_navigation");
        }
        catch{Aggregate?.Dispose();lease.Dispose();throw;}
    }
    public bool Authorize(string value)
    {
        if(Aggregate.IsKillExperienceProfile||Aggregate.IsDefault1267Profile||Aggregate.IsCombinedGuideRebindProfile)return false; // Explicit directory selection only; old token route is not an18 capability.
        bool ok=value is not null&&value.Length==token.Length&&CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(value),Encoding.ASCII.GetBytes(token));
        if(ok)BindAuthorizedOwner();return ok;
    }
    internal bool AuthorizeDirectorySelection(NewOrdinaryCharacterSelectionAuthorization authorization,Stream transport,string? selectionId,string accessToken)
    {
        if(!authorization.Consume(this,transport,selectionId,accessToken))return false;BindAuthorizedOwner();return true;
    }
    private void BindAuthorizedOwner(){var state=Aggregate.Read();OwnerLease=Aggregate.BindAuthenticatedOwner(state.CharacterId);ConnectionGeneration=checked(state.ConnectionGeneration+1);}
    public void Commit(NewConfiguredWorldPosition position)
    {
        if(OwnerLease is null)throw new InvalidOperationException("all31manuallevel_authenticated_owner_required");NewConfiguredWorldContract.Validate(position);
        if(!catalog.Contains(position.ClientMapId,position.X,position.Z))throw new InvalidDataException("all31manuallevel_map1_only");var before=Aggregate.Read();var next=NewConfiguredQuest1201Save.Stored(position);if(next!=before.Position)Aggregate.UpdateWorld(OwnerLease,before,next);
    }
    private static byte[] ReadBytes(string p,int maximum){NoLink(p);using var f=File.OpenRead(p);if(f.Length is <1||f.Length>maximum)throw new InvalidDataException("all31manuallevel_input_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("all31manuallevel_input_changed");return b;}
    private static void NoLink(string p){for(string? q=Path.GetFullPath(p);q is not null;q=Path.GetDirectoryName(q))if((File.Exists(q)||Directory.Exists(q))&&(File.GetAttributes(q)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("all31manuallevel_symlink_forbidden");}
    private static void Write(string root,string name,string value){using var f=QuestStoreDurability.OpenFile(Path.Combine(root,name),FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough);f.Write(Encoding.UTF8.GetBytes(value));f.Flush(true);}
    public void Dispose(){Aggregate.Dispose();lease.Dispose();}
}
