extends Node
# Standalone acceptance observer; never calls product Move/FlushMove/AcceptPosition,
# never reads private C# fields, never rewrites world/hero/camera/connection state.
# Movement = camera projection -> normal InputEventMouseButton -> viewport dispatch.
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
const DEADLINE_MS := 420000

func _ready() -> void:
    process_priority = 10000 # Read public rendered nodes after product frame updates.
    started = Time.get_ticks_msec()
    out = OS.get_environment("JX_POINTER_OUT")
    report = {"status": "RUNNING", "gpuPixelsVerified": false, "originalGsPairingRecovered": false,
        "productLogicOrStateModifiedByProbe": false, "scope": "NEW source-only NPC mouse/TCP/UI lifecycle; TaskTransitions=0 RewardWrites=0 required",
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
    report["planSha256"] = FileAccess.get_sha256(OS.get_environment("JX_POINTER_PLAN"))
    report["taskTransitions"] = 0
    report["rewardWrites"] = 0
    report["runtimeClaim"] = "READ_ONLY_SOURCE_INTERACTION_ONLY_NOT_QUEST_COMPLETION"
    var packed := load("res://Business/Business.tscn") as PackedScene
    if not _check(packed != null, "business_scene_present"):
        return
    business = packed.instantiate()
    add_child(business)
    if not await _mount(25):
        return
    report["maps"].append(25)
    var primary: Dictionary = plan["map25"]["primary"]
    _phase("map25_far_npc_normal_mouse_rejection")
    if not await _walk_points(plan["map25"]["entryToFar"]):
        return
    var rejected := int(_wire().get("rejectedCount", 0))
    if not _click_npc(primary):
        return
    if not await _wait_wire("rejectedCount", rejected + 1, 4.0):
        return
    if not _check(_wire().get("lastReject", {}).get("code", "") == "configured_npc_too_far" and _panel() == null, "far_actual_npc_click_rejected_no_menu"):
        return
    if not await _walk_points(plan["map25"]["farToContact"]):
        return
    _phase("map25_source_publisher_verifier_real_mouse")
    if not await _open_npc(primary):
        return
    if not _verify_panel(primary, "Menu", ""):
        return
    if not await _read_choice(str(plan["map25"]["publisherKey"]), primary):
        return
    if not await _inspect_preview_pages(primary, str(plan["map25"]["publisherKey"])):
        return
    if not await _click_named("NewNpcReadBack"):
        return
    if not await _wait_panel_kind("Menu", ""):
        return
    if not await _read_choice(str(plan["map25"]["verifierKey"]), primary):
        return
    if not _verify_panel(primary, "SourcePreview", str(plan["map25"]["verifierKey"])):
        return
    if not await _close_panel():
        return
    _phase("map25_pending_open_then_M_late_response")
    var nonce := await _arm_delay("npcResultDelay", 1.0)
    if nonce < 0 or not _click_npc(primary):
        return
    if not await _wait_wire_equal("npcResultDelayHeld", nonce, 3.0):
        return
    _key(KEY_M)
    await _settle()
    if not _check(map_ui.visible, "pending_open_M_opens_map"):
        return
    await get_tree().create_timer(1.2).timeout
    if not _check(map_ui.visible and _panel() == null, "late_npc_response_cannot_steal_map_ui"):
        return
    _key(KEY_ESCAPE)
    await _settle()
    _phase("map25_pending_open_escape_cancellation")
    nonce = await _arm_delay("npcResultDelay", 0.8)
    if nonce < 0 or not _click_npc(primary):
        return
    if not await _wait_wire_equal("npcResultDelayHeld", nonce, 3.0):
        return
    _key(KEY_ESCAPE)
    await get_tree().create_timer(1.0).timeout
    if not _check(_panel() == null, "pending_escape_old_response_cannot_reopen"):
        return
    _phase("map25_read_expiry_consumes_old_capability")
    if not await _open_npc(primary):
        return
    var old_choice := _choice_button(str(plan["map25"]["publisherKey"]))
    var before_reads := int(_wire().get("npcReadCount", 0))
    var before_rejects := int(_wire().get("rejectedCount", 0))
    var expiry_session := int(_wire().get("session", 0))
    var expiry_epoch := int(_wire()["position"]["mapEpoch"])
    nonce = await _arm_delay("npcReadDelay", 31.2)
    if nonce < 0 or not await _click_control(old_choice):
        return
    if not await _wait_wire_equal("npcReadDelayHeld", nonce, 3.0):
        return
    if not await _wait_wire("rejectedCount", before_rejects + 1, 34.0):
        return
    await _settle()
    if not _check(_wire().get("lastReject", {}).get("code", "") == "configured_npc_menu_stale_or_replayed" and _panel() == null, "expired_read_rejected_panel_closed"):
        return
    if not _check(bool(_wire().get("connected", false)) and int(_wire().get("session", 0)) == expiry_session and int(_wire()["position"]["mapEpoch"]) == expiry_epoch, "read_expiry_same_live_transport_not_disconnect"):
        return
    if not _check(not is_instance_valid(old_choice) and int(_wire().get("npcReadCount", 0)) == before_reads + 1, "consumed_read_old_button_cannot_restart"):
        return
    _phase("map25_disconnect_reconnect_cancels_menu")
    if not await _open_npc(primary):
        return
    var old_epoch := int(_wire()["position"]["mapEpoch"])
    _control({"disconnect": Time.get_ticks_usec()})
    var deadline := Time.get_ticks_msec() + 6000
    while not finished and Time.get_ticks_msec() < deadline and not _status().contains("NEW 世界未就绪："):
        await get_tree().process_frame
    if not _check(_panel() == null and _status().contains("NEW 世界未就绪："), "disconnect_retires_menu"):
        return
    var reconnect: Button = null
    for node in business.find_children("*", "Button", true, false):
        if node.text == "重新连接":
            reconnect = node
    if not await _click_control(reconnect):
        return
    if not await _mount(25):
        return
    if not _check(int(_wire()["position"]["mapEpoch"]) > old_epoch and _panel() == null, "new_connection_has_new_owner_no_old_menu"):
        return
    if not await _open_npc(primary):
        return
    if not await _close_panel():
        return
    _phase("map25_function_without_fabricated_quest")
    if not await _walk_points(plan["map25"]["toFunction"]):
        return
    var function_npc: Dictionary = plan["map25"]["function"]
    if not await _open_npc(function_npc):
        return
    var choices: Array = _wire()["lastNpcResult"]["choices"]
    if not _check(choices.size() == 1 and choices[0]["key"] == plan["map25"]["functionKey"] and choices[0]["kind"] == "Function", "function_only_npc_no_fabricated_quest"):
        return
    if not await _read_choice(str(plan["map25"]["functionKey"]), function_npc):
        return
    if not await _close_panel():
        return
    if not await _walk_points(plan["map25"]["backToPrimary"]):
        return
    _phase("pending_open_then_normal_guide_25_to_1")
    nonce = await _arm_delay("npcResultDelay", 1.0)
    if nonce < 0 or not _click_npc(primary):
        return
    if not await _wait_wire_equal("npcResultDelayHeld", nonce, 3.0):
        return
    _key(KEY_M)
    await _settle()
    if not await _guide_open_map_to(1, str(plan["map1"]["name"])):
        return
    report["maps"].append(1)
    if not _check(_panel() == null, "late_old_map_read_cannot_reopen_after_travel"):
        return
    _phase("map1_unrelated_no_choice_npc")
    if not await _walk_points(plan["map1"]["entryToContact"]):
        return
    var empty: Dictionary = plan["map1"]["empty"]
    if not await _open_npc(empty):
        return
    if not _check(_wire()["lastNpcResult"]["choices"].is_empty(), "unrelated_source_npc_has_no_invented_choices"):
        return
    if not _verify_panel(empty, "Menu", ""):
        return
    if not await _close_panel():
        return
    report["status"] = "PASS_PENDING_OFFLINE_AUDIT_AND_RAW_TCP_NEGATIVES"
    _finish(0)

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
        var center := button.get_global_rect().get_center()
        if rect.grow(-3).has_point(center):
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
    button.gui_input.connect(_observe_ui_input.bind(button_name, instance))
    button.button_down.connect(_observe_ui_signal.bind(button_name, instance, "button_down"))
    button.button_up.connect(_observe_ui_signal.bind(button_name, instance, "button_up"))
    button.pressed.connect(_observe_ui_signal.bind(button_name, instance, "pressed"))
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
        if not await _move(point, "source_native_contact_waypoint"):
            return false
    return true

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
