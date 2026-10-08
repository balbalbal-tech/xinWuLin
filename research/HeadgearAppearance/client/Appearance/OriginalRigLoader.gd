extends RefCounted
const Pins = preload("res://Appearance/SourcePins.gd")
static var _proofs: Dictionary = {}
static var error := ""
static func create(role: int) -> Node3D:
    error = ""
    if role not in [1011,10212]:
        error = "unsupported_role"
        return null
    if FileAccess.get_sha256("res://assets/headgear/closure.json") != Pins.CLOSURE_SHA256:
        error = "closure_hash_mismatch"
        return null
    var closure: Dictionary = JSON.parse_string(FileAccess.get_file_as_string("res://assets/headgear/closure.json"))
    var spec: Dictionary = closure.roles[str(role)]
    var bytes: Dictionary = {}
    for relative in spec.files:
        var content := FileAccess.get_file_as_bytes("res://assets/characters/"+relative)
        var hash := HashingContext.new()
        hash.start(HashingContext.HASH_SHA256)
        hash.update(content)
        if hash.finish().hex_encode() != spec.files[relative]:
            error = "canonical_file_hash_mismatch:"+relative
            return null
        bytes[relative] = content
    var gltf: Dictionary = JSON.parse_string(bytes["player_unity_%d.gltf" % role].get_string_from_utf8())
    for buffer in gltf.buffers: buffer.uri = "data:application/octet-stream;base64,"+Marshalls.raw_to_base64(bytes[buffer.uri])
    for image in gltf.images: image.uri = "data:image/png;base64,"+Marshalls.raw_to_base64(bytes[image.uri])
    var document := GLTFDocument.new()
    var state := GLTFState.new()
    if document.append_from_buffer(JSON.stringify(gltf).to_utf8_buffer(),"",state) != OK:
        error = "canonical_import_failed"
        return null
    var model := document.generate_scene(state) as Node3D
    if model == null:
        error = "canonical_scene_missing"
        return null
    # Proof belongs to the same verified bytes used for this import, not node metadata.
    _proofs[model.get_instance_id()] = {"node":weakref(model),"role":role}
    return model

static func verified(model: Node3D, role: int) -> bool:
    if not is_instance_valid(model): return false
    for key in _proofs.keys():
        if _proofs[key].node.get_ref() == null: _proofs.erase(key)
    var proof: Dictionary = _proofs.get(model.get_instance_id(),{})
    return not proof.is_empty() and proof.node.get_ref() == model and proof.role == role

static func forget(model: Node3D) -> void:
    if is_instance_valid(model): _proofs.erase(model.get_instance_id())
