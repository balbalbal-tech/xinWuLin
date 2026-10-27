extends SceneTree
# Root-only diagnostic: use the exact SourceModelLoader GLTFDocument import path,
# without a Host, gameplay authority, or modifying product resources.
func _initialize() -> void:
    var base := "res://assets/characters/"
    var path := base+"monster_10019.gltf"
    var data: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(path))
    for row in data.get("buffers",[]):
        row["uri"]="data:application/octet-stream;base64,"+Marshalls.raw_to_base64(FileAccess.get_file_as_bytes(base+str(row["uri"])))
    for row in data.get("images",[]):
        row["uri"]="data:image/png;base64,"+Marshalls.raw_to_base64(FileAccess.get_file_as_bytes(base+str(row["uri"])))
    var document := GLTFDocument.new()
    var state := GLTFState.new()
    var error := document.append_from_buffer(JSON.stringify(data).to_utf8_buffer(),"",state)
    if error!=OK:
        print("WULAI_IMPORT_DIAGNOSTIC_FAIL "+str(error))
        quit(1)
        return
    var model := document.generate_scene(state)
    root.add_child(model)
    var clips: Array = []
    for player in model.find_children("*","AnimationPlayer",true,false):
        for name in player.get_animation_list():
            var clip: Animation = player.get_animation(name)
            var tracks: Array = []
            for index in range(clip.get_track_count()):
                tracks.append({"path":str(clip.track_get_path(index)),"kind":clip.track_get_type(index),"keys":clip.track_get_key_count(index)})
            clips.append({"name":str(name),"tracks":clip.get_track_count(),"length":clip.length,"channels":tracks})
    var result := {"scope":"Godot exact AppendFromBuffer/GenerateScene source-loader import diagnostic; no gameplay or Host","sourceGltfSha256":FileAccess.get_sha256(path),"clips":clips}
    var out := OS.get_environment("JX_MOTION_IMPORT_OUT")
    if not out.is_empty():
        var file := FileAccess.open(out,FileAccess.WRITE)
        file.store_string(JSON.stringify(result,"  ")+"\n")
        file.close()
    print("WULAI_IMPORT_DIAGNOSTIC "+JSON.stringify(result))
    quit(0)
