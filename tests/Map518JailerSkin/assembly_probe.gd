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
    var assembly = load("res://assemble.gd").load_actor(OS.get_environment("JAILER_RESOURCES"))
    var actor: Node = assembly.actor
    var socket: Node3D = assembly.socket
    var weapon: Node3D = assembly.weapon
    var player: AnimationPlayer = assembly.player
    player.callback_mode_process = AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_MANUAL
    root.add_child(actor)
    await process_frame
    verify(player.autoplay == "stand" and player.is_playing(), "source autoplay starts on tree entry")
    verify(player.current_animation == "stand", "source default stand")
    verify(weapon.get_parent() == socket, "exact source socket owns weapon")
    verify(weapon.position.is_zero_approx() and weapon.quaternion.is_equal_approx(Quaternion.IDENTITY), "original placement reset")
    verify(weapon.scale.is_equal_approx(Vector3.ONE), "source prefab unit scale retained")
    var weapon_mesh := weapon.find_children("*", "MeshInstance3D", true, false)[0] as MeshInstance3D
    verify(weapon_mesh.skin == null and weapon_mesh.mesh.surface_get_arrays(0)[Mesh.ARRAY_VERTEX].size() == 32, "original static weapon")
    var clips := []
    for name in ["stand", "relax"]:
        var animation := player.get_animation(name)
        verify(animation.loop_mode == Animation.LOOP_LINEAR and animation.get_track_count() == 117, "source wrap with all tracks")
        player.play(name)
        player.advance(0)
        var before := weapon_mesh.global_transform
        player.advance(animation.length * 0.5)
        verify(not before.is_equal_approx(weapon_mesh.global_transform), "weapon follows animated original socket")
        verify(weapon.global_transform.is_equal_approx(socket.global_transform), "weapon root world transform equals original socket")
        player.advance(animation.length)
        verify(player.is_playing(), "loop remains playing after duration")
        verify(abs(player.current_animation_position - animation.length * 0.5) < 0.0001, "loop returns to matching phase")
        clips.append({"name": name, "loopMode": animation.loop_mode, "phase": player.current_animation_position})
    var report := {"checks": checks, "clips": clips, "socketSourcePathId": "8112709852833498569", "weaponAttachedInIsolatedActor": true, "mapOpened": false, "visualAccepted": false}
    actor.queue_free()
    await process_frame
    var output := FileAccess.open(OS.get_environment("JAILER_RESOURCES").path_join("assembly-validation.json"), FileAccess.WRITE)
    output.store_string(JSON.stringify(report, "  ") + "\n")
    print(JSON.stringify(report))
    quit(0)
