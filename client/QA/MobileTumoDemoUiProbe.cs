using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Synthetic validated descriptors/common qualification, actual original K/HUD nodes.
// No server inventory, learning, cast receipt, MP mutation or RPC is produced here.
public partial class MobileTumoDemoUiProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private int _checks, _requests, _reads, _selected, _sent;
    private static T Field<T>(object obj, string name) => (T)obj.GetType().GetField(name, Private)!.GetValue(obj)!;
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name, Private)!.SetValue(obj, value);
    private static IEnumerable<Node> Walk(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Walk));
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); ++_checks; GD.Print("BLADE_UI_PASS " + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; ++i) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Click(Button button, Vector2? visiblePoint = null)
    {
        var point = visiblePoint ?? button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        if (!GetViewport().GetVisibleRect().HasPoint(point)) throw new InvalidDataException("blade_pointer_outside_viewport");
        foreach (bool down in new[] { true, false })
        {
            GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = down, Position = point,
                GlobalPosition = point, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
            await Frames(1);
        }
    }
    private async Task<Vector2> RevealBladeRow(SourcePrefabView panel, SourceScrollRegion scroll, Button row)
    {
        // Aim each chosen row at the visible clip centre as the catalog grows,
        // always dragging to the bottom can hide an earlier row (e.g. third).
        // Read the same original foreground endpoints as the production binder;
        // use only real pointer input, never SetOffset or a selection callback.
        Control SourceId(string id) => Walk(panel).OfType<Control>().Single(c =>
            c.HasMeta("unity_file_id") && c.GetMeta("unity_file_id").AsString() == id);
        Rect2 CanvasRect(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero,c.Size);
        var thumb=SourceId("1062737349233234");
        var graphic=thumb.GetChildren().OfType<SourcePrefabImage>().Single();
        var foreground=SourceId("1621432279273718");
        var slider=(Control)thumb.GetParent();
        var sourceRect=panel.SerializedNode(foreground).GetProperty("components").EnumerateArray()
            .Single(c=>c.TryGetProperty("kind",out var kind)&&kind.GetString()=="image").GetProperty("rect");
        var bounds=new Rect2(sourceRect[0].GetSingle(),sourceRect[1].GetSingle(),sourceRect[2].GetSingle(),sourceRect[3].GetSingle());
        var bottom=foreground.GetTransform()*new Vector2(bounds.GetCenter().X,bounds.End.Y);
        var top=foreground.GetTransform()*new Vector2(bounds.GetCenter().X,bounds.Position.Y);
        var viewport=GetViewport().GetVisibleRect();
        var clip=CanvasRect(scroll).Intersection(viewport);
        if(scroll.Maximum<=0||clip.Size.X<=20||clip.Size.Y<=20)
            throw new InvalidDataException("blade_original_slider_input_domain");
        var rowCentre=row.GetGlobalTransformWithCanvas()*(row.Size/2);
        var local=scroll.GetGlobalTransformWithCanvas().AffineInverse();
        float wanted=Math.Clamp(scroll.Offset+(local*rowCentre).Y-(local*clip.GetCenter()).Y,0,scroll.Maximum);
        var from=graphic.GetGlobalTransformWithCanvas()*(graphic.Size/2);
        var sliderCanvas=slider.GetGlobalTransformWithCanvas();
        var to=sliderCanvas*(sliderCanvas.AffineInverse()*from+new Vector2(0,
            (wanted-scroll.Offset)/scroll.Maximum*(top.Y-bottom.Y)));
        GD.Print($"BLADE_UI_ROW_BEFORE row={CanvasRect(row)} clip={clip} offset={scroll.Offset} maximum={scroll.Maximum} wanted={wanted} center={rowCentre} from={from} to={to}");
        if(!viewport.HasPoint(from)||!viewport.HasPoint(to))
            throw new InvalidDataException("blade_original_slider_input_domain");
        int requests=_requests,selection=_selected;
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion {Position=from,GlobalPosition=from},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=true,Position=from,GlobalPosition=from,ButtonMask=MouseButtonMask.Left},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseMotion {Position=to,GlobalPosition=to,Relative=to-from,ButtonMask=MouseButtonMask.Left},true);await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=false,Position=to,GlobalPosition=to},true);await Frames();
        var hit=CanvasRect(row).Intersection(CanvasRect(scroll)).Intersection(viewport);
        GD.Print($"BLADE_UI_ROW_AFTER row={CanvasRect(row)} clip={CanvasRect(scroll)} hit={hit} offset={scroll.Offset} maximum={scroll.Maximum} selection={_selected} requests={_requests}");
        if(Math.Abs(scroll.Offset-wanted)>1.5f||hit.Size.X<=20||hit.Size.Y<=20||_requests!=requests||_selected!=selection)
            throw new InvalidDataException("blade_original_slider_must_reveal_without_select_or_cast");
        return hit.GetCenter();
    }
    private static MobileTumoDemoView WithReadyCooldown(MobileTumoDemoView view) => view with {
        Cooldown = view.RootCombat && view.Selected?.Cooldown is { } policy ? new(true,true,0,policy.DurationMs) : default };
    private async Task ProbeRootMedicine(GameUi ui, MobileTumoDemoView resources)
    {
        // Actual original K/bag/tip and pointer input. The supplied snapshots and
        // callbacks are synthetic; Networking/Host verify the real packet chain.
        ui.ResetMobileTumoDemo(); ui.ResetMobileEquipment(); ui.ResetMobileRootMedicine(); await Frames();
        var owner = new object(); var hero = new object(); int claims = 0, uses = 0, castsBefore = _requests; long lastUsed = 0;
        long hp = 40, mp = 30; bool livingIdle = true;
        var view = resources with { CurrentHp = hp, CurrentMp = mp, SelectedDisplaySkillId = 11038 };
        MobileRootMedicineState state = new() { CharacterId = 42, Generation = 1, MovementSession = new string('a',32), MapId = 8,
            StateSequence = 1, Revision = 0, PlayerRevision = 1, PositionRevision = 1, Saved = true, CanSupply = true,
            Hp = 40, MaxHp = 105, Mp = 30, MaxMp = 110 };
        RootMedicineSnapshot snapshot = new(MobileMedicineLoadState.Unknown, null, false, "");
        bool CanUse(MobileRootMedicineItem item) => livingIdle && !snapshot.Pending && hp > 0 &&
            (MobileRootMedicineContract.IsHp(item.SourceInstanceId) ? hp < 105 : mp < 110);
        void Observe() => ui.ObserveMobileRootMedicine(owner, hero, owner, snapshot, livingIdle && hp > 0 && !state.Granted && !snapshot.Pending,
            hp, 105, mp, 110, CanUse,
            () => { ++claims; snapshot = snapshot with { Pending = true, State = MobileMedicineLoadState.Loading }; Observe(); return true; },
            (item, revision) => { Check(revision == state.Revision, "root_medicine_use_captures_exact_current_revision"); ++uses; lastUsed = item.SourceInstanceId;
                snapshot = snapshot with { Pending = true, State = MobileMedicineLoadState.Loading }; Observe(); return true; });
        Rect2 Canvas(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero,c.Size);
        Rect2 Clip(Control c) { var r = GetViewport().GetVisibleRect(); for (Node? n=c.GetParent();n is not null;n=n.GetParent())
                if(n is Control {ClipContents:true} a) r=r.Intersection(Canvas(a)); return r; }
        ui.ObserveMobileTumoDemo(owner, view); Observe(); Check(ui.ToggleMobileTumoDemo(), "root_medicine_existing_K_opens_without_supply"); await Frames();
        var panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
        Button Claim()=>Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileRootMedicineSupply");
        Check(Claim().IsVisibleInTree() && Claim().Disabled && claims==0, "root_medicine_unknown_state_disables_explicit_supply");
        snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
        var claim=Claim();var gas=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeTestGasRefill");
        GD.Print($"ROOT_MEDICINE_SUPPLY_UI rect={Canvas(claim)} clip={Clip(claim)} gas={Canvas(gas)} viewport={GetViewport().GetVisibleRect()}");
        Check(!claim.Disabled && claim.Text.Contains("各100") && Clip(claim).Encloses(Canvas(claim)) &&
            Canvas(claim).Position.Y>=Canvas(gas).End.Y && !Canvas(claim).Intersects(Canvas(gas)), "root_medicine_claim_fits_original_K_below_gas_with_long_damo_details");
        Check(Walk(panel).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect"))==13, "root_medicine_claim_does_not_add_skill_or_change_catalog");
        livingIdle=false;Observe();await Frames();Check(claim.Disabled, "root_medicine_moving_or_busy_producer_blocks_supply");
        livingIdle=true;hp=0;Observe();await Frames();Check(claim.Disabled, "root_medicine_dead_producer_blocks_supply");
        hp=40;Observe();await Frames();await Click(claim);
        Check(claims==1 && snapshot.Pending && state.Items.Length==0 && hp==40 && mp==30 && claim.Disabled, "root_medicine_real_claim_pointer_once_without_optimistic_inventory_or_resources");
        await Click(claim);Check(claims==1, "root_medicine_pending_supply_cannot_duplicate");
        snapshot=snapshot with {Error="root_medicine_waiting_for_completion"};Observe();await Frames();
        Check(claim.Disabled && claim.TooltipText.Contains("不会自动") && claims==1, "root_medicine_unknown_reply_keeps_supply_pending");
        uint[] slots=[3,8,12,18];
        MobileRootMedicineItem Item(long id,int index)=>new(id,1,MobileRootMedicineContract.WireGuid(42,id),MobileRootMedicineContract.WireGuid(42,id),
            1,slots[index],MobileRootMedicineContract.InitialQuantity(id),MobileRootMedicineContract.IsHp(id)?34501u:34511u);
        state=state with {Granted=true,CanSupply=false,Revision=1,StateSequence=2,PlayerRevision=2,Items=[Item(4,0),Item(5,1),Item(6,2),Item(7,3)]};
        Check(MobileRootMedicineContract.IsStateValid(state), "root_medicine_fixture_is_exact_four_real_99plus1_stacks");
        snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
        Check(claim.Disabled && claim.Text.Contains("已领取") && state.Items.Sum(i=>(long)i.Count)==200, "root_medicine_only_confirmed_collection_marks_one_time_supply_complete");
        ui.CloseMobileTumoDemo();await Frames();
        var character=Jianxia2.MobileWorldProtocol.ObjGuid.Create(42,11);var body=new Jianxia2.MobileWorldProtocol.HeroCreateBody();body.Hero.Inventory.BagCapacity=64;
        Jianxia2.MobileWorldProtocol.ItemInSlot Weapon(uint type,uint id,uint slot)=>new(){Slot=slot,Item=new(){Guid=id,SerialNumber=id,TypeId=type,Count=1,Owner=42,Creator=42}};
        var blade=Weapon(1001,MobileTumoWeaponCatalog.WireGuid(42),10);body.Hero.Inventory.Equipment.Add(blade);body.Player.VisibleEquipment.Add(blade);
        body.Hero.Inventory.Bag.Add(Weapon(1005,MobileLuohanWeaponCatalog.WireGuid(42),0));body.Hero.Inventory.Bag.Add(Weapon(1010,MobileFuhuWeaponCatalog.WireGuid(42),2));
        var equipment=new MobileEquipmentState(character,body,tumoDemo:true,luohanRoot:true);
        ui.ShowMobileEquipment(equipment);Observe();await Frames();
        SourcePrefabView Bag()=>Field<SourcePrefabView>(ui,"_mobileEquipmentPanel");
        // The original cell and its hidden $lock each contain a Button; the
        // production binder names both for the slot. Click the cell's own
        // 90x90 button, not the hidden lock component.
        Button Stack(uint slot)=>Walk(Bag()).OfType<Button>().Single(b=>b.Name=="MobileRootMedicineBagSlot"+slot &&
            b.GetParent() is Control cell && cell.HasMeta("unity_name") && cell.GetMeta("unity_name").AsString()=="item");
        Check(ui.MobileEquipmentOpen && equipment.Items.Count==3 && slots.All(s=>Stack(s).IsVisibleInTree()), "root_medicine_four_dynamic_slots_share_original_bag_with_three_weapons");
        foreach(var item in state.Items)
            Check(Stack(item.Slot).TooltipText.Contains("×"+item.Count) && Clip(Stack(item.Slot)).Encloses(Canvas(Stack(item.Slot))), "root_medicine_actual_stack_quantity_and_visible_pointer_slot_"+item.SourceInstanceId);
        var previousStack=Stack(3);var previousItem=state.Items[0];
        state=state with {StateSequence=state.StateSequence+1,Items=state.Items.Select(i=>i with {}).ToArray()};
        snapshot=snapshot with {Value=state};Observe();await Frames();
        Check(state.Items[0]==previousItem && !ReferenceEquals(state.Items[0],previousItem) &&
            !ReferenceEquals(previousStack,Stack(3)) && claims==1 && uses==0,
            "root_medicine_equal_value_authoritative_snapshot_rebinds_exact_item_callbacks");
        await Click(Stack(3));await Frames();
        Check(Field<SourcePrefabView?>(ui,"_rootMedicineTip") is { } refreshedTip && refreshedTip.IsVisibleInTree() && uses==0,
            "root_medicine_equal_value_new_snapshot_real_pointer_opens_tip_without_use");
        SourcePrefabView Tip()=>Field<SourcePrefabView>(ui,"_rootMedicineTip");
        Button Use()=>Walk(Tip()).OfType<Button>().Single(b=>b.Name=="MobileRootMedicineUseOne");
        string TipText()=>string.Join("|",Walk(Tip()).OfType<Label>().Select(l=>l.Text));
        Check(TipText().Contains("续命丹") && TipText().Contains("99/99") && TipText().Contains("40/105") && !Use().Disabled, "root_medicine_original_tip_shows_source_hp_drug_actual_count_and_resources");
        GD.Print($"ROOT_MEDICINE_USE_UI rect={Canvas(Use())} clip={Clip(Use())} viewport={GetViewport().GetVisibleRect()}");
        Check(Use().IsVisibleInTree() && Clip(Use()).Encloses(Canvas(Use())), "root_medicine_original_use_button_is_in_viewport_and_clip");
        await Click(Use());await Frames();
        Check(uses==1 && lastUsed==4 && state.Items[0].Count==99 && hp==40 && mp==30 && Use().Disabled, "root_medicine_actual_use_one_submits_selected_stack_without_optimistic_change");
        await Click(Use());Check(uses==1, "root_medicine_pending_use_repeated_pointer_is_blocked");
        hp=103;state=state with {Revision=2,StateSequence=state.StateSequence+1,PlayerRevision=3,HpUsed=1,Hp=103,Items=[state.Items[0] with {Count=98},state.Items[1],state.Items[2],state.Items[3]]};
        snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
        Check(TipText().Contains("98/99") && TipText().Contains("103/105") && Stack(3).TooltipText.Contains("×98"), "root_medicine_confirmed_hp_and_count_refresh_original_tip_and_bag");
        var oldUse=Use();ui.ResetMobileEquipment();oldUse.EmitSignal(Button.SignalName.Pressed);Check(uses==1, "root_medicine_closed_bag_revokes_captured_use");await Frames();
        ui.ShowMobileEquipment(equipment);Observe();await Frames();await Click(Stack(8));await Frames();
        Check(TipText().Contains("1/99") && TipText().Contains("续命丹"), "root_medicine_second_hp_stack_is_one_actual_item");
        await Click(Use());await Frames();Check(uses==2 && lastUsed==5, "root_medicine_one_stack_uses_its_own_source_identity");
        hp=105;state=state with {Revision=3,StateSequence=state.StateSequence+1,PlayerRevision=4,HpUsed=2,Hp=105,Items=[state.Items[0],state.Items[2],state.Items[3]]};
        snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
        Check(!Walk(Bag()).OfType<Button>().Any(b=>b.Name=="MobileRootMedicineBagSlot8") && Field<SourcePrefabView?>(ui,"_rootMedicineTip") is null,
            "root_medicine_confirmed_depleted_stack_disappears_and_closes_its_tip");
        await Click(Stack(3));await Frames();Check(Use().Disabled && TipText().Contains("HP已满"), "root_medicine_full_hp_does_not_enable_use_or_consume");
        ui.ResetMobileEquipment();await Frames();ui.ShowMobileEquipment(equipment);Observe();await Frames();await Click(Stack(12));await Frames();
        Check(TipText().Contains("无常散") && TipText().Contains("30/110") && !Use().Disabled, "root_medicine_mp_drug_uses_exact34511_and_actual_mp");
        await Click(Use());await Frames();Check(uses==3 && lastUsed==6 && mp==30, "root_medicine_mp_use_is_one_pending_request_without_local_restore");
        mp=96;state=state with {Revision=4,StateSequence=state.StateSequence+1,PlayerRevision=5,MpUsed=1,Mp=96,Items=[state.Items[0],state.Items[1] with {Count=98},state.Items[2]]};
        snapshot=new(MobileMedicineLoadState.Ready,state,false,"");Observe();await Frames();
        Check(TipText().Contains("96/110") && TipText().Contains("98/99") && hp==105, "root_medicine_confirmed_mp_update_keeps_other_resource");
        hp=0;livingIdle=false;Observe();await Frames();Check(Use().Disabled && TipText().Contains("已死亡"), "root_medicine_dead_resource_projection_disables_existing_tip");
        hp=105;livingIdle=true;snapshot=snapshot with {Error=MobileRootMedicineContract.StaleError};Observe();await Frames();
        Check(TipText().Contains("状态已变化") && uses==3, "root_medicine_stale_reply_shows_retry_reason_without_replaying_use");
        Check(!GameUi.RootMedicineReason("/private/path").Contains("/private"), "root_medicine_unknown_errors_are_sanitized");
        oldUse=Use();ui.ResetMobileRootMedicine();oldUse.EmitSignal(Button.SignalName.Pressed);await Frames();
        Check(uses==3 && !Walk(Bag()).OfType<Button>().Any(b=>b.Name.ToString().StartsWith("MobileRootMedicineBagSlot")), "root_medicine_scope_reset_clears_stacks_and_stale_callbacks");
        Check(_requests==castsBefore && equipment.Items.Count==3 && view.Gas==resources.Gas && view.Cooldown==resources.Cooldown && view.Definitions==resources.Definitions,
            "root_medicine_ui_preserves_equipment_gas_cd_and_skill_catalog");
        ui.ResetMobileEquipment();ui.ResetMobileTumoDemo();await Frames();
    }

    private async Task ProbeRootHeroLife(GameUi ui, MobileTumoDemoView resources)
    {
        // This is an actual original form/pointer test with projected policy and
        // synthetic life identities. Wire159/85/172 ordering is the consumer's
        // responsibility; no network or resource mutation is simulated here.
        using var rootOwner = new MobileBootstrapClient(requireGodotPresentation:true,
            enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,
            enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
        using var otherOwner = new MobileBootstrapClient(requireGodotPresentation:true,
            enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,
            enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
        using var legacyOwner = new MobileBootstrapClient();
        var hero = new MobileHeroPresentation(default,default,default,1011,"fixture",1,0,105,0,true) {Mp=73,MaxMp=110};
        var death = new object();
        var life = new MobileHeroLifeSnapshot(MobileHeroLifeState.Dead,hero,death,default,"无赖");
        int requests=0;
        bool Request() { ++requests; return true; }
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request);
        await Frames();
        var view=Field<SourcePrefabView>(ui,"_mobileHeroLifePanel");
        var button=Walk(view).OfType<Button>().Single(b=>b.Name=="MobileHeroDefaultRevive");
        RichTextLabel Hint(SourcePrefabView v)=>Walk(v.Object("$hint")!).OfType<RichTextLabel>().Single();
        Check(ui.ModalOpen && view.IsVisibleInTree() && button.Disabled && requests==0,
            "root_death_original_form_requires_confirmed_revive_policy");
        Check(Hint(view).Text.Contains("等待服务器复活规则") && !Hint(view).Text.Contains("50/100") && !Hint(view).Text.Contains("53/105"),
            "root_unknown_policy_never_borrows_old_practice_recovery");
        await Click(button);Check(requests==0,"root_unknown_policy_real_pointer_cannot_request");
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request,MobileBladeEnemyCombatContract.ReviveHp);
        await Frames();
        Check(!button.Disabled && Hint(view).Text.Contains("53/105") && Hint(view).Text.Contains("内力、Gas及冷却不变") &&
            button.TooltipText.Contains("死亡前消耗不返还") && button.TooltipText.Contains("怪物状态保持") && requests==0,
            "root_exact_server_policy_displays_53_of_105_without_automatic_revive");
        Check(!view.Object("$costReviveObj")!.IsVisibleInTree() && view.Object("$defaultObj")!.IsVisibleInTree() &&
            Walk(view).OfType<Button>().Count(b=>!b.Disabled)==1,
            "root_reuses_only_original_default_revive_control");
        Rect2 Canvas(Control c)=>c.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,c.Size);
        Rect2 Clip(Control c)
        {
            var clip=GetViewport().GetVisibleRect();
            for(Node? n=c.GetParent();n is not null;n=n.GetParent())
                if(n is Control {ClipContents:true} parent)clip=clip.Intersection(Canvas(parent));
            return clip;
        }
        var hint=Hint(view);var hintRect=Canvas(hint);var buttonRect=Canvas(button);
        GD.Print($"ROOT_HERO_LIFE_UI hint={hintRect} button={buttonRect} hintClip={Clip(hint)} buttonClip={Clip(button)} viewport={GetViewport().GetVisibleRect()} visible={hint.IsVisibleInTree()}/{button.IsVisibleInTree()}");
        Check(hint.IsVisibleInTree() && button.IsVisibleInTree() && Clip(hint).Encloses(hintRect) && Clip(button).Encloses(buttonRect) &&
            !hintRect.Intersects(buttonRect),"root_original_death_hint_and_button_fit_visible_clip_without_overlap");
        await Click(button);
        Check(requests==1 && button.Disabled && hero.Hp==0 && hero.Mp==73,
            "root_real_revive_pointer_requests_once_without_optimistic_hp_or_mp");
        await Click(button);Check(requests==1,"root_revive_pending_blocks_second_real_pointer");
        ui.ObserveMobileHeroLife(rootOwner,life with {State=MobileHeroLifeState.Reviving},false,Request,53);
        await Frames();Check(button.Disabled && Hint(view).Text.Contains("等待服务器确认") && requests==1,
            "root_reviving_keeps_original_modal_pending");
        ui.ObserveMobileHeroLife(rootOwner,life with {State=MobileHeroLifeState.AwaitingHealth},false,Request,53);
        await Frames();Check(button.Disabled && Hint(view).Text.Contains("等待真实生命状态"),
            "root_172_without_confirmed_health_cannot_unlock_panel");
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request,null);await Frames();
        Check(button.Disabled && !Hint(view).Text.Contains("53/105"),"root_lost_policy_revokes_previous_button_authority");
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request,50);await Frames();
        Check(button.Disabled && !Hint(view).Text.Contains("50/100"),"root_rejects_legacy_50_recovery_projection");
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request,53);var stale=button;
        ui.ObserveMobileHeroLife(rootOwner,life with {DeathIdentity=new object()},false,Request,53);
        stale.EmitSignal(Button.SignalName.Pressed);
        Check(requests==1,"new_death_identity_rejects_old_original_button_callback");await Frames();
        view=Field<SourcePrefabView>(ui,"_mobileHeroLifePanel");stale=Walk(view).OfType<Button>().Single(b=>b.Name=="MobileHeroDefaultRevive");
        ui.ObserveMobileHeroLife(otherOwner,life,false,Request,53);stale.EmitSignal(Button.SignalName.Pressed);
        Check(requests==1,"new_owner_rejects_old_revive_callback");await Frames();
        view=Field<SourcePrefabView>(ui,"_mobileHeroLifePanel");stale=Walk(view).OfType<Button>().Single(b=>b.Name=="MobileHeroDefaultRevive");
        ui.CloseMobileHeroLife();stale.EmitSignal(Button.SignalName.Pressed);
        Check(requests==1 && !ui.ModalOpen,"closed_death_form_does_not_retry_old_revive");await Frames();
        ui.ObserveMobileHeroLife(rootOwner,life,true,Request,53);await Frames();
        Check(requests==1 && ui.ModalOpen,"cold_dead_snapshot_reopens_only_explicit_revive");
        ui.ObserveMobileHeroLife(rootOwner,life with {State=MobileHeroLifeState.Alive},false,Request,53);
        Check(!ui.ModalOpen && requests==1,"confirmed_alive_closes_modal_without_resuming_old_actions");await Frames();
        ui.ObserveMobileHeroLife(legacyOwner,life,true,Request);await Frames();
        view=Field<SourcePrefabView>(ui,"_mobileHeroLifePanel");
        Check(Hint(view).Text.Contains("50/100") && Hint(view).Text.Contains("内力/AP不变") && !Hint(view).Text.Contains("53/105"),
            "legacy_practice_original_50_of_100_policy_stays_separate");
        ui.CloseMobileHeroLife();await Frames();

        // Exercise the actual Business life/input gate and owner-only UI cleanup
        // without loading a map or replacing Networking's private lifecycle.
        var business=new BusinessMain();var adventure=new AdventureView();
        Set(business,"_ui",ui);Set(business,"_adventure",adventure);Set(business,"_mobile",rootOwner);
        bool Blocked()=>(bool)typeof(BusinessMain).GetProperty("MobileHeroActionsBlocked",Private)!.GetValue(business)!;
        Check(!rootOwner.HeroLifeEnabled && !Blocked(),"root_launch_flag_alone_does_not_install_life_capability");
        Set(rootOwner,"_bladeRootEnemyCombatAccepted",true);Set(rootOwner,"_heroLifeCreation",hero);
        Set(rootOwner,"<Presentation>k__BackingField",new MobileBootstrapSnapshot(null,true,hero,new Dictionary<Jianxia2.MobileWorldProtocol.ObjGuid,MobileNpcPresentation>()));
        foreach(var state in new[]{MobileHeroLifeState.Unknown,MobileHeroLifeState.Dead,MobileHeroLifeState.Reviving,MobileHeroLifeState.AwaitingHealth})
        { Set(rootOwner,"_heroLife",state);Check(Blocked(),"root_business_blocks_"+state); }
        Set(rootOwner,"_heroLife",MobileHeroLifeState.Alive);
        Check(!Blocked(),"root_business_unlocks_only_current_alive_creation");
        Set(rootOwner,"_heroLifeCreation",new object());
        Check(Blocked(),"root_business_does_not_unlock_stale_hero_creation");
        Set(rootOwner,"_heroLifeCreation",hero);Set(rootOwner,"_heroLife",MobileHeroLifeState.Dead);
        Set(business,"_mobileTumoUiOwner",rootOwner);Set(business,"_mobileTumoUiHero",hero);
        Set(business,"_mobileBladeSelectedDisplayId",11069);var uiIdentity=Field<object>(business,"_mobileTumoUiIdentity");
        ui.ObserveMobileTumoDemo(rootOwner,resources);Check(ui.ToggleMobileTumoDemo(),"predeath_K_fixture_uses_existing_panel");await Frames();
        typeof(BusinessMain).GetMethod("RetireMobileBladeUiIntentForDeath",Private)!.Invoke(business,null);
        Check(!ui.MobileTumoDemoOpen && !ui.HandleMobileTumoDemoShortcut() && Field<int>(business,"_mobileBladeSelectedDisplayId")==0,
            "death_clears_K_selection_and_shortcut_intent_without_cast");
        Check(ReferenceEquals(Field<MobileBootstrapClient>(business,"_mobileTumoUiOwner"),rootOwner) &&
            ReferenceEquals(Field<MobileHeroPresentation>(business,"_mobileTumoUiHero"),hero) && ReferenceEquals(Field<object>(business,"_mobileTumoUiIdentity"),uiIdentity),
            "death_keeps_cached_owner_identity_for_no_same_frame_state_requery");
        Check(resources.Gas!.Current==2 && resources.CurrentHp==73 && resources.CurrentMp==86 && requests==1,
            "death_ui_cleanup_never_changes_resource_projection_or_autorevives");
        business.Free();adventure.Free();await Frames();
    }
    private Action<InputEvent>? _basicClickProbeInput;
    public override void _Input(InputEvent input) => _basicClickProbeInput?.Invoke(input);
    private async Task ProbeRootBasicClick(GameUi ui)
    {
        // Real viewport press/release + the original gesture and production
        // dispatch adapter. Pick identities/admission are explicit fixtures:
        // this does not load a world actor, raycast it or send a network packet.
        var gesture=new Jianxia2.Client.World.SourceClickGesture();
        var key=new BusinessMain.MobileBladeClickIdentity(new object(),new object(),new object(),new object(),new object());
        BusinessMain.MobileBladeClickIdentity? previous=null,pressed=null;
        bool inputCurrent=true,admitted=true,canSubmit=true;
        int submitted=0,attempts=0,commits=0;
        string reason="",notice="";
        var business=new BusinessMain();Set(business,"_mobileBladeSelectedDisplayId",11038);
        bool Submit(){++attempts;if(!canSubmit)return false;++submitted;canSubmit=false;reason="busy";return true;}
        _basicClickProbeInput=input=>
        {
            gesture.Observe(input,GetViewport().GetScreenTransform());
            if(input is not InputEventMouseButton {ButtonIndex:MouseButton.Left} mouse)return;
            if(!inputCurrent || Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))
            {gesture.Cancel();pressed=null;return;}
            if(mouse.Pressed){pressed=key;gesture.Begin(mouse,GetViewport().GetScreenTransform());}
            else if(pressed is { } captured)
            {
                pressed=null;
                if(gesture.TryRelease(mouse)&&BusinessMain.SameMobileBladeClick(captured,key))
                {
                    ++commits;
                    BusinessMain.DispatchMobileRootBasicClick(previous,key,inputCurrent,admitted,"目标",Submit,()=>reason,out notice);
                    previous=key;
                }
            }
        };
        async Task Pointer(bool down,Vector2 point)
        {
            GetViewport().PushInput(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=down,
                Position=point,GlobalPosition=point,ButtonMask=down?MouseButtonMask.Left:0},true);
            await Frames(1);
        }
        var point=new Vector2(100,200);
        async Task Tap(){await Pointer(true,point);await Pointer(false,point);}
        try
        {
            ui.ResetMobileTumoDemo();ui.CloseMobileHeroLife();await Frames();
            GD.Print($"BASIC_CLICK_UI_DOMAIN root={ui.GetGlobalRect()} filter={ui.MouseFilter} viewport={GetViewport().GetVisibleRect()} point={point} gui={Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(),point)}");
            Check(GetViewport().GetVisibleRect().HasPoint(point)&&
                !Jianxia2.Client.World.SourceClickGesture.IsPointerOverGui(GetViewport(),point),"basic_fixture_pointer_is_outside_current_original_GUI");
            await Tap();
            Check(commits==1&&submitted==0&&attempts==0&&notice.Contains("再次点击同一目标")&&!notice.Contains("空手"),"basic_first_real_press_release_only_selects");
            await Pointer(true,point);
            Check(submitted==0&&attempts==0,"basic_second_press_alone_cannot_submit");
            await Pointer(false,point);
            Check(commits==2&&submitted==1&&attempts==1&&notice.Contains("不会自动连击")&&!notice.Contains("空手"),"basic_second_same_identity_release_submits_once");
            Check(Field<int>(business,"_mobileBladeSelectedDisplayId")==11038,"basic_dispatch_does_not_read_or_mutate_selected_K_skill");
            await Frames(5);Check(submitted==1&&attempts==1,"basic_idle_frames_do_not_repeat_or_autoqueue");
            await Tap();Check(submitted==1&&attempts==2&&notice.Contains("待确认"),"basic_pending_repeat_preserves_selection_without_second_submission");
            canSubmit=true;key=key with {Entry=new object(),Creation=new object(),Death=new object()};await Tap();
            Check(submitted==1&&attempts==2&&notice.Contains("已选中"),"basic_changed_target_real_click_only_selects");
            await Tap();Check(submitted==2&&attempts==3,"basic_changed_target_requires_its_own_second_click");
            var stable=key;
            var changed=new[]{key with {Owner=new object()},key with {Scope=new object()},key with {Entry=new object()},
                key with {Creation=new object()},key with {Death=new object()}};
            foreach(var next in changed)
            {
                previous=stable;key=next;canSubmit=true;int oldAttempts=attempts;await Tap();
                Check(attempts==oldAttempts&&submitted==2,"basic_identity_component_change_is_first_click_"+Array.IndexOf(changed,next));
            }
            previous=key;admitted=false;canSubmit=true;int before=attempts;await Tap();
            Check(attempts==before&&submitted==2&&notice.Contains("未开放")&&!notice.Contains("空手"),"basic_unaccepted_cap_never_calls_submission_adapter");
            admitted=true;canSubmit=false;
            // Actual three-item equipment qualification is in the Networking
            // consumer; here the common denial code uses the production UI map.
            reason=MobileBladeBasicAttackContract.WeaponRequiredError;await Tap();
            Check(submitted==2&&notice.Contains("I/F4")&&notice.Contains("点击已装备的武器卸下")&&previous==key,
                "basic_armed_reason_is_visible_and_selection_retained");
            reason="moving";await Tap();
            Check(submitted==2&&notice.Contains("不会自动停步或追击"),"basic_moving_denial_does_not_stop_or_queue_attack");
            Check(BusinessMain.MobileRootBasicClickReason("mobile_tumo_position_or_range").Contains("当前位置或目标距离") &&
                BusinessMain.MobileRootBasicClickReason("blade_root_basic_attack_cooldown").Contains("尚未恢复") &&
                BusinessMain.MobileRootBasicClickReason("blade_root_basic_attack_waiting_for_state").Contains("时钟状态") &&
                !BusinessMain.MobileRootBasicClickReason("/private/server").Contains("/private"),"basic_server_reasons_are_bounded_and_do_not_claim_acceptance");
            int oldCommits=commits;before=attempts;inputCurrent=false;await Tap();
            Check(commits==oldCommits&&attempts==before,"basic_unavailable_life_or_input_drops_real_gesture");
            inputCurrent=true;canSubmit=true;await Pointer(true,point);inputCurrent=false;await Pointer(false,point);
            Check(commits==oldCommits&&attempts==before,"basic_lost_input_between_press_release_cannot_submit");
            inputCurrent=true;await Pointer(true,point);key=key with {Creation=new object()};await Pointer(false,point);
            Check(commits==oldCommits&&attempts==before,"basic_creation_replaced_during_gesture_cannot_submit");
            previous=key;await Pointer(true,point);
            GetViewport().PushInput(new InputEventMouseMotion {Position=point+new Vector2(20,0),GlobalPosition=point+new Vector2(20,0),
                Relative=new(20,0),ButtonMask=MouseButtonMask.Left},true);await Frames(1);
            await Pointer(false,point);
            Check(commits==oldCommits&&attempts==before,"basic_real_drag_returning_to_start_does_not_attack");
            var blocker=new Button {Position=point-new Vector2(25,20),Size=new(50,40),Text="UI",MouseFilter=Control.MouseFilterEnum.Stop};
            AddChild(blocker);await Frames();await Tap();
            Check(commits==oldCommits&&attempts==before,"basic_real_GUI_hit_cancels_world_gesture");
            blocker.QueueFree();await Frames();
            previous=key;await Pointer(true,point);gesture.Cancel();pressed=null;await Pointer(false,point);
            Check(commits==oldCommits&&attempts==before,"basic_explicit_retirement_cancels_old_release");
            previous=null;await Tap();await Tap();
            Check(submitted==3&&attempts==before+1,"basic_fresh_gesture_after_cancellation_requires_selection_then_repeat");
            // Exact empty/1001/1005/1010 equipment state is checked by the
            // Networking consumer. This adapter only receives its confirmed
            // outcome; it does not infer a definition from UI or K selection.
            canSubmit=false;reason=MobileBladeBladeBasicAttackContract.WeaponRequiredError;
            before=attempts;await Tap();
            Check(submitted==3&&attempts==before+1&&previous==key&&notice.Contains("当前武器")&&
                notice.Contains("I/F4")&&notice.Contains("换上戒刀或卸下武器")&&!notice.Contains("requires_real1001"),
                "blade_basic_unsupported_weapon_reason_retains_selection_without_submission");
            canSubmit=true;before=attempts;await Tap();await Frames(5);
            Check(submitted==4&&attempts==before+1&&previous==key&&notice.Contains("一次普通攻击")&&
                !notice.Contains("空手")&&Field<int>(business,"_mobileBladeSelectedDisplayId")==11038,
                "blade_basic_new_confirmed_gate_requires_explicit_single_click_and_keeps_K");
            // New real1005 outcome comes from the same dedicated Networking
            // API. Display11001 alone does not mean empty-slot GS1.
            canSubmit=false;reason=MobileBladeGloveBasicAttackContract.WeaponRequiredError;
            before=attempts;await Tap();
            Check(submitted==4&&attempts==before+1&&previous==key&&notice.Contains("当前武器")&&
                notice.Contains("I/F4")&&notice.Contains("换上飞鱼手或卸下武器")&&!notice.Contains("requires_real1005"),
                "glove_basic_unsupported_weapon_reason_retains_selection_without_submission");
            canSubmit=true;before=attempts;await Tap();await Frames(5);
            Check(submitted==5&&attempts==before+1&&previous==key&&notice.Contains("一次普通攻击")&&
                !notice.Contains("空手")&&Field<int>(business,"_mobileBladeSelectedDisplayId")==11038,
                "glove_basic_confirmed_outcome_needs_explicit_click_and_preserves_K");
            // The optional staff capability does not grant blade/glove defaults.
            // The same adapter receives its exact server/equipment preflight.
            canSubmit=false;reason=MobileBladeStaffBasicAttackContract.WeaponRequiredError;
            before=attempts;await Tap();
            Check(submitted==5&&attempts==before+1&&previous==key&&notice.Contains("I/F4")&&
                notice.Contains("换上锡杖或卸下武器")&&!notice.Contains("戒刀")&&!notice.Contains("飞鱼手")&&!notice.Contains("requires_real1010"),
                "staff_basic_specific_denial_keeps_selection_without_granting_other_defaults");
            canSubmit=true;before=attempts;await Tap();await Frames(5);
            Check(submitted==6&&attempts==before+1&&previous==key&&notice.Contains("一次普通攻击")&&
                !notice.Contains("空手")&&Field<int>(business,"_mobileBladeSelectedDisplayId")==11038,
                "staff_basic_confirmed_outcome_needs_explicit_click_and_preserves_K");
        }
        finally{_basicClickProbeInput=null;gesture.Cancel();business.Free();}
    }
    public override async void _Ready()
    {
        try
        {
            MobileBladeActionDefinition[] definitions = [
                new() { SourceSkillId=2359,DisplaySkillId=1038,DefinitionId=MobileBladeActionContract.TumoDefinitionId,ConfigurationDigest=new('0',64),Level=1,ManaCost=1,ChannelMilliseconds=666,CastMilliseconds=266,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=2360,DisplaySkillId=11027,DefinitionId=MobileBladeActionContract.WubuDefinitionId,ConfigurationDigest=new('1',64),Level=1,ManaCost=1,ChannelMilliseconds=500,CastMilliseconds=500,NormalStopMilliseconds=1000 }
            ];
            var unselected = new MobileTumoDemoView(true, definitions, 0, "", 6, true, true, true, true, "无赖", false, true, "", TargetLocallyInRange: true);
            var known = unselected with { SelectedDisplaySkillId = 1038 };
            Check(MobileBladeActionContract.IsCatalogShapeValid(definitions) && !unselected.Ready && unselected.Selected is null, "explicit_selection_required_no_default");
            Check(known.Ready && known.CostText.Contains("1") && known.MpText.Contains("6"), "known_server_descriptor_values");
            Check(!(known with { SourceKnown = false }).Ready && !(known with { CurrentMp = null }).Ready, "unknown_not_zero");
            Check(!(known with { WeaponEligible = false }).Ready && !(known with { WeaponKnown = false }).Ready, "appearance_type_never_qualifies");
            Check(!(known with { TargetSelected = false }).Ready && !(known with { TargetKnown = false }).Ready, "empty_self_unknown_target_cannot_submit");
            Check(!(known with { Pending = true }).Ready && !(known with { CanSubmit = false }).Ready && !(known with { CurrentMp = 0 }).Ready, "pending_server_gate_and_actual_mp");
            Check((known with { Definitions = [definitions[0] with { ManaCost = 2 },definitions[1]] }).CostText.Contains("2"), "display_cost_reads_descriptor_not_constant");
            Check(MobileTumoDemoView.IconOf(1038)=="UI_Skill:tu_mo_dao_fa" && MobileTumoDemoView.IconOf(11027)=="UI_Skill:wu_bu_dao_fa" && (known with { SelectedDisplaySkillId=11036 }).Selected is null, "demo_catalog_has_only_two_original_actions");
            Check(!MobileTumoDemoView.ServerReason("/internal/private/path", null, null).Contains("/internal"), "unknown_reason_no_internal_detail");
            Check(!(known with {TargetLocallyInRange=false}).Ready && (known with {TargetLocallyInRange=false}).Reason.Contains("手动走近"), "local_range_false_blocks_even_if_other_gate_ready");
            Check(!(known with {TargetLocallyInRange=null}).Ready && (known with {TargetLocallyInRange=null}).Reason.Contains("待同步"), "unknown_local_range_is_not_zero_or_ready");
            Check((known with {TargetLocallyInRange=false,Pending=true}).Reason==known.PendingText &&
                (known with {TargetLocallyInRange=false,WeaponEligible=false}).Reason.Contains("真实戒刀") &&
                (known with {TargetLocallyInRange=false,CurrentMp=0}).Reason.Contains("内力不足") &&
                (known with {TargetLocallyInRange=false,TargetSelected=false}).Reason.Contains("选中目标"), "range_does_not_replace_pending_weapon_mp_or_target_gate");
            string movingReason=MobileTumoDemoView.ServerReason(null,"moving",null,true);
            Check((known with {TargetLocallyInRange=null,CanSubmit=false,Status=movingReason}).Reason==movingReason && movingReason.Contains("停止移动"), "moving_unknown_range_keeps_stop_and_sync_priority");
            string combinedReason=MobileTumoDemoView.ServerReason("mobile_tumo_position_or_range",null,null,true);
            Check(combinedReason.Contains("当前位置或目标距离") && combinedReason.Contains("等待位置同步") && !combinedReason.Contains("mobile_tumo"), "real_combined_host_rejection_has_position_and_range_guidance");
            Check(DisplayServer.GetName() == "headless", "actual_nodes_only");
            GetWindow().Size = new Vector2I(960, 600); GetWindow().ContentScaleSize = Vector2I.Zero;
            // The fixture skips _Ready; mirror its root Ignore setting as well as
            // the page/modal below, so the synthetic root is not a full-screen GUI blocker.
            var ui = new GameUi { WantedEnvelopeProbeOnly = true, MouseFilter = Control.MouseFilterEnum.Ignore }; AddChild(ui); ui.SetProcess(false);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure"); ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
            var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal); Set(ui, "_page", page); Set(ui, "_modal", modal);
            object owner = new(); var current = unselected;
            Dictionary<int,Jianxia2.Client.Networking.MobileBootstrap.MobileBladeCooldownSnapshot>? controlledCooldowns = null;
            MobileTumoWeaponState? controlledWeapon = null;
            ui.MobileTumoDemoRequested += id => { ++_requests; _sent = id; };
            ui.MobileTumoDemoRefreshRequested += () => ++_reads;
            ui.MobileTumoDemoSelectionRequested += id => { _selected = id; current = WithReadyCooldown(current with { SelectedDisplaySkillId=id }); if (current.RootCombat && controlledCooldowns is not null) current=current with {Cooldown=controlledCooldowns.GetValueOrDefault(id)}; if (current.RootCombat && controlledWeapon is not null) current=current with {WeaponKnown=controlledWeapon.Known,WeaponEligible=MobileLuohanRootContract.MatchesEquipment(current.Selected,controlledWeapon)}; ui.ObserveMobileTumoDemo(owner,current); };
            ui.ObserveMobileTumoDemo(owner,current); await Frames();
            var slot = Field<Control>(ui, "_mobileTumoSlot");
            Check(!SourcePrefabView.ChildNamed(slot,"$Icon")!.Visible && ui.HandleMobileTumoDemoShortcut() && _requests==0, "unselected_shortcut_cannot_send");
            Check(ui.ToggleMobileTumoDemo() && _reads==1, "K_open_one_explicit_read"); await Frames();
            var panel = Field<SourcePrefabView>(ui, "_mobileTumoPanel");
            var tumo = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect1038");
            var wubu = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11027");
            Check(panel.SourceNodeCount==3903 && tumo.IsVisibleInTree() && wubu.IsVisibleInTree(), "original_K_two_descriptor_rows");
            await Click(wubu);
            Check(_selected==11027 && _requests==0 && ui.MobileTumoDemoOpen, "pointer_select_wubu_is_not_a_cast");
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==0, "modal_does_not_cast");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            var icon = SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture { Region: var rect, Atlas: { } atlas } && rect==new Rect2(460,1476,48,48) && atlas.GetWidth()>0, "original_wubu10024_atlas_region");
            await Click(Walk(slot).OfType<Button>().First(b=>!b.Disabled));
            Check(_requests==1 && _sent==11027, "shortcut_one_explicit_wubu_id");
            current = current with { Pending=true, PendingDefinitionId=MobileBladeActionContract.TumoDefinitionId };
            ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("屠魔") && !current.Ready && ui.HandleMobileTumoDemoShortcut() && _requests==1, "pending_definition_not_current_selection");
            Check(ui.ToggleMobileTumoDemo() && _reads==2, "pending_K_read_does_not_release_root"); await Frames();
            panel = Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            tumo = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect1038");
            await Click(tumo);
            Check(_selected==1038 && current.Pending && current.PendingDefinitionId==MobileBladeActionContract.TumoDefinitionId && _requests==1, "change_next_selection_preserves_pending_input");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "normal_six_skill_book_unmodified");
            ui.ObserveMobileTumoDemo(new object(),unselected); await Frames();
            Check(!ui.MobileTumoDemoOpen && _requests==1 && Field<MobileTumoDemoView>(ui,"_mobileTumoView").Selected is null, "new_owner_revokes_panel_and_choice");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==1, "reset_revokes_shortcut");
            // New mode uses the same original nodes, but a separate validated catalog
            // and current-scope health projection. These are synthetic UI inputs only.
            MobileBladeActionDefinition[] combatDefinitions = [
                definitions[0] with { DefinitionId=MobileBladeRootCombatContract.TumoDefinitionId },
                definitions[1] with { DefinitionId=MobileBladeRootCombatContract.WubuDefinitionId },
                new() { SourceSkillId=24,DisplaySkillId=11036,DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,ConfigurationDigest=new('2',64),Level=1,ManaCost=2,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1000 },
                // NEW server schedule is separate from the original1033ms Ready/1033.3334ms last key.
                new() { SourceSkillId=27,DisplaySkillId=11037,DefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId,ConfigurationDigest=new('3',64),Level=1,ManaCost=5,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1034 },
                // Original mobile stages0/600/433; final1034ms server stop is explicitly NEW.
                new() { SourceSkillId=25,DisplaySkillId=11040,DefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId,ConfigurationDigest=new('4',64),Level=1,ManaCost=3,ChannelMilliseconds=600,CastMilliseconds=433,NormalStopMilliseconds=1034 },
                // Original mobile0/600/266; normal1000ms is explicitly NEW.
                new() { SourceSkillId=28,DisplaySkillId=11041,DefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,ConfigurationDigest=new('5',64),Level=1,ManaCost=6,ChannelMilliseconds=600,CastMilliseconds=266,NormalStopMilliseconds=1000,Followup=MobileBladeRootCombatContract.WuchangFollowup },
                // Original four source stages0/466/400/433 remain separate; server normal1301ms is NEW.
                new() { SourceSkillId=31,DisplaySkillId=11038,DefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,ConfigurationDigest=new('6',64),Level=1,ManaCost=14,ChannelMilliseconds=466,CastMilliseconds=400,NormalStopMilliseconds=1301,Followup=MobileBladeRootCombatContract.DamoFollowup },
                new() { SourceSkillId=35,DisplaySkillId=11069,DefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,ConfigurationDigest=new('7',64),Level=1,ManaCost=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=36,DisplaySkillId=11070,DefinitionId=MobileBladeRootCombatContract.JiayeDefinitionId,ConfigurationDigest=new('8',64),Level=1,ManaCost=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=38,DisplaySkillId=11072,DefinitionId=MobileBladeRootCombatContract.WeituoDefinitionId,ConfigurationDigest=new('9',64),Level=1,ManaCost=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=39,DisplaySkillId=11073,DefinitionId=MobileBladeRootCombatContract.WenshuDefinitionId,ConfigurationDigest=new('a',64),Level=1,ManaCost=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=41,DisplaySkillId=11075,DefinitionId=MobileBladeRootCombatContract.DaxumiDefinitionId,ConfigurationDigest=new('b',64),Level=1,ManaCost=0,ChannelMilliseconds=433,CastMilliseconds=266,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=46,DisplaySkillId=11046,DefinitionId=MobileBladeRootCombatContract.FuhuDefinitionId,ConfigurationDigest=new('c',64),Level=1,ManaCost=8,ChantMilliseconds=633,ChannelMilliseconds=0,CastMilliseconds=433,NormalStopMilliseconds=1067 }
            ];
            combatDefinitions=combatDefinitions.Select(d=>d with {Cooldown=MobileBladeCooldownContract.ForDefinitionId(d.DefinitionId),Requirement=MobileLuohanRootContract.RequirementForDefinitionId(d.DefinitionId)}).ToArray();
            var combat = WithReadyCooldown(known with { Definitions=combatDefinitions, RootCombat=true, TargetHealth=100, TargetMaximumHealth=144, Gas=new(MobileLuohanRootContract.GasPolicyId,1,10,10,1) });
            Check(combat.SupportText.Contains("原配置没有起手、施放和命中特效"), "tumo_empty_original_effects_are_not_a_missing_resource");
            Check((combat with {SelectedDisplaySkillId=11027}).SupportText.Contains("命中特效尚未接入"), "wubu_missing_hit_is_visible");
            Check((combat with {SelectedDisplaySkillId=11036}).SupportText.Contains("施放及命中特效尚未接入"), "zhanmo_missing_go_hit_is_visible");
            Check((combat with {SourceKnown=false}).SupportText.Contains("先选择") && !(combat with {SourceKnown=false}).SupportText.Contains("已接"), "unknown_catalog_has_no_old_support_claim");
            Check(combatDefinitions.All(d=>(combat with {SelectedDisplaySkillId=d.DisplaySkillId}).SupportText.Length<=60), "thirteen_skill_scope_is_one_short_sentence");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && !MobileBladeActionContract.IsCatalogShapeValid(combatDefinitions), "root_catalog_separate_from_demo");
            Check(combat.Ready && combat.Details.Contains("单主根试验战斗") && combat.Details.Contains("可能未命中") && combat.Details.Contains("不执行子技能链") && !combat.Details.Contains("不造成伤害"), "root_mode_new_rules_not_demo_claim");
            Check(known.Details.Contains("不造成伤害") && !known.Details.Contains("100/144") && known.OpenLabel=="动作演示 K", "old_demo_text_and_no_health_math_unchanged");
            Check(combat.TargetHealthText.Contains("100/144") && combat.MpText.Contains("6"), "root_displays_supplied_current_hp_and_mp");
            Check((combat with { TargetHealth=null }).TargetHealthText.Contains("生命未知") && !(combat with { TargetHealth=null }).TargetHealthText.Contains("0/"), "unknown_hp_not_zero");
            Check((combat with { TargetHealth=145 }).TargetHealthText.Contains("生命未知") && (combat with { TargetHealth=-1 }).TargetHealthText.Contains("生命未知"), "invalid_health_not_clamped");
            Check((combat with { TargetSelected=false }).TargetHealthText.Contains("已失效") && !(combat with { TargetSelected=false }).TargetHealthText.Contains("100/144"), "old_target_values_revoked_with_selection");
            owner=new object(); current=combat with { SelectedDisplaySkillId=0 };
            ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(Field<Button>(ui,"_mobileTumoOpen").Text=="主根试验 K" && !current.Ready, "root_hud_requires_explicit_selection");
            Check(ui.ToggleMobileTumoDemo(), "root_K_opens_same_original_form"); await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            wubu=Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11027");
            int beforeRequests=_requests;
            await Click(wubu);
            Check(_selected==11027 && _requests==beforeRequests && current.RootCombat, "root_select_is_local_and_does_not_cast");
            var basic=panel.Object("$jiBenPage?")!;
            Check(Walk(SourcePrefabView.ChildNamed(basic,"$SpellDesc")!).OfType<RichTextLabel>().Any(l=>l.Text==current.SupportText), "original_description_shows_selected_support_hint_once");
            Check(Walk(SourcePrefabView.ChildNamed(basic,"$SpellUseLevel")!).OfType<Label>().Any(l=>l.Text.Contains("服务器确认的真实戒刀")), "original_requirement_label_keeps_true_weapon_gate_visible");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("单主根试验") && l.Text.Contains("100/144")), "actual_root_detail_shows_rules_and_current_health");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            var rootSlot=Field<Control>(ui,"_mobileTumoSlot");
            Check(rootSlot.TooltipText.Contains(current.SupportText) && rootSlot.TooltipText.Contains(current.CostText) && rootSlot.TooltipText.Contains(current.MpText), "shortcut_tooltip_keeps_real_mp_cost_and_scope");
            var readyBeforeRange=current;
            current=current with {TargetLocallyInRange=false,CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && rootSlot.TooltipText.Contains("手动走近") &&
                SourcePrefabView.ChildComponent<SourcePrefabImage>(rootSlot,"$Icon")!.Modulate.R<0.5f, "real_shortcut_range_hint_and_dimmed_icon");
            await Click(Walk(rootSlot).OfType<Button>().First(b=>!b.Disabled));
            Check(_requests==beforeRequests && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests, "far_real_pointer_and_key_handler_do_not_submit");
            Check(ui.ToggleMobileTumoDemo(), "far_target_keeps_original_K_available");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("手动走近")) && _requests==beforeRequests, "original_K_explains_range_without_auto_cast");
            ui.CloseMobileTumoDemo();current=current with {TargetLocallyInRange=null,Status=movingReason};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests && rootSlot.TooltipText.Contains("停止移动"), "unknown_moving_shortcut_stays_blocked");
            current=readyBeforeRange;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && _requests==beforeRequests, "returning_in_range_never_auto_submits");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11027, "root_shortcut_emits_explicit_wubu_id_once");
            current=current with { Pending=true, PendingDefinitionId=MobileBladeRootCombatContract.TumoDefinitionId, TargetHealth=97 };
            ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("屠魔") && current.TargetHealthText.Contains("97/144") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_definition_stays_frozen_health_comes_from_new_projection");
            current=current with { Pending=false, CurrentMp=0 }; ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && !current.Ready, "root_actual_low_mp_does_not_send");
            ui.ObserveMobileTumoDemo(new object(),current with { SourceKnown=false, TargetKnown=false, TargetSelected=false, TargetHealth=null, TargetMaximumHealth=null });
            Check(!Field<MobileTumoDemoView>(ui,"_mobileTumoView").Ready && !Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "root_owner_change_retires_qualification_without_six_skill_book");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "root_disconnect_reset_revokes_shortcut");
            // Field UI consumes only the current qualified selection supplied by
            // Business/Networking. These synthetic views are not a29-NPC load test.
            var field = combat with { RootField=true, TargetName="地痞", TargetHealth=121, TargetMaximumHealth=144 };
            Check(field.Ready && field.ModeName=="野外29人形怪单主根试验" && field.OpenLabel=="野外试验 K", "field_explicit_mode_same_root_formula_input");
            Check(field.Details.Contains("当前目标目录最多29条") && field.Details.Contains("并非29同时战斗或完整AI"), "field_bound_not_full_ai_or_concurrency_claim");
            Check(combat.OpenLabel=="主根试验 K" && !combat.Details.Contains("最多29条") && known.Details.Contains("不造成伤害"), "old_single_root_and_demo_text_remain_separate");
            Check((field with { TargetSelected=false }).Reason.Contains("切换目标不会自动攻击") && !(field with { TargetSelected=false }).Reason.Contains("28732"), "field_selection_hint_never_hardcodes_single_uid");
            Check((field with { TargetKnown=false }).Reason.Contains("若仍在泉州") && !(field with { TargetKnown=false }).Ready && !(field with { TargetKnown=false }).TargetHealthText.Contains("121/144"), "field_unknown_directory_preserves_conditional_guide_and_unknown_hp");
            Check(MobileTumoDemoView.ServerReason("target_invalid",null,null,true,true).Contains("活目标") && MobileTumoDemoView.ServerReason("target_invalid",null,null,true).Contains("无赖"), "field_error_and_single_target_error_are_mode_exact");
            owner=new object(); current=field with { SelectedDisplaySkillId=0 }; ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(Field<Button>(ui,"_mobileTumoOpen").Text=="野外试验 K" && ui.ToggleMobileTumoDemo(), "field_opens_original_K_without_new_panel"); await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel"); beforeRequests=_requests;
            wubu=Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11027"); await Click(wubu);
            Check(_requests==beforeRequests && current.RootField && _selected==11027, "field_skill_selection_does_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("野外29人形怪") && l.Text.Contains("地痞") && l.Text.Contains("121/144")), "field_actual_original_detail_shows_supplied_selected_target");
            current=current with { TargetName="流氓",TargetHealth=109 }; ui.ObserveMobileTumoDemo(owner,current);
            Check(_requests==beforeRequests && current.TargetHealthText.Contains("流氓") && current.TargetHealthText.Contains("109/144") && !current.TargetHealthText.Contains("121/144"), "field_target_projection_change_is_not_cast_or_stale_health");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11027, "field_shortcut_submits_one_explicit_action");
            current=current with { Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.TumoDefinitionId }; ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("屠魔") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "field_pending_definition_remains_frozen");
            ui.ObserveMobileTumoDemo(new object(),current with { SourceKnown=false,TargetKnown=false,TargetSelected=false,TargetHealth=null,TargetMaximumHealth=null });
            Check(!Field<MobileTumoDemoView>(ui,"_mobileTumoView").Ready && !Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "field_scope_change_retires_display_and_preserves_six_skill_book");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "field_reset_prevents_stale_submit");
            // Supplied synthetic policy/state only. This node does not grant
            // endurance authority or substitute for Host/Networking1440 checks.
            var endurance = combat with { RootEndurance=true, RootField=false,
                TargetHealthPolicy=MobileBladeRootEnduranceContract.TargetHealth,
                TargetName="无赖", TargetHealth=1249, TargetMaximumHealth=1440 };
            Check(endurance.Ready && endurance.EndurancePolicyKnown && endurance.OpenLabel=="耐打试验 K", "endurance_exact_confirmed_policy_mode");
            Check(endurance.Details.Contains("NEW测试基准144×10") && endurance.Details.Contains("最大生命1440") && endurance.Details.Contains("仅单个无赖目标") && endurance.Details.Contains("不改变野外29目标血量"), "endurance_server_policy_not_damage_multiplier_or_field_expansion");
            Check(endurance.TargetHealthText.Contains("1249/1440") && !endurance.TargetHealthText.Contains("1440/1440"), "endurance_current_hp_not_filled_from_policy_max");
            Check(!known.Details.Contains("144×10") && !combat.Details.Contains("144×10") && !field.Details.Contains("144×10") && combat.OpenLabel=="主根试验 K" && field.OpenLabel=="野外试验 K", "endurance_old_three_modes_unchanged");
            var unknownEndurance=endurance with { TargetHealthPolicy=null };
            Check(!unknownEndurance.Ready && !unknownEndurance.EndurancePolicyKnown && unknownEndurance.Reason.Contains("等待服务器确认") && !unknownEndurance.Details.Contains("144×10") && !unknownEndurance.TargetHealthText.Contains("1249/1440"), "endurance_no_policy_cannot_infer_from_real1440");
            Check(!(endurance with { SourceKnown=false }).Ready && !(endurance with { SourceKnown=false }).ModeSummary.Contains("144×10"), "endurance_unconfirmed_owner_does_not_show_old_multiplier");
            var hpPolicy=MobileBladeRootEnduranceContract.TargetHealth;
            Check(new[]{hpPolicy with {Id="unknown"},hpPolicy with {Version=2},hpPolicy with {BaseHp=1},hpPolicy with {Multiplier=100},hpPolicy with {MaxHp=144}}.All(p=>!(endurance with {TargetHealthPolicy=p}).Ready), "endurance_each_wrong_policy_field_rejects_without_clamp");
            Check(!(endurance with {TargetMaximumHealth=144}).Ready && !(endurance with {TargetMaximumHealth=144}).TargetHealthText.Contains("1249/144"), "endurance_actual_max_mismatch_remains_unknown");
            Check(!(endurance with {TargetHealth=null}).Ready && !(endurance with {TargetHealth=1441}).Ready && !(endurance with {TargetHealth=-1}).Ready, "endurance_unknown_or_invalid_health_not_zero_or_clamped");
            Check(!(endurance with {TargetSelected=false}).Ready && !(endurance with {TargetSelected=false}).TargetHealthText.Contains("1249/1440"), "endurance_no_selection_does_not_retain_health");
            owner=new object(); current=endurance with {SelectedDisplaySkillId=0}; ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(Field<Button>(ui,"_mobileTumoOpen").Text=="耐打试验 K" && ui.ToggleMobileTumoDemo(), "endurance_reuses_original_K"); await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel"); beforeRequests=_requests;
            wubu=Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11027"); await Click(wubu);
            Check(_requests==beforeRequests && current.RootEndurance && _selected==11027, "endurance_choose_next_action_does_not_cast");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("NEW测试基准144×10") && l.Text.Contains("1249/1440")), "endurance_original_detail_shows_policy_and_actual_hp");
            current=current with {TargetHealth=1096};ui.ObserveMobileTumoDemo(owner,current);
            Check(_requests==beforeRequests && current.TargetHealthText.Contains("1096/1440") && !current.TargetHealthText.Contains("1249/1440"), "endurance_only_new_supplied_hp_updates_readout");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11027, "endurance_one_explicit_shortcut");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.TumoDefinitionId};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("屠魔") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "endurance_pending_not_rebound_by_next_selection");
            current=current with {Pending=false,CurrentMp=0};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && current.Reason.Contains("内力不足"), "endurance_low_actual_mp_never_casts");
            ui.ObserveMobileTumoDemo(new object(),current with {SourceKnown=false,TargetHealthPolicy=null,TargetKnown=false,TargetSelected=false,TargetHealth=null,TargetMaximumHealth=null});
            Check(!Field<MobileTumoDemoView>(ui,"_mobileTumoView").Ready && !Field<MobileTumoDemoView>(ui,"_mobileTumoView").ModeSummary.Contains("144×10"), "endurance_new_scope_revokes_policy_and_old_health");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "endurance_never_enables_six_skill_book");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "endurance_reset_prevents_stale_submit");
            Check(MobileTumoDemoView.ServerReason("blade_root_catalog18_requires_new_fresh_save",null,null,true).Contains("目录18独立新档"), "old_root_catalog_has_named_fresh_hint");
            // Third root is admitted only through the supplied confirmed catalog.
            // MP2 is a synthetic server descriptor here, not a client formula or grant.
            var zhanmo =WithReadyCooldown(combat with { SelectedDisplaySkillId=11036,CurrentMp=2 });
            Check(MobileTumoDemoView.NameOf(11036)=="斩魔刀法" && MobileTumoDemoView.IconOf(11036)=="UI_Skill:zhan_mo_dao_fa", "zhanmo_original_name_icon30045_not_tumo1038");
            Check(zhanmo.Ready && zhanmo.ManaCost==2 && zhanmo.CostText=="消耗内力2" && zhanmo.Selected is { SourceSkillId:24, DisplaySkillId:11036 }, "zhanmo_reads_confirmed_third_descriptor_mp2");
            Check(!(zhanmo with {CurrentMp=1}).Ready && (zhanmo with {CurrentMp=1}).Reason.Contains("需要2"), "zhanmo_actual_mp1_cannot_pay_mp2");
            Check(!(zhanmo with {SourceKnown=false}).Ready && (zhanmo with {SourceKnown=false}).Selected is null, "unconfirmed_third_definition_not_presented");
            Check((known with {SelectedDisplaySkillId=11036}).Selected is null && !(known with {SelectedDisplaySkillId=11036}).Ready, "old_demo_cannot_select_third_icon_by_id");
            Check((field with {SelectedDisplaySkillId=11036}).ManaCost==2 && (endurance with {SelectedDisplaySkillId=11036}).ManaCost==2, "field_and_endurance_read_same_third_descriptor_cost");
            Check((zhanmo with {SelectedDisplaySkillId=0}).Reason.Contains("服务器已确认") && !(zhanmo with {SelectedDisplaySkillId=0}).Reason.Contains("屠魔或无怖"), "root_selection_hint_not_fixed_to_two");
            owner=new object(); current=zhanmo with {SelectedDisplaySkillId=0}; ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(ui.ToggleMobileTumoDemo(), "zhanmo_opens_existing_K"); await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel"); beforeRequests=_requests;
            var zhanmoButton=Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11036");
            Check(panel.SourceNodeCount==3903 && zhanmoButton.IsVisibleInTree() && Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect1038") && Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11027"), "original_K_three_confirmed_rows_no_new_panel");
            var thirdPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),zhanmoButton);
            await Click(zhanmoButton,thirdPoint);
            Check(_selected==11036 && _requests==beforeRequests && current.SelectedDisplaySkillId==11036, "third_pointer_selection_is_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗内力2") && l.Text.Contains("当前内力")), "original_detail_displays_actual_third_cost_and_identity");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot"); icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture {Region: var zhanmoRect, Atlas: {} zhanmoAtlas} && zhanmoRect==new Rect2(1846,152,48,48) && zhanmoAtlas.GetWidth()==2048, "original_zhanmo30045_atlas_rect");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11036, "third_shortcut_sends_explicit_id_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,SelectedDisplaySkillId=11027}; ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("斩魔") && current.SelectedDisplaySkillId==11027 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_third_root_not_rebound_by_next_wubu_choice");
            owner=new object(); current=known; ui.ObserveMobileTumoDemo(owner,current); await Frames();
            Check(ui.ToggleMobileTumoDemo(), "return_demo_reopens_own_catalog"); await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(!Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11036") && Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect1038") && Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11027") && current.Details.Contains("不造成伤害"), "old_demo_retires_third_row_and_keeps_two_actions");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "third_root_never_enables_normal_six_skill_book");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "third_owner_reset_revokes_shortcut");
            // Fourth root remains a server-confirmed descriptor; MP5 below is
            // synthetic input, not a client grant, formula, or Lua execution.
            var ranmu=WithReadyCooldown(combat with {SelectedDisplaySkillId=11037,CurrentMp=5});
            Check(MobileTumoDemoView.NameOf(11037)=="燃木刀法" && MobileTumoDemoView.IconOf(11037)=="UI_Skill:ran_mu_dao_fa", "ranmu_original_name_icon30083");
            Check(ranmu.Ready && ranmu.ManaCost==5 && ranmu.CostText=="消耗内力5" && ranmu.Selected is { SourceSkillId:27, DisplaySkillId:11037 }, "ranmu_confirmed_fourth_descriptor_mp5");
            Check(!(ranmu with {CurrentMp=4}).Ready && (ranmu with {CurrentMp=4}).Reason.Contains("需要5"), "ranmu_actual_mp4_cannot_pay_mp5");
            Check(!(ranmu with {SourceKnown=false}).Ready && (ranmu with {SourceKnown=false}).Selected is null, "unconfirmed_fourth_definition_is_unknown");
            Check((known with {SelectedDisplaySkillId=11037}).Selected is null && !(known with {SelectedDisplaySkillId=11037}).Ready, "old_demo_cannot_admit_ranmu_by_id");
            Check((field with {SelectedDisplaySkillId=11037}).ManaCost==5 && (endurance with {SelectedDisplaySkillId=11037}).ManaCost==5, "field_endurance_read_fourth_cost_not_local_constant");
            Check(ranmu.SupportText.Contains("原施放声、施放和命中特效为空") && ranmu.Details.Contains("不执行子技能链") && !known.Details.Contains("燃木"), "ranmu_empty_source_effects_not_claimed_as_missing_or_replaced");
            owner=new object();current=ranmu with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "ranmu_uses_same_original_K");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");beforeRequests=_requests;
            var ranmuButton=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11037");
            Check(panel.SourceNodeCount==3903 && new[]{1038,11027,11036,11037}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)), "original_K_four_confirmed_rows");
            var fourthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),ranmuButton);
            await Click(ranmuButton,fourthPoint);
            Check(_selected==11037 && current.SelectedDisplaySkillId==11037 && _requests==beforeRequests, "fourth_real_scroll_and_pointer_selection_is_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗内力5") && l.Text.Contains("当前内力")) && Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("原施放声、施放和命中特效为空")), "original_ranmu_detail_reads_cost_and_source_boundary");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot");icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture {Region:var ranmuRect,Atlas:{} ranmuAtlas} && ranmuRect==new Rect2(568,352,48,48) && ranmuAtlas.GetWidth()==2048, "original_ranmu30083_atlas_rect");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11037, "fourth_shortcut_explicit_id_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,SelectedDisplaySkillId=11037};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("斩魔") && current.SelectedDisplaySkillId==11037 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "old_pending_zhanmo_not_rebound_to_selected_ranmu");
            current=current with {PendingDefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId,SelectedDisplaySkillId=1038};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("燃木") && current.SelectedDisplaySkillId==1038 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_ranmu_not_rebound_to_next_tumo");
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "return_demo_after_fourth_reopens_original_catalog");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(!Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11037"||b.Name=="MobileBladeActionSelect11036") && new[]{1038,11027}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)) && current.Details.Contains("不造成伤害"), "old_demo_retires_both_new_root_rows");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "fourth_root_never_enables_six_skill_book");
            ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "fourth_owner_reset_revokes_shortcut");
            // Fifth root: only a supplied confirmed server descriptor enables
            // the original row. This UI input does not execute GS Lua or grant MP.
            var fengmo=WithReadyCooldown(combat with {SelectedDisplaySkillId=11040,CurrentMp=3});
            Check(MobileTumoDemoView.NameOf(11040)=="封魔刀法" && MobileTumoDemoView.IconOf(11040)=="UI_Skill:feng_mo_gun_fa", "fengmo_original_name_icon30033_key_is_not_a_rename");
            Check(fengmo.Ready && fengmo.ManaCost==3 && fengmo.CostText=="消耗内力3" && fengmo.Selected is { SourceSkillId:25, DisplaySkillId:11040 }, "fengmo_confirmed_fifth_descriptor_mp3");
            Check(!(fengmo with {CurrentMp=2}).Ready && (fengmo with {CurrentMp=2}).Reason.Contains("需要3"), "fengmo_actual_mp2_cannot_pay_mp3");
            Check(!(fengmo with {SourceKnown=false}).Ready && (fengmo with {SourceKnown=false}).Selected is null, "unconfirmed_fifth_definition_is_unknown");
            Check((known with {SelectedDisplaySkillId=11040}).Selected is null && !(known with {SelectedDisplaySkillId=11040}).Ready, "old_demo_cannot_admit_fengmo_by_icon");
            Check((field with {SelectedDisplaySkillId=11040}).ManaCost==3 && (endurance with {SelectedDisplaySkillId=11040}).ManaCost==3, "field_endurance_read_fifth_cost_not_local_constant");
            Check(fengmo.SupportText.Contains("施放、命中特效的依赖未齐") && fengmo.Details.Contains("不执行子技能链") && !known.Details.Contains("封魔"), "fengmo_missing_mapping_not_a_replacement_or_full_original_claim");
            owner=new object();current=fengmo with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "fengmo_uses_same_original_K");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");beforeRequests=_requests;
            var fengmoButton=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11040");
            Check(panel.SourceNodeCount==3903 && new[]{1038,11027,11036,11037,11040}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)), "original_K_five_confirmed_rows");
            var fifthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),fengmoButton);
            await Click(fengmoButton,fifthPoint);
            Check(_selected==11040 && current.SelectedDisplaySkillId==11040 && _requests==beforeRequests, "fifth_real_scroll_and_clipped_pointer_selection_is_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗内力3") && l.Text.Contains("当前内力")) && Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("施放、命中特效的依赖未齐")), "original_fengmo_detail_reads_cost_and_source_boundary");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot");icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture {Region:var fengmoRect,Atlas:{} fengmoAtlas} && fengmoRect==new Rect2(760,1352,48,48) && fengmoAtlas.GetWidth()==2048, "original_fengmo30033_atlas_rect");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11040, "fifth_shortcut_explicit_id_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId,SelectedDisplaySkillId=11040};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("燃木") && current.SelectedDisplaySkillId==11040 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "old_pending_ranmu_not_rebound_to_selected_fengmo");
            current=current with {PendingDefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId,SelectedDisplaySkillId=1038};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("封魔") && current.SelectedDisplaySkillId==1038 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_fengmo_not_rebound_to_next_tumo");
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "return_demo_after_fifth_reopens_original_catalog");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(!Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11040"||b.Name=="MobileBladeActionSelect11037"||b.Name=="MobileBladeActionSelect11036") && new[]{1038,11027}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)) && current.Details.Contains("不造成伤害"), "old_demo_retires_three_new_root_rows");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "fifth_root_never_enables_six_skill_book");
            ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "fifth_owner_reset_revokes_shortcut");
            // Sixth root: supplied confirmed state, not local skill/MP admission.
            var wuchang=WithReadyCooldown(combat with {SelectedDisplaySkillId=11041,CurrentMp=6});
            Check(MobileTumoDemoView.NameOf(11041)=="无常刀法" && MobileTumoDemoView.IconOf(11041)=="UI_Skill:wu_chang_gun_fa", "wuchang_original_name_icon30047_key_not_renamed");
            Check(wuchang.Ready && wuchang.ManaCost==6 && wuchang.CostText=="消耗内力6" && wuchang.Selected is { SourceSkillId:28, DisplaySkillId:11041 }, "wuchang_confirmed_sixth_descriptor_mp6");
            Check(!(wuchang with {CurrentMp=5}).Ready && (wuchang with {CurrentMp=5}).Reason.Contains("需要6"), "wuchang_actual_mp5_cannot_pay_mp6");
            Check(!(wuchang with {SourceKnown=false}).Ready && (wuchang with {SourceKnown=false}).Selected is null, "unconfirmed_sixth_definition_is_unknown");
            Check((known with {SelectedDisplaySkillId=11041}).Selected is null && !(known with {SelectedDisplaySkillId=11041}).Ready, "old_demo_cannot_admit_wuchang_by_icon");
            Check((field with {SelectedDisplaySkillId=11041}).ManaCost==6 && (endurance with {SelectedDisplaySkillId=11041}).ManaCost==6, "field_endurance_read_sixth_cost_not_local_constant");
            Check(wuchang.Details.Contains("NEW单主根试验战斗") && wuchang.SupportText.Contains("施放、命中特效未齐") && wuchang.SupportText.Contains("击退与其他后续招式未接") && !known.Details.Contains("无常"), "wuchang_source_differences_and_missing_effects_are_explicit");
            Check(wuchang.WuchangFollowupKnown && wuchang.FollowupText.Contains("无常追加一次追击，耗蓝一次6") && wuchang.FollowupText.Contains("首击致死跳过") && !wuchang.Details.Contains("不执行子技能链"), "confirmed_next1910_is_one_continuation_with_single_parent_mp6");
            Check(!(wuchang with {SourceKnown=false}).WuchangFollowupKnown && (wuchang with {SourceKnown=false}).FollowupText.Length==0, "unknown_scope_withdraws_next1910_hint");
            var missingWuchangNext=combatDefinitions.Select(d=>d.SourceSkillId==28?d with {Followup=null}:d).ToArray();
            Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(missingWuchangNext) && !(wuchang with {Definitions=missingWuchangNext}).WuchangFollowupKnown && (wuchang with {Definitions=missingWuchangNext}).FollowupText.Contains("尚待服务器确认"), "same_wuchang_icon_without_followup_is_not_confirmation");
            var wrongWuchangNext=combatDefinitions.Select(d=>d.SourceSkillId==28?d with {Followup=MobileBladeRootCombatContract.WuchangFollowup with {DelayAcceptedCoreFrames=10}}:d).ToArray();
            Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(wrongWuchangNext) && !(wuchang with {Definitions=wrongWuchangNext}).WuchangFollowupKnown, "next1910_requires_exact_eleven_frame_confirmed_plan");
            var otherWuchangNext=combatDefinitions.Select(d=>d.SourceSkillId==28?d with {Followup=MobileBladeRootCombatContract.DamoFollowup}:d).ToArray();
            Check(!(wuchang with {Definitions=otherWuchangNext}).WuchangFollowupKnown && !wuchang.DamoFollowupKnown, "wuchang_never_borrows_damo_next172_confirmation");
            Check(!(known with {SelectedDisplaySkillId=11041}).WuchangFollowupKnown && (known with {SelectedDisplaySkillId=11041}).FollowupText.Length==0, "demo22_has_no_next1910_authority_or_hint");
            owner=new object();current=wuchang with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "wuchang_uses_same_original_K");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");beforeRequests=_requests;
            var wuchangButton=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11041");
            Check(panel.SourceNodeCount==3903 && new[]{1038,11027,11036,11037,11040,11041}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)), "original_K_six_confirmed_rows");
            var sixthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),wuchangButton);
            await Click(wuchangButton,sixthPoint);
            Check(_selected==11041 && current.SelectedDisplaySkillId==11041 && _requests==beforeRequests, "sixth_real_scroll_and_clipped_pointer_selection_is_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗内力6") && l.Text.Contains("当前内力")) && Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("击退与其他后续招式未接")) && Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("无常追加一次追击，耗蓝一次6")), "original_wuchang_detail_reads_cost_and_source_boundary");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot");icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture {Region:var wuchangRect,Atlas:{} wuchangAtlas} && wuchangRect==new Rect2(460,1426,48,48) && wuchangAtlas.GetWidth()==2048, "original_wuchang30047_atlas_rect");
            Check(slot.TooltipText.Contains("无常追加一次追击，耗蓝一次6") && slot.TooltipText.Contains("首击致死跳过") && slot.TooltipText.Contains("消耗内力6"), "real_wuchang_shortcut_shows_confirmed_next1910_and_mp6_once");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11041, "sixth_shortcut_explicit_id_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId,SelectedDisplaySkillId=11041};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("封魔") && current.SelectedDisplaySkillId==11041 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "old_pending_fengmo_not_rebound_to_selected_wuchang");
            current=current with {PendingDefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,SelectedDisplaySkillId=1038};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("无常") && current.SelectedDisplaySkillId==1038 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_wuchang_not_rebound_to_next_tumo");
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "return_demo_after_sixth_reopens_original_catalog");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(!Walk(panel).OfType<Button>().Any(b=>new[]{11036,11037,11040,11041}.Any(id=>b.Name=="MobileBladeActionSelect"+id)) && new[]{1038,11027}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)) && current.Details.Contains("不造成伤害"), "old_demo_retires_four_new_root_rows");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "sixth_root_never_enables_six_skill_book");
            ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "sixth_owner_reset_revokes_shortcut");
            // Seventh root: authoritative descriptor, never the mobile UI table's zero cost.
            var damo=WithReadyCooldown(combat with {SelectedDisplaySkillId=11038,CurrentMp=14});
            Check(MobileTumoDemoView.NameOf(11038)=="达摩武经" && MobileTumoDemoView.IconOf(11038)=="UI_Skill:da_mo_wu_jing", "damo_original_name_icon30096_not_renamed_as_dao_fa");
            Check(damo.Ready && damo.ManaCost==14 && damo.CostText=="消耗内力14" && damo.Selected is { SourceSkillId:31, DisplaySkillId:11038 }, "damo_confirmed_seventh_descriptor_mp14");
            Check(!(damo with {CurrentMp=13}).Ready && (damo with {CurrentMp=13}).Reason.Contains("需要14"), "damo_actual_mp13_cannot_pay_mp14");
            Check(!(damo with {SourceKnown=false}).Ready && (damo with {SourceKnown=false}).Selected is null, "unconfirmed_seventh_definition_is_unknown");
            Check((known with {SelectedDisplaySkillId=11038}).Selected is null && !(known with {SelectedDisplaySkillId=11038}).Ready, "old_demo_cannot_admit_damo_by_icon");
            Check((field with {SelectedDisplaySkillId=11038}).ManaCost==14 && (endurance with {SelectedDisplaySkillId=11038}).ManaCost==14, "field_endurance_read_seventh_cost_not_mobile_static_zero");
            Check(damo.Details.Contains("NEW单主根试验战斗") && damo.SupportText.Contains("施放特效未齐，原命中特效为空") && damo.FollowupText.Contains("眩晕和其他后续招式未接") && !known.Details.Contains("达摩"), "damo_confirmed_followup_keeps_remaining_scope_limits");
            Check(damo.DamoFollowupKnown && damo.FollowupText.Contains("达摩追加一次追击") && damo.FollowupText.Contains("首击致死则跳过") && damo.ManaCost==14, "confirmed_next172_is_one_continuation_and_no_extra_mana");
            Check(combatDefinitions.Length==13 && combatDefinitions.Count(d=>d.Followup is not null)==2 && !combatDefinitions.Any(d=>d.SourceSkillId is 172 or 1910), "next172_is_not_a_selectable_skill");
            Check(!(damo with {SourceKnown=false}).DamoFollowupKnown && (damo with {SourceKnown=false}).FollowupText.Length==0, "old_scope_cannot_keep_followup_claim");
            var missingFollowup=combatDefinitions.Select(d=>d.SourceSkillId==31?d with {Followup=null}:d).ToArray();
            var unconfirmedFollowup=damo with {Definitions=missingFollowup};
            Check(!MobileBladeRootCombatContract.IsCatalogShapeValid(missingFollowup) && !unconfirmedFollowup.DamoFollowupKnown && unconfirmedFollowup.FollowupText.Contains("尚待服务器确认"), "same_icon_without_followup_is_not_confirmation");
            var wrongFollowup=combatDefinitions.Select(d=>d.SourceSkillId==31?d with {Followup=MobileBladeRootCombatContract.DamoFollowup with {DelayAcceptedCoreFrames=17}}:d).ToArray();
            Check(!(damo with {Definitions=wrongFollowup}).DamoFollowupKnown && !MobileBladeRootCombatContract.IsCatalogShapeValid(wrongFollowup), "wrong_followup_policy_never_claims_ready_continuation");
            Check((known with {SelectedDisplaySkillId=11038}).FollowupText.Length==0 && !known.DamoFollowupKnown, "demo22_has_no_next172_authority_or_hint");
            owner=new object();current=damo with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "damo_uses_same_original_K");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");beforeRequests=_requests;
            var damoButton=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11038");
            Check(panel.SourceNodeCount==3903 && new[]{1038,11027,11036,11037,11040,11041,11038}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)), "original_K_seven_confirmed_rows");
            var seventhPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),damoButton);
            await Click(damoButton,seventhPoint);
            Check(_selected==11038 && current.SelectedDisplaySkillId==11038 && _requests==beforeRequests, "seventh_real_scroll_and_clipped_pointer_selection_is_not_attack");
            Check(Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗内力14") && l.Text.Contains("当前内力")) && Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("达摩追加一次追击") && l.Text.Contains("首击致死则跳过")), "original_damo_detail_reads_cost_and_source_boundary");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot");icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture {Region:var damoRect,Atlas:{} damoAtlas} && damoRect==new Rect2(768,802,48,48) && damoAtlas.GetWidth()==2048, "original_damo30096_atlas_rect");
            Check(slot.TooltipText.Contains("达摩追加一次追击") && slot.TooltipText.Contains("消耗内力14") && slot.TooltipText.Contains("眩晕和其他后续招式未接"), "real_damo_shortcut_hint_uses_confirmed_followup_and_mp14");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11038, "seventh_shortcut_explicit_id_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,SelectedDisplaySkillId=11038};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("无常") && current.SelectedDisplaySkillId==11038 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "old_pending_wuchang_not_rebound_to_selected_damo");
            current=current with {PendingDefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,SelectedDisplaySkillId=1038};ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("达摩武经") && current.SelectedDisplaySkillId==1038 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "pending_damo_not_rebound_to_next_tumo");
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "return_demo_after_seventh_reopens_original_catalog");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            Check(!Walk(panel).OfType<Button>().Any(b=>new[]{11036,11037,11040,11041,11038,11069,11070,11072,11073,11075,11046}.Any(id=>b.Name=="MobileBladeActionSelect"+id)) && new[]{1038,11027}.All(id=>Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect"+id)) && current.Details.Contains("不造成伤害"), "old_demo_retires_five_new_root_rows");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "seventh_root_never_enables_normal_six_skill_book");
            ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "seventh_owner_reset_revokes_shortcut");
            // NEW fresh-granted passive stays outside the seven active rows.
            // Current values deliberately differ from maxima and survive K reads.
            var passive=damo with {SelectedDisplaySkillId=0,DachengPassive=MobileDachengPassiveContract.Grant,
                CurrentHp=100,CurrentMaxHp=105,CurrentMp=100,CurrentMaxMp=110,Pending=false,PendingDefinitionId=""};
            Check(passive.DachengPassiveKnown && passive.DachengPassiveText.Contains("大乘如来心法1级：NEW授予已启用") && passive.HeroResourceText=="生命100/105；内力100/110", "dacheng_exact_grant_and_actual_current_resources");
            Check(!(passive with {SourceKnown=false}).DachengPassiveKnown && (passive with {SourceKnown=false}).DachengPassiveText.Contains("等待服务器授予确认"), "unknown_catalog_cannot_keep_passive_grant");
            Check(!(passive with {DachengPassive=null}).DachengPassiveKnown && (passive with {DachengPassive=null}).DachengPassiveText.Contains("等待服务器授予确认"), "missing_passive_never_inferred_from_105_110");
            Check(!(passive with {DachengPassive=MobileDachengPassiveContract.Grant with {Revision=1}}).DachengPassiveKnown &&
                !(passive with {DachengPassive=MobileDachengPassiveContract.Grant with {Active=false}}).DachengPassiveKnown, "passive_revision_and_active_are_exact");
            Check(!(passive with {DachengPassive=MobileDachengPassiveContract.Grant with {MaxHp=106}}).DachengPassiveKnown &&
                !(passive with {DachengPassive=MobileDachengPassiveContract.Grant with {DisplaySkillId=11038}}).DachengPassiveKnown, "passive_policy_totals_and_source_identity_are_exact");
            var coldPassive=passive with {CurrentHp=73,CurrentMp=86};
            Check(coldPassive.HeroResourceText=="生命73/105；内力86/110" && coldPassive.DachengPassiveKnown, "cold_projection_preserves_actual_spent_resources");
            Check((passive with {CurrentHp=null,CurrentMaxMp=null}).HeroResourceText=="生命未知；内力未知", "unknown_resources_are_not_zero_or_grant_totals");
            Check((passive with {CurrentMaxHp=100,CurrentMaxMp=100}).DachengPassiveText.Contains("生命100/100；内力100/100（上限待同步）"), "grant_does_not_replace_unsynchronized_actual_maxima");
            Check((passive with {CurrentHp=106,CurrentMp=-1}).HeroResourceText=="生命状态异常：106/105；内力状态异常：-1/110", "invalid_resource_range_not_silently_clamped");
            Check((known with {DachengPassive=MobileDachengPassiveContract.Grant,CurrentHp=100,CurrentMaxHp=105,CurrentMaxMp=110}).DachengPassiveText.Length==0 && !known.DachengPassiveKnown, "demo22_has_no_passive_authority_or_hint");
            Check(!passive.Ready && (passive with {SelectedDisplaySkillId=11038}).Ready &&
                !(passive with {SelectedDisplaySkillId=11038,WeaponEligible=false}).Ready, "passive_does_not_select_or_bypass_weapon_gate");
            owner=new object();current=coldPassive;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "passive_uses_original_K_without_extra_panel");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");basic=panel.Object("$jiBenPage?")!;
            var passiveLabel=SourcePrefabView.ChildComponent<Label>(basic,"$UpdataNeed")!;
            GD.Print($"DACHENG_UI_STATUS rect={passiveLabel.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,passiveLabel.Size)} viewport={GetViewport().GetVisibleRect()} visible={passiveLabel.IsVisibleInTree()} lines={passiveLabel.GetLineCount()} text={passiveLabel.Text.Replace("\n"," | ")}");
            Check(passiveLabel.Text==coldPassive.DachengPassiveText && passiveLabel.IsVisibleInTree() &&
                panel.SourceNodeCount==3903, "original_status_label_shows_confirmed_grant_and_actual_73_86");
            Check(!Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11045") &&
                Walk(panel).OfType<Button>().Count(b=>b.Name.ToString().StartsWith("MobileBladeActionSelect"))==13 &&
                _requests==beforeRequests+1, "passive_creates_no_fourteenth_action_or_automatic_cast");
            current=current with {CurrentHp=72,CurrentMp=85};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(passiveLabel.Text.Contains("生命72/105；内力85/110") && current.CurrentHp==72 && current.CurrentMp==85,
                "open_K_tracks_actual_updates_without_refill");
            current=current with {DachengPassive=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(passiveLabel.Text.Contains("等待服务器授予确认") && !passiveLabel.Text.Contains("授予已启用"), "unknown_new_state_withdraws_old_passive_label");
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "demo22_reopens_after_passive_owner_retires");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$UpdataNeed")!.Text=="不学习、不升级、不写正常六技快捷排列。" &&
                !Walk(panel).OfType<Button>().Any(b=>b.Name=="MobileBladeActionSelect11045"), "demo22_original_status_and_two_action_boundary_remain");
            ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "passive_owner_reset_cannot_submit_old_action");
            Check(combatDefinitions.Select(d=>d.Cooldown!.DurationMs).SequenceEqual(new[]{1500,5000,2000,4000,3000,8000,6500,2000,2500,3000,3500,4000,4500}) &&
                definitions.All(d=>d.Cooldown is null), "thirteen_server_cooldowns_and_unchanged_demo_catalog");
            var cooling=combat with {Cooldown=new(true,true,750,1500),CanSubmit=false};
            Check(!cooling.Ready && cooling.CooldownText.Contains("0.8秒") && cooling.CooldownText.Contains("NEW 1.5秒"), "selected_cooldown_reads_snapshot_and_server_policy");
            Check(!(cooling with {Cooldown=default}).Ready && (cooling with {Cooldown=default}).CooldownText.Contains("待服务器同步"), "missing_cooldown_is_not_ready_or_zero");
            Check(!(cooling with {Cooldown=new(true,false,0,1500),CanSubmit=true}).Ready &&
                (cooling with {Cooldown=new(true,false,0,1500)}).CooldownText.Contains("时钟待同步"), "clock_invalid_never_grants_even_at_zero");
            Check(!(cooling with {Cooldown=new(true,true,0,5000),CanSubmit=true}).CooldownKnown &&
                !(cooling with {Cooldown=new(true,true,0,5000),CanSubmit=true}).Ready, "other_definition_duration_cannot_grant_selected_skill");
            Check((cooling with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId}).Reason.Contains("无常"), "pending_definition_precedes_cooldown_countdown");
            Check(!(cooling with {Cooldown=new(true,true,0,1500)}).Ready &&
                (cooling with {Cooldown=new(true,true,0,1500)}).CooldownText.Contains("仍由服务器确认"), "local_countdown_zero_does_not_bypass_can_submit");
            Check(known.Ready && (known with {Cooldown=new(true,false,5000,5000)}).Ready && known.CooldownText.Length==0, "demo22_has_no_new_cooldown_gate_or_label");
            int beforeCooldownRequests=_requests;
            owner=new object();current=cooling;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            var cdSlot=Field<Control>(ui,"_mobileTumoSlot");
            var cdImage=SourcePrefabView.ChildComponent<SourcePrefabImage>(cdSlot,"$SpellCD")!;
            var cdText=SourcePrefabView.ChildComponent<Label>(cdSlot,"$CDTime")!;
            Check(cdImage.IsVisibleInTree() && Math.Abs(cdImage.Fill-.5f)<.001f && cdText.Text=="0.8" && cdSlot.TooltipText.Contains("独立冷却"), "original_hud_mask_and_time_show_current_snapshot");
            await Click(Walk(cdSlot).OfType<Button>().First(button=>!button.Disabled));
            Check(_requests==beforeCooldownRequests && ui.HandleMobileTumoDemoShortcut() && _requests==beforeCooldownRequests, "cooling_pointer_and_key_do_not_send_or_queue");
            controlledCooldowns=new() {{1038,new(true,true,750,1500)},{11027,new(true,true,0,5000)}};
            Check(ui.ToggleMobileTumoDemo(), "cooldown_keeps_existing_K_selection_available");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            wubu=Walk(panel).OfType<Button>().First(button=>button.Name=="MobileBladeActionSelect11027");
            tumo=Walk(panel).OfType<Button>().First(button=>button.Name=="MobileBladeActionSelect1038");
            await Click(wubu);
            Check(current.SelectedDisplaySkillId==11027 && current.CooldownText.Contains("NEW 5.0秒") && current.Cooldown.RemainingMs==0 && _requests==beforeCooldownRequests, "K_switch_reads_other_independent_deadline_without_cast");
            await Click(tumo);
            Check(current.SelectedDisplaySkillId==1038 && current.Cooldown.RemainingMs==750 &&
                Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("约剩0.8秒")), "K_switch_back_preserves_selected_cooldown_projection");
            ui.CloseMobileTumoDemo();current=current with {Cooldown=new(true,true,0,1500),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            GD.Print($"BLADE_UI_CD_EXPIRED slotVisible={cdSlot.IsVisibleInTree()} wrapperVisible={SourcePrefabView.ChildNamed(cdSlot,"$SpellCD")!.Visible} graphicVisible={cdImage.Visible} graphicInTree={cdImage.IsVisibleInTree()} text={cdText.Text} requests={_requests} before={beforeCooldownRequests}");
            Check(!SourcePrefabView.ChildNamed(cdSlot,"$SpellCD")!.Visible && !cdImage.IsVisibleInTree() && cdText.Text=="" && _requests==beforeCooldownRequests && ui.HandleMobileTumoDemoShortcut() && _requests==beforeCooldownRequests, "expired_display_neither_auto_casts_nor_overrides_server_gate");
            current=current with {CanSubmit=true};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(_requests==beforeCooldownRequests && ui.HandleMobileTumoDemoShortcut() && _requests==beforeCooldownRequests+1 && _sent==1038, "confirmed_ready_still_requires_one_explicit_input");
            current=current with {Cooldown=new(true,false,0,1500),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(cdText.Text=="?" && !SourcePrefabView.ChildNamed(cdSlot,"$SpellCD")!.Visible && !cdImage.IsVisibleInTree() && cdSlot.TooltipText.Contains("时钟待同步") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeCooldownRequests+1, "clock_invalid_hud_shows_unknown_and_blocks_input");
            controlledCooldowns=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeCooldownRequests+1, "retirement_clears_cooldown_hud_and_old_input");
            // Catalog13: original35 selected with a confirmed source1005 instance,
            // independent Gas, and the same actual K/shortcut controls.
            var luohan=WithReadyCooldown(combat with {SelectedDisplaySkillId=11069,CurrentMp=0});
            Check(MobileTumoDemoView.NameOf(11069)=="罗汉拳" && MobileTumoDemoView.IconOf(11069)=="UI_Skill:luo_han_quan", "luohan_original_name_and_icon30089");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && luohan.Selected is {SourceSkillId:35,ManaCost:0,Requirement.CostKind:"gas",Requirement.Amount:1,Requirement.WeaponType:1005}, "eighth_confirmed_requirement_is_real1005_gas1");
            Check(luohan.Ready && luohan.CostText=="消耗Gas1" && !luohan.CostText.Contains("内力0") && luohan.GasText.Contains("10/10"), "gas_cost_is_visible_and_zero_mp_is_not_free");
            Check(!(luohan with {Gas=null}).Ready && (luohan with {Gas=null}).Reason.Contains("Gas未知"), "unknown_gas_never_inferred_from_mp");
            Check(!(luohan with {Gas=luohan.Gas! with {Current=0}}).Ready && (luohan with {Gas=luohan.Gas! with {Current=0}}).Reason.Contains("Gas不足"), "gas_zero_blocks_even_with_other_qualification");
            Check((luohan with {Gas=luohan.Gas! with {Current=1,Revision=9}}).Ready &&
                !(luohan with {Gas=luohan.Gas! with {Maximum=11}}).GasKnown && !(luohan with {Gas=luohan.Gas! with {Revision=0}}).GasKnown, "one_remaining_gas_valid_but_wrong_policy_or_revision_unknown");
            var dagger=new MobileTumoWeaponState {Known=true,Approved=true,Type=1001,BagSlot=-1};
            var glove=dagger with {Type=1005};
            Check(!MobileLuohanRootContract.MatchesEquipment(luohan.Selected,dagger) && MobileLuohanRootContract.MatchesEquipment(luohan.Selected,glove) &&
                !MobileLuohanRootContract.MatchesEquipment(luohan.Selected,glove with {Approved=false}), "type_only_or_true_blade_does_not_qualify_luohan");
            Check(!MobileLuohanRootContract.MatchesEquipment(combat.Selected,glove) && MobileLuohanRootContract.MatchesEquipment(combat.Selected,dagger), "old_seven_still_require_confirmed_true_blade");
            Check(luohan.WeaponRequirementText.Contains("飞鱼手") && luohan.WeaponRequirementText.Contains("按I卸下当前武器") && combat.WeaponRequirementText.Contains("真实戒刀"), "selected_requirement_explains_manual_inventory_swap");
            Check(luohan.SupportText.Contains("一次主击") && luohan.SupportText.Contains("177/178后续未接") && !luohan.SupportText.Contains("已学习"), "new_single_root_does_not_claim_old_learning_or_fetter_chain");
            Check(MobileTumoDemoView.ServerReason("blade_root_gas_insufficient",null,null,true).Contains("Gas不足") && MobileTumoDemoView.ServerReason("blade_root_definition_weapon_required",null,null,true).Contains("手动换装") && MobileTumoDemoView.ServerReason(null,"weapon_required",null,true).Contains("戒刀、飞鱼手或锡杖") && !MobileTumoDemoView.ServerReason(null,"weapon_required",null).Contains("飞鱼手"), "real_resource_and_weapon_rejection_guidance");
            Check((known with {SelectedDisplaySkillId=11069,Gas=luohan.Gas}).Selected is null && (known with {Gas=luohan.Gas}).GasText.Length==0, "demo22_rejects_luohan_and_has_no_gas_display");
            beforeRequests=_requests;controlledWeapon=dagger;owner=new object();current=luohan with {SelectedDisplaySkillId=0,WeaponEligible=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "luohan_uses_existing_K_and_no_new_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var luohanButton=Walk(panel).OfType<Button>().Single(b=>b.Name=="MobileBladeActionSelect11069");
            var eighthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),luohanButton);await Click(luohanButton,eighthPoint);
            Check(_selected==11069 && current.SelectedDisplaySkillId==11069 && !current.Ready && _requests==beforeRequests, "eighth_real_scroll_selection_keeps_blade_ineligible_and_no_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("飞鱼手") &&
                Walk(panel).OfType<RichTextLabel>().Any(l=>l.Text.Contains("消耗Gas1")) && SourcePrefabView.ChildComponent<Label>(basic,"$UpdataNeed")!.Text.Contains("当前Gas：10/10"), "original_K_shows_glove_gas_cost_and_authoritative_balance");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests, "true_blade_cannot_submit_glove_skill_by_shortcut");
            controlledWeapon=glove;current=current with {WeaponEligible=MobileLuohanRootContract.MatchesEquipment(current.Selected,controlledWeapon)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            slot=Field<Control>(ui,"_mobileTumoSlot");icon=SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(current.Ready && icon?.Texture is AtlasTexture && slot.TooltipText.Contains("消耗Gas1") && slot.TooltipText.Contains("当前Gas：10/10") && _requests==beforeRequests, "confirmed_inventory_swap_updates_existing_shortcut_without_cast");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11069, "luohan_shortcut_submits_explicit_display_once");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,Gas=current.Gas! with {Current=9,Revision=2}};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_luohan_keeps_local_next_selection_available");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            tumo=Walk(panel).OfType<Button>().First(button=>button.Name=="MobileBladeActionSelect1038");var firstPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),tumo);await Click(tumo,firstPoint);
            Check(current.SelectedDisplaySkillId==1038 && current.Reason.Contains("罗汉拳") && current.Gas!.Current==9 && _requests==beforeRequests+1, "pending_luohan_frozen_while_selecting_blade_and_no_gas_refill");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",CurrentMp=1};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Reason.Contains("真实戒刀") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "glove_does_not_unlock_old_blade_by_K_selection");
            controlledWeapon=dagger;current=current with {WeaponEligible=MobileLuohanRootContract.MatchesEquipment(current.Selected,controlledWeapon)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.Gas!.Current==9 && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+2 && _sent==1038, "confirmed_swap_back_restores_blade_without_gas_mutation");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.GasText.Contains("未知") && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("当前Gas：9/10"), "unknown_scope_clears_old_gas_and_skill_authority");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+2, "eighth_owner_retirement_revokes_input");
            // Catalog14 adds36 under the same real1005/Gas contract; no new control.
            var jiaye=WithReadyCooldown(combat with {SelectedDisplaySkillId=11070,CurrentMp=0});
            Check(MobileTumoDemoView.NameOf(11070)=="迦叶腿" && MobileTumoDemoView.IconOf(11070)=="UI_Skill:jia_ye_tui", "jiaye_original_name_icon30098");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && jiaye.Selected is {SourceSkillId:36,ManaCost:0,Requirement.WeaponType:1005,Requirement.CostKind:"gas",Requirement.Amount:1}, "ninth_confirmed_requirement_keeps_real1005_gas1");
            Check(jiaye.Ready && jiaye.CostText=="消耗Gas1" && jiaye.GasText.Contains("10/10") && !jiaye.CostText.Contains("内力0"), "jiaye_gas_cost_not_free_or_mp");
            Check(jiaye.Cooldown.DurationMs==2500 && luohan.Cooldown.DurationMs==2000 && jiaye.Selected!.NormalStopMilliseconds==1000, "jiaye_has_its_own_confirmed_cooldown_and_stop");
            Check(!(jiaye with {Gas=jiaye.Gas! with {Current=0}}).Ready && !(jiaye with {Gas=null}).Ready && jiaye.SupportText.Contains("179/180后续未接") && jiaye.SupportText.Contains("一次主击"), "jiaye_gas_unknown_or_empty_denies_and_followups_not_claimed");
            Check(!MobileLuohanRootContract.MatchesEquipment(jiaye.Selected,dagger) && MobileLuohanRootContract.MatchesEquipment(jiaye.Selected,glove), "jiaye_requires_confirmed_glove_not_blade");
            Check((known with {SelectedDisplaySkillId=11070}).Selected is null && !(known with {SelectedDisplaySkillId=11070}).Ready, "demo22_stays_two_without_jiaye");
            beforeRequests=_requests;controlledWeapon=glove;owner=new object();current=jiaye with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "jiaye_uses_same_K_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var jiayeButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11070");
            var ninthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),jiayeButton);await Click(jiayeButton,ninthPoint);
            Check(_selected==11070 && current.SelectedDisplaySkillId==11070 && current.Ready && _requests==beforeRequests, "ninth_actual_scroll_clip_selection_is_not_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellName")!.Text=="迦叶腿" && SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("飞鱼手") && Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("消耗Gas1")), "original_K_renders_jiaye_real_requirement_and_cost");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();slot=Field<Control>(ui,"_mobileTumoSlot");
            Check(slot.TooltipText.Contains("迦叶腿") && slot.TooltipText.Contains("当前Gas：10/10") && slot.TooltipText.Contains("NEW 2.5秒") && _requests==beforeRequests, "original_shortcut_shows_jiaye_gas_and_cd_without_cast");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11070, "jiaye_only_explicit_shortcut_submits_display11070");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.JiayeDefinitionId,Gas=current.Gas! with {Current=9,Revision=2}};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_jiaye_permits_next_local_selection");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            luohanButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11069");
            var previousPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),luohanButton);await Click(luohanButton,previousPoint);
            Check(current.SelectedDisplaySkillId==11069 && current.Reason.Contains("迦叶腿") && current.PendingDefinitionId==MobileBladeRootCombatContract.JiayeDefinitionId && current.Gas!.Current==9 && _requests==beforeRequests+1, "jiaye_pending_frozen_when_selecting_other_gas_skill");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",Cooldown=new(true,true,0,2000)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.CostText=="消耗Gas1" && _requests==beforeRequests+1, "same_glove_allows_luohan_without_auto_attack_or_refill");
            current=current with {SelectedDisplaySkillId=11070,Cooldown=new(true,true,500,2500),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.CooldownText.Contains("约剩0.5秒") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "jiaye_selected_cd_denies_without_queue");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Selected is null && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("当前Gas：9/10"), "jiaye_scope_loss_clears_previous_cost_authority");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "jiaye_owner_reset_revokes_old_input");
            // Catalog15:38 shares real1005, with a separately confirmed Gas2 cost.
            var weituo=WithReadyCooldown(combat with {SelectedDisplaySkillId=11072,CurrentMp=0});
            Check(MobileTumoDemoView.NameOf(11072)=="韦陀拳" && MobileTumoDemoView.IconOf(11072)=="UI_Skill:wei_tuo_quan", "weituo_original_name_icon30105");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && weituo.Selected is {SourceSkillId:38,ManaCost:0,Requirement.WeaponType:1005,Requirement.CostKind:"gas",Requirement.Amount:2}, "tenth_confirmed_requirement_is_real1005_gas2");
            Check(weituo.Ready && weituo.CostText=="消耗Gas2" && weituo.GasText.Contains("10/10") && !weituo.CostText.Contains("内力0"), "weituo_actual_gas2_not_free_or_mp");
            Check(!(weituo with {Gas=weituo.Gas! with {Current=1}}).Ready && (weituo with {Gas=weituo.Gas! with {Current=2}}).Ready && !(weituo with {Gas=null}).Ready, "weituo_requires_two_confirmed_gas_not_one");
            Check(weituo.Cooldown.DurationMs==3000 && jiaye.Cooldown.DurationMs==2500 && weituo.Selected!.NormalStopMilliseconds==1000, "weituo_has_separate_confirmed_cd_and_stop");
            Check(weituo.SupportText.Contains("起手") && weituo.SupportText.Contains("182/183后续未接") && !MobileLuohanRootContract.MatchesEquipment(weituo.Selected,dagger) && MobileLuohanRootContract.MatchesEquipment(weituo.Selected,glove), "weituo_keeps_glove_gate_and_missing_followup_boundary");
            Check((known with {SelectedDisplaySkillId=11072}).Selected is null && !(known with {SelectedDisplaySkillId=11072}).Ready, "demo22_stays_two_without_weituo");
            beforeRequests=_requests;controlledWeapon=glove;owner=new object();current=weituo with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "weituo_reuses_existing_K_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var weituoButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11072");
            var tenthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),weituoButton);await Click(weituoButton,tenthPoint);
            Check(_selected==11072 && current.SelectedDisplaySkillId==11072 && current.Ready && _requests==beforeRequests, "tenth_actual_scroll_clip_selection_is_not_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellName")!.Text=="韦陀拳" && SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("飞鱼手") && Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("消耗Gas2")), "original_K_shows_weituo_glove_and_actual_two_gas");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();slot=Field<Control>(ui,"_mobileTumoSlot");
            Check(slot.TooltipText.Contains("韦陀拳") && slot.TooltipText.Contains("消耗Gas2") && slot.TooltipText.Contains("NEW 3.0秒") && _requests==beforeRequests, "original_shortcut_shows_weituo_without_cast");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11072, "weituo_only_explicit_shortcut_submits_display11072");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.WeituoDefinitionId,Gas=current.Gas! with {Current=8,Revision=2}};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_weituo_permits_next_local_selection");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            jiayeButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11070");var previousGasPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),jiayeButton);await Click(jiayeButton,previousGasPoint);
            Check(current.SelectedDisplaySkillId==11070 && current.Reason.Contains("韦陀拳") && current.PendingDefinitionId==MobileBladeRootCombatContract.WeituoDefinitionId && current.Gas!.Current==8 && _requests==beforeRequests+1, "weituo_pending_gas2_frozen_when_selecting_gas1_skill");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",Cooldown=new(true,true,0,2500)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.CostText=="消耗Gas1" && current.Gas!.Current==8 && _requests==beforeRequests+1, "same_glove_next_skill_uses_own_cost_without_refill");
            current=current with {SelectedDisplaySkillId=11072,Cooldown=new(true,true,500,3000),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.CooldownText.Contains("约剩0.5秒") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "weituo_own_cd_denies_without_queue");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Selected is null && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("当前Gas：8/10"), "weituo_scope_loss_clears_old_resource_authority");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "weituo_owner_reset_revokes_old_input");
            // Catalog16:39 keeps its own definition/CD even though38 has the same Gas2 cost.
            var wenshu=WithReadyCooldown(combat with {SelectedDisplaySkillId=11073,CurrentMp=0});
            Check(MobileTumoDemoView.NameOf(11073)=="文殊出云腿" && MobileTumoDemoView.IconOf(11073)=="UI_Skill:wen_shu_chu_yun_tui", "wenshu_original_name_icon30043");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && wenshu.Selected is {SourceSkillId:39,ManaCost:0,Requirement.WeaponType:1005,Requirement.CostKind:"gas",Requirement.Amount:2}, "eleventh_confirmed_requirement_is_real1005_gas2");
            Check(wenshu.Ready && wenshu.CostText=="消耗Gas2" && wenshu.GasText.Contains("10/10") && !wenshu.CostText.Contains("内力0"), "wenshu_actual_gas2_not_free_or_mp");
            Check(!(wenshu with {Gas=wenshu.Gas! with {Current=1}}).Ready && (wenshu with {Gas=wenshu.Gas! with {Current=2}}).Ready && !(wenshu with {Gas=null}).Ready, "wenshu_requires_two_confirmed_gas");
            Check(wenshu.Cooldown.DurationMs==3500 && weituo.Cooldown.DurationMs==3000 && wenshu.Selected!.NormalStopMilliseconds==1000, "wenshu_own_confirmed_cd_not_copied_from_weituo");
            Check(wenshu.SupportText.Contains("原起手和施放特效为空") && wenshu.SupportText.Contains("184/185未接") && !MobileLuohanRootContract.MatchesEquipment(wenshu.Selected,dagger) && MobileLuohanRootContract.MatchesEquipment(wenshu.Selected,glove), "wenshu_keeps_glove_gate_and_source_missing_followups");
            Check((known with {SelectedDisplaySkillId=11073}).Selected is null && !(known with {SelectedDisplaySkillId=11073}).Ready, "demo22_stays_two_without_wenshu");
            beforeRequests=_requests;controlledWeapon=glove;owner=new object();current=wenshu with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "wenshu_reuses_existing_K_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var wenshuButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11073");
            var eleventhPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),wenshuButton);await Click(wenshuButton,eleventhPoint);
            Check(_selected==11073 && current.SelectedDisplaySkillId==11073 && current.Ready && _requests==beforeRequests, "eleventh_actual_scroll_clip_selection_is_not_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellName")!.Text=="文殊出云腿" && SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("飞鱼手") && Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("消耗Gas2")), "original_K_shows_wenshu_glove_and_actual_gas_cost");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();slot=Field<Control>(ui,"_mobileTumoSlot");
            Check(slot.TooltipText.Contains("文殊出云腿") && slot.TooltipText.Contains("消耗Gas2") && slot.TooltipText.Contains("NEW 3.5秒") && _requests==beforeRequests, "original_shortcut_shows_wenshu_without_cast");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11073, "wenshu_only_explicit_shortcut_submits_display11073");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.WenshuDefinitionId,Gas=current.Gas! with {Current=8,Revision=2}};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_wenshu_permits_next_local_selection");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            weituoButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11072");var previousSameCostPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),weituoButton);await Click(weituoButton,previousSameCostPoint);
            Check(current.SelectedDisplaySkillId==11072 && current.Reason.Contains("文殊出云腿") && current.PendingDefinitionId==MobileBladeRootCombatContract.WenshuDefinitionId && current.Gas!.Current==8 && _requests==beforeRequests+1, "wenshu_pending_definition_frozen_when_selecting_same_cost_weituo");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",Cooldown=new(true,true,0,3000)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.CostText=="消耗Gas2" && current.Cooldown.DurationMs==3000 && current.Gas!.Current==8 && _requests==beforeRequests+1, "same_glove_same_cost_next_skill_keeps_own_cd_without_refill");
            current=current with {SelectedDisplaySkillId=11073,Cooldown=new(true,true,500,3500),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.CooldownText.Contains("约剩0.5秒") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "wenshu_own_cd_denies_without_queue");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Selected is null && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("当前Gas：8/10"), "wenshu_scope_loss_clears_old_resource_authority");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "wenshu_owner_reset_revokes_old_input");
            // Catalog17:41 is NEW direct selection; native Former38/window is not inherited.
            var daxumi=WithReadyCooldown(combat with {SelectedDisplaySkillId=11075,CurrentMp=0});
            Check(MobileTumoDemoView.NameOf(11075)=="大须弥掌" && MobileTumoDemoView.IconOf(11075)=="UI_Skill:da_xu_mi_zhang", "daxumi_original_name_icon30031");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && daxumi.Selected is {SourceSkillId:41,ManaCost:0,Requirement.WeaponType:1005,Requirement.CostKind:"gas",Requirement.Amount:2}, "twelfth_confirmed_requirement_is_real1005_gas2");
            Check(daxumi.Ready && daxumi.CostText=="消耗Gas2" && daxumi.GasText.Contains("10/10") && !daxumi.CostText.Contains("内力0"), "daxumi_actual_gas2_not_free_or_mp");
            Check(!(daxumi with {Gas=daxumi.Gas! with {Current=1}}).Ready && (daxumi with {Gas=daxumi.Gas! with {Current=2}}).Ready && !(daxumi with {Gas=null}).Ready, "daxumi_requires_two_confirmed_gas");
            Check(daxumi.Cooldown.DurationMs==4000 && wenshu.Cooldown.DurationMs==3500 && daxumi.Selected is {ChannelMilliseconds:433,CastMilliseconds:266,NormalStopMilliseconds:1000}, "daxumi_own_confirmed_cd_not_copied_from_wenshu");
            Check(daxumi.SupportText.Contains("NEW直选主击") && daxumi.SupportText.Contains("原起手和命中特效为空") && daxumi.SupportText.Contains("186/187未接") && !MobileLuohanRootContract.MatchesEquipment(daxumi.Selected,dagger) && MobileLuohanRootContract.MatchesEquipment(daxumi.Selected,glove), "daxumi_keeps_glove_gate_and_source_missing_followups");
            Check((known with {SelectedDisplaySkillId=11075}).Selected is null && !(known with {SelectedDisplaySkillId=11075}).Ready, "demo22_stays_two_without_daxumi");
            beforeRequests=_requests;controlledWeapon=glove;owner=new object();current=daxumi with {SelectedDisplaySkillId=0};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "daxumi_reuses_existing_K_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var daxumiButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11075");
            var twelfthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),daxumiButton);await Click(daxumiButton,twelfthPoint);
            Check(_selected==11075 && current.SelectedDisplaySkillId==11075 && current.Ready && _requests==beforeRequests, "twelfth_actual_scroll_clip_selection_is_not_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellName")!.Text=="大须弥掌" && SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("飞鱼手") && Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("消耗Gas2")), "original_K_shows_daxumi_glove_and_actual_gas_cost");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();slot=Field<Control>(ui,"_mobileTumoSlot");
            Check(slot.TooltipText.Contains("大须弥掌") && slot.TooltipText.Contains("消耗Gas2") && slot.TooltipText.Contains("NEW 4.0秒") && _requests==beforeRequests, "original_shortcut_shows_daxumi_without_cast");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11075, "daxumi_only_explicit_shortcut_submits_display11075");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.DaxumiDefinitionId,Gas=current.Gas! with {Current=8,Revision=2}};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_daxumi_permits_next_local_selection");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            wenshuButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11073");var previousWenshuPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),wenshuButton);await Click(wenshuButton,previousWenshuPoint);
            Check(current.SelectedDisplaySkillId==11073 && current.Reason.Contains("大须弥掌") && current.PendingDefinitionId==MobileBladeRootCombatContract.DaxumiDefinitionId && current.Gas!.Current==8 && _requests==beforeRequests+1, "daxumi_pending_definition_frozen_when_selecting_same_cost_wenshu");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",Cooldown=new(true,true,0,3500)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.CostText=="消耗Gas2" && current.Cooldown.DurationMs==3500 && current.Gas!.Current==8 && _requests==beforeRequests+1, "same_glove_same_cost_next_skill_keeps_own_cd_without_refill");
            current=current with {SelectedDisplaySkillId=11075,Cooldown=new(true,true,500,4000),CanSubmit=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.CooldownText.Contains("约剩0.5秒") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "daxumi_own_cd_denies_without_queue");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Selected is null && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("当前Gas：8/10"), "daxumi_scope_loss_clears_old_resource_authority");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "daxumi_owner_reset_revokes_old_input");
            // Catalog18 adds a third real source-instance weapon, not a type-only display grant.
            var fuhu=WithReadyCooldown(combat with {SelectedDisplaySkillId=11046,CurrentMp=8});
            var staff=dagger with {Type=1010};
            Check(MobileTumoDemoView.NameOf(11046)=="伏虎气功" && MobileTumoDemoView.IconOf(11046)=="UI_Skill:fu_hu_qi_gong", "fuhu_original_name_icon30025");
            Check(MobileBladeRootCombatContract.IsCatalogShapeValid(combatDefinitions) && combatDefinitions.Length==13 && fuhu.Selected is {SourceSkillId:46,ManaCost:8,Requirement.WeaponType:1010,Requirement.CostKind:"mp",Requirement.Amount:8}, "thirteenth_confirmed_requirement_is_real_staff1010_mp8");
            Check(fuhu.Ready && fuhu.CostText=="消耗内力8" && (fuhu with {Gas=fuhu.Gas! with {Current=0}}).Ready && !fuhu.CostText.Contains("Gas"), "fuhu_mp8_does_not_require_two_gas");
            Check(!(fuhu with {CurrentMp=7}).Ready && (fuhu with {CurrentMp=7}).Reason.Contains("内力不足") && !(fuhu with {CurrentMp=null}).Ready, "fuhu_actual_mp8_threshold_unknown_denied");
            Check(MobileLuohanRootContract.MatchesEquipment(fuhu.Selected,staff) && !MobileLuohanRootContract.MatchesEquipment(fuhu.Selected,glove) && !MobileLuohanRootContract.MatchesEquipment(fuhu.Selected,dagger) && !MobileLuohanRootContract.MatchesEquipment(fuhu.Selected,staff with {Approved=false}), "fuhu_true_staff_not_blade_glove_or_type_only");
            var unknownWeaponDefinition=fuhu.Selected! with {Requirement=fuhu.Selected!.Requirement! with {WeaponType=9999}};
            var unknownWeaponView=fuhu with {Definitions=new[]{unknownWeaponDefinition}};
            Check(fuhu.WeaponRequirementText.Contains("锡杖") && luohan.WeaponRequirementText.Contains("飞鱼手") && combat.WeaponRequirementText.Contains("真实戒刀") && !unknownWeaponView.RequirementKnown && !unknownWeaponView.Ready && !unknownWeaponView.WeaponRequirementText.Contains("戒刀"), "three_exact_weapon_names_and_unknown_never_guessed_blade");
            Check(fuhu.Cooldown.DurationMs==4500 && fuhu.Selected is {ChantMilliseconds:633,ChannelMilliseconds:0,CastMilliseconds:433,NormalStopMilliseconds:1067}, "fuhu_confirmed_chant_and_stop_not_copied_from_other_skill");
            Check(fuhu.SupportText.Contains("Shape19") && fuhu.SupportText.Contains("195/196") && fuhu.SupportText.Contains("正伤音") && !(fuhu with {WeaponKnown=false,WeaponEligible=false}).Ready, "fuhu_partial_effects_and_unknown_weapon_are_explicit");
            Check((known with {SelectedDisplaySkillId=11046}).Selected is null && !(known with {SelectedDisplaySkillId=11046}).Ready, "demo22_stays_two_without_fuhu");
            beforeRequests=_requests;controlledWeapon=glove;owner=new object();current=fuhu with {SelectedDisplaySkillId=0,WeaponEligible=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.ToggleMobileTumoDemo(), "fuhu_reuses_existing_K_panel");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            var fuhuButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11046");
            var thirteenthPoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),fuhuButton);await Click(fuhuButton,thirteenthPoint);
            Check(_selected==11046 && current.SelectedDisplaySkillId==11046 && !current.Ready && _requests==beforeRequests, "thirteenth_scroll_clip_selection_does_not_auto_equip_staff_or_attack");
            basic=panel.Object("$jiBenPage?")!;
            Check(SourcePrefabView.ChildComponent<Label>(basic,"$SpellName")!.Text=="伏虎气功" && SourcePrefabView.ChildComponent<Label>(basic,"$SpellUseLevel")!.Text.Contains("锡杖") && Walk(panel).OfType<RichTextLabel>().Any(label=>label.Text.Contains("消耗内力8")), "original_K_shows_fuhu_actual_staff_and_mp8");
            ui.CloseMobileTumoDemo();ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests && current.Reason.Contains("锡杖"), "old_glove_cannot_submit_fuhu_shortcut");
            controlledWeapon=staff;current=current with {WeaponEligible=MobileLuohanRootContract.MatchesEquipment(current.Selected,staff)};ui.ObserveMobileTumoDemo(owner,current);await Frames();slot=Field<Control>(ui,"_mobileTumoSlot");
            Check(current.Ready && slot.TooltipText.Contains("锡杖") && slot.TooltipText.Contains("消耗内力8") && slot.TooltipText.Contains("NEW 4.5秒") && current.Gas!.Current==10 && _requests==beforeRequests, "confirmed_staff_swap_updates_existing_shortcut_without_cast_or_gas_change");
            Check(ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1 && _sent==11046, "fuhu_only_explicit_shortcut_submits_display11046");
            current=current with {Pending=true,PendingDefinitionId=MobileBladeRootCombatContract.FuhuDefinitionId,CurrentMp=0};ui.ObserveMobileTumoDemo(owner,current);
            Check(ui.ToggleMobileTumoDemo(), "pending_fuhu_permits_next_local_selection");await Frames();panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            daxumiButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeActionSelect11075");var returnGlovePoint=await RevealBladeRow(panel,Field<SourceScrollRegion>(ui,"_mobileBladeScroll"),daxumiButton);await Click(daxumiButton,returnGlovePoint);
            Check(current.SelectedDisplaySkillId==11075 && current.Reason.Contains("伏虎气功") && current.PendingDefinitionId==MobileBladeRootCombatContract.FuhuDefinitionId && current.CurrentMp==0 && current.Gas!.Current==10 && _requests==beforeRequests+1, "fuhu_pending_mp_root_frozen_when_selecting_gas_skill");
            ui.CloseMobileTumoDemo();current=current with {Pending=false,PendingDefinitionId="",Cooldown=new(true,true,0,4000)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Reason.Contains("飞鱼手") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "staff_does_not_unlock_glove_skill_by_K_selection");
            controlledWeapon=glove;current=current with {WeaponEligible=MobileLuohanRootContract.MatchesEquipment(current.Selected,glove)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.Ready && current.CostText=="消耗Gas2" && current.CurrentMp==0 && current.Gas!.Current==10 && _requests==beforeRequests+1, "confirmed_swap_back_to_glove_uses_gas_without_mp_refill");
            current=fuhu with {CanSubmit=false,Cooldown=new(true,true,500,4500)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.CooldownText.Contains("约剩0.5秒") && ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "fuhu_own_cd_denies_without_queue");
            current=current with {SourceKnown=false,Gas=null};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!current.Ready && current.Selected is null && !Field<Control>(ui,"_mobileTumoSlot").TooltipText.Contains("锡杖"), "fuhu_scope_loss_clears_old_staff_requirement");
            controlledWeapon=null;ui.ResetMobileTumoDemo();await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==beforeRequests+1, "fuhu_owner_reset_revokes_old_input");
            // Explicit NEW gas-only supply, using the current original K/status form.
            int refillRequests=0;long oldHp=73,oldMp=86;
            var refill= coldPassive with {SelectedDisplaySkillId=0,SourceKnown=true,GasSupplyKnown=true,CanRefillGas=true,
                GasRefillPending=false,GasRefillError="",Pending=false,PendingDefinitionId="",CurrentHp=oldHp,CurrentMp=oldMp,
                TargetKnown=false,TargetSelected=false,WeaponKnown=false,WeaponEligible=false,
                Gas=new(MobileLuohanRootContract.GasPolicyId,1,2,10,20)};
            Check(refill.ShowGasRefill && refill.GasRefillReady && refill.Selected is null && !refill.Ready, "gas_supply_independent_of_skill_target_weapon_and_cast_permission");
            Check(!(known with {GasSupplyKnown=true,CanRefillGas=true,CurrentHp=73,Gas=refill.Gas}).ShowGasRefill && !(refill with {GasSupplyKnown=false}).ShowGasRefill, "demo_and_legacy_server_do_not_expose_refill");
            Check(!(refill with {SourceKnown=false}).GasRefillReady && !(refill with {Gas=null}).GasRefillReady && !(refill with {CurrentHp=null}).GasRefillReady && !(refill with {CurrentHp=0}).GasRefillReady, "unknown_and_nonliving_refill_closed");
            Check(!(refill with {Pending=true}).GasRefillReady && !(refill with {GasRefillPending=true}).GasRefillReady && !(refill with {CanRefillGas=false}).GasRefillReady, "cast_query_equipment_move_and_refill_pending_remain_producer_gated");
            Check(!(refill with {Gas=refill.Gas! with {Current=10}}).GasRefillReady && (refill with {Gas=refill.Gas! with {Current=10}}).GasRefillReason.Contains("已满"), "full_gas_needs_no_supply");
            Check((refill with {GasRefillPending=true}).Reason.Contains("等待服务器确认补气") && !(combat with {GasRefillPending=true}).Ready, "refill_pending_blocks_shortcut_and_has_specific_feedback");
            Check(MobileTumoDemoView.GasRefillServerReason(MobileBladeGasSupplyContract.StaleError).Contains("状态已变化") && !MobileTumoDemoView.GasRefillServerReason("/private/path").Contains("/private"), "refill_rejections_are_sanitized_without_fake_success");
            owner=new object();current=refill;
            ui.MobileBladeGasRefillRequested+=()=>{++refillRequests;current=current with {GasRefillPending=true,Pending=true,CanRefillGas=false};ui.ObserveMobileTumoDemo(owner,current);};
            ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(refillRequests==0 && current.Gas!.Current==2 && ui.ToggleMobileTumoDemo(), "refill_never_runs_on_observe_or_K_open");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");var refillButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeTestGasRefill");
            Check(refillButton.IsVisibleInTree() && !refillButton.Disabled && refillButton.Text=="补满测试气（NEW）" && Walk(panel).OfType<Button>().Count(button=>button.Name.ToString().StartsWith("MobileBladeActionSelect"))==13, "one_explicit_refill_button_keeps_original_thirteen_actions");
            Rect2 RefillCanvas(Control control)=>control.GetGlobalTransformWithCanvas()*new Rect2(Vector2.Zero,control.Size);
            var refillRect=RefillCanvas(refillButton);var refillClip=GetViewport().GetVisibleRect();
            for(Node? ancestor=refillButton.GetParent();ancestor is not null;ancestor=ancestor.GetParent())
                if(ancestor is Control {ClipContents:true} clipped)refillClip=refillClip.Intersection(RefillCanvas(clipped));
            var refillStatus=SourcePrefabView.ChildComponent<Label>(panel.Object("$jiBenPage?")!,"$UpdataNeed")!;var refillStatusRect=RefillCanvas(refillStatus);
            GD.Print($"BLADE_GAS_REFILL_UI rect={refillRect} clip={refillClip} status={refillStatusRect} viewport={GetViewport().GetVisibleRect()} visible={refillButton.IsVisibleInTree()}");
            Check(refillRect.Size.X>100 && refillRect.Size.Y>20 && refillClip.Encloses(refillRect) && refillRect.Position.Y>=refillStatusRect.End.Y && !refillRect.Intersects(refillStatusRect), "refill_actual_button_fits_viewport_and_parent_clips_below_resource_status");
            current=refill with {SelectedDisplaySkillId=11038};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            var selectedRefillRect=RefillCanvas(refillButton);var selectedStatusRect=RefillCanvas(refillStatus);
            GD.Print($"BLADE_GAS_REFILL_SELECTED_UI rect={selectedRefillRect} status={selectedStatusRect} viewport={GetViewport().GetVisibleRect()}");
            Check(refillClip.Encloses(selectedRefillRect) && selectedRefillRect.Position.Y>=selectedStatusRect.End.Y && !refillButton.Disabled && refillRequests==0, "selected_damo_followup_detail_keeps_refill_button_in_existing_visible_region");
            current=refill;ui.ObserveMobileTumoDemo(owner,current);await Frames();
            int beforeRefillCasts=_requests;await Click(refillButton);
            Check(refillRequests==1 && current.GasRefillPending && refillButton.Disabled && current.Gas!.Current==2 && current.CurrentHp==oldHp && current.CurrentMp==oldMp && _requests==beforeRefillCasts, "real_refill_pointer_submits_once_without_optimistic_resource_mutation");
            await Click(refillButton);
            Check(refillRequests==1 && current.Gas!.Current==2, "pending_real_second_click_cannot_resubmit");
            current=current with {GasRefillError="waiting_for_reply"};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(refillButton.Disabled && current.Gas!.Current==2 && refillButton.TooltipText.Contains("不会自动重试"), "unknown_reply_retains_pending_and_original_gas");
            current=refill with {CanRefillGas=false,GasRefillError=MobileBladeGasSupplyContract.StaleError};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(refillButton.Disabled && current.Gas!.Current==2 && refillButton.TooltipText.Contains("状态已变化") && refillRequests==1, "explicit_refill_rejection_does_not_increase_gas");
            current=refill with {CanRefillGas=false,Gas=new(MobileBladeGasSupplyContract.GasPolicyId,1,10,10,21)};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(current.GasKnown && current.Gas!.Current==10 && current.Gas!.Revision==21 && refillStatus.Text.Contains("当前Gas：10/10") && refillButton.Disabled, "only_confirmed_new_policy_state_updates_visible_gas_to_ten");
            Check(current.CurrentHp==oldHp && current.CurrentMp==oldMp && current.Cooldown==refill.Cooldown && current.Definitions==refill.Definitions && current.TargetHealth==refill.TargetHealth && _requests==beforeRefillCasts, "refill_ui_does_not_change_hp_mp_cd_catalog_target_or_casts");
            await Click(refillButton);Check(refillRequests==1, "confirmed_full_gas_does_not_allow_repeated_supply");
            current=current with {Gas=current.Gas! with {Current=9,Revision=22},CanRefillGas=true};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!refillButton.Disabled && current.Gas!.Current==9 && refillRequests==1, "later_authoritative_gas_spend_enables_only_explicit_next_refill");
            current=current with {SourceKnown=false};ui.ObserveMobileTumoDemo(owner,current);await Frames();
            Check(!refillButton.IsVisibleInTree() && refillButton.Disabled && refillRequests==1, "scope_unknown_hides_and_disables_old_refill_authority");
            current=refill;ui.ObserveMobileTumoDemo(owner,current);await Frames();var staleRefillButton=refillButton;
            ui.CloseMobileTumoDemo();staleRefillButton.EmitSignal(Button.SignalName.Pressed);
            Check(refillRequests==1 && !ui.MobileTumoDemoOpen, "closed_K_stale_refill_callback_cannot_submit");await Frames();
            Check(ui.ToggleMobileTumoDemo(), "refill_K_can_reopen_without_automatic_request");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");staleRefillButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeTestGasRefill");
            ui.ObserveMobileTumoDemo(new object(),refill);staleRefillButton.EmitSignal(Button.SignalName.Pressed);
            Check(refillRequests==1 && !ui.MobileTumoDemoOpen, "new_owner_revokes_old_refill_epoch");await Frames();
            owner=new object();current=known;ui.ObserveMobileTumoDemo(owner,current);Check(ui.ToggleMobileTumoDemo(), "demo_K_still_opens_after_root_refill_scope");await Frames();
            panel=Field<SourcePrefabView>(ui,"_mobileTumoPanel");refillButton=Walk(panel).OfType<Button>().Single(button=>button.Name=="MobileBladeTestGasRefill");
            Check(!refillButton.IsVisibleInTree() && refillButton.Disabled && refillRequests==1, "demo22_keeps_refill_hidden_after_mode_change");
            ui.ResetMobileTumoDemo();await Frames();Check(refillRequests==1 && !ui.MobileTumoDemoOpen, "reset_does_not_retry_or_preserve_refill_action");
            await ProbeRootHeroLife(ui,refill);
            await ProbeRootBasicClick(ui);
            await ProbeRootMedicine(ui,refill);
            GD.Print("BLADE_UI_COMPLETE checks="+_checks); GetTree().Quit(0);
        }
        catch(Exception error) { GD.PrintErr("BLADE_UI_FAILURE "+error); GetTree().Quit(1); }
    }
}
