using Godot;
using Jianxia2.Shared;
using System.Globalization;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly CombatTestSkillRangeCache _combatTestSkillRange = new();
    private Task? _combatTestSkillRangeWrite;
    // A deployment assertion, not negotiation. Unknown/old endpoints are never probed.
    private bool CombatTestSkillRangeEndpointConfirmed => OS.GetCmdlineUserArgs().Contains("--combat-test-skill-range-v1-server-confirmed");
    private void SyncCombatTestSkillRangeScope()
    {
        var state=_combatTestState;
        CombatTestSkillRangeCache.Scope? scope = CombatTestSkillRangeEndpointConfirmed && _connection.Connected &&
            IndependentSkillSyncReady && CombatTestOwner && _combatTestSaved && state is { Combat:{} } &&
            CombatTestSkillSyncCodec.IsHash(state.Combat.RulesSha256)
            ? new(CurrentSkillSyncOwner,state.CharacterId,state.Generation,_combatTestSkillSync.Session,
                _combatTestSkillSync.Revision,_combatTestSkillSync.Hash,CombatTestStaticSkillCatalog.Sha256,state.Combat.RulesSha256) : null;
        _combatTestSkillRange.SetScope(scope);
        if(_combatTestSkillRange.Pending is not null && _combatTestSkillRangeWrite is { } write && (write.IsFaulted || write.IsCanceled))
        { _ = write.Exception; _combatTestSkillRange.Fail("send_failed"); }
        _combatTestSkillRange.Tick(checked((long)Time.GetTicksMsec()));
    }
    private (string Text,bool CanQuery) DescribeCombatTestSkillRange(int skillId,int level)
    {
        SyncCombatTestSkillRangeScope();
        if(!CombatTestSkillRangeEndpointConfirmed)return ("范围查询未启用：未明确确认配套服务端，不发送探测。",false);
        var skill=FindCombatTestLearnedSkill(skillId);
        if(skill is not {Supported:true} || level<1 || level>skill.MaximumExecutableLevel)
            return ("当前技能或等级的执行资料未确认，范围不可查询。",false);
        if(_combatTestSkillRange.Read(skillId,level) is {} entry)
        {
            if(entry.Range is double range)return ($"所选{level}级：NEW同技能规则距离上限 {range.ToString("0.###",CultureInfo.InvariantCulture)}（地图投影单位；非原版分级距离）。只读上限，不代表视线、路线可达或可以施放。",false);
            return (entry.Code=="waiting"?"正在查询当前技能范围；不是施放请求。":"本次范围查询不可用（"+entry.Code+"）；不自动重试，技能状态更新后可重新查询。",false);
        }
        bool ready=_combatTestSkillRange.CanQuery(skillId,level);
        return (ready?"可显式查询当前技能范围；不施放、不移动。":"等待当前已保存角色、技能流及战斗规则，或另一范围查询/本流查询上限。",ready);
    }
    private void RequestCombatTestSkillRange(int skillId,int level)
    {
        if(!DescribeCombatTestSkillRange(skillId,level).CanQuery)return;
        var q=_combatTestSkillRange.Begin(skillId,level,checked((long)Time.GetTicksMsec()));
        if(q is null)return;
        try
        {
            _combatTestSkillRangeWrite=_connection.SendAsync(CombatTestSkillRangeOp.Query,q);
            // Observe write faults even if a later owner change retires this read; no UI mutation off-thread.
            _ = _combatTestSkillRangeWrite.ContinueWith(t=>{_ = t.Exception;},CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted|TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
        }
        catch(Exception e) when(e is IOException or InvalidOperationException)
        { _combatTestSkillRange.Fail("send_failed"); }
        _ui.RefreshCombatTestSkillRange();
    }
    private void HandleCombatTestSkillRange(Packet packet)
    {
        SyncCombatTestSkillRangeScope();
        if(_combatTestSkillRange.Pending is null || packet.Payload.Length>2048)return;
        try
        {
            using var doc=JsonDocument.Parse(packet.Payload,new JsonDocumentOptions{MaxDepth=3});
            if(doc.RootElement.ValueKind!=JsonValueKind.Object)return;
            string[] fields="version requestId requestOpcode accepted saved code characterId generation skillSession revision contentSha256 catalogSha256 skillId level rulesSha256 targetRange".Split(' ');
            var properties=doc.RootElement.EnumerateObject().ToArray();
            if(properties.Length!=fields.Length || properties.Select(p=>p.Name).Distinct().Count()!=fields.Length || properties.Any(p=>!fields.Contains(p.Name)))return;
            foreach(string name in new[]{"requestId","code","skillSession","contentSha256","catalogSha256","rulesSha256"})
                if(doc.RootElement.GetProperty(name).ValueKind!=JsonValueKind.String || doc.RootElement.GetProperty(name).GetString() is not {} text || text.Length>128 || text.Any(c=>c<32||c>126))return;
            var reply=packet.Json<CombatTestSkillRangeReply>();
            if(_combatTestSkillRange.Observe(reply))_ui.RefreshCombatTestSkillRange();
        }
        catch(Exception e) when(e is JsonException or InvalidOperationException or FormatException or OverflowException or ArgumentException)
        { /* Malformed frames never populate a result; the bounded read expires. */ }
    }
    private void ProcessCombatTestSkillRange()
    { SyncCombatTestSkillRangeScope(); if(CombatTestUiAlive)_ui.RefreshCombatTestSkillRange(); }
}
