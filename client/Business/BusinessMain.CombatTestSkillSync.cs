using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Explicit compatibility opt-in only. Timeouts and hash failures never select legacy.
    internal bool CombatTestLegacySkillSync { get; set; }
    private readonly CombatTestSkillSyncBuffer _combatTestSkillSync = new();
    private sealed record SkillSyncPending(string Id, string Owner, ulong Sent);
    private SkillSyncPending? _pendingSkillSync;
    private string _skillSyncOwner = "";
    private long _skillSyncQueries, _skillSyncChanges, _skillSyncSnapshots, _skillSyncMapSuspensions, _skillSyncNonzeroPages;
    private bool _skillSyncMapGatesClosed = true;
    private bool _skillSyncNegotiated, _skillSyncFailed, _skillSyncResyncUsed;
    private ulong _skillSyncRetryAt, _skillSyncNextResync;
    private int _skillSyncTransientRetries;
    private string CurrentSkillSyncOwner => _authenticated && !_leaving && _selected != 0 && _cachedBusinessState is {} actor && actor.CharacterId == _selected
        ? $"{_connectionGeneration}:{_authenticationGeneration}:{_selected}:{actor.Generation}" : "";
    private bool IndependentSkillSyncReady => !CombatTestLegacySkillSync && _skillSyncNegotiated && !_skillSyncFailed && _combatTestSkillSync.Ready && _skillSyncOwner == CurrentSkillSyncOwner;
    private void ResetIndependentSkillSync()
    {
        if (_pendingSkillSync is {} pending) _pending.Remove(pending.Id);
        _pendingSkillSync = null; _skillSyncOwner = ""; _skillSyncNegotiated = _skillSyncFailed = _skillSyncResyncUsed = false;
        _skillSyncRetryAt = _skillSyncNextResync = 0; _skillSyncTransientRetries = 0;
        _combatTestSkillSync.Clear(); ResetCombatTestSkillUi();
    }
    private void RetireCombatTestSkillSync(bool preserve)
    {
        if (preserve && !CombatTestLegacySkillSync && _skillSyncOwner.Length > 0 && _skillSyncOwner == CurrentSkillSyncOwner)
        {
            // Retire world gates, visual clocks and pending intents, not learned data or shortcuts.
            _combatTestSkillAcceptedSession = ""; _combatTestSkillIntentResolved = true;
            _combatTestSkillClockAt = _combatTestSkillServerTime = 0; _combatTestSkillClockEpoch = "";
            if (CombatTestUiAlive) _ui.SuspendCombatTestSkills();
            _skillSyncMapSuspensions++;
            CombatTestSkillBinding[] bound = CombatTestUiAlive ? _ui.CombatTestSkillBindings.OfType<CombatTestSkillBinding>().ToArray() : [];
            _skillSyncMapGatesClosed &= bound.Length > 0 && bound.All(binding =>
                _combatTestLearnedById.ContainsKey(binding.SkillId) && !CanCastCombatTestSkill(binding.SkillId, binding.Level, out _));
        }
        else ResetIndependentSkillSync();
    }
    private void RequestIndependentSkills(bool full = false)
    {
        if (!LegacyGameplayEnabled) return;
        if (CombatTestLegacySkillSync || !CombatTestOwner || !_connection.Connected || _skillSyncFailed || _pendingSkillSync is not null || _pending.Count >= 32) return;
        string owner = CurrentSkillSyncOwner;
        if (owner.Length == 0) return;
        if (_skillSyncOwner != owner) { ResetIndependentSkillSync(); _skillSyncOwner = owner; }
        string id = Guid.NewGuid().ToString("N");
        var request = new CombatTestSkillSyncRequest { RequestId = id, CatalogSha256 = CombatTestStaticSkillCatalog.Sha256,
            KnownSession = full ? "" : _combatTestSkillSync.Session, KnownRevision = full ? 0 : _combatTestSkillSync.Revision, KnownHash = full ? "" : _combatTestSkillSync.Hash };
        _pendingSkillSync = new(id, owner, Time.GetTicksMsec());
        _pending.Add(id, new(CombatTestSkillSyncOp.Query, _connectionGeneration, _authenticationGeneration, _selected));
        _skillSyncRetryAt = 0;
        _skillSyncQueries++;
        _ = _connection.SendAsync(CombatTestSkillSyncOp.Query, request);
    }
    private void FailIndependentSkills(string code, bool versionMismatch = true)
    {
        _skillSyncFailed = true; _combatTestSkillSync.Suspend(); _combatTestSkillSaved = false;
        if (_pendingSkillSync is {} pending) _pending.Remove(pending.Id); _pendingSkillSync = null;
        if (CombatTestUiAlive) { _ui.SuspendCombatTestSkills(); _ui.SetAdventureNotice((versionMismatch ? "独立技能同步不可用，请使用配套客户端与服务端版本：" : "独立技能暂未恢复，请重新登录核对服务器状态：") + code, true); }
    }
    private void ResyncIndependentSkills(string code)
    {
        _combatTestSkillSync.Suspend(); _combatTestSkillSaved = false; if (CombatTestUiAlive) _ui.SuspendCombatTestSkills();
        if (_pendingSkillSync is not null || _skillSyncRetryAt > 0) return;
        if (_skillSyncResyncUsed) { FailIndependentSkills(code, false); return; }
        _skillSyncResyncUsed = true; _skillSyncRetryAt = Math.Max(Time.GetTicksMsec(), _skillSyncNextResync);
    }
    private void ProcessIndependentSkills()
    {
        if (CombatTestLegacySkillSync) return;
        if (_skillSyncOwner.Length > 0 && CurrentSkillSyncOwner != _skillSyncOwner) ResetIndependentSkillSync();
        if (_pendingSkillSync is {} p && Time.GetTicksMsec() - p.Sent >= 5000) { FailIndependentSkills("skill_sync_timeout", false); return; }
        if (_skillSyncRetryAt > 0)
        { if (!_skillSyncFailed && _pendingSkillSync is null && Time.GetTicksMsec() >= _skillSyncRetryAt) { RequestIndependentSkills(true); } return; }
        if (!_skillSyncNegotiated && !_skillSyncFailed) RequestIndependentSkills();
    }
    private void HandleIndependentSkillPacket(Packet packet)
    {
        if (CombatTestLegacySkillSync || _skillSyncFailed || CurrentSkillSyncOwner.Length == 0 || _skillSyncOwner != CurrentSkillSyncOwner) return;
        if (!CombatTestSkillSyncEnvelope.TryReply(packet, out var reply)) { ResyncIndependentSkills("skill_sync_envelope_invalid"); return; }
        if (reply.Accepted && reply.Saved && (reply.CharacterId != _selected || reply.Generation != _cachedBusinessState!.Generation)) return;
        if (packet.Opcode == CombatTestSkillSyncOp.Reply)
        {
            if (_pendingSkillSync is not {} p || p.Owner != CurrentSkillSyncOwner || p.Id != reply.RequestId || !Match(reply.RequestId, CombatTestSkillSyncOp.Query, out _)) return;
            _pending.Remove(p.Id); _pendingSkillSync = null;
        }
        else if (!_skillSyncNegotiated) return;
        if (!reply.Accepted || !reply.Saved)
        { if (packet.Opcode == CombatTestSkillSyncOp.Reply || reply.CharacterId == _selected && reply.Generation == _cachedBusinessState!.Generation) RejectIndependentSkills(reply.Code); return; }
        if (reply.CharacterId != _selected || reply.Generation != _cachedBusinessState!.Generation) return;
        if (packet.Opcode == CombatTestSkillSyncOp.Changed && reply.SkillSession != _combatTestSkillSync.Session) { ResyncIndependentSkills("skill_session_mismatch"); return; }
        if (!_combatTestSkillSync.Observe(CurrentSkillSyncOwner, reply, out string error))
        { if (error == "skill_catalog_version_mismatch") FailIndependentSkills(error); else ResyncIndependentSkills(error); return; }
        if (packet.Opcode == CombatTestSkillSyncOp.Changed) _skillSyncChanges++;
        if (reply.Mode == "snapshot") _skillSyncSnapshots++;
        _skillSyncResyncUsed = false; _skillSyncTransientRetries = 0; _skillSyncRetryAt = 0; _skillSyncNextResync = Time.GetTicksMsec() + 1000;
        _skillSyncNegotiated = true; _combatTestSkillSaved = true;
        if (_combatTestState is {} state) ApplyCombatTestSkillBook(state, _combatTestSkillSync.Session);
    }
    private void RejectIndependentSkills(string code)
    {
        if (code is "combat_test_save_pending" or "business_save_pending" or "save_pending")
        {
            _combatTestSkillSync.Suspend(); _combatTestSkillSaved = false;
            if (CombatTestUiAlive) _ui.SuspendCombatTestSkills();
            if (_pendingSkillSync is {} p) _pending.Remove(p.Id); _pendingSkillSync = null;
            if (++_skillSyncTransientRetries <= 3) { _skillSyncRetryAt = Time.GetTicksMsec() + 1000; return; }
            FailIndependentSkills(code, false); return;
        }
        FailIndependentSkills(code, code.Contains("catalog", StringComparison.Ordinal) || code.Contains("version", StringComparison.Ordinal) || code.Contains("opcode", StringComparison.Ordinal));
    }
    private bool IndependentSkillFailure(ActionResult result)
    {
        if (result.RequestOpcode != CombatTestSkillSyncOp.Query || _pendingSkillSync?.Id != result.RequestId) return false;
        RejectIndependentSkills(result.Error); return true;
    }
}
