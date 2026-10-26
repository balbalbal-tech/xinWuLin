extends Node
# New isolated QA only. Product source, assembly, strict command-line and old
# 48-check evidence are untouched. Root owns all real engine/server execution.
var plan_path := ""
const DEADLINE_MS := 150000
var started: int
var finished := false
var plan: Dictionary = {}
var batch: Dictionary = {}
var report: Dictionary = {}
var active_map: Dictionary = {}
var business: Node
var world_map: Control
var output_path := ""
var geometry_cache: Dictionary = {}

func _ready() -> void:
    started = Time.get_ticks_msec()
    call_deferred("_run")

func _run() -> void:
    var batch_id := OS.get_environment("JX_POPULATION_BATCH")
    var run_id := OS.get_environment("JX_POPULATION_RUN_ID")
    if not run_id.is_valid_filename() or run_id.is_empty():
        run_id = str(Time.get_ticks_msec())
    output_path = OS.get_environment("JX_POPULATION_OUT") + "/population-nodes.json"
    plan_path = OS.get_environment("JX_POPULATION_PLAN")
    report = {"status": "RUNNING", "batchId": batch_id, "runId": run_id,
        "scope": "real31-map source population identity+node verification; separate wire pages/ACK audit",
        "gpuPixelsVerified": false, "originalGsPairingRecovered": false,
        "originalPortalFxRecovered": false, "combatVerified": false, "aiCombatVerified": false, "questInteractionsVerified": false, "actualGpuPixelsVerified": false,
        "productSourceOrAssemblyModifiedByProbe": false,
        "strictProductCliUnchanged": true, "deadlineMilliseconds": DEADLINE_MS,
        "checks": [], "maps": [], "phase": "read_plan"}
    var parsed: Variant = JSON.parse_string(FileAccess.get_file_as_string(plan_path))
    if not _check(parsed is Dictionary, "plan_dictionary"):
        return
    plan = parsed
    for candidate in plan["batches"]:
        if candidate["id"] == batch_id:
            batch = candidate
    if not _check(not batch.is_empty(), "batch_selected_by_environment"):
        return
    report["planSha256"] = FileAccess.get_sha256(plan_path)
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
        if not await _await_exact_roster(target_id):
            return
        await _settle()
        _phase("verify_map_and_entities")
        if not _verify_scene(next_world, target_id):
            return
        active_map["status"] = "PASS"
        active_map["elapsedMilliseconds"] = Time.get_ticks_msec() - started - int(active_map["startMilliseconds"])
        active_map["completedMilliseconds"] = Time.get_ticks_msec() - started
        _phase("map_pass")
        previous_world = next_world
        previous_id = target_id
    report["status"] = "PASS_PENDING_OFFLINE_WIRE_AUDIT"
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

func _await_exact_roster(id: int) -> bool:
    _phase("await_exact_wire_roster_and_all_acknowledgements")
    while Time.get_ticks_msec() - started < DEADLINE_MS:
        var wire: Variant = JSON.parse_string(FileAccess.get_file_as_string(OS.get_environment("JX_POPULATION_OUT") + "/wire-latest.json"))
        if wire is Dictionary:
            if wire.get("status", "") == "FAIL":
                return _check(false, "actual_server_roster_failed", {"wireErrors": wire.get("errors", [])})
            for item in wire.get("completedMaps", []):
                if int(item["clientMapId"]) == id:
                    var expected: Dictionary = plan["maps"][str(id)]
                    active_map["wireRoster"] = item
                    return _check(item["identityDigest"] == expected["expectedIdentityDigest"] and int(item["receivedPages"]) == int(item["acknowledgedPages"]) and int(item["sourceEntityTotal"]) == expected["sourceEntities"].size(), "actual_server_paged_roster_exact_identity_and_ack")
        await get_tree().create_timer(0.05).timeout
    return _check(false, "deadline_waiting_for_complete_roster_ack")

func _position(node: Node3D, expected: Array) -> bool:
    return node.global_position.distance_to(Vector3(float(expected[0]), float(expected[1]), float(expected[2]))) <= float(plan["positionTolerance"])

func _triangle_key(a: int, b: int, c: int) -> String:
    var values: Array[int] = [a, b, c]
    values.sort()
    return str(values[0]) + ":" + str(values[1]) + ":" + str(values[2])

func _geometry_proof(actor: Node3D) -> Dictionary:
    var nodes := actor.find_children("*", "MeshInstance3D", true, false)
    if nodes.size() != 1:
        return {"verified": false, "reason": "expected_one_original_wulai_mesh", "meshNodes": nodes.size()}
    var instance := nodes[0] as MeshInstance3D
    var mesh := instance.mesh
    if mesh == null:
        return {"verified": false, "reason": "mesh_resource_null"}
    var rid := mesh.get_instance_id()
    if geometry_cache.has(rid):
        return geometry_cache[rid]
    var result := {"verified": false, "meshResourceInstanceId": rid, "meshClass": mesh.get_class(), "surfaceCount": mesh.get_surface_count()}
    geometry_cache[rid] = result
    if mesh.get_surface_count() != 1:
        result["reason"] = "surface_count"
        return result
    var arrays := mesh.surface_get_arrays(0)
    var vertices: PackedVector3Array = arrays[Mesh.ARRAY_VERTEX]
    var indices: PackedInt32Array = arrays[Mesh.ARRAY_INDEX]
    var reference: Dictionary = plan["bodyGeometryReference"]
    result["vertexCount"] = vertices.size()
    result["indexCount"] = indices.size()
    if vertices.size() != reference["vertices"].size() or indices.size() != reference["indices"].size() or indices.size() % 3 != 0:
        result["reason"] = "source_geometry_count"
        return result
    var wanted_vertices: Dictionary = {}
    var actual_vertices: Dictionary = {}
    var source: Array[Vector3] = []
    var canonical: Dictionary = {}
    for v in reference["vertices"]:
        var value := Vector3(float(v[0]), float(v[1]), float(v[2]))
        source.append(value)
        if not canonical.has(value):
            canonical[value] = canonical.size()
        wanted_vertices[value] = int(wanted_vertices.get(value, 0)) + 1
    for v in vertices:
        if not v.is_finite():
            result["reason"] = "nonfinite_vertex"
            return result
        actual_vertices[v] = int(actual_vertices.get(v, 0)) + 1
    if wanted_vertices != actual_vertices:
        result["reason"] = "source_position_multiset"
        return result
    var wanted_triangles: Dictionary = {}
    var actual_triangles: Dictionary = {}
    for i in range(0, indices.size(), 3):
        var a := int(indices[i])
        var b := int(indices[i + 1])
        var c := int(indices[i + 2])
        if a < 0 or b < 0 or c < 0 or a >= vertices.size() or b >= vertices.size() or c >= vertices.size():
            result["reason"] = "invalid_index"
            return result
        var key := _triangle_key(int(canonical[vertices[a]]), int(canonical[vertices[b]]), int(canonical[vertices[c]]))
        actual_triangles[key] = int(actual_triangles.get(key, 0)) + 1
        var expected_key := _triangle_key(int(canonical[source[int(reference["indices"][i])]]), int(canonical[source[int(reference["indices"][i + 1])]]), int(canonical[source[int(reference["indices"][i + 2])]]))
        wanted_triangles[expected_key] = int(wanted_triangles.get(expected_key, 0)) + 1
    if wanted_triangles != actual_triangles:
        result["reason"] = "source_triangle_multiset"
        return result
    result["verified"] = true
    result["exactSourcePositionMultiset"] = true
    result["exactUnorientedSourceTriangleMultiset"] = true
    result["nonemptyActualIndexedGeometry"] = true
    return result

func _source_material_observation(actor: Node3D) -> Dictionary:
    var surfaces := 0
    var source_overrides := 0
    var observations: Array = []
    for value in actor.find_children("*", "MeshInstance3D", true, false):
        var instance := value as MeshInstance3D
        if instance.mesh == null:
            continue
        for index in range(instance.mesh.get_surface_count()):
            surfaces += 1
            var material := instance.get_surface_override_material(index) as ShaderMaterial
            var texture: Variant = material.get_shader_parameter("source_texture") if material != null else null
            var valid := material != null and material.shader != null and texture is Texture2D
            if valid:
                source_overrides += 1
            observations.append({"surface": index, "sourceShaderOverride": valid, "sortingUseAabbCenter": instance.sorting_use_aabb_center, "sortingOffset": instance.sorting_offset})
    return {"verified": surfaces > 0 and source_overrides == surfaces, "surfaceCount": surfaces, "sourceShaderOverrideCount": source_overrides, "observations": observations}

func _model_observation(actor: Node3D) -> Dictionary:
    return {"nodeName": str(actor.name), "nodePath": str(actor.get_path()), "instanceId": actor.get_instance_id(), "position": [actor.global_position.x, actor.global_position.y, actor.global_position.z], "modelPath": str(actor.get("ModelPath")), "sourceMeshCount": int(actor.get("SourceMeshCount")), "actualGeometry": _geometry_proof(actor), "sourceMaterials": _source_material_observation(actor), "meshInstanceNodes": actor.find_children("*", "MeshInstance3D", true, false).size(), "nativePresentation": bool(actor.get("NativePresentation")), "sourceHeadingDegrees": float(actor.get("SourceHeadingDegrees")), "visibleInTree": actor.is_visible_in_tree()}

func _verify_scene(world: Node3D, id: int) -> bool:
    var expected: Dictionary = plan["maps"][str(id)]
    var map_node_name := ""
    var runtime_kind := str(expected["runtimeNavigationKind"])
    if runtime_kind == "NEW-source-road-point-navigation-v1" and (id == 168 or id == 170):
        map_node_name = "NEW_PointRoad" + str(id)
    elif runtime_kind == "unity-native-navmesh-v16" and id != 168 and id != 170:
        map_node_name = "SourceMap_" + str(int(expected["resourceMapId"]))
    if not _check(not map_node_name.is_empty() and map_node_name == expected["expectedMapRootNodeName"], "explicit_current_map_navigation_kind_and_exact_root_name"):
        return false
    var source_map := world.find_child(map_node_name, true, false)
    active_map["expectedMapRootNodeName"] = map_node_name
    active_map["runtimeNavigationKind"] = runtime_kind
    active_map["actualMapRootNodePath"] = str(source_map.get_path()) if source_map != null else ""
    if not _check(source_map != null, "source_map_resource_node_matches_current31_configuration", {"expectedName": map_node_name, "navigationKind": runtime_kind}):
        return false
    if runtime_kind == "NEW-source-road-point-navigation-v1":
        if not _check(world.find_child("SourceNativeNavigationCollider", true, false) == null, "NEW_source_road_not_mislabelled_original_native"):
            return false
    elif not _check(world.find_child("SourceNativeNavigationCollider", true, false) != null, "original_native_navigation_collider_preserved"):
        return false
    var map_meshes := source_map.find_children("*", "MeshInstance3D", true, false).size()
    active_map["mapMeshInstances"] = map_meshes
    if not _check(map_meshes == int(expected["declaredMapDraws"]) and map_meshes > 0, "actual_source_map_mesh_node_count_not_gpu_pixels", {"declared": expected["declaredMapDraws"], "actual": map_meshes}):
        return false
    var labels := world.find_children("SourceIdentityName", "Label3D", true, false)
    if not _check(labels.size() == int(expected["expectedEntityIdentityLabelCountIncludingNewGuide"]), "exact_source_actor_plus_one_NEW_guide_labels", {"actual": labels.size(), "expected": expected["expectedEntityIdentityLabelCountIncludingNewGuide"]}):
        return false
    var actors: Dictionary = {}
    for node in labels:
        var label := node as Label3D
        var key := str(label.get_parent().name)
        if not _check(not actors.has(key), "unique_actor_node_identity", {"duplicate": key}):
            return false
        actors[key] = label
    var portals := get_tree().get_nodes_in_group("ConfiguredPortalNpcPresentation")
    var carriers: Dictionary = {}
    for carrier in portals:
        if not _check(world.is_ancestor_of(carrier) and carrier.is_inside_tree() and carrier.is_visible_in_tree(), "portal_current_world_ownership", {"node": str(carrier.name)}):
            return false
        var key := str(carrier.name)
        if not _check(not carriers.has(key), "portal_carrier_identity_unique", {"node": key}):
            return false
        carriers[key] = carrier
    if not _check(carriers.size() == int(expected["expectedPortalCarrierCountIncludingNewGuide"]), "exact_source_portals_plus_one_NEW_guide_carriers"):
        return false
    active_map["observedSourceEntities"] = []
    var matched_ids: Array[int] = []
    var role_counts := {"Npc": 0, "Monster": 0, "Portal": 0}
    var fallback_count := 0
    for row in expected["renderEntities"]:
        var entity_id := int(row["entityId"])
        var obs: Dictionary
        if row["role"] == "Portal":
            var key := "PortalNpc_" + str(int(row["sourceId"]))
            if not _check(carriers.has(key), "source_portal_carrier_present", {"entityId": entity_id, "sourceId": row["sourceId"]}):
                return false
            var carrier := carriers[key] as Node3D
            var title := carrier.find_child("PortalDestination", true, false) as Label3D
            var pulses := carrier.find_children("NEW_ProvisionalPulse_*", "MeshInstance3D", true, false)
            obs = {"entityId": entity_id, "sourceId": int(row["sourceId"]), "nodePath": str(carrier.get_path()), "name": title.text.get_slice("\n", 0) if title != null else "", "position": [carrier.global_position.x, carrier.global_position.y, carrier.global_position.z], "newPulseMeshCount": pulses.size(), "modelClassification": "source-model0-empty-carrier-with-NEW-provisional-pulse-not-original-FX"}
            active_map["observedSourceEntities"].append(obs)
            if not _check(title != null and title.text.get_slice("\n", 0) == row["name"] and _position(carrier, row["renderPosition"]) and pulses.size() == 3 and carrier.find_children("Actor_*", "Node3D", true, false).is_empty(), "source_portal_name_position_and_explicit_NEW_pulse_no_fake_human", {"entityId": entity_id, "observation": obs, "expectedPosition": row["renderPosition"]}):
                return false
        else:
            var key := "Actor_" + str(entity_id)
            if not _check(actors.has(key), "source_entity_actor_present", {"entityId": entity_id}):
                return false
            var label := actors[key] as Label3D
            var actor := label.get_parent() as Node3D
            obs = _model_observation(actor)
            obs["entityId"] = entity_id
            obs["name"] = label.text
            obs["expectedFallbackReason"] = row["expectedFallbackReason"]
            obs["knownBindingExpectedPath"] = row["knownBindingExpectedPath"]
            active_map["observedSourceEntities"].append(obs)
            if not _check(label.text == row["name"] and label.is_visible_in_tree() and _position(actor, row["renderPosition"]) and obs["visibleInTree"] and obs["nativePresentation"] and obs["modelPath"] == row["expectedModelPath"] and int(obs["sourceMeshCount"]) > 0 and bool(obs["sourceMaterials"]["verified"]) and bool(obs["actualGeometry"]["verified"]) and int(obs["meshInstanceNodes"]) > 0 and absf(float(obs["sourceHeadingDegrees"]) - float(row["sourceHeadingDegrees"])) <= 0.0001, "source_npc_monster_exact_name_position_and_actual_model_nodes", {"entityId": entity_id, "observation": obs, "expectedPosition": row["renderPosition"], "expectedModelPath": row["expectedModelPath"]}):
                return false
            if bool(row["expectedIsFallback"]):
                fallback_count += 1
        matched_ids.append(entity_id)
        role_counts[row["role"]] += 1
    active_map["observedSourceEntityIds"] = matched_ids
    active_map["sourceRoleCounts"] = role_counts
    active_map["fallbackSourceActors"] = fallback_count
    for role in ["Npc", "Monster", "Portal"]:
        if not _check(int(role_counts[role]) == int(expected["roleCounts"][role]), "source_role_count_" + role):
            return false
    var guide: Dictionary = expected["guide"]
    var guide_key := str(guide["expectedChildActorName"])
    var carrier_key := str(guide["expectedCarrierName"])
    if not _check(actors.has(guide_key) and carriers.has(carrier_key), "exact_one_separate_NEW_guide_identity"):
        return false
    var guide_actor := (actors[guide_key] as Label3D).get_parent() as Node3D
    var guide_carrier := carriers[carrier_key] as Node3D
    var go := _model_observation(guide_actor)
    active_map["newGuide"] = go
    active_map["newGuide"]["sourcePopulationEntity"] = false
    var guide_checks := {"parentIsExactCarrier": guide_actor.get_parent() == guide_carrier, "actualParentPath": str(guide_actor.get_parent().get_path()), "localPosition": [guide_actor.position.x, guide_actor.position.y, guide_actor.position.z], "localZero": guide_actor.position.length() <= 0.0001, "carrierPositionMatches": _position(guide_carrier, guide["renderPosition"]), "actorGlobalPositionMatches": _position(guide_actor, guide["renderPosition"]), "modelPathMatches": go["modelPath"] == guide["expectedModelPath"], "actualGeometryVerified": bool(go["actualGeometry"]["verified"]), "labelText": (actors[guide_key] as Label3D).text, "nameMatches": (actors[guide_key] as Label3D).text == "四海传送使", "sourceMeshRegistrationPreserved": int(go["sourceMeshCount"]) > 0, "sourceShaderOverridesPreserved": bool(go["sourceMaterials"]["verified"]), "registryCounterIsNotGeometry": true}
    active_map["newGuide"]["conditions"] = guide_checks
    if not _check(guide_checks["parentIsExactCarrier"] and guide_checks["localZero"] and guide_checks["carrierPositionMatches"] and guide_checks["actorGlobalPositionMatches"] and guide_checks["modelPathMatches"] and guide_checks["actualGeometryVerified"] and guide_checks["nameMatches"] and guide_checks["sourceMeshRegistrationPreserved"] and guide_checks["sourceShaderOverridesPreserved"] and go["nativePresentation"] and go["visibleInTree"], "NEW_guide_real_wulai_model_name_and_entry_position_separate_from_source", {"conditions": guide_checks, "actualGeometry": go["actualGeometry"]}):
        return false
    if id == 168 or id == 170:
        if not _check(matched_ids.is_empty() and labels.size() == 1 and carriers.size() == 1, "source_zero_population_not_fabricated_only_NEW_guide"):
            return false
    world_map = business.find_child("ConfiguredWorldMap", true, false) as Control
    return _check(world_map != null and not world_map.visible, "world_map_ready_for_next_normal_guide_selection")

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
    print("POPULATION_ACCEPTANCE_PHASE " + JSON.stringify({"batch": report["batchId"], "mapId": active_map.get("mapId", 0), "phase": value, "elapsedMilliseconds": Time.get_ticks_msec() - started}))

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
    print("POPULATION_ACCEPTANCE_RESULT " + JSON.stringify(report))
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
