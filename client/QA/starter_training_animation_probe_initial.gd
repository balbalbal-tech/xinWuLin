extends SceneTree

func _initialize():
    var actor = load("res://World/ActorView.cs").new()
    root.add_child(actor)
    actor.Initialize(1, "source-animation-probe", "res://assets/characters/player_unity_10212_training.gltf", Color.WHITE, true)
    var players = []
    collect_players(actor, players)
    var reports = []
    for player in players:
        for name in player.get_animation_list():
            var clip = player.get_animation(name)
            var paths = []
            for index in range(clip.get_track_count()):
                paths.append({"path":str(clip.track_get_path(index)), "type":clip.track_get_type(index), "keys":clip.track_get_key_count(index)})
            reports.append({"name":name, "length":clip.length, "tracks":clip.get_track_count(), "loop":clip.loop_mode, "paths":paths})
    print("STARTER_FEMALE_IMPORTED_ANIMATIONS "+JSON.stringify(reports))
    actor.queue_free()
    quit(0)

func collect_players(node, players):
    if node is AnimationPlayer:
        players.append(node)
    for child in node.get_children():
        collect_players(child, players)
