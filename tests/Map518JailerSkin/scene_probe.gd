extends SceneTree
var checks := 0
func verify(value: bool, message: String) -> void:
    checks += 1
    if not value:
        push_error(message)
        quit(1)
        assert(value, message)
func _initialize() -> void:
    call_deferred("run")
func run() -> void:
    var folder := OS.get_environment("JAILER_RESOURCES")
    var scene_file := OS.get_environment("JAILER_SCENE_GLTF")
    var binding = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("scene-binding.json")))
    verify(binding.mapId == 518 and binding.spawnId == 46875 and binding.prototypeId == 4379, "source entity identity")
    verify(FileAccess.get_sha256(scene_file) == binding.sceneGltfSha256, "pinned actual scene")
    var document := GLTFDocument.new()
    var state := GLTFState.new()
    verify(document.append_from_file(scene_file, state) == OK, "actual static scene import")
    var scene := document.generate_scene(state)
    root.add_child(scene)
    await process_frame
    var scenery := scene.find_children("*", "MeshInstance3D", true, false)
    verify(scenery.size() == 1731, "all original static render instances")
    var assembly = load("res://assemble.gd").load_actor(folder)
    var placement := Node3D.new()
    placement.name = "IsolatedSourceSpawn46875_PositionOnly"
    placement.set_meta("source_o_unapplied", binding.sourceO)
    placement.position = Vector3(binding.enginePosition[0], binding.enginePosition[1], binding.enginePosition[2])
    placement.add_child(assembly.actor)
    assembly.actor.scale = Vector3.ONE * binding.modelScale
    scene.add_child(placement)
    await process_frame
    verify(placement.global_position.is_equal_approx(Vector3(25.419200897216797, 0, -35.49769973754883)), "exact reflected original position, no snapping")
    verify(placement.basis.is_equal_approx(Basis.IDENTITY) and not binding.headingApplied, "unproven heading not applied")
    verify(placement.get_meta("source_o_unapplied") == 180, "source heading retained without inferred mapping")
    verify(assembly.actor.scale.is_equal_approx(Vector3.ONE), "source prototype model scale")
    verify(scene.find_children("*", "MeshInstance3D", true, false).size() == 1733, "scenery plus actual body and weapon")
    verify(assembly.weapon.get_parent() == assembly.socket, "original socket remains bound in scene")
    verify(assembly.player.is_playing() and assembly.player.current_animation == "stand", "original default animation in scene")
    var bounds := AABB()
    var first := true
    for instance in scenery:
        var mesh := instance as MeshInstance3D
        var world_bounds: AABB = mesh.global_transform * mesh.get_aabb()
        bounds = world_bounds if first else bounds.merge(world_bounds)
        first = false
    var pos := placement.global_position
    verify(pos.x >= bounds.position.x and pos.x <= bounds.end.x and pos.z >= bounds.position.z and pos.z <= bounds.end.z, "source placement inside actual scenery XZ bounds")
    verify(not binding.combatEnabled and not binding.interactionEnabled and not binding.travelGranted and not binding.mapOpened, "no gameplay or admission enabled")
    var report := {"checks": checks, "staticMeshes": scenery.size(), "actorMeshes": 2, "enginePosition": binding.enginePosition, "sourceO": binding.sourceO, "headingApplied": false, "mapOpened": false, "visualAccepted": false, "sceneAnimationPlayback": false, "actorAnimationPlayback": true}
    scene.queue_free()
    await process_frame
    verify(root.get_child_count() == 0, "preview cleans up all scene and NPC nodes")
    report.checks = checks
    var output := FileAccess.open(folder.path_join("scene-validation.json"), FileAccess.WRITE)
    output.store_string(JSON.stringify(report,"  ") + "\n")
    print(JSON.stringify(report))
    quit(0)
