extends SceneTree

func _initialize():
    call_deferred("run_probe")

func run_probe():
    await process_frame
    var actor = load("res://World/ActorView.cs").new()
    root.add_child(actor)
    if not actor.is_inside_tree():
        push_error("probe_actor_not_inside_tree")
        quit(1)
        return
    var female = OS.get_environment("STARTER_TRAINING_PROBE_GENDER") != "male"
    var model = "res://assets/characters/player_unity_10212_training.gltf" if female else "res://assets/characters/player_unity_1011.gltf"
    actor.Initialize(1, "source-animation-probe", model, Color.WHITE, true)
    await process_frame
    var players = []
    var skeletons = []
    collect(actor, players, skeletons)
    if players.size() != 1 or skeletons.size() != 1:
        push_error("probe_exact_animation_skeleton_required")
        quit(1)
        return
    var player = players[0]
    var skeleton = skeletons[0]
    var clip = player.get_animation("attack")
    var paths = []
    var counts = {}
    for index in range(clip.get_track_count()):
        var kind = clip.track_get_type(index)
        counts[str(kind)] = counts.get(str(kind), 0) + 1
        paths.append({"path":str(clip.track_get_path(index)), "type":kind, "keys":clip.track_get_key_count(index)})
    actor.Action("attack", 2.0)
    player.play("attack", 0)
    player.advance(0)
    var first = pose(skeleton)
    await create_timer(0.25).timeout
    var progressed = pose(skeleton)
    var position = player.current_animation_position
    var changed = difference(first, progressed)
    player.stop()
    player.play("attack", 0)
    player.advance(0)
    var restarted = pose(skeleton)
    var restart_position = player.current_animation_position
    var restart_difference = difference(first, restarted)
    await create_timer(1.1).timeout
    var playing_after_end = player.is_playing()
    var result = {"female":female, "model":model, "engine":Engine.get_version_info(), "inside_tree":actor.is_inside_tree(), "length":clip.length, "tracks":clip.get_track_count(), "loop":clip.loop_mode,
        "distribution":counts, "paths":paths, "skeleton_bones":skeleton.get_bone_count(), "playback_position_after_quarter_second":position,
        "changed_bones":changed, "restart_position":restart_position, "restart_changed_bones":restart_difference, "playing_after_one_second":playing_after_end}
    result["success"] = clip.length == 1.0 and (not female or clip.get_track_count() == 50 and counts == {"1":20,"2":30}) and clip.loop_mode == 0 and position > 0.1 and position < 0.8 and changed > 0 and restart_position == 0.0 and restart_difference == 0 and not playing_after_end
    print("STARTER_FEMALE_CLEAN_PROBE "+JSON.stringify(result))
    actor.queue_free()
    await process_frame
    quit(0 if result["success"] else 1)

func pose(skeleton):
    var result = []
    for index in range(skeleton.get_bone_count()):
        result.append(skeleton.get_bone_pose(index))
    return result

func difference(a,b):
    var count = 0
    for index in range(a.size()):
        if not a[index].is_equal_approx(b[index]):
            count += 1
    return count

func collect(node, players, skeletons):
    if node is AnimationPlayer:
        players.append(node)
    if node is Skeleton3D:
        skeletons.append(node)
    for child in node.get_children():
        collect(child, players, skeletons)
