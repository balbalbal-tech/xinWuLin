using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly CombatTestSkillPageBuffer _combatTestSkillPages = new();
    private readonly Dictionary<int, CombatTestSkillView> _combatTestLearnedById = [];
    private long _combatTestSkillGateSequence, _combatTestSkillClockAt, _combatTestSkillServerTime;
    private string _combatTestSkillAcceptedSession = "";
    private string _combatTestSkillClockEpoch = "", _combatTestSkillAppliedHash = "", _combatTestSkillAppliedCatalog = "", _combatTestSkillAppliedOwner = "";
    private long _combatTestSkillAppliedRevision = -1;
    private string _combatTestSkillAppliedCareer = "";
    private bool _combatTestSkillSaved, _combatTestSkillIntentResolved;
    private void InitializeCombatTestSkillUi()
    {
        _ui.CombatTestPrepareDirectoryCast = PrepareCombatTestDirectoryCast;
        _ui.CombatTestClickPreferenceContext = () =>
            _authenticated&&!_leaving&&CombatTestOwner&&_adventure is{} adventure&&_combatTestState is { Enabled:true,Combat:{} combat } state&&_adventureMovement is{} movement
            ? $"{_authenticationGeneration}:{adventure.LoadEpoch}:{_combatTestStateMapEpoch}:{combat.Epoch}:{state.CharacterId}:{state.Generation}:{movement.Session}"
            : "";
        _ui.CombatTestSkillRangeRequested += RequestCombatTestSkillRange;
        _ui.CombatTestSkillRangeView = DescribeCombatTestSkillRange;
        _ui.CombatTestSkillCastRequested += (skill, level) =>
        {
            string? before = _pendingCombatTest;
            RequestCombatTestSkillApproach(skill, level);
            // A controller-side recheck may reject a just-clicked local intent
            // without sending a packet. It must not strand the UI's one-shot latch.
            if (_pendingCombatTest is null || _pendingCombatTest == before) _combatTestSkillIntentResolved = true;
        };
    }
    private void ResetCombatTestSkillUi()
    {
        _combatTestSkillPages.Clear(); _combatTestLearnedById.Clear(); _combatTestSkillGateSequence = _combatTestSkillClockAt = _combatTestSkillServerTime = 0;
        _combatTestSkillClockEpoch = _combatTestSkillAppliedHash = _combatTestSkillAppliedCatalog = _combatTestSkillAppliedOwner = ""; _combatTestSkillAppliedRevision = -1; _combatTestSkillAppliedCareer = "";
        _combatTestSkillSaved = _combatTestSkillIntentResolved = false; _combatTestSkillAcceptedSession = ""; if(CombatTestUiAlive)_ui.ResetCombatTestSkills();
    }
    private CombatTestSkillView? FindCombatTestLearnedSkill(int id) => _combatTestSkillSaved && _combatTestSkillAcceptedSession == _adventureMovement?.Session && (CombatTestLegacySkillSync ? _combatTestSkillPages.Complete is not null : IndependentSkillSyncReady)
        ? _combatTestLearnedById.GetValueOrDefault(id) : null;
    private void ObserveCombatTestSkillState(CombatTestState state, bool saved, bool intentResolved)
    {
        if (!state.Enabled) { ResetCombatTestSkillUi(); return; }
        string session = _adventureMovement?.Session ?? "";
        _combatTestSkillSaved = saved; _combatTestSkillIntentResolved |= intentResolved;
        if (state.Combat is {} combat && (_combatTestSkillClockEpoch != combat.Epoch || combat.ServerTimeMs > _combatTestSkillServerTime))
        { _combatTestSkillClockEpoch = combat.Epoch; _combatTestSkillServerTime = combat.ServerTimeMs; _combatTestSkillClockAt = checked((long)Time.GetTicksMsec()); }
        if (!CombatTestLegacySkillSync)
        {
            _combatTestSkillAcceptedSession = session;
            _combatTestSkillSaved = saved && IndependentSkillSyncReady;
            if (!_combatTestSkillSaved) { _ui.SuspendCombatTestSkills(); return; }
            if (state.SkillCatalogSha256 != CombatTestStaticSkillCatalog.Sha256) { FailIndependentSkills("skill_catalog_version_mismatch"); return; }
            ApplyCombatTestSkillBook(state, _combatTestSkillSync.Session); return;
        }
        var page = new CombatTestSkillPage(state.CharacterId, state.Generation, session, state.SkillCatalogSha256, state.LearnedSkillsSha256,
            state.SkillPage, state.SkillPageCount, state.LearnedSkillCount, state.Skills.Select(ToCombatTestSkillView).ToArray());
        if (!_combatTestSkillPages.Observe(page))
        { _combatTestSkillSaved = false; _ui.SuspendCombatTestSkills(); _ui.SetAdventureNotice("测试技能分页校验失败，等待服务器重新同步。", true); return; }
        _combatTestSkillAcceptedSession = session;
        if (!saved || _combatTestSkillPages.Complete is null)
        {
            _ui.SuspendCombatTestSkills();
            if (saved) _ui.SetAdventureNotice($"正在同步服务器已学技能：{_combatTestSkillPages.ReceivedPages}/{_combatTestSkillPages.ExpectedPages}页。未完整同步前不会开放施放。");
            return;
        }
        ApplyCombatTestSkillBook(state, session);
    }
    private static CombatTestSkillView ToCombatTestSkillView(Jianxia2.Shared.CombatTestSkillSnapshot skill)
        =>CombatTestSkillBook.FromSnapshot(skill,CombatTestWeaponRequirement(skill.WeaponRequirement));
    // NEW display names for the tested GS category bits. Original equipment
    // catalogue sourceCells[21] supplies the category/art identifiers; this does
    // not change bit matching, and equipped gloves (0) differ from no weapon (-1).
    private static string CombatTestWeaponName(int type) => type switch
    {
        -1=>"未装备武器",0=>"拳套",1=>"暗器",2=>"长剑",3=>"单刀",4=>"弓",5=>"棍",6=>"枪",
        7=>"双刀",8=>"锡杖",9=>"笔",10=>"琴",11=>"爪",12=>"笛",13=>"灵枝",14=>"匕首",15=>"未装备武器",
        _=>"未知武器类别"+type
    };
    private static string CombatTestWeaponRequirement(int mask)
    {
        if (mask == -1) return "不限（原GS -1；测试规则）";
        if (mask == 0) return "原GS掩码0，当前测试执行器拒绝";
        var types = Enumerable.Range(0, 16).Where(t => (mask & (1 << t)) != 0).Select(CombatTestWeaponName);
        return string.Join(" / ", types);
    }
    private void ApplyCombatTestSkillBook(CombatTestState state, string session)
    {
        if (!CombatTestLegacySkillSync && !IndependentSkillSyncReady) return;
        if (!CombatTestLegacySkillSync) session = _combatTestSkillSync.Session;
        long revision = CombatTestLegacySkillSync ? state.Revision : _combatTestSkillSync.Revision;
        string hash = CombatTestLegacySkillSync ? state.LearnedSkillsSha256 : _combatTestSkillSync.Hash;
        string owner = $"{state.CharacterId}:{state.Generation}:{session}";
        var actor = _cachedBusinessState is { Saved: true } ownerState && ownerState.CharacterId == state.CharacterId && ownerState.Generation == state.Generation &&
            ownerState.Adventure is {} presentation && presentation.CharacterId == state.CharacterId && presentation.CharacterGeneration == state.Generation
            ? presentation : null;
        string careerIdentity = actor is null ? "unknown" : $"{actor.Sect}:{actor.Route}";
        if (_combatTestSkillAppliedOwner == owner && _combatTestSkillAppliedHash == hash && _combatTestSkillAppliedCatalog == state.SkillCatalogSha256 && _combatTestSkillAppliedRevision == revision && _combatTestSkillAppliedCareer == careerIdentity) return;
        IReadOnlyList<CombatTestSkillView>? skills = CombatTestLegacySkillSync ? _combatTestSkillPages.Complete :
            IndependentSkillSyncReady ? _combatTestSkillSync.Skills!.Select(ToCombatTestSkillView).ToArray() : null;
        if (skills is null) return;
        var snapshot = new CombatTestSkillBookSnapshot(state.CharacterId, state.Generation, revision, session, _combatTestSkillSaved,
            actor?.Sect ?? 0, skills, actor?.Route ?? 0, actor is not null);
        if (_ui.ObserveCombatTestSkills(snapshot))
        {
            _combatTestLearnedById.Clear(); foreach (var skill in skills) _combatTestLearnedById.Add(skill.SkillId, skill);
            _combatTestSkillAppliedOwner = owner; _combatTestSkillAppliedHash = hash; _combatTestSkillAppliedCatalog = state.SkillCatalogSha256; _combatTestSkillAppliedRevision = revision; _combatTestSkillAppliedCareer = careerIdentity;
        }
        else { _combatTestSkillSaved = false; _ui.SuspendCombatTestSkills(); }
    }
    private void ProcessCombatTestSkillUi()
    {
        ProcessCombatTestSkillRange();
        if (_combatTestState is not { Enabled: true } state || !_combatTestSkillSaved || !_inAdventure || !_authenticated || _leaving || _combatTestSkillAcceptedSession != _adventureMovement?.Session)
        { if (_ui.CombatTestSkillsAvailable) _ui.SuspendCombatTestSkills(); return; }
        if (CombatTestLegacySkillSync && _combatTestSkillPages.Complete is null)
        {
            if (_pendingCombatTest is null && _combatTestSkillPages.NextMissingPage is >= 0 and var next) RequestCombatTestState(next);
            return;
        }
        ApplyCombatTestSkillBook(state, _adventureMovement?.Session ?? "");
        long elapsed = Math.Max(0, checked((long)Time.GetTicksMsec()) - _combatTestSkillClockAt);
        long remaining = state.Combat is {} combat ? Math.Max(0, combat.CooldownUntilMs - combat.ServerTimeMs - elapsed) : 0;
        var gates = _ui.CombatTestSkillBindings.OfType<CombatTestSkillBinding>().Select(b => b.SkillId).Distinct().Where(_combatTestLearnedById.ContainsKey).Select(id => _combatTestLearnedById[id]).Select(skill =>
        {
            bool canCast = CanCastCombatTestSkill(skill.SkillId, skill.MaximumExecutableLevel, out string reason);
            if (string.IsNullOrWhiteSpace(reason)) reason = canCast ? "点击施放，仍由服务器验证" : "等待当前战斗状态同步";
            return new CombatTestSkillGate(skill.SkillId, canCast, reason, remaining, Math.Max(remaining, state.CombatCooldownMs));
        }).ToArray();
        if (_ui.UpdateCombatTestSkillGates(CombatTestLegacySkillSync ? state.Revision : _combatTestSkillSync.Revision, ++_combatTestSkillGateSequence, gates, _combatTestSkillIntentResolved)) _combatTestSkillIntentResolved = false;
        _ui.RefreshCombatTestSkillsHud();
    }
}
