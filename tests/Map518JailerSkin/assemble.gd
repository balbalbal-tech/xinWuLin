extends RefCounted
# Opt-in isolated adapter for the two pinned converted original jailer resources.
# This does not register a map, NPC, interaction or server admission rule.
static func load_actor(folder: String) -> Dictionary:
    var proof = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("source-proof.json")))
    var body_json = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("npc_10092.gltf")))
    var source = proof.models[0].source
    assert(source.modelId == 4138 and source.legacyAnimation.defaultClip == "stand")
    assert(source.legacyAnimation.playAutomatically == true)
    var socket_index := -1
    for i in range(body_json.nodes.size()):
        var node = body_json.nodes[i]
        if node.get("extras", {}).get("sourceTransformPathId", "") == "8112709852833498569":
            assert(socket_index == -1 and node.name == "$youshou")
            socket_index = i
    assert(socket_index >= 0)
    var document := GLTFDocument.new()
    var state := GLTFState.new()
    assert(document.append_from_file(folder.path_join("npc_10092.gltf"), state) == OK)
    var actor := document.generate_scene(state, 30.0, false, false)
    var socket := state.get_scene_node(socket_index) as Node3D
    assert(socket != null)
    var weapon_state := GLTFState.new()
    assert(document.append_from_file(folder.path_join("wea_npc_10081_stick.gltf"), weapon_state) == OK)
    var weapon := document.generate_scene(weapon_state, 30.0, false, false) as Node3D
    # Original right-weapon instantiation sets local position/rotation only.
    # The separate exported scene wrapper and original prefab root have unit scale.
    socket.add_child(weapon)
    weapon.position = Vector3.ZERO
    weapon.quaternion = Quaternion.IDENTITY
    var players := actor.find_children("*", "AnimationPlayer", true, false)
    assert(players.size() == 1)
    var player := players[0] as AnimationPlayer
    for clip in body_json.animations:
        assert(clip.extras.sourceWrapMode == 2 and clip.extras.loop == true)
        assert(player.has_animation(clip.name))
        player.get_animation(clip.name).loop_mode = Animation.LOOP_LINEAR
    player.autoplay = source.legacyAnimation.defaultClip
    return {"actor": actor, "socket": socket, "weapon": weapon, "player": player}
