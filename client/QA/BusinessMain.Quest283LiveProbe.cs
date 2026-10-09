using Godot;
using Jianxia2.Shared;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private Action<Exception>? _quest283LiveFailure;
    internal void ReportQuest283LiveFailure(Exception e)=>_quest283LiveFailure?.Invoke(e);
    internal async Task RunQuest283LiveProbe()
    {
        string profile=OS.GetEnvironment("QUEST283_LIVE_PROFILE"),output=OS.GetEnvironment("QUEST283_LIVE_OUTPUT");
        string mode=OS.GetEnvironment("QUEST283_LIVE_MODE");bool early=mode=="earned280",ownerLoss=mode=="expire-accept";
        bool resumeFinish=mode=="resume-shaolin-finish",resumeReturn=mode=="resume-shaolin-return",resumeObserve=mode=="resume-return-observe";
        if(mode is not ("earned280" or "expire-accept" or "learn-after-accept" or "resume-shaolin-finish" or "resume-shaolin-return" or "resume-return-observe"))
            throw new InvalidOperationException("explicit_live_mode_required");
        if(profile.Length==0||output.Length==0)throw new InvalidOperationException("explicit_private_profile_and_output_required");
        using var auth=JsonDocument.Parse(File.ReadAllBytes(profile));var account=auth.RootElement;
        string user=account.GetProperty("username").GetString()!,password=account.GetProperty("password").GetString()!;uint character=account.GetProperty("characterId").GetUInt32();
        Directory.CreateDirectory(output);var checks=new List<string>();var captures=new List<object>();var observations=new List<object>();string stage="starting";
        void Report(bool passed,string failure="")=>File.WriteAllText(Path.Combine(output,"quest283-live.json"),JsonSerializer.Serialize(new{
            passed,failure,stage,mode,checks,captures,observations,
            finalAuthority=new{quest=_quest283State is{} q?new{q.Phase,q.ActorRevision,q.PlayerRevision,q.PositionRevision,q.Experience,q.Sect,q.Code}:null,actorRevision=_cachedBusinessState?.Revision,worldRevision=_adventureWorld?.Self.Revision,movementRevision=_adventureMovement?.PositionRevision,learned=_ordinaryCombatState?.Learned.Select(x=>x.Id).ToArray(),ordinaryRevision=_ordinaryCombatState?.PlayerRevision,pendingQuest=_pendingQuest283?.Opcode,pendingCombat=_pendingOrdinaryCombat?.Opcode},source="exact genuine earned checkpoint; real BusinessMain/retained UI and production Host2450-2454/TCP; no injected gameplay replies",
            limits="fixed04 producer source; only explicitly logged cases covered; resume modes are separate processes over unchanged real durable checkpoints and do NOT prove continuous travel; user PNG runtime-only, original pixel equivalence unverified; no user video"},new JsonSerializerOptions{WriteIndented=true}));
        // Read-only QA telemetry: verify actual old-view retirement at transitions,
        // not a production memory policy or a budget increase.
        _adventure.Changed+=(phase,detail)=>GD.Print("QUEST283_VIEW_LIFETIME "+JsonSerializer.Serialize(new{
            phase,_adventure.CreatedScenes,_adventure.ReleasedScenes,_adventure.ActiveLoads,map=_adventure.Map?.MapId,
            childScenes=_adventure.GetChildren().OfType<Node3D>().Count(),
            managedBytes=GC.GetTotalMemory(false),staticBytes=Performance.GetMonitor(Performance.Monitor.MemoryStatic),
            resourceCount=Performance.GetMonitor(Performance.Monitor.ObjectResourceCount)}));
        var flow=new List<Quest283FlowObservation>();
        object Pending283Blockers()=>new{
            travel=_pendingTravel?.Opcode,training=_pendingStarterTraining?.Opcode,hunting=_pendingNoviceHunting?.Opcode,
            growth=_pendingOrdinaryGrowth?.Opcode,crafting=_pendingOrdinaryCrafting?.Opcode,storage=_pendingOrdinaryStorage?.Opcode,
            craftingInProgress=_ordinaryCraftingState?.Pending is not null,combat=_pendingOrdinaryCombat?.Opcode,
            activeSkill=_pendingActiveSkill?.Opcode,combatSkill=_pendingCombatSkill?.Opcode,story=_pendingStarterStory?.Opcode,quest=_pendingQuest283?.Opcode};
        _quest283FlowForQa=entry=>{if(flow.Count<512)flow.Add(entry);File.WriteAllText(Path.Combine(output,"quest-rpc-flow.json"),JsonSerializer.Serialize(flow,new JsonSerializerOptions{WriteIndented=true}));};
        _quest283LiveFailure=e=>Report(false,e.GetType().Name+":"+e.Message);
        int quest283SourceSignals=0;
        _ui.Quest283Requested+=menu=>{
            // Production routing subscribed first. A successful route may have
            // closed the old menu before this diagnostic listener runs.
            quest283SourceSignals++;
            observations.Add(new{kind="source283_requested_after_route",referenceMatches=ReferenceEquals(menu,_starterStoryReply?.Menu),sameToken=menu.Session==_starterStoryReply?.Menu?.Session,
                view=_starterStoryView,menuRevision=menu.Revision,currentMenuRevision=_starterStoryReply?.Menu?.Revision,questRevision=_quest283State?.PlayerRevision,
                canSend=CanSendQuest283(),foreignBusy=Quest283ForeignBusy,pendingStory=_pendingStarterStory?.Opcode,pendingQuest=_pendingQuest283?.Opcode});Report(false,"running");
        };
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);GD.Print("PASS QUEST283_LIVE "+label);}
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        async Task Frames(int n=3){for(int i=0;i<n;i++)await Frame();}
        async Task Until(Func<bool> predicate,string name,double seconds=90)
        {stage=name;ulong until=Time.GetTicksMsec()+(ulong)(seconds*1000);while(!predicate()){if(Time.GetTicksMsec()>=until)throw new TimeoutException(name+";notice="+_ui.AdventureNotice+";quest="+_quest283State?.Code+";travel="+_travelState?.Phase);await Frame();}}
        IEnumerable<Node> Nodes(Node n){if(n.IsQueuedForDeletion())yield break;yield return n;foreach(var child in n.GetChildren())foreach(var found in Nodes(child))yield return found;}
        Button? Button(string name)=>Nodes(_ui).OfType<Button>().FirstOrDefault(b=>b.Name==name&&b.IsVisibleInTree());
        async Task Click(string name)
        {
            // Capture awaits rendered frames; the first fixed04 real run proved
            // a background RPC can become busy after Idle but before this click.
            // Wait for actual eligibility immediately before the source pointer
            // edges. No gameplay field is set and no refused/sent RPC is retried.
            if(name=="Quest283Open")
            {
                string lastBlockers="";
                await Until(()=>{
                    if(CanSendQuest283())return true;
                    var blockers=Pending283Blockers();string key=JsonSerializer.Serialize(blockers);
                    if(key!=lastBlockers&&observations.Count<256)
                    {lastBlockers=key;observations.Add(new{kind="waiting_visible283_click_owner",tick=Time.GetTicksMsec(),foreignBusy=Quest283ForeignBusy,blockers});Report(false,"running");}
                    return false;
                },"visible283_click_owner_ready",5);
            }
            var button=Button(name)??throw new InvalidOperationException("missing_visible_source_control_"+name);Check(!button.Disabled,"enabled_"+name);
            int sourceSignalsBefore=quest283SourceSignals,pressedSignals=0,pointerPresses=0,pointerReleases=0;
            int sendsBefore=flow.Count(e=>e.Kind=="sent");ulong selectedButtonId=button.GetInstanceId();
            if(name=="Quest283Open")
            {
                var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                var displayed=(StarterStoryMenu?)_ui.GetType().GetField("_starterMenu",flags)!.GetValue(_ui);
                observations.Add(new{kind="before_visible283_click",buttonId=button.GetInstanceId(),queued=button.IsQueuedForDeletion(),
                    shownMatchesCurrent=ReferenceEquals(displayed,_starterStoryReply?.Menu),sameToken=displayed?.Session==_starterStoryReply?.Menu?.Session,
                    displayedRevision=displayed?.Revision,currentMenuRevision=_starterStoryReply?.Menu?.Revision,questRevision=_quest283State?.PlayerRevision,
                    displayedNotExpired=displayed?.ExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),storyView=_starterStoryView,
                    dialogueEpoch=(long)_ui.GetType().GetField("_starterDialogueEpoch",flags)!.GetValue(_ui)!,
                    uiBusy=(bool)_ui.GetType().GetField("_starterBusy",flags)!.GetValue(_ui)!,canSend=CanSendQuest283(),foreignBusy=Quest283ForeignBusy,
                    pendingTravel=_pendingTravel?.Opcode,pendingTraining=_pendingStarterTraining?.Opcode,pendingHunting=_pendingNoviceHunting?.Opcode,
                    pendingGrowth=_pendingOrdinaryGrowth?.Opcode,pendingCrafting=_pendingOrdinaryCrafting?.Opcode,pendingStorage=_pendingOrdinaryStorage?.Opcode,
                    craftingInProgress=_ordinaryCraftingState?.Pending is not null,pendingCombat=_pendingOrdinaryCombat?.Opcode,
                    pendingActiveSkill=_pendingActiveSkill?.Opcode,pendingCombatSkill=_pendingCombatSkill?.Opcode,
                    pendingStory=_pendingStarterStory?.Opcode,pendingQuest=_pendingQuest283?.Opcode});Report(false,"running");
                button.Pressed+=()=>{pressedSignals++;observations.Add(new{kind="retained283_button_pressed",tick=Time.GetTicksMsec()});Report(false,"running");};
                button.GuiInput+=input=>{
                    if(input is not InputEventMouseButton mouse||mouse.ButtonIndex!=MouseButton.Left)return;
                    if(mouse.Pressed)pointerPresses++;else pointerReleases++;
                    observations.Add(new{kind="retained283_pointer_input",pressed=mouse.Pressed,tick=Time.GetTicksMsec(),
                        canSend=CanSendQuest283(),foreignBusy=Quest283ForeignBusy,blockers=Pending283Blockers()});Report(false,"running");
                };
            }
            Vector2 point=button.GetGlobalTransformWithCanvas()*(button.Size/2);Check(GetViewport().GetVisibleRect().HasPoint(point),"in_viewport_"+name);
            GetViewport().GuiReleaseFocus();GetViewport().PushInput(new InputEventMouseMotion{Position=point,GlobalPosition=point},true);
            if(name=="Quest283Open")
            {
                var hover=GetViewport().GuiGetHoveredControl();observations.Add(new{kind="retained283_hover",pointX=point.X,pointY=point.Y,
                    buttonWidth=button.Size.X,buttonHeight=button.Size.Y,hoverName=hover?.Name.ToString(),hoverIsButton=ReferenceEquals(hover,button)});Report(false,"running");
            }
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);
            // Deliver both physical pointer edges while the observed eligibility
            // still holds. Godot dispatches the real retained Button callback;
            // the test never invokes Quest283Requested or a gameplay sender.
            if(name!="Quest283Open")await Frame();
            GetViewport().PushInput(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
            if(name=="Quest283Open")
            {
                var visible=Button(name);var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                var displayed=(StarterStoryMenu?)_ui.GetType().GetField("_starterMenu",flags)!.GetValue(_ui);
                observations.Add(new{kind="after_visible283_click",selectedButtonId,visibleButtonId=visible?.GetInstanceId(),
                    sameVisibleButton=ReferenceEquals(visible,button),pressedSignals,pointerPresses,pointerReleases,
                    sourceSignals=quest283SourceSignals-sourceSignalsBefore,questRpcsSent=flow.Count(e=>e.Kind=="sent")-sendsBefore,
                    shownMatchesCurrent=ReferenceEquals(displayed,_starterStoryReply?.Menu),sameToken=displayed?.Session==_starterStoryReply?.Menu?.Session,
                    displayedRevision=displayed?.Revision,currentMenuRevision=_starterStoryReply?.Menu?.Revision,questRevision=_quest283State?.PlayerRevision,
                    dialogueEpoch=(long)_ui.GetType().GetField("_starterDialogueEpoch",flags)!.GetValue(_ui)!,storyView=_starterStoryView,questView=_quest283View,
                    uiBusy=(bool)_ui.GetType().GetField("_starterBusy",flags)!.GetValue(_ui)!,canSend=CanSendQuest283(),foreignBusy=Quest283ForeignBusy,
                    pendingStory=_pendingStarterStory?.Opcode,pendingQuest=_pendingQuest283?.Opcode});Report(false,"running");
            }
        }
        async Task Capture(string name)
        {
            if(DisplayServer.GetName()=="headless")return;
            await Frames();await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var pixels=GetViewport().GetTexture().GetImage();var colors=new HashSet<uint>();
            for(int y=0;y<pixels.GetHeight();y+=8)for(int x=0;x<pixels.GetWidth();x+=8)colors.Add(pixels.GetPixel(x,y).ToRgba32());
            Check(colors.Count>64,"rendered_pixels_"+name);Check(pixels.SavePng(Path.Combine(output,name+".png"))==Error.Ok,"capture_"+name);
            captures.Add(new{name,pixelSha256=Convert.ToHexString(SHA256.HashData(pixels.GetData())).ToLowerInvariant(),colors=colors.Count});
        }
        int Count(ushort op){using var trace=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"trace.json")));return trace.RootElement.GetProperty("counts").TryGetProperty(op.ToString(),out var value)?value.GetInt32():0;}
        int Outgoing(ushort op){using var trace=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"trace.json")));return trace.RootElement.GetProperty("outgoing").TryGetProperty(op.ToString(),out var value)?value.GetInt32():0;}
        async Task Idle(string label)
        {await Until(()=>AdventureGameplayReady&&_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch)&&_adventureMovement is{Saved:true,Moving:false}&&_pendingAdventureMovement is null&&!Quest283ForeignBusy&&_pendingQuest283 is null&&_pendingStarterStory is null,label);}
        async Task Login()
        {
            Authenticate(user,password,false);await Until(()=>_authenticated&&_ui.Page=="characters","normal_login");
            Send(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
            await Until(()=>_inAdventure&&AdventureGameplayReady&&_travelState is{Phase:"ready"}&&_adventureWorld is not null&&_quest283State is{Saved:true}&&(_adventureMovement?.GsMap!=100||_ordinaryCombatState is not null),"real_selected_native_ready",150);
            await Idle("login_idle");Check(_selected==character&&_adventure.Player?.NativePresentation==true,"authenticated_native_character");
        }
        async Task GoNpc(string key)
        {
            CloseStarterStory();CloseFactionTravel();await Idle("before_walk_"+key);ApproachStarterNpc(key);
            await Until(()=>_adventureMovement is{Saved:true,Moving:false}&&_adventureWorld!.Npcs.Any(n=>n.Key==key&&n.CanContact)&&
                (key==Quest283Contract.XuanCi?_quest283PresentedMenu?.NpcKey==key:FactionTravelAssets.IsTravelNpc(key)?_travelState?.Menu?.NpcKey==key:_starterStoryReply?.Menu?.NpcKey==key),"actual_navigation_and_menu_"+key,150);
            Check(_adventure.ReadyFor(_adventureMovement!,_authenticationGeneration,_travelState!.MapEpoch),"native_ready_at_"+key);
        }
        async Task OldTask(int task,bool finish)
        {
            var before=_starterStoryReply!.State!.Revision;await Click("StarterTask_"+task);
            bool Done()=>_pendingStarterStory is null&&_starterStoryReply?.State is{} state&&state.Revision>before&&state.Tasks.Any(t=>t.TaskId==task&&(finish?t.Completed:t.Accepted));
            ulong until=Time.GetTicksMsec()+10000;
            while(!Done())
            {
                if(Time.GetTicksMsec()>=until)throw new TimeoutException("actual_old_task_"+task);
                if(_pendingStarterStory is null&&Button("StarterDialogueContinue") is{Disabled:false})await Click("StarterDialogueContinue");else await Frame();
            }
            Check(true,"actual_"+(finish?"finish":"accept")+task);
        }
        async Task OriginalViews(string name)
        {
            CloseStarterStory();await Idle(name+"_views_idle");OpenStarterInventory();
            await Until(()=>_starterStoryView=="inventory"&&_pendingStarterStory is null&&_starterStoryReply?.State?.Task3359==21&&_starterStoryReply.InventoryContext is not null,name+"_real_raw21_inventory");
            var story=_starterStoryReply!.State!;
            Check(story.Tasks.Count==20&&story.JournalRewards!.Receipts.Count==17&&story.Quest283 is not null&&Quest283StoryRules.Matches(story.Quest283,_quest283State!),name+"_20_tasks_17_receipts_independent283_bridge");
            await Capture(name+"-bag");CloseStarterStory();OpenTaskJournal();
            await Until(()=>_starterStoryView=="journal"&&_pendingStarterStory is null&&_ui.TaskJournalRowCount==21,name+"_real_original_journal21");
            await Capture(name+"-journal");CloseStarterStory();
            await Idle(name+"_283_detail_idle");OpenQuest283Journal();
            await Until(()=>_quest283View=="journal"&&_pendingQuest283 is null&&_ui.TaskJournalSelection==283&&_ui.TaskJournalRowCount==1,name+"_283_selected_detail");
            await Capture(name+"-quest283-selected");CloseStarterStory();
        }
        async Task TotalStateDeadline()
        {
            CloseStarterStory();await Idle("deadline_idle");int opens=Count(Quest283Op.Open);
            File.WriteAllText(Path.Combine(output,"arm-quest-state"),"total-state");OpenQuest283Npc(Quest283Contract.Yesou);
            await Until(()=>File.Exists(Path.Combine(output,"paused-total-state")),"actual_state_reply_held",5);
            Check(_pendingQuest283?.Opcode==Quest283Op.StateRequest,"deadline_real_state_pending");string id=_pendingQuest283!.Request.RequestId;
            SetProcess(false);
            try
            {
                File.WriteAllText(Path.Combine(output,"release-total-state"),"release unchanged producer bytes");
                Packet? actual=null;ulong until=Time.GetTicksMsec()+4000;
                while(actual is null)
                {
                    while(_connection.Incoming.TryDequeue(out var packet))
                    {if(packet.Opcode==Quest283Op.Reply&&packet.Json<Quest283Reply>().RequestId==id)actual=packet;else Handle(packet);}
                    if(Time.GetTicksMsec()>=until)throw new TimeoutException("actual_state_reply_receive");if(actual is null)await Frame();
                }
                Check(Quest283Envelope.TryReply(actual,out var reply)&&reply.Accepted&&reply.State is{Enabled:true,Saved:true},"deadline_reply_is_real_valid_host_state");
                // Only the test's local UI lifetime is controlled; no actor, save,
                // movement or received business field is fabricated or edited.
                _quest283IntentDeadline=Time.GetTicksMsec();Handle(actual);
                Check(_pendingQuest283 is null&&_quest283PresentedMenu is null&&_quest283View=="","real_state_at_total_deadline_retires_before_open_dispatch");
            }
            finally{SetProcess(true);}
            await Frames(5);Check(Count(Quest283Op.Open)==opens,"expired_real_state_emits_zero_open_requests");
        }
        async Task Accept283()
        {
            await GoNpc("yesou");await TotalStateDeadline();await GoNpc("yesou");
            await Idle("yesou_before_283_click");await Until(()=>Button("Quest283Open") is{Disabled:false},"source_yesou283_option",15);await Capture("01-yesou-quest283-option");await Click("Quest283Open");
            await Until(()=>_quest283PresentedMenu is{NpcKey:"yesou"}&&_pendingQuest283 is null,"real283_accept_menu",10);
            Check(_quest283State!.Task.AcceptDialogue.Count==3,"source_three_accept_pages");int writes=Count(Quest283Op.Commit);
            await Click("StarterTask_283");for(int page=0;page<3;page++)
            {
                Check(_ui.StarterStoryDialoguePage==page,"source_page_"+page);
                if(ownerLoss&&page==2)File.WriteAllText(Path.Combine(output,"arm-postpublication-expiry"),"expire only after canonical real commit");
                await Click("StarterDialogueContinue");
            }
            if(ownerLoss)
            {
                await Until(()=>!_authenticated&&_selected==0&&!_inAdventure,"real_postpublication_owner_loss_normal_login",10);
                var sent=flow.Single(e=>e.Opcode==Quest283Op.Commit&&e.Kind=="sent");
                Check(flow.Any(e=>e.Kind=="connection_not_selected"&&e.RequestId==sent.RequestId&&e.OperationId==sent.OperationId&&e.Saved==true)&&
                    !flow.Any(e=>e.Opcode==Quest283Op.Commit&&e.Kind=="ui_success")&&_pendingQuest283 is null,"real_savedtrue_actorfree_owner_loss_clears_selection_without_success");
                Check(File.Exists(Path.Combine(output,"postpublication-expiry-proof.json")),"real_canonical_publication_precedes_ticket_expiry");
                await Capture("owner-loss-normal-login");int beforeLoginWrites=Count(Quest283Op.Commit);await Login();
                Check(_quest283State is{Phase:"accepted",Saved:true}&&_quest283State.AcceptanceOperationId==sent.OperationId&&
                    Count(Quest283Op.Commit)==beforeLoginWrites&&beforeLoginWrites==writes+1,"normal_cold_login_observes_same_committed_operation_without_resubmission");
                await OriginalViews("owner-loss-cold");return;
            }
            await Until(()=>_quest283State is{Phase:"accepted",Saved:true}&&_pendingQuest283 is null,"real283_accepted",15);
            await Until(()=>_cachedBusinessState!.Revision==_quest283State!.ActorRevision&&_adventureWorld!.Self.Revision==_quest283State.PlayerRevision,"accept_authority_refresh");
            Check(Count(Quest283Op.Commit)==writes+1&&_quest283State!.AcceptanceOperationId.Length==32,"one_actual_accept_operation");
            string operationId=_quest283State!.AcceptanceOperationId;
            Check(flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==operationId&&e.Kind=="received")==1&&
                flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==operationId&&e.Kind=="consumed")==1&&
                flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==operationId&&e.Kind=="ui_success")==1&&
                !flow.Any(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==operationId&&e.Kind=="expired")&&_ui.AdventureNotice.Contains("前往少林玄慈"),
                "accept_matching2452_reply_consumed_once_with_success_notice_no_timeout");
            await OriginalViews("02-accepted");
        }
        async Task Learn(int skill)
        {
            await GoNpc("martial-teacher");await Click(skill==35?"OrdinaryCombatLessonOpen":"OrdinaryCombatLessonOpen36");
            await Until(()=>_ordinaryCombatState is{CanLearn:true,Saved:true}&&_pendingOrdinaryCombat is null,"lesson_ready_"+skill);
            int readsBefore=Count(Quest283Op.StateRequest),changesBefore=Outgoing(Quest283Op.Changed);
            observations.Add(new{stage="before-learn",skill,questRevision=_quest283State!.PlayerRevision,movementRevision=_adventureMovement!.PositionRevision,actorRevision=_cachedBusinessState!.Revision,readsBefore,changesBefore});
            await Click(skill==35?"OrdinaryCombatLearn":"OrdinaryCombatLearn36");
            await Until(()=>_ordinaryCombatState!.Learned.Any(s=>s.Id==skill)&&_pendingOrdinaryCombat is null,"real_learned_"+skill);
            Check(true,"actual_owned_learned_"+skill);
            await Until(()=>_quest283State!.PlayerRevision==_ordinaryCombatState!.PlayerRevision,"learning2454_refresh_"+skill,15);
            Check(Count(Quest283Op.StateRequest)==readsBefore&&Outgoing(Quest283Op.Changed)>changesBefore,"actual2454_refresh_without2450_workaround_"+skill);
            observations.Add(new{stage="after-learn",skill,questRevision=_quest283State.PlayerRevision,movementRevision=_adventureMovement!.PositionRevision,actorRevision=_cachedBusinessState!.Revision,ordinaryRevision=_ordinaryCombatState!.PlayerRevision});
            Check(_quest283State!.Phase=="accepted", "learning_keeps283_receipt_"+skill);await OriginalViews("learn"+skill);
        }
        async Task Travel(bool depart)
        {
            await GoNpc(depart?FactionTravelContract.Guide:FactionTravelContract.JingYuan);var connection=_connection;string session=_adventureMovement!.Session;
            await Capture(depart?"03-real-guide":"07-real-return");await Click("FactionTravelCommit");
            await Until(()=>AdventureGameplayReady&&_travelState is{Phase:"ready"}&&_travelState.GsMap==(depart?204:100)&&_travelIntent is null&&_quest283State is{Saved:true},depart?"real_shaolin_ready":"real_return_ready",150);
            Check(!ReferenceEquals(connection,_connection)&&_adventureMovement!.Session!=session,"fresh_transport_after_"+(depart?"departure":"return"));await Idle("travel_idle");
        }
        Check(DisplayServer.GetName()!="headless","actual_rendered_cloud_display");await Login();
        if(resumeObserve)
        {
            Check(_quest283State is{Saved:true,Phase:"completed",Sect:1,GsMap:100}&&Count(Quest283Op.Commit)==0,
                "separate_process_cold_return_observation_no_mutation");
            await OriginalViews("cold-return");Report(true);GD.Print("QUEST283_SEGMENT_PASS mode="+mode+" continuousRoundTrip=false");return;
        }
        if(resumeReturn)
        {
            Check(_quest283State is{Saved:true,Phase:"completed",Sect:1,GsMap:204}&&_travelState!.Away&&Count(Quest283Op.Commit)==0,
                "separate_process_cold_completed_shaolin_checkpoint");
            string priorCompletion=_quest283State!.CompletionOperationId,priorReceipt=_quest283State.CompletionReceiptSha256;
            long priorExperience=_quest283State.Experience;
            await Travel(false);
            Check(_quest283State!.CompletionOperationId==priorCompletion&&_quest283State.CompletionReceiptSha256==priorReceipt&&
                _quest283State.Experience==priorExperience&&Count(Quest283Op.Commit)==0,"segment_return_no_repeat_quest_reward_or_operation");
            await OriginalViews("segment-return");Report(true);GD.Print("QUEST283_SEGMENT_PASS mode="+mode+" continuousRoundTrip=false");return;
        }
        if(resumeFinish)
        {
            Check(_quest283State is{Saved:true,Phase:"accepted",Sect:0,GsMap:204}&&_travelState!.Away&&
                Count(Quest283Op.Commit)==0,
                "separate_process_cold_real_accepted_shaolin_checkpoint");
            OpenQuest283Journal();await Until(()=>_quest283View=="journal"&&_pendingQuest283 is null&&_ui.TaskJournalSelection==283,"segment_shaolin_selected283");
            await Capture("segment-shaolin-accepted-selected283");CloseStarterStory();
        }
        else if(early)
        {
            await GoNpc("baixiaosheng");Check(_starterStoryReply!.State!.Task3359==18,"exact_earned280_checkpoint_no281_or282");
            Check(_ordinaryCombatState!.Learned.Select(s=>s.Id).Order().SequenceEqual(new[]{35,36}),"genuine_prior35_and36");
            await OldTask(281,false);await GoNpc("yesou");await OldTask(281,true);await GoNpc("yesou");await OldTask(282,false);
            CloseStarterStory();await Idle("craft_idle");OpenOrdinarySkills();await Until(()=>_ui.OrdinarySkillsOpen,"source_f5_open");
            await Click("OrdinaryCombatLifeTab");await Until(()=>_ui.OrdinaryCraftingOpen&&CraftingFresh&&_ordinaryCraftingState is{CanStart:true,Pending:null}&&_pendingOrdinaryCrafting is null,"real_recipe_ready");
            await Click("OrdinaryCraftingStart");await Until(()=>_ordinaryCraftingState?.Pending is not null,"real_recipe_started");
            await Until(()=>_ordinaryCraftingState is{Pending:null,LastReceipt.Status:"completed"}&&_pendingOrdinaryCrafting is null,"real_recipe_scheduler_finished");
            long loaf=_ordinaryCraftingState!.LastReceipt!.ItemInstanceId;Check(loaf>0,"real_recipe_item_identity");await Capture("00-actual282-craft");
            _ui.CloseModal();await GoNpc("yesou");Check(_starterStoryReply!.State!.Items.Any(i=>i.InstanceId==loaf),"282_owns_actual_crafted_loaf");
            await OldTask(282,true);Check(_starterStoryReply!.State!.Task3359==20&&_starterStoryReply.State.Items.All(i=>i.InstanceId!=loaf),"282_consumes_real_loaf_once");
            await Capture("00-actual282-finished");
        }
        else Check(_quest283State!.Phase=="unaccepted"&&!_ordinaryCombatState!.Learned.Any(),"genuine_earned282_no_skill_checkpoint");
        if(!resumeFinish)
        {
            await Accept283();if(ownerLoss){Report(true);GD.Print("QUEST283_OWNER_LOSS_LIVE_PASS checks="+checks.Count+" syntheticReplies=false");return;}
            if(!early){await Learn(35);await Learn(36);}
            Check(_ordinaryCombatState!.Learned.Select(s=>s.Id).Order().SequenceEqual(new[]{35,36}),"both_source_skills_before_travel");
            await Travel(true);
        }
        string acceptId=_quest283State!.AcceptanceOperationId;
        Check(_cachedBusinessState!.FightState==1&&_travelState!.Away,"actual_away_fight1_legal_domain");
        await GoNpc("xuan-ci");Check(_quest283State!.Task.FinishDialogue.Count==0,"empty_original_finish_dialogue");
        await Capture("04-real-xuanci-menu");long before=_quest283State.Experience;int commits=Count(Quest283Op.Commit);await Click("StarterTask_283");
        await Until(()=>_quest283State is{Phase:"completed",Saved:true,Sect:1}&&_pendingQuest283 is null,"actual_xuanci_completed",15);
        await Until(()=>_adventureWorld!.Self.Revision==_quest283State!.PlayerRevision&&_cachedBusinessState!.Revision==_quest283State.ActorRevision,"finish_authority_refresh");
        string completion=_quest283State!.CompletionOperationId,receipt=_quest283State.CompletionReceiptSha256;long after=_quest283State.Experience;
        Check(Count(Quest283Op.Commit)==commits+1&&_quest283State.AcceptanceOperationId==acceptId&&completion!=acceptId,"one_actual_finish_preserves_acceptance");
        Check(flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==completion&&e.Kind=="received")==1&&
            flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==completion&&e.Kind=="consumed")==1&&
            flow.Count(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==completion&&e.Kind=="ui_success")==1&&
            !flow.Any(e=>e.Opcode==Quest283Op.Commit&&e.OperationId==completion&&e.Kind=="expired")&&_ui.AdventureNotice.Contains("已加入少林"),
            "finish_matching2452_reply_consumed_once_with_success_notice_no_timeout");
        Check(_quest283State.CompletionExperience==500&&after==before+500&&_adventureWorld!.Self.Experience==after,"exact_saved500_and_authoritative_refresh");
        OpenQuest283Journal();await Until(()=>_quest283View=="journal"&&_pendingQuest283 is null,"shaolin_real_journal");await Capture("05-completed-quest283");CloseStarterStory();
        if(resumeFinish)
        {
            Report(true);GD.Print("QUEST283_SEGMENT_PASS mode="+mode+" actualFinishAck=true continuousRoundTrip=false");return;
        }
        await Travel(false);Check(_quest283State!.CompletionOperationId==completion&&_quest283State.CompletionReceiptSha256==receipt&&_quest283State.Experience==after,"return_preserves_completion_no_repeat_reward");
        await OriginalViews("08-returned");int finalCommits=Count(Quest283Op.Commit);
        RetireConnection();_ui.ShowBusinessLogin("隔离测试正常冷登录核对");await Login();
        Check(_quest283State!.Phase=="completed"&&_quest283State.CompletionOperationId==completion&&_quest283State.CompletionReceiptSha256==receipt&&_quest283State.Experience==after&&Count(Quest283Op.Commit)==finalCommits,"cold_observation_never_resubmits_operation");
        await OriginalViews("09-cold");Report(true);GD.Print("QUEST283_LIVE_PASS checks="+checks.Count+" mode="+mode+" registeredHost=true syntheticReplies=false");
    }
}
