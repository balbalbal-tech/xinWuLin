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
const DEADLINE_MS := 240000

func _ready() -> void:
    process_priority = 10000 # Read public rendered nodes after product frame updates.
    started = Time.get_ticks_msec()
    out = OS.get_environment("JX_POINTER_OUT")
    report = {"status": "RUNNING", "gpuPixelsVerified": false, "originalGsPairingRecovered": false,
        "productLogicOrStateModifiedByProbe": false, "scope": "NEW actual InputEventMouseButton, production TCP, native navigation, public hero Node3D",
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
    report["scope"] = "NEW explicit point-road 25->168->25; actual pointer/TCP/public scene nodes; no physical hardware/GPU pixels claim"
    report["map168Presentation"] = "NEW double path-segment safe presentation; final freeze required"
    var packed := load("res://Business/Business.tscn") as PackedScene
    if not _check(packed != null, "real_business_scene_loaded"):
        return
    business = packed.instantiate()
    add_child(business)
    if not _check(not business.is_physics_processing(), "new_entry_disables_legacy_business_physics"):
        return
    if not await _mount(25):
        return
    report["maps"].append(25)
    if not _check(world.find_child("SourceMap_10025", true, false) != null and world.find_child("SourceNativeNavigationCollider", true, false) != null, "native25_source_map_and_native_collider_unchanged"):
        return
    if not await _move(plan["map25"]["anchor"], "native25_real_pointer_control"):
        return
    if not await _guide(168, str(plan["map168"]["name"])):
        return
    report["maps"].append(168)
    if not _verify_168_render_and_entry():
        return
    if not await _verify_168_new_ui():
        return
    var row: Dictionary = plan["map168"]
    _phase("map168_first_real_pointer")
    if not await _move(row["anchor"], "road168_pointer_reaches_anchor"):
        return
    var candidates: Array = []
    for target in row["nearbyTargets"]:
        if _screen_safe(_project(target)):
            candidates.append(target)
    if not _check(candidates.size() >= 3, "three_visible_nonportal_road_targets"):
        return
    var before: Dictionary = _wire()
    var first: Dictionary = candidates[0]
    var middle: Dictionary = candidates[int(candidates.size() / 2)]
    var last: Dictionary = candidates[candidates.size() - 1]
    _phase("map168_same_frame_last_target")
    if not _click(first, "rapid_first") or not _click(middle, "rapid_superseded") or not _click(last, "rapid_last"):
        return
    if not await _arrive(last, int(before["moveCount"]) + 2):
        return
    var after: Dictionary = _wire()
    if not _check(int(after["moveCount"]) == int(before["moveCount"]) + 2, "road_three_clicks_send_first_and_last_not_middle"):
        return
    if not await _move(row["anchor"], "reset_anchor_after_rapid"):
        return
    _phase("map168_boundary_rejection")
    if not await _walk(row["boundary"]["approachClicks"]):
        return
    before = _wire()
    var old_position: Dictionary = before["position"]
    if not _click(row["boundary"]["outside"], "actual_road_outside_target"):
        return
    var rejected_deadline := Time.get_ticks_msec() + 3000
    while not finished and Time.get_ticks_msec() < rejected_deadline and int(_wire().get("rejectedCount", 0)) <= int(before["rejectedCount"]):
        await get_tree().process_frame
    after = _wire()
    if not _check(int(after.get("rejectedCount", 0)) == int(before["rejectedCount"]) + 1 and str(after.get("lastReject", {}).get("code", "")) == "configured_world_no_path", "outside_road_rejected_by_real_host"):
        return
    await get_tree().create_timer(0.25).timeout
    after = _wire()
    if not _check(_pos_distance(after["position"], old_position) < 0.00001 and int(after["position"]["revision"]) == int(old_position["revision"]), "outside_road_preserves_authoritative_pose_and_revision"):
        return
    if not await _walk(row["boundary"]["returnClicks"]):
        return
    _phase("map168_actual_blocked_straight_line_detour")
    if not _check(row["detour"]["directSegmentWalkable"] == false, "pure_actual_adapter_proves_direct_route_blocked"):
        return
    if not await _walk(row["detour"]["approachClicks"]):
        return
    if not await _move(row["detour"]["target"], "curve_target_arrives_over_authoritative_path"):
        return
    if not await _walk(row["detour"]["returnClicks"]):
        return
    if not await _guide(25, str(plan["map25"]["name"])):
        return
    report["maps"].append(25)
    if not _check(world.find_child("SourceMap_10025", true, false) != null and world.find_child("NEW_PointRoad168", true, false) == null and not _status().contains("NEW168"), "return_to_native25_retires_168_scene_and_marker"):
        return
    if not await _move(plan["map25"]["anchor"], "native25_pointer_still_works_after_168_return"):
        return
    report["status"] = "PASS_PENDING_OFFLINE_NAVIGATION_AUDIT"
    _finish(0)

func _verify_168_render_and_entry() -> bool:
    _phase("map168_original_render_entry")
    var road_root := world.find_child("NEW_PointRoad168", true, false)
    if not _check(road_root != null, "explicit_new_point_road_loader_node_present"):
        return false
    if not _check(world.find_child("SourceNativeNavigationCollider", true, false) == null, "168_does_not_masquerade_as_original_native_navmesh"):
        return false
    var body := road_root.get_node_or_null("NEW168_OriginalRoadPointPickingSurface")
    if not _check(body is StaticBody3D and body.get_child_count() == 1, "original_road_point_picking_surface_present"):
        return false
    var shape_node := body.get_child(0) as CollisionShape3D
    var shape := shape_node.shape as ConcavePolygonShape3D if shape_node != null else null
    if not _check(shape != null and shape.get_faces().size() == 750, "original_250_road_triangles_mounted"):
        return false
    var meshes := road_root.find_children("Source_*", "MeshInstance3D", true, false)
    var wanted_names: Dictionary = {}
    for item in plan["render168"]["drawNames"]:
        wanted_names[str(item)] = true
    var textures: Dictionary = {}
    for node in meshes:
        var mesh_node := node as MeshInstance3D
        if not (wanted_names.has(str(mesh_node.name)) and mesh_node.mesh != null and mesh_node.mesh.get_surface_count() == 1):
            return _check(false, "real_source_draw_name_mesh_surface_present")
        wanted_names.erase(str(mesh_node.name))
        var material := mesh_node.mesh.surface_get_material(0) as ShaderMaterial
        if material == null:
            return _check(false, "real_source_draw_material_present")
        var texture := material.get_shader_parameter("source_texture") as Texture2D
        if not (texture != null and texture.get_width() > 0 and texture.get_height() > 0):
            return _check(false, "real_source_texture_decoded")
        textures[texture.get_instance_id()] = [texture.get_width(), texture.get_height()]
    report["sourceRendering168"] = {"draws": meshes.size(), "textures": textures.size(), "allPinnedSourceDrawNamesMatched": wanted_names.is_empty(), "gpuPixelsVerified": false}
    if not _check(meshes.size() == 6094 and wanted_names.is_empty() and textures.size() == 98, "168_original_6094_draws_98_decoded_textures"):
        return false
    var expected: Dictionary = plan["map168"]["spawn"]
    var actual: Dictionary = _wire()["position"]
    var visible := Vector2(hero.global_position.x, -hero.global_position.z)
    if not _check(_pos_distance(actual, expected) < 0.000000001 and visible.distance_to(Vector2(float(expected["x"]), float(expected["z"]))) < 0.00001 and absf(hero.global_position.y - 0.29) < 0.0001, "168_unified_double_entry_and_original_road_y_visual_offset"):
        return false
    return _check(_status().contains("NEW168") and _status().contains("radius=0") and _status().contains("非原NavMesh"), "hud_explicit_new_point_radius0_not_original_navmesh")

func _verify_168_new_ui() -> bool:
    _key(KEY_M)
    await _settle()
    var search := map_ui.find_child("WorldMapSearch", true, false) as LineEdit
    if not _check(search != null, "168_world_map_search_present"):
        return false
    search.text = "168"
    search.emit_signal("text_changed", search.text)
    await _settle()
    var button := map_ui.find_child("WorldMapSelect_168", true, false) as Button
    if not _check(button != null and button.tooltip_text.contains("NEW168") and button.tooltip_text.contains("radius=0"), "world_map_168_new_label_not_native_label"):
        return false
    button.emit_signal("pressed")
    await _settle()
    var detail_seen := false
    for item in map_ui.find_children("*", "Label", true, false):
        var label := item as Label
        if label.text.contains("NEW168") and label.text.contains("非原NavMesh"):
            detail_seen = true
    if not _check(detail_seen, "world_map_168_detail_discloses_experimental_limits"):
        return false
    _key(KEY_ESCAPE)
    await _settle()
    return _check(not map_ui.visible, "world_map_closed_before_actual_ground_pointer")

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

func _guide(target_id: int, target_name: String) -> bool:
    _phase("cross_map_old_pointer_scope_" + str(active_id) + "_to_" + str(target_id))
    var source_id := active_id
    var old_world := world
    var before := _wire()
    _key(KEY_M)
    await _settle()
    var search := map_ui.find_child("WorldMapSearch", true, false) as LineEdit
    if not _check(search != null, "guide_real_search_available"):
        return false
    search.text = str(source_id)
    search.emit_signal("text_changed", search.text)
    await _settle()
    var select := map_ui.find_child("WorldMapSelect_" + str(source_id), true, false) as Button
    if not _check(select != null, "guide_source_map_button"):
        return false
    select.emit_signal("pressed")
    await _settle()
    var matches: Array[Button] = []
    for item in map_ui.find_children("*", "Label", true, false):
        var label := item as Label
        if label.text.get_slice("\n", 0) != "四海传送使 → " + target_name or not label.text.contains("NEW-configured-map-guide-network-v1"):
            continue
        for sibling in label.get_parent().get_children():
            if sibling is Button and str(sibling.name) == "WorldMapPortal_" + str(0xE0000000 + source_id):
                matches.append(sibling)
    if not _check(matches.size() == 1 and not matches[0].disabled, "ordinary_guide_action_unique"):
        return false
    matches[0].emit_signal("pressed")
    # These are real old-world mouse events after the product emits TravelRequest.
    # The transport observer tells us when that boundary occurred; no state injection.
    var deadline := Time.get_ticks_msec() + 5000
    while not finished and Time.get_ticks_msec() < deadline and int(_wire().get("travelCount", 0)) == int(before["travelCount"]):
        await get_tree().process_frame
    var old_move_count := int(_wire().get("moveCount", 0))
    var old_epoch := int(before["position"]["mapEpoch"])
    if is_instance_valid(camera) and is_instance_valid(old_world) and old_world.is_inside_tree():
        _mouse(Vector2(180, 250))
        _mouse(Vector2(220, 280))
        report["crossMapOldPointerEventsInjected"] = int(report.get("crossMapOldPointerEventsInjected", 0)) + 2
    else:
        report["crossMapTransitionInjectionWindowMissed"] = true
        return _check(false, "cross_map_old_input_injection_window_available")
    if not await _mount(target_id):
        return false
    await get_tree().create_timer(0.35).timeout
    var after := _wire()
    return _check(int(after["position"]["mapEpoch"]) > old_epoch and int(after["moveCount"]) == old_move_count and (not is_instance_valid(old_world) or not old_world.is_inside_tree()), "cross_map_old_pointer_does_not_move_new_owner")

func _disconnect_reconnect(row: Dictionary, candidates: Array) -> bool:
    _phase("disconnect_pending_pointer_then_normal_reconnect")
    var before := _wire()
    var nonce := Time.get_ticks_msec()
    var control := FileAccess.open(out + "/control.json", FileAccess.WRITE)
    control.store_string(JSON.stringify({"armDisconnectOnNextMove": nonce}))
    control.close()
    var arm_deadline := Time.get_ticks_msec() + 2000
    while not finished and Time.get_ticks_msec() < arm_deadline and int(_wire().get("disconnectArmed", -1)) != nonce:
        await get_tree().process_frame
    if not _check(int(_wire().get("disconnectArmed", -1)) == nonce, "transport_disconnect_after_next_real_move_armed"):
        return false
    if not _click(candidates[0], "before_disconnect_first") or not _click(candidates[1], "before_disconnect_queued_old_target"):
        return false
    var deadline := Time.get_ticks_msec() + 5000
    while not finished and Time.get_ticks_msec() < deadline and not _status().contains("NEW 世界未就绪："):
        await get_tree().process_frame
    if not _check(_status().contains("NEW 世界未就绪："), "real_socket_drop_retires_product_world"):
        return false
    _mouse(Vector2(180, 250))
    _mouse(Vector2(220, 280))
    var reconnect: Button = null
    var canvas := business.find_child("ConfiguredWorldInterface", true, false)
    for button in canvas.find_children("*", "Button", true, false):
        if button.text == "重新连接":
            reconnect = button
    if not _check(reconnect != null, "normal_reconnect_control_present"):
        return false
    var count := int(_wire().get("moveCount", 0))
    if not _check(count == int(before["moveCount"]) + 1, "queued_old_target_not_sent_before_disconnect"):
        return false
    _mouse(reconnect.get_global_rect().get_center())
    if not await _mount(int(row["mapId"])):
        return false
    var join_position: Dictionary = _wire()["position"]
    await get_tree().create_timer(0.6).timeout
    var after := _wire()
    if not _check(int(after["position"]["mapEpoch"]) > int(before["position"]["mapEpoch"]) and int(after["moveCount"]) == count and _pos_distance(after["position"], join_position) < 0.00001, "old_queued_and_offline_pointer_events_do_not_resume_after_reconnect"):
        return false
    return await _move(row["anchor"], "new_owner_accepts_new_pointer_after_reconnect")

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
