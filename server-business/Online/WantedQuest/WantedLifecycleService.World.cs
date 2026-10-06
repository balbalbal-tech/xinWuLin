using System.Globalization;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;

namespace Jianxia2.BusinessHost.WantedQuest;

internal sealed partial class WantedLifecycleService
{
    private WantedWorldService? _world;
    private WantedTaskAccess? _combatAccess;
    private WantedDeathCatalog? _deathCatalog;
    private byte[]? _targetSource, _deathSource, _companionDeathSource;
    private static readonly HashSet<string> TargetEntries = ["WantedTargetMain", "Killer_Fight", "Killer_Exit"];
    private static readonly HashSet<string> WorldEffects = ["CreateNpc", "SetNpcScript", "SetNpcLifeTime", "ChangeNpcToFight", "ModifyExp"];

    private void InitializeWorld(WantedWorldService? world, string root, string? deathRoot)
    {
        _world = world;
        if (world is null) return;
        ArgumentException.ThrowIfNullOrWhiteSpace(deathRoot);
        WantedLuaVm.RequireDeathApi();
        _combatAccess = WantedTaskAccess.LoadCombatVerified(Path.Combine(root, "TaskSources"));
        _targetSource = WantedQuestSource.BuildBytes(Path.Combine(root, "Sources"));
        _deathSource = WantedDeathSource.BuildBytes(deathRoot);
        _companionDeathSource = WantedDeathSource.BuildCompanionBytes(deathRoot);
        _deathCatalog = WantedDeathSource.LoadCatalog(deathRoot);
    }
    private string WorldStage(StoredWantedLifecycle p)
    {
        if (p.Tasks[1100] == 2) return "ready";
        if (p.Tasks[1100] == 0) return p.Stage is "cancelled" or "expired" or "completed" ? p.Stage : "idle";
        return p.Tasks[1105] is > 0 and <= int.MaxValue && _state.WantedCombat?.Entities.TryGetValue((int)p.Tasks[1105], out var entity) == true && entity is not null &&
            entity.OwnerCharacterId == p.CharacterId && entity.OwnerCharacterGeneration == p.CharacterGeneration && entity.Kind == "main" &&
            entity.ProfileGeneration == p.ProfileGeneration && entity.EncounterId == p.Region600?.RegistrationId ? "world-active" : "interrupted";
    }
    private byte[] SourceFor(StoredWantedWorldOperation? operation) => operation?.Kind switch
    {
        "target" => _targetSource!, "death" => _deathSource!, "companion-death" => _companionDeathSource!, _ => _source
    };
    private string SpawnAdmission(StoredWantedLifecycle p)
    {
        try
        {
            if (p.Selection is null || p.Region600 is null) return "wanted_combat_encounter_context";
            _world!.RequirePrimarySpawnAdmission(p.CharacterId, p.ProfileGeneration, p.Region600.RegistrationId, p.Selection.KillerId);
            return "";
        }
        catch (Exception ex) when (PersistenceError(ex)) { return WorldCode(ex); }
    }
    private static bool MenuEntryAllowed(Invocation invocation, string entry) => invocation.Profile.WorldOperation?.Kind == "target"
        ? entry is "Killer_Fight" or "Killer_Exit"
        : Entries.Contains(entry) && !TargetEntries.Contains(entry) && entry is not ("TimeOut" or "CreateKiller" or "WantedOfficerMain" or "OnDeath");

    internal WantedCombatReply OpenTarget(uint actorId, WantedCombatTargetRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave(); ExpireSessions();
            try
            {
                var p = RequireWorldProfile(actorId);
                if (request is null) throw new InvalidDataException("wanted_combat_request_malformed");
                if (TargetReplay(p, request, WantedCombatOp.OpenTarget)) return WorldReply(actorId, WantedCombatOp.OpenTarget, p.ScriptSucceeded, p.ResultCode, ExistingTargetDialogue(actorId, request));
                _world!.RequireRequest(actorId, request);
                RequireTargetAvailable(p, actor, request);
                if (!_sessions.ContainsKey(actorId) && _sessions.Count >= 128) throw new InvalidOperationException("wanted_lifecycle_session_budget");
                _sessions.Remove(actorId);
                var e = _world.RequireEntity(actorId, request.EntityId, request.EntityGeneration);
                var session = NewSession(p, actor);
                session.EntityId = e.EntityId; session.EntityGeneration = e.EntityGeneration; session.EncounterId = e.EncounterId; session.CombatRevision = request.CombatRevision;
                var result = Execute(p, actor, session, "WantedTargetMain", WantedCombatOp.OpenTarget, worldOperation: TargetOperation(e, request.CombatRevision));
                return WorldReply(actorId, WantedCombatOp.OpenTarget, result.ScriptSucceeded, result.Code, result.Dialogue);
            }
            catch (Exception ex) when (PersistenceError(ex)) { return WorldReply(actorId, WantedCombatOp.OpenTarget, false, WorldCode(ex)); }
        }
    }
    internal WantedCombatReply ChooseTarget(uint actorId, WantedCombatChooseRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave();
            try
            {
                var p = RequireWorldProfile(actorId);
                if (request is null || !TokenValid(request.Session) || !TokenValid(request.Option) || request.DialogueRevision < 1)
                    throw new InvalidDataException("wanted_combat_request_malformed");
                if (TargetReplay(p, request, WantedCombatOp.ChooseTarget) && p.AcceptedSession == request.Session && p.AcceptedOption == request.Option && p.AcceptedDialogueRevision == request.DialogueRevision)
                    return WorldReply(actorId, WantedCombatOp.ChooseTarget, p.ScriptSucceeded, p.ResultCode, ExistingTargetDialogue(actorId, request));
                _world!.RequireRequest(actorId, request);
                RequireTargetAvailable(p, actor, request);
                if (!_sessions.TryGetValue(actorId, out var session) || session.EntityId != request.EntityId || session.EntityGeneration != request.EntityGeneration ||
                    session.Token != request.Session || session.DialogueRevision != request.DialogueRevision)
                    throw new InvalidOperationException("wanted_combat_session_stale");
                if (session.Expires <= _clock.GetUtcNow()) { _sessions.Remove(actorId); throw new InvalidOperationException("wanted_combat_session_expired"); }
                if (session.Owner != actorId || session.CharacterGeneration != actor.Generation || session.ProfileGeneration != p.ProfileGeneration ||
                    session.ActorRevision != actor.Revision || session.Revision != p.Revision || session.CombatRevision != request.CombatRevision || session.EncounterId != p.Region600?.RegistrationId)
                    throw new InvalidOperationException("wanted_combat_context_stale");
                var option = session.Options.SingleOrDefault(o => o.Token == request.Option);
                if (option is null || option.Entry is not ("Killer_Fight" or "Killer_Exit")) throw new InvalidOperationException("wanted_combat_option_stale");
                if (option.Entry == "Killer_Fight") _world.RequirePrimaryRewardRoom(actorId);
                var e = _world.RequireEntity(actorId, request.EntityId, request.EntityGeneration);
                _sessions.Remove(actorId); session.Options.Clear(); session.Title = "";
                var result = Execute(p, actor, session, option.Entry, WantedCombatOp.ChooseTarget,
                    worldOperation: TargetOperation(e, request.CombatRevision), targetChoice: request);
                return WorldReply(actorId, WantedCombatOp.ChooseTarget, result.ScriptSucceeded, result.Code, result.Dialogue);
            }
            catch (Exception ex) when (PersistenceError(ex)) { return WorldReply(actorId, WantedCombatOp.ChooseTarget, false, WorldCode(ex)); }
        }
    }
    internal WantedCombatReply CloseTarget(uint actorId, WantedCombatTargetRequest request)
    {
        lock (_gate)
        {
            Guard(); Actor(actorId); RetrySave();
            try
            {
                _ = RequireWorldProfile(actorId);
                if (request is null) throw new InvalidDataException("wanted_combat_request_malformed");
                _world!.RequireRequest(actorId, request);
                if (_sessions.TryGetValue(actorId, out var s) && s.EntityId == request.EntityId && s.EntityGeneration == request.EntityGeneration) _sessions.Remove(actorId);
                return WorldReply(actorId, WantedCombatOp.CloseTarget, true, "");
            }
            catch (Exception ex) when (PersistenceError(ex)) { return WorldReply(actorId, WantedCombatOp.CloseTarget, false, WorldCode(ex)); }
        }
    }
    private StoredWantedLifecycle RequireWorldProfile(uint actorId)
    {
        if (_world is null) throw new InvalidOperationException("wanted_combat_world_unavailable");
        if (_dirty || !_world.IsSaved) throw new InvalidOperationException("wanted_combat_save_retry_required");
        return _state.WantedLifecycles.TryGetValue(actorId, out var p) ? p : throw new InvalidOperationException("wanted_lifecycle_state_unknown");
    }
    private void RequireTargetAvailable(StoredWantedLifecycle p, LearningActor actor, WantedCombatTargetRequest request)
    {
        string code = Availability(p, actor);
        if (code.Length != 0) throw new InvalidOperationException(code);
        if (p.RecoveryRequired || !_world!.CanTalk(p.CharacterId, request.EntityId, request.EntityGeneration)) throw new InvalidOperationException("wanted_combat_target_unavailable");
    }
    private static StoredWantedWorldOperation TargetOperation(StoredWantedEntity entity, long revision) => new()
    { Kind = "target", EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration, EncounterId = entity.EncounterId, AcceptedCombatRevision = revision };
    private static bool TargetReplay(StoredWantedLifecycle p, WantedCombatTargetRequest request, ushort opcode) =>
        request.ProfileGeneration == p.ProfileGeneration && IsReplay(p, opcode, request.ProfileRevision) && p.WorldOperation is { Kind: "target" } w &&
        w.EntityId == request.EntityId && w.EntityGeneration == request.EntityGeneration && w.AcceptedCombatRevision == request.CombatRevision;
    private BusinessDialogue? ExistingTargetDialogue(uint actorId, WantedCombatTargetRequest request) =>
        _sessions.TryGetValue(actorId, out var s) && s.EntityId == request.EntityId && s.EntityGeneration == request.EntityGeneration && s.Expires > _clock.GetUtcNow() ? View(s) : null;
    private WantedCombatReply WorldReply(uint actorId, ushort opcode, bool accepted, string code, BusinessDialogue? dialogue = null) => new()
    {
        CharacterId = actorId, Generation = Actor(actorId).Generation, RequestOpcode = opcode, Accepted = accepted,
        Saved = !_dirty && (_world?.IsSaved ?? true), Code = code,
        Snapshot = _state.WantedLifecycles.ContainsKey(actorId) ? _world?.Snapshot(actorId) : null,
        Dialogue = dialogue, Events = _world?.Events(actorId) ?? []
    };
    private static string WorldCode(Exception ex) => ex.Message is { Length: > 0 and <= 80 } code && code.All(c => char.IsAsciiLetterLower(c) || c == '_') ? code : "wanted_combat_source_failed";

    // Only server-owned persisted deaths enter this path. A dispatching receipt is never replayed.
    internal IReadOnlyList<uint> DispatchPendingDeaths()
    {
        lock (_gate)
        {
            Guard(); if (Recovery?.IsSaved == false) return []; RetrySave();
            if (_world is null || _dirty || (!_world.IsSaved && !_world.RetrySave())) return [];
            HashSet<uint> changed = [];
            foreach (var p in _state.WantedLifecycles.Values.ToArray())
            {
                // Complete a saved terminal outcome after a save retry, without dispatching Lua again.
                if (p.WorldOperation is { Kind: "death" or "companion-death" } completed && p.ResultCode != "wanted_lifecycle_interrupted_call" &&
                    _state.WantedCombat?.Entities.TryGetValue(completed.EntityId, out var prior) == true && prior.Death is { State: "dispatching" } priorReceipt && priorReceipt.SourceOperationId == p.OperationId)
                {
                    try { _world.CompleteDeath(p.CharacterId, prior.EntityId, prior.EntityGeneration, p.ScriptSucceeded, p.ResultCode); changed.Add(p.CharacterId); }
                    catch (Exception ex) when (PersistenceError(ex)) { return changed.ToArray(); }
                }
                if (p.RecoveryBlocked || WantedRecoveryService.IsIsolated(_state, p.CharacterId) || PlayerGrowthService.IsIsolated(_state, p.CharacterId)) continue;
                foreach (var death in _world.PendingDeaths(p.CharacterId))
                {
                    if (p.WorldOperation?.DeathReceiptId == death.ReceiptId) continue;
                    var entity = _world.RequireEntity(p.CharacterId, death.EntityId, death.EntityGeneration);
                    if (death.ProfileGeneration != p.ProfileGeneration || death.EncounterId != p.Region600?.RegistrationId) continue;
                    string kind = entity.Kind == "main" ? "death" : "companion-death";
                    var operation = new StoredWantedWorldOperation { Kind = kind, EntityId = entity.EntityId, EntityGeneration = entity.EntityGeneration,
                        EncounterId = entity.EncounterId, DeathReceiptId = death.ReceiptId, AcceptedCombatRevision = _world.Snapshot(p.CharacterId).CombatRevision };
                    _sessions.Remove(p.CharacterId); long revision = p.Revision;
                    Execute(p, Actor(p.CharacterId), null, "OnDeath", WantedLifecycleOp.Changed, worldOperation: operation, death: death);
                    if (p.Revision != revision) changed.Add(p.CharacterId);
                    if (_dirty || !_world.IsSaved || p.RecoveryBlocked) break;
                }
                if (_dirty || !_world.IsSaved) break;
            }
            return changed.ToArray();
        }
    }

    private StoredWantedEntity BoundEntity(Invocation i, int entityId, bool allowCreated = false)
    {
        var p = i.Profile; var w = p.WorldOperation!;
        var entity = _world!.RequireNpc(p.CharacterId, entityId);
        bool created = allowCreated && i.CreatedCompanions.Contains(entityId);
        if (entity.ProfileGeneration != p.ProfileGeneration || entity.EncounterId != w.EncounterId ||
            (!created && (entity.EntityId != w.EntityId || entity.EntityGeneration != w.EntityGeneration)))
            throw new InvalidOperationException("wanted_combat_source_target_context");
        return entity;
    }
    private WantedValue[]? WorldHost(Invocation i, WantedHostCall call)
    {
        var p = i.Profile; var w = p.WorldOperation!;
        if (_world is null || p.Region600?.RegistrationId != w.EncounterId) throw new InvalidOperationException("wanted_combat_source_context");
        bool death = w.Kind == "death", companionDeath = w.Kind == "companion-death", target = w.Kind == "target";
        void Count(int n) { if (call.Arguments.Count != n) throw new InvalidDataException("wanted_combat_source_arity"); }
        int Int(int n) => WantedTaskAccess.ToInt32(call.Arguments[n]);
        string Text(int n) => Decode(call.Arguments[n].RequireBytes());
        if (call.Name == "GetTask" && call.Arguments.Count == 1 && WantedTaskAccess.CombatIds.Contains(Int(0)))
        {
            if (!death || !_combatAccess!.Allows(Int(0))) throw new InvalidOperationException("wanted_combat_task_scope");
            return [WantedValue.Num(_world.GetLingShi(p.CharacterId, Int(0)))];
        }
        if (call.Name == "SetTask" && call.Arguments.Count == 2 && WantedTaskAccess.CombatIds.Contains(Int(0)))
        {
            if (!death || !_combatAccess!.Allows(Int(0)) || p.TaskObserverMode != ObserverMode || p.MissionSlots.Count != 36 || p.MissionSlots.Any(x => x > 0))
                throw new InvalidOperationException("wanted_combat_task_scope");
            int task = Int(0), next = Int(1); long old = _world.GetLingShi(p.CharacterId, task);
            if (old == int.MaxValue || next != old + 1) throw new InvalidDataException("wanted_combat_lingshi_source_amount");
            Reserve(p, "SetTask"); _world.SetLingShi(p.CharacterId, task, next); Effect(p, "SetTask", "NEW imported owned spirit counter; old=" + old, task, next); return [];
        }
        switch (call.Name)
        {
            case "GetTargetNpcName": case "GetTargetNpc": case "GetPlayerSex":
                Count(0); if (!target) throw new InvalidOperationException("wanted_combat_target_context");
                var targetEntity = BoundEntity(i, w.EntityId);
                return call.Name == "GetTargetNpc" ? [WantedValue.Num(targetEntity.EntityId)] :
                    [WantedValue.String(Gbk.GetBytes(call.Name == "GetTargetNpcName" ? targetEntity.Name : p.PlayerSex))];
            case "random" when target || death:
                Count(2); int min = Int(0), max = Int(1); var expected = WorldDraw(i);
                if ((min, max) != expected) throw new InvalidDataException("wanted_combat_draw_bounds");
                Reserve(p, "random"); int draw = (RandomForTest ?? _random)(min, max);
                if (draw < min || draw > max) throw new InvalidDataException("wanted_combat_draw_result");
                p.Draws.Add(new(min, max, draw)); Effect(p, "Random", min + ".." + max, value: draw); return [WantedValue.Num(draw)];
            case "CreateNpc":
                Count(9); var selection = p.Selection ?? throw new InvalidOperationException("wanted_combat_selection_missing");
                string template = Text(0), name = Text(1); int map = Int(2), x = Int(3), y = Int(4), count = Int(6);
                if (Int(5) != -1 || Int(7) != 1) throw new InvalidDataException("wanted_combat_creation_arguments");
                var args = call.Arguments.Select(CreationArgument).ToArray();
                if (w.Kind == "spawn" && i.Entry == "CreateKiller")
                {
                    if (w.EntityId != 0 || template != selection.TemplateName || name != "杀手" + selection.TargetName || map != selection.Map || x != selection.RawWorldX || y != selection.RawWorldY || count != 1 || Int(8) != 450)
                        throw new InvalidDataException("wanted_combat_primary_source_arguments");
                    Reserve(p, "CreateNpc"); int id = _world.SpawnPrimary(p.CharacterId, p.ProfileGeneration, w.EncounterId, selection.KillerId, name, map, x, y, args);
                    var created = _world.RequireNpc(p.CharacterId, id); w.EntityId = id; w.EntityGeneration = created.EntityGeneration;
                    Effect(p, "CreateNpc", "NEW actual source primary entity", value: id); return [WantedValue.Num(id)];
                }
                if (!death || count is < 3 or > 5 || p.Draws.Count < 4 || p.Draws[0].Value != count || p.Draws[2].Value > 30 || p.Draws[3].Value > 100 ||
                    p.Tasks[1106] != 1006 || template != _deathCatalog!.CompanionTemplates.Single(t => t.Id == 1006).Name || name != "杀手" + selection.TargetName + "杀手同伴" ||
                    map != i.Actor.Map || x != i.Actor.X || y != i.Actor.Y || Int(8) != 200)
                    throw new InvalidDataException("wanted_combat_companion_source_arguments");
                _ = BoundEntity(i, w.EntityId);
                Reserve(p, "CreateNpc"); var companions = _world.SpawnCompanions(p.CharacterId, p.ProfileGeneration, w.EncounterId, 1006, name, map, x, y, count, args);
                foreach (int id in companions) i.CreatedCompanions.Add(id);
                Effect(p, "CreateNpc", "NEW actual source companion entities", value: companions.Count);
                return new[] { WantedValue.Num(companions.Count) }.Concat(Enumerable.Range(0, 5).Select(index => index < companions.Count ? WantedValue.Num(companions[index]) : WantedValue.Nil)).ToArray();
            case "SetNpcScript":
                Count(2); var scripted = BoundEntity(i, Int(0), death); string script = Text(1);
                bool scriptAllowed = w.Kind == "spawn" ? script == WantedWorldService.TalkScript : target ? script is "" or WantedDeathSource.Script :
                    scripted.EntityId == w.EntityId ? script == "" : death && script == WantedDeathSource.CompanionScript;
                if (!scriptAllowed) throw new InvalidDataException("wanted_combat_source_script");
                Reserve(p, call.Name); _world.SetNpcScript(p.CharacterId, scripted.EntityId, script); Effect(p, call.Name, script.Length == 0 ? "Source script cleared; receipt retained" : script, value: scripted.EntityId); return [];
            case "SetNpcLifeTime":
                Count(2); var timed = BoundEntity(i, Int(0), death); int seconds = Int(1);
                bool lifetimeAllowed = w.Kind == "spawn" ? seconds is >= 0 and <= 1800 : timed.EntityId == w.EntityId ? seconds == 0 : death && seconds == 600;
                if (!lifetimeAllowed) throw new InvalidDataException("wanted_combat_source_lifetime");
                Reserve(p, call.Name); _world.SetNpcLifeTime(p.CharacterId, timed.EntityId, seconds); Effect(p, call.Name, "seconds=" + seconds, value: timed.EntityId); return [];
            case "ChangeNpcToFight":
                Count(1); if (!target || i.Entry != "Killer_Fight") throw new InvalidOperationException("wanted_combat_fight_context");
                var fighter = BoundEntity(i, Int(0)); Reserve(p, call.Name); _world.EnableFighting(p.CharacterId, fighter.EntityId); Effect(p, call.Name, "NEW actual world entity fighting", value: fighter.EntityId); return [];
            case "ModifyExp":
                Count(1); if (!death) throw new InvalidOperationException("wanted_combat_experience_context");
                double amount = call.Arguments[0].Kind == 1 ? call.Arguments[0].Integer : call.Arguments[0].Kind == 2 ? call.Arguments[0].Number : double.NaN;
                if (!double.IsFinite(amount) || amount != (long)i.Actor.Level * i.Actor.Level * 12) throw new InvalidDataException("wanted_combat_experience_source_amount");
                Reserve(p, call.Name);
                long experienceBefore = _world.GetExperience(p.CharacterId);
                _world.ModifyExperience(p.CharacterId, amount);
                long experienceAfter = _world.GetExperience(p.CharacterId);
                Effect(p, call.Name, "requested=" + (long)amount + "; before=" + experienceBefore + "; after=" + experienceAfter +
                    "; applied=" + (experienceAfter - experienceBefore) + "; actualLevel=" + i.Actor.Level, value: experienceAfter - experienceBefore);
                return [WantedValue.Num((double)experienceAfter)];
        }
        if (companionDeath) throw new InvalidOperationException("wanted_combat_companion_api_scope");
        return null;
    }
    private (int, int) WorldDraw(Invocation i)
    {
        var draws = i.Profile.Draws; int index = draws.Count;
        if (i.Profile.WorldOperation!.Kind == "target") return i.Entry == "Killer_Fight" && index == 0 ? (1, 100) : throw new InvalidDataException("wanted_combat_draw_entry");
        if (index == 0) return (3, 5);
        if (index == 1)
        {
            int template = checked((int)i.Profile.Tasks[1102]); int bucket = _deathCatalog!.PrimaryTemplates.Single(t => t.Id == template).Level;
            return (1, _deathCatalog.CompanionTemplates.Count(t => t.Level == bucket));
        }
        if (index == 2) return (1, 100);
        bool special = draws[2].Value <= 30;
        if (special && index == 3) return (1, 100);
        int spiritIndex = special ? 4 : 3;
        if (index == spiritIndex) return (1, 100);
        if (index != spiritIndex + 1 || draws[spiritIndex].Value > 10) throw new InvalidDataException("wanted_combat_draw_count");
        return i.Actor.Level switch { > 30 and <= 40 => (1, 2), > 40 and <= 50 => (1, 3), > 50 and <= 60 => (1, 4), > 60 and <= 80 => (1, 5), > 80 and <= 100 => (2, 5), _ => throw new InvalidDataException("wanted_combat_draw_level") };
    }
    private static WantedCreationArgument CreationArgument(WantedValue value) => value.Kind switch
    { 0 => WantedCreationArgument.Nil, 1 => WantedCreationArgument.Int(value.Integer), 2 => WantedCreationArgument.Num(value.Number), 4 => WantedCreationArgument.Text(value.RequireBytes()), _ => throw new InvalidDataException("wanted_combat_creation_argument") };

    private static void ValidateWorldReceipt(StoredWantedLifecycle p, OnlineState state)
    {
        var w = p.WorldOperation;
        // This stage proves a real world resource exists. Current reward task values
        // remain source observations, including when a pending death later finds a mismatch.
        if (p.Stage == "world-active" && !p.RecoveryBlocked && state.WantedCombat?.Entities.Values.Any(active =>
            active.OwnerCharacterId == p.CharacterId && active.OwnerCharacterGeneration == p.CharacterGeneration &&
            active.ProfileGeneration == p.ProfileGeneration && active.EncounterId == p.Region600?.RegistrationId && active.Kind == "main") != true)
            throw new InvalidDataException("wanted_lifecycle_world_stage_binding");
        if (w is null)
        {
            if (p.AcceptedOpcode is WantedCombatOp.OpenTarget or WantedCombatOp.ChooseTarget || TargetEntries.Contains(p.PendingEntry) || p.PendingEntry == "OnDeath" ||
                WorldEffects.Contains(p.PendingEffect) || p.Events.Any(e => e is not null && WorldEffects.Contains(e.Kind)))
                throw new InvalidDataException("wanted_lifecycle_world_receipt_missing");
            return;
        }
        if (state.WantedCombat is null || !state.WantedCombat.Players.ContainsKey(p.CharacterId) ||
            w.Kind is not ("spawn" or "target" or "death" or "companion-death") || !TokenValid(w.EncounterId) || w.EncounterId != p.Region600?.RegistrationId ||
            w.EntityId < 0 || w.EntityGeneration < 0 || (w.EntityId == 0) != (w.EntityGeneration == 0) || (w.Kind != "spawn" && w.EntityId == 0) ||
            w.AcceptedCombatRevision < (w.Kind == "spawn" ? 0 : 1) || w.DeathReceiptId is null ||
            (w.Kind is "death" or "companion-death" ? w.DeathReceiptId.Length != 32 || !w.DeathReceiptId.All(char.IsAsciiHexDigit) : w.DeathReceiptId.Length != 0) ||
            (w.Kind == "target" ? p.AcceptedOpcode is not (WantedCombatOp.OpenTarget or WantedCombatOp.ChooseTarget) : p.AcceptedOpcode != WantedLifecycleOp.Changed) ||
            (p.PendingEntry.Length > 0 && (w.Kind == "target" ? !TargetEntries.Contains(p.PendingEntry) : p.PendingEntry != (w.Kind == "spawn" ? "CreateKiller" : "OnDeath"))) ||
            (w.Kind != "death" && p.Events.Any(e => e is not null && e.Kind == "SetTask" && WantedTaskAccess.CombatIds.Contains(e.TaskId))))
            throw new InvalidDataException("wanted_lifecycle_world_receipt_schema");
        int maximumDraws = w.Kind switch { "death" => 6, "target" => 1, _ => 0 };
        bool AdmitsEffect(string effect) => w.Kind switch
        {
            "spawn" => effect is "CreateNpc" or "SetNpcLifeTime" or "SetNpcScript" or "RemoveTrigger" or "SetTask",
            "target" => effect is "random" or "Say" or "SetTask" or "TaskTip" or "RemoveTrigger" or "SetNpcScript" or "SetNpcLifeTime" or "ChangeNpcToFight",
            "death" => effect is "random" or "SetTask" or "SetNpcLifeTime" or "SetNpcScript" or "ModifyExp" or "Msg2Player" or "TaskTip" or "RemoveTrigger" or "Talk" or "CreateNpc" or "AddItem",
            "companion-death" => effect is "SetNpcLifeTime" or "SetNpcScript",
            _ => false
        };
        if (p.Draws.Count > maximumDraws || p.PendingEffect.Length != 0 && !AdmitsEffect(p.PendingEffect) ||
            p.Events.Any(e => e is not null && !AdmitsEffect(e.Kind == "Random" ? "random" : e.Kind)))
            throw new InvalidDataException("wanted_lifecycle_world_effect_scope");
        if (w.EntityId > 0)
        {
            if (!state.WantedCombat.Entities.TryGetValue(w.EntityId, out var entity) || entity.OwnerCharacterId != p.CharacterId ||
                entity.OwnerCharacterGeneration != p.CharacterGeneration || entity.EntityGeneration != w.EntityGeneration ||
                entity.ProfileGeneration != p.ProfileGeneration || entity.EncounterId != w.EncounterId ||
                (w.Kind == "companion-death" ? entity.Kind != "companion" : entity.Kind != "main") ||
                (w.Kind is "death" or "companion-death" && (entity.Death is not { } receipt || receipt.ReceiptId != w.DeathReceiptId ||
                    (receipt.State != "pending" && receipt.SourceOperationId != p.OperationId))))
                throw new InvalidDataException("wanted_lifecycle_world_receipt_binding");
        }
    }
}
