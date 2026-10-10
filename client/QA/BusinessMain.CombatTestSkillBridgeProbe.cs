using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunCombatTestSkillBridgeProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_SKILL_BRIDGE_OUTPUT");int exit=1;string? error=null;object? producer=null;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);
            _ui=new SkillUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);InitializeCombatTest();ProbeOwner();
            _ui.ShowAdventureWorld(_cachedBusinessState!);
            _travelState=_travelState! with{MapEpoch="initial",ActorRevision=3,PlayerRevision=4,ProfileSemanticSha256=FactionTravelContract.QuanzhouSemanticSha256};
            var state=ProbeState() with{LearnedSkillCount=1,LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("35:1"))).ToLowerInvariant(),
                Skills=[new(){SkillId=35,Name="罗汉拳",Level=1,MaxLevel=20,Executable=true,ExecutionKind="test-proxy-single-impact",WeaponRequirement=-1}]};
            _combatTestState=state;_combatTestStateMapEpoch="initial";_combatTestStateViewEpoch=_adventure.LoadEpoch;
            ObserveCombatTestAdditionalState(state,true,false);await ProbeFrames(2);
            ProbeCheck(_combatTestSkillPages.Complete?.Count==1&&FindCombatTestLearnedSkill(35) is not null,"rebuilt_bridge_accepts_complete_hashed_page");
            OpenOrdinarySkills();await ProbeFrames(2);
            ProbeCheck(_ui.CombatTestSkillsOpen,"original_skill_button_route_opens_integrated_test_panel");
            OpenOrdinarySkills();ProbeCheck(!_ui.CombatTestSkillsOpen,"existing_f5_route_toggles_current_test_panel");
            OpenOrdinarySkills();await ProbeFrames(2);
            using(var escape=new InputEventKey{Pressed=true,Keycode=Key.Escape})
                ProbeCheck(CombatTestInput(escape)&&!_ui.CombatTestSkillsOpen,"test_skill_escape_is_consumed_and_closes_only_current_panel");
            // Setup binds a local shortcut through the pure presentation model.
            // The actual signal below still traverses the original HUD handler,
            // its pending latch and the real reconstructed controller's last gate.
            ProbeCheck(_ui.SkillUiProbeBook.Select(35,1)&&_ui.SkillUiProbeBook.Bind(0),"fixture_binds_one_authorized_skill_to_original_slot");
            _combatTestSkillGateSequence=10;
            ProbeCheck(_ui.UpdateCombatTestSkillGates(state.Revision,10,[new(35,true,"synthetic_previous_frame_gate")],false),"fixture_previous_frame_green_gate");
            _ui.RefreshCombatTestSkillsHud();await ProbeFrames(2);
            var root=_ui.SkillUiProbeRootButton(0);var icon=_ui.SkillUiProbeIconButton(0);
            ProbeCheck(!ReferenceEquals(root,icon)&&!root.Disabled&&!icon.Disabled,"distinct_original_root_icon_aliases_are_enabled");
            _combatProbeListener=new TcpListener(IPAddress.Loopback,0);_combatProbeListener.Start(1);await RecoveryConnect();
            _adventureMovement=_adventureMovement! with{PositionRevision=5};
            int intents=0;_ui.CombatTestSkillCastRequested+=(_,_)=>intents++;
            root.EmitSignal(Button.SignalName.Pressed);icon.EmitSignal(Button.SignalName.Pressed);
            ProbeCheck(intents==1&&_ui.SkillUiProbeBook.Pending&&_combatTestSkillIntentResolved&&_pendingCombatTest is null,
                "one_local_intent_is_known_unsent_after_freshness_last_gate_refusal");
            await ProbeFrames(2);ProbeCheck(_combatProbePeer!.Available==0,"known_unsent_refusal_has_zero_outbound_packets");
            ProcessCombatTestSkillUi();
            ProbeCheck(!_ui.SkillUiProbeBook.Pending&&!_combatTestSkillIntentResolved&&root.Disabled&&icon.Disabled,
                "bridge_resolves_only_unsent_local_latch_while_stale_gate_remains_closed");
            for(int i=0;i<3;i++){ProcessCombatTestSkillUi();await ProbeFrames(1);}
            ProbeCheck(intents==1&&_pendingCombatTest is null&&_combatProbePeer.Available==0,"no_automatic_cast_replay_after_unsent_resolution");
            _adventureMovement=_adventureMovement with{PositionRevision=4};
            _ui.UpdateCombatTestSkillGates(state.Revision,++_combatTestSkillGateSequence,[new(35,true,"synthetic_previous_frame_gate")],false);_ui.RefreshCombatTestSkillsHud();
            root.EmitSignal(Button.SignalName.Pressed);ProcessCombatTestSkillUi();
            ProbeCheck(intents==2&&!_ui.SkillUiProbeBook.Pending&&_combatProbePeer.Available==0,
                "native_map_not_ready_last_gate_also_releases_known_unsent_intent_without_packet");
            var changedCatalog=state with{SkillCatalogSha256=new string('7',64),Skills=[state.Skills[0] with{Executable=false,UnavailableCode="catalog_changed"}]};
            _combatTestState=changedCatalog;ObserveCombatTestAdditionalState(changedCatalog,true,false);ProcessCombatTestSkillUi();
            ProbeCheck(FindCombatTestLearnedSkill(35) is null&&root.Disabled,"same_revision_changed_catalog_cannot_reuse_old_executable_metadata");
            var advancedCatalog=changedCatalog with{Revision=state.Revision+1};_combatTestState=advancedCatalog;
            ObserveCombatTestAdditionalState(advancedCatalog,true,false);ProcessCombatTestSkillUi();
            ProbeCheck(FindCombatTestLearnedSkill(35) is{Supported:false},"later_revision_replaces_catalog_metadata_under_model_fence");
            _adventureMovement=_adventureMovement with{Session=new string('9',32)};ProcessCombatTestSkillUi();
            ProbeCheck(FindCombatTestLearnedSkill(35) is null&&root.Disabled,"session_replacement_retires_learned_lookup_and_hud_gate");
            ResetCombatTestSkillUi();ProbeOwner();_ui.ShowAdventureWorld(_cachedBusinessState!);
            var all=Enumerable.Range(1,1245).Select(id=>new CombatTestSkillSnapshot{SkillId=id,Name="合成分页技能"+id,Level=1,MaxLevel=1}).ToArray();
            string digest=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n",all.Select(skill=>skill.SkillId+":1"))))).ToLowerInvariant();
            for(int page=0;page<26;page++)
            {
                RequestCombatTestState(page);var query=(await ProbeRead()).Json<CombatTestStateRequest>();
                ProbeCheck(query.SkillPage==page,"bridge_dispatches_explicit_read_page_"+page);
                var paged=ProbeState() with{LearnedSkillCount=1245,SkillPageCount=26,SkillPage=page,LearnedSkillsSha256=digest,Skills=all.Skip(page*48).Take(48).ToArray()};
                if(page==0)
                {
                    var wrong=paged with{SkillPage=1,Skills=all.Skip(48).Take(48).ToArray()};
                    ProbeDeliver(new(){RequestId=query.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=wrong});
                    ProbeCheck(_pendingCombatTest==query.RequestId&&_combatTestSkillPages.ReceivedPages==0,"bridge_wrong_page_does_not_seed_buffer_or_retire_read");
                    ProbeDeliver(new(){RequestId=new string('8',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=paged});
                    ProbeCheck(_pendingCombatTest==query.RequestId&&_combatTestSkillPages.ReceivedPages==0,"bridge_wrong_nonce_does_not_seed_buffer_or_retire_read");
                }
                ProbeDeliver(new(){RequestId=query.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=paged});
                ProbeCheck(_pendingCombatTest is null&&_combatTestSkillPages.ReceivedPages==page+1,"matched_page_observed_"+page);
                if(page<25)ProbeCheck(_combatTestSkillPages.Complete is null&&FindCombatTestLearnedSkill(35) is null&&!_ui.CombatTestSkillsAvailable&&!CanCastCombatTestSkill(35,1,out _),"partial_catalog_never_exposes_learned_permission_"+page);
            }
            ProbeCheck(_combatTestSkillPages.Complete?.Count==1245&&_combatTestLearnedById.Count==1245&&_ui.CombatTestSkillsAvailable,"all_26_matching_pages_validate_hash_before_complete_skill_ui");
            exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        finally
        {
            FinishCombatTestNpcRebuildProbe();
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=_combatProbeChecks.Count,assertions=_combatProbeChecks,error,producer,
                syntheticOwner=true,syntheticWire=true,syntheticPreviousFrameGate=true,originalHudSignalHandlers=true,realTcpLoopback=true,realHost=false,nativeReady=false,rendered=false},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("COMBAT_TEST_SKILL_BRIDGE "+(exit==0?"PASS":"FAIL")+" checks="+_combatProbeChecks.Count);GetTree().Quit(exit);
        }
    }
}
