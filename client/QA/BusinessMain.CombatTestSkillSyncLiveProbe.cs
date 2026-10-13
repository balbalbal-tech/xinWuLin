using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task<int> RunCombatTestSkillSyncLiveProbe()
    {
        var checks = new List<string>(); string? error = null; int exit = 1;
        string output = OS.GetEnvironment("COMBAT_TEST_SKILL_SYNC_LIVE_OUTPUT");
        void Check(bool pass,string name) { if(!pass)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS SKILL_SYNC_LIVE "+name); }
        async Task Until(Func<bool> predicate,string label,int seconds=90)
        { ulong start=Time.GetTicksMsec(); while(!predicate()){if(Time.GetTicksMsec()-start>(ulong)seconds*1000)throw new TimeoutException(label);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);} }
        IEnumerable<Node> Nodes(Node root) { yield return root; foreach(var c in root.GetChildren())foreach(var n in Nodes(c))yield return n; }
        Button? Button(string name)=>Nodes(_ui).OfType<Button>().FirstOrDefault(b=>b.Name==name&&b.IsVisibleInTree()&&!b.Disabled);
        bool Stable(int map)=>AdventureGameplayReady&&_combatTestState?.Map==map&&_combatTestSaved&&CombatTestSnapshotCurrent(out _)&&_pendingCombatTest is null&&_adventureMovement is {Saved:true,Moving:false};
        async Task NpcAction(string action)
        {
            await Until(()=>Stable(100)&&_ui.CombatTestNpcOpen&&CombatTestContactCurrent,"npc_ready_"+action);
            CombatTestNpcAction(_combatTestState!,action);
            Check(_combatTestRequest?.Request is CombatTestActionRequest q&&q.Action==action,"dispatched_"+action);
            if(action!="travel-out")await Until(()=>_pendingCombatTest is null&&_combatTestSaved,"saved_"+action);
        }
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required"); Directory.CreateDirectory(output);
            string random=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();
            Authenticate("ss"+random,Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)),true);
            await Until(()=>_authenticated&&!_authPending&&_adventureCatalog is {CanCreate:true}&&_pendingAdventureCatalog is null,"registered");
            CreateAdventureCharacter("同"+random,1011,"male");
            await Until(()=>_pendingAdventureCreate is null&&_pendingAdventureCatalog is null&&Button("EnterSelectedCharacter") is not null,"created");
            Button("EnterSelectedCharacter")!.EmitSignal(BaseButton.SignalName.Pressed);
            await Until(()=>Stable(100)&&IndependentSkillSyncReady,"town_negotiated");
            Check(_skillSyncQueries==1&&_skillSyncSnapshots==1&&_combatTestSkillSync.Skills?.Count==0,"initial_single_query_empty_snapshot");
            string session=_combatTestSkillSync.Session;
            ApproachStarterNpc(CombatTestContract.NpcKey);
            await Until(()=>_ui.CombatTestNpcOpen&&Stable(100),"npc_approached");
            await NpcAction("level-60"); await NpcAction("learn-all-skills");
            await Until(()=>IndependentSkillSyncReady&&_combatTestSkillSync.Skills?.Count==1245&&_ui.SkillSyncQaCount==1245,"all1245_joined_ui");
            Check(_skillSyncChanges==1,"learn_all_one_changed");
            int bind=_combatTestLearnedById.Values.First(s=>s.Supported&&!s.Passive).SkillId;
            Check(_ui.SkillSyncQaBind(bind),"real_ui_book_shortcut_bound");
            await NpcAction("travel-out"); await Until(()=>Stable(105)&&_ui.CombatTestSkillsAvailable,"field_new_world_skill_gates_sampled");
            Check(_combatTestSkillSync.Session==session&&_ui.CombatTestSkillBindings[0]?.SkillId==bind&&_ui.SkillSyncQaCount==1245,"field_preserves_skill_session_and_shortcut");
            Check(_skillSyncMapSuspensions==1&&_skillSyncMapGatesClosed,"outward_old_world_cast_gate_closed");
            await Until(()=>Stable(105)&&CanReturnCombatTest(out _),"return_ready");ReturnCombatTestToTown();
            Check(_combatTestRequest?.Request is CombatTestActionRequest {Action:"travel-return"},"return_dispatched");
            await Until(()=>Stable(100)&&_ui.CombatTestSkillsAvailable,"town_new_world_skill_gates_sampled");
            Check(_combatTestSkillSync.Session==session&&_ui.CombatTestSkillBindings[0]?.SkillId==bind&&_ui.SkillSyncQaCount==1245,"return_preserves_skill_session_and_shortcut");
            Check(_skillSyncMapSuspensions==2&&_skillSyncMapGatesClosed,"both_map_transitions_close_cast_gates");
            Check(_skillSyncQueries==1&&_skillSyncSnapshots==1&&_skillSyncNonzeroPages==0,"no_map_skill_requery_or_78_page_requests");
            LeaveCharacter();await Until(()=>_selected==0&&!_leaving,"left_character");
            Check(_combatTestSkillSync.Skills is null&&_ui.CombatTestSkillBindings.All(b=>b is null),"leave_destroys_skill_owner_and_shortcuts");
            Logout();await Until(()=>!_authenticated&&!_logoutPending,"logged_out");exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new {status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,queries=_skillSyncQueries,snapshots=_skillSyncSnapshots,changed=_skillSyncChanges,nonzeroPages=_skillSyncNonzeroPages,mapSuspensions=_skillSyncMapSuspensions,realHost=true,realUiBook=true,physicalMouseEvidence=false},new JsonSerializerOptions{WriteIndented=true}));
        return exit;
    }
}
