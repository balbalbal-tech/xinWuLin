extends SceneTree
var checks := 0
var results := []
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
    verify(not folder.is_empty(), "resource folder required")
    for name in ["npc_10092", "wea_npc_10081_stick"]:
        var json = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join(name + ".gltf")))
        var document := GLTFDocument.new()
        var state := GLTFState.new()
        verify(document.append_from_file(folder.path_join(name + ".gltf"), state) == OK, "glTF append")
        # Preserve original constant TRS channels; Godot defaults to removing them.
        var scene := document.generate_scene(state, 30.0, false, false)
        verify(scene != null, "scene generation")
        root.add_child(scene)
        await process_frame
        var meshes := scene.find_children("*", "MeshInstance3D", true, false)
        verify(meshes.size() == 1, "one original mesh")
        var mesh := meshes[0] as MeshInstance3D
        verify(mesh.mesh.get_surface_count() == 1, "one source submesh")
        var arrays := mesh.mesh.surface_get_arrays(0)
        verify(arrays[Mesh.ARRAY_VERTEX].size() == (531 if name == "npc_10092" else 32), "source vertices")
        verify(arrays[Mesh.ARRAY_INDEX].size() == (1854 if name == "npc_10092" else 72), "source triangles")
        var material := mesh.mesh.surface_get_material(0) as BaseMaterial3D
        verify(material != null and material.albedo_texture != null, "textured material")
        var entry := {"name": name, "vertices": arrays[Mesh.ARRAY_VERTEX].size()}
        if name == "npc_10092":
            var skeletons := scene.find_children("*", "Skeleton3D", true, false)
            verify(skeletons.size() == 1, "one source skeleton")
            var skeleton := skeletons[0] as Skeleton3D
            verify(mesh.skin != null and mesh.skin.get_bind_count() == 29, "29 original binds")
            var expected_names := []
            for j in json.skins[0].joints:
                expected_names.append(json.nodes[int(j)].name)
            for i in range(29):
                var actual := String(mesh.skin.get_bind_name(i))
                if actual.is_empty():
                    actual = skeleton.get_bone_name(mesh.skin.get_bind_bone(i))
                verify(actual == expected_names[i], "ordered original bind names")
            var players := scene.find_children("*", "AnimationPlayer", true, false)
            verify(players.size() == 1, "one animation player")
            var player := players[0] as AnimationPlayer
            player.callback_mode_process = AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_MANUAL
            var clip_results := []
            for source in json.animations:
                verify(player.has_animation(source.name), "original clip name")
                var animation := player.get_animation(source.name)
                verify(animation.get_track_count() == 117, "117 exact source TRS tracks")
                verify(abs(animation.length - source.extras.duration) < 0.00001, "legacy key duration")
                player.play(source.name)
                player.advance(0)
                var before := []
                for bone in range(skeleton.get_bone_count()): before.append(skeleton.get_bone_pose(bone))
                player.advance(animation.length * 0.5)
                var changed := 0
                for bone in range(skeleton.get_bone_count()):
                    if not before[bone].is_equal_approx(skeleton.get_bone_pose(bone)): changed += 1
                verify(changed > 0, "animation changes actual skeleton")
                clip_results.append({"name": source.name, "tracks": animation.get_track_count(), "duration": animation.length, "changedBones": changed, "importedLoopMode": animation.loop_mode})
            entry["bones"] = skeleton.get_bone_count()
            entry["binds"] = mesh.skin.get_bind_count()
            entry["clips"] = clip_results
        else:
            verify(mesh.skin == null, "weapon remains static and unattached")
        results.append(entry)
        scene.queue_free()
        await process_frame
    var report := {"checks": checks, "models": results, "mapOpened": false, "visualAccepted": false, "weaponAttached": false}
    var output := FileAccess.open(folder.path_join("godot-validation.json"), FileAccess.WRITE)
    output.store_string(JSON.stringify(report, "  ") + "\n")
    print(JSON.stringify(report))
    quit(0)
