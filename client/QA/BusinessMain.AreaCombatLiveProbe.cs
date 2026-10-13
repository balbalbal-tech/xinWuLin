using Godot;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task<int> RunAreaCombatLiveProbe()
    {
        var checks=new List<string>();string? error=null;int exit=1;bool owns=false;
        string output=OS.GetEnvironment("JIANXIA_AREA_LIVE_OUTPUT");
        object? castReport=null;
        void Check(bool pass,string name){if(!pass)throw new InvalidOperationException(name);checks.Add(name);GD.Print("PASS AREA_LIVE "+name);}
        async Task Until(Func<bool> predicate,string label,int seconds=120)
        {ulong start=Time.GetTicksMsec();while(!predicate()){if(Time.GetTicksMsec()-start>(ulong)seconds*1000)throw new TimeoutException(label+":"+_adventure.CombatTestVisualDiagnostic);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}}
        IEnumerable<Node> Nodes(Node root){yield return root;foreach(var c in root.GetChildren())foreach(var n in Nodes(c))yield return n;}
        Button? Button(string name)=>Nodes(_ui).OfType<Button>().FirstOrDefault(b=>b.Name==name&&b.IsVisibleInTree()&&!b.Disabled);
        bool Stable(int map)=>AdventureGameplayReady&&_combatTestState?.Map==map&&_combatTestSaved&&CombatTestSnapshotCurrent(out _)&&_pendingCombatTest is null&&_adventureMovement is{Saved:true,Moving:false};
        async Task NpcAction(string action){await Until(()=>Stable(100)&&_ui.CombatTestNpcOpen&&CombatTestContactCurrent,"npc_"+action);CombatTestNpcAction(_combatTestState!,action);Check(_combatTestRequest?.Request is CombatTestActionRequest q&&q.Action==action,"sent_"+action);if(action!="travel-out")await Until(()=>_pendingCombatTest is null&&_combatTestSaved,"saved_"+action);}
        bool WeaponMatches(int mask,int type)=>mask==-1||type is >=0 and <=14&&(mask&(1<<type))!=0||type==-1&&(mask&(1<<15))!=0;
        try{
            if(!Path.IsPathFullyQualified(output)||Directory.Exists(output)||File.Exists(output))throw new InvalidOperationException("fresh_absolute_output_required");Directory.CreateDirectory(output);owns=true;
            string random=Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLowerInvariant();
            Authenticate("ac"+random,Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24)),true);
            await Until(()=>_authenticated&&!_authPending&&_adventureCatalog is{CanCreate:true}&&_pendingAdventureCatalog is null,"registered");
            CreateAdventureCharacter("麒"+random,1011,"male");
            await Until(()=>_pendingAdventureCreate is null&&_pendingAdventureCatalog is null&&Button("EnterSelectedCharacter") is not null,"created");
            Button("EnterSelectedCharacter")!.EmitSignal(BaseButton.SignalName.Pressed);
            await Until(()=>Stable(100)&&IndependentSkillSyncReady,"town_ready");
            ApproachStarterNpc(CombatTestContract.NpcKey);await Until(()=>_ui.CombatTestNpcOpen&&Stable(100),"npc_approached");
            await NpcAction("level-60");await NpcAction("learn-all-skills");
            await Until(()=>IndependentSkillSyncReady&&_combatTestSkillSync.Skills?.Count==1245&&_ui.SkillSyncQaCount==1245,"real_learned1245");
            var skill=FindCombatTestLearnedSkill(2439);
            Check(skill is{Supported:true,ExecutionKind:"test-proxy-circle-pulse",SourceClientSkillId:11392},"real_learned2439_circle_source11392");
            Check(_ui.SkillSyncQaBind(2439),"real_skillbook_shortcut2439_bound");
            await NpcAction("grant-equipment");
            var weapon=_combatTestState!.Items.First(i=>i.CanEquip&&i.AllowedEquipmentSlot==2&&WeaponMatches(skill!.WeaponRequirementMask,i.WeaponType));
            Check(CombatTestItemGate.TryIntent(_combatTestState,weapon.InstanceId,weapon.Generation,"equip",DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),out var equip,out _)&&SendCombatTestAction(equip),"real_matching_weapon_equip_sent");
            await Until(()=>Stable(100)&&_combatTestState!.Items.Any(i=>i.InstanceId==weapon.InstanceId&&i.EquipmentSlot==2),"weapon_saved");
            await NpcAction("travel-out");await Until(()=>Stable(105)&&_ui.CombatTestSkillsAvailable&&_adventure.CombatTestActorsReady,"field_ready");
            var rows=_combatTestState!.Combat!.Monsters;
            var map=_adventure.Map??throw new InvalidOperationException("map_unavailable");
            var main=rows.Where(m=>m.Hp>0&&m.ModelResource=="monster_10019"&&rows.Count(n=>n.Hp>0&&
                Math.Pow((double)n.Position.X-m.Position.X,2)+Math.Pow((double)n.Position.Z-m.Position.Z,2)<=36&&
                map.IsWalkableSegment(new(m.Position.X,m.Position.Z),new(n.Position.X,n.Position.Z)))>=3)
                .OrderBy(m=>Vec3.Distance(_adventureMovement!.Position,m.Position)).ThenBy(m=>m.EntityId).FirstOrDefault()
                ??throw new InvalidOperationException("no_live_three_target_humanoid_cluster");
            Check(map.TryCombatTestAttackDestination(_adventureMovement!.Position,main.Position,out var destination),"normal_navigation_destination");
            MoveAdventure(destination);await Until(()=>Stable(105)&&Vec3.Distance(_adventureMovement!.Position,destination)<.1,"real_saved_movement_near_cluster");
            main=_combatTestState!.Combat!.Monsters.Single(m=>m.EntityId==main.EntityId);
            var binding=CurrentWorldSyncOwner().View;
            var target=new CombatTestTargetRef(binding.CharacterId,binding.CharacterGeneration,binding.MovementSession,binding.MapEpoch,
                _combatTestState.Combat.Epoch,main.EntityId,main.Generation,main.Revision,binding.AuthenticationEpoch,binding.ViewEpoch);
            Check(_adventure.SelectCombatTestTarget(target),"normal_projection_target_selected");
            await Until(()=>Stable(105)&&CanCastCombatTestSkill(2439,1,out _)&&!_ui.SkillUiProbeRootButton(0).Disabled,"normal_ui_controller_cast_gates");
            var counts=_adventure.AreaLiveCounts;long observations=_adventure.CombatCastVisualObservationCount,captures=CombatVisualCaptureCount;
            _ui.SkillUiProbeRootButton(0).EmitSignal(BaseButton.SignalName.Pressed);
            Check(_combatTestRequest?.Request is CombatTestActionRequest{Action:"cast-skill",SkillId:2439},"real_shortcut_signal_controller_send2439");
            var command=(CombatTestActionRequest)_combatTestRequest!.Request;
            await Until(()=>_adventure.CombatCastVisualObservationCount>observations,"production_saved_reply_observed");
            var initial=_adventure.LastCombatTestVisualResult;
            Check(CombatVisualCaptureCount==captures+1&&LastCombatVisualCaptureReason=="context_captured","production_learned_context_captured");
            Check(initial is{CastPlayed:true,FeedbackDeferred:true}&&initial.Receipt.OperationId==command.OperationId&&initial.Receipt.AreaTargets.Count==3,"production_three_target_original_action_started");
            var receipt=initial!.Receipt;int lethal=receipt.AreaTargets.Count(r=>r.Died);
            Check(_adventure.AreaLiveHeldLifeCount==lethal,"every_saved_lethal_pose_held");
            Check(receipt.AreaTargets.All(r=>_combatTestState!.Combat!.Monsters.Single(m=>m.EntityId==r.TargetId).Hp==r.Result.HpAfter),"all_authoritative_hp_already_applied");
            if(receipt.AreaTargets[0].Died)Check(_adventure.SelectedCombatTestTarget is null,"dead_main_selection_cleared_immediately");
            await Until(()=>_adventure.LastCombatTestVisualResult is{FeedbackDeferred:false} result&&result.Receipt.OperationId==command.OperationId,"real_clock_common_pulse1000",10);
            var afterCounts=_adventure.AreaLiveCounts;var final=_adventure.LastCombatTestVisualResult!;
            int hits=receipt.AreaTargets.Count(r=>r.Result.Kind=="AreaDamage"),misses=3-hits;
            Check(afterCounts.Chant-counts.Chant==1&&afterCounts.Death-counts.Death==lethal&&afterCounts.Hurt-counts.Hurt==hits-lethal,"three_life_native_reactions_from_real_reply");
            Check(afterCounts.Damage-counts.Damage==hits&&afterCounts.Miss-counts.Miss==misses,"three_real_damage_or_miss_texts");
            Check(final.Diagnostic.Contains("cast1000ms")&&_adventure.AreaLiveHeldLifeCount==0,"common1000_pulse_releases_all_holds");
            castReport=new{command.SkillId,command.TargetId,receipt.SourceClientSkillId,receipt.ExecutionKind,targets=receipt.AreaTargets,
                initial.CastPlayed,initial.FeedbackDeferred,lethal,hits,misses,final.Diagnostic,final.TargetFeedbackDiagnostic};
            await ToSignal(GetTree().CreateTimer(1.5),SceneTreeTimer.SignalName.Timeout);
            Check(_adventure.AreaLiveCounts==afterCounts,"worldsync_does_not_replay_target_presentation");
            LeaveCharacter();await Until(()=>_selected==0&&!_leaving,"left_character");Logout();await Until(()=>!_authenticated&&!_logoutPending,"logged_out");exit=0;
        }catch(Exception e){error=e.ToString();GD.PushError(error);}
        if(owns)File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=checks.Count,assertions=checks,error,cast=castReport,
            realHostTcp=true,productionBusinessMainHandle=true,realSkillbookShortcutSignal=true,manualClock=false,syntheticSaved=false,physicalMouseEvidence=false,actualPixels=false,actualAudibility=false},new JsonSerializerOptions{WriteIndented=true}));
        return exit;
    }
}
