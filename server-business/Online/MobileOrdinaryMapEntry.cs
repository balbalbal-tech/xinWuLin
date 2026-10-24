using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;

namespace Jianxia2.BusinessHost;

// NEW managed ownership for the bounded selected-configuration ordinary-NPC profiles.
// No template/default values or source/native registration are supplied here.
internal sealed class MobileOrdinaryMapEntry : IDisposable
{
    private readonly New_SourceNpcScriptIdentity? sourceScript;
    private Action? releaseFixedUid;
    internal New_SourceNpcScriptIdentity? SourceScript
    {get{sourceScript?.ValidateCurrentBinding();return sourceScript;}}
    internal uint MapId => Instance.MapId;
    internal Jianxia2.Shared.MobileConfiguredSpawnRole Role=>Creature.Role;
    internal Jianxia2.Shared.MobileConfiguredSpawnDescriptor? ConfiguredSpawn=>Creature.ConfiguredSpawn;
    internal InstGuid Instance { get; }
    internal object RegionOwner { get; }
    internal object CreationIdentity { get; }
    internal bool SourceDisplayOnly=>Creature.SourceDisplayOnly;
    internal New_MobileWorldRegionOwner? LoadedWorld { get; }
    internal New_CanonicalCreatureState Creature { get; }
    internal StableSourceSubject Subject { get; }
    internal NewMobileRuntimeRegistry PlayerRegistry { get; }
    internal StableCurrentRegionSampler Sampler { get; private set; } = null!;

    private MobileOrdinaryMapEntry(New_CanonicalCreatureState creature, InstGuid instance,
        object regionOwner, NewMobileRuntimeRegistry playerRegistry, New_MobileWorldRegionOwner? loadedWorld=null)
    {
        if(loadedWorld is not null && (loadedWorld.IsRetired || loadedWorld.Map.MobileMapId!=instance.MapId))
            throw new InvalidOperationException("ordinary_map_entry_loaded_world_identity");
        LoadedWorld=loadedWorld;
        sourceScript=!creature.SourceDisplayOnly?New_SourceNpcScriptIdentity.Bind(creature,instance,loadedWorld):null;
        Creature = creature; Instance = instance; RegionOwner = regionOwner; PlayerRegistry = playerRegistry;
        var snapshot = creature.Capture();
        if (snapshot.Instance != instance || !ReferenceEquals(snapshot.RegionOwner, regionOwner) ||
            snapshot.Guid.TypeId != 10 || snapshot.Guid.Uid == 0 || !snapshot.Live)
            throw new InvalidOperationException("ordinary_map_entry_identity");
        CreationIdentity = snapshot.CreationIdentity;
        // The callback closes over this one canonical owner, never the Host's active map.
        Subject = new StableSourceSubject(snapshot.Guid.Uid, 0, creature.ReadSamplingState);
    }

    internal static MobileOrdinaryMapEntry Create(New_CanonicalCreatureState.Template template,
        InstGuid instance, TimeProvider time, int nativeX, int nativeY, byte nativeDirection,
        NewMobileRuntimeRegistry playerRegistry)
    {
        ArgumentNullException.ThrowIfNull(playerRegistry);
        if (instance.MapId is not (25 or 8)) throw new ArgumentOutOfRangeException(nameof(instance));
        var owner = new object();
        var creature = new New_CanonicalCreatureState(template, instance, owner, time,
            nativeX, nativeY, nativeDirection, playerRegistry);
        try { return new(creature, instance, owner, playerRegistry); }
        catch { creature.Dispose(); throw; }
    }

    internal static MobileOrdinaryMapEntry CreateProjected(New_CanonicalCreatureState.Template template,
        InstGuid instance,TimeProvider time,byte direction,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,bool practiceWander=false,Jianxia2.Shared.MobileBladeTargetHealthPolicy? targetHealth=null,bool rootEnemyChase=false,Jianxia2.Shared.MobileNpcHealthDomainV2? gsHealthDomain=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? gsLifecycleDomain=null)
    {
        var owner=new object();
        var creature=New_CanonicalCreatureState.CreateProjected(template,instance,owner,time,direction,registry,world,practiceWander,targetHealth,rootEnemyChase,gsHealthDomain,gsLifecycleDomain);
        try{return new(creature,instance,owner,registry,world);}catch{creature.Dispose();throw;}
    }

    internal static MobileOrdinaryMapEntry CreateConfigured(Jianxia2.Shared.MobileConfiguredSpawnDescriptor descriptor,
        InstGuid instance,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,
        Jianxia2.Shared.MobileNpcHealthDomainV2? health=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? lifecycle=null)
    {
        Jianxia2.Shared.MobileConfiguredSpawnCatalog.RequireCanonical(descriptor);
        if(descriptor.MapId!=instance.MapId||descriptor.GsMapId!=world.Descriptor.MapId)throw new InvalidDataException("configured_entry_world");
        if(descriptor.Role==Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)
        {if(health is null||lifecycle is null)throw new InvalidDataException("configured_entry_monster_domain");}
        else if(health is not null||lifecycle is not null)throw new InvalidDataException("configured_entry_noncombat_domain");
        return CreateProjected(New_CanonicalCreatureState.ConfiguredTemplate(descriptor),instance,time,checked((byte)(descriptor.Heading/360*64)),registry,world,gsHealthDomain:health,gsLifecycleDomain:lifecycle);
    }

    internal static MobileOrdinaryMapEntry CreateSource(Jianxia2.Shared.SourceWorld.SourceWorldAttempt attempt,uint uid,
        InstGuid instance,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world)
    {
        var owner=new object();var creature=New_CanonicalCreatureState.CreateSource(attempt,uid,instance,owner,time,registry,world);
        try{return new(creature,instance,owner,registry,world);}catch{creature.Dispose();throw;}
    }

    internal static MobileOrdinaryMapEntry CreateFixed(Jianxia2.Shared.SourceWorld.SourceFixedAdmission admission,uint uid,
        InstGuid instance,TimeProvider time,NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,ISet<uint> occupiedUids,SourceFixedSharedRegionSession? session=null)
    {
        ArgumentNullException.ThrowIfNull(occupiedUids);
        if(uid==0||!occupiedUids.Add(uid))throw new InvalidOperationException("fixed_runtime_uid_not_reserved");
        New_CanonicalCreatureState? creature=null;
        try
        {
            var owner=new object();creature=New_CanonicalCreatureState.CreateFixed(admission,uid,instance,owner,time,registry,world,session);
            session?.BeforeEntryConstructionForTest?.Invoke();
            var entry=new MobileOrdinaryMapEntry(creature,instance,owner,registry,world);
            entry.releaseFixedUid=()=>occupiedUids.Remove(uid);
            return entry;
        }
        catch(Exception original)
        {
            // Failed creation keeps its UID gap. The session retains the canonical
            // cleanup callback even when this MapEntry never returned.
            try{creature?.Dispose();}catch(Exception cleanup){throw new AggregateException("fixed_entry_creation_cleanup",original,cleanup);}
            throw;
        }
    }

    internal void BindMapSampler(StableCurrentRegionSampler sampler)
    {
        ArgumentNullException.ThrowIfNull(sampler);
        if(Sampler is not null)throw new InvalidOperationException("ordinary_map_sampler_already_bound");
        Sampler=sampler;
    }

    internal bool Owns(New_CanonicalCreatureState.DeathNotice notice) =>
        ReferenceEquals(notice.Owner, Creature) && ReferenceEquals(notice.CreationIdentity, CreationIdentity) &&
        ReferenceEquals(notice.RegionOwner, RegionOwner) && notice.Instance == Instance &&
        notice.Guid == Creature.Guid && notice.Source.SourceId == Subject.SourceNpcId;

    public void Dispose()
    {
        Creature.Dispose(); // Registries belong to the Host, not to an NPC.
        Interlocked.Exchange(ref releaseFixedUid,null)?.Invoke();
    }
}

// Entries remain present while their map is inactive. Switching maps changes
// receiver membership only; it must not recreate NPC roots, age or health.
internal sealed class MobileOrdinaryMapEntries : IDisposable
{
    private readonly Dictionary<(uint Map,uint Spawn), MobileOrdinaryMapEntry> entries;
    private bool disposed;
    private Dictionary<StableSourceSubject,MobileOrdinaryMapEntry> bySubject = new(ReferenceEqualityComparer.Instance);
    private HashSet<StableSourceSubject> repeatedSubjects = new(ReferenceEqualityComparer.Instance);
    internal IReadOnlyList<MobileOrdinaryMapEntry> InMapOrder { get; }

    internal MobileOrdinaryMapEntries(IEnumerable<MobileOrdinaryMapEntry> values,bool includeCombatNpc=false,bool includeCombatDensity=false,bool includeCombatField=false,bool includeEnduranceCamp=false,IReadOnlyList<Jianxia2.Shared.MobileConfiguredSpawnDescriptor>? configuredSpawns=null,Jianxia2.Shared.SourceWorld.SourceWorldPlan? sourcePlan=null,SourceRuntimeMapBinding? sourceBinding=null,SourceFixedPopulationPlan? fixedPlan=null)
    {
        ArgumentNullException.ThrowIfNull(values);
        entries = new();
        foreach (var entry in values)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (entries.ContainsKey((entry.MapId,entry.Subject.SourceNpcId)) || entries.Values.Any(prior =>
                prior.Creature.Guid == entry.Creature.Guid || ReferenceEquals(prior.Creature, entry.Creature)))
                throw new InvalidOperationException("ordinary_map_entry_duplicate");
            entries.Add((entry.MapId,entry.Subject.SourceNpcId), entry);
        }
        if((sourcePlan is null)!=(sourceBinding is null))throw new InvalidOperationException("source_entry_binding_required");
        if(sourceBinding is not null)sourceBinding.RequireSourceInventory(sourcePlan!.Map);
        if(entries.Values.Any(e=>e.SourceDisplayOnly&&e.Creature.SourceFixed is null)&&(sourcePlan is null||entries.Values.Count(e=>e.SourceDisplayOnly&&e.Creature.SourceFixed is null)>sourcePlan.Attempts.Count||entries.Values.Any(e=>e.SourceDisplayOnly&&e.Creature.SourceFixed is null&&(e.MapId!=sourceBinding!.MobileMapId||!sourcePlan.Attempts.Any(a=>ReferenceEquals(a,e.Creature.SourceAttempt))))))throw new InvalidOperationException("source_entry_plan_membership");
        var fixedEntries=entries.Values.Where(e=>e.Creature.SourceFixed is not null).ToArray();
        if(fixedEntries.Length>0&&(fixedPlan is null||sourceBinding is null||
            fixedPlan.SourceInventorySha256!=sourcePlan!.SourceInventoryIdentitySha256||
            fixedEntries.Length>fixedPlan.ReadyCount||fixedEntries.Any(e=>e.MapId!=sourceBinding.MobileMapId||
                !fixedPlan.Entries.Any(p=>ReferenceEquals(p.Preallocation,e.Creature.SourceFixed)))))
            throw new InvalidOperationException("fixed_entry_plan_membership");
        if(configuredSpawns is not null)
        {
            foreach(var d in configuredSpawns){Jianxia2.Shared.MobileConfiguredSpawnCatalog.RequireCanonical(d);if(!entries.TryGetValue((d.MapId,d.RuntimeUid),out var e)||!ReferenceEquals(e.ConfiguredSpawn,d))throw new InvalidOperationException("configured_entry_roster");}
            if(entries.Values.Any(e=>e.ConfiguredSpawn is {} d&&!configuredSpawns.Contains(d)))throw new InvalidOperationException("configured_entry_unadmitted");
        }
        foreach(var group in entries.Values.GroupBy(e=>e.MapId))
        {
            if(group.Count(e=>!e.SourceDisplayOnly)>(group.All(e=>e.SourceDisplayOnly)&&sourceBinding is not null&&sourceBinding.MobileMapId==group.Key?0:Jianxia2.Shared.MobileOrdinaryDefinitions.ForMap(group.Key,true,true,includeCombatNpc&&!(configuredSpawns?.Any(d=>d.Role==Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)??false),includeCombatDensity,includeCombatField).Count)+(configuredSpawns?.Count(d=>d.MapId==group.Key)??0)+(includeEnduranceCamp&&group.Key==8?Jianxia2.Shared.MobileBladeEnduranceCampContract.CampTargets:0)||group.Select(e=>e.Instance).Distinct().Count()!=1||group.Any(e=>!ReferenceEquals(e.PlayerRegistry,group.First().PlayerRegistry)))
                throw new InvalidOperationException("ordinary_map_entry_capacity_or_domain");
            var world=group.First().LoadedWorld;
            if(group.Any(e=>!ReferenceEquals(e.LoadedWorld,world)) || world?.IsRetired==true)
                throw new InvalidOperationException("ordinary_map_sampler_exact_loaded_world_required");
            // Source 6d9762 gates World+C and World+10 before region visits.
            // This owner only supports normal6da5a6 loading: both fields receive
            // the verified source map argument. Never use slot or mobile InstGuid.
            // Legacy private fixtures have no loaded World and retain their gates.
            int gate=world?.Descriptor.MapId??0;
            var sampler=new StableCurrentRegionSampler(0,gate,gate,0,0,group.Select(e=>e.Subject));
            foreach(var entry in group)entry.BindMapSampler(sampler);
        }
        InMapOrder = Array.AsReadOnly(entries.Values.GroupBy(e=>e.MapId).Select(g=>g.First()).OrderBy(entry => entry.MapId == 25 ? 0 : 1).ToArray());
        (bySubject,repeatedSubjects)=BuildSubjectIndex(entries.Values);
        // Ownership transfers only when construction completes; the caller owns
        // cleanup of its already-created entries if construction throws.
    }

    internal MobileOrdinaryMapEntry? Find(uint mapId)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return entries.Values.FirstOrDefault(e=>e.MapId==mapId);
    }

    internal IReadOnlyList<MobileOrdinaryMapEntry> ForMap(uint mapId)
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        return Array.AsReadOnly(entries.Values.Where(e=>e.MapId==mapId).ToArray());
    }
    internal MobileOrdinaryMapEntry? Find(uint mapId,uint spawnId)
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        return entries.GetValueOrDefault((mapId,spawnId));
    }

    internal MobileOrdinaryMapEntry? FindSource(uint sourceId)
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        return entries.Values.FirstOrDefault(e=>e.Subject.SourceNpcId==sourceId);
    }
    internal MobileOrdinaryMapEntry? Find(StableSourceSubject subject)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        // Preserve the original first-entry semantics even for repeated subject references.
        if(subject is null)return null;
        return repeatedSubjects.Contains(subject)
            ? entries.Values.FirstOrDefault(entry => ReferenceEquals(entry.Subject,subject))
            : bySubject.GetValueOrDefault(subject);
    }

    private static (Dictionary<StableSourceSubject,MobileOrdinaryMapEntry>,HashSet<StableSourceSubject>) BuildSubjectIndex(IEnumerable<MobileOrdinaryMapEntry> values)
    {
        var index=new Dictionary<StableSourceSubject,MobileOrdinaryMapEntry>(ReferenceEqualityComparer.Instance);
        var repeated=new HashSet<StableSourceSubject>(ReferenceEqualityComparer.Instance);
        foreach(var entry in values)
            if(!index.TryAdd(entry.Subject,entry))repeated.Add(entry.Subject);
        return (index,repeated);
    }

    internal MobileOrdinaryMapEntry? Find(New_CanonicalCreatureState.DeathNotice notice)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        var entry = entries.GetValueOrDefault((notice.Instance.MapId,notice.Guid.Uid));
        return entry is not null && entry.Owns(notice) ? entry : null;
    }

    // NEW explicit practice replacement; never a source in-place revive.
    internal void ValidateCombatReplacement(MobileOrdinaryMapEntry expected)
    {
        ObjectDisposedException.ThrowIf(disposed,this);
        if(expected.SourceDisplayOnly||(expected.ConfiguredSpawn is null?!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(expected.MapId,expected.Subject.SourceNpcId,true,true):expected.Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)||
            !ReferenceEquals(entries.GetValueOrDefault((8u,expected.Subject.SourceNpcId)),expected)||
            InMapOrder.Any(e=>ReferenceEquals(e,expected))||expected.LoadedWorld is not {IsRetired:false})
            throw new InvalidOperationException("combat_rebuild_entry_owner");
    }
    internal void ReplaceRetiredCombatEntry(MobileOrdinaryMapEntry expected,MobileOrdinaryMapEntry replacement)
    {
        ValidateCombatReplacement(expected);
        if(replacement.SourceDisplayOnly||expected.Creature.Live||!replacement.Creature.Live||replacement.MapId!=8||replacement.Subject.SourceNpcId!=expected.Subject.SourceNpcId||
            replacement.ConfiguredSpawn!=expected.ConfiguredSpawn||replacement.Instance!=expected.Instance||!ReferenceEquals(replacement.LoadedWorld,expected.LoadedWorld)||
            !ReferenceEquals(replacement.PlayerRegistry,expected.PlayerRegistry)||!ReferenceEquals(replacement.Sampler,expected.Sampler)||
            ReferenceEquals(replacement.CreationIdentity,expected.CreationIdentity)||ReferenceEquals(replacement.RegionOwner,expected.RegionOwner))
            throw new InvalidOperationException("combat_rebuild_replacement_identity");
        // Build before mutation, preserving the primary dictionary's existing order.
        // Replacement is rare; rebuilding avoids stale references and duplicate-bucket drift.
        var nextIndex=BuildSubjectIndex(entries.Values.Select(entry=>ReferenceEquals(entry,expected)?replacement:entry));
        entries[(8u,expected.Subject.SourceNpcId)]=replacement;
        (bySubject,repeatedSubjects)=nextIndex;
    }

    public void Dispose()
    {
        if (disposed) return;
        List<Exception>? failures = null;
        foreach (var entry in entries.Values)
        {
            try { entry.Dispose(); }
            catch (Exception error) { (failures ??= new()).Add(error); }
        }
        if (failures is not null) throw new AggregateException("ordinary_map_entries_disposal", failures);
        disposed = true;
    }
}
