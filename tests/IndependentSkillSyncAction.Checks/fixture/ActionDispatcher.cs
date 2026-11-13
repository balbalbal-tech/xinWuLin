using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void HandleAction(ActionResult result)
    {
        if (!LegacyGameplayEnabled) return;
        if (IsCombatTestRequest(result.RequestOpcode) && !CombatTestActionMatches(result)) return;
        if (IsOrdinaryStorageRequest(result.RequestOpcode) && !OrdinaryStorageActionMatches(result)) return;
        if (IsOrdinaryCraftingRequest(result.RequestOpcode) && !OrdinaryCraftingActionMatches(result)) return;
        if (IsOrdinaryGrowthRequest(result.RequestOpcode) && !OrdinaryGrowthActionMatches(result)) return;
        if (IsStarterStoryOpcode(result.RequestOpcode) && !StarterStoryActionMatches(result)) return;
        if (Quest283Envelope.IsRequest(result.RequestOpcode) && !Quest283ActionMatches(result)) return;
        if (IsActiveSkillRequest(result.RequestOpcode) && !ActiveSkillActionMatches(result)) return;
        if (IsOrdinaryCombatRequest(result.RequestOpcode) && !OrdinaryCombatActionMatches(result)) return;
        if (IsNoviceHuntingOpcode(result.RequestOpcode) && !NoviceHuntingActionMatches(result)) return;
        if (IsStarterTrainingOpcode(result.RequestOpcode) && !StarterTrainingActionMatches(result)) return;
        if (IsCombatSkillRequest(result.RequestOpcode) && !CombatSkillActionMatches(result)) return;
        if(result.Version!=1||result.RequestId is null||result.Error is null)return;
        if (result.RequestId.Length == 0 && result.Error == "session_replaced" && _authenticated) { ConnectionLost("角色会话已被另一连接接替，请重新登录"); return; }
        if (IsWantedWarrantOpcode(result.RequestOpcode) && !WantedWarrantActionMatches(result)) return;
        if (IsWantedRecoveryOpcode(result.RequestOpcode) && !WantedRecoveryActionMatches(result)) return;
        if (IsPlayerGrowthOpcode(result.RequestOpcode) && !PlayerGrowthActionMatches(result)) return;
        if (IsWantedCombatOpcode(result.RequestOpcode) && !WantedCombatActionMatches(result)) return;
        if (IsWantedLifecycleOpcode(result.RequestOpcode) && !WantedLifecycleActionMatches(result)) return;
        if (!Match(result.RequestId, result.RequestOpcode, out var pending)) return;
        _pending.Remove(result.RequestId);
        if (!result.Success && result.Error is "session_expired_or_revoked" or "authentication_required") { ConnectionLost("登录已失效：" + result.Error); return; }
        if (IndependentSkillFailure(result)) return;
        if (CombatTestActionFailure(result)) return;
        if (FactionTravelActionFailure(result)) return;
        if (Quest283ActionFailure(result)) return;
        AdventureActionFailure(result);
        OrdinaryCombatActionFailure(result); StarterStoryActionFailure(result); StarterTrainingActionFailure(result); NoviceHuntingActionFailure(result); CombatSkillActionFailure(result); ActiveSkillActionFailure(result); OrdinaryGrowthActionFailure(result); OrdinaryCraftingActionFailure(result); OrdinaryStorageActionFailure(result);
        TrainingActionFailure(result);
        WantedActionFailure(result);
        WantedTurnInActionFailure(result);
        WantedLifecycleActionFailure(result);
        WantedCombatActionFailure(result);
        WantedWarrantActionFailure(result);
        WantedRecoveryActionFailure(result);
        PlayerGrowthActionFailure(result);
        if (result.RequestId == _pendingDialogue)
        {
            _pendingDialogue = null; _ui.SetBusinessBusy(false); _ui.CloseBusinessLocally();
            _ui.SetStatus("操作未完成：" + result.Error + "。请重新与NPC交谈。", true);
        }
        if (result.RequestId == _pendingSelection)
        {
            _pendingSelection = null; _ui.SetBusinessBusy(false);
            if (result.Success) { _selected = pending.Character; _eventCursor = 0; _pendingEvents = null; }
            else if (_travelIntent is not null) { CancelFactionTravelRecovery(true); ConnectionLost("角色恢复失败，请正常登录后核对传送结果"); return; }
            else if (!WantedEnvelopeProbeOnly || AdventureProbeEnabled) RequestAdventureCatalog();
        }
        if (result.RequestId == _pendingEvents) _pendingEvents = null;
        if (!result.Success) { _ui.SetStatus("操作未完成：" + result.Error, true); if (result.RequestOpcode == Op.CharacterLeave) _leaving = false; return; }
        if (result.RequestOpcode == Op.Logout && _logoutPending) { ConnectionLost("已退出登录"); return; }
        if (result.RequestOpcode == Op.CharacterLeave && _leaving) { _leaving = false; _eventCursor = 0; _ui.ResetBusinessUi(); Send(Op.CharacterList, new EmptyRequest()); }
    }
}
