extends Node
# New isolated QA only. Product source, assembly, strict command-line and old
# 48-check evidence are untouched. Root owns all real engine/server execution.
const PLAN_PATH := "res://qa/map_batches/batch-plan.json"
const DEADLINE_MS := 75000
var started: int
var finished := false
var plan: Dictionary = {}
var batch: Dictionary = {}
var report: Dictionary = {}
var active_map: Dictionary = {}
var business: Node
var world_map: Control
var output_path := ""

func _ready() -> void:
    started = Time.get_ticks_msec()
    call_deferred("_run")

func _run() -> void:
    var batch_id := OS.get_environment("JX_CONFIGURED_WORLD_BATCH")
    var run_id := OS.get_environment("JX_CONFIGURED_WORLD_BATCH_RUN_ID")
    if not run_id.is_valid_filename() or run_id.is_empty():
        run_id = str(Time.get_ticks_msec())
    output_path = "res://runtime-logs/map-batches/batch-" + batch_id + "-" + run_id + ".json"
    report = {"status": "RUNNING", "batchId": batch_id, "runId": run_id,
        "scope": "real Mono/TCP ordinary NEW-guide sequential map traversal",
        "gpuPixelsVerified": false, "originalGsPairingRecovered": false,
        "originalPortalFxRecovered": false, "combatVerified": false,
        "productSourceOrAssemblyModifiedByProbe": false,
        "strictProductCliUnchanged": true, "deadlineMilliseconds": DEADLINE_MS,
        "checks": [], "maps": [], "phase": "read_plan"}
    var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(PLAN_PATH))
    if not _check(parsed is Dictionary, "plan_dictionary"):
        return
    plan = parsed
    for candidate in plan["batches"]:
        if candidate["id"] == batch_id:
            batch = candidate
    if not _check(not batch.is_empty(), "batch_selected_by_environment"):
        return
    report["planSha256"] = FileAccess.get_sha256(PLAN_PATH)
    report["plannedRoute"] = batch["route"]
    report["expectedClientDllSha256"] = plan["expectedClientDllSha256"]
    for value in batch["route"]:
        var id := int(value)
        report["maps"].append({"mapId": id, "name": plan["maps"][str(id)]["name"],
            "status": "NOT_RUN", "checks": []})
    var args := OS.get_cmdline_user_args()
    var options: Dictionary = {}
    for i in range(0, args.size() - 1, 2):
        options[args[i]] = args[i + 1]
    if not _check(options.has("--configured-world-config") and options.has("--configured-world-population"), "product_input_paths_present"):
        return
    if not _check(FileAccess.get_sha256(options["--configured-world-config"]) == plan["configSha256"], "actual_configuration_matches_declarations"):
        return
    if not _check(FileAccess.get_sha256(options["--configured-world-population"]) == plan["populationPackedSha256"], "actual_population_matches_declared_entities"):
        return
    report["configurationSha256"] = plan["configSha256"]
    report["populationPackedSha256"] = plan["populationPackedSha256"]
    var packed := load("res://Business/Business.tscn") as PackedScene
    if not _check(packed != null, "real_business_scene_loaded"):
        return
    business = packed.instantiate()
    add_child(business)
    if not _check(not business.is_physics_processing(), "new_entry_retires_legacy_physics"):
        return
    var previous_world: Node3D = null
    var previous_id := 25
    for i in range(batch["route"].size()):
        var target_id := int(batch["route"][i])
        active_map = report["maps"][i]
        active_map["status"] = "RUNNING"
        active_map["startMilliseconds"] = Time.get_ticks_msec() - started
        _phase("initial_join" if i == 0 else "guide_selection")
        if i > 0:
            var sent: bool = await _guide(previous_id, target_id)
            if not sent:
                return
        var next_world: Node3D = await _wait_for_world(target_id)
        if next_world == null:
            return
        if previous_world != null:
            var old_retired := not is_instance_valid(previous_world)
            if not old_retired:
                old_retired = not previous_world.is_inside_tree() or not previous_world.is_visible_in_tree()
            if not _check(old_retired, "previous_world_hidden_or_removed", {"sourceMapId": previous_id}):
                return
        _phase("verify_map_and_entities")
        if not _verify_scene(next_world, target_id):
            return
        var details_ok: bool = await _verify_details(target_id)
        if not details_ok:
            return
        active_map["status"] = "PASS"
        active_map["elapsedMilliseconds"] = Time.get_ticks_msec() - started - int(active_map["startMilliseconds"])
        active_map["completedMilliseconds"] = Time.get_ticks_msec() - started
        _phase("map_pass")
        previous_world = next_world
        previous_id = target_id
    report["status"] = "PASS"
    _finish(0)

func _wait_for_world(id: int) -> Node3D:
    _phase("await_tcp_mounted_world")
    while Time.get_ticks_msec() - started < DEADLINE_MS:
        var world := business.find_child("ConfiguredWorld_" + str(id), true, false) as Node3D
        if world != null and world.is_visible_in_tree():
            active_map["worldInstanceId"] = world.get_instance_id()
            active_map["worldPath"] = str(world.get_path())
            _check(true, "tcp_target_world_visible")
            return world
        var failure := _product_failure()
        if not failure.is_empty():
            _check(false, "product_reported_map_or_transport_failure", {"productStatus": failure})
            return null
        await get_tree().create_timer(0.05).timeout
    _check(false, "batch_deadline_waiting_for_world", {"targetMapId": id, "statusLabels": _status_labels()})
    return null

func _verify_scene(world: Node3D, id: int) -> bool:
    var expected: Dictionary = plan["maps"][str(id)]
    var source_map := world.find_child("SourceMap_" + str(int(expected["resourceMapId"])), true, false)
    if not _check(source_map != null, "native_map_resource_node_matches_configuration"):
        return false
    var map_meshes := source_map.find_children("*", "MeshInstance3D", true, false).size()
    active_map["mapMeshInstances"] = map_meshes
    active_map["declaredMapDraws"] = int(expected["declaredMapDraws"])
    active_map["declaredTextureFiles"] = int(expected["declaredMapTextureFiles"])
    active_map["meshCountEqualsDeclaredDraws"] = map_meshes == int(expected["declaredMapDraws"])
    if not _check(map_meshes > 0, "native_map_meshes_created"):
        return false
    var labels := world.find_children("SourceIdentityName", "Label3D", true, false)
    active_map["entityIdentityLabels"] = labels.size()
    if not _check(labels.size() == int(expected["expectedEntityIdentityLabelCountIncludingNewGuide"]), "declared_entity_and_new_guide_label_count", {"expected": expected["expectedEntityIdentityLabelCountIncludingNewGuide"], "actual": labels.size()}):
        return false
    var observed: Dictionary = {}
    var duplicates: Array[String] = []
    for item in labels:
        var label := item as Label3D
        var actor_name := str(label.get_parent().name)
        if observed.has(actor_name):
            duplicates.append(actor_name)
        observed[actor_name] = label
    if not _check(duplicates.is_empty(), "entity_actor_node_identities_unique", {"duplicates": duplicates.slice(0, 20)}):
        return false
    var missing: Array[int] = []
    var mismatches: Array[Dictionary] = []
    var no_mesh: Array[int] = []
    var wrong_font: Array[int] = []
    var matched_npcs := 0
    var matched_monsters := 0
    var actor_mesh_total := 0
    for row in expected["entities"]:
        var entity_id := int(row["id"])
        var key := "Actor_" + str(entity_id)
        if not observed.has(key):
            missing.append(entity_id)
            continue
        var label := observed[key] as Label3D
        if label.text != str(row["name"]):
            mismatches.append({"entityId": entity_id, "expected": row["name"], "actual": label.text})
        var meshes := label.get_parent().find_children("*", "MeshInstance3D", true, false).size()
        actor_mesh_total += meshes
        if meshes == 0:
            no_mesh.append(entity_id)
        if label.font == null or str(label.font.get_meta("source_font_sha256", "")) != plan["sourceFontSha256"]:
            wrong_font.append(entity_id)
        if row["role"] == "Npc":
            matched_npcs += 1
        elif row["role"] == "Monster":
            matched_monsters += 1
    active_map["declaredNpcNodesMatched"] = matched_npcs
    active_map["declaredMonsterNodesMatched"] = matched_monsters
    active_map["entityModelMeshInstances"] = actor_mesh_total
    if not _check(missing.is_empty() and mismatches.is_empty(), "all_declared_npc_monster_ids_and_names_present", {"missingIds": missing.slice(0, 20), "nameMismatches": mismatches.slice(0, 20)}):
        return false
    if not _check(matched_npcs == int(expected["expectedNpcCount"]) and matched_monsters == int(expected["expectedMonsterCount"]), "declared_npc_monster_category_counts_match"):
        return false
    if not _check(no_mesh.is_empty(), "all_declared_entity_models_have_mesh_nodes", {"missingMeshEntityIds": no_mesh.slice(0, 20)}):
        return false
    if not _check(wrong_font.is_empty(), "all_declared_entity_name_fonts_use_source_bytes", {"wrongFontEntityIds": wrong_font.slice(0, 20)}):
        return false
    var guide_id := int(expected["newGuideSpawnId"])
    var guide_key := "Actor_" + str(guide_id)
    if not _check(observed.has(guide_key) and (observed[guide_key] as Label3D).text == "四海传送使", "one_explicit_new_guide_actor_present"):
        return false
    var portals := get_tree().get_nodes_in_group("ConfiguredPortalNpcPresentation")
    var portal_names: Dictionary = {}
    var stale: Array[String] = []
    for carrier in portals:
        if not world.is_ancestor_of(carrier) or not carrier.is_inside_tree():
            stale.append(str(carrier.name))
        portal_names[str(carrier.name)] = carrier
    active_map["portalCarrierNodes"] = portals.size()
    if not _check(stale.is_empty(), "all_portals_owned_by_current_world_only", {"stalePortalNodes": stale}):
        return false
    if not _check(portals.size() == int(expected["expectedPortalCarrierCountIncludingNewGuide"]), "source_portals_and_new_guide_carrier_count", {"expected": expected["expectedPortalCarrierCountIncludingNewGuide"], "actual": portals.size()}):
        return false
    var missing_portals: Array[int] = []
    for row in expected["sourcePortals"]:
        var spawn_id := int(row["spawnId"])
        var key := "PortalNpc_" + str(spawn_id)
        if not portal_names.has(key):
            missing_portals.append(spawn_id)
            continue
        var title := (portal_names[key] as Node).find_child("PortalDestination", true, false) as Label3D
        if title == null or title.text.get_slice("\n", 0) != row["name"]:
            missing_portals.append(spawn_id)
    if not _check(missing_portals.is_empty() and portal_names.has("PortalNpc_" + str(guide_id)), "every_declared_portal_identity_and_guide_present", {"missingPortalIds": missing_portals}):
        return false
    world_map = business.find_child("ConfiguredWorldMap", true, false) as Control
    if not _check(world_map != null and not world_map.visible, "new_map_ui_starts_closed"):
        return false
    var font := world_map.get_theme_default_font()
    var canvas := business.find_child("ConfiguredWorldInterface", true, false)
    var header := canvas.get_child(0) as Control
    var header_font := header.get_theme_default_font()
    if not _check(font != null and header_font != null and str(font.get_meta("source_font_sha256", "")) == plan["sourceFontSha256"] and str(header_font.get_meta("source_font_sha256", "")) == plan["sourceFontSha256"], "map_ui_and_header_source_font_identity"):
        return false
    return true

func _verify_details(id: int) -> bool:
    _phase("verify_current_map_details")
    var expected: Dictionary = plan["maps"][str(id)]
    _key(KEY_M)
    await _settle()
    var select: Button = await _find_current_map_via_search(id)
    if not _check(world_map.visible and select != null and select.text.begins_with("● "), "world_map_opens_and_marks_correct_current_map"):
        return false
    select.emit_signal("pressed")
    await _settle()
    var canvas := world_map.find_child("WorldMapLocalCanvas", true, false)
    if not _check(canvas != null, "current_map_original_local_image_canvas_present"):
        return false
    var texture: Texture2D = null
    for child in canvas.get_children():
        if child is TextureRect and child.texture != null:
            texture = child.texture
            break
    if not _check(texture != null, "current_map_original_local_texture_loaded"):
        return false
    var size := [texture.get_width(), texture.get_height()]
    active_map["localTexturePixelSize"] = size
    # JSON numbers parse as float in GDScript; compare numeric pixel values,
    # not Variant array element-type identity (int[] versus float[]).
    var expected_width := int(expected["localTextureSize"][0])
    var expected_height := int(expected["localTextureSize"][1])
    if not _check(size[0] == expected_width and size[1] == expected_height, "local_texture_source_pixel_dimensions", {"expected": [expected_width, expected_height], "actual": size}):
        return false
    if not _check(FileAccess.get_sha256(expected["localTexturePath"]) == expected["localTextureSha256"], "local_texture_source_bytes_unchanged"):
        return false
    var npc_list := world_map.find_child("WorldMapNpcList", true, false) as ItemList
    # A declared zero-population map intentionally shows one explanatory row.
    var expected_rows := maxi(1, mini(int(expected["expectedPopulationRows"]), 60))
    active_map["detailNpcListRows"] = npc_list.item_count if npc_list != null else -1
    if not _check(npc_list != null and npc_list.item_count == expected_rows, "current_map_details_use_declared_population_page", {"expectedFirstPageRows": expected_rows, "actual": active_map["detailNpcListRows"]}):
        return false
    _key(KEY_ESCAPE)
    await _settle()
    if not _check(not world_map.visible and world_map.get_child_count() == 0, "current_map_details_close_without_stale_window"):
        return false
    return true

func _guide(source_id: int, target_id: int) -> bool:
    _key(KEY_M)
    await _settle()
    var select: Button = await _find_current_map_via_search(source_id)
    if not _check(select != null and select.text.begins_with("● "), "guide_source_is_current_map"):
        return false
    select.emit_signal("pressed")
    await _settle()
    var expected_heading := "四海传送使 → " + str(plan["maps"][str(target_id)]["name"])
    var expected_action := "WorldMapPortal_" + str(0xE0000000 + source_id)
    var actions: Array[Button] = []
    var exact_label := ""
    for item in world_map.find_children("*", "Label", true, false):
        var label := item as Label
        if label.text.get_slice("\n", 0) != expected_heading or not label.text.contains("NEW-configured-map-guide-network-v1"):
            continue
        for sibling in label.get_parent().get_children():
            if sibling is Button and str(sibling.name) == expected_action:
                actions.append(sibling)
                exact_label = label.text
    if not _check(actions.size() == 1 and not actions[0].disabled, "exact_unique_enabled_normal_guide_action", {"heading": expected_heading, "matchingActions": actions.size()}):
        return false
    active_map["guideSourceMapId"] = source_id
    active_map["exactGuideLabel"] = exact_label
    _phase("emit_normal_ui_guide_action")
    actions[0].emit_signal("pressed")
    return true

func _find_current_map_via_search(id: int) -> Button:
    var search := world_map.find_child("WorldMapSearch", true, false) as LineEdit
    if not _check(search != null, "real_world_map_search_control_present"):
        return null
    search.text = str(id)
    search.emit_signal("text_changed", search.text)
    await _settle()
    return world_map.find_child("WorldMapSelect_" + str(id), true, false) as Button

func _status_labels() -> Array[String]:
    var values: Array[String] = []
    if business == null:
        return values
    var canvas := business.find_child("ConfiguredWorldInterface", true, false)
    if canvas == null or canvas.get_child_count() == 0:
        return values
    for child in canvas.get_child(0).get_children():
        if child is Label:
            values.append(child.text)
    return values

func _product_failure() -> String:
    for value in _status_labels():
        if value.begins_with("NEW 世界未就绪：") or value.begins_with("操作未完成："):
            return value
    return ""

func _check(ok: bool, name_of_check: String, detail: Dictionary = {}) -> bool:
    if finished:
        return false
    if Time.get_ticks_msec() - started >= DEADLINE_MS:
        ok = false
        detail["originalCheck"] = name_of_check
        name_of_check = "batch_global_deadline_exceeded"
    var row: Dictionary = {"name": name_of_check, "passed": ok}
    if not detail.is_empty():
        row["detail"] = detail
    if active_map.is_empty():
        report["checks"].append(row)
    else:
        active_map["checks"].append(row)
    if not ok:
        report["status"] = "FAIL"
        report["failedCheck"] = name_of_check
        report["failureDetail"] = detail
        report["productStatusLabels"] = _status_labels()
        if not active_map.is_empty():
            active_map["status"] = "FAIL"
            active_map["failedCheck"] = name_of_check
            active_map["failureDetail"] = detail
            active_map["productStatusLabels"] = report["productStatusLabels"]
            report["failedMapId"] = active_map["mapId"]
        for item in report["maps"]:
            if item["status"] == "NOT_RUN":
                item["status"] = "NOT_RUN_AFTER_FAILURE"
        _finish(1)
    return ok

func _phase(value: String) -> void:
    report["phase"] = value
    if not active_map.is_empty():
        active_map["phase"] = value
    _checkpoint()
    print("CONFIGURED_MAP_BATCH_PHASE " + JSON.stringify({"batch": report["batchId"], "mapId": active_map.get("mapId", 0), "phase": value, "elapsedMilliseconds": Time.get_ticks_msec() - started}))

func _checkpoint() -> void:
    report["elapsedMilliseconds"] = Time.get_ticks_msec() - started
    var file := FileAccess.open(output_path, FileAccess.WRITE)
    if file != null:
        file.store_string(JSON.stringify(report, "  ") + "\n")
        file.close()

func _finish(code: int) -> void:
    if finished:
        return
    finished = true
    report["exitCode"] = code
    _checkpoint()
    print("CONFIGURED_MAP_BATCH_RESULT " + JSON.stringify(report))
    get_tree().quit(code)

func _settle() -> void:
    await get_tree().process_frame
    await get_tree().process_frame
    await get_tree().process_frame

func _key(code: Key) -> void:
    var press := InputEventKey.new()
    press.keycode = code
    press.physical_keycode = code
    press.pressed = true
    Input.parse_input_event(press)
    var release := InputEventKey.new()
    release.keycode = code
    release.physical_keycode = code
    release.pressed = false
    Input.parse_input_event(release)
