using System.Security.Cryptography;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileMetric;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

// NEW runtime ownership and explicit mobile initialization policy. The stationary
// NPC now owns one recovered fresh root/FIFO; native registration and complete respawn remain unsupported.
internal sealed partial class New_CanonicalCreatureState : IDisposable
{
    internal const string Profile = "new-mobile-ordinary-creature-v1";
    internal const string Policy = Profile + "/state-v1";
// BEGIN GENERATED ORDINARY TEMPLATE CONTRACTS V1
    internal const string CombatTemplateFile = "canonical-creature1183-v1.json";
    internal const string CombatTemplateSha256 = "5ff564508a94f8d8fb9f3fac82145dc5b6a2acd0ebfb16918288bd1d2681e733";
    internal const string LearningTemplateFile = "canonical-creature1449-v1.json";
    internal const string LearningTemplateSha256 = "28116467a320c16b510f98a3630486353b0946c53ad0fb688f5e810fdb68e1ad";
    internal const string Map8TemplateFile = "canonical-creature1797-v1.json";
    internal const string Map8TemplateSha256 = "7b9a649aa68c17a25fe800baaa8849af69cbb2ab579f455a25c2bf51d4f4413a";
    internal const string SecondTemplateFile = "canonical-creature1166-v1.json";
    internal const string SecondTemplateSha256 = "c622ae8d5500ac0f7e978c8b76349e8d434b9c70c7a83d0cbd6538cd40f61f8f";
    internal const string TemplateFile = "canonical-creature1116-v1.json";
    internal const string TemplateSha256 = "1fa49e3c33b6884f9e7420e48d0ac91bb61350eccffeb314ba0cb4511d8164b5";
    internal sealed record TemplateContract(uint MapId, uint SpawnId, bool IsMapDefault, string FileName, string Sha256, Template Template);
    internal static readonly System.Collections.Generic.IReadOnlyList<TemplateContract> TemplateContracts = System.Array.AsReadOnly(new TemplateContract[] {
        new(25u, 24849u, true, TemplateFile, TemplateSha256, new Template("new-canonical-creature-template-v1", "2baf1987c56ad70e17e33201a828c6d32bf3b6bfb9f10ef9206f152a972c8686", "84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e", 24849u, 1116u, 4075u, "\u91ce\u53df\uff08\u6e38\u620f\u6307\u5f15\uff09", 74.41600036621094f, 0.0f, 79.4822998046875f, 270.0f, 0, 80, 1, 0, 0, 0, 3035, 0.0f, 0.0f, 0.0f, 0.0f)),
        new(25u, 24848u, false, SecondTemplateFile, SecondTemplateSha256, new Template("new-canonical-creature-template-v1", "53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7", "56f7ac656c9d57cc616fb5a4d73f1776e5c54054d652c956cfeffde9a7303655", 24848u, 1166u, 4152u, "\u5c71\u6cb3\u5e7b\u5883\u63a5\u5f15\u4eba", 77.2667007446289f, 0.0f, 83.0531997680664f, 180.0f, 0, 80, 1, 0, 0, 0, 0, 0.0f, 0.0f, 0.0f, 0.0f)),
        new(8u, 28732u, false, CombatTemplateFile, CombatTemplateSha256, new Template("new-canonical-creature-template-v1", "53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7", "53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7", 28732u, 1183u, 4058u, "\u65e0\u8d56", 34.099998474121094f, 0.0f, 52.29999923706055f, 270.0f, 0, 9, 2, 0, 0, 0, 0, 0.5f, 1.0f, 360.0f, 360.0f)),
        new(25u, 24860u, false, LearningTemplateFile, LearningTemplateSha256, new Template("new-canonical-creature-template-v1", "2baf1987c56ad70e17e33201a828c6d32bf3b6bfb9f10ef9206f152a972c8686", "84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e", 24860u, 1449u, 4134u, "\u674e\u4e30\u6536", 125.55599975585938f, 0.0f, 52.40060043334961f, 270.0f, 0, 80, 1, 0, 0, 0, 0, 0.0f, 0.0f, 0.0f, 0.0f)),
        new(8u, 45132u, true, Map8TemplateFile, Map8TemplateSha256, new Template("new-canonical-creature-template-v1", "53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7", "98311ba5bbd458b51092674f074d60a664a73bcc8997d681478e8d1f9a0356d3", 45132u, 1797u, 4300u, "\u660e\u6559\u63a5\u5f15\u4eba\u53f8\u884c\u65b9", 14.93239974975586f, 0.0f, 10.260000228881836f, 180.0f, 0, 80, 1, 0, 0, 0, 0, 0.0f, 0.0f, 0.0f, 0.0f)),
    });
// END GENERATED ORDINARY TEMPLATE CONTRACTS V1
    internal sealed record Template(string Schema, string SourceSha256, string DisplaySha256,
        uint SpawnId, uint PrototypeId, uint ModelId, string Name, float X, float Y, float Z,
        float SourceHeadingDegrees, int SourceSpawnLevel, int SourceTemplateLevel,
        int Race, int Camp, int Element, int LeftWeapon, int RightWeapon,
        float TemplateWalkSpeed, float TemplateRunSpeed, float TemplateWalkTurn, float TemplateRunTurn)
    { internal bool EnduranceCamp {get;init;} internal Jianxia2.Shared.MobileConfiguredSpawnDescriptor? ConfiguredSpawn {get;init;} }
    internal sealed record OpaqueSix(int Object32, int Unit32, long Object64, long Locatable64, long Unit64, long Creature64);
    internal sealed record Flags(int Locatable, int UiName, int Aura, int NavAdd, int NavIgnore,
        int Pvp, int PkMode, int TeamSide, int BattleGroup, int CurrentSpellGroup, int SummonSpellId, int CreatureCapabilities);
    internal sealed record Motion(int Mode, float MoveSpeed, float TurnSpeed, float ArmsModifier, float MagicModifier);
    internal sealed record Resources(long Hp, long MaxHp, long Mp, long MaxMp, long Battle, long Shaqi,
        long Juqi, long MaxJuqi, long Ap, long MaxAp, long CooldownFlat, long CooldownPercent);
    internal sealed record Potentials(double Strength, double Energy, double Vitality, double Dexterity, double Observe);
    internal sealed record Ownership(ulong MasterTeam, ulong MasterGuild, ulong DuelTarget);
    internal sealed record Snapshot(object CreationIdentity, object RegionOwner, ObjGuid Guid, InstGuid Instance,
        long Revision, bool Live, long CreatedTimestamp, Template Configuration, OpaqueSix Opaque,
        Flags InstanceFlags, Motion Movement, Resources ResourceState, Potentials PotentialState,
        Ownership Relationships, Vector3f Direction, bool IsDead, bool IsInCombat, Vector3f Position, UnitMove Move);

    private readonly object creation = new();
    private readonly object regionOwner;
    private readonly TimeProvider time;
    private readonly Template configuration;
    private readonly InstGuid instance;
    private readonly long created;
    private TimeSpan lastBuiltElapsed = TimeSpan.Zero;
    private readonly int nativeX, nativeY;
    private readonly byte nativeDirection;
    // Each named value exists on the instance before any serialization. None is
    // recovered from zero-filled output arrays or inferred from constructor CLR defaults.
    private readonly OpaqueSix opaque = new(Object32: 0, Unit32: 0, Object64: 0, Locatable64: 0, Unit64: 0, Creature64: 0);
    private readonly Flags flags = new(Locatable: 0, UiName: 0, Aura: 0, NavAdd: 0, NavIgnore: 0,
        Pvp: 0, PkMode: 0, TeamSide: -1, BattleGroup: 0, CurrentSpellGroup: 0, SummonSpellId: 0, CreatureCapabilities: 0);
    private readonly Motion movement;
    private readonly bool walkDemo;
    private Vector3f? retiredPosition,retiredDirection;
    private readonly Potentials potentials = new(Strength: 0, Energy: 0, Vitality: 0, Dexterity: 0, Observe: 0);
    private readonly Ownership relationships = new(MasterTeam: 0, MasterGuild: 0, DuelTarget: 0);
    private readonly NewOrdinaryNpcRuntime? ordinaryRuntime;
    // Fixed/source display owners never expose ordinary combat/movement runtime APIs.
    private NewOrdinaryNpcRuntime runtime
    {
        get=>ordinaryRuntime??throw new InvalidOperationException("source_display_ordinary_runtime_disabled");
        init=>ordinaryRuntime=value;
    }
    private Resources? retiredResources;
    private bool retiredDead;
    private Resources ReadResources()
    {
        if(retiredResources is {} retired)return retired;
        if(sourceFixedRuntime is not null){var sh=sourceFixedRuntime.InspectEngine();return new(sh.Hp,sh.MaxHp,0,0,0,0,0,0,0,0,0,0);}
        if(sourceRuntime is not null){var sh=sourceRuntime.Inspect();return new(sh.Hp,sh.MaxHp,0,0,0,0,0,0,0,0,0,0);}
        var h=runtime.CaptureHealth();
        return new(h.Hp,h.MaxHp,h.Mp,h.MaxMp,0,0,0,0,0,0,0,0);
    }
    internal sealed record DeathNotice(New_CanonicalCreatureState Owner,object CreationIdentity,object RegionOwner,
        ObjGuid Guid,InstGuid Instance,string Name,OrdinaryNpcDeathEvent Source);
    internal sealed record WalkNotice(New_CanonicalCreatureState Owner,object CreationIdentity,object RegionOwner,ObjGuid Guid,InstGuid Instance,int CommandKind,NewMobileMetricSnapshot Snapshot)
    {
        internal Jianxia2.MobileSourceMovementOrder.New_DispatchProvenance? SourceDispatch {get;init;}
        internal New_OrdinarySuccessfulCommand? SuccessfulCommand {get;init;}
    }
    private long lastDeathTransition;
    private long revision = 1;
    private bool live = true;
    internal ObjGuid Guid => ObjGuid.Create(configuration.SpawnId, 10);
    internal bool Live => live;
    internal Jianxia2.Shared.MobileConfiguredSpawnDescriptor? ConfiguredSpawn=>configuration.ConfiguredSpawn;
    internal Jianxia2.Shared.MobileConfiguredSpawnRole Role=>SourceFixed is not null?Jianxia2.Shared.MobileConfiguredSpawnRole.NonCombatNpc:ConfiguredSpawn?.Role??(configuration.PrototypeId==1183?Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster:Jianxia2.Shared.MobileConfiguredSpawnRole.NonCombatNpc);
    internal Jianxia2.Shared.MobileBladeTargetHealthPolicy? CombatTargetHealth {get;}
    internal object CreationIdentity => creation;
    internal OrdinaryGsAttributes? GsSourceAttributes {get;}
    internal Jianxia2.Shared.MobileNpcHealthDomainV2? GsHealthDomain {get;}
    internal Jianxia2.Shared.MobileNpcLifecycleDomainV1? GsLifecycleDomain {get;}
    internal long CombatMaximumHp=>GsHealthDomain?.MaxHp??CombatTargetHealth?.MaxHp??throw new InvalidOperationException("combat_health_domain_missing");

    internal New_CanonicalCreatureState(Template template, InstGuid instance, object regionOwner,
        TimeProvider time, int nativeX, int nativeY, byte nativeDirection, NewMobileRuntimeRegistry? playerRegistry=null,MetricNavigation? walkNavigation=null,int? stopAfterSteps=null,New_MobileSourcePointProjection? sourceProjection=null,bool practiceWander=false,Jianxia2.Shared.MobileBladeTargetHealthPolicy? targetHealth=null,bool rootEnemyChase=false,OrdinaryGsTemplateAdapters? gsAdapters=null,Jianxia2.Shared.MobileNpcHealthDomainV2? gsHealthDomain=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? gsLifecycleDomain=null)
    {
        ArgumentNullException.ThrowIfNull(template); ArgumentNullException.ThrowIfNull(regionOwner); ArgumentNullException.ThrowIfNull(time);
        ValidateTemplate(template);
        if (instance != InstGuid.Create(1, template.PrototypeId is 1797 or 1183?(ushort)8:(ushort)25, 1) || nativeDirection > 63)
            throw new InvalidDataException("ordinary_creature_region_contract");
        if(template.PrototypeId==1183 && (sourceProjection is null || walkNavigation is not null))throw new InvalidDataException("combat_creature_projected_stationary_owner_required");
        if(targetHealth is not null&&(!Jianxia2.Shared.MobileBladeRootEnduranceContract.IsKnownHealthPolicy(targetHealth)||template.PrototypeId!=1183||sourceProjection is null||
            targetHealth==Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth&&(!template.EnduranceCamp&&template.SpawnId!=28732||template.ModelId!=4058||practiceWander||walkNavigation is not null)))
            throw new InvalidDataException("ordinary_target_health_policy");
        if(template.EnduranceCamp&&(targetHealth!=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth||practiceWander||rootEnemyChase))throw new InvalidDataException("endurance_camp_passive_health_domain");
        CombatTargetHealth=gsHealthDomain is null&&template.PrototypeId==1183?targetHealth??Jianxia2.Shared.MobileBladeRootEnduranceContract.StandardHealth:null;
        GsSourceAttributes=(gsAdapters??OrdinaryGsTemplateAdapters.Current).Resolve(template);
        if(gsHealthDomain is not null)
        {
            Jianxia2.Shared.MobileNpcHealthDomainContract.ValidateDescriptor(gsHealthDomain);
            OrdinaryGsHealthDomains.Current.Require(gsHealthDomain);
            if((template.ConfiguredSpawn is null?template.SpawnId!=28732:template.ConfiguredSpawn.Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)||template.PrototypeId!=1183||template.ModelId!=4058||template.EnduranceCamp||targetHealth is not null||practiceWander||rootEnemyChase||sourceProjection is null||walkNavigation is not null||
                GsSourceAttributes is not {} source||source.BaseHp!=gsHealthDomain.GsBaseHp||source.TemplateKey!=gsHealthDomain.GsTemplateKey||source.Source.RawRowSha256!=gsHealthDomain.GsRowSha256)
                throw new InvalidDataException("ordinary_gs_health_binding");
            GsHealthDomain=gsHealthDomain;
        }
        if(gsLifecycleDomain is not null)
        {
            Jianxia2.Shared.MobileNpcLifecycleDomainContract.RequireHealth(gsLifecycleDomain,GsHealthDomain);
            GsLifecycleDomain=OrdinaryGsLifecycleDomains.Current.Require(gsLifecycleDomain,GsHealthDomain);
        }
        int initialGsHp=GsHealthDomain?.MaxHp??OrdinaryGsTemplateAdapters.InitialHp(GsSourceAttributes,CombatTargetHealth);
        DaxumiTargetDefense=CreateDaxumiTargetDefensePolicy(template,instance,CombatTargetHealth,GsSourceAttributes);
        configuration = template; this.instance = instance; this.regionOwner = regionOwner; this.time = time;
        this.nativeX = nativeX; this.nativeY = nativeY; this.nativeDirection = nativeDirection;
        created = time.GetTimestamp();walkDemo=walkNavigation is not null;
        PracticeWanderEnabled=practiceWander;RootEnemyChaseEnabled=rootEnemyChase;
        if(rootEnemyChase&&(practiceWander||template.SpawnId!=28732||template.PrototypeId!=1183||template.ModelId!=4058||instance.MapId!=8||sourceProjection is null||walkNavigation is not null))throw new InvalidDataException("ordinary_root_enemy_chase_profile");
        if(practiceWander&&(!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,template.SpawnId,true,true)||template.PrototypeId!=1183||template.ModelId!=4058||sourceProjection is null))throw new InvalidDataException("ordinary_wander_profile");
        movement=new(0,walkDemo||practiceWander||rootEnemyChase?4:0,0,0,0);
        runtime=sourceProjection is not null
            ?NewOrdinaryNpcRuntime.CreateProjected(template.SpawnId,checked((int)template.PrototypeId),regionOwner,sourceProjection,new(template.X,template.Z),checked((sbyte)nativeDirection),playerRegistry??throw new InvalidOperationException("ordinary_projected_registry_required"),initialHp:initialGsHp,initialMaxHp:initialGsHp,practiceWander:practiceWander,enduranceTarget:CombatTargetHealth==Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth,rootEnemyChase:rootEnemyChase,enduranceCamp:template.EnduranceCamp,gsHealthDomain:GsHealthDomain,gsLifecycleDomain:GsLifecycleDomain,configuredSpawn:template.ConfiguredSpawn)
            :new(template.SpawnId,checked((int)template.PrototypeId),regionOwner,nativeX,nativeY,checked((sbyte)nativeDirection),hp:initialGsHp,maxHp:initialGsHp,playerRegistry:playerRegistry,walkNavigation:walkNavigation,walkOrigin:walkDemo?new MetricPoint(template.X,template.Z):null,stopAfterSteps:stopAfterSteps);
    }

    internal static New_CanonicalCreatureState CreateProjected(Template template,InstGuid instance,object regionOwner,
        TimeProvider time,byte direction,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,bool practiceWander=false,Jianxia2.Shared.MobileBladeTargetHealthPolicy? targetHealth=null,bool rootEnemyChase=false,Jianxia2.Shared.MobileNpcHealthDomainV2? gsHealthDomain=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? gsLifecycleDomain=null)
    {
        if(world.Map.MobileMapId!=instance.MapId)throw new InvalidOperationException("ordinary_projected_instance_world");
        var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
        var point=projection.Classify(world.Navigation,new(template.X,template.Z))
            ??throw new NotSupportedException("ordinary_template_source_point_outside_supported_wor");
        return new(template,instance,regionOwner,time,point.ClassifiedNativeX,point.ClassifiedNativeY,direction,registry,sourceProjection:projection,practiceWander:practiceWander,targetHealth:targetHealth,rootEnemyChase:rootEnemyChase,gsHealthDomain:gsHealthDomain,gsLifecycleDomain:gsLifecycleDomain);
    }
    internal OrdinaryProjectedInspection InspectProjectedState()=>runtime.InspectProjectedState();

    internal static Template ReadTemplate(string path,uint mapId=25,uint spawnId=0)
    {
        var bytes = Jianxia2.BusinessScripts.BoundedFile.Read(path, 8192);
        var contract = RequireTemplateContract(mapId, spawnId);
        var expected = contract.Sha256;
        var actual = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if (actual != expected)
        {
            // Only Git-style CRLF expansion is portable. The exact original LF hash remains authoritative.
            // Keep BOM, lone CR and every non-newline byte: none is silently accepted or rewritten on disk.
            var normalized = new byte[bytes.Length];
            var count = 0;
            for (var i = 0; i < bytes.Length; i++)
            {
                if (bytes[i] == 13 && i + 1 < bytes.Length && bytes[i + 1] == 10) continue;
                normalized[count++] = bytes[i];
            }
            Array.Resize(ref normalized, count);
            var normalizedHash = Convert.ToHexString(SHA256.HashData(normalized)).ToLowerInvariant();
            if (normalizedHash != expected)
                throw new InvalidDataException($"ordinary_creature_template_identity path={Path.GetFullPath(path)} map={mapId} spawn={spawnId} expected={expected} actual={actual} normalized={normalizedHash} bytes={bytes.Length} normalizedBytes={normalized.Length} utf8Bom={bytes.AsSpan().StartsWith(new byte[]{239,187,191})}");
            bytes = normalized;
        }
        var value = JsonSerializer.Deserialize<Template>(bytes, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, PropertyNameCaseInsensitive = false,
          NumberHandling = JsonNumberHandling.Strict, MaxDepth = 4 })
            ?? throw new InvalidDataException("ordinary_creature_template_missing");
        if (value.PrototypeId != contract.Template.PrototypeId || value.SpawnId != contract.SpawnId)
            throw new InvalidDataException("ordinary_creature_template_route_identity");
        ValidateTemplate(value); return value;
    }
    internal static Template SelectCombatSpawn(Template verified,uint spawnId,bool includeCombatDensity,bool includeCombatField=false)
    {
        ValidateTemplate(verified);
        if(verified.PrototypeId!=1183||verified.SpawnId!=28732||!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,spawnId,includeCombatDensity,includeCombatField))
            throw new InvalidDataException("combat_spawn_template_domain");
        var d=Jianxia2.Shared.MobileOrdinaryDefinitions.ForMap(8,true,includeCombatNpc:true,includeCombatDensity:includeCombatDensity,includeCombatField:includeCombatField).Single(x=>x.SpawnId==spawnId);
        var result=verified with{SpawnId=d.SpawnId,X=d.X,Y=d.Y,Z=d.Z,SourceHeadingDegrees=d.HeadingDegrees};
        ValidateTemplate(result);return result;
    }
    internal static Template SelectEnduranceCampSpawn(Template verified,uint uid)
    {
        ValidateTemplate(verified);
        if(verified.SpawnId!=28732||verified.PrototypeId!=1183||verified.EnduranceCamp)throw new InvalidDataException("endurance_camp_base");
        var d=Jianxia2.Shared.MobileBladeEnduranceCampContract.TargetCatalog.Single(x=>x.SpawnId==uid);
        var value=verified with{SpawnId=d.SpawnId,X=d.X,Y=d.Y,Z=d.Z,SourceHeadingDegrees=d.HeadingDegrees,EnduranceCamp=true};
        ValidateTemplate(value);return value;
    }
    internal static byte CombatDirection(Template value)
    {
        ValidateTemplate(value);
        if(value.PrototypeId!=1183)throw new InvalidDataException("combat_direction_template");
        return value.SourceHeadingDegrees switch {270=>48,90=>16,0=>0,_=>throw new InvalidDataException("combat_direction_source")};
    }
    internal static TemplateContract RequireTemplateContract(uint mapId, uint spawnId = 0)
    {
        // Zero keeps the two existing map-default call sites. Unknown nonzero
        // IDs may not silently borrow another template's pinned identity.
        var contract = TemplateContracts.FirstOrDefault(c => c.MapId == mapId &&
            (spawnId == 0 ? c.IsMapDefault : c.SpawnId == spawnId));
        return contract ?? throw new InvalidDataException("ordinary_creature_template_route");
    }
    private static void ValidateTemplate(Template v)
    {
        ArgumentNullException.ThrowIfNull(v);
        if(v.ConfiguredSpawn is {} descriptor){ValidateConfiguredTemplate(v,descriptor);return;}
        var contract = TemplateContracts.FirstOrDefault(c => c.Template.PrototypeId == v.PrototypeId)
            ?? throw new InvalidDataException("ordinary_creature_template_prototype");
        if (v.EnduranceCamp && v.PrototypeId != 1183)
            throw new InvalidDataException("ordinary_creature_template_camp_domain");
        var definitions = v.EnduranceCamp ? Jianxia2.Shared.MobileBladeEnduranceCampContract.TargetCatalog :
            Jianxia2.Shared.MobileOrdinaryDefinitions.ForMap(contract.MapId, true, true, true, true, true);
        var d = definitions.FirstOrDefault(d => d.SpawnId == v.SpawnId);
        if (d is null || d.PrototypeId != v.PrototypeId || d.ModelId != v.ModelId || d.Name != v.Name ||
            d.LeftWeapon != v.LeftWeapon || d.RightWeapon != v.RightWeapon ||
            (v.PrototypeId != 1183 && v.SpawnId != contract.SpawnId))
            throw new InvalidDataException("ordinary_creature_template_spawn_identity");
        // Existing extracted metadata comes from the SHA-verified build-time
        // resource. Only the existing admitted spawn transform is substituted.
        var expected = contract.Template with { SpawnId = d.SpawnId, X = d.X, Y = d.Y, Z = d.Z,
            SourceHeadingDegrees = d.HeadingDegrees, EnduranceCamp = v.EnduranceCamp };
        if (v != expected) throw new InvalidDataException("ordinary_creature_template_contract");
    }
    internal Snapshot Capture()
    {
        if(SourceFixed is not null)return CaptureFixed();
        if(SourceDisplayOnly)return CaptureSource();
        var resources=ReadResources();var motion=live?runtime.CaptureMotion():null;
        var position=retiredPosition??(motion is {} m?Wire(m.State.Position):new Vector3f(configuration.X,configuration.Y,configuration.Z));
        return new(creation, regionOwner, Guid, instance, revision, live, created,
            configuration, opaque, flags, CaptureLieyangSlowMotion(), resources, potentials, relationships,
            retiredDirection??(motion is {} facing?new(checked((float)facing.State.Facing.X),0,checked((float)facing.State.Facing.Z)):configuration.SourceHeadingDegrees switch {0=>new(0,0,1),90=>new(1,0,0),180=>new(0,0,-1),270=>new(-1,0,0),_=>throw new InvalidDataException("ordinary_source_heading_unsupported")}),live?runtime.CaptureHealth().IsDead:retiredDead,false,position,BuildMove(motion?.State));
    }
    internal Snapshot? FaceIdleTarget(AcceptedCoreFrame frame,Func<NewMobileMetricSnapshot?> resolveTarget)
    {
        if(!live||!walkDemo)return null;
        if(revision==long.MaxValue)throw new OverflowException("ordinary_creature_revision_exhausted");
        var changed=runtime.FaceIdleTarget(frame,resolveTarget);
        if(changed is null)return null;
        revision++;return Capture();
    }
    internal OrdinaryNpcInspection InspectRuntime()=>runtime.Inspect();
    internal void BindFixedLearningSourceScript() => runtime.BindFixedLearningSourceScript();
    internal uint ReadFixedLearningSourceScriptId() => runtime.ReadFixedLearningSourceScriptId();
    internal NewMobileMetricSnapshot? CaptureMotion()=>live&&!SourceDisplayOnly?runtime.CaptureMotion():null;
    internal bool QueueWalkDemoAfterDiscovery()=>live&&walkDemo&&runtime.QueueWalkDemoOnce();
    internal static Vector3f Wire(MetricPoint point)=>new(checked((float)point.X),0,checked((float)point.Z));
    internal static UnitMove BuildMove(MetricState? state)
    {
        if(state is not {Moving:true})return new(){IsMoving=false,IsTurning=false};
        var points=state.RemainingWaypoints.Select(Wire).ToList();
        if(points.Count==0)throw new InvalidOperationException("ordinary_moving_route_missing");
        return new(){IsMoving=true,FacePosition=points[^1],TargetPosition=points[^1],KeepDistance=0,
            MovePathIndex=checked((uint)state.WaypointIndex),Points=points,IsTurning=false};
    }
    internal void ContinueHeartbeat(AcceptedCoreFrame frame,Action<DeathNotice>? onDeath=null,Action<WalkNotice>? onWalk=null)
    {
        if(!live)return;
        if(sourceFixedRuntime is not null){var result=sourceFixedRuntime.Continue(frame);if(!result.FullHeartbeatCompleted)throw new InvalidOperationException("fixed_stationary_heartbeat_incomplete");return;}
        if(sourceRuntime is not null){var result=sourceRuntime.Continue(frame);if(!result.FullHeartbeatCompleted)throw new InvalidOperationException("source_stationary_heartbeat_incomplete");return;}
        var before=ReadResources();var motionRevision=runtime.CaptureMotion()?.State.Revision;
        if(revision==long.MaxValue)throw new OverflowException("ordinary_creature_revision_exhausted");
        var expectedRoot=runtime.Inspect().RootLifetime;var expectedCreation=creation;
        var expectedLifetime=runtime.CaptureMotion()?.State.Lifetime;
        runtime.ContinueWithWalkNotifications(frame,e=>
        {
            if(!live||e.SourceId!=configuration.SpawnId||e.Transition!=lastDeathTransition+1)
                throw new InvalidOperationException("ordinary_death_transition_identity");
            lastDeathTransition=e.Transition; // No retry/replay after the committed source event.
            onDeath?.Invoke(new(this,creation,regionOwner,Guid,instance,configuration.Name,e));
        },notice=>
        {
            var actual=notice.SuccessfulCommand;
            // The original callback and the public post-sync snapshot are distinct.
            // Same-frame arrival217 cannot borrow a preceding command2 proof.
            var proof=live&&ReferenceEquals(expectedCreation,creation)&&expectedLifetime is {} lifetime&&lifetime.Character==Guid.Uid&&
                actual?.MatchesPublication(frame.Context.Frame,expectedRoot,lifetime,notice.CommandKind,notice.Snapshot)==true
                ?Jianxia2.MobileSourceMovementOrder.New_DispatchProvenance.FromKnownSuccessfulCallback(
                    new(frame.Context.Frame,Guid.Uid,creation,notice.CommandKind,true,true,true,true)):null;
            onWalk?.Invoke(new(this,creation,regionOwner,Guid,instance,notice.CommandKind,notice.Snapshot)
                {SourceDispatch=proof,SuccessfulCommand=actual});
        });
        if(ReadResources()!=before||runtime.CaptureMotion()?.State.Revision!=motionRevision)revision++;
    }

    // Caller is the real Host gate. Compare every precondition before the one
    // immutable backing-attribute replacement; stale updates have no write prefix.
    internal void SetHealth(object expectedCreation, long expectedRevision, long hp, long maxHp)
    {
        if(SourceDisplayOnly)throw new InvalidOperationException("source_display_damage_disabled");
        if(walkDemo)throw new InvalidOperationException("ordinary_walk_demo_health_fixed");
        if (!live || !ReferenceEquals(expectedCreation, creation) || expectedRevision != revision)
            throw new InvalidOperationException("ordinary_creature_stale_transaction");
        if (hp < 0 || maxHp < 1 || hp > maxHp || maxHp > 1_000_000)
            throw new ArgumentOutOfRangeException(nameof(hp), "NEW bounded creature health contract");
        long next = checked(revision + 1);
        // NEW no-attacker controlled test input, explicitly direction0 in the
        // verified 64-direction domain. This is not a simulated skill/hit event.
        runtime.SetHealth(checked((int)hp),checked((int)maxHp),controlledLastHitDirection:hp==0?(sbyte)0:null);
        revision = next;
    }
    internal void Retire()
    {
        if (!live) return;
        long next = checked(revision + 1);
        var current=Capture();retiredPosition=current.Position;retiredDirection=current.Direction;retiredResources=ReadResources();retiredDead=SourceDisplayOnly?false:runtime.CaptureHealth().IsDead;if(sourceFixedRuntime is not null)sourceFixedRuntime.Dispose();else if(sourceRuntime is not null)sourceRuntime.Dispose();else runtime.Dispose();live = false; revision = next;
    }
    public void Dispose()=>Retire();
    // 64a2f2..64a3d9: source percent, with its large-max divide-first branch.
    // These stored resources are immutable and restricted to 0<=HP<=max<=1e6.
    internal SourceSubjectState ReadSamplingState()
    {
        if(live)return sourceFixedRuntime?.ReadSamplingState()??sourceRuntime?.ReadSamplingState()??runtime.ReadSamplingState();
        var resources=ReadResources();
        return new(0,live?0:2,0,0,0,new(nativeX,nativeY,nativeDirection,0,
            checked((byte)(resources.MaxHp>10000?resources.Hp/(resources.MaxHp/100):resources.Hp*100/resources.MaxHp))));
    }

    internal bool TryBuildCreate(object expectedRegion, InstGuid expectedInstance, out CreatureCreateBody? body, out string? refusal)
        =>TryBuildCreateCore(expectedRegion,expectedInstance,false,out body,out refusal);
    // Host calls this only for an exact committed FixedOrigin receipt and negotiated identity.
    internal bool TryBuildFixedCreate(object expectedRegion,InstGuid expectedInstance,out CreatureCreateBody? body,out string? refusal)
    {
        if(SourceFixed is null){body=null;refusal="fixed_origin_required";return false;}
        return TryBuildCreateCore(expectedRegion,expectedInstance,true,out body,out refusal);
    }
    private bool TryBuildCreateCore(object expectedRegion,InstGuid expectedInstance,bool fixedOriginAuthorized,out CreatureCreateBody? body,out string? refusal)
    {
        body = null; refusal = null;
        if(SourceFixed is not null&&!fixedOriginAuthorized){refusal="fixed_wire_not_negotiated";return false;}
        if (!live || !ReferenceEquals(expectedRegion, regionOwner) || expectedInstance != instance)
        { refusal = "ordinary_creature_not_current_region"; return false; }
        // No age reset on rediscovery, TTL, wrap or saturation. A bounded-wire
        // refusal belongs to this recipient; Host does not throw it through its timer.
        TimeSpan elapsed = time.GetElapsedTime(created, time.GetTimestamp());
        if (elapsed < lastBuiltElapsed)
        { refusal = "ordinary_creature_clock_reversed"; return false; }
        double milliseconds = elapsed.TotalMilliseconds;
        if (!double.IsFinite(milliseconds) || milliseconds < 0 || milliseconds > uint.MaxValue)
        { refusal = "ordinary_creature_age_outside_wire_domain"; return false; }
        var s = Capture(); uint age = checked((uint)milliseconds);
        var value = new CreatureCreateBody
        {
            Locatable = new() { InstanceGuidConsumedDiscarded = instance,
                Position = s.Position, Direction = s.Direction,
                ModelId = configuration.ModelId, SpawnElapsedMilliseconds = age, LifeTimeMilliseconds = -1,
                MasterGuid = default, MasterName = null, AttachGuid = default, AttachNode = null },
            Unit = new() { CharPrototypeId = configuration.PrototypeId, IsDead = s.IsDead, IsInCombat = s.IsInCombat,
                Move = s.Move,
                Buffs = [], CooldownGroups = new() { Groups = [new(), new(), new()] } },
            Creature = new() { SpawnId = configuration.SpawnId, NameOverride = configuration.Name }
        };
        uint written32 = 0, written64 = 0;
        void I(int index, int raw) { uint bit = 1u << index; if ((written32 & bit) != 0) throw new InvalidOperationException("ordinary_duplicate32"); value.Values32[index] = raw; written32 |= bit; }
        void L(int index, long raw) { uint bit = 1u << index; if ((written64 & bit) != 0) throw new InvalidOperationException("ordinary_duplicate64"); value.Values64[index] = raw; written64 |= bit; }
        void F(int index, float number) => I(index, BitConverter.SingleToInt32Bits(number));
        void D(int index, double number) => L(index, BitConverter.DoubleToInt64Bits(number));
        I(0,s.Opaque.Object32); I(1,s.InstanceFlags.Locatable); I(2,s.InstanceFlags.UiName); I(3,s.Opaque.Unit32);
        I(4,s.Configuration.SourceTemplateLevel); I(5,s.Configuration.Race); I(6,s.Configuration.Camp); I(7,s.Configuration.Element);
        I(8,s.Movement.Mode); F(9,s.Movement.MoveSpeed); F(10,s.Movement.TurnSpeed); F(11,s.Movement.ArmsModifier); F(12,s.Movement.MagicModifier);
        I(13,s.InstanceFlags.Aura); I(14,s.InstanceFlags.NavAdd); I(15,s.InstanceFlags.NavIgnore); I(16,s.InstanceFlags.Pvp);
        I(17,s.InstanceFlags.PkMode); I(18,s.InstanceFlags.TeamSide); I(19,s.InstanceFlags.BattleGroup);
        I(20,s.InstanceFlags.CurrentSpellGroup); I(21,s.InstanceFlags.SummonSpellId); I(22,s.InstanceFlags.CreatureCapabilities);
        I(23,s.Configuration.LeftWeapon); I(24,s.Configuration.RightWeapon);
        L(0,s.Opaque.Object64); L(1,s.Opaque.Locatable64); L(2,s.Opaque.Unit64); L(3,s.ResourceState.Hp); L(4,s.ResourceState.MaxHp);
        L(5,s.ResourceState.Mp); L(6,s.ResourceState.MaxMp); L(7,s.ResourceState.Battle); L(8,s.ResourceState.Shaqi);
        L(9,s.ResourceState.Juqi); L(10,s.ResourceState.MaxJuqi); L(11,s.ResourceState.Ap); L(12,s.ResourceState.MaxAp);
        L(13,s.ResourceState.CooldownFlat); L(14,s.ResourceState.CooldownPercent);
        D(15,s.PotentialState.Strength); D(16,s.PotentialState.Energy); D(17,s.PotentialState.Vitality); D(18,s.PotentialState.Dexterity); D(19,s.PotentialState.Observe);
        L(20,s.Opaque.Creature64); L(21,checked((long)s.Relationships.MasterTeam)); L(22,checked((long)s.Relationships.MasterGuild)); L(23,checked((long)s.Relationships.DuelTarget));
        if (written32 != (1u << 25) - 1 || written64 != (1u << 24) - 1)
            throw new InvalidOperationException("ordinary_creature_incomplete_properties");
        // Successful body construction commits a time observation, not delivery.
        // Keep this watermark even if the later Host enqueue fails or drops.
        lastBuiltElapsed = elapsed;
        body = value; return true;
    }
}
