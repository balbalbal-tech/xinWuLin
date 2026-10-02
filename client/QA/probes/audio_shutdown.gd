extends SceneTree
# Local-only headless diagnostic; does not run the game or contact a server.
func _initialize():
    call_deferred("run_probe")

func run_probe():
    var mode = "late"
    for arg in OS.get_cmdline_user_args():
        if arg.begins_with("--probe-mode="):
            mode = arg.trim_prefix("--probe-mode=")
    var player = AudioStreamPlayer.new()
    root.add_child(player)
    var track = AudioStreamOggVorbis.load_from_file("res://assets/audio/shan_he_zhi_mei.ogg")
    track.loop = true
    player.stream = track
    player.play()
    await create_timer(0.25).timeout
    if mode == "stop_wait":
        player.stop()
        player.stream = null
        track = null
        await create_timer(0.25).timeout
        player.queue_free()
        await process_frame
    print("AUDIO_PROBE_COMPLETED ", mode)
    quit()
