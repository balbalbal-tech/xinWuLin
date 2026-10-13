using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal async Task RunCombatTestNpcClickProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_NPC_CLICK_OUTPUT");bool baseline=OS.GetEnvironment("COMBAT_TEST_NPC_CLICK_BASELINE")=="1";
        int exit=1;string? error=null;object? producer=null;var checks=new List<object>();
        void Check(bool ok,string label){checks.Add(new{label,passed=ok});GD.Print((ok?"PASS ":"FAIL ")+label);if(!ok&&!baseline)throw new InvalidOperationException(label);}
        void Mouse(Vector2 point,MouseButton button,bool down)
        {
            using var e=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=button,Pressed=down,ButtonMask=down&&button==MouseButton.Left?MouseButtonMask.Left:(MouseButtonMask)0};
            GetViewport().PushInput(e,true);
        }
        async Task Down(Button button,Vector2? local=null)
        {
            var point=button.GetGlobalTransformWithCanvas()*(local??button.Size/2);
            using(var motion=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(motion,true);
            await ProbeFrames(1);Check(SourceClickGesture.IsPointerOverGui(GetViewport(),point),"option_pointer_is_gui");Mouse(point,MouseButton.Left,true);await ProbeFrames(1);
        }
        async Task Up(Button button,Vector2? local=null){Mouse(button.GetGlobalTransformWithCanvas()*(local??button.Size/2),MouseButton.Left,false);await ProbeFrames(1);}
        try
        {
            Directory.CreateDirectory(output);producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);
            _ui=new CombatTestNpcUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);
            InitializeCombatTest();ProbeOwner();await ProbeFrames(2);
            _combatProbeListener=new TcpListener(IPAddress.Loopback,0);_combatProbeListener.Start(1);var accept=_combatProbeListener.AcceptTcpClientAsync();
            Check(await _connection.ConnectAsync("127.0.0.1",((IPEndPoint)_combatProbeListener.LocalEndpoint).Port),"loopback_connected");_combatProbePeer=await accept;
            var skills=Enumerable.Range(1,1245).Select(id=>new CombatTestSkillSnapshot{SkillId=id,Name="测试技能"+id,Level=1,MaxLevel=1}).ToArray();
            string skillHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(string.Join("\n",skills.Select(x=>x.SkillId+":1"))))).ToLowerInvariant();
            _combatTestState=_combatTestState! with{Level=60,LearnedSkillCount=1245,SkillPageCount=26,Skills=skills.Take(48).ToArray(),LearnedSkillsSha256=skillHash,Menu=_combatTestState.Menu.Select(m=>m with{Label=m.Action switch{"level-60"=>"提升到60级","learn-all-skills"=>"学习所有门派技能（1级）",_=>m.Label}}).ToArray()};
            Check(CombatTestEnvelope.Valid(_combatTestState),"synthetic_1245_skill_page_is_well_shaped");
            int intents=0;_ui.CombatTestNpcActionRequested+=(_,_)=>intents++;
            _ui.ShowCombatTestNpcMenu(_combatTestState,"测试角色",travelAvailable:true);_combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;await ProbeFrames(3);
            var panel=_ui.CombatTestNpcProbePanel!;var first=_ui.CombatTestNpcProbeButtons("level-60")[0];
            var rich=SourcePrefabView.Descendants(panel.Object("$connectLbl")!).OfType<RichTextLabel>().Single();
            var scroll=SourcePrefabView.Descendants(panel).OfType<SourceScrollRegion>().Single();
            var headerRect=rich.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,rich.Size);var listRect=scroll.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,scroll.Size);
            Check(headerRect.End.Y<=listRect.Position.Y,"description_does_not_overlap_option_list");
            Check(first.Size.X>=1000&&first.Size.Y>=60,"original_full_width_row_hit_area_retained");
            await Down(first);DispatchCombatTest(CombatTestOp.StateRequest,new CombatTestStateRequest());var readPacket=await ProbeRead();var read=readPacket.Json<CombatTestStateRequest>();
            Check(!first.Disabled,"background_read_does_not_disable_held_option");await Up(first);
            Check(_combatTestRequest?.Request is CombatTestActionRequest{Action:"level-60"},"press_read_release_produces_command_once");
            if(baseline){exit=0;return;}
            var command=(await ProbeRead()).Json<CombatTestActionRequest>();
            Check(command.Action=="level-60"&&intents==1,"one_actual_pointer_gesture_sends_one_level_command");
            Check(rich.GetParsedText().Contains("正在提交"),"submitting_feedback_visible_inside_menu");
            ProbeDeliver(new(){RequestId=read.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=_combatTestState});
            Check(_pendingCombatTest==command.RequestId,"late_retired_read_cannot_retire_command");
            await Down(first);await Up(first);Check(intents==1&&_pendingCombatTest==command.RequestId&&_combatProbePeer.Available==0,"repeated_click_while_saving_sends_no_duplicate");
            void Saved(CombatTestActionRequest sent)
            {
                var next=_combatTestState! with{ActorRevision=sent.ExpectedActorRevision+1,PlayerRevision=sent.ExpectedPlayerRevision+1,Revision=sent.ExpectedTestRevision+1};
                ProbeDeliver(new(){RequestId=sent.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=next});
            }
            Saved(command);await ProbeFrames(2);
            Check(_pendingCombatTest is null&&_combatTestSaved&&!first.Disabled,"saved_reply_reenables_same_option");
            Check(rich.GetParsedText().Contains("已确认并保存")&&rich.GetParsedText().Contains("提升到60级"),"already_level60_still_has_explicit_saved_feedback");
            Check(ReferenceEquals(panel,_ui.CombatTestNpcProbePanel)&&ReferenceEquals(first,_ui.CombatTestNpcProbeButtons("level-60")[0]),"poll_and_reply_retain_real_button_identity");
            string savedText=rich.GetParsedText();
            DispatchCombatTest(CombatTestOp.StateRequest,new CombatTestStateRequest());var query=(await ProbeRead()).Json<CombatTestStateRequest>();
            ProbeDeliver(new(){RequestId=query.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=_combatTestState});await ProbeFrames(2);
            Check(rich.GetParsedText()==savedText,"background_refresh_preserves_saved_feedback");
            var learn=_ui.CombatTestNpcProbeButtons("learn-all-skills")[0];
            for(int repetition=0;repetition<2;repetition++)
            {
                var edge=new Vector2(repetition==0?12:learn.Size.X-12,learn.Size.Y/2);await Down(learn,edge);await Up(learn,edge);
                Check(_combatTestRequest?.Request is CombatTestActionRequest{Action:"learn-all-skills"},"full_row_edge_click_learn_"+repetition);
                command=(await ProbeRead()).Json<CombatTestActionRequest>();Saved(command);await ProbeFrames(2);
                Check(rich.GetParsedText().Contains("已确认并保存")&&rich.GetParsedText().Contains("学习所有门派技能"),"repeat_learn_saved_feedback_"+repetition);
            }
            Check(intents==3,"exactly_three_explicit_completed_mutations");
            // Mirror the actual Host's already-completed menu flags separately
            // from the synthetic enabled controls used for the input race above.
            _combatTestState=_combatTestState! with{Menu=_combatTestState.Menu.Select(m=>m.Action switch{
                "level-60"=>m with{Enabled=false,Code="combat_test_already_level60"},
                "learn-all-skills"=>m with{Enabled=false,Code="combat_test_already_learned"},
                "grant-equipment"=>m with{Enabled=false,Code="synthetic_busy"},_=>m}).ToArray()};
            _ui.ShowCombatTestNpcMenu(_combatTestState,"测试角色",travelAvailable:true);await ProbeFrames(2);
            string RowText(string action)=>SourcePrefabView.ChildComponent<Label>((Control)_ui.CombatTestNpcProbeButtons(action)[0].GetParent(),"$nameLbl")!.Text;
            Check(first.Disabled&&learn.Disabled&&RowText("level-60").Contains("已完成")&&RowText("learn-all-skills").Contains("已完成"),"host_completed_flags_are_disabled_and_explicitly_labeled");
            Check(RowText("grant-equipment").Contains("暂不可用")&&!RowText("grant-equipment").Contains("已完成"),"other_disabled_reason_is_not_mislabeled_completed");
            await Down(learn);await Up(learn);Check(intents==3&&_pendingCombatTest is null&&_combatProbePeer.Available==0,"completed_learn_click_never_sends_or_overrides_server_gate");
            var beforeOffset=scroll.Offset;var wheelPoint=scroll.GetGlobalTransformWithCanvas()*new Vector2(scroll.Size.X/2,scroll.Size.Y/2);
            Mouse(wheelPoint,MouseButton.WheelDown,true);Mouse(wheelPoint,MouseButton.WheelDown,false);await ProbeFrames(2);
            Check(scroll.Offset>beforeOffset,"wheel_over_option_scrolls_list");
            var bar=SourcePrefabView.Descendants(panel).OfType<VScrollBar>().Single();
            Check(bar.IsVisibleInTree()&&Math.Abs(bar.Value-scroll.Offset)<.1,"visible_scrollbar_tracks_wheel");
            float heldOffset=scroll.Offset;_ui.ShowCombatTestNpcMenu(_combatTestState!,"测试角色",travelAvailable:true);await ProbeFrames(1);
            Check(scroll.Offset==heldOffset,"state_refresh_preserves_scroll_offset");
            // Native scrollbar groove receives an actual mouse click, independently
            // of the authored full-window background collider.
            scroll.SetOffset(0);await ProbeFrames(1);var barPoint=bar.GetGlobalTransformWithCanvas()*new Vector2(bar.Size.X/2,bar.Size.Y-20);
            Mouse(barPoint,MouseButton.Left,true);await ProbeFrames(1);Mouse(barPoint,MouseButton.Left,false);await ProbeFrames(1);
            Check(scroll.Offset>0,"native_scrollbar_click_is_not_eaten_by_background");
            for(int i=0;i<8;i++){Mouse(wheelPoint,MouseButton.WheelDown,true);Mouse(wheelPoint,MouseButton.WheelDown,false);}await ProbeFrames(2);
            Check(scroll.AtBottom,"all_options_reachable_by_mouse_wheel");
            var close=_ui.CombatTestNpcProbeButtons("close")[0];var closeRect=close.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,close.Size);
            Check(listRect.Encloses(closeRect),"last_leave_row_fully_inside_clip_at_bottom");
            await Down(close);await Up(close);Check(!_ui.CombatTestNpcOpen&&intents==3,"visible_leave_closes_without_gameplay_command");
            _ui.ShowCombatTestNpcMenu(_combatTestState!,"测试角色",travelAvailable:true);_combatTestNpcWanted=true;_combatTestNpcNavigation=_ui.CombatTestNavigationRevision;await ProbeFrames(2);
            Check(_ui.CombatTestNpcOpen&&SourcePrefabView.Descendants(_ui.CombatTestNpcProbePanel!).OfType<SourceScrollRegion>().Single().Offset==0,"reopen_resets_to_first_option");
            exit=0;
        }
        catch(Exception e){error=e.GetType().Name+":"+e.Message;GD.PushError(error);}
        finally
        {
            FinishCombatTestNpcRebuildProbe();File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=baseline?(exit==0?"BASELINE_COMPLETED":"FAIL"):(exit==0?"PASS":"FAIL"),baseline,checks,error,producer,realGodotNodes=true,realPointerEvents=true,syntheticOwner=true,syntheticWire=true,realTcpLoopback=true,realHost=false,rendered=false},new JsonSerializerOptions{WriteIndented=true}));GetTree().Quit(exit);
        }
    }
}
