extends Node
# Standalone acceptance observer; never calls product Move/FlushMove/AcceptPosition,
# never reads private C# fields, never rewrites world/hero/camera/connection state.
# Movement = camera projection -> normal InputEventMouseButton -> viewport dispatch.
var motion_first_death_time := 0
var motion_second_death_time := 0
var motion_first_dead_entity := 0
var motion_first_dead_generation := 0
var motion_last_sample: Dictionary = {}
var motion_observation_order := 0
var motion_visibility_state: Dictionary = {}
var motion_watch_until := 0
var motion_watch_entities: Array[int] = []
var motion_heading_context: Dictionary = {}
var started: int
var finished := false
var out := ""
var plan: Dictionary = {}
var report: Dictionary = {}
var business: Node
var world: Node3D
var hero: Node3D
var camera: Camera3D
var map_ui: Control
var active_id := 0
var phase := "setup"
var sample_clock := 0.0
var pending_mouse_observations: Array[Dictionary] = []
const DEADLINE_MS := 1800000

func _ready() -> void:
    process_priority = 10000 # Read public rendered nodes after product frame updates.
    started = Time.get_ticks_msec()
    out = OS.get_environment("JX_POINTER_OUT")
    report = {"status": "RUNNING", "gpuPixelsVerified": false, "originalGsPairingRecovered": false,
        "productLogicOrStateModifiedByProbe": false, "scope": "NEW actual1201 and1202 prerequisites, then explicit1203 Guide2 replacement; original escort/companion combat/cutscene not restored; durable70+200+650 XP920; normal mouse and original TaskForm",
        "checks": [], "clicks": [], "samples": [], "phases": [], "maps": [], "mouseCoordinateObservations": []}
    call_deferred("_run")

func _input(event: InputEvent) -> void:
    # Observe only: do not mark handled or bypass the product _UnhandledInput.
    if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT and not pending_mouse_observations.is_empty():
        var expected: Dictionary = pending_mouse_observations.pop_front()
        var wanted: Vector2 = expected["viewportPosition"]
        var error: float = event.position.distance_to(wanted)
        report["mouseCoordinateObservations"].append({"t": Time.get_ticks_msec() - started,
            "wantedViewport": [wanted.x, wanted.y], "actualViewport": [event.position.x, event.position.y],
            "embedderInput": expected["embedderInput"], "finalTransform": expected["finalTransform"],
            "windowSize": expected["windowSize"], "errorPixels": error})
        if not _check(error < 0.01, "normal_mouse_event_reaches_expected_viewport_coordinates"):
            return
        var ground_target: Dictionary = expected.get("groundTarget", {})
        if not ground_target.is_empty():
            var origin: Vector3 = camera.project_ray_origin(event.position)
            var direction: Vector3 = camera.project_ray_normal(event.position)
            var hit: Vector3 = origin + direction * (-origin.y / direction.y)
            var world_error: float = Vector2(hit.x, -hit.z).distance_to(Vector2(float(ground_target["x"]), float(ground_target["z"])))
            report["mouseCoordinateObservations"][-1]["dispatchWorldTarget"] = {"x": hit.x, "z": -hit.z}
            report["mouseCoordinateObservations"][-1]["dispatchWorldError"] = world_error
            report["mouseCoordinateObservations"][-1]["dispatchCameraPosition"] = [camera.global_position.x, camera.global_position.y, camera.global_position.z]
            _check(world_error < float(plan["mouseProjectionTolerance"]), "dispatched_mouse_camera_ray_matches_planned_target")

func _process(delta: float) -> void:
    if finished:
        return
    if Time.get_ticks_msec() - started > DEADLINE_MS:
        _check(false, "global_deadline")
        return
    _motion_collect()
    sample_clock += delta
    if is_instance_valid(hero) and hero.is_inside_tree():
        sample_clock = 0.0
        var point: Vector3 = hero.global_position
        var wire: Dictionary = _wire()
        report["samples"].append({"t": Time.get_ticks_msec() - started, "frame": Engine.get_process_frames(), "phase": phase, "mapId": active_id,
            "hero": [point.x, point.y, point.z], "heroInstanceId": hero.get_instance_id(), "wireSeq": wire.get("seq", 0), "server": wire.get("position", {})})


func _run() -> void:
    var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(OS.get_environment("JX_POINTER_PLAN")))
    if not _check(parsed is Dictionary and not out.is_empty(), "plan_and_output_present"):
        return
    plan = parsed
    report["acceptanceStage"] = OS.get_environment("JX_ALL31_STAGE")
    report["planSha256"] = FileAccess.get_sha256(OS.get_environment("JX_POINTER_PLAN"))
    report["runtimeClaim"] = "NEW_ALL31_SMOKE_SIX_MAPS_NO_QUESTS" if OS.get_environment("JX_ALL31_STAGE") == "smoke" else "NEW_ALL31_FULL31_AND920_GUIDE_REPLACEMENT_NOT_ORIGINAL_ESCORT"
    report["expectedExperienceReward"] = 0 if OS.get_environment("JX_ALL31_STAGE") == "smoke" else 920
    var packed := load("res://Business/Business.tscn") as PackedScene
    if not _check(packed != null, "business_scene_present"):
        return
    business = packed.instantiate()
    add_child(business)
    if not await _mount(1):
        return
    if not _verify_motion_hero():
        return
    report["maps"].append(1)
    var publisher: Dictionary = plan["map1"]["publisher"]
    var verifier: Dictionary = plan["map1"]["verifier"]
    if OS.get_environment("JX_QUEST_PHASE") == "reopened":
        if OS.get_environment("JX_ALL31_STAGE") == "smoke":
            _phase("smoke_actual_restart_HP75_no_task_execution")
            if not await _verify_preserved_fourth_health() or not await _wait_guide("NotAccepted", 0, 1, false):
                return
            report["status"] = "PASS_PENDING_ALL31_SMOKE_AUDIT"
            _finish(0)
        else:
            await _run_reopened_guide1203()
        return
    _phase("map1_actual_mouse_original_native_route_to_publisher")
    if not await _walk_points(plan["map1"]["entryToPublisher"].slice(0, 38)) or not await _damage_preserved_fourth_monster():
        return
    if OS.get_environment("JX_ALL31_STAGE") == "smoke":
        await _run_all31_tour()
        return
    if not await _walk_points(plan["map1"]["entryToPublisher"].slice(38)):
        return
    if not await _inspect_quest(publisher, str(plan["map1"]["publisherKey"]), "NotAccepted", 0):
        return
    if not await _quest_close():
        return
    _phase("pending_inspect_then_M_late_snapshot_cannot_reopen")
    if not await _open_npc(publisher):
        return
    var nonce := await _arm_delay("questResultDelay", 1.0)
    if nonce < 0 or not await _click_control(_choice_button(str(plan["map1"]["publisherKey"]))):
        return
    if not await _wait_wire_equal("questResultDelayHeld", nonce, 3.0):
        return
    _key(KEY_M)
    await get_tree().create_timer(1.2).timeout
    if not _check(map_ui.visible and _task_panel() == null and _condition_panel() == null, "late_quest_inspect_cannot_steal_map"):
        return
    _key(KEY_ESCAPE)
    await _settle()
    _phase("normal_source_taskform_accept_durable_active")
    if not await _inspect_quest(publisher, str(plan["map1"]["publisherKey"]), "NotAccepted", 0):
        return
    var count := int(_wire().get("questResultCount", 0))
    if not await _click_control(_task_panel().find_child("NewQuest1201Accept", true, false) as Button):
        return
    if not await _wait_quest("Active", count + 1):
        return
    if not _verify_task("Active", 0) or not _verify_receipt("Accept", 0):
        return
    if not await _quest_close():
        return
    _phase("normal_native_route_to_original_verifier")
    if not await _walk_points(plan["map1"]["publisherToVerifier"]):
        return
    if not await _inspect_quest(verifier, str(plan["map1"]["verifierKey"]), "Active", 0):
        return
    _phase("condition_page_close_never_acknowledges")
    if not await _begin_talk():
        return
    var before_ack := _quest_opcode_count(63014)
    if not await _click_control(_condition_panel().find_child("NewQuest1201ConditionClose", true, false) as Button):
        return
    await _settle()
    if not _check(_condition_panel() == null and _quest_opcode_count(63014) == before_ack, "close_does_not_ack_condition"):
        return
    if not await _inspect_quest(verifier, str(plan["map1"]["verifierKey"]), "Active", 0):
        return
    if not _check(int(_quest_snapshot()["conditionProgress"]) == 0, "cancel_keeps_actual_condition_zero"):
        return
    _phase("condition_page_M_cancels_without_progress")
    if not await _begin_talk():
        return
    before_ack = _quest_opcode_count(63014)
    _key(KEY_M)
    await _settle()
    if not _check(map_ui.visible and _condition_panel() == null and _quest_opcode_count(63014) == before_ack, "M_does_not_ack_condition"):
        return
    _key(KEY_ESCAPE)
    await _settle()
    if not await _inspect_quest(verifier, str(plan["map1"]["verifierKey"]), "Active", 0):
        return
    _phase("condition_timeout_is_not_success_or_disconnect")
    if not await _begin_talk():
        return
    before_ack = _quest_opcode_count(63014)
    var epoch := int(_wire()["position"]["mapEpoch"])
    var session := int(_wire()["session"])
    await get_tree().create_timer(31.2).timeout
    if not _check(_condition_panel() == null and _quest_opcode_count(63014) == before_ack and _wire().get("connected", false) and int(_wire()["session"]) == session and int(_wire()["position"]["mapEpoch"]) == epoch, "expired_condition_closed_same_transport_no_ack"):
        return
    if not await _inspect_quest(verifier, str(plan["map1"]["verifierKey"]), "Active", 0):
        return
    _phase("source1201200_actual_visible_page_explicit_confirm")
    if not await _begin_talk():
        return
    count = int(_wire().get("questResultCount", 0))
    if not await _click_control(_condition_panel().find_child("NewQuest1201ConditionConfirm", true, false) as Button):
        return
    if not await _wait_quest("Ready", count + 1):
        return
    if not _verify_task("Ready", 0) or not _verify_receipt("Talk", 0):
        return
    _phase("original_taskform_submit_server_durable_xp70_once")
    count = int(_wire().get("questResultCount", 0))
    if not await _click_control(_task_panel().find_child("NewQuest1201Submit", true, false) as Button):
        return
    if not await _wait_quest("Completed", count + 1):
        return
    if not _verify_task("Completed", 70) or not _verify_receipt("Submit", 70) or not _verify_committed_reward():
        return
    var submit := _task_panel().find_child("NewQuest1201Submit", true, false) as Button
    if not _check(submit != null and submit.disabled, "completed_submit_stays_disabled"):
        return
    if not await _quest_close():
        return
    await _run_combat1202()

func _task_panel() -> Control:
    return business.find_child("NewQuest1201SourcePanel", true, false) as Control if is_instance_valid(business) else null

func _condition_panel() -> Control:
    return business.find_child("NewQuest1201ConditionSourcePanel", true, false) as Control if is_instance_valid(business) else null

func _quest_snapshot() -> Dictionary:
    var value: Variant = _wire().get("lastQuestResult", {}).get("snapshot")
    return value if value is Dictionary else {}

func _quest_opcode_count(opcode: int) -> int:
    var count := 0
    for row in _wire().get("questRequests", []):
        if int(row["opcode"]) == opcode:
            count += 1
    return count

func _wait_quest(quest_phase: String, minimum: int) -> bool:
    var deadline := Time.get_ticks_msec() + 6000
    while not finished and Time.get_ticks_msec() < deadline:
        if int(_wire().get("questResultCount", 0)) >= minimum and _task_panel() != null and _quest_snapshot().get("phase", "") == quest_phase:
            var result: Dictionary = _wire()["lastQuestResult"]
            if int(_task_panel().get_meta("new_quest1201_quest_revision", -1)) == int(result["scope"]["questRevision"]):
                await _settle()
                return true
        await get_tree().process_frame
    return _check(false, "quest_phase_wait_timeout", {"expectedPhase": quest_phase})

func _inspect_quest(npc: Dictionary, key: String, quest_phase: String, experience: int) -> bool:
    if not await _open_npc(npc):
        return false
    var count := int(_wire().get("questResultCount", 0))
    if not await _click_control(_choice_button(key)):
        return false
    if not await _wait_quest(quest_phase, count + 1):
        return false
    return _verify_task(quest_phase, experience)

func _verify_task(quest_phase: String, experience: int) -> bool:
    var panel := _task_panel()
    var result: Dictionary = _wire().get("lastQuestResult", {})
    var snapshot := _quest_snapshot()
    if not _check(panel != null and snapshot.get("phase", "") == quest_phase and int(snapshot.get("experience", -1)) == experience, "task_actual_server_phase_experience", {"phase": quest_phase, "experience": experience}):
        return false
    if not _check(str(panel.get_meta("new_quest1201_source_row_sha256", "")) == plan["questRowSha256"] and str(panel.get_meta("new_quest1201_policy_sha256", "")) == plan["policySha256"] and panel.get_meta("new_quest1201_description_source_missing", false), "task_original_source_and_explicit_missing_description"):
        return false
    var description := panel.find_child("NewQuest1201Description", true, false) as RichTextLabel
    if not _check(description != null and str(description.get_meta("unity_source_text", "")).contains("原任务描述缺失"), "task_does_not_invent_QUEST_DESC"):
        return false
    _append_report("questSnapshots", {"requestId": result["requestId"], "phase": quest_phase, "experience": experience, "questRevision": result["scope"]["questRevision"], "checkpointSha256": result["scope"]["checkpointSha256"], "conditionProgress": snapshot["conditionProgress"]})
    return true

func _verify_receipt(action: String, delta: int) -> bool:
    var result: Dictionary = _wire()["lastQuestResult"]
    var receipt: Dictionary = _quest_snapshot().get("receipt", {})
    var okay: bool = result["status"] == "Committed" and receipt.get("persistenceAcknowledged", false) and receipt.get("action", "") == action and int(receipt.get("experienceDelta", -1)) == delta
    if not _check(okay, "only_durable_receipt_confirms_transition", {"action": action, "delta": delta}):
        return false
    _append_report("questCommittedReceipts", receipt)
    return true

func _verify_committed_reward() -> bool:
    var reward := _task_panel().find_child("NewQuest1201Reward", true, false) as RichTextLabel
    var source := str(reward.get_meta("unity_source_text", "")) if reward != null else ""
    return _check(source.contains("服务器已确认持久化：+70 Exp；该凭证记载经验 70") and not source.contains("当前 70"), "ui_reward_claim_only_after_server_durable_submit")

func _quest_close() -> bool:
    if not await _click_control(_task_panel().find_child("NewQuest1201Close", true, false) as Button):
        return false
    await _settle()
    return _check(_task_panel() == null, "normal_taskform_close")

func _begin_talk() -> bool:
    var count := int(_wire().get("questResultCount", 0))
    var button := business.find_child("NewQuest1201BeginTalk", true, false) as Button
    if not await _click_control(button):
        return false
    var deadline := Time.get_ticks_msec() + 6000
    while not finished and Time.get_ticks_msec() < deadline:
        if int(_wire().get("questResultCount", 0)) > count and _condition_panel() != null:
            await _settle()
            var panel := _condition_panel()
            var page: Dictionary = _wire()["lastQuestResult"].get("page", {})
            var no_bearer_meta := true
            for key in panel.get_meta_list():
                if str(key).to_lower().contains("nonce") or str(key).to_lower().contains("delivery") or str(key).to_lower().contains("capability"):
                    no_bearer_meta = false
            if not _check(page.get("sourceGroupId", 0) == 1201200 and page.get("sourceText", "") == plan["conditionSourceText"] and str(panel.get_meta("source_text", "")) == plan["conditionSourceText"] and str(panel.get_meta("source_text_sha256", "")) == plan["conditionSourceTextSha256"] and no_bearer_meta, "exact_original_condition_page_no_bearer_metadata"):
                return false
            _append_report("conditionPages", {"requestId": _wire()["lastQuestResult"]["requestId"], "sourceGroupId": page["sourceGroupId"], "sourceTextSha256": page["sourceTextSha256"], "pageIndex": page["pageIndex"], "pageCount": page["pageCount"]})
            return true
        await get_tree().process_frame
    return _check(false, "condition_page_wait_timeout")

func _panel() -> Control:
    if not is_instance_valid(business):
        return null
    return business.find_child("NewNpcReadSourcePanel", true, false) as Control

func _click_npc(row: Dictionary) -> bool:
    var actor := world.find_child("Actor_" + str(int(row["entityId"])), true, false) as Node3D
    if not _check(actor != null, "exact_source_npc_actor_present", {"entityId": row["entityId"]}):
        return false
    var label := actor.get_node_or_null("SourceIdentityName") as Label3D
    if not _check(label != null and label.text == row["name"], "source_npc_identity_label"):
        return false
    var screen := camera.unproject_position(label.global_position)
    if not _check(get_viewport().get_visible_rect().grow(-8).has_point(screen) and not map_ui.visible, "actual_npc_click_in_view"):
        return false
    _append_report("npcClicks", {"entityId": row["entityId"], "mapId": active_id, "screen": [screen.x, screen.y], "wireBefore": _wire().get("seq", 0)})
    _mouse(screen)
    return not finished

func _open_npc(row: Dictionary) -> bool:
    var before := int(_wire().get("npcResultCount", 0))
    if not _click_npc(row):
        return false
    if not await _wait_wire("npcResultCount", before + 1, 5.0):
        return false
    if not await _wait_panel_kind("Menu", ""):
        return false
    return _verify_panel(row, "Menu", "")

func _verify_panel(row: Dictionary, kind: String, key: String) -> bool:
    var panel := _panel()
    var result: Dictionary = _wire().get("lastNpcResult", {})
    if not _check(panel != null and result.get("entityId", 0) == row["entityId"] and result.get("sourceSpawnId", 0) == row["sourceSpawnId"] and result.get("prototypeId", 0) == row["prototypeId"], "ui_result_exact_source_target"):
        return false
    if not _check(result.get("kind", "") == kind and result.get("choiceKey", "") == key and not result.get("executionEnabled", true) and result.get("executionStatus", "") == "unsupported-read-only", "result_readonly_kind_key"):
        return false
    var source_lines: Variant = JSON.parse_string(str(panel.get_meta("source_lines_json", "")))
    var body := panel.find_child("NewNpcReadBody", true, false) as RichTextLabel
    var disabled := panel.find_child("NewNpcReadExecutionDisabled", true, false) as Button
    if not _check(source_lines == result["lines"] and str(panel.get_meta("source_sha256", "")) == plan["sourceGzipSha256"] and int(panel.get_meta("map_epoch", 0)) == int(_wire()["position"]["mapEpoch"]), "panel_exact_source_lines_hash_epoch"):
        return false
    if not _check(body != null and body.has_meta("unity_source_text") and disabled != null and disabled.disabled, "original_body_and_permanently_disabled_execution"):
        return false
    if not _check(str(body.get_meta("unity_source_text")).contains("只读") and str(body.get_meta("unity_source_text")).contains("不是可接任务状态"), "ui_never_claims_quest_eligibility"):
        return false
    if not _check(str(body.get_meta("unity_source_text")).contains("NEW1203测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点。1201/1202/1203入口均只打开独立服务端核验，接取/确认/提交须另行显式点击且获服务器授权；其他仍只读。"), "combined_menu_explains_separate_1201_1202_server_authority"):
        return false
    _append_report("uiResults", {"wireSeq": _wire().get("seq", 0), "entityId": result["entityId"], "requestId": result["requestId"], "kind": kind, "choiceKey": key, "page": result["page"], "pages": result["pages"], "tokenAlias": result.get("menuTokenAlias", ""), "sourceLinesMatch": true, "executionDisabled": true})
    return true

func _wait_panel_kind(kind: String, key: String) -> bool:
    var deadline := Time.get_ticks_msec() + 5000
    while not finished and Time.get_ticks_msec() < deadline:
        var panel := _panel()
        var result: Dictionary = _wire().get("lastNpcResult", {})
        if panel != null and result.get("kind", "") == kind and result.get("choiceKey", "") == key:
            var lines: Variant = JSON.parse_string(str(panel.get_meta("source_lines_json", "")))
            if lines == result.get("lines", []):
                await _settle()
                return true
        await get_tree().process_frame
    return _check(false, "expected_npc_panel_not_mounted", {"kind": kind, "key": key})

func _choice_button(key: String) -> Button:
    var panel := _panel()
    if panel != null:
        for item in panel.find_children("NewNpcReadChoice_*", "Button", true, false):
            if str(item.get_meta("new_readonly_key", "")) == key:
                return item as Button
    return null

func _read_choice(key: String, row: Dictionary) -> bool:
    var before := int(_wire().get("npcResultCount", 0))
    if not await _click_control(_choice_button(key)):
        return false
    if not await _wait_wire("npcResultCount", before + 1, 5.0):
        return false
    if not await _wait_panel_kind("SourcePreview", key):
        return false
    return _verify_panel(row, "SourcePreview", key)

func _inspect_preview_pages(row: Dictionary, key: String) -> bool:
    var result: Dictionary = _wire()["lastNpcResult"]
    var pages := int(result["pages"])
    if not _check(pages >= 1 and pages <= 64, "bounded_source_preview_pages"):
        return false
    for page in range(1, pages):
        var count := int(_wire().get("npcResultCount", 0))
        if not await _click_named("NewNpcReadNext"):
            return false
        if not await _wait_wire("npcResultCount", count + 1, 5.0):
            return false
        if not await _wait_panel_kind("SourcePreview", key):
            return false
        if not _verify_panel(row, "SourcePreview", key):
            return false
        if not _check(int(_wire()["lastNpcResult"]["page"]) == page, "source_page_increment"):
            return false
    return true

func _close_panel() -> bool:
    if not await _click_named("NewNpcReadClose"):
        return false
    await _settle()
    return _check(_panel() == null, "normal_close_button_retires_panel")

func _click_named(name_of_button: String) -> bool:
    var panel := _panel()
    return await _click_control(panel.find_child(name_of_button, true, false) as Button if panel != null else null)

func _clip_rect(control: Control) -> Rect2:
    var rect := get_viewport().get_visible_rect().grow(-4)
    var parent: Node = control.get_parent()
    while parent != null:
        if parent is Control and (parent.clip_contents or parent is ScrollContainer):
            rect = rect.intersection(parent.get_global_rect())
        parent = parent.get_parent()
    return rect

func _click_control(button: Button) -> bool:
    if not _check(button != null and is_instance_valid(button) and not button.disabled, "public_button_available"):
        return false
    for attempt in range(160):
        var rect := _clip_rect(button)
        var button_rect := button.get_global_rect()
        var visible_button := button_rect.intersection(rect).grow(-3)
        var center := button_rect.get_center()
        if attempt == 0 or attempt == 1 or attempt == 10 or attempt == 159:
            var parents: Array = []
            var ancestor: Node = button.get_parent()
            while ancestor != null:
                if ancestor is Control:
                    var ancestor_rect: Rect2 = ancestor.get_global_rect()
                    var observation: Dictionary = {"name": str(ancestor.name), "class": ancestor.get_class(), "rect": [ancestor_rect.position.x, ancestor_rect.position.y, ancestor_rect.size.x, ancestor_rect.size.y], "clip": ancestor.clip_contents, "mouseFilter": ancestor.mouse_filter}
                    if ancestor.has_method("SetOffset") and ancestor.has_method("RefreshBounds"):
                        observation["scrollOffset"] = ancestor.get("Offset")
                        observation["scrollMaximum"] = ancestor.get("Maximum")
                    elif ancestor is ScrollContainer:
                        observation["scrollOffset"] = ancestor.scroll_vertical
                        observation["scrollMaximum"] = ancestor.get_v_scroll_bar().max_value
                    parents.append(observation)
                ancestor = ancestor.get_parent()
            _append_report("buttonClipObservations", {"name": str(button.name), "attempt": attempt, "buttonRect": [button_rect.position.x, button_rect.position.y, button_rect.size.x, button_rect.size.y], "clipRect": [rect.position.x, rect.position.y, rect.size.x, rect.size.y], "visibleRect": [visible_button.position.x, visible_button.position.y, visible_button.size.x, visible_button.size.y], "parents": parents})
        if visible_button.size.x >= 16 and visible_button.size.y >= 16:
            # Real users can click the visible portion of a clipped source row.
            # Do not demand that its off-screen geometric center be visible.
            center = visible_button.get_center()
            # A physical user moves the pointer before pressing. Button-only
            # injection can leave Godot's GUI hover on a retired page/other row.
            # Observe the real public hit target; never invoke Pressed directly.
            _pointer_motion(center)
            await get_tree().process_frame
            var hovered := get_viewport().gui_get_hovered_control()
            var hovered_path := str(hovered.get_path()) if hovered != null else ""
            _append_report("uiMouseClicks", {"name": str(button.name), "screen": [center.x, center.y], "phase": phase,
                "buttonPath": str(button.get_path()), "hoveredPath": hovered_path,
                "buttonRect": [button.get_global_rect().position.x, button.get_global_rect().position.y, button.size.x, button.size.y],
                "clipRect": [rect.position.x, rect.position.y, rect.size.x, rect.size.y]})
            if not _check(hovered == button or (hovered != null and button.is_ancestor_of(hovered)), "public_mouse_hover_hits_requested_button", {"button": str(button.name), "hovered": hovered_path}):
                return false
            await _ui_mouse_click(button, center)
            await _settle()
            return not finished
        var scroll: Control = null
        var parent: Node = button.get_parent()
        while parent != null:
            if parent is ScrollContainer or (parent is Control and str(parent.name).ends_with("Scroll")):
                scroll = parent as Control
                break
            parent = parent.get_parent()
        if scroll == null:
            return _check(false, "button_outside_clip_without_scroll", {"button": str(button.name)})
        var visible := scroll.get_global_rect().intersection(get_viewport().get_visible_rect()).grow(-4)
        if visible.size.x <= 0 or visible.size.y <= 0:
            return _check(false, "scroll_region_not_visible")
        _wheel(visible.get_center(), center.y > visible.get_center().y)
        await _settle()
    return _check(false, "actual_wheel_could_not_reveal_button", {"button": str(button.name)})

func _observe_ui_signal(button_name: String, instance: int, signal_name: String) -> void:
    _append_report("uiButtonSignals", {"name": button_name, "instance": instance, "signal": signal_name, "t": Time.get_ticks_msec() - started})

func _observe_ui_input(event: InputEvent, button_name: String, instance: int) -> void:
    if event is InputEventMouseButton:
        _append_report("uiButtonInputs", {"name": button_name, "instance": instance, "button": event.button_index,
            "pressed": event.pressed, "localPosition": [event.position.x, event.position.y], "t": Time.get_ticks_msec() - started})

func _ui_mouse_click(button: Button, screen: Vector2) -> void:
    # Signal listeners only observe delivery. Never emit product signals, invoke
    # C# callbacks, set button state, or shortcut the real mouse release action.
    var button_name := str(button.name)
    var instance := button.get_instance_id()
    var input_observer := _observe_ui_input.bind(button_name, instance)
    if not button.gui_input.is_connected(input_observer):
        button.gui_input.connect(input_observer)
    for signal_name in ["button_down", "button_up", "pressed"]:
        var signal_observer := _observe_ui_signal.bind(button_name, instance, signal_name)
        if not button.is_connected(signal_name, signal_observer):
            button.connect(signal_name, signal_observer)
    var transform: Transform2D = get_viewport().get_final_transform()
    var embedder: Vector2 = transform * screen
    var window_size: Vector2i = DisplayServer.window_get_size(get_window().get_window_id())
    pending_mouse_observations.append({"viewportPosition": screen, "groundTarget": {},
        "embedderInput": [embedder.x, embedder.y],
        "finalTransform": [transform.x.x, transform.x.y, transform.y.x, transform.y.y, transform.origin.x, transform.origin.y],
        "windowSize": [window_size.x, window_size.y]})
    var press := InputEventMouseButton.new()
    press.window_id = get_window().get_window_id()
    press.button_index = MOUSE_BUTTON_LEFT
    press.button_mask = MOUSE_BUTTON_MASK_LEFT
    press.position = embedder
    press.global_position = embedder
    press.pressed = true
    Input.parse_input_event(press)
    Input.flush_buffered_events()
    _check(pending_mouse_observations.is_empty(), "normal_ui_press_dispatched")
    await get_tree().process_frame
    if is_instance_valid(button):
        _append_report("uiButtonStates", {"name": button_name, "instance": instance, "at": "before_release", "pressed": button.button_pressed, "disabled": button.disabled})
    var release := InputEventMouseButton.new()
    release.window_id = get_window().get_window_id()
    release.button_index = MOUSE_BUTTON_LEFT
    release.position = embedder
    release.global_position = embedder
    release.pressed = false
    Input.parse_input_event(release)
    Input.flush_buffered_events()

func _pointer_motion(screen: Vector2) -> void:
    var motion := InputEventMouseMotion.new()
    motion.window_id = get_window().get_window_id()
    motion.position = get_viewport().get_final_transform() * screen
    motion.global_position = motion.position
    motion.button_mask = 0
    Input.parse_input_event(motion)
    Input.flush_buffered_events()

func _wheel(screen: Vector2, down: bool) -> void:
    _pointer_motion(screen)
    var event := InputEventMouseButton.new()
    event.window_id = get_window().get_window_id()
    event.button_index = MOUSE_BUTTON_WHEEL_DOWN if down else MOUSE_BUTTON_WHEEL_UP
    event.position = get_viewport().get_final_transform() * screen
    event.global_position = event.position
    event.pressed = true
    Input.parse_input_event(event)
    # A real wheel notch is a complete press/release pair. Godot 4.6.3
    # Viewport::_gui_input_event retains mouse_focus_mask until the same
    # button-index release; omitting it captures later left clicks on old rows.
    var release := InputEventMouseButton.new()
    release.window_id = event.window_id
    release.button_index = event.button_index
    release.position = event.position
    release.global_position = event.global_position
    release.pressed = false
    Input.parse_input_event(release)
    Input.flush_buffered_events()
    report["realMouseWheelEvents"] = int(report.get("realMouseWheelEvents", 0)) + 1
    report["realMouseWheelReleases"] = int(report.get("realMouseWheelReleases", 0)) + 1

func _walk_points(points: Array) -> bool:
    for point in points:
        var obstacles := _ground_obstacles()
        var selected: Dictionary = {}
        var rejected := 0
        for candidate in point.get("groundCandidates", [point]):
            var screen := _project(candidate)
            var clear := _screen_safe(screen)
            for rectangle in obstacles:
                if rectangle.has_point(screen):
                    clear = false
                    break
            if clear:
                selected = candidate
                break
            rejected += 1
        if not _check(not selected.is_empty(), "native_candidate_has_unoccupied_ground_pixel", {"original": {"x": point["x"], "z": point["z"]}, "candidateCount": point.get("groundCandidates", [point]).size(), "rejected": rejected, "obstacleCount": obstacles.size()}):
            return false
        _append_report("groundCandidateSelections", {"original": {"x": point["x"], "z": point["z"]}, "selected": selected, "rejected": rejected, "obstacleCount": obstacles.size(), "allAdjacentCandidateSegmentsNative": true})
        if not await _move(selected, "source_native_contact_waypoint"):
            return false
    return true

func _ground_obstacles(exclude_dead_entity: int = 0) -> Array[Rect2]:
    # Read-only public rendered nodes; deliberately conservative projected bounds.
    # These observations choose a real ground pixel, never bypass or modify picking.
    var rectangles: Array[Rect2] = []
    for actor in world.find_children("Actor_*", "Node3D", true, false):
        if actor == hero or not actor.is_visible_in_tree():
            continue
        # Only the intentionally clicked already-server-dead corpse may be
        # omitted from read-only occupancy selection; all live actors remain.
        if exclude_dead_entity != 0 and int(actor.get("EntityId")) == exclude_dead_entity and bool(actor.get("Dead")):
            continue
        var anchor := camera.unproject_position(actor.global_position)
        if not get_viewport().get_visible_rect().grow(400).has_point(anchor):
            continue
        var label := actor.get_node_or_null("SourceIdentityName") as Label3D
        if label != null and label.is_visible_in_tree():
            rectangles.append(Rect2(camera.unproject_position(label.global_position) - Vector2(85, 18), Vector2(170, 36)).grow(4))
        for mesh in actor.find_children("*", "MeshInstance3D", true, false):
            if not mesh.is_visible_in_tree():
                continue
            var posed := _posed_source_mesh_bounds(mesh)
            if not _check(posed.get("valid", false), "read_only_current_skin_bounds_valid", {"mesh": str(mesh.get_path())}):
                return [get_viewport().get_visible_rect()]
            var bounds: AABB = posed["bounds"]
            var transform: Transform3D = posed["transform"]
            var projected := Rect2(camera.unproject_position(transform * bounds.get_endpoint(0)), Vector2.ZERO)
            for corner in range(1, 8):
                projected = projected.expand(camera.unproject_position(transform * bounds.get_endpoint(corner)))
            rectangles.append(projected.grow(4))
    return rectangles

func _posed_source_mesh_bounds(mesh: MeshInstance3D) -> Dictionary:
    # Public mesh/skeleton reads only. Match the source picker's current pose,
    # not the undeformed Mesh.GetAabb bind-pose box. No product methods invoked.
    var bounds: AABB = mesh.get_aabb()
    if mesh.skin == null:
        return {"valid": true, "bounds": bounds, "transform": mesh.global_transform}
    var skeleton := mesh.get_node_or_null(mesh.skeleton) as Skeleton3D
    if skeleton == null or mesh.mesh == null or mesh.skin.get_bind_count() <= 0:
        return {"valid": false}
    var poses: Array[Transform3D] = []
    for index in range(mesh.skin.get_bind_count()):
        var bone: int = mesh.skin.get_bind_bone(index)
        if bone < 0:
            bone = skeleton.find_bone(mesh.skin.get_bind_name(index))
        if bone < 0 or bone >= skeleton.get_bone_count():
            return {"valid": false}
        poses.append(skeleton.get_bone_global_pose(bone) * mesh.skin.get_bind_pose(index))
    var found := false
    for surface in range(mesh.mesh.get_surface_count()):
        var arrays: Array = mesh.mesh.surface_get_arrays(surface)
        var vertices: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
        var bones: PackedInt32Array = arrays[Mesh.ARRAY_BONES]
        var weights: PackedFloat32Array = arrays[Mesh.ARRAY_WEIGHTS]
        if vertices.is_empty() or bones.size() != weights.size() or bones.size() % vertices.size() != 0:
            return {"valid": false}
        var influences := int(bones.size() / vertices.size())
        if influences != 4 and influences != 8:
            return {"valid": false}
        for vertex in range(vertices.size()):
            var point := Vector3.ZERO
            for influence in range(influences):
                var at := vertex * influences + influence
                var weight: float = weights[at]
                if weight == 0:
                    continue
                var bind: int = bones[at]
                if bind < 0 or bind >= poses.size() or not is_finite(weight) or weight < 0:
                    return {"valid": false}
                point += (poses[bind] * vertices[vertex]) * weight
            if not point.is_finite():
                return {"valid": false}
            bounds = bounds.expand(point) if found else AABB(point, Vector3.ZERO)
            found = true
    return {"valid": found, "bounds": bounds, "transform": skeleton.global_transform}

func _control(value: Dictionary) -> void:
    var file := FileAccess.open(out + "/control.json", FileAccess.WRITE)
    file.store_string(JSON.stringify(value))
    file.close()

func _arm_delay(kind: String, seconds: float) -> int:
    var nonce := Time.get_ticks_usec()
    _control({kind: {"nonce": nonce, "seconds": seconds}})
    if not await _wait_wire_equal(kind + "Armed", nonce, 3.0):
        return -1
    return nonce

func _wait_wire(field: String, minimum: int, seconds: float) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while not finished and Time.get_ticks_msec() < deadline:
        if int(_wire().get(field, 0)) >= minimum:
            return true
        await get_tree().process_frame
    return _check(false, "wire_event_timeout", {"field": field, "minimum": minimum})

func _wait_wire_equal(field: String, value: int, seconds: float) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while not finished and Time.get_ticks_msec() < deadline:
        if int(_wire().get(field, -1)) == value:
            return true
        await get_tree().process_frame
    return _check(false, "wire_control_timeout", {"field": field})

func _guide_open_map_to(target_id: int, target_name: String) -> bool:
    if not _check(map_ui.visible, "normal_world_map_visible_after_pending_cancel"):
        return false
    var search := map_ui.find_child("WorldMapSearch", true, false) as LineEdit
    if not _check(search != null, "world_map_search_present"):
        return false
    # Normal LineEdit public editing signal; no product controller method/state access.
    search.text = str(active_id)
    search.emit_signal("text_changed", search.text)
    await _settle()
    if not await _click_control(map_ui.find_child("WorldMapSelect_" + str(active_id), true, false) as Button):
        return false
    var target: Button = null
    for node in map_ui.find_children("*", "Label", true, false):
        if node.text.get_slice("\n", 0) == "四海传送使 → " + target_name and node.text.contains("NEW-configured-map-guide-network-v1"):
            for sibling in node.get_parent().get_children():
                if sibling is Button and str(sibling.name) == "WorldMapPortal_" + str(0xE0000000 + active_id):
                    target = sibling
    if not await _click_control(target):
        return false
    return await _mount(target_id)

func _mount(id: int) -> bool:
    var deadline := Time.get_ticks_msec() + 45000
    while not finished and Time.get_ticks_msec() < deadline:
        var found := business.find_child("ConfiguredWorld_" + str(id), true, false) as Node3D
        if found != null and found.is_visible_in_tree():
            world = found
            hero = world.get_node_or_null("Actor_1") as Node3D
            camera = world.get_node_or_null("ConfiguredWorldCamera") as Camera3D
            map_ui = business.find_child("ConfiguredWorldMap", true, false) as Control
            active_id = id
            await _settle()
            return _check(hero != null and camera != null and map_ui != null and int(_wire().get("position", {}).get("clientMapId", 0)) == id, "real_tcp_world_hero_camera_mounted_" + str(id))
        await get_tree().create_timer(0.025).timeout
    return _check(false, "world_mount_timeout_" + str(id))

func _project(point: Dictionary) -> Vector2:
    return camera.unproject_position(Vector3(float(point["x"]), 0.0, -float(point["z"])))

func _screen_safe(screen: Vector2) -> bool:
    if not get_viewport().get_visible_rect().grow(-12).has_point(screen) or screen.y < 70:
        return false
    # Exact public portal anchors and same rectangular affordance sizes as product.
    for carrier in get_tree().get_nodes_in_group("ConfiguredPortalNpcPresentation"):
        if not world.is_ancestor_of(carrier):
            continue
        if Rect2(camera.unproject_position(carrier.global_position) - Vector2(80, 35), Vector2(160, 70)).grow(3).has_point(screen):
            return false
        for label in carrier.find_children("*", "Label3D", true, false):
            if Rect2(camera.unproject_position(label.global_position) - Vector2(100, 32), Vector2(200, 64)).grow(3).has_point(screen):
                return false
    return true

func _click(point: Dictionary, name_of_click: String) -> bool:
    var screen := _project(point)
    if not _check(_screen_safe(screen) and not map_ui.visible, "click_is_visible_ground_not_ui_or_portal", {"click": name_of_click, "screen": [screen.x, screen.y], "target": point}):
        return false
    var origin := camera.project_ray_origin(screen)
    var direction := camera.project_ray_normal(screen)
    var hit := origin + direction * (-origin.y / direction.y)
    if not _check(Vector2(hit.x, -hit.z).distance_to(Vector2(float(point["x"]), float(point["z"]))) < float(plan["mouseProjectionTolerance"]), "camera_ray_roundtrip_matches_navigation_target"):
        return false
    report["clicks"].append({"t": Time.get_ticks_msec() - started, "phase": phase, "name": name_of_click, "mapId": active_id,
        "target": point, "screen": [screen.x, screen.y], "wireBefore": _wire().get("seq", 0)})
    _mouse(screen, point)
    return not finished

func _mouse(screen: Vector2, ground_target: Dictionary = {}) -> void:
    # Camera3D.unproject_position and Control.get_global_rect are viewport-local.
    # Input.parse_input_event enters Window._window_input -> push_input(false),
    # which applies get_final_transform().affine_inverse() before Node._Input.
    # Supply embedder/window pixels, not viewport pixels, to avoid double scaling.
    var transform: Transform2D = get_viewport().get_final_transform()
    var embedder_position: Vector2 = transform * screen
    var window_size: Vector2i = DisplayServer.window_get_size(get_window().get_window_id())
    pending_mouse_observations.append({"viewportPosition": screen, "groundTarget": ground_target,
        "embedderInput": [embedder_position.x, embedder_position.y],
        "finalTransform": [transform.x.x, transform.x.y, transform.y.x, transform.y.y, transform.origin.x, transform.origin.y],
        "windowSize": [window_size.x, window_size.y]})
    var press := InputEventMouseButton.new()
    press.window_id = get_window().get_window_id()
    press.button_index = MOUSE_BUTTON_LEFT
    press.button_mask = MOUSE_BUTTON_MASK_LEFT
    press.position = embedder_position
    press.global_position = embedder_position
    press.pressed = true
    Input.parse_input_event(press)
    var release := InputEventMouseButton.new()
    release.window_id = get_window().get_window_id()
    release.button_index = MOUSE_BUTTON_LEFT
    release.position = embedder_position
    release.global_position = embedder_position
    release.pressed = false
    Input.parse_input_event(release)
    # parse_input_event may buffer until the next engine input flush. Camera
    # following can move between projection and that flush even after arrival.
    # Flush ordinary buffered events now (no private controller calls/state edits),
    # so the generated target and actual _UnhandledInput ray use one camera pose.
    Input.flush_buffered_events()
    _check(pending_mouse_observations.is_empty(), "normal_pointer_batch_dispatched_before_camera_advances")

func _move(point: Dictionary, label: String) -> bool:
    var count := int(_wire().get("moveCount", 0))
    if not _click(point, label):
        return false
    return await _arrive(point, count + 1)

func _arrive(point: Dictionary, minimum_moves: int) -> bool:
    var deadline := Time.get_ticks_msec() + 6500
    var settle_count := 0
    while not finished and Time.get_ticks_msec() < deadline:
        var wire := _wire()
        var server: Dictionary = wire.get("position", {})
        if not server.is_empty() and int(wire.get("moveCount", 0)) >= minimum_moves and int(server.get("clientMapId", 0)) == active_id:
            var hero_distance := Vector2(hero.global_position.x, -hero.global_position.z).distance_to(Vector2(float(point["x"]), float(point["z"])))
            var moves: Array = wire["moves"]
            if not _check(_distance_payload(moves[-1]["payload"], point) < float(plan["mouseProjectionTolerance"]), "wire_move_target_matches_projected_pointer", {"expected": point, "actualMove": moves[-1]["payload"]}):
                return false
            if not _check(pending_mouse_observations.is_empty(), "injected_mouse_press_observed_by_normal_viewport_input"):
                return false
            if _pos_distance(server, point) < float(plan["arrivalTolerance"]) and hero_distance < float(plan["renderArrivalTolerance"]) and _distance_payload(moves[-1]["payload"], point) < float(plan["mouseProjectionTolerance"]):
                settle_count += 1
                if settle_count >= 3:
                    return _check(true, "wire_authority_and_rendered_hero_arrive", {"target": point, "server": server, "heroDistance": hero_distance, "moveCount": wire["moveCount"]})
            else:
                settle_count = 0
        await get_tree().process_frame
    return _check(false, "pointer_arrival_timeout", {"target": point, "wire": _wire()})

func _walk(points: Array) -> bool:
    for point in points:
        if not await _move(point, "navigation_derived_waypoint"):
            return false
    return true


func _wire() -> Dictionary:
    var path := out + "/wire-latest.json"
    if not FileAccess.file_exists(path):
        return {}
    var value: Variant = JSON.parse_string(FileAccess.get_file_as_string(path))
    return value if value is Dictionary else {}

func _pos_distance(a: Dictionary, b: Dictionary) -> float:
    return Vector2(float(a["x"]), float(a["z"])).distance_to(Vector2(float(b["x"]), float(b["z"])))

func _distance_payload(a: Dictionary, b: Dictionary) -> float:
    return Vector2(float(a["targetX"]), float(a["targetZ"])).distance_to(Vector2(float(b["x"]), float(b["z"])))

func _status() -> String:
    var texts: Array[String] = []
    var canvas := business.find_child("ConfiguredWorldInterface", true, false)
    if canvas != null:
        for label in canvas.get_child(0).get_children():
            if label is Label:
                texts.append(label.text)
    return "\n".join(texts)

func _phase(value: String) -> void:
    phase = value
    report["phases"].append({"name": phase, "t": Time.get_ticks_msec() - started, "wireSeq": _wire().get("seq", 0)})
    print("POINTER_PHASE " + phase)
    _checkpoint()

func _check(ok: bool, label: String, detail: Dictionary = {}) -> bool:
    if finished:
        return false
    report["checks"].append({"name": label, "passed": ok, "phase": phase, "detail": detail})
    if not ok:
        report["status"] = "FAIL"
        report["failedCheck"] = label
        report["statusLabels"] = _status() if business != null else ""
        _finish(1)
    return ok

func _checkpoint() -> void:
    report["elapsedMilliseconds"] = Time.get_ticks_msec() - started
    var file := FileAccess.open(out + "/pointer-result.json", FileAccess.WRITE)
    if file != null:
        file.store_string(JSON.stringify(report, "  ") + "\n")
        file.close()

func _finish(code: int) -> void:
    if finished:
        return
    finished = true
    report["exitCode"] = code
    _checkpoint()
    print("POINTER_RESULT " + JSON.stringify({"status": report["status"], "failedCheck": report.get("failedCheck", ""), "samples": report["samples"].size(), "clicks": report["clicks"].size()}))
    get_tree().quit(code)

func _settle() -> void:
    await get_tree().process_frame
    await get_tree().process_frame
    await get_tree().process_frame

func _key(code: Key) -> void:
    var press := InputEventKey.new()
    press.keycode = code
    press.pressed = true
    Input.parse_input_event(press)
    var release := InputEventKey.new()
    release.keycode = code
    release.pressed = false
    Input.parse_input_event(release)

func _append_report(key: String, value: Dictionary) -> void:
    if not report.has(key):
        report[key] = []
    report[key].append(value)

func _panel1202() -> Control:
    return business.find_child("NewQuest1202SourcePanel", true, false) as Control

func _state1202() -> Dictionary:
    return _wire().get("lastQuest1202Result", {})

func _wait1202(expected: String, minimum: int) -> bool:
    var deadline := Time.get_ticks_msec() + 6000
    while not finished and Time.get_ticks_msec() < deadline:
        var state := _state1202()
        var panel := _panel1202()
        if int(_wire().get("quest1202ResultCount", 0)) >= minimum and state.get("phase", "") == expected and panel != null:
            if int(panel.get_meta("new_quest1202_quest_revision", -1)) == int(state.get("storeRevision", -2)):
                await _settle()
                return true
        await get_tree().process_frame
    return _check(false, "1202_phase_wait_timeout", {"expected": expected, "wire": _state1202()})

func _inspect1202(expected: String, experience: int) -> bool:
    if not await _open_npc(plan["map1"]["verifier"]):
        return false
    var count := int(_wire().get("quest1202ResultCount", 0))
    if not await _click_control(_choice_button("quest:1202:verifier")):
        return false
    if not await _wait1202(expected, count + 1):
        return false
    var state := _state1202()
    if not _check(int(state.get("totalExperience", -1)) == experience and str(_panel1202().get_meta("new_quest1202_source_row_sha256", "")) == "3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6", "1202_actual_source_phase_total_experience", {"phase": expected, "experience": experience}):
        return false
    _append_report("quest1202Snapshots", state)
    return true

func _health_row(entity: int) -> Dictionary:
    var snapshot: Dictionary = _wire().get("all31Health", {})
    if not snapshot.get("verifiedComplete", false):
        return {}
    var pose: Dictionary = _wire().get("position", {})
    if snapshot.get("mapEpoch") != pose.get("mapEpoch") or snapshot.get("mapId") != pose.get("clientMapId"):
        return {}
    for row in snapshot.get("rows", []):
        if int(row["entityId"]) == entity:
            return row
    return {}

func _wait_health(entity: int, hp: int, generation: int, seconds: float = 6.0) -> bool:
    var deadline := Time.get_ticks_msec() + int(seconds * 1000)
    while not finished and Time.get_ticks_msec() < deadline:
        var row := _health_row(entity)
        if int(row.get("hp", -1)) == hp and int(row.get("generation", -1)) == generation:
            await _settle()
            var actor := world.find_child("Actor_" + str(entity), true, false) as Node3D
            var bar := actor.get_node_or_null("SourceOverheadHealth") as Control if actor != null else null
            if not _check(actor != null and (actor.is_visible_in_tree() if hp > 0 else bool(actor.get("Dead"))) and bar != null and bar.is_visible_in_tree() == (hp > 0), "server_full_health_controls_actor_and_original_bar_visibility", {"entity": entity, "hp": hp, "generation": generation}):
                return false
            _append_report("combatHealthObservations", {"row": row, "wireSeq": _wire().get("seq", 0), "actorVisible": actor.is_visible_in_tree(), "barVisible": bar.is_visible_in_tree(), "barPosition": [bar.position.x, bar.position.y], "barScale": [bar.scale.x, bar.scale.y], "gpuPixelsVerified": false})
            return true
        await get_tree().process_frame
    return _check(false, "server_health_wait_timeout", {"entity": entity, "hp": hp, "generation": generation, "last": _health_row(entity)})

func _monster_click(entity: int) -> bool:
    var actor := world.find_child("Actor_" + str(entity), true, false) as Node3D
    var label := actor.get_node_or_null("SourceIdentityName") as Label3D if actor != null else null
    if not _check(actor != null and actor.is_visible_in_tree() and label != null and label.is_visible_in_tree(), "source_monster_visible_pointer_target", {"entity": entity}):
        return false
    var screen := camera.unproject_position(label.global_position)
    if not _check(get_viewport().get_visible_rect().grow(-8).has_point(screen), "monster_label_click_inside_viewport"):
        return false
    _append_report("monsterClicks", {"entity": entity, "screen": [screen.x, screen.y], "wireBefore": _wire().get("seq", 0)})
    _mouse(screen)
    return not finished

func _verify1202_reward() -> bool:
    var state := _state1202()
    var receipt: Dictionary = state.get("rewardReceipt", {})
    var reward := _panel1202().find_child("NewQuest1202Reward", true, false) as RichTextLabel
    var text := str(reward.get_meta("unity_source_text", "")) if reward != null else ""
    if not _check(state.get("phase") == "Completed" and int(state.get("killCount", -1)) == 3 and int(state.get("totalExperience", -1)) == 270 and receipt.get("persistenceAcknowledged", false) and int(receipt.get("experienceDelta", -1)) == 200 and int(receipt.get("totalExperienceAfter", -1)) == 270, "1202_durable_reward200_total270_not_ready_inference"):
        return false
    if not _check(text.contains("200") and text.contains("270") and text.contains("持久化"), "original_taskform_displays_durable_reward_only"):
        return false
    var submit := _panel1202().find_child("NewQuest1202Submit", true, false) as Button
    if not _check(submit != null and submit.disabled, "1202_completed_submit_disabled"):
        return false
    _append_report("quest1202Snapshots", state)
    return true

func _run_combat1202() -> void:
    _phase("actual1201_completed_prerequisite_then_source1202_accept")
    if not await _inspect1202("NotAccepted", 70):
        return
    var count := int(_wire().get("quest1202ResultCount", 0))
    if not await _click_control(_panel1202().find_child("NewQuest1202Accept", true, false) as Button):
        return
    if not await _wait1202("Active", count + 1):
        return
    if not _check(int(_state1202().get("killCount", -1)) == 0 and int(_state1202().get("totalExperience", -1)) == 70, "1202_accept_does_not_grant_kills_or_reward"):
        return
    if not await _click_control(_panel1202().find_child("NewQuest1202Close", true, false) as Button):
        return
    await _settle()
    var killed := 0
    for target in plan["combat"]["targets"]:
        var entity := int(target["source"]["entityId"])
        _phase("normal_native_pointer_route_and_attack_" + str(entity))
        if not await _walk_points(target["mouseWaypoints"]):
            return
        var generation := int(_health_row(entity).get("generation", -1))
        if not await _wait_health(entity, 100, generation):
            return
        for hit in range(1, 5):
            await get_tree().create_timer(0.85).timeout
            var attacks := int(_wire().get("combatAttackCount", 0))
            var results := int(_wire().get("combatResultCount", 0))
            if killed==2 and hit==4:
                var remaining := (motion_first_death_time+29250-Time.get_ticks_msec())/1000.0
                if remaining>0:
                    await get_tree().create_timer(remaining).timeout
                motion_second_death_time=Time.get_ticks_msec()
            if not await _wait_motion_quiescent():
                return
            var before_hero := hero.global_position
            var before_facing := (hero.get_node("SourceProjectionPose/Facing") as Node3D).rotation
            var before_actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
            var before_target := before_actor.global_position
            var delay_nonce := -1
            if killed==2 and hit==1:
                delay_nonce = await _arm_delay("motionBatchDelay",1.0)
                if delay_nonce<0:
                    return
            _record_motion_heading_context(entity)
            _motion_watch(entity,5.0)
            if not _monster_click(entity):
                return
            if delay_nonce>=0:
                if not await _wait_wire_equal("motionBatchDelayHeld",delay_nonce,3):
                    return
                _key(KEY_M)
                if not await _wait_wire_equal("motionBatchDelayReleased",delay_nonce,3):
                    return
                await _settle()
                _key(KEY_M)
                await _settle()
            if not await _wait_wire("combatAttackCount", attacks + 1, 5.0) or not await _wait_wire("combatResultCount", results + 1, 5.0):
                return
            var request: Dictionary = _wire()["combatAttacks"][-1]["payload"]
            if not _check(int(request["entityId"]) == entity and _wire()["lastCombatResult"]["code"] == "Committed", "actual_pointer_exact_target_server_committed_attack", {"request": request, "result": _wire()["lastCombatResult"]}):
                return
            # The negative cooldown click must not wait behind UI/health settling.
            # Its positive source poses are still required before cancellation.
            var early_cooldown_probe := killed==0 and hit==1
            if not early_cooldown_probe and not await _wait_health(entity, 100 - hit * 25, generation):
                return
            if not await _motion_after_hit(entity,hit,generation,killed,before_hero,before_target,before_facing):
                return
            if early_cooldown_probe and not await _wait_health(entity, 100 - hit * 25, generation):
                return
        killed += 1
        if not _check(int(_state1202().get("killCount", -1)) == killed and int(_state1202().get("totalExperience", -1)) == 70 and _state1202().get("phase") == ("Ready" if killed == 3 else "Active"), "actual_server_death_progress_without_reward", {"kills": killed}):
            return
        if target["source"]["respawn"]:
            _append_report("motionDeferredRespawn", {"entity":entity,"generation":generation,"reason":"observe real respawn concurrently with next target corpse, without client input"})
    _phase("normal_native_return_source13420_explicit_submit")
    if not await _walk_points(plan["combat"]["returnToVerifier"]):
        return
    if not await _inspect1202("Ready", 70):
        return
    count = int(_wire().get("quest1202ResultCount", 0))
    if not await _click_control(_panel1202().find_child("NewQuest1202Submit", true, false) as Button):
        return
    if not await _wait1202("Completed", count + 1) or not _verify1202_reward():
        return
    if not await _verify_historical1201_after270():
        return
    await _run_guide1203()

func _verify_historical1201_after270() -> bool:
    _phase("completed270_reopen_original1201_historical_receipt_not_current_total")
    if not await _click_control(_panel1202().find_child("NewQuest1202Close", true, false) as Button):
        return false
    await _settle()
    if not await _inspect_quest(plan["map1"]["verifier"], str(plan["map1"]["verifierKey"]), "Completed", 70):
        return false
    if not _verify_committed_reward():
        return false
    if not _check(int(_state1202().get("totalExperience", -1)) == 270, "1201_historical70_not_overwrite_current_total270"):
        return false
    if not await _quest_close():
        return false
    if not await _inspect1202("Completed", 270):
        return false
    return _verify1202_reward()

func _panel1203() -> Control:
    return business.find_child("NewQuest1203SourcePanel", true, false) as Control

func _guide_reply() -> Dictionary:
    return _wire().get("lastGuideReply", {})

func _guide_view() -> Dictionary:
    var value: Variant = _guide_reply().get("view")
    return value if value is Dictionary else {}

func _guide_confirm_count(action: String) -> int:
    var count := 0
    for row in _wire().get("guideRequests", []):
        if row["payload"].get("operation") == "Confirm" and row["payload"].get("action") == action:
            count += 1
    return count

func _wait_guide(expected: String, xp: int, minimum: int, panel_required: bool = true) -> bool:
    var deadline := Time.get_ticks_msec() + 7000
    while not finished and Time.get_ticks_msec() < deadline:
        var reply := _guide_reply()
        var state := _guide_view()
        var position: Dictionary = _wire().get("position", {})
        if int(_wire().get("guideReplyCount", 0)) >= minimum and state.get("phase", "") == expected and int(state.get("totalExperience", -1)) == xp and int(reply.get("mapEpoch", -1)) == int(position.get("mapEpoch", -2)) and int(reply.get("worldRevision", -1)) == int(position.get("revision", -2)):
            if (not panel_required and reply.get("code") == "state") or (panel_required and _panel1203() != null and int(_panel1203().get_meta("new_quest1203_quest_revision", -1)) == int(state.get("storeRevision", -2))):
                await _settle()
                _append_report("guide1203Snapshots", reply)
                return true
        await get_tree().process_frame
    return _check(false, "guide_phase_scope_wait_timeout", {"expected": expected, "xp": xp, "reply": _guide_reply()})

func _verify_guide_notice(explore: bool = false) -> bool:
    var panel := _panel1203()
    var notice := business.find_child("NewQuest1203ReplacementNotice", true, false) as Label
    var text := "NEW测试替代：暂不执行原陪同/战斗剧情，仅确认Guide2地点"
    if not _check(panel != null and notice != null and notice.is_visible_in_tree() and notice.text == text and get_viewport().get_visible_rect().encloses(notice.get_global_rect()) and notice.get_global_rect().size.y >= 48, "first_screen_explicit_NEW_replacement_not_original_story", {"notice": notice.text if notice != null else ""}):
        return false
    if not _check(panel.get_meta("new_quest1203_policy_id", "") == "NEW-quest1203-guide2-explicit-confirm-v1" and panel.get_meta("new_quest1203_source_row_sha256", "") == "eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0", "guide1203_exact_source_NEW_policy"):
        return false
    _append_report("guideReplacementNoticeObservations", {"text": notice.text, "globalRect": [notice.global_position.x, notice.global_position.y, notice.size.x, notice.size.y], "visible": notice.is_visible_in_tree(), "gpuPixelsVerified": false})
    if explore:
        var button := panel.find_child("NewQuest1203Explore", true, false) as Button
        var caption := panel.find_child("NewQuest1203ExploreCaption", true, false) as Label
        var expected := "NEW测试替代\n暂不执行原陪同/战斗剧情\n仅确认Guide2地点"
        var caption_observation := {"buttonPresent": button != null, "captionPresent": caption != null, "expectedText": expected}
        if button != null:
            caption_observation["buttonDeclaredText"] = str(button.get_meta("new_explicit_button_text", ""))
        if caption != null:
            var caption_rect := caption.get_global_rect()
            var caption_clip := _clip_rect(caption)
            caption_observation["actualLabelText"] = caption.text
            caption_observation["originalSourceTextMeta"] = str(caption.get_meta("unity_source_text", ""))
            caption_observation["visible"] = caption.is_visible_in_tree()
            caption_observation["globalRect"] = [caption_rect.position.x, caption_rect.position.y, caption_rect.size.x, caption_rect.size.y]
            caption_observation["clipRect"] = [caption_clip.position.x, caption_clip.position.y, caption_clip.size.x, caption_clip.size.y]
            caption_observation["fullyEnclosed"] = caption_clip.encloses(caption_rect)
        _append_report("guideExploreCaptionObservations", caption_observation)
        if not _check(button != null and caption != null and caption.is_visible_in_tree() and str(button.get_meta("new_explicit_button_text", "")) == expected and caption.text == expected and _clip_rect(caption).encloses(caption.get_global_rect()), "explicit_confirmation_button_repeats_NEW_replacement", caption_observation):
            return false
        if not _check(str(panel.get_meta("new_quest1203_target_kind", "")) == "GuideLandmark" and _guide_reply().get("sourceNpc") == null and int(_guide_reply()["prompt"]["targetEntityId"]) == 0 and int(_guide_reply()["prompt"]["sourceTargetId"]) == 2, "Guide2_is_landmark_not_fabricated_NPC"):
            return false
    return true

func _open_guide_npc(row: Dictionary, key: String, expected: String, xp: int) -> bool:
    if not await _open_npc(row):
        return false
    var count := int(_wire().get("guideReplyCount", 0))
    if not await _click_control(_choice_button(key)) or not await _wait_guide(expected, xp, count + 1):
        return false
    return _verify_guide_notice()

func _close_guide() -> bool:
    if not await _click_control(_panel1203().find_child("NewQuest1203Close", true, false) as Button):
        return false
    await _settle()
    return _check(_panel1203() == null, "guide_original_taskform_close")

func _open_explore() -> bool:
    var entry := business.find_child("NewQuest1203OpenExplore", true, false) as Button
    if not _check(entry != null and entry.is_visible_in_tree() and entry.text.contains("NEW") and entry.text.contains("未恢复原剧情") and entry.tooltip_text.contains("仅请求服务器核验，不完成探索"), "explicit_NEW_HUD_entry_only_requests_prompt"):
        return false
    var before := _guide_confirm_count("Explore")
    var count := int(_wire().get("guideReplyCount", 0))
    if not await _click_control(entry) or not await _wait_guide("Active", 270, count + 1):
        return false
    if not _check(_guide_reply().get("code") == "prompt" and _guide_reply().get("receipt") == null and _guide_view().get("explorationEvent") == null and _guide_confirm_count("Explore") == before, "entry_Open_and_prompt_do_not_confirm_or_progress"):
        return false
    return _verify_guide_notice(true)

func _verify_guide_receipt(action: String, delta: int, xp: int) -> bool:
    var reply := _guide_reply()
    var receipt: Dictionary = reply.get("receipt", {})
    var state := _guide_view()
    if not _check(reply.get("code") == "committed" and receipt.get("persistenceAcknowledged", false) and receipt.get("action") == action and int(receipt.get("experienceDelta", -1)) == delta and int(receipt.get("totalExperienceAfter", -1)) == xp and int(state.get("totalExperience", -1)) == xp and receipt.get("aggregateSha256") == state.get("aggregateSha256") and receipt.get("storeRevision") == state.get("storeRevision"), "guide_only_current_durable_receipt_confirms_action", {"action": action, "delta": delta, "total": xp}):
        return false
    _append_report("guide1203CurrentReceipts", receipt)
    return true

func _run_guide1203() -> void:
    _phase("actual1202_completed270_then_original13420_NEW1203_accept")
    if not await _click_control(_panel1202().find_child("NewQuest1202Close", true, false) as Button):
        return
    await _settle()
    if not await _open_guide_npc(plan["map1"]["verifier"], "quest:1203:publisher", "NotAccepted", 270):
        return
    var count := int(_wire().get("guideReplyCount", 0))
    if not await _click_control(_panel1203().find_child("NewQuest1203Accept", true, false) as Button) or not await _wait_guide("Active", 270, count + 1) or not _verify_guide_receipt("Accept", 0, 270):
        return
    if not await _close_guide():
        return
    _phase("native_normal_mouse_to_Guide2_arrival_not_completion")
    var before := _guide_confirm_count("Explore")
    if not await _walk_points(plan["guide"]["routes"][0]["mouseWaypoints"]):
        return
    if not await _wait_guide("Active", 270, 1, false):
        return
    if not _check(_guide_view().get("explorationEvent") == null and _guide_confirm_count("Explore") == before and _panel1203() == null, "arrival_alone_no_Open_no_Confirm_no_exploration"):
        return
    _phase("Guide2_Open_then_close_cancel_without_completion")
    if not await _open_explore() or not await _close_guide() or not await _wait_guide("Active", 270, 1, false):
        return
    if not _check(_guide_confirm_count("Explore") == before and _guide_view().get("explorationEvent") == null, "close_cancels_without_exploration_confirm"):
        return
    _phase("Guide2_Open_then_M_cancel_without_completion")
    if not await _open_explore():
        return
    _key(KEY_M)
    await _settle()
    if not _check(map_ui.visible and _panel1203() == null and _guide_confirm_count("Explore") == before, "M_cancels_Guide2_prompt_no_confirmation"):
        return
    _key(KEY_ESCAPE)
    await _settle()
    if not await _wait_guide("Active", 270, 1, false):
        return
    _phase("Guide2_10second_expiry_not_confirmation")
    if not await _open_explore():
        return
    var session := int(_wire().get("session", -1))
    await get_tree().create_timer(10.3).timeout
    if not await _wait_guide("Active", 270, 1, false):
        return
    if not _check(_panel1203() == null and _guide_confirm_count("Explore") == before and _guide_view().get("explorationEvent") == null and int(_wire().get("session", -2)) == session and _wire().get("connected", false), "10s_expiry_no_confirmation_same_transport"):
        return
    _phase("fresh_Guide2_prompt_explicit_NEW_confirmation")
    if not await _open_explore():
        return
    count = int(_wire().get("guideReplyCount", 0))
    if not await _click_control(_panel1203().find_child("NewQuest1203Explore", true, false) as Button) or not await _wait_guide("Ready", 270, count + 1) or not _verify_guide_receipt("Explore", 0, 270):
        return
    if not _check(_guide_confirm_count("Explore") == before + 1 and _guide_view().get("explorationEvent") != null, "only_explicit_fresh_confirmation_completed_NEW_condition"):
        return
    if not await _close_guide():
        return
    _phase("native_normal_mouse_to_source13548_explicit650_submit")
    if not await _walk_points(plan["guide"]["routes"][1]["mouseWaypoints"]):
        return
    if not await _open_guide_npc(plan["guide"]["verifier"], "quest:1203:verifier", "Ready", 270):
        return
    count = int(_wire().get("guideReplyCount", 0))
    if not await _click_control(_panel1203().find_child("NewQuest1203Submit", true, false) as Button) or not await _wait_guide("Completed", 920, count + 1) or not _verify_guide_receipt("Submit", 650, 920):
        return
    var reward := _panel1203().find_child("NewQuest1203Reward", true, false) as RichTextLabel
    var text := str(reward.get_meta("unity_source_text", "")) if reward != null else ""
    var submit := _panel1203().find_child("NewQuest1203Submit", true, false) as Button
    if not _check(text.contains("本次服务器已确认持久化：+650 Exp；总经验 920") and submit != null and submit.disabled, "TaskForm_actual650_receipt920_and_completed_disabled"):
        return
    if not await _close_guide() or not await _wait_guide("Completed", 920, 1, false):
        return
    if not _check(_guide_reply().get("code") == "state" and _guide_reply().get("receipt") == null and _guide_reply().get("prompt") == null, "completed_refresh_Read920_not_reissued_reward"):
        return
    await _run_all31_tour()

func _run_reopened_guide1203() -> void:
    _phase("actual_host_restart_initial_authenticated_Read920_no_new_receipt")
    if not await _wait_guide("Completed", 920, 1, false):
        return
    var entry := business.find_child("NewQuest1203OpenExplore", true, false) as Button
    if not _check(_guide_reply().get("code") == "state" and _guide_reply().get("prompt") == null and _guide_reply().get("receipt") == null and _panel1203() == null and (entry == null or not entry.is_visible_in_tree()) and _guide_confirm_count("Submit") == 0, "reopened_completed_Read920_is_not_new_reward_or_capability"):
        return
    var found := false
    for label in business.find_children("*", "Label", true, false):
        if label.is_visible_in_tree() and label.text.contains("当前总经验 920") and label.text.contains("非本次发奖凭证"):
            found = true
    if not _check(found, "reopened_public_status920_distinguishes_historical_state_from_new_receipt"):
        return
    if not await _verify_preserved_fourth_health():
        return
    report["requiresExternalHostRestartReceipt"] = true
    report["status"] = "PASS_PENDING_GUIDE_AUDIT"
    _finish(0)

func _damage_preserved_fourth_monster() -> bool:
    var entity := 100013304
    var row := _health_row(entity)
    if not await _wait_health(entity, 100, int(row.get("generation", -1))):
        return false
    if not await _wait_motion_quiescent():
        return false
    var before_hero := hero.global_position
    var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
    var before_target := actor.global_position
    var before_facing := (hero.get_node("SourceProjectionPose/Facing") as Node3D).rotation
    _record_motion_heading_context(entity)
    _motion_watch(entity,5.0)
    var before := int(_wire().get("combatResultCount", 0))
    if not _monster_click(entity) or not await _wait_wire("combatResultCount", before + 1, 5.0):
        return false
    if not _check(_wire().get("lastCombatResult", {}).get("code") == "Committed", "fourth_nonquest_monster_real_pointer_hit_committed"):
        return false
    if not await _wait_health(entity, 75, int(row["generation"])):
        return false
    if not await _motion_after_hit(entity,1,int(row["generation"]),-1,before_hero,before_target,before_facing):
        return false
    _append_report("preservedFourthMonster", {"stage": "initial", "row": _health_row(entity), "wireSeq": _wire().get("seq"), "snapshot": _wire().get("all31Health", {}).duplicate()})
    return true

func _verify_preserved_fourth_health() -> bool:
    var deadline := Time.get_ticks_msec() + 12000
    while not finished and Time.get_ticks_msec() < deadline:
        var row := _health_row(100013304)
        if int(row.get("hp", -1)) == 75:
            var actor := world.find_child("Actor_100013304", true, false) as Node3D
            if not _check(actor != null and not bool(actor.get("Dead")) and actor.is_visible_in_tree() and actor.get_node_or_null("SourceOverheadHealth") != null, "damaged_alive_fourth_monster_preserved_across_travel_or_restart"):
                return false
            _append_report("preservedFourthMonster", {"stage": phase, "row": row, "wireSeq": _wire().get("seq"), "snapshot": _wire().get("all31Health", {}).duplicate()})
            return true
        await get_tree().process_frame
    return _check(false, "fourth_monster_75_not_preserved", {"last": _health_row(100013304)})

func _observe_all31_map() -> bool:
    var deadline := Time.get_ticks_msec() + 15000
    var snapshot: Dictionary = {}
    while not finished and Time.get_ticks_msec() < deadline:
        snapshot = _wire().get("all31Health", {})
        if snapshot.get("verifiedComplete", false) and int(snapshot.get("mapId", -1)) == active_id and snapshot.get("mapEpoch") == _wire().get("position", {}).get("mapEpoch"):
            break
        await get_tree().process_frame
    if not _check(int(snapshot.get("mapId", -1)) == active_id and int(snapshot.get("runtimeMapId", -1)) == 1000000 + active_id and snapshot.get("verifiedComplete", false) and snapshot.get("mapEpoch") == _wire().get("position", {}).get("mapEpoch") and snapshot.get("session") == _wire().get("session") and _wire().get("all31HealthError") == null, "map_full_dynamic_health_admitted", {"mapId": active_id}):
        return false
    await _settle()
    var ids: Array = []
    var hp_ids: Array = []
    var portals: Array = []
    var bar_observations: Array = []
    for node in world.find_children("Actor_*", "Node3D", true, false):
        var id_text := str(node.name).trim_prefix("Actor_")
        if not id_text.is_valid_int():
            continue
        var entity := int(id_text)
        ids.append(entity)
        var bar := node.get_node_or_null("SourceOverheadHealth") as Control
        if bar != null:
            hp_ids.append(entity)
            var bounds: Rect2 = bar.get("ScreenBounds")
            bar_observations.append({"entityId": entity, "actorVisible": node.is_visible_in_tree(), "dead": bool(node.get("Dead")), "barVisible": bar.is_visible_in_tree(), "bounds": [bounds.position.x,bounds.position.y,bounds.size.x,bounds.size.y], "changedDraws": bar.get("ChangedDraws")})
    for carrier in world.find_children("PortalNpc_*", "Node3D", true, false):
        var spawn_text := str(carrier.name).trim_prefix("PortalNpc_")
        if spawn_text.is_valid_int():
            portals.append(int(spawn_text))
    var health_ids: Array = []
    for row in snapshot.get("rows", []):
        health_ids.append(int(row["entityId"]))
    var expected: Dictionary = {}
    for row in plan["expectedCoverage"]["maps"]:
        if int(row["mapId"]) == active_id:
            expected = row
    ids.sort(); hp_ids.sort(); portals.sort(); health_ids.sort()
    var wanted: Array = []
    for entity in expected["expectedActorEntityIds"]:
        if not _check((typeof(entity) == TYPE_FLOAT or typeof(entity) == TYPE_INT) and is_finite(float(entity)) and float(entity) == floorf(float(entity)) and float(entity) >= 1.0 and float(entity) <= 4294967295.0, "fixture_uint32_identity_before_normalization", {"field": "expectedActorEntityIds", "value": entity}):
            return false
        wanted.append(int(entity))
    wanted.sort()
    var wanted_hp: Array = []
    for entity in expected["eligibleEntityIds"]:
        if not _check((typeof(entity) == TYPE_FLOAT or typeof(entity) == TYPE_INT) and is_finite(float(entity)) and float(entity) == floorf(float(entity)) and float(entity) >= 1.0 and float(entity) <= 4294967295.0, "fixture_uint32_identity_before_normalization", {"field": "eligibleEntityIds", "value": entity}):
            return false
        wanted_hp.append(int(entity))
    wanted_hp.sort()
    var wanted_portals: Array = []
    for spawn in expected["expectedPortalCarrierSpawnIds"]:
        if not _check((typeof(spawn) == TYPE_FLOAT or typeof(spawn) == TYPE_INT) and is_finite(float(spawn)) and float(spawn) == floorf(float(spawn)) and float(spawn) >= 1.0 and float(spawn) <= 4294967295.0, "fixture_uint32_identity_before_normalization", {"field": "expectedPortalCarrierSpawnIds", "value": spawn}):
            return false
        wanted_portals.append(int(spawn))
    wanted_portals.sort()
    if not _check(ids == wanted and hp_ids == wanted_hp and health_ids == wanted_hp and portals == wanted_portals, "actual_all31_scene_population_exact_source_sets", {"mapId": active_id, "actualActors": ids, "expectedActors": wanted, "actualHP": hp_ids, "actualPortals": portals}):
        return false
    var readonly_ids: Array = []
    var readonly_observations: Array = []
    for entity in expected["readonlyEntityIds"]:
        if not _check((typeof(entity) == TYPE_FLOAT or typeof(entity) == TYPE_INT) and is_finite(float(entity)) and float(entity) == floorf(float(entity)) and float(entity) >= 1.0 and float(entity) <= 4294967295.0, "fixture_uint32_readonly_identity_before_normalization", {"value": entity}):
            return false
        readonly_ids.append(int(entity))
        var actor := world.find_child("Actor_" + str(int(entity)), true, false)
        if not _check(actor != null and actor.get_node_or_null("SourceOverheadHealth") == null and actor.has_meta("all31_readonly_reason"), "source_readonly_actor_has_reason_and_no_HP", {"entity": entity, "mapId": active_id}):
            return false
        var identity := actor.get_node_or_null("SourceIdentityName") as Label3D
        var reason := str(actor.get_meta("all31_readonly_reason", ""))
        if not _check(identity != null and not identity.text.is_empty() and identity.is_visible_in_tree() and not reason.is_empty(), "actual_readonly_source_identity_and_reason_present", {"entity": int(entity), "mapId": active_id}):
            return false
        readonly_observations.append({"entityId": int(entity), "sourceNumericId": entity, "actualName": identity.text, "identityVisibleInTree": identity.is_visible_in_tree(), "readonlyReason": reason, "hasHealthNode": false, "labelScreen": [camera.unproject_position(identity.global_position).x,camera.unproject_position(identity.global_position).y]})
    var entry := business.find_child("NewQuest1203OpenExplore", true, false) as Control
    if active_id != 1 and not _check(_task_panel() == null and _panel1202() == null and _panel1203() == null and (entry == null or not entry.is_visible_in_tree()), "task_execution_panels_not_carried_to_non_map1"):
        return false
    _append_report("all31MapObservations", {"mapId": active_id, "runtimeMapId": snapshot["runtimeMapId"], "mapEpoch": snapshot["mapEpoch"], "readonlyEntityIds": readonly_ids, "readonlyObservations": readonly_observations, "actorEntityIds": ids, "portalCarrierSpawnIds": portals, "hpEntityIds": hp_ids, "healthEntityIds": health_ids, "healthPageCount": maxi(1,ceili(float(health_ids.size())/32.0)), "snapshotSha256": snapshot["snapshotSha256"], "combatInstanceId": snapshot["combatInstanceId"], "bars": bar_observations, "wireSeq": _wire().get("seq")})
    return true

func _run_all31_tour() -> void:
    _phase("smoke_no_tasks_before_normal_UI_tour" if OS.get_environment("JX_ALL31_STAGE") == "smoke" else "map1_completed920_before_all31_normal_UI_tour")
    if not await _verify_preserved_fourth_health() or not await _observe_all31_map():
        return
    for row in plan["expectedCoverage"]["maps"]:
        var map_id := int(row["mapId"])
        if map_id == 1 or (OS.get_environment("JX_ALL31_STAGE") == "smoke" and map_id not in [2,36,67,168,170]):
            continue
        _phase("normal_worldmap_guide_travel_to_" + str(map_id))
        if not await _travel_all31(map_id, str(row["displayName"])) or not await _observe_all31_map():
            return
    _phase("normal_worldmap_return_map1_HP75")
    if not await _travel_all31(1, "新手村武林盟") or not await _verify_preserved_fourth_health():
        return
    var smoke := OS.get_environment("JX_ALL31_STAGE") == "smoke"
    if not await _wait_guide("NotAccepted" if smoke else "Completed", 0 if smoke else 920, 1, false):
        return
    report["status"] = "PASS_PENDING_ALL31_SMOKE_AUDIT" if smoke else "PASS_PENDING_GUIDE_AUDIT"
    _finish(0)
# all31 normal-input travel helper. Append to QA script; no product source changes.
# Uses only existing observer helpers: _check/_wire/_settle/_mount/_click_control,
# _clip_rect/_pointer_motion/_mouse/_key/_append_report, and business/map_ui/active_id.
# Search editing is ordinary focus + InputEventKey. Never assign text, emit a UI
# signal, call SelectPortal/Move/Travel, or write pendingPortal/position/epoch.
# Full snapshot authentication is independently performed by HealthEvidence.

func _all31_key_input(code: int, unicode_value: int = 0, control: bool = false) -> void:
    var press := InputEventKey.new()
    press.window_id = get_window().get_window_id()
    press.keycode = code
    press.unicode = unicode_value
    press.ctrl_pressed = control
    press.pressed = true
    Input.parse_input_event(press)
    Input.flush_buffered_events()
    var release := InputEventKey.new()
    release.window_id = get_window().get_window_id()
    release.keycode = code
    release.unicode = unicode_value
    release.ctrl_pressed = control
    release.pressed = false
    Input.parse_input_event(release)
    Input.flush_buffered_events()

func _all31_search_current_map(source_id: int) -> bool:
    var search := map_ui.find_child("WorldMapSearch", true, false) as LineEdit
    if not _check(search != null and search.is_visible_in_tree() and search.editable, "all31_search_real_lineedit_available"):
        return false
    var visible := search.get_global_rect().intersection(_clip_rect(search)).grow(-3)
    if not _check(visible.size.x >= 16 and visible.size.y >= 16, "all31_search_visible_hit_region"):
        return false
    var point := visible.get_center()
    _pointer_motion(point)
    await get_tree().process_frame
    var hover := get_viewport().gui_get_hovered_control()
    if not _check(hover == search or (hover != null and search.is_ancestor_of(hover)), "all31_search_normal_pointer_hover", {"hovered": str(hover.get_path()) if hover != null else ""}):
        return false
    _mouse(point)
    await _settle()
    if not _check(is_instance_valid(search) and search.has_focus(), "all31_search_mouse_obtained_focus"):
        return false
    # Modifier state belongs to delivered input events, not a private GUI edit.
    _all31_key_input(KEY_A, 0, true)
    _all31_key_input(KEY_BACKSPACE)
    await get_tree().process_frame
    if not _check(search.text == "", "all31_search_ctrl_a_backspace_cleared"):
        return false
    var wanted := str(source_id)
    for i in range(wanted.length()):
        if not _check(search.has_focus(), "all31_search_focus_retained_before_unicode"):
            return false
        var character := wanted.unicode_at(i)
        _all31_key_input(character, character)
        await get_tree().process_frame
    await _settle()
    _append_report("all31SearchInput", {"sourceMapId": source_id, "observedText": search.text,
        "normalFocus": search.has_focus(), "unicodeEvents": wanted.length(), "directTextSet": false, "signalEmit": false})
    return _check(search.text == wanted, "all31_search_exact_text_from_keyboard", {"expected": wanted, "actual": search.text})

func _all31_destination_button(source_id: int, destination_name: String) -> Button:
    var expected_first_line := "四海传送使 → " + destination_name
    var expected_button_name := "WorldMapPortal_" + str(0xE0000000 + source_id)
    var matches: Array[Button] = []
    # Every NEW guide destination has the same button name. Its actual parent
    # row's exact destination text is the discriminator, never first-name match.
    for node in map_ui.find_children("*", "Label", true, false):
        var label := node as Label
        if label == null or label.text.get_slice("\n", 0) != expected_first_line:
            continue
        if not label.text.contains("NEW-configured-map-guide-network-v1"):
            continue
        for sibling in label.get_parent().get_children():
            if sibling is Button and str(sibling.name) == expected_button_name:
                matches.append(sibling as Button)
    if not _check(matches.size() == 1, "all31_exact_destination_parent_row_unique", {"sourceMapId": source_id, "destination": destination_name, "matches": matches.size()}):
        return null
    var target: Button = matches[0]
    if not _check(not target.disabled and target.text == "前往传送NPC", "all31_destination_is_current_map_walk_request"):
        return null
    var row_texts: Array[String] = []
    for sibling in target.get_parent().get_children():
        if sibling is Label:
            row_texts.append(sibling.text)
    _append_report("all31TravelSelections", {"sourceMapId": source_id, "destinationName": destination_name,
        "buttonPath": str(target.get_path()), "parentRowPath": str(target.get_parent().get_path()),
        "parentRowTexts": row_texts, "buttonText": target.text, "disabled": target.disabled,
        "action": "normal pointer -> product pendingPortal/approach -> server-contact Travel"})
    return target

func _all31_transition_ground_probe(source_id: int, source_world_instance: int) -> Dictionary:
    # This observation can miss the bounded transport window. Misses are explicit
    # NOT_OBSERVED and never counted as a negative-input PASS.
    if not is_instance_valid(world) or world.get_instance_id() != source_world_instance or not world.is_visible_in_tree() or str(world.name) != "ConfiguredWorld_" + str(source_id):
        return {"status": "NOT_OBSERVED", "reason": "old_world_already_retired"}
    var obstacles := _ground_obstacles()
    if finished:
        return {"status": "FAILED", "reason": "public_mesh_bounds_invalid"}
    var rectangle := get_viewport().get_visible_rect().grow(-30)
    var chosen := Vector2.ZERO
    var found := false
    for iy in range(2, 9):
        for ix in range(1, 10):
            var screen := rectangle.position + rectangle.size * Vector2(ix / 10.0, iy / 10.0)
            if not _screen_safe(screen):
                continue
            var blocked := false
            for obstacle in obstacles:
                var obstacle_value: Variant = obstacle
                var obstacle_rect: Rect2 = obstacle_value["rect"] if obstacle_value is Dictionary else obstacle_value
                if obstacle_rect.has_point(screen):
                    blocked = true
                    break
            if blocked:
                continue
            # Product ground movement uses its camera/ground-plane projection,
            # not a PhysicsBody collider. Read that same plane, without sending
            # coordinates or calling movement/picking code directly.
            var ray_origin := camera.project_ray_origin(screen)
            var ray_direction := camera.project_ray_normal(screen)
            if absf(ray_direction.y) < 0.000001:
                continue
            var plane_hit := ray_origin + ray_direction * (-ray_origin.y / ray_direction.y)
            if not plane_hit.is_finite():
                continue
            chosen = screen
            found = true
            break
        if found:
            break
    if not found:
        return {"status": "NOT_OBSERVED", "reason": "no_unoccupied_current_map_ground_pixel"}
    if not is_instance_valid(world) or world.get_instance_id() != source_world_instance or not world.is_visible_in_tree():
        return {"status": "NOT_OBSERVED", "reason": "transition_window_closed_before_dispatch"}
    var before: Dictionary = _wire()
    _pointer_motion(chosen)
    _mouse(chosen)
    # Input dispatch is synchronous, but resulting wire sends can be scheduled.
    # Wait before inspecting counters; this sends no further input.
    await get_tree().create_timer(0.08).timeout
    var after: Dictionary = _wire()
    var no_command := int(after.get("moveCount", 0)) == int(before.get("moveCount", 0)) and int(after.get("combatAttackCount", 0)) == int(before.get("combatAttackCount", 0))
    _check(no_command, "all31_transition_real_ground_click_no_move_or_attack", {"beforeMove": before.get("moveCount", 0), "afterMove": after.get("moveCount", 0), "beforeAttack": before.get("combatAttackCount", 0), "afterAttack": after.get("combatAttackCount", 0)})
    return {"status": "PASS" if no_command else "FAIL", "sourceMapId": source_id,
        "oldWorldInstance": source_world_instance, "screen": [chosen.x, chosen.y],
        "beforeWireSeq": before.get("seq", 0), "afterWireSeq": after.get("seq", 0),
        "moveDelta": int(after.get("moveCount", 0)) - int(before.get("moveCount", 0)),
        "attackDelta": int(after.get("combatAttackCount", 0)) - int(before.get("combatAttackCount", 0)),
        "ordinaryPointerInput": true, "actualCameraGroundPlaneRead": true}

func _travel_all31(map_id: int, map_name: String) -> bool:
    var source_world_instance := world.get_instance_id()
    var transition_probe_done := false
    var before: Dictionary = _wire()
    var before_position: Dictionary = before.get("position", {}).duplicate(true)
    var source_id := int(before_position.get("clientMapId", 0))
    var epoch := int(before_position.get("mapEpoch", 0))
    var session := int(before.get("session", 0))
    var travel_count := int(before.get("travelCount", 0))
    var wire_sequence := int(before.get("seq", 0))
    var move_count := int(before.get("moveCount", 0))
    if not _check(source_id == active_id and source_id > 0 and map_id != source_id and epoch > 0 and before.get("connected", false), "all31_travel_current_scope_before_input"):
        return false
    if not is_instance_valid(map_ui):
        map_ui = business.find_child("ConfiguredWorldMap", true, false) as Control
    if not _check(map_ui != null, "all31_worldmap_control_exists"):
        return false
    if not map_ui.is_visible_in_tree():
        _key(KEY_M)
        Input.flush_buffered_events()
        await _settle()
    if not _check(map_ui.is_visible_in_tree(), "all31_worldmap_opened_by_normal_M"):
        return false
    if not await _all31_search_current_map(source_id):
        return false
    var source_button := map_ui.find_child("WorldMapSelect_" + str(source_id), true, false) as Button
    if not await _click_control(source_button):
        return false
    # Opening the source-map detail is read-only. The row button below delegates
    # approach and <=1.8 client trigger / <=2 server contact checks to the product.
    var button := _all31_destination_button(source_id, map_name)
    if button == null or not await _click_control(button):
        return false
    if not _check(not map_ui.is_visible_in_tree(), "all31_destination_click_closed_worldmap_for_approach"):
        return false
    var deadline := Time.get_ticks_msec() + 120000
    var last_source_position: Dictionary = before_position
    while not finished and Time.get_ticks_msec() < deadline:
        var wire: Dictionary = _wire()
        var position: Dictionary = wire.get("position", {})
        if not _check(int(wire.get("session", 0)) == session and wire.get("connected", false), "all31_travel_same_transport_scope"):
            return false
        if not _check(wire.get("all31HealthError") == null, "all31_travel_health_independent_verifier_no_error", {"error": wire.get("all31HealthError")}):
            return false
        if int(position.get("clientMapId", 0)) == source_id and int(position.get("mapEpoch", 0)) == epoch:
            last_source_position = position.duplicate(true)
        if not transition_probe_done and int(wire.get("travelCount", 0)) > travel_count:
            transition_probe_done = true
            var transition: Dictionary = await _all31_transition_ground_probe(source_id, source_world_instance)
            _append_report("all31TransitionGroundInput", transition)
            if finished:
                return false
            wire = _wire()
            position = wire.get("position", {})
        var target_position := int(position.get("clientMapId", 0)) == map_id and int(position.get("mapEpoch", 0)) == epoch + 1
        if target_position:
            if not _check(int(wire.get("travelCount", 0)) == travel_count + 1, "all31_one_normal_travel_request_per_hop"):
                return false
            if not await _mount(map_id):
                return false
            var health: Dictionary = _wire().get("all31Health", {})
            # _mount can precede receipt of all30 pages on map36. Keep waiting;
            # no early pass on a stale prior-map complete snapshot or metadata.
            if health.get("verifiedComplete", false) and int(health.get("mapId", 0)) == map_id and int(health.get("runtimeMapId", 0)) == 1000000 + map_id and int(health.get("mapEpoch", 0)) == epoch + 1 and int(health.get("session", 0)) == session and int(health.get("wireSeq", 0)) > wire_sequence:
                var final_wire: Dictionary = _wire()
                _append_report("all31NormalTravelHops", {"fromMapId": source_id, "toMapId": map_id,
                    "oldEpoch": epoch, "newEpoch": epoch + 1, "session": session,
                    "beforePosition": before_position, "lastObservedSourcePosition": last_source_position,
                    "afterPosition": final_wire.get("position", {}),
                    "normalMoveRequests": int(final_wire.get("moveCount", 0)) - move_count,
                    "normalTravelRequests": int(final_wire.get("travelCount", 0)) - travel_count,
                    "completeHealthRows": health.get("rows", []).size(),
                    "completeHealthSha256": health.get("snapshotSha256", ""),
                    "completeHealthWireSeq": health.get("wireSeq", 0),
                    "resourceWorldNode": str(world.get_path()), "directProductMethodCalled": false,
                    "contactProof": "replay each actual 63004 against its preceding source 63003; no inferred contact from final destination"})
                return _check(int(final_wire.get("position", {}).get("clientMapId", 0)) == map_id and int(final_wire.get("position", {}).get("mapEpoch", 0)) == epoch + 1, "all31_new_epoch_world_and_full_verified_health_ready")
        await get_tree().create_timer(0.025).timeout
    return _check(false, "all31_normal_travel_mount_or_health_timeout", {"fromMapId": source_id, "toMapId": map_id, "beforeEpoch": epoch, "wire": _wire()})

func _motion_pose(node: Node3D) -> Dictionary:
    var p := node.position
    var r := node.quaternion
    var s := node.scale
    return {"name": str(node.name), "path": str(node.get_path()), "position": [p.x,p.y,p.z], "rotation": [r.x,r.y,r.z,r.w], "scale": [s.x,s.y,s.z]}


func _motion_capture_actor(actor: Node3D) -> void:
    var request := int(actor.get_meta("new_world_motion_request", -1))
    if request < 0:
        return
    var key := str(actor.get_instance_id()) + ":" + str(request)
    var now := Time.get_ticks_msec()
    var visibility_changed := not motion_visibility_state.has(key) or bool(motion_visibility_state[key])!=actor.visible
    if not visibility_changed and now - int(motion_last_sample.get(key, -1000)) < 75:
        return
    motion_visibility_state[key]=actor.visible
    motion_last_sample[key] = now
    var skeletons: Array = []
    for skeleton in actor.find_children("*", "Skeleton3D", true, false):
        var bones: Array = []
        for index in range(skeleton.get_bone_count()):
            var p: Vector3 = skeleton.get_bone_pose_position(index)
            var r: Quaternion = skeleton.get_bone_pose_rotation(index)
            var s: Vector3 = skeleton.get_bone_pose_scale(index)
            bones.append({"name": skeleton.get_bone_name(index), "position": [p.x,p.y,p.z], "rotation": [r.x,r.y,r.z,r.w], "scale": [s.x,s.y,s.z]})
        skeletons.append({"path": str(skeleton.get_path()), "bones": bones})
    var nodes: Array = []
    for node in actor.find_children("*", "Node3D", true, false):
        if not node is BoneAttachment3D and (str(node.name).begins_with("Bip") or str(node.name) in ["$wing","$youshou","$zuoshou"]):
            nodes.append(_motion_pose(node))
    var sampler := actor.get_node_or_null("NewWorldServerReceiptUnarmed")
    var sampler_info: Variant = null
    if sampler != null:
        sampler_info = {"age": sampler.get("Age"), "boundTracks": sampler.get("BoundTrackCount"), "finished": sampler.get("Finished")}
    var anims := actor.find_children("*", "AnimationPlayer", true, false)
    var anim_info: Dictionary = {}
    if not anims.is_empty():
        var animation_player: AnimationPlayer = anims[0]
        var clip := str(animation_player.current_animation)
        anim_info = {"playerInstanceId":animation_player.get_instance_id(),"name": clip, "position": animation_player.current_animation_position if not clip.is_empty() else 0.0, "length": animation_player.current_animation_length if not clip.is_empty() else 0.0, "playing": animation_player.is_playing(), "tracks": animation_player.get_animation(clip).get_track_count() if not clip.is_empty() else 0}
        var channels: Array = []
        if not clip.is_empty():
            var imported: Animation = animation_player.get_animation(clip)
            for index in range(imported.get_track_count()):
                channels.append({"path":str(imported.track_get_path(index)),"kind":imported.track_get_type(index),"keys":imported.track_get_key_count(index)})
        anim_info["channels"]=channels
    var facing := actor.get_node_or_null("SourceProjectionPose/Facing") as Node3D
    var p := actor.global_position
    var f := facing.rotation if facing != null else Vector3.ZERO
    var render_meshes: Array = []
    for mesh in actor.find_children("*","MeshInstance3D",true,false):
        render_meshes.append({"path":str(mesh.get_path()),"sortingUseAabbCenter":mesh.sorting_use_aabb_center,"sortingOffset":mesh.sorting_offset,"globalOrigin":[mesh.global_position.x,mesh.global_position.y,mesh.global_position.z]})
    motion_observation_order+=1
    _append_report("motionPoseSamples", {"observationOrder":motion_observation_order,"actorInstanceId":actor.get_instance_id(),"t": now-started,"frame": Engine.get_process_frames(),"wireSeq": _wire().get("seq",0),"actorEntity": int(actor.get("EntityId")),"request":request,"motionLife":str(actor.get_meta("all31_motion_life","")),"motionGeneration":actor.get_meta("new_world_motion_target_life",-1),"motionMapId":actor.get_meta("all31_motion_map",-1),"motionRuntimeMapId":actor.get_meta("all31_motion_runtime_map",-1),"motionCombatInstanceId":str(actor.get_meta("all31_motion_instance","")),"motionCheckpoint":str(actor.get_meta("all31_motion_checkpoint","")),"session":_wire().get("session",0),"motionMapEpoch":actor.get_meta("new_world_motion_map_epoch",-1),"motionConnection":actor.get_meta("new_world_motion_connection",-1),"motionCombatRevision":actor.get_meta("new_world_motion_combat_revision",-1),"source":str(actor.get_meta("new_world_motion_source","")),"cancelled":actor.get_meta("new_world_motion_cancelled",false),"logicalPosition":[p.x,p.y,p.z],"scale":[actor.scale.x,actor.scale.y,actor.scale.z],"facingRotation":[f.x,f.y,f.z],"sampler":sampler_info,"animation":anim_info,"skeletons":skeletons,"nodes":nodes,"actorVisible":actor.visible,"dead":actor.get("Dead"),"motionDiagnostic":actor.get("NewWorldSourceMotionDiagnostic"),"visibilityTransition":visibility_changed,"health":_health_row(int(actor.get("EntityId"))),"renderMeshes":render_meshes,"feetSortingSourceZ":-actor.global_position.z})


func _motion_collect() -> void:
    if not is_instance_valid(hero) or motion_watch_until < Time.get_ticks_msec():
        return
    _motion_capture_actor(hero)
    for entity in motion_watch_entities:
        var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
        if actor != null:
            _motion_capture_actor(actor)


func _motion_watch(entity: int, seconds: float = 1.3) -> void:
    motion_watch_until = Time.get_ticks_msec()+int(seconds*1000)
    if not motion_watch_entities.has(entity):
        motion_watch_entities.append(entity)
    var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
    if actor!=null:
        for player in actor.find_children("*","AnimationPlayer",true,false):
            var observer := _observe_motion_animation_finished.bind(actor,player)
            if not player.animation_finished.is_connected(observer):
                player.animation_finished.connect(observer)


func _verify_motion_hero() -> bool:
    var labels := hero.find_children("*", "Label3D", true, false)
    var pose := hero.get_node_or_null("SourceProjectionPose") as Node3D
    var facing := hero.get_node_or_null("SourceProjectionPose/Facing") as Node3D
    var label := hero.get_node_or_null("NewWorldMotionHeroName") as Label3D
    var ring_count := 0
    for mesh in hero.find_children("*","MeshInstance3D",true,false):
        if mesh.mesh is TorusMesh:
            ring_count += 1
    var observation := {"native":hero.get("NativePresentation"),"modelPath":hero.get("ModelPath"),"scale":[hero.scale.x,hero.scale.y,hero.scale.z],"labelCount":labels.size(),"extraRingCount":ring_count,"projectionDegrees":[pose.rotation_degrees.x,pose.rotation_degrees.y,pose.rotation_degrees.z] if pose != null else [],"labelPosition":[label.position.x,label.position.y,label.position.z] if label != null else [],"labelPriority":label.render_priority if label != null else -1,"labelOutlinePriority":label.outline_render_priority if label != null else -1,"logicalFeetAnchor":[hero.global_position.x,hero.global_position.y,hero.global_position.z],"gpuPixelsVerified":false}
    _append_report("motionHeroPresentation",observation)
    return _check(hero.get("NativePresentation") == true and str(hero.get("ModelPath")).contains("player_unity_1011.gltf") and hero.scale.is_equal_approx(Vector3.ONE) and pose != null and absf(pose.rotation_degrees.x+60)<0.001 and facing != null and labels.size()==1 and label != null and label.render_priority==110 and label.outline_render_priority==109 and label.position.is_equal_approx(Vector3(0,.08,-1.12)) and hero.get_node_or_null("SourceOverheadHealth")==null and ring_count==0,"explicit_native_hero_scale_projection_single_prior_style_name_no_extra_hp",observation)


func _wait_cooldown_positive_pose_coverage(entity: int) -> bool:
    # This is a read-only evidence gate, not a shortened numerical oracle.
    # Both actual samplers must already have two active snapshots spanning .04s.
    var request := int(_wire()["lastCombatResult"]["requestSequence"])
    var deadline := Time.get_ticks_msec()+1500
    while not finished and Time.get_ticks_msec()<deadline:
        var ranges: Dictionary = {}
        for sample in report.get("motionPoseSamples",[]):
            if int(sample.get("request",-1))!=request or bool(sample.get("cancelled",false)):
                continue
            var entity_id := int(sample.get("actorEntity",0))
            if entity_id!=1 and entity_id!=entity:
                continue
            var at := -1.0
            if entity_id==1 and sample.get("sampler") is Dictionary and not bool(sample["sampler"].get("finished",true)):
                at=float(sample["sampler"]["age"])
            elif entity_id==entity and bool(sample.get("animation",{}).get("playing",false)) and str(sample["animation"].get("name","")).ends_with("hurt"):
                at=float(sample["animation"]["position"])
            if at<0:
                continue
            if not ranges.has(entity_id):
                ranges[entity_id]={"count":0,"first":at,"last":at}
            ranges[entity_id]["count"]+=1
            ranges[entity_id]["last"]=at
        var enough := true
        for id in [1,entity]:
            var r: Dictionary=ranges.get(id,{})
            enough= enough and int(r.get("count",0))>=2 and float(r.get("last",0))-float(r.get("first",0))>=.04
        if enough:
            _append_report("motionCooldownPositiveCoverage",{"request":request,"entity":entity,"actualPoseRanges":ranges,"wireSeq":_wire().get("seq",0),"minimumSpanSeconds":.04})
            return true
        await get_tree().process_frame
    return _check(false,"cooldown_probe_requires_original_positive_numeric_pose_coverage",{"request":request,"entity":entity})


func _motion_after_hit(entity: int, hit: int, generation: int, killed_before: int, before_hero: Vector3, before_target: Vector3, before_facing: Vector3) -> bool:
    var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
    if killed_before==0 and hit==1:
        if not await _wait_cooldown_positive_pose_coverage(entity):
            return false
    else:
        await get_tree().create_timer(0.18).timeout
    var sample := {"entity":entity,"hit":hit,"heroBefore":[before_hero.x,before_hero.y,before_hero.z],"heroAfter":[hero.global_position.x,hero.global_position.y,hero.global_position.z],"targetBefore":[before_target.x,before_target.y,before_target.z],"targetAfter":[actor.global_position.x,actor.global_position.y,actor.global_position.z],"serverHp":_health_row(entity),"heroSamplerPresent":hero.get_node_or_null("NewWorldServerReceiptUnarmed")!=null}
    var after_facing := (hero.get_node("SourceProjectionPose/Facing") as Node3D).rotation
    sample["facingBefore"]=[before_facing.x,before_facing.y,before_facing.z]
    sample["facingAfter"]=[after_facing.x,after_facing.y,after_facing.z]
    _append_report("motionLogicalInvariants",sample)
    if not _verify_motion_facing(entity, before_facing, after_facing, killed_before==2 and hit==1):
        return false
    if not _check(hero.global_position.distance_to(before_hero)<0.00001 and actor.global_position.distance_to(before_target)<0.00001 and int(_health_row(entity)["hp"])==100-hit*25,"source_motion_no_logical_root_motion_or_local_HP",sample):
        return false
    if killed_before==2 and hit==1:
        return _check(hero.get_node_or_null("NewWorldServerReceiptUnarmed")==null and bool(hero.get_meta("new_world_motion_cancelled",false)) and int(_health_row(entity)["hp"])==75,"late_authentic_receipt_after_normal_map_cancel_updates_HP_but_cannot_reanimate")
    var diagnostic := _motion_actor_diagnostic(actor)
    diagnostic["heroDiagnostic"] = str(hero.get("NewWorldSourceMotionDiagnostic"))
    diagnostic["heroBoundTracks"] = int(hero.get_meta("new_world_motion_bound_tracks",0))
    diagnostic["retainedSourceChannelsNumericallyAudited"] = 99
    diagnostic["expectedGodotImportedTracks"] = 25 if hit==4 else 22
    diagnostic["mainDiagnostic"] = str(business.find_child("NewConfiguredWorldMain",true,false).get_meta("new_world_source_motion","")) if business.find_child("NewConfiguredWorldMain",true,false)!=null else "not_named"
    _append_report("motionActorDiagnostics",diagnostic)
    if not _check(hero.get_node_or_null("NewWorldServerReceiptUnarmed")!=null and int(hero.get_meta("new_world_motion_bound_tracks",0))==123 and int(actor.get_meta("new_world_motion_bound_tracks",0))==(25 if hit==4 else 22),"actual_source_sampler_and_exact_optimized_import_contract_mounted",diagnostic):
        return false
    if killed_before==0 and hit==1:
        var request := int(hero.get_meta("new_world_motion_request",-1))
        var attacks := int(_wire().get("combatAttackCount",0))
        var results := int(_wire().get("combatResultCount",0))
        var accepted_attack: Dictionary = _wire()["combatAttacks"][-1]
        if not _monster_click(entity) or not await _wait_wire("combatAttackCount",attacks+1,3) or not await _wait_wire("combatResultCount",results+1,3):
            return false
        await get_tree().create_timer(.1).timeout
        var rejected: Dictionary = _wire()["lastCombatResult"]
        var negative_attack: Dictionary = _wire()["combatAttacks"][-1]
        var interval_ms := (float(negative_attack["seconds"])-float(accepted_attack["seconds"]))*1000.0
        var timing := {"acceptedRequest":accepted_attack,"negativeRequest":negative_attack,"actualWireIntervalMilliseconds":interval_ms,"serverCooldownMilliseconds":750,"result":rejected,"clockOrProductModified":false}
        _append_report("motionCooldownNegativeTiming",timing)
        if not _check(interval_ms>0 and interval_ms<750,"actual_normal_mouse_cooldown_negative_inside_server_window",timing):
            return false
        if not _check(rejected.get("code")=="Rejected:cooldown" and int(rejected.get("requestSequence",-1))==int(negative_attack["payload"]["requestSequence"]) and int(negative_attack["payload"]["entityId"])==entity and int(hero.get_meta("new_world_motion_request",-1))==request and hero.get_node_or_null("NewWorldServerReceiptUnarmed")==null and bool(hero.get_meta("new_world_motion_cancelled",false)) and int(_health_row(entity)["hp"])==75,"normal_mouse_rejected_attack_cancels_old_owner_no_new_motion_no_HP",{"result":rejected}):
            return false
    if hit==4:
        if killed_before==1:
            motion_first_death_time=Time.get_ticks_msec()-180
            motion_first_dead_entity=entity
            motion_first_dead_generation=generation
        if killed_before==2:
            var deadline := Time.get_ticks_msec()+3000
            while Time.get_ticks_msec()<deadline and int(_health_row(motion_first_dead_entity).get("generation",-1))==motion_first_dead_generation:
                await get_tree().process_frame
            if not await _wait_distant_respawn(motion_first_dead_entity,motion_first_dead_generation+1):
                return false
            var respawned_actor := world.find_child("Actor_"+str(motion_first_dead_entity),true,false) as Node3D
            if not _check(respawned_actor!=null and not bool(respawned_actor.get("Dead")) and respawned_actor.visible,"other_respawn_complete_snapshot_actually_applied_before_corpse_assertion"):
                return false
            var elapsed := float(Time.get_ticks_msec()-motion_second_death_time)/1000.0
            var death_player: AnimationPlayer = actor.find_children("*","AnimationPlayer",true,false)[0]
            var clip_position := death_player.current_animation_position
            var clip_length := death_player.current_animation_length
            if not _check(int(_health_row(motion_first_dead_entity).get("generation",-1))==motion_first_dead_generation+1 and actor.visible and bool(actor.get("Dead")) and str(death_player.current_animation).ends_with("death") and death_player.is_playing() and clip_position<clip_length,"unrelated_respawn_full_HP_snapshot_preserves_active_same_life_corpse",{"wallElapsed":elapsed,"actualClipPosition":clip_position,"actualClipLength":clip_length,"otherHealth":_health_row(motion_first_dead_entity),"corpseHealth":_health_row(entity)}):
                return false
        if killed_before==2:
            var attack_count := int(_wire().get("combatAttackCount",0))
            var move_count := int(_wire().get("moveCount",0))
            if not _dead_corpse_click(entity):
                return false
            if not await _wait_wire("moveCount",move_count+1,3):
                return false
            var ground: Dictionary = _wire()["moves"][-1]["payload"]
            var arrival_deadline := Time.get_ticks_msec()+6000
            while Time.get_ticks_msec()<arrival_deadline:
                var position: Dictionary = _wire().get("position",{})
                if Vector2(float(position.get("x",999)),float(position.get("z",999))).distance_to(Vector2(float(ground["targetX"]),float(ground["targetZ"])))<.02:
                    break
                await get_tree().process_frame
            if not _check(int(_wire().get("combatAttackCount",0))==attack_count and int(_health_row(entity)["hp"])==0 and not actor.visible,"normal_mouse_on_visible_server_dead_corpse_is_ground_not_attack_and_cancels_old_owner",{"move":ground}):
                return false
        await get_tree().create_timer(1.15).timeout
        if not _check(not actor.visible and bool(actor.get("Dead")) and hero.get_node_or_null("NewWorldServerReceiptUnarmed")==null and int(_health_row(entity)["hp"])==0,"source_clip_natural_expiry_hides_dead_corpse_without_gameplay_event" if killed_before<2 else "normal_input_cancellation_keeps_dead_corpse_hidden_without_gameplay_event"):
            return false
        if killed_before==2:
            var revived := world.find_child("Actor_"+str(motion_first_dead_entity),true,false) as Node3D
            if not _check(revived.visible and not bool(revived.get("Dead")) and bool(revived.get_meta("new_world_motion_cancelled",false)) and int(_health_row(motion_first_dead_entity)["generation"])==motion_first_dead_generation+1,"respawned_life_remains_visible_after_old_corpse_timer_and_owner_retire"):
                return false
    return true


func _dead_corpse_click(entity: int) -> bool:
    var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
    var label := actor.get_node_or_null("SourceIdentityName") as Label3D
    if not _check(actor.visible and bool(actor.get("Dead")) and label!=null and label.is_visible_in_tree(),"dead_corpse_is_visible_before_normal_pointer"):
        return false
    var anchor := camera.unproject_position(label.global_position)
    var obstacles := _ground_obstacles(entity)
    for dx in [0.0,-30.0,30.0,-60.0,60.0]:
        for dy in [0.0,-10.0,10.0]:
            var point := anchor+Vector2(dx,dy)
            var clear := _screen_safe(point)
            for rectangle in obstacles:
                if rectangle.has_point(point):
                    clear=false
                    break
            if clear:
                _append_report("deadCorpseClicks",{"entity":entity,"screen":[point.x,point.y],"sourceNameAnchor":[anchor.x,anchor.y],"otherVisibleObstacleCount":obstacles.size(),"wireBefore":_wire().get("seq",0),"normalPickerUnmodified":true})
                _mouse(point)
                return not finished
    return _check(false,"no_unobstructed_visible_corpse_name_pixel")


func _motion_actor_diagnostic(actor: Node3D) -> Dictionary:
    var clips: Array = []
    for animation_player in actor.find_children("*","AnimationPlayer",true,false):
        for clip in animation_player.get_animation_list():
            var animation: Animation = animation_player.get_animation(clip)
            clips.append({"name":str(clip),"tracks":animation.get_track_count(),"length":animation.length})
    return {"entity":actor.get("EntityId"),"native":actor.get("NativePresentation"),"modelPath":actor.get("ModelPath"),"dead":actor.get("Dead"),"diagnostic":actor.get("NewWorldSourceMotionDiagnostic"),"boundTracks":actor.get_meta("new_world_motion_bound_tracks",-1),"actualClips":clips}


func _wait_distant_respawn(entity: int, generation: int) -> bool:
    var deadline := Time.get_ticks_msec()+3000
    while not finished and Time.get_ticks_msec()<deadline:
        var actor := world.find_child("Actor_"+str(entity),true,false) as Node3D
        var row := _health_row(entity)
        var bar := actor.get_node_or_null("SourceOverheadHealth") as Control if actor!=null else null
        if int(row.get("generation",-1))==generation and int(row.get("hp",-1))==100 and actor!=null and actor.visible and not bool(actor.get("Dead")) and bar!=null:
            var anchor := actor.global_position+Vector3(0,.08,-1.12)
            var point := camera.unproject_position(anchor)
            var unit := camera.unproject_position(anchor+camera.global_basis.x.normalized()*.007)
            var scale := point.distance_to(unit)
            var bounds := Rect2(point-Vector2(50,2.5)*scale,Vector2(100,5)*scale)
            var viewport := get_viewport().get_visible_rect()
            var expected_visible := not camera.is_position_behind(anchor) and viewport.intersects(bounds,true)
            var observation := {"entity":entity,"row":row,"actorVisible":actor.is_visible_in_tree(),"dead":actor.get("Dead"),"barVisible":bar.is_visible_in_tree(),"expectedBarVisibleFromViewport":expected_visible,"projectedBounds":[bounds.position.x,bounds.position.y,bounds.size.x,bounds.size.y],"viewport":[viewport.position.x,viewport.position.y,viewport.size.x,viewport.size.y],"gpuPixelsVerified":false}
            _append_report("distantRespawnViewportObservations",observation)
            return _check(bar.is_visible_in_tree()==expected_visible,"distant_authoritative_respawn_actor_applied_bar_matches_viewport_culling",observation)
        await get_tree().process_frame
    return _check(false,"distant_respawn_actual_actor_application_timeout",{"entity":entity,"row":_health_row(entity)})


func _observe_motion_animation_finished(clip_name: StringName, actor: Node3D, player: AnimationPlayer) -> void:
    # Listener only. Never emit animation_finished, invoke gameplay actions, seek,
    # advance, stop or alter any animation. Completion comes from Godot playback.
    if finished or not is_instance_valid(actor) or not is_instance_valid(player):
        return
    var clip := player.get_animation(clip_name)
    motion_observation_order+=1
    _append_report("motionAnimationFinishedEvents",{"event":"animation_finished","observationOrder":motion_observation_order,"t":Time.get_ticks_msec()-started,"frame":Engine.get_process_frames(),"wireSeq":_wire().get("seq",0),"actorEntity":actor.get("EntityId"),"actorInstanceId":actor.get_instance_id(),"playerInstanceId":player.get_instance_id(),"clip":str(clip_name),"sourceClipLength":clip.length,"runtimeTracks":clip.get_track_count(),"request":actor.get_meta("new_world_motion_request",-1),"motionLife":str(actor.get_meta("all31_motion_life","")),"motionGeneration":actor.get_meta("new_world_motion_target_life",-1),"motionMapId":actor.get_meta("all31_motion_map",-1),"motionRuntimeMapId":actor.get_meta("all31_motion_runtime_map",-1),"motionCombatInstanceId":str(actor.get_meta("all31_motion_instance","")),"motionCheckpoint":str(actor.get_meta("all31_motion_checkpoint","")),"session":_wire().get("session",0),"motionMapEpoch":actor.get_meta("new_world_motion_map_epoch",-1),"motionConnection":actor.get_meta("new_world_motion_connection",-1),"motionCombatRevision":actor.get_meta("new_world_motion_combat_revision",-1),"source":actor.get_meta("new_world_motion_source",""),"cancelled":actor.get_meta("new_world_motion_cancelled",false),"actorVisibleAtSignal":actor.visible,"deadAtSignal":actor.get("Dead"),"playingAtSignal":player.is_playing(),"animationPositionAtSignal":player.current_animation_position if not str(player.current_animation).is_empty() else 0.0,"currentAnimationAfterSignal":str(player.current_animation)})

func _record_motion_heading_context(entity: int) -> void:
    var target := world.find_child("Actor_"+str(entity),true,false) as Node3D
    var parent := hero.get_parent() as Node3D
    var local := parent.to_local(target.global_position)
    var delta := local-hero.position
    var transform := parent.global_transform
    motion_heading_context[entity] = {"entity":entity,"targetGlobal":[target.global_position.x,target.global_position.y,target.global_position.z],"targetLocal":[local.x,local.y,local.z],"heroLocal":[hero.position.x,hero.position.y,hero.position.z],"parentBasis":[[transform.basis.x.x,transform.basis.x.y,transform.basis.x.z],[transform.basis.y.x,transform.basis.y.y,transform.basis.y.z],[transform.basis.z.x,transform.basis.z.y,transform.basis.z.z]],"parentOrigin":[transform.origin.x,transform.origin.y,transform.origin.z],"desiredHeading":atan2(-delta.x,-delta.z),"beforeWireSeq":_wire().get("seq",0)}

func _verify_motion_facing(entity: int, before: Vector3, after: Vector3, cancelled: bool) -> bool:
    var context: Dictionary = motion_heading_context[entity].duplicate(true)
    var desired := float(context["desiredHeading"])
    var before_error := absf(wrapf(before.y-desired,-PI,PI))
    var after_error := absf(wrapf(after.y-desired,-PI,PI))
    context["facingBefore"]=[before.x,before.y,before.z]
    context["facingAfter"]=[after.x,after.y,after.z]
    context["beforeAngularError"]=before_error
    context["afterAngularError"]=after_error
    context["cancelledLateReceipt"]=cancelled
    context["request"]=_wire().get("combatAttacks",[])[-1]["payload"]["requestSequence"]
    context["session"]=_wire().get("session",0)
    context["afterWireSeq"]=_wire().get("seq",0)
    context["actualFacingNodePath"]=str(hero.get_node("SourceProjectionPose/Facing").get_path())
    _append_report("motionFacingObservations",context)
    if cancelled:
        return true # No new FacePoint intent is required for a retired receipt.
    return _check(after_error<=before_error+0.00001 and (before_error<0.02 or after_error<before_error-0.0001),"actual_native_Facing_converges_towards_target_without_root_motion",context)

func _wait_motion_quiescent() -> bool:
    # Isolate animation from residual normal navigation interpolation. Read only;
    # never snap the hero, clear a path, or rewrite buffered movement state.
    var deadline := Time.get_ticks_msec()+5000
    var wait_before_hero := hero.global_position
    var wait_before_server: Dictionary = _wire().get("position",{}).duplicate(true)
    var wait_before_error := Vector2(wait_before_hero.x,wait_before_hero.z).distance_to(Vector2(float(wait_before_server.get("x",0.0)),-float(wait_before_server.get("z",0.0))))
    var stable_since := -1
    var stable_frames := 0
    var previous := hero.global_position
    var previous_server := Vector2(INF,INF)
    while not finished and Time.get_ticks_msec()<deadline:
        var pose: Dictionary = _wire().get("position",{})
        if not pose.is_empty():
            var server := Vector2(float(pose["x"]),-float(pose["z"]))
            var actual := Vector2(hero.global_position.x,hero.global_position.z)
            var moves: Array = _wire().get("moves",[])
            var endpoint_match := not moves.is_empty() and _distance_payload(moves[-1]["payload"],pose)<0.00001
            var stationary := endpoint_match and actual.distance_to(server)<0.00001 and hero.global_position.distance_to(previous)<0.000001 and server.distance_to(previous_server)<0.000001
            if stationary:
                if stable_since<0:
                    stable_since=Time.get_ticks_msec()
                stable_frames+=1
                if stable_frames>=3 and Time.get_ticks_msec()-stable_since>=200:
                    _append_report("motionQuiescentBaselines",{"waitBeforeActualHero":[wait_before_hero.x,wait_before_hero.y,wait_before_hero.z],"waitBeforeServer":wait_before_server,"waitBeforeResidual":wait_before_error,"wireSeq":_wire().get("seq",0),"server":pose,"actualHero":[hero.global_position.x,hero.global_position.y,hero.global_position.z],"stableFrames":stable_frames,"stableMilliseconds":Time.get_ticks_msec()-stable_since,"renderServerError":actual.distance_to(server),"rootToleranceUnchanged":0.00001,"productStateModified":false})
                    return true
            else:
                stable_since=-1
                stable_frames=0
            previous=hero.global_position
            previous_server=server
        await get_tree().process_frame
    return _check(false,"normal_navigation_did_not_settle_before_motion_baseline",{"hero":[hero.global_position.x,hero.global_position.y,hero.global_position.z],"server":_wire().get("position",{}),"stableFrames":stable_frames})
