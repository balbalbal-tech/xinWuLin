using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedCombat.Experience;

namespace Jianxia2.BusinessHost.WantedCombat;

// NEW authoritative owner-bound world. Callers serialize this service with source execution and
// authoritative movement. Source mutations persist in order; only NEW strikes are staged atomically.
internal sealed class WantedWorldService
{
    internal const int MaximumPlayers = 1000, MaximumEntities = 4096, MaximumEntitiesPerOwner = 16;
    internal const int MaximumEventsPerOwner = 64, MaximumEventWireBytes = 24 * 1024, MaximumBytes = 3 * 1024 * 1024;
    internal const int EntityGrowthReserveBytes = 16 * 1024, StrikeGrowthReserveBytes = 4096;
    internal const int PrimaryDeathReserveBytes = 192 * 1024, CompanionDeathReserveBytes = 32 * 1024;
    internal const string TalkScript = "\\script\\task\\killer\\killer_talk.lua";
    private readonly OnlineState _state;
    private readonly WantedCombatProfiles _profiles;
    private readonly OrdinaryExperienceCatalog? _experienceCatalog;
    private readonly Action _save;
    private readonly TimeProvider _clock;
    // Connection transitions are runtime facts. Every new online interval waits one cadence;
    // neither restart nor offline elapsed time creates a backlog of attacks.
    private readonly HashSet<uint> _online = [];
    private readonly Dictionary<uint, DateTimeOffset> _onlineSince = [];
    internal void Detach(uint actorId)
    {
        _online.Remove(actorId);
        _onlineSince.Remove(actorId);
    }
    private bool _saved = true;
    internal bool IsSaved => _saved;

    internal WantedWorldService(OnlineState state, WantedCombatProfiles profiles, Action save, TimeProvider clock,
        OrdinaryExperienceCatalog? experienceCatalog = null)
    {
        _state = state; _profiles = profiles; _save = save; _clock = clock; _experienceCatalog = experienceCatalog;
        if (state.WantedCombat?.ExperiencePolicy is not null && experienceCatalog is null)
            throw new InvalidDataException("wanted_experience_catalog_required_for_loaded_policy");
        Validate(state.WantedCombat, state, profiles, experienceCatalog);
    }
    internal bool RetrySave()
    {
        try { _save(); _saved = true; return true; }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        { _saved = false; return false; }
    }

    internal static IReadOnlyList<uint> Import(OnlineState state, TrustedWantedCombatImport input, WantedCombatProfiles profiles)
    {
        if (input is null || input.Version != 1 || input.ProvenanceKind is not ("new-test-fixture" or "trusted-existing-state") ||
            !Text(input.ProvenanceDescription, 512) || input.Players is not { Count: >= 1 and <= 100 })
            throw new InvalidDataException("wanted_combat_import_schema");
        var next = state.WantedCombat is null ? new StoredWantedCombat
        { ProfileSetId = profiles.ProfileSetId, ConfigurationRevision = profiles.Revision, ConfigurationSha256 = profiles.Sha256 }
            : Copy(state.WantedCombat);
        profiles.RequireBinding(next.ProfileSetId, next.ConfigurationRevision, next.ConfigurationSha256);
        List<uint> ids = [];
        foreach (var entry in input.Players)
        {
            if (entry is null || entry.Profile is null || entry.LingShiCounters is null ||
                next.Players.ContainsKey(entry.CharacterId) || !state.Characters.ContainsKey(entry.CharacterId) ||
                !state.Gameplay.Actors.TryGetValue(entry.CharacterId, out var actor) || entry.CharacterGeneration != actor.Generation ||
                entry.ObservedLevel != actor.Level)
                throw new InvalidDataException("wanted_combat_import_actor");
            entry.Profile.Validate();
            next.Players.Add(entry.CharacterId, new()
            {
                CharacterId = entry.CharacterId, CharacterGeneration = entry.CharacterGeneration,
                ProvenanceKind = input.ProvenanceKind, ProvenanceDescription = input.ProvenanceDescription,
                Profile = entry.Profile, Hp = entry.Hp, Status = entry.Hp == 0 ? "downed" : "alive",
                ObservedLevel = entry.ObservedLevel, Experience = entry.Experience, NextLevelExperience = entry.NextLevelExperience,
                ExperienceObservation = entry.ExperienceObservation, LingShiCounters = new(entry.LingShiCounters),
                AttackRng = NonzeroSeed(), ProbabilityRng = RandomSeed()
            });
            ids.Add(entry.CharacterId);
        }
        Validate(next, state, profiles);
        var old = state.WantedCombat; state.WantedCombat = next;
        try
        {
            OnlineSnapshotCapacity.RequireImportRoom(state);
            if (JsonSerializer.SerializeToUtf8Bytes(next, BusinessStore.Json).Length + SnapshotReserveBytes(state) > MaximumBytes)
                throw new InvalidDataException("wanted_combat_reserved_store_budget");
        }
        catch { state.WantedCombat = old; throw; }
        return ids;
    }

    internal WantedCombatSnapshot Snapshot(uint actorId)
    {
        _state.WantedLifecycles.TryGetValue(actorId, out var lifecycle);
        _state.Gameplay.Actors.TryGetValue(actorId, out var actor);
        var store = _state.WantedCombat;
        StoredWantedCombatPlayer? player = null;
        store?.Players.TryGetValue(actorId, out player);
        var view = player is null || actor is null ? null : new WantedCombatPlayerView(player.Profile.Id, player.Profile.Revision,
            player.Profile.Provenance, Stats(player.Profile.Stats), player.Hp, player.Profile.Stats.MaxHp, actor.Map, actor.X, actor.Y,
            actor.Level, player.Experience, player.NextLevelExperience,
            player.ExperienceFacts is null ? "explicit-known-no-level-change-v1" : ExperienceAuthority.SourcePolicy);
        var entities = store is null ? [] : store.Entities.Values.Where(e => e.OwnerCharacterId == actorId &&
                lifecycle is not null && e.ProfileGeneration == lifecycle.ProfileGeneration && e.EncounterId == lifecycle.Region600?.RegistrationId).OrderBy(e => e.EntityId)
            .Select(e => new WantedCombatEntityView(e.EntityId, e.EntityGeneration, e.TemplateId, e.Kind, e.Name,
                e.Profile.Id, e.Profile.Revision, e.Profile.Provenance, Stats(e.Profile.Stats), e.Map, e.RawWorldX, e.RawWorldY,
                e.Status, e.Hp, e.Profile.Stats.MaxHp, e.DeadlineUtc,
                e.Status == "talk" && e.Script == TalkScript && CanReach(actorId, e) && ActiveLineage(e) && ExternalActionsAllowed(actorId) && player is { Hp: > 0 } &&
                e.DeadlineUtc > _clock.GetUtcNow(),
                e.Status == "fighting" && e.Script == (e.Kind == "main" ? WantedDeathSource.Script : WantedDeathSource.CompanionScript) &&
                CanReach(actorId, e) && ActiveLineage(e) && ExternalActionsAllowed(actorId) && player is { Hp: > 0 } &&
                (player.NextPlayerAttackUtc is null || player.NextPlayerAttackUtc <= _clock.GetUtcNow()) &&
                e.DeadlineUtc > _clock.GetUtcNow() && PrimaryAdmissionAvailable(actorId, e))).ToArray();
        return new(lifecycle?.ProfileGeneration ?? 0, lifecycle?.Revision ?? 0, player?.Revision ?? 0,
            _profiles.ProfileSetId, _profiles.Revision, _profiles.Sha256, view, entities, (player?.NextEventSequence ?? 1) - 1);
    }
    internal IReadOnlyList<WantedCombatEventView> Events(uint actorId) =>
        _state.WantedCombat?.Players.TryGetValue(actorId, out var player) == true ? player.Events.ToArray() : [];

    // Append only once for an already executed source effect. Source invocation ownership and
    // partial-effect recovery stay in WantedLifecycleService; this never replays the callback.
    internal void RecordSourceEffect(uint actorId, string kind, string text, int entityId = 0)
    {
        RequireSaved();
        if (!Text(kind, 64) || text is null || text.Length > 2048)
            throw new InvalidDataException("wanted_combat_source_event_schema");
        var p = Player(actorId); long generation = entityId == 0 ? 0 : RequireNpc(actorId, entityId).EntityGeneration;
        p.Events.Add(new(p.NextEventSequence, "source", entityId, generation, "system", "system", false, 0, 0, 0,
            kind + ": " + text));
        p.NextEventSequence = checked(p.NextEventSequence + 1); p.Revision = checked(p.Revision + 1);
        TrimEvents(p); SaveSourceEffect();
    }

    internal StoredWantedEntity RequireEntity(uint actorId, long entityId, long generation)
    {
        if (entityId is < 1 or > int.MaxValue || generation < 1 ||
            _state.WantedCombat?.Entities.TryGetValue((int)entityId, out var entity) != true || entity is null ||
            entity.OwnerCharacterId != actorId || entity.EntityGeneration != generation ||
            !_state.Gameplay.Actors.TryGetValue(actorId, out var actor) || entity.OwnerCharacterGeneration != actor.Generation)
            throw new InvalidOperationException("wanted_combat_entity_stale_or_not_owned");
        return entity;
    }
    internal StoredWantedEntity RequireNpc(uint actorId, int entityId)
    {
        if (_state.WantedCombat?.Entities.TryGetValue(entityId, out var entity) != true || entity is null)
            throw new InvalidOperationException("wanted_combat_entity_unknown");
        return RequireEntity(actorId, entityId, entity.EntityGeneration);
    }
    internal bool CanTalk(uint actorId, long entityId, long generation)
    {
        var e = RequireEntity(actorId, entityId, generation);
        return Player(actorId).Hp > 0 && e.Status == "talk" && e.Script == TalkScript && ActiveLineage(e) && ExternalActionsAllowed(actorId) && CanReach(actorId, e) &&
            e.DeadlineUtc > _clock.GetUtcNow();
    }
    internal void RequireRequest(uint actorId, WantedCombatTargetRequest request)
    {
        var p = Player(actorId);
        if (!_state.WantedLifecycles.TryGetValue(actorId, out var lifecycle) || request.ProfileGeneration != lifecycle.ProfileGeneration ||
            request.ProfileRevision != lifecycle.Revision || request.CombatRevision != p.Revision)
            throw new InvalidOperationException("wanted_combat_revision_stale");
        _ = RequireEntity(actorId, request.EntityId, request.EntityGeneration);
    }

    internal int SpawnPrimary(uint actorId, long profileGeneration, string encounterId, int templateId, string name,
        int map, int rawX, int rawY, IReadOnlyList<WantedCreationArgument> rawArguments)
    {
        RequirePrimarySpawnAdmission(actorId, profileGeneration, encounterId, templateId);
        var profile = _profiles.RequireMonster(templateId);
        return Spawn(actorId, profileGeneration, encounterId, templateId, name, map, rawX, rawY, rawArguments, profile, "main", 1)[0];
    }
    internal void RequirePrimarySpawnAdmission(uint actorId, long profileGeneration, string encounterId, int templateId)
    {
        RequireSourceReady(actorId, profileGeneration, encounterId); RequirePrimaryRewardRoom(actorId);
        _ = _profiles.RequireMonster(templateId); var store = Store();
        if (store.Entities.Values.Any(e => e.OwnerCharacterId == actorId && e.ProfileGeneration == profileGeneration &&
            e.EncounterId == encounterId && e.Kind == "main"))
            throw new InvalidOperationException("wanted_combat_primary_already_created");
        if (!IdentityRoom(actorId, 6))
            throw new InvalidOperationException("wanted_combat_identity_exhausted");
        RequireEntityRoom(actorId, 6);
        long bytes = JsonSerializer.SerializeToUtf8Bytes(store, BusinessStore.Json).Length;
        if (bytes + SnapshotReserveBytes(_state) + PrimaryDeathReserveBytes + EntityGrowthReserveBytes > MaximumBytes ||
            !OnlineSnapshotCapacity.CanAdmit(_state, PrimaryDeathReserveBytes + EntityGrowthReserveBytes))
            throw new InvalidOperationException("wanted_combat_world_capacity");
    }
    internal void RequirePrimaryDeathAdmission(uint actorId, int entityId)
    {
        RequireSaved(); RequirePrimaryRewardRoom(actorId); var entity = RequireNpc(actorId, entityId);
        if (entity.Kind != "main" || !ActiveLineage(entity)) throw new InvalidOperationException("wanted_combat_encounter_context");
        RequireEntityRoom(actorId, 5);
        var store = Store();
        if (!IdentityRoom(actorId, 5) ||
            JsonSerializer.SerializeToUtf8Bytes(store, BusinessStore.Json).Length + SnapshotReserveBytes(_state, actorId) + PrimaryDeathReserveBytes > MaximumBytes ||
            !OnlineSnapshotCapacity.CanAdmit(_state, PrimaryDeathReserveBytes, spendingLifecycle: actorId))
            throw new InvalidOperationException("wanted_combat_death_capacity");
    }
    internal IReadOnlyList<int> SpawnCompanions(uint actorId, long profileGeneration, string encounterId, int templateId, string name,
        int map, int rawX, int rawY, int count, IReadOnlyList<WantedCreationArgument> rawArguments)
    {
        RequireSourceReady(actorId, profileGeneration, encounterId);
        if (count is < 3 or > 5) throw new InvalidDataException("wanted_combat_companion_count");
        if (!_state.WantedCombat!.Entities.Values.Any(e => e.OwnerCharacterId == actorId && e.ProfileGeneration == profileGeneration &&
            e.EncounterId == encounterId && e.Kind == "main" && e.Death is { State: "dispatching" }))
            throw new InvalidOperationException("wanted_combat_companion_death_context");
        if (_state.WantedCombat.Entities.Values.Any(e => e.OwnerCharacterId == actorId && e.ProfileGeneration == profileGeneration &&
            e.EncounterId == encounterId && e.Kind == "companion"))
            throw new InvalidOperationException("wanted_combat_companions_already_created");
        return Spawn(actorId, profileGeneration, encounterId, templateId, name, map, rawX, rawY, rawArguments,
            _profiles.RequireCompanion(templateId), "companion", count);
    }
    private IReadOnlyList<int> Spawn(uint actorId, long profileGeneration, string encounterId, int templateId, string name,
        int map, int rawX, int rawY, IReadOnlyList<WantedCreationArgument> arguments, WantedCombatProfile profile, string kind, int count)
    {
        if (!Text(name, 128) || map <= 0 || rawX <= 0 || rawY <= 0) throw new InvalidDataException("wanted_combat_spawn_position_or_name");
        ValidateArguments(arguments);
        if (Numeric(arguments[2]) != map || Numeric(arguments[3]) != rawX || Numeric(arguments[4]) != rawY)
            throw new InvalidDataException("wanted_combat_spawn_provenance_position");
        if (Decode(arguments[0]) != SourceTemplateName(templateId, kind) || Decode(arguments[1]) != name || Numeric(arguments[6]) != count)
            throw new InvalidDataException("wanted_combat_spawn_provenance_identity");
        var store = Store();
        if (!IdentityRoom(actorId, count))
            throw new InvalidOperationException("wanted_combat_identity_exhausted");
        var retire = RetirementCandidates(store, actorId, count);
        if (store.Entities.Count - retire.Count + count + ReservedEntitySlots(_state, actorId) > MaximumEntities ||
            store.Entities.Values.Count(e => e.OwnerCharacterId == actorId) - retire.Count + count > MaximumEntitiesPerOwner ||
            JsonSerializer.SerializeToUtf8Bytes(store, BusinessStore.Json).Length + SnapshotReserveBytes(_state, actorId) + (long)count * EntityGrowthReserveBytes > MaximumBytes ||
            !OnlineSnapshotCapacity.CanAdmit(_state, checked(count * EntityGrowthReserveBytes), spendingLifecycle: actorId))
            throw new InvalidOperationException("wanted_combat_world_capacity");
        // Durably burn the entire range before any entity, event or positive ID can be exposed.
        int first = checked((int)store.NextEntityId); long firstGeneration = store.NextEntityGeneration;
        store.NextEntityId += count; store.NextEntityGeneration += count;
        SaveSourceEffect();
        foreach (int retired in retire) store.Entities.Remove(retired);
        var player = Player(actorId); var actor = _state.Gameplay.Actors[actorId]; var now = _clock.GetUtcNow();
        List<int> created = [];
        for (int index = 0; index < count; index++)
        {
            int id = checked(first + index);
            store.Entities.Add(id, new()
            {
                EntityId = id, EntityGeneration = checked(firstGeneration + index), OwnerCharacterId = actorId,
                OwnerCharacterGeneration = actor.Generation, ProfileGeneration = profileGeneration, EncounterId = encounterId,
                TemplateId = templateId, Kind = kind, Name = name, Profile = profile,
                Map = map, RawWorldX = rawX, RawWorldY = rawY, CreationArguments = arguments.ToList(), CreatedUtc = now,
                Status = "talk", Hp = profile.Stats.MaxHp
            });
            var entity = store.Entities[id];
            AddEvent(player, entity, "spawn", "system", "target", false, 0, entity.Hp, entity.Hp, "NEW persisted owned world entity");
            created.Add(id);
        }
        player.Revision = checked(player.Revision + 1);
        SaveSourceEffect();
        return created;
    }

    internal void SetNpcScript(uint actorId, int entityId, string script)
    {
        RequireSaved(); var e = RequireNpc(actorId, entityId);
        if (script is null || script.Length > 256 || script.Any(char.IsControl) ||
            (script.Length != 0 && script is not (TalkScript or WantedDeathSource.Script or WantedDeathSource.CompanionScript)))
            throw new InvalidDataException("wanted_combat_script_not_admitted");
        if (!SameLineage(e) && e.Death is not { State: "dispatching" })
            throw new InvalidOperationException("wanted_combat_source_entity_inactive");
        if (script == WantedDeathSource.CompanionScript && e.Kind != "companion" || script == WantedDeathSource.Script && e.Kind != "main")
            throw new InvalidDataException("wanted_combat_script_kind");
        e.Script = script;
        // This source companion script is the explicit NEW admission to fighting.
        if (script == WantedDeathSource.CompanionScript && e.Hp > 0 && e.Status is "talk" or "fighting")
        { e.Status = "fighting"; e.NextNpcAttackUtc = _clock.GetUtcNow().AddMilliseconds(_profiles.Policy.NpcCadenceMilliseconds); }
        Player(actorId).Revision = checked(Player(actorId).Revision + 1); SaveSourceEffect();
    }
    internal void SetNpcLifeTime(uint actorId, int entityId, int seconds)
    {
        RequireSaved(); var e = RequireNpc(actorId, entityId);
        if (seconds is < 0 or > 86400) throw new InvalidDataException("wanted_combat_lifetime_domain");
        if (!SameLineage(e) && e.Death is not { State: "dispatching" })
            throw new InvalidOperationException("wanted_combat_source_entity_inactive");
        e.DeadlineUtc = _clock.GetUtcNow().AddSeconds(seconds);
        // A corpse's zero lifetime is source cleanup, never erasure of its death receipt.
        if (seconds == 0 && e.Hp > 0) { e.Status = "expired"; e.NextNpcAttackUtc = null; }
        Player(actorId).Revision = checked(Player(actorId).Revision + 1); SaveSourceEffect();
    }
    internal void EnableFighting(uint actorId, int entityId)
    {
        RequireSaved(); var e = RequireNpc(actorId, entityId);
        if (e.Kind != "main" || e.Status != "talk" || e.Script != WantedDeathSource.Script || !ActiveLineage(e) || !CanReach(actorId, e) || Player(actorId).Hp <= 0 ||
            e.DeadlineUtc is null || e.DeadlineUtc <= _clock.GetUtcNow()) throw new InvalidOperationException("wanted_combat_fight_unavailable");
        RequirePrimaryRewardRoom(actorId);
        e.Status = "fighting"; e.NextNpcAttackUtc = _clock.GetUtcNow().AddMilliseconds(_profiles.Policy.NpcCadenceMilliseconds);
        var player = Player(actorId); player.Revision = checked(player.Revision + 1);
        AddEvent(player, e, "source", "system", "target", false, 0, e.Hp, e.Hp, "Source ChangeNpcToFight accepted");
        SaveSourceEffect();
    }

    internal WantedCombatResult Attack(uint actorId, WantedCombatTargetRequest request)
    {
        RequireSaved(); RequireRequest(actorId, request);
        var old = RequireEntity(actorId, request.EntityId, request.EntityGeneration); var player = Player(actorId);
        var now = _clock.GetUtcNow();
        if (!ExternalActionsAllowed(actorId)) return new(false, "wanted_combat_source_recovery_blocked", []);
        if (player.Hp == 0) return new(false, "wanted_combat_player_downed", []);
        if (old.Status != "fighting" || !ActiveLineage(old) || old.Script != (old.Kind == "main" ? WantedDeathSource.Script : WantedDeathSource.CompanionScript))
            return new(false, "wanted_combat_target_not_fighting", []);
        if (old.DeadlineUtc is null) return new(false, "wanted_combat_lifetime_unknown", []);
        if (old.DeadlineUtc <= now) return new(false, "wanted_combat_target_expired", []);
        if (!CanReach(actorId, old)) return new(false, "wanted_combat_target_out_of_range", []);
        if (player.NextPlayerAttackUtc > now) return new(false, "wanted_attack_cooldown", []);
        if (old.Kind == "main") RequirePrimaryDeathAdmission(actorId, old.EntityId);
        long sequence = player.NextEventSequence;
        string? failure = Stage(next =>
        {
            var p = next.Players[actorId]; var e = next.Entities[old.EntityId];
            var strike = Strike(p.Profile.Stats, e.Profile.Stats, e.Hp, p);
            e.Hp = strike.After;
            p.NextPlayerAttackUtc = now.AddMilliseconds(_profiles.Policy.PlayerCooldownMilliseconds);
            AddEvent(p, e, strike.Hit ? "attack" : "miss", "player", "target", strike.Hit, strike.Damage, strike.Before, strike.After, "NEW authoritative ordinary strike");
            if (e.Hp == 0)
            {
                e.Status = "dead"; e.NextNpcAttackUtc = null;
                e.Death = new()
                {
                    ReceiptId = Guid.NewGuid().ToString("N"), EntityId = e.EntityId, EntityGeneration = e.EntityGeneration,
                    OwnerCharacterId = actorId, EncounterId = e.EncounterId, ProfileGeneration = e.ProfileGeneration,
                    SourceScript = e.Script, AtUtc = now
                };
                AddEvent(p, e, "death", "player", "target", false, 0, 0, 0, "Persisted death receipt; source callback pending");
            }
            p.Revision = checked(p.Revision + 1);
        });
        return failure is null ? new(true, "", Events(actorId).Where(e => e.Sequence >= sequence).ToArray()) : new(false, failure, []);
    }

    internal IReadOnlyList<uint> Tick(IReadOnlySet<uint> authenticatedOnlineOwners)
    {
        var now = _clock.GetUtcNow();
        foreach (uint id in _online.Where(id => !authenticatedOnlineOwners.Contains(id)).ToArray()) { _online.Remove(id); _onlineSince.Remove(id); }
        foreach (uint id in authenticatedOnlineOwners) if (_online.Add(id)) _onlineSince[id] = now;
        if (!_saved || _state.WantedCombat is null) return [];
        var changed = new HashSet<uint>();
        bool any = _state.WantedCombat.Entities.Values.Any(e => !WantedRecoveryService.IsIsolated(_state, e.OwnerCharacterId) && !PlayerGrowthService.IsIsolated(_state, e.OwnerCharacterId) && e.Status is "talk" or "fighting" &&
            (e.DeadlineUtc <= now || CanNpcStrike(e, now)));
        if (!any) return [];
        string? failed = Stage(next =>
        {
            foreach (var e in next.Entities.Values.OrderBy(e => e.EntityId))
            {
                if (e.Status is not ("talk" or "fighting") || WantedRecoveryService.IsIsolated(_state, e.OwnerCharacterId) || PlayerGrowthService.IsIsolated(_state, e.OwnerCharacterId)) continue;
                var p = next.Players[e.OwnerCharacterId];
                if (e.DeadlineUtc <= now)
                {
                    e.Status = "expired"; e.NextNpcAttackUtc = null;
                    AddEvent(p, e, "expiry", "system", "target", false, 0, e.Hp, e.Hp, "Source lifetime ended; no source OnDeath");
                    changed.Add(e.OwnerCharacterId); continue;
                }
                if (!CanNpcStrike(e, now) || p.Hp == 0) continue;
                // Schedule from now, never from the old due time. At most one strike per entity per tick.
                e.NextNpcAttackUtc = now.AddMilliseconds(_profiles.Policy.NpcCadenceMilliseconds);
                var strike = Strike(e.Profile.Stats, p.Profile.Stats, p.Hp, p);
                int filtered = FilterIncomingPlayerDamage(e.OwnerCharacterId, "physical", strike.Damage);
                strike = (strike.Hit, filtered, strike.Before, strike.Before - filtered); p.Hp = strike.After;
                AddEvent(p, e, strike.Hit ? "attack" : "miss", "target", "player", strike.Hit, strike.Damage, strike.Before, strike.After, "NEW authoritative NPC cadence strike");
                if (p.Hp == 0)
                {
                    p.Status = "downed";
                    AddEvent(p, e, "source", "system", "player", false, 0, 0, 0, "NEW downed state; no original death penalties or automatic resurrection");
                }
                changed.Add(e.OwnerCharacterId);
            }
            foreach (uint id in changed) next.Players[id].Revision = checked(next.Players[id].Revision + 1);
        });
        return failed is null ? changed.Order().ToArray() : [];
    }

    internal int FilterIncomingPlayerDamage(uint id, string damageKind, int amount)
    { _ = Player(id); return PlayerGrowthService.FilterDamage(_state, id, damageKind, amount); }

    internal void RetireForRecovery(uint id, Action applied)
    {
        RequireSaved();var player=Player(id);
        if(!WantedRecoveryService.IsIsolated(_state,id)||player.Hp!=0||player.Status!="downed"||
            Store().Entities.Values.Any(e=>e.OwnerCharacterId==id&&e.Death is {State:"pending" or "dispatching"}))
            throw new InvalidOperationException("wanted_recovery_cleanup_context");
        // Retire all owned encounter entities without damage, death callbacks or rewards.
        // Never clear the player's existing attack deadline or any source task cooldown.
        foreach(int entity in Store().Entities.Values.Where(e=>e.OwnerCharacterId==id).Select(e=>e.EntityId).ToArray())Store().Entities.Remove(entity);
        player.Revision=checked(player.Revision+1);
        try{applied();SaveSourceEffect();}catch{_saved=false;throw;}
    }
    internal void RestoreRecoveryHp(uint id, Action applied)
    {
        RequireSaved();var player=Player(id);
        if(!WantedRecoveryService.IsIsolated(_state,id)||player.Hp!=0||player.Status!="downed"||Store().Entities.Values.Any(e=>e.OwnerCharacterId==id))
            throw new InvalidOperationException("wanted_recovery_hp_context");
        player.Hp=player.Profile.Stats.MaxHp;player.Status="alive";player.Revision=checked(player.Revision+1);
        try{applied();SaveSourceEffect();}catch{_saved=false;throw;}
    }

    internal IReadOnlyList<StoredWantedDeathReceipt> PendingDeaths(uint actorId) => _state.WantedCombat?.Entities.Values
        .Where(e => e.OwnerCharacterId == actorId && e.Death is { State: "pending" }).OrderBy(e => e.EntityId).Select(e => e.Death!).ToArray() ?? [];
    internal StoredWantedDeathReceipt BeginDeath(uint actorId, long entityId, long generation, string sourceOperationId = "")
    {
        RequireSaved(); var e = RequireEntity(actorId, entityId, generation);
        if (e.Status != "dead" || e.Death is not { State: "pending" } receipt ||
            !_state.WantedLifecycles.TryGetValue(actorId, out var lifecycle) || lifecycle.ProfileGeneration != e.ProfileGeneration ||
            lifecycle.Region600?.RegistrationId != e.EncounterId || receipt.OwnerCharacterId != actorId ||
            receipt.EntityId != e.EntityId || receipt.EntityGeneration != e.EntityGeneration ||
            receipt.ProfileGeneration != e.ProfileGeneration || receipt.EncounterId != e.EncounterId ||
            receipt.SourceScript != (e.Kind == "main" ? WantedDeathSource.Script : WantedDeathSource.CompanionScript))
            throw new InvalidOperationException("wanted_combat_death_not_pending");
        if (sourceOperationId.Length != 0 && (sourceOperationId.Length is not (32 or 64) || sourceOperationId.Any(c => !char.IsAsciiHexDigit(c))))
            throw new InvalidDataException("wanted_combat_death_source_operation");
        receipt.State = "dispatching"; receipt.SourceOperationId = sourceOperationId.Length == 0 ? Guid.NewGuid().ToString("N") : sourceOperationId;
        Player(actorId).Revision = checked(Player(actorId).Revision + 1); SaveSourceEffect();
        return receipt;
    }
    internal void CompleteDeath(uint actorId, long entityId, long generation, bool succeeded, string code)
    {
        RequireSaved(); var e = RequireEntity(actorId, entityId, generation);
        if (e.Death is not { State: "dispatching" } receipt || code is null || code.Length > 256 || code.Any(char.IsControl))
            throw new InvalidOperationException("wanted_combat_death_not_dispatching");
        receipt.State = succeeded ? "completed" : "failed"; receipt.ResultCode = code;
        var p = Player(actorId); p.Revision = checked(p.Revision + 1);
        AddEvent(p, e, "source", "system", "target", false, 0, 0, 0, succeeded ? "Source OnDeath completed once" : "Source OnDeath stopped: " + code);
        SaveSourceEffect();
    }

    internal long GetExperience(uint actorId) => Player(actorId).Experience;
    internal long GetLingShi(uint actorId, int taskId) => Player(actorId).LingShiCounters.TryGetValue(taskId, out long value)
        ? value : throw new InvalidOperationException("wanted_combat_lingshi_unknown");
    internal void SetLingShi(uint actorId, int taskId, long value)
    {
        RequireSaved(); var p = Player(actorId);
        if (!p.LingShiCounters.ContainsKey(taskId) || value is < 0 or > int.MaxValue)
            throw new InvalidDataException("wanted_combat_lingshi_domain");
        p.LingShiCounters[taskId] = value; p.Revision = checked(p.Revision + 1); SaveSourceEffect();
    }
    internal void ModifyExperience(uint actorId, long amount)
    {
        RequireSaved(); var p = Player(actorId); RequirePrimaryRewardRoom(actorId);
        if (amount != ExpectedPrimaryReward(actorId)) throw new InvalidDataException("wanted_combat_experience_source_amount");
        long nextRevision = checked(p.Revision + 1);
        if (p.ExperienceFacts is { } facts)
        {
            var policy = RequireKnownExperience(actorId);
            var result = OrdinaryExperienceProjection.Apply(_experienceCatalog!, p.ObservedLevel, p.Experience, amount,
                facts.Selector, facts.Predicate5, facts.Predicate6, policy.ConfiguredGlobalCap);
            // Native ordinary ModifyExp does not advance the actual actor level.
            // Gate denial and storage saturation are successful source calls with
            // unchanged/limited EXP, not a fabricated full requested award.
            p.Experience = result.After;
        }
        else p.Experience = checked(p.Experience + amount);
        p.Revision = nextRevision; SaveSourceEffect();
    }
    internal void ModifyExperience(uint actorId, double amount)
    {
        if (!double.IsFinite(amount) || amount < 0 || amount > int.MaxValue || Math.Truncate(amount) != amount)
            throw new InvalidDataException("wanted_combat_experience_source_amount");
        ModifyExperience(actorId, checked((long)amount));
    }
    internal void EnsureExperienceCapacity(uint actorId, long expectedReward)
    {
        if (expectedReward != ExpectedPrimaryReward(actorId)) throw new InvalidDataException("wanted_combat_experience_source_amount");
        RequirePrimaryRewardRoom(actorId);
    }
    internal void RequirePrimaryRewardRoom(uint actorId)
    {
        var p = Player(actorId);
        if (p.Hp == 0) throw new InvalidOperationException("wanted_combat_player_downed");
        if (p.ObservedLevel != _state.Gameplay.Actors[actorId].Level)
            throw new InvalidOperationException("wanted_combat_level_observation_stale");
        _ = ExpectedPrimaryReward(actorId);
        if (p.ExperienceFacts is not null) { _ = RequireKnownExperience(actorId); return; }
        if (p.NextLevelExperience - p.Experience <= ExpectedPrimaryReward(actorId))
            throw new InvalidOperationException("wanted_combat_level_advancement_unsupported");
    }
    private KnownExperiencePolicy RequireKnownExperience(uint actorId)
    {
        var p = Player(actorId);
        var policy = Store().ExperiencePolicy ?? throw new InvalidOperationException("wanted_experience_policy_unknown");
        var facts = p.ExperienceFacts ?? throw new InvalidOperationException("wanted_experience_facts_unknown");
        if (_experienceCatalog is null) throw new InvalidOperationException("wanted_experience_catalog_unavailable");
        policy.Validate(); facts.Validate();
        if (policy.CatalogSha256 != _experienceCatalog.Sha256 || p.ObservedLevel is < 1 or > 99 ||
            p.Experience is < 0 or > 2_000_000_000 || p.NextLevelExperience != _experienceCatalog.Threshold(p.ObservedLevel + 1))
            throw new InvalidOperationException("wanted_experience_source_context_invalid");
        return policy;
    }
    private long ExpectedPrimaryReward(uint actorId)
    {
        long level = _state.Gameplay.Actors[actorId].Level;
        // The protected ModifyExp adapter's supported amount is int32. Check before multiplication,
        // creation or lethal effects so a valid imported high level cannot enter an unsupported death.
        if (level < 1 || level > (int.MaxValue / 12L) / level)
            throw new InvalidOperationException("wanted_combat_experience_amount_unsupported");
        return level * level * 12;
    }

    private void RequireSourceReady(uint actorId, long profileGeneration, string encounterId)
    {
        RequireSaved(); _ = Player(actorId);
        if (!Text(encounterId, 128) || !_state.WantedLifecycles.TryGetValue(actorId, out var p) ||
            p.ProfileGeneration != profileGeneration || p.Region600?.RegistrationId != encounterId || p.Tasks[1100] is not (1 or 2))
            throw new InvalidOperationException("wanted_combat_encounter_context");
    }
    private bool SameLineage(StoredWantedEntity e) => _state.WantedLifecycles.TryGetValue(e.OwnerCharacterId, out var p) &&
        p.ProfileGeneration == e.ProfileGeneration && p.Region600?.RegistrationId == e.EncounterId &&
        p.Tasks[1100] is 1 or 2;
    private bool ActiveLineage(StoredWantedEntity e) => SameLineage(e) &&
        _state.WantedLifecycles.TryGetValue(e.OwnerCharacterId, out var p) &&
        (e.Kind == "companion" || p.Tasks[1100] == 1 || e.Status == "dead") &&
        (e.Kind != "main" || p.Tasks[1105] == e.EntityId);
    private bool CanReach(uint actorId, StoredWantedEntity e) => _state.Gameplay.Actors.TryGetValue(actorId, out var actor) &&
        _profiles.Policy.IsWithinAttackRadius(actor.Map, actor.X, actor.Y, e.Map, e.RawWorldX, e.RawWorldY);
    private bool ExternalActionsAllowed(uint actorId) => _saved && !WantedRecoveryService.IsIsolated(_state, actorId) && !PlayerGrowthService.IsIsolated(_state, actorId) && _state.WantedLifecycles.TryGetValue(actorId, out var p) && !p.RecoveryBlocked && !p.RecoveryRequired;
    private bool PrimaryAdmissionAvailable(uint actorId, StoredWantedEntity entity)
    {
        if (entity.Kind != "main") return true;
        try { RequirePrimaryDeathAdmission(actorId, entity.EntityId); return true; }
        catch (Exception e) when (e is InvalidOperationException or InvalidDataException or OverflowException) { return false; }
    }
    private bool CanNpcStrike(StoredWantedEntity e, DateTimeOffset now) => e.Status == "fighting" && e.Hp > 0 &&
        e.DeadlineUtc > now &&
        _onlineSince.TryGetValue(e.OwnerCharacterId, out var since) && now >= since.AddMilliseconds(_profiles.Policy.NpcCadenceMilliseconds) &&
        e.NextNpcAttackUtc <= now && Player(e.OwnerCharacterId).Hp > 0 && ExternalActionsAllowed(e.OwnerCharacterId) && CanReach(e.OwnerCharacterId, e) && ActiveLineage(e);
    private StoredWantedCombat Store() => _state.WantedCombat ?? throw new InvalidOperationException("wanted_combat_profile_unknown");
    private StoredWantedCombatPlayer Player(uint actorId) => Store().Players.TryGetValue(actorId, out var player) ? player :
        throw new InvalidOperationException("wanted_combat_player_profile_unknown");
    private void RequireSaved() { if (!_saved) throw new InvalidOperationException("wanted_combat_save_retry_required"); }
    private void SaveSourceEffect()
    {
        try { Validate(_state.WantedCombat, _state, _profiles, _experienceCatalog); _save(); _saved = true; }
        catch { _saved = false; throw; }
    }
    private string? Stage(Action<StoredWantedCombat> action)
    {
        var old = Store(); long before = OnlineSnapshotCapacity.ProtectedBytes(_state);
        long combatBefore = JsonSerializer.SerializeToUtf8Bytes(old, BusinessStore.Json).Length + SnapshotReserveBytes(_state);
        var next = Copy(old);
        action(next); _state.WantedCombat = next;
        try
        {
            long actualBytes = JsonSerializer.SerializeToUtf8Bytes(next, BusinessStore.Json).Length;
            long combatAfter = actualBytes + SnapshotReserveBytes(_state);
            if (actualBytes > MaximumBytes || (combatAfter > MaximumBytes && combatAfter > combatBefore))
            { _state.WantedCombat = old; return "wanted_combat_world_capacity"; }
            Validate(next, _state, _profiles, _experienceCatalog);
            if (!OnlineSnapshotCapacity.CanCommitStaged(_state, before)) { _state.WantedCombat = old; return "online_snapshot_budget"; }
            _save(); _saved = true; return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { _state.WantedCombat = old; _saved = false; return "wanted_combat_save_failed"; }
        catch { _state.WantedCombat = old; throw; }
    }
    private static List<int> RetirementCandidates(StoredWantedCombat store, uint actorId, int additional)
    {
        int needed = Math.Max(0, store.Entities.Values.Count(e => e.OwnerCharacterId == actorId) + additional - MaximumEntitiesPerOwner);
        return store.Entities.Values.Where(e => e.OwnerCharacterId == actorId &&
                (e.Status == "expired" || e.Status == "dead" && e.Death is { State: "completed" or "failed" }))
            .OrderBy(e => e.EntityId).Take(needed).Select(e => e.EntityId).ToList();
    }
    private void RequireEntityRoom(uint actorId, int additional)
    {
        var store = Store(); int retired = RetirementCandidates(store, actorId, additional).Count;
        if (store.Entities.Count - retired + additional + ReservedEntitySlots(_state, actorId) > MaximumEntities ||
            store.Entities.Values.Count(e => e.OwnerCharacterId == actorId) - retired + additional > MaximumEntitiesPerOwner)
            throw new InvalidOperationException("wanted_combat_entity_capacity");
    }
    private bool IdentityRoom(uint actorId, int additional)
    {
        var store = Store(); long needed = additional + ReservedEntitySlots(_state, actorId);
        return store.NextEntityId <= (long)int.MaxValue - needed + 1 && store.NextEntityGeneration <= long.MaxValue - needed;
    }
    private static bool HasSourceReservation(OnlineState state, StoredWantedEntity e) =>
        e.Death is { State: "pending" or "dispatching" } || (e.Status is "talk" or "fighting" &&
            state.WantedLifecycles.TryGetValue(e.OwnerCharacterId, out var p) && p.ProfileGeneration == e.ProfileGeneration &&
            p.Region600?.RegistrationId == e.EncounterId && p.Tasks[1100] is 1 or 2);
    internal static long SnapshotReserveBytes(OnlineState state, uint? spendingOwner = null) => (state.WantedCombat?.Entities.Values
        .Where(e => e.OwnerCharacterId != spendingOwner && HasSourceReservation(state, e)).GroupBy(e => e.OwnerCharacterId)
        .Sum(group => (long)(group.Any(e => e.Kind == "main") ? PrimaryDeathReserveBytes : CompanionDeathReserveBytes)) ?? 0) +
        (long)state.PlayerGrowth.Values.Count(p => p.CharacterId != spendingOwner && p.Receipt is { Phase: "Reserved" or "ArithmeticApplied" or "CallbackDispatching" }) * 8192;
    private static long ReservedEntitySlots(OnlineState state, uint? spendingOwner = null) => state.WantedCombat?.Entities.Values
        .Where(e => e.OwnerCharacterId != spendingOwner && e.Kind == "main" && HasSourceReservation(state, e) &&
            !state.WantedCombat.Entities.Values.Any(other => other.OwnerCharacterId == e.OwnerCharacterId &&
                other.EncounterId == e.EncounterId && other.ProfileGeneration == e.ProfileGeneration && other.Kind == "companion"))
        .LongCount() * 5 ?? 0;
    private static (bool Hit, int Damage, int Before, int After) Strike(WantedCombatStats attacker, WantedCombatStats target, int hp, StoredWantedCombatPlayer rng)
    {
        int chance = TrainingArithmetic.HitRate(new(attacker.Hit, target.Dodge, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(rng.ProbabilityRng, chance); rng.ProbabilityRng = hit.NextSeed;
        if (!hit.Passed) return (false, 0, hp, hp);
        uint seed = rng.AttackRng;
        unchecked { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; }
        rng.AttackRng = seed;
        int sampled = TrainingArithmetic.SampleAttack(new(attacker.AttackMinimum, attacker.AttackMaximumExclusive, 0, (int)(seed & 0x7fffffffU), AttackOverride.None));
        var factor = TrainingArithmetic.DrawProbability(rng.ProbabilityRng, 100); rng.ProbabilityRng = factor.NextSeed;
        if (!factor.Passed) throw new InvalidOperationException("wanted_combat_factor_invariant");
        var result = TrainingArithmetic.ResolveSettlement(new(TrainingArithmeticContract.NewWantedOrdinaryV1,
            sampled, target.FixedDefense, target.PercentDefense, attacker.PenetrationPercent, attacker.Series, target.Series,
            new(0, 0, 0, 0, 0, 0), new(0, 0), hp, 0, 0, 0), rng.ProbabilityRng);
        rng.ProbabilityRng = result.NextSeed;
        return (true, result.Damage, result.HpBefore, result.HpAfter);
    }
    private static void AddEvent(StoredWantedCombatPlayer player, StoredWantedEntity entity, string kind, string actor, string target,
        bool hit, int damage, int before, int after, string text)
    {
        player.Events.Add(new(player.NextEventSequence, kind, entity.EntityId, entity.EntityGeneration, actor, target, hit, damage, before, after, text));
        player.NextEventSequence = checked(player.NextEventSequence + 1);
        TrimEvents(player);
    }
    private static void TrimEvents(StoredWantedCombatPlayer player)
    {
        if (player.Events.Count > MaximumEventsPerOwner) player.Events.RemoveRange(0, player.Events.Count - MaximumEventsPerOwner);
        while (WireJson.Encode(player.Events).Length > MaximumEventWireBytes) player.Events.RemoveAt(0);
    }
    private static WantedCombatStatsView Stats(WantedCombatStats s) => new(s.MaxHp, s.AttackMinimum, s.AttackMaximumExclusive,
        s.Hit, s.Dodge, s.FixedDefense, s.PercentDefense, s.PenetrationPercent, s.Series);
    private static StoredWantedCombat Copy(StoredWantedCombat value) => JsonSerializer.Deserialize<StoredWantedCombat>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
    private static uint RandomSeed() => BitConverter.ToUInt32(RandomNumberGenerator.GetBytes(4));
    private static uint NonzeroSeed() { uint value = RandomSeed(); return value == 0 ? 0x6d2b79f5U : value; }
    private static bool Text(string? value, int maximum) => value is { Length: > 0 } && value.Length <= maximum && !value.Any(char.IsControl);
    private static long Numeric(WantedCreationArgument a) => a.Kind == "integer" ? a.Integer : a.Kind == "number" &&
        double.IsFinite(a.Number) && Math.Truncate(a.Number) == a.Number && a.Number is >= int.MinValue and <= int.MaxValue
            ? (long)a.Number : throw new InvalidDataException("wanted_combat_creation_argument_number");
    private static void ValidateArguments(IReadOnlyList<WantedCreationArgument>? arguments)
    {
        if (arguments is not { Count: 9 }) throw new InvalidDataException("wanted_combat_creation_arguments");
        foreach (var a in arguments)
        {
            if (a is null || a.BytesBase64 is null || !double.IsFinite(a.Number) ||
                a.Kind is not ("nil" or "integer" or "number" or "string") ||
                (a.Kind != "integer" && a.Integer != 0) || (a.Kind != "number" && a.Number != 0) ||
                (a.Kind != "string" && a.BytesBase64 != "") || a.BytesBase64.Length > 2048)
                throw new InvalidDataException("wanted_combat_creation_argument_schema");
            if (a.Kind == "string")
            {
                try { _ = Convert.FromBase64String(a.BytesBase64); }
                catch (FormatException ex) { throw new InvalidDataException("wanted_combat_creation_argument_bytes", ex); }
            }
        }
        if (arguments[0].Kind != "string" || arguments[1].Kind != "string" ||
            arguments[0].BytesBase64.Length > 512 || arguments[1].BytesBase64.Length > 512 ||
            arguments.Skip(2).Any(a => Numeric(a) is < int.MinValue or > int.MaxValue))
            throw new InvalidDataException("wanted_combat_creation_source_shape");
    }
    private static string SourceTemplateName(int templateId, string kind) => kind == "main"
        ? "杀手" + (templateId - 966).ToString(System.Globalization.CultureInfo.InvariantCulture) : "杀手同伴70";
    private static string Decode(WantedCreationArgument argument)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        try { return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback).GetString(Convert.FromBase64String(argument.BytesBase64)); }
        catch (Exception e) when (e is FormatException or DecoderFallbackException)
        { throw new InvalidDataException("wanted_combat_creation_source_encoding", e); }
    }

    internal static void Validate(StoredWantedCombat? store, OnlineState state, WantedCombatProfiles? profiles = null,
        OrdinaryExperienceCatalog? experienceCatalog = null)
    {
        if (store is null) return;
        if (store.Version != 1 || store.NextEntityId is < 1 or > (long)int.MaxValue + 1 || store.NextEntityGeneration < 1 ||
            !WantedCombatProfiles.ValidIdentifier(store.ProfileSetId) || store.ConfigurationRevision < 1 ||
            store.ConfigurationSha256 is not { Length: 64 } || store.ConfigurationSha256.Any(c => !char.IsAsciiHexDigit(c) || char.IsAsciiLetterUpper(c)) ||
            store.Players is null || store.Players.Count > MaximumPlayers || store.Entities is null || store.Entities.Count > MaximumEntities)
            throw new InvalidDataException("wanted_combat_store_schema");
        profiles?.RequireBinding(store.ProfileSetId, store.ConfigurationRevision, store.ConfigurationSha256);
        store.ExperiencePolicy?.Validate();
        if (store.ExperiencePolicy is { } policy && experienceCatalog is not null && policy.CatalogSha256 != experienceCatalog.Sha256)
            throw new InvalidDataException("wanted_experience_catalog_binding");
        foreach (var (id, p) in store.Players)
        {
            if (p is null || p.CharacterId != id || !state.Characters.ContainsKey(id) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                p.CharacterGeneration != actor.Generation || p.Profile?.Stats is null || p.ProvenanceKind is not ("new-test-fixture" or "trusted-existing-state") ||
                !Text(p.ProvenanceDescription, 512) || p.ObservedLevel != actor.Level || p.ObservedLevel < 1 ||
                p.Hp < 0 || p.Hp > p.Profile.Stats.MaxHp || p.Status != (p.Hp == 0 ? "downed" : "alive") ||
                p.Experience < 0 || p.NextLevelExperience <= 0 ||
                (p.ExperienceFacts is null && p.NextLevelExperience <= p.Experience) || !Text(p.ExperienceObservation, 512) ||
                p.LingShiCounters is not { Count: 6 } || !Enumerable.Range(2320, 6).All(p.LingShiCounters.ContainsKey) ||
                p.LingShiCounters.Values.Any(value => value is < 0 or > int.MaxValue) ||
                p.Revision < 1 || p.AttackRng == 0 || p.NextEventSequence < 1 || p.Events is null || p.Events.Count > MaximumEventsPerOwner ||
                WireJson.Encode(p.Events).Length > MaximumEventWireBytes)
                throw new InvalidDataException("wanted_combat_player_schema");
            p.Profile.Validate();
            if (p.ExperienceFacts is { } facts)
            {
                facts.Validate();
                if (store.ExperiencePolicy is null || p.ObservedLevel is < 1 or > 99 || p.Experience > 2_000_000_000 ||
                    p.NextLevelExperience > 2_000_000_000 ||
                    (experienceCatalog is not null && p.NextLevelExperience != experienceCatalog.Threshold(p.ObservedLevel + 1)))
                    throw new InvalidDataException("wanted_experience_player_binding");
            }
            long previous = p.NextEventSequence - p.Events.Count - 1;
            foreach (var e in p.Events)
            {
                if (e is null || e.Sequence < 1 || e.Sequence != previous + 1 || e.Sequence >= p.NextEventSequence || e.EntityId is < 0 or > int.MaxValue ||
                    e.EntityId >= store.NextEntityId || e.EntityGeneration < 0 || e.EntityGeneration >= store.NextEntityGeneration ||
                    ((e.EntityId == 0 || e.EntityGeneration == 0) && (e.EntityId != 0 || e.EntityGeneration != 0 || e.Actor != "system" || e.Target != "system")) ||
                    e.Kind is not ("spawn" or "attack" or "miss" or "death" or "expiry" or "source") ||
                    e.Actor is not ("system" or "player" or "target") || e.Target is not ("system" or "player" or "target") ||
                    e.Damage < 0 || e.HpBefore < 0 || e.HpAfter < 0 || e.HpAfter > e.HpBefore || e.HpBefore > 1_000_000 ||
                    e.Text is not { Length: > 0 and <= 2114 } || e.Damage != e.HpBefore - e.HpAfter ||
                    (e.Kind == "attack" && (!e.Hit || e.Damage < 1)) || (e.Kind != "attack" && (e.Hit || e.Damage != 0)) ||
                    (e.Kind is "attack" or "miss" && !((e.Actor == "player" && e.Target == "target") || (e.Actor == "target" && e.Target == "player"))) ||
                    (store.Entities.TryGetValue((int)e.EntityId, out var target) && (target is null || target.EntityGeneration != e.EntityGeneration || target.OwnerCharacterId != id)))
                    throw new InvalidDataException("wanted_combat_event_schema");
                previous = e.Sequence;
            }
        }
        var generations = new HashSet<long>();
        foreach (var (id, e) in store.Entities)
        {
            if (e is null || id != e.EntityId || id < 1 || id >= store.NextEntityId || e.EntityGeneration < 1 ||
                e.EntityGeneration >= store.NextEntityGeneration || !generations.Add(e.EntityGeneration) ||
                !store.Players.TryGetValue(e.OwnerCharacterId, out var p) || e.OwnerCharacterGeneration != p.CharacterGeneration ||
                e.ProfileGeneration < 1 || !Text(e.EncounterId, 128) || e.Kind is not ("main" or "companion") ||
                (e.Kind == "main" ? e.TemplateId is < 1036 or > 1039 : e.TemplateId != 1006) || !Text(e.Name, 128) ||
                e.Profile?.Stats is null || e.Map <= 0 || e.RawWorldX <= 0 || e.RawWorldY <= 0 || e.CreatedUtc.Offset != TimeSpan.Zero ||
                e.DeadlineUtc?.Offset is { } offset && offset != TimeSpan.Zero ||
                e.Hp < 0 || e.Hp > e.Profile.Stats.MaxHp || e.Status is not ("talk" or "fighting" or "dead" or "expired") ||
                (e.Status == "dead") != (e.Hp == 0) || (e.Status == "dead") != (e.Death is not null) ||
                e.Script is null || e.Script.Length > 256 || e.Script.Any(char.IsControl) ||
                (e.Script.Length != 0 && e.Script is not (TalkScript or WantedDeathSource.Script or WantedDeathSource.CompanionScript)) ||
                (e.Kind == "main" && e.Script == WantedDeathSource.CompanionScript) ||
                (e.Kind == "companion" && e.Script is TalkScript or WantedDeathSource.Script) ||
                (e.Status == "fighting" && e.Script != (e.Kind == "main" ? WantedDeathSource.Script : WantedDeathSource.CompanionScript)) ||
                (e.Status == "fighting" && e.NextNpcAttackUtc is null) || (e.Status is "dead" or "expired" && e.NextNpcAttackUtc is not null))
                throw new InvalidDataException("wanted_combat_entity_schema");
            e.Profile.Validate(); ValidateArguments(e.CreationArguments);
            if (Numeric(e.CreationArguments[2]) != e.Map || Numeric(e.CreationArguments[3]) != e.RawWorldX || Numeric(e.CreationArguments[4]) != e.RawWorldY)
                throw new InvalidDataException("wanted_combat_entity_position_provenance");
            if (Decode(e.CreationArguments[0]) != SourceTemplateName(e.TemplateId, e.Kind) || Decode(e.CreationArguments[1]) != e.Name ||
                (e.Kind == "main" ? Numeric(e.CreationArguments[6]) != 1 : Numeric(e.CreationArguments[6]) is < 3 or > 5))
                throw new InvalidDataException("wanted_combat_entity_identity_provenance");
            if (profiles is not null && e.Profile != (e.Kind == "main" ? profiles.RequireMonster(e.TemplateId) : profiles.RequireCompanion(e.TemplateId)))
                throw new InvalidDataException("wanted_combat_entity_profile_binding");
            if (e.Death is { } death && (death.ReceiptId is not { Length: 32 } || death.ReceiptId.Any(c => !char.IsAsciiHexDigit(c)) ||
                death.EntityId != id || death.EntityGeneration != e.EntityGeneration || death.OwnerCharacterId != e.OwnerCharacterId ||
                death.EncounterId != e.EncounterId || death.ProfileGeneration != e.ProfileGeneration ||
                death.SourceScript != (e.Kind == "main" ? WantedDeathSource.Script : WantedDeathSource.CompanionScript) ||
                death.SourceOperationId is null || (death.State == "pending" ? death.SourceOperationId.Length != 0 :
                    death.SourceOperationId.Length is not (32 or 64) || death.SourceOperationId.Any(c => !char.IsAsciiHexDigit(c))) ||
                death.State is not ("pending" or "dispatching" or "completed" or "failed") || death.ResultCode is null ||
                death.ResultCode.Length > 256 || death.ResultCode.Any(char.IsControl) ||
                (death.State is "pending" or "dispatching" && death.ResultCode.Length != 0) || death.AtUtc < e.CreatedUtc))
                throw new InvalidDataException("wanted_combat_death_receipt_schema");
        }
        if (store.Entities.Values.GroupBy(e => e.OwnerCharacterId).Any(group => group.Count() > MaximumEntitiesPerOwner) ||
            store.Entities.Values.Where(e => e.Kind == "main").GroupBy(e => (e.OwnerCharacterId, e.ProfileGeneration, e.EncounterId)).Any(group => group.Count() > 1) ||
            store.Entities.Values.Where(e => e.Kind == "companion").GroupBy(e => (e.OwnerCharacterId, e.ProfileGeneration, e.EncounterId)).Any(group => group.Count() > 5) ||
            JsonSerializer.SerializeToUtf8Bytes(store, BusinessStore.Json).Length > MaximumBytes)
            throw new InvalidDataException("wanted_combat_store_budget_or_duplicate_encounter");
    }
}
