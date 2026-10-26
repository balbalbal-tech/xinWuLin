extends Node
# Isolated acceptance observer, not product logic. It only inspects public nodes,
# injects M/Escape keys, read-only details, and normal NEW guide travel buttons.
const EXPECTED_MAP_NAME := "ConfiguredWorld_25"
const FONT_SHA := "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"
const WAIT_MILLISECONDS := 75000
var evidence: Dictionary = {
    "scope": "real Mono Business scene, loopback join/entities/UI and NEW guide 25->8->25 roundtrip",
    "gpuPixelsVerified": false,
    "originalGsPairingRecovered": false,
    "movementTravelCombatAcceptance": "NEW guide 25->8->25 only; arbitrary walking and combat NOT RUN",
    "guideRoundtrip": [],
    "productLogicModifiedByProbe": false,
    "checks": [],
}
var started: int
var finished := false

func _ready() -> void:
    started = Time.get_ticks_msec()
    call_deferred("_run")

func _run() -> void:
    var packed := load("res://Business/Business.tscn") as PackedScene
    if not _require(packed != null, "business_scene_resource_loaded"):
        return
    var business := packed.instantiate()
    add_child(business)
    evidence["legacyBusinessPhysicsProcessing"] = business.is_physics_processing()
    if not _require(not business.is_physics_processing(), "new_entry_disables_legacy_business_physics"):
        return
    var world: Node3D = null
    while Time.get_ticks_msec() - started < WAIT_MILLISECONDS:
        world = business.find_child(EXPECTED_MAP_NAME, true, false) as Node3D
        if world != null and world.is_visible_in_tree():
            break
        await get_tree().create_timer(0.05).timeout
    if not _require(world != null and world.is_visible_in_tree(), "configured_world_25_mounted_visible"):
        return
    evidence["worldPath"] = str(world.get_path())
    var source_map := world.find_child("SourceMap_10025", true, false)
    if not _require(source_map != null, "source_map_10025_node_present"):
        return
    evidence["mapMeshInstances"] = _count_class(source_map, "MeshInstance3D")
    if not _require(int(evidence["mapMeshInstances"]) > 0, "map_mesh_instances_created"):
        return
    var names := world.find_children("SourceIdentityName", "Label3D", true, false)
    evidence["sourceIdentityLabels"] = names.size()
    var name_samples: Array[String] = []
    for i in range(mini(names.size(), 12)):
        name_samples.append((names[i] as Label3D).text)
    evidence["entityNameSamples"] = name_samples
    if not _require(names.size() > 0, "configured_entities_public_identity_labels_present"):
        return
    var carriers := get_tree().get_nodes_in_group("ConfiguredPortalNpcPresentation")
    evidence["portalCarrierNodes"] = carriers.size()
    var carrier_names: Array[String] = []
    for carrier in carriers:
        carrier_names.append(str(carrier.name))
        if not _require(world.is_ancestor_of(carrier), "portal_carrier_belongs_to_current_world"):
            return
    evidence["portalCarrierNames"] = carrier_names
    if not _require(carriers.size() > 0, "portal_carrier_nodes_present"):
        return
    var pulse := (carriers[0] as Node).find_child("NEW_ProvisionalPulse_0", true, false) as Node3D
    if not _require(pulse != null, "new_provisional_portal_pulse_node_present"):
        return
    var scale_before: Vector3 = pulse.scale
    await get_tree().create_timer(0.15).timeout
    evidence["portalPulseScaleBefore"] = [scale_before.x, scale_before.y, scale_before.z]
    evidence["portalPulseScaleAfter"] = [pulse.scale.x, pulse.scale.y, pulse.scale.z]
    if not _require(not pulse.scale.is_equal_approx(scale_before), "portal_pulse_animation_changes_scale"):
        return
    var ui := business.find_child("ConfiguredWorldMap", true, false) as Control
    if not _require(ui != null and not ui.visible, "world_map_starts_closed"):
        return
    var font := ui.get_theme_default_font()
    evidence["worldMapFontSha256"] = str(font.get_meta("source_font_sha256", "")) if font != null else ""
    if not _require(evidence["worldMapFontSha256"] == FONT_SHA, "world_map_uses_pinned_simhei_bytes"):
        return
    var canvas := business.find_child("ConfiguredWorldInterface", true, false)
    var header := canvas.get_child(0) as Control
    var header_font := header.get_theme_default_font()
    evidence["headerFontSha256"] = str(header_font.get_meta("source_font_sha256", "")) if header_font != null else ""
    if not _require(evidence["headerFontSha256"] == FONT_SHA, "header_uses_pinned_simhei_bytes"):
        return
    _key(KEY_M)
    await _settle()
    if not _require(ui.visible and ui.get_node_or_null("WorldMapWindow") != null, "m_opens_world_map"):
        return
    var world_texture := ui.find_child("OriginalWorldTexture", true, false) as TextureRect
    if not _require(world_texture != null and world_texture.texture != null, "original_world_texture_loaded_from_bytes"):
        return
    evidence["worldTextureSize"] = [world_texture.texture.get_width(), world_texture.texture.get_height()]
    # Original PNG is 788x588; 2600x1950 is the original logical world-map
    # canvas coordinate system, not a requirement to resample source art.
    evidence["logicalWorldCanvasSize"] = [2600, 1950]
    if not _require(evidence["worldTextureSize"] == [788, 588], "original_world_texture_source_pixel_dimensions"):
        return
    var select_map := ui.find_child("WorldMapSelect_25", true, false) as Button
    if not _require(select_map != null, "current_map_list_entry_present"):
        return
    select_map.emit_signal("pressed")
    await _settle()
    var local_canvas := ui.find_child("WorldMapLocalCanvas", true, false)
    if not _require(local_canvas != null, "map_25_read_only_detail_image_present"):
        return
    var npc_list := ui.find_child("WorldMapNpcList", true, false) as ItemList
    evidence["detailNpcListItems"] = npc_list.item_count if npc_list != null else -1
    if not _require(npc_list != null and npc_list.item_count > 0, "configured_npc_rows_in_detail"):
        return
    _key(KEY_ESCAPE)
    await _settle()
    if not _require(not ui.visible and ui.get_child_count() == 0, "escape_closes_and_removes_window"):
        return
    _key(KEY_M)
    await _settle()
    if not _require(ui.visible and ui.get_node_or_null("WorldMapWindow") != null, "m_reopens_world_map"):
        return
    _key(KEY_M)
    await _settle()
    if not _require(not ui.visible and ui.get_child_count() == 0, "m_toggles_closed_without_stale_window"):
        return
    var map_names := _configured_names()
    if not _require(map_names.has(8) and map_names.has(25), "guide_roundtrip_targets_read_from_real_configuration"):
        return
    var outbound_ok: bool = await _guide_travel(business, ui, 25, 8, map_names)
    if not outbound_ok:
        return
    var return_ok: bool = await _guide_travel(business, ui, 8, 25, map_names)
    if not return_ok:
        return
    evidence["status"] = "PASS"
    _finish(0)

func _configured_names() -> Dictionary:
    var args := OS.get_cmdline_user_args()
    var path := ""
    for i in range(args.size() - 1):
        if args[i] == "--configured-world-config":
            path = args[i + 1]
            break
    if path.is_empty() or not FileAccess.file_exists(path):
        return {}
    var data: Variant = JSON.parse_string(FileAccess.get_file_as_string(path))
    if not data is Dictionary or not data.get("maps") is Array:
        return {}
    var names: Dictionary = {}
    for row in data["maps"]:
        if not row is Dictionary:
            return {}
        var id := int(row.get("clientMapId", 0))
        if names.has(id):
            return {}
        names[id] = str(row.get("displayName", ""))
    evidence["guideConfigurationSha256"] = FileAccess.get_sha256(path)
    evidence["guideConfiguredTargetNames"] = {"8": names.get(8, ""), "25": names.get(25, "")}
    return names

func _guide_travel(business: Node, ui: Control, source_id: int, target_id: int, names: Dictionary) -> bool:
    var prefix := "guide_" + str(source_id) + "_to_" + str(target_id) + "_"
    var old_world := business.find_child("ConfiguredWorld_" + str(source_id), true, false) as Node3D
    if not _require(old_world != null and old_world.is_visible_in_tree(), prefix + "source_world_visible"):
        return false
    var old_instance_id := old_world.get_instance_id()
    if not ui.visible:
        _key(KEY_M)
        await _settle()
    var source_button := ui.find_child("WorldMapSelect_" + str(source_id), true, false) as Button
    if not _require(source_button != null and source_button.text.begins_with("● "), prefix + "source_is_current_map_in_ui"):
        return false
    source_button.emit_signal("pressed")
    await _settle()
    # Match the complete first line and NEW provenance, then require one match.
    # No substring guessing or C# private-state inspection is used.
    var expected_heading := "四海传送使 → " + str(names[target_id])
    var expected_action_name := "WorldMapPortal_" + str(0xE0000000 + source_id)
    var candidates: Array[Button] = []
    var selected_label := ""
    for child in ui.find_children("*", "Label", true, false):
        var label := child as Label
        if label.text.get_slice("\n", 0) != expected_heading or not label.text.contains("NEW-configured-map-guide-network-v1"):
            continue
        for sibling in label.get_parent().get_children():
            if sibling is Button and str(sibling.name) == expected_action_name:
                candidates.append(sibling)
                selected_label = label.text
    if not _require(candidates.size() == 1 and not candidates[0].disabled, prefix + "exact_unique_enabled_guide_action"):
        return false
    var step: Dictionary = {"sourceMapId": source_id, "targetMapId": target_id,
        "targetNameFromConfiguration": names[target_id], "exactPortalLabel": selected_label,
        "oldWorldInstanceId": old_instance_id}
    candidates[0].emit_signal("pressed")
    var next_world: Node3D = null
    while Time.get_ticks_msec() - started < WAIT_MILLISECONDS:
        next_world = business.find_child("ConfiguredWorld_" + str(target_id), true, false) as Node3D
        if next_world != null and next_world.is_visible_in_tree():
            break
        await get_tree().create_timer(0.05).timeout
    if not _require(next_world != null and next_world.is_visible_in_tree(), prefix + "target_world_mounted_from_tcp_state"):
        return false
    var retired := not is_instance_valid(old_world)
    if not retired:
        retired = not old_world.is_inside_tree() or not old_world.is_visible_in_tree()
    if not _require(retired, prefix + "previous_world_hidden_or_removed"):
        return false
    step["newWorldInstanceId"] = next_world.get_instance_id()
    step["sourceIdentityLabels"] = next_world.find_children("SourceIdentityName", "Label3D", true, false).size()
    if not _require(int(step["sourceIdentityLabels"]) > 0, prefix + "target_npc_monster_identity_nodes"):
        return false
    var target_portals := 0
    for carrier in get_tree().get_nodes_in_group("ConfiguredPortalNpcPresentation"):
        if next_world.is_ancestor_of(carrier):
            target_portals += 1
    step["portalCarrierNodes"] = target_portals
    if not _require(target_portals > 0, prefix + "target_portal_carriers_rebuilt"):
        return false
    if not _require(not ui.visible, prefix + "transition_closed_old_world_map"):
        return false
    _key(KEY_M)
    await _settle()
    var target_button := ui.find_child("WorldMapSelect_" + str(target_id), true, false) as Button
    if not _require(ui.visible and target_button != null and target_button.text.begins_with("● "), prefix + "reopened_map_marks_target_current"):
        return false
    target_button.emit_signal("pressed")
    await _settle()
    var local_canvas := ui.find_child("WorldMapLocalCanvas", true, false)
    var npc_rows := ui.find_child("WorldMapNpcList", true, false) as ItemList
    if not _require(local_canvas != null and npc_rows != null and npc_rows.item_count > 0, prefix + "current_target_detail_and_npc_rows"):
        return false
    step["detailNpcListItems"] = npc_rows.item_count
    _key(KEY_ESCAPE)
    await _settle()
    if not _require(not ui.visible and ui.get_child_count() == 0, prefix + "detail_closes_cleanly"):
        return false
    evidence["guideRoundtrip"].append(step)
    return true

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

func _count_class(node: Node, class_name_to_count: String) -> int:
    var count := 1 if node.is_class(class_name_to_count) else 0
    for child in node.get_children():
        count += _count_class(child, class_name_to_count)
    return count

func _require(condition: bool, name_of_check: String) -> bool:
    evidence["checks"].append({"name": name_of_check, "passed": condition})
    if not condition:
        evidence["status"] = "FAIL"
        evidence["failedCheck"] = name_of_check
        var labels: Array[String] = []
        var canvas := find_child("ConfiguredWorldInterface", true, false)
        if canvas != null:
            for child in canvas.get_child(0).get_children():
                if child is Label:
                    labels.append(child.text)
        evidence["statusLabels"] = labels
        _finish(1)
    return condition

func _finish(exit_code: int) -> void:
    if finished:
        return
    finished = true
    evidence["elapsedMilliseconds"] = Time.get_ticks_msec() - started
    evidence["exitCode"] = exit_code
    var text := JSON.stringify(evidence, "  ")
    var output := FileAccess.open("res://runtime-logs/configured-world-smoke.json", FileAccess.WRITE)
    if output != null:
        output.store_string(text + "\n")
        output.close()
    print("CONFIGURED_WORLD_SMOKE_JSON " + JSON.stringify(evidence))
    get_tree().quit(exit_code)
