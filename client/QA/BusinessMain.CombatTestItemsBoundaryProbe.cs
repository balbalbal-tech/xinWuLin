using Godot;
using Jianxia2.Client.QA;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Client.Business;

// Synthetic owner, inventory locations and terminal replies; real Shared shape
// decoder, original Godot controls, controller and GameConnection outbound TCP.
// Never call this an authenticated Host or server item-policy acceptance test.
public partial class BusinessMain
{
    private const string C2CatalogSha="206486df4b0c80d19e5304e88b106dfe1c23fb1684fed915233e90f5c38a7649";
    private readonly List<string> _c2Cases=[];
    private readonly List<object> _c2Operations=[];
    private readonly HashSet<string> _c2Nonces=[];
    private readonly List<string> _c2Captures=[];
    private readonly List<object> _c2WireFrames=[];
    private readonly List<object> _c2CleanupEvidence=[];
    private string _c2Output="";
    private bool _c2TransportRetired,_c2CleanupComplete;
    private CombatTestItemSnapshot[] _c2Definitions=[];
    private int _c2OutboundCommands;
    private bool _c2OriginalControlsObserved,_c2OriginalModelsReady;

    private void C2Check(bool value,string label)=>ProbeCheck(value,"C2_"+label);
    private void C2Done(int id)=>_c2Cases.Add("case_"+id.ToString("00"));
    private static void C2Emit(IEnumerable<Button> buttons)
    {
        // Retain and emit before the next frame frees queued controls. Calling a
        // freed Godot wrapper would test ObjectDisposedException, not fencing.
        foreach(var button in buttons)
        {
            if(!GodotObject.IsInstanceValid(button))throw new InvalidOperationException("c2_retained_control_freed_before_signal");
            button.EmitSignal(Button.SignalName.Pressed);
        }
    }
    private CombatTestItemSnapshot C2Weapon(int type,long id,int cell)=>_c2Definitions.Single(i=>i.Genre==0&&i.WeaponType==type) with{InstanceId=id,BagCell=cell};
    private CombatTestItemSnapshot C2Potion(int particular,long id,int cell,int quantity=1)=>_c2Definitions.Single(i=>i.Genre==1&&i.Particular==particular) with{InstanceId=id,BagCell=cell,Quantity=quantity};
    private static CombatTestItemSnapshot C2Worn(CombatTestItemSnapshot item)=>item with{BagCell=-1,EquipmentSlot=item.AllowedEquipmentSlot,CanEquip=false,CanUnequip=true};
    private static CombatTestState C2Inventory(CombatTestState state,params CombatTestItemSnapshot[] items)=>state with
    {
        Items=items,InventoryFreeCells=64-items.Count(i=>i.BagCell>=0),InventoryWeight=items.Sum(i=>(long)i.Weight*i.Quantity),
        InventoryMaximumWeight=100000,ItemCatalogSha256=C2CatalogSha,EquippedWeaponType=items.SingleOrDefault(i=>i.EquipmentSlot==2)?.WeaponType??-1
    };
    private static CombatTestState C2Advance(CombatTestState state)=>state with{ActorRevision=state.ActorRevision+1,PlayerRevision=state.PlayerRevision+1,Revision=state.Revision+1};
    private void C2LoadCatalog()
    {
        string path=OS.GetEnvironment("COMBAT_TEST_ITEMS_CATALOG");
        if(string.IsNullOrWhiteSpace(path))throw new InvalidOperationException("COMBAT_TEST_ITEMS_CATALOG_required");
        byte[] bytes=File.ReadAllBytes(path);
        C2Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==C2CatalogSha,"real_pinned_catalog_bytes");
        using var doc=JsonDocument.Parse(bytes);
        _c2Definitions=doc.RootElement.GetProperty("items").EnumerateArray().Select((d,index)=>
        {
            int N(string key)=>d.GetProperty(key).GetInt32();
            int Optional(string key)=>d.TryGetProperty(key,out var value)?value.GetInt32():0;
            bool weapon=N("genre")==0&&N("detail") is >=0 and <=14;
            return new CombatTestItemSnapshot{InstanceId=index+1,Generation=1,Genre=N("genre"),Detail=N("detail"),Particular=N("particular"),
                Name=d.GetProperty("name").GetString()!,Weight=N("weight"),RequiredLevel=N("requiredLevel"),MaximumStack=N("maxStack"),
                Quantity=1,BagCell=0,AllowedEquipmentSlot=N("equipmentSlot"),WeaponType=weapon?N("detail"):-1,
                HpRestorePercent=Optional("hpPercent"),ManaRestorePercent=Optional("manaPercent"),SourceCatalogSha256=d.GetProperty("sourceSha256").GetString()!,
                CanEquip=N("genre")==0,CanUse=N("genre")==1};
        }).ToArray();
        C2Check(_c2Definitions.Count(i=>i.Genre==0&&i.WeaponType>=0)==15&&_c2Definitions.Count(i=>i.Genre==0&&i.WeaponType<0)==4&&_c2Definitions.Count(i=>i.Genre==1)==3,"catalog_15_weapons_four_armor_three_potions");
    }
    private CombatTestState C2Seed(params CombatTestItemSnapshot[] items)
    {
        C2Check(_pendingCombatTest is null,"scenario_starts_without_pending_command");
        RetireCombatTest();_pending.Clear();ProbeOwner();
        _travelState=_travelState! with{MapEpoch="initial"};
        var state=C2Inventory(ProbeState() with{Level=60,Hp=2900,MaxHp=3000,Mana=60,MaxMana=70,Stamina=100,MaxStamina=100},items);
        _combatTestState=state;_combatTestStateMapEpoch="initial";_combatTestStateViewEpoch=_adventure.LoadEpoch;
        _combatTestNextRead=Time.GetTicksMsec()+60000;_travelGameplayStarted=true;
        _ui.ShowAdventureWorld(_cachedBusinessState!);
        ObserveCombatTestAdditionalState(state,true,false);
        C2Check(CombatTestEnvelope.Valid(state)&&CombatTestItemGate.ValidInventory(state)&&FactionTravelEnvelope.StateValid(_travelState!),"scenario_passes_real_decoders");
        C2Check(CombatTestSnapshotCurrent(out _)&&AdventureGameplayReady,"synthetic_disabled_travel_owner_current");
        return state;
    }
    private void C2Open()
    {
        OpenStarterInventory();
        C2Check(_ui.CombatTestItemsOpen&&_ui.C2BoundaryPanel?.SourcePath=="Assets/Resources/RoleBagForm.prefab","original_inventory_route_and_prefab");
        _c2OriginalControlsObserved=true;
    }
    private Button[] C2Select(long id,bool equipped=false)
    {
        var rows=_ui.C2BoundaryItemButtons(id,equipped);C2Check(rows.Length>0,"source_item_row_"+id);
        rows[0].EmitSignal(Button.SignalName.Pressed);
        C2Check(_ui.C2BoundaryTip?.SourcePath=="Assets/Resources/ItemTips.prefab","original_item_tip");
        var actions=_ui.C2BoundaryActions();C2Check(actions.Length>0,"source_action_aliases_present");return actions;
    }
    private async Task<CombatTestActionRequest> C2ReadCommand(string action,long id,int generation,int slot)
    {
        var packet=await C2ReadPacket("item_command_"+action);var q=packet.Json<CombatTestActionRequest>();
        C2Check(packet.Opcode==CombatTestOp.Command&&q.Action==action&&q.ItemInstanceId==id&&q.ItemGeneration==generation&&q.EquipmentSlot==slot,"exact_item_command_"+action);
        C2Check(q.OperationId.Length==32&&q.RequestId.Length==32&&q.Generation==_combatTestState!.Generation&&q.ExpectedActorRevision==_combatTestState.ActorRevision&&
            q.ExpectedPlayerRevision==_combatTestState.PlayerRevision&&q.ExpectedTestRevision==_combatTestState.Revision,"command_single_nonce_current_cas");
        C2Check(_c2Nonces.Add(q.OperationId),"new_explicit_selection_has_distinct_operation_nonce");
        _c2OutboundCommands++;_c2Operations.Add(new{q.Action,q.ItemInstanceId,q.ItemGeneration,q.EquipmentSlot,q.RequestId,q.OperationId,q.ExpectedActorRevision,q.ExpectedPlayerRevision,q.ExpectedTestRevision});
        await ProbeFrames(2);C2Check(_combatProbePeer!.Available==0,"aliases_have_no_second_outbound_packet");return q;
    }
    private async Task C2NoPacket(string label)
    {await ProbeFrames(2);C2Check(_combatProbePeer!.Available==0,label);}
    private async Task<Packet> C2ReadPacket(string phase)
    {
        var packet=await ProbeRead();byte[] frame=FrameCodec.Encode(packet.Opcode,packet.Payload);
        _c2WireFrames.Add(new{index=_c2WireFrames.Count,phase,opcode=packet.Opcode,payloadBytes=packet.Payload.Length,
            frameSha256=Convert.ToHexString(SHA256.HashData(frame)).ToLowerInvariant(),frameBase64=Convert.ToBase64String(frame),
            payloadUtf8=Encoding.UTF8.GetString(packet.Payload)});
        if(_c2Output.Length>0)File.WriteAllText(Path.Combine(_c2Output,"outbound-frames.json"),JsonSerializer.Serialize(_c2WireFrames,new JsonSerializerOptions{WriteIndented=true}));
        return packet;
    }
    private async Task C2ObserveResumeReadsWithoutMutation(CombatTestActionRequest retired)
    {
        // A real base._Process also performs its ordinary initial Quest283 read.
        // Socket non-emptiness is not proof of retry. Decode and persist every
        // complete frame before evaluating a strict read-only allowlist. The
        // 500ms observation includes at most32 reads, each bounded by ProbeRead's
        // 4s timeout; it is not a hard500ms total execution deadline.
        var packets=new List<Packet>();ulong begin=Time.GetTicksMsec();
        do
        {
            while(_combatProbePeer!.Available>0)
            {
                if(packets.Count>=32)throw new InvalidOperationException("c2_resume_frame_budget_exceeded");
                packets.Add(await C2ReadPacket("after_unknown_timeout_new_synthetic_session"));
            }
            await ProbeFrames(1);
        }while(Time.GetTicksMsec()-begin<500);
        while(_combatProbePeer!.Available>0)
        {
            if(packets.Count>=32)throw new InvalidOperationException("c2_resume_frame_budget_exceeded");
            packets.Add(await C2ReadPacket("after_unknown_timeout_tail"));
        }
        C2Check(packets.All(p=>p.Opcode!=CombatTestOp.Command),"timeout_has_no_automatic_same_or_new_nonce_mutation");
        C2Check(packets.Count==1&&packets[0].Opcode==Quest283Op.StateRequest,"actual_resume_outbound_is_one_quest283_read_2450");
        var query=packets[0].Json<Quest283StateRequest>();
        using var json=JsonDocument.Parse(packets[0].Payload);
        C2Check(json.RootElement.EnumerateObject().Select(p=>p.Name).Order().SequenceEqual(new[]{"requestId","version"})&&
            query.Version==1&&query.RequestId.Length==32&&query.RequestId!=retired.RequestId&&
            _pendingQuest283 is{Opcode:Quest283Op.StateRequest} quest&&quest.Request.RequestId==query.RequestId&&
            _pending.TryGetValue(query.RequestId,out var owner)&&owner.Opcode==Quest283Op.StateRequest&&
            owner.Connection==_connectionGeneration&&owner.Authentication==_authenticationGeneration&&owner.Character==_selected,
            "decoded_read_has_exact_shape_and_current_nonmutation_owner");
        C2Check(_pendingCombatTest is null&&!CombatTestMutationPending,"read_does_not_recreate_retired_item_nonce_owner");
    }
    private void C2Reply(CombatTestActionRequest q,CombatTestState? state,bool accepted=true,bool saved=true)
    {ProbeDeliver(new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=accepted,Saved=saved,Code=accepted?"":"synthetic_expected_rejection",State=state});}
    private async Task C2Pointer(Button[] aliases,string label)
    {
        Button? target=null;Vector2 point=default;
        foreach(var candidate in aliases.Where(b=>b.IsVisibleInTree()&&!b.Disabled).Reverse())
        {
            point=candidate.GetGlobalTransformWithCanvas()*(candidate.Size/2);
            if(!GetViewport().GetVisibleRect().HasPoint(point))continue;
            GetViewport().GuiReleaseFocus();
            using(var move=new InputEventMouseMotion{Position=point,GlobalPosition=point})GetViewport().PushInput(move,true);
            await ProbeFrames(1);
            if(ReferenceEquals(GetViewport().GuiGetHoveredControl(),candidate)){target=candidate;break;}
        }
        C2Check(target is not null,label+"_actual_hovered_source_receiver");var button=target!;
        C2Check(button.MouseFilter==Control.MouseFilterEnum.Stop,label+"_source_clone_mouse_filter_stop");
        int pressed=0;void Count()=>pressed++;button.Pressed+=Count;
        var transform=button.GetGlobalTransformWithCanvas();var size=button.Size;ulong identity=button.GetInstanceId();
        try
        {
            using(var down=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true})GetViewport().PushInput(down,true);
            await ProbeFrames(1);
            C2Check(GodotObject.IsInstanceValid(button)&&!button.IsQueuedForDeletion()&&button.GetInstanceId()==identity&&button.GetGlobalTransformWithCanvas()==transform&&button.Size==size,label+"_same_original_control_across_held_frame");
            using(var up=new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false})GetViewport().PushInput(up,true);
            C2Check(pressed==1,label+"_one_real_pressed_from_down_frame_up");
        }
        finally{if(GodotObject.IsInstanceValid(button))button.Pressed-=Count;}
        // No frame here: caller can check all aliases before queued tip deletion.
    }
    private async Task C2ReadSaved(CombatTestState state)
    {
        RequestCombatTestState();var packet=await C2ReadPacket("explicit_saved_read");var q=packet.Json<CombatTestStateRequest>();
        C2Check(packet.Opcode==CombatTestOp.StateRequest,"fresh_read_outbound");
        ProbeDeliver(new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state});
        C2Check(_combatTestSaved&&_pendingCombatTest is null,"fresh_saved_read_resolves");ProcessCombatTestItems();
    }

    private async Task C2FullBagAndGeometry(string output,bool rendered)
    {
        var incoming=C2Weapon(3,100,0);var worn=C2Worn(C2Weapon(2,101,-1));
        var fillers=Enumerable.Range(1,63).Select(i=>i<=22?_c2Definitions[i-1] with{InstanceId=200+i,BagCell=i,Quantity=_c2Definitions[i-1].Genre==1?99:1}:C2Potion(48,200+i,i,99));
        var state=C2Seed(fillers.Append(incoming).Append(worn).ToArray());C2Open();
        C2Check(state.InventoryFreeCells==0&&state.Items.Count==65,"explicit_synthetic_capacity_not_real_grant");
        var blocked=C2Select(101,true);_ui.SetCombatTestItemsBusy(true);_ui.SetCombatTestItemsBusy(false);
        C2Check(blocked.All(b=>b.Disabled),"full_bag_unequip_stays_disabled_after_busy_refresh");C2Emit(blocked);
        await C2NoPacket("full_bag_unequip_direct_alias_signals_send_zero");
        _ui.ResetCombatTestItems();C2Open();await ProbeFrames(2);
        await C2Pointer(_ui.C2BoundaryItemButtons(100),"first_item_open_pointer");
        C2Check(_ui.C2BoundaryTip?.SourcePath=="Assets/Resources/ItemTips.prefab","pointer_opened_original_item_tip");
        var actions=_ui.C2BoundaryActions();await C2Pointer(actions,"first_item_action_pointer");C2Emit(actions);
        C2Check(actions.All(b=>b.Disabled)&&_ui.C2BoundaryBusy,"first_action_disables_all_aliases_same_frame");
        var q=await C2ReadCommand("equip",100,1,2);
        C2Check(ReferenceEquals(_combatTestState,state)&&state.Items.Single(i=>i.InstanceId==100).BagCell==0&&state.Items.Single(i=>i.InstanceId==101).EquipmentSlot==2,"full_bag_no_optimistic_swap");
        var swapped=C2Inventory(C2Advance(state),state.Items.Select(i=>i.InstanceId==100?C2Worn(i):i.InstanceId==101?i with{BagCell=0,EquipmentSlot=0,CanEquip=true,CanUnequip=false}:i).ToArray());
        C2Reply(q,swapped);ProcessCombatTestItems();
        C2Check(_combatTestSaved&&_combatTestState!.EquippedWeaponType==3&&_combatTestState.InventoryFreeCells==0,"saved_full_bag_swap_in_original_cell");C2Done(1);
        var armor=_c2Definitions.Where(i=>i.Genre==0&&i.WeaponType<0).Select((i,index)=>C2Worn(i with{InstanceId=500+index}));
        var all=C2Inventory(C2Advance(swapped),swapped.Items.Concat(armor).ToArray());
        await C2ReadSaved(all);await ProbeFrames(2);
        foreach(bool next in new[]{false,true})
        {
            if(next){_ui.C2BoundaryPage(true).EmitSignal(Button.SignalName.Pressed);await ProbeFrames(2);}
            var labels=_ui.C2BoundaryNames();C2Check(labels.Length==(next?39:65),"all_visible_bag_cells_plus_five_slots_page_"+(next?2:1));
            C2Check(labels.All(_ui.C2BoundaryNameMatchesAuthoredRect),"name_rect_matches_original_child_not_zero_parent_page_"+(next?2:1));
            C2Check(labels.All(l=>l.ClipText&&l.MaxLinesVisible==3),"long_names_have_explicit_clip_and_line_limit_page_"+(next?2:1));
            if(rendered)
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var image=GetViewport().GetTexture().GetImage();
                string name="items-page-"+(next?2:1)+".png";
                C2Check(image.SavePng(Path.Combine(output,name))==Error.Ok,"rendered_page_capture_"+(next?2:1));_c2Captures.Add(name);
            }
        }
        C2Done(12);_ui.ResetCombatTestItems();await ProbeFrames(2);
    }

    private async Task C2LastPotionAndGeneration()
    {
        var state=C2Seed(C2Potion(45,601,0));C2Open();
        var rows=_ui.C2BoundaryItemButtons(601);var actions=C2Select(601);C2Emit(actions);
        var q=await C2ReadCommand("use-potion",601,1,0);
        C2Check(ReferenceEquals(_combatTestState,state)&&state.Mana==60&&state.Items[0].Quantity==1,"last_dose_no_local_resource_or_quantity_change");
        // Reacquire a still-live bag alias after the send's two frame wait.
        rows=_ui.C2BoundaryItemButtons(601);
        var removed=C2Inventory(C2Advance(state) with{Mana=70});C2Reply(q,removed);
        C2Emit(rows);ProcessCombatTestItems();
        C2Check(_combatTestSaved&&_combatTestState!.Items.Count==0&&_combatTestState.InventoryFreeCells==64&&_combatTestState.Mana==70&&_ui.C2BoundaryItemButtons(601).Length==0&&_ui.C2BoundaryTip is null,"saved_last_dose_removes_row_old_row_is_inert");
        await C2NoPacket("consumed_instance_cannot_send_again");C2Done(2);
        state=C2Seed(C2Weapon(2,602,0));C2Open();rows=_ui.C2BoundaryItemButtons(602);actions=C2Select(602);
        var changed=C2Inventory(C2Advance(state),state.Items[0] with{Generation=2});
        // A matching read replaces the record; old live tip/row aliases must be
        // rejected synchronously before QueueFree actually deletes them.
        await C2ReadSaved(changed);C2Emit(actions);C2Emit(rows);
        C2Check(_pendingCombatTest is null&&_ui.C2BoundaryTip is null,"changed_generation_retires_old_tip_and_row");
        await C2NoPacket("old_generation_zero_outbound");
        actions=C2Select(602);C2Emit(actions);q=await C2ReadCommand("equip",602,2,2);
        C2Reply(q,C2Inventory(C2Advance(changed),C2Worn(changed.Items[0])));ProcessCombatTestItems();
        C2Check(_combatTestState!.Items.Single().Generation==2,"new_selection_uses_own_current_generation");C2Done(3);
    }

    private async Task C2RejectionAndLateReplies()
    {
        var state=C2Seed(C2Potion(42,701,0,2));C2Open();C2Emit(C2Select(701));var q=await C2ReadCommand("use-potion",701,1,0);
        C2Reply(q,state,accepted:false,saved:false);ProcessCombatTestItems();
        C2Check(!_combatTestSaved&&_pendingCombatTest is null&&_ui.C2BoundaryBusy&&_combatTestState!.Items.Single().Quantity==2,"rejected_unsaved_freezes_without_optimistic_rollback");
        C2Emit(_ui.C2BoundaryItemButtons(701));await C2NoPacket("unsaved_state_cannot_rearm_item");
        await C2ReadSaved(state);C2Check(!_ui.C2BoundaryBusy,"fresh_saved_read_rearms");
        C2Emit(C2Select(701));q=await C2ReadCommand("use-potion",701,1,0);C2Reply(q,state,accepted:false,saved:true);ProcessCombatTestItems();
        C2Check(_combatTestSaved&&!_ui.C2BoundaryBusy&&_combatTestState!.Items.Single().Quantity==2,"saved_rejection_retains_inventory_and_rearms");
        C2Emit(C2Select(701));q=await C2ReadCommand("use-potion",701,1,0);
        var rejected=new ActionResult{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Success=false,Error="synthetic_expected_rejection"};
        Handle(new Packet(Op.Result,WireJson.Encode(rejected with{RequestId=new string('9',32)})));
        C2Check(_pendingCombatTest==q.RequestId,"generic_wrong_result_cannot_clear_item_owner");
        Handle(new Packet(Op.Result,WireJson.Encode(rejected)));ProcessCombatTestItems();
        C2Check(_pendingCombatTest is null&&!_pending.ContainsKey(q.RequestId)&&!_combatTestSaved&&_ui.C2BoundaryBusy,"generic_matching_failure_retires_both_pending_maps_and_suspends");
        await C2ReadSaved(state);C2Check(!_ui.C2BoundaryBusy,"generic_failure_recovers_only_after_saved_read");C2Done(5);
        C2Emit(C2Select(701));q=await C2ReadCommand("use-potion",701,1,0);
        var advanced=C2Inventory(C2Advance(state) with{Hp=3000},state.Items[0] with{Quantity=1,CanUse=false,UnavailableCode="combat_test_potion_resources_full"});
        var good=new CombatTestReply{RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=advanced};
        var admitted=_combatTestState;
        foreach(var wrong in new[]{good with{RequestId=new string('8',32)},good with{RequestOpcode=CombatTestOp.StateRequest},good with{State=advanced with{CharacterId=8}},
            good with{State=advanced with{Generation=3}},good with{State=state}})
        {
            ProbeDeliver(wrong);C2Check(_pendingCombatTest==q.RequestId&&ReferenceEquals(_combatTestState,admitted),"wrong_scope_or_old_watermark_does_not_resolve_current");
        }
        RequestCombatTestState();C2Check(_pendingCombatTest==q.RequestId,"background_read_cannot_replace_command");
        await ToSignal(GetTree().CreateTimer(.2),SceneTreeTimer.SignalName.Timeout);ProbeDeliver(good);
        C2Check(_pendingCombatTest is null&&_combatTestSaved&&_combatTestState!.Revision==advanced.Revision,"legitimate_late_reply_resolves_once");
        var after=_combatTestState;ProbeDeliver(good);C2Check(ReferenceEquals(_combatTestState,after),"duplicate_terminal_does_not_readmit");
        await C2NoPacket("no_auto_retry_after_late_or_duplicate_reply");C2Done(6);
        ProcessCombatTestItems();C2Select(701);var disabled=_ui.C2BoundaryActions();_ui.SetCombatTestItemsBusy(true);_ui.SetCombatTestItemsBusy(false);
        C2Check(disabled.All(b=>b.Disabled),"server_resources_full_not_overridden_by_busy_false");C2Emit(disabled);await C2NoPacket("server_denied_potion_aliases_send_zero");
    }

    private async Task C2CloseAndKnownUnsent()
    {
        var state=C2Seed(C2Weapon(2,801,0));
        var edit=new LineEdit{Name="C2TextFocusFixture"};_ui.AddChild(edit);edit.GrabFocus();
        using(var input=new InputEventKey{Pressed=true,Keycode=Key.I})C2Check(_ui.TextFocused&&!CombatTestInput(input)&&!_ui.CombatTestItemsOpen,"item_hotkey_respects_real_text_focus");
        edit.ReleaseFocus();edit.QueueFree();C2Open();C2Select(801);
        var actions=_ui.C2BoundaryActions();_adventureMovement=_adventureMovement! with{PositionRevision=state.PlayerRevision+1};C2Emit(actions);
        C2Check(_pendingCombatTest is null&&!CombatTestMutationPending&&_ui.C2BoundaryTip is null,"known_unsent_final_gate_has_no_command_latch");
        await C2NoPacket("known_unsent_stale_revision_zero_packets");
        _adventureMovement=_adventureMovement with{PositionRevision=state.PlayerRevision};ProcessCombatTestItems();
        C2Check(!_ui.C2BoundaryBusy,"known_unsent_recovers_after_current_watermark");C2Emit(C2Select(801));var q=await C2ReadCommand("equip",801,1,2);C2Done(9);
        var rows=_ui.C2BoundaryItemButtons(801);using(var escape=new InputEventKey{Pressed=true,Keycode=Key.Escape})C2Check(CombatTestInput(escape),"item_escape_consumed_before_other_input");
        foreach(Key key in new[]{Key.I,Key.F3,Key.F4,Key.I})using(var input=new InputEventKey{Pressed=true,Keycode=key})
            C2Check(CombatTestInput(input)&&!_ui.CombatTestItemsOpen,"unknown_command_blocks_reopen_"+key);
        C2Emit(rows);C2Check(_pendingCombatTest==q.RequestId&&!_ui.CombatTestItemsOpen,"closed_old_row_cannot_clear_unknown");
        C2Reply(q,C2Inventory(C2Advance(state),C2Worn(state.Items[0])));
        C2Check(!_ui.CombatTestItemsOpen&&_combatTestSaved,"saved_reply_while_closed_does_not_reopen");C2Open();C2Emit(rows);
        C2Check(_ui.CombatTestItemsOpen&&_ui.C2BoundaryTip is null&&_pendingCombatTest is null,"old_panel_callback_inert_after_new_panel_open");
        await C2NoPacket("close_reopen_never_replays_nonce");C2Done(7);
        _ui.ResetCombatTestItems();
    }

    private async Task C2ForeignMutation()
    {
        var state=C2Seed(C2Weapon(2,901,0));C2Check(CanSendAdventureMovement(AdventureMovementOp.Move)&&!NpcApproachMutationBusy&&!TravelForeignBusy,"positive_foreign_gate_before_item_command");
        C2Open();C2Emit(C2Select(901));var q=await C2ReadCommand("equip",901,1,2);_ui.ResetCombatTestItems();
        C2Check(!CanSendAdventureMovement(AdventureMovementOp.Move)&&NpcApproachMutationBusy&&TravelForeignBusy,"item_pending_blocks_three_foreign_gates");
        MoveAdventure(_adventureMovement!.Position);ApproachStarterNpc(CombatTestContract.NpcKey);OpenCombatTestNpc();OpenFactionTravelNpc(FactionTravelContract.Guide);
        C2Check(_pendingCombatTest==q.RequestId&&_npcApproach is null&&_pendingAdventureMovement is null&&_pendingTravel is null,"foreign_entrypoints_leave_exact_item_owner_intact");
        await C2NoPacket("foreign_entrypoints_zero_packets_during_item_command");
        C2Reply(q,C2Inventory(C2Advance(state),C2Worn(state.Items[0])));
        C2Check(CanSendAdventureMovement(AdventureMovementOp.Move)&&!NpcApproachMutationBusy&&!TravelForeignBusy,"saved_terminal_restores_foreign_gates");C2Done(11);
    }

    private async Task C2ColdRecovery()
    {
        foreach(bool nullState in new[]{false,true})
        {
            var state=C2Seed(nullState?C2Potion(48,1002,0):C2Weapon(2,1001,0));C2Open();C2Emit(C2Select(state.Items[0].InstanceId));
            var q=await C2ReadCommand(nullState?"use-potion":"equip",state.Items[0].InstanceId,1,nullState?0:2);var oldConnection=_connection;long oldGeneration=_connectionGeneration,oldAuth=_authenticationGeneration;
            C2Reply(q,nullState?null:C2Inventory(C2Advance(state),C2Worn(state.Items[0])),saved:nullState);
            C2Check(!_authenticated&&_selected==0&&_pendingCombatTest is null&&!_ui.CombatTestItemsOpen&&_combatTestState is null&&_ui.Page=="login","accepted_"+(nullState?"null":"unsaved")+"_cold_recovery");
            C2Check(!ReferenceEquals(oldConnection,_connection)&&!oldConnection.Connected&&_connectionGeneration>oldGeneration&&_authenticationGeneration>oldAuth,"cold_recovery_retires_connection_and_auth_epochs");
            C2Check(!CanCastCombatTestSkill(35,1,out _)&&!CanCastCombatTestSkill(36,1,out _),"unknown_or_unsaved_equip_cannot_enable_prospective_skill");
            await RecoveryConnect();
        }
        C2Done(4);
        var pendingState=C2Seed(C2Potion(45,1003,0));C2Open();C2Emit(C2Select(1003));var pending=await C2ReadCommand("use-potion",1003,1,0);
        var retired=_connection;long connectionEpoch=_connectionGeneration,authEpoch=_authenticationGeneration;
        var row=_ui.C2BoundaryItemButtons(1003);C2Check(_ui.C2BoundaryTip is null,"unknown_command_has_no_reusable_tip");
        await ToSignal(GetTree().CreateTimer(5.1),SceneTreeTimer.SignalName.Timeout);ProcessCombatTest();
        C2Check(!_authenticated&&_selected==0&&_pendingCombatTest is null&&!_connection.Connected&&_combatTestState is null&&!_ui.CombatTestItemsOpen,"actual_five_second_unknown_timeout_clears_session");
        C2Check(_connectionGeneration>connectionEpoch&&_authenticationGeneration>authEpoch&&!ReferenceEquals(retired,_connection),"timeout_owns_fresh_connection_epochs");
        // Inject into the retired object's isolated queue, not the new transport.
        retired.Incoming.Enqueue(new(CombatTestOp.Reply,WireJson.Encode(new CombatTestReply{RequestId=pending.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=C2Inventory(C2Advance(pendingState))})));
        C2Emit(row);C2Check(_combatTestState is null&&!_authenticated&&_pendingCombatTest is null,"timeout_old_row_does_not_resurrect_owner");
        BusinessMainProcessOnce();
        C2Check(retired.Incoming.Count==1&&_connection.Incoming.IsEmpty&&_combatTestState is null,"production_process_never_drains_retired_connection_queue");
        await RecoveryConnect();C2Seed(C2Potion(45,1004,0));
        _connectionGeneration=connectionEpoch+1;_authenticationGeneration=authEpoch+1;
        var current=_combatTestState;BusinessMainProcessOnce();
        C2Check(ReferenceEquals(_combatTestState,current)&&retired.Incoming.Count==1,"new_synthetic_login_does_not_consume_old_reply");
        await C2ObserveResumeReadsWithoutMutation(pending);C2Done(8);
    }
    private void BusinessMainProcessOnce()=>((CombatTestItemsBoundaryProbe)this).C2RunProductionProcessOnce();

    private async Task C2WeaponSkillFence()
    {
        C2Seed();var field=RecoveryFieldOwner();
        _travelState=_travelState! with{Enabled=false,Phase="disabled",MapLoadToken=""};
        var skills=new[]{new CombatTestSkillSnapshot{SkillId=35,Name="合成拳类门",Level=1,MaxLevel=20,Executable=true,ExecutionKind="test-proxy-single-impact",WeaponRequirement=1},
            new CombatTestSkillSnapshot{SkillId=36,Name="合成剑类门",Level=1,MaxLevel=20,Executable=true,ExecutionKind="test-proxy-single-impact",WeaponRequirement=1<<2}};
        Vec3[] positions=[new(42.62778f,0,48.60556f),new(44.8125f,0,51.82084f),new(46.375f,0,53.30834f),new(39.5f,0,53.09f),new(40.29583f,0,47.15417f)];
        field=C2Inventory(field with{Hp=3000,Mana=70,Stamina=100,LearnedSkillCount=2,Skills=skills,LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("35:1\n36:1"))).ToLowerInvariant(),
            Combat=field.Combat! with{Monsters=field.Combat!.Monsters.Select((m,i)=>m with{Position=positions[i]}).ToArray()}},C2Worn(C2Weapon(0,1101,-1)),C2Weapon(2,1102,0));
        _combatTestState=field;_combatTestSaved=true;
        _adventure.QaBeginMonsterView(_adventureMovement!,_authenticationGeneration,_travelState.MapEpoch);_combatTestStateViewEpoch=_adventure.LoadEpoch;
        C2Check(_adventure.ApplyCombatTest(field,_adventureMovement!,_authenticationGeneration,_travelState.MapEpoch,_adventure.LoadEpoch),"weapon_fixture_caches_exact_native_binding");
        _adventure.QaPublishMonsterGeometry();await ProbeFrames(2);
        C2Check(_adventure.CombatTestActorsReady&&_adventure.QaCombatActorReferences().Length==5,"weapon_gate_has_real_five_original_models_not_readiness_stub");
        _c2OriginalModelsReady=true;
        var target=new CombatTestTargetRef(CharacterId:field.CharacterId,CharacterGeneration:field.Generation,MovementSession:_adventureMovement!.Session,
            MapEpoch:_travelState.MapEpoch,CombatEpoch:field.Combat!.Epoch,EntityId:105001,TargetGeneration:1,TargetRevision:1,
            AuthenticationEpoch:_authenticationGeneration,ViewEpoch:_adventure.LoadEpoch);
        C2Check(_adventure.SelectCombatTestTarget(target),"weapon_fixture_selects_current_monster");
        ObserveCombatTestAdditionalState(field,true,false);ProcessCombatTestSkillUi();
        C2Check(CanCastCombatTestSkill(35,1,out _)&&!CanCastCombatTestSkill(36,1,out _),"positive_old_weapon_gate_and_negative_prospective_gate");
        C2Check(_ui.SkillUiProbeBook.Select(35,1)&&_ui.SkillUiProbeBook.Bind(0)&&_ui.SkillUiProbeBook.Select(36,1)&&_ui.SkillUiProbeBook.Bind(1),"two_weapon_specific_shortcuts_bound");
        ProcessCombatTestSkillUi();var oldHudAction=_ui.SkillUiProbeSavedHudClick(_ui.SkillUiProbeRootButton(0));
        C2Open();C2Emit(C2Select(1102));var q=await C2ReadCommand("equip",1102,1,2);_ui.ResetCombatTestItems();
        C2Check(_combatTestState!.EquippedWeaponType==0&&!CanCastCombatTestSkill(36,1,out _),"pending_equip_does_not_enable_prospective_weapon_skill");
        oldHudAction();await C2NoPacket("retained_skill_callback_during_item_pending_sends_zero");
        var sword=C2Inventory(C2Advance(field),field.Items[0] with{EquipmentSlot=0,BagCell=0,CanEquip=true,CanUnequip=false},C2Worn(field.Items[1]));
        C2Reply(q,sword);
        // Explicit synthetic previous-frame green UI gate isolates the final
        // controller check; no production Saved state or weapon is fabricated.
        C2Check(_ui.UpdateCombatTestSkillGates(sword.Revision,++_combatTestSkillGateSequence,[new(35,true,"synthetic_previous_frame_gate")],true),"weapon_fixture_previous_frame_green_gate");
        _ui.RefreshCombatTestSkillsHud();
        oldHudAction();C2Check(_pendingCombatTest is null&&!CanCastCombatTestSkill(35,1,out string reason)&&reason.Contains("武器",StringComparison.Ordinal)&&CanCastCombatTestSkill(36,1,out _),"saved_weapon_switch_changes_actual_controller_mask_gate");
        await C2NoPacket("old_incompatible_skill_callback_before_visual_refresh_sends_zero");
        ProcessCombatTestSkillUi();C2Check(_ui.SkillUiProbeRootButton(0).Disabled&&!_ui.SkillUiProbeRootButton(1).Disabled,"saved_weapon_switch_refreshes_both_actual_hud_buttons");
        _ui.SkillUiProbeRootButton(1).EmitSignal(Button.SignalName.Pressed);var packet=await C2ReadPacket("compatible_skill_command");var cast=packet.Json<CombatTestActionRequest>();
        C2Check(packet.Opcode==CombatTestOp.Command&&cast.Action=="cast-skill"&&cast.SkillId==36&&cast.ExpectedTestRevision==sword.Revision&&cast.ExpectedActorRevision==sword.ActorRevision&&cast.ExpectedPlayerRevision==sword.PlayerRevision,"compatible_skill_dispatch_uses_new_saved_cas");
        C2Reply(cast,C2Advance(sword));C2Check(_pendingCombatTest is null,"synthetic_compatible_cast_terminal_resolves");C2Done(10);
    }

    private async Task C2Lifecycle()
    {
        var minimal=new GameUi{WantedEnvelopeProbeOnly=true};AddChild(minimal);minimal.CombatTestLifecyclePage("adventure");
        C2Check(!minimal.CombatTestItemsOpen,"minimal_ui_without_modal_is_closed");minimal.ResetCombatTestItems();minimal.SetCombatTestItemsBusy(true);
        C2Check(!minimal.CombatTestItemsOpen,"minimal_ui_reset_and_busy_without_modal_safe");minimal.QueueFree();await ProbeFrames(2);
        C2Seed(C2Weapon(2,1201,0));C2Open();var modal=_ui.C2BoundaryModal;modal.QueueFree();
        C2Check(! _ui.CombatTestItemsOpen,"queued_modal_is_closed_before_native_free");_ui.ResetCombatTestItems();await ProbeFrames(2);
        C2Check(!GodotObject.IsInstanceValid(modal)&&!_ui.CombatTestItemsOpen,"freed_modal_wrapper_is_closed");_ui.ResetCombatTestItems();RetireCombatTest();
        _ui.QueueFree();await ProbeFrames(2);
        _ui=new SkillUiFixture();AddChild(_ui);InitializeCombatTest();C2Seed(C2Weapon(2,1202,0));C2Open();
        var rows=_ui.C2BoundaryItemButtons(1202);var actions=C2Select(1202);_ui.QueueFree();
        C2Check(!CombatTestUiAlive&&!_ui.CombatTestItemsOpen,"queued_game_ui_closes_item_owner_same_frame");C2Emit(rows);C2Emit(actions);
        C2Check(_pendingCombatTest is null&&!CombatTestMutationPending,"queued_game_ui_old_rows_and_tip_cannot_dispatch");
        RetireCombatTest();await ProbeFrames(2);C2Check(!_ui.CombatTestItemsOpen,"freed_game_ui_item_getter_safe");RetireCombatTest();
        C2Check(!CombatTestUiAlive&&_combatTestState is null&&_pendingCombatTest is null,"queued_then_freed_game_ui_repeated_retirement_safe");
    }

    internal void FinishCombatTestItemsBoundaryTransport()
    {
        if(_c2TransportRetired)return;
        _c2TransportRetired=true;FinishCombatTestNpcRebuildProbe();
    }
    private async Task C2CleanupNativeOwners()
    {
        void Record(string phase)
        {
            _c2CleanupEvidence.Add(new{phase,ticks=Time.GetTicksMsec(),uiValid=GodotObject.IsInstanceValid(_ui),
                adventureValid=GodotObject.IsInstanceValid(_adventure),stationValid=GodotObject.IsInstanceValid(_station),
                adventureLoads=GodotObject.IsInstanceValid(_adventure)?_adventure.ActiveLoads:0,
                stationLoads=GodotObject.IsInstanceValid(_station)?_station.ActiveLoads:0,
                adventurePhase=GodotObject.IsInstanceValid(_adventure)?_adventure.Phase:"freed_or_uncreated",
                stationPhase=GodotObject.IsInstanceValid(_station)?_station.Phase:"freed_or_uncreated",
                adventureCreated=GodotObject.IsInstanceValid(_adventure)?_adventure.CreatedScenes:0,
                adventureReleased=GodotObject.IsInstanceValid(_adventure)?_adventure.ReleasedScenes:0,
                childCount=GetChildCount(),orphanNodes=Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount)});
            if(_c2Output.Length>0)File.WriteAllText(Path.Combine(_c2Output,"native-cleanup.json"),JsonSerializer.Serialize(_c2CleanupEvidence,new JsonSerializerOptions{WriteIndented=true}));
        }
        Record("before_explicit_retirement");
        RetireCombatTest();FinishCombatTestItemsBoundaryTransport();
        if(GodotObject.IsInstanceValid(_adventure))_adventure.Clear(false);
        if(GodotObject.IsInstanceValid(_station))_station.Clear(false);
        ulong begin=Time.GetTicksMsec();
        while(GodotObject.IsInstanceValid(_adventure)&&_adventure.ActiveLoads!=0||GodotObject.IsInstanceValid(_station)&&_station.ActiveLoads!=0)
        {
            if(Time.GetTicksMsec()-begin>=15000){Record("native_load_settle_timeout");throw new TimeoutException("c2_native_cleanup_loads_not_settled");}
            await ProbeFrames(1);
        }
        Record("native_loads_settled_before_queue_free");
        foreach(var child in GetChildren())if(GodotObject.IsInstanceValid(child)&&!child.IsQueuedForDeletion())child.QueueFree();
        await ProbeFrames(3);Record("three_frames_after_owned_children_queue_free");
        C2Check(!GodotObject.IsInstanceValid(_ui)&&!GodotObject.IsInstanceValid(_adventure)&&!GodotObject.IsInstanceValid(_station)&&GetChildCount()==0,
            "explicit_native_cleanup_releases_ui_world_station_before_quit");
        _c2CleanupComplete=true;
    }

    internal async Task RunCombatTestItemsBoundaryProbe()
    {
        string output=OS.GetEnvironment("COMBAT_TEST_ITEMS_BOUNDARY_OUTPUT");bool rendered=OS.GetEnvironment("COMBAT_TEST_ITEMS_RENDERED")=="1";int exit=1;string? error=null,cleanupFailure=null;object? producer=null,firstFailure=null;
        try
        {
            if(string.IsNullOrWhiteSpace(output))throw new InvalidOperationException("output_required");Directory.CreateDirectory(output);_c2Output=output;
            producer=CombatTestRuntimeProducer.Capture(typeof(BusinessMain).Assembly);GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);
            // This also exercises the newly integrated retirement hook before UI.
            RetireCombatTest();C2Check(_ui is null&&_combatTestState is null,"retirement_before_ui_construction_safe");
            _ui=new SkillUiFixture();AddChild(_ui);_station=new StationView();AddChild(_station);_adventure=new AdventureView();AddChild(_adventure);InitializeCombatTest();
            C2LoadCatalog();_combatProbeListener=new TcpListener(IPAddress.Loopback,0);_combatProbeListener.Start(1);await RecoveryConnect();
            await C2FullBagAndGeometry(output,rendered);await C2LastPotionAndGeneration();await C2RejectionAndLateReplies();await C2CloseAndKnownUnsent();
            await C2ForeignMutation();await C2WeaponSkillFence();await C2ColdRecovery();await C2Lifecycle();
            C2Check(_c2Cases.Order().SequenceEqual(Enumerable.Range(1,12).Select(i=>"case_"+i.ToString("00"))),"all_twelve_boundary_cases_completed");exit=0;
        }
        catch(Exception e)
        {
            error=e.GetType().Name+":"+e.Message;
            firstFailure=new{type=e.GetType().FullName,message=e.Message,stack=e.StackTrace,ticks=Time.GetTicksMsec(),checks=_combatProbeChecks.Count,cases=_c2Cases.ToArray()};
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"first-failure.json"),JsonSerializer.Serialize(firstFailure,new JsonSerializerOptions{WriteIndented=true}));
            // The runner terminates on a Godot hard-error line. Preserve the
            // first failure now, then perform bounded cleanup before emitting
            // that line; do not let the guard interrupt cleanup observations.
        }
        finally
        {
            try{await C2CleanupNativeOwners();}
            catch(Exception cleanupError)
            {
                exit=1;cleanupFailure=cleanupError.GetType().Name+":"+cleanupError.Message;
                error??="cleanup:"+cleanupFailure;
                if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"cleanup-failure.json"),JsonSerializer.Serialize(new{type=cleanupError.GetType().FullName,message=cleanupError.Message,stack=cleanupError.StackTrace,ticks=Time.GetTicksMsec()},new JsonSerializerOptions{WriteIndented=true}));
            }
            if(!string.IsNullOrWhiteSpace(output))File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status=exit==0?"PASS":"FAIL",checks=_combatProbeChecks.Count,assertions=_combatProbeChecks,cases=_c2Cases,error,firstFailure,cleanupFailure,producer,
                outboundItemCommands=_c2OutboundCommands,operations=_c2Operations,syntheticOwner=true,syntheticWire=true,realTcpOutboundObserved=_c2OutboundCommands>0,realHost=false,
                originalRetainedControlsObserved=_c2OriginalControlsObserved,realOriginalFiveModelsReady=_c2OriginalModelsReady,syntheticDisabledTravel=true,authenticatedWorldReady=false,
                renderedRequested=rendered,renderedPageCaptures=_c2Captures,renderedPixelsReviewed=false,case12Scope="native_geometry; pixels_require_separate_review",catalogSha256=C2CatalogSha,
                outboundFramesCaptured=_c2WireFrames.Count,nativeCleanupComplete=_c2CleanupComplete,nativeCleanupEvidence=_c2CleanupEvidence},new JsonSerializerOptions{WriteIndented=true}));
            if(exit!=0)GD.PushError(error??"c2_boundary_failed_without_detail");
            if(cleanupFailure is not null)GD.PushError("C2 native cleanup failed: "+cleanupFailure);
            GD.Print("COMBAT_TEST_ITEMS_BOUNDARY "+(exit==0?"PASS":"FAIL")+" checks="+_combatProbeChecks.Count+" cases="+_c2Cases.Count);GetTree().Quit(exit);
        }
    }
}
