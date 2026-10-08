extends Node3D
# Isolated, exact original appearance owner. No inventory, network, grants, stats,
# saves, production actor hooks or changes to the generic character converter.
const Pins = preload("res://Appearance/SourcePins.gd")
const RigLoader = preload("res://Appearance/OriginalRigLoader.gd")
const MaterialAdapter = preload("res://Appearance/ExactHeadgearMaterial.gd")
var error := ""
var revision := 0
var role := 0
var _model: Node3D
var _skeleton: Skeleton3D
var _target: SubViewport
var _originals: Array[MeshInstance3D] = []
var _original_visibility: Array[bool] = []
var _owned: Array[MeshInstance3D] = []
var _resources: Array[Resource] = []
var _closure: Dictionary = {}
var _applied := false
var _exiting := false

static func walk(node: Node) -> Array[Node]:
    var result: Array[Node] = [node]
    for child in node.get_children(): result.append_array(walk(child))
    return result

func initialize(model: Node3D, role_id: int, target: SubViewport) -> bool:
    if _model != null: return _reject("owner_already_initialized")
    if not MaterialAdapter.supported_target(target): return _reject("transparent_or_unproven_alpha_consumer_rejected")
    if role_id != 1011 and role_id != 10212: return _reject("unsupported_role")
    if FileAccess.get_sha256("res://assets/headgear/closure.json") != Pins.CLOSURE_SHA256: return _reject("closure_hash_mismatch")
    _closure = JSON.parse_string(FileAccess.get_file_as_string("res://assets/headgear/closure.json"))
    if not RigLoader.verified(model, role_id): return _reject("unverified_model")
    var skeletons: Array[Skeleton3D] = []
    for node in walk(model):
        if node is Skeleton3D: skeletons.append(node)
    if skeletons.size() != 1: return _reject("ambiguous_skeleton")
    _skeleton = skeletons[0]
    var names: Dictionary = {}
    for i in _skeleton.get_bone_count():
        var name := str(_skeleton.get_bone_name(i))
        if names.has(name): return _reject("duplicate_bone")
        names[name] = i
    var found_originals: Array[MeshInstance3D] = []
    var found_visibility: Array[bool] = []
    for name in _closure.roles[str(role_id)].defaultNodes:
        var matching: Array[MeshInstance3D] = []
        for node in walk(model):
            if node is MeshInstance3D and str(node.name) == name: matching.append(node)
        if matching.size() != 1: return _reject("exact_default_part_missing:"+name)
        found_originals.append(matching[0])
        found_visibility.append(matching[0].visible)
    _originals = found_originals
    _original_visibility = found_visibility
    _model = model
    _target = target
    role = role_id
    return true

func _reject(message: String) -> bool:
    error = message
    return false

func begin_request() -> int:
    revision += 1
    return revision

func cancel_pending() -> void:
    revision += 1

func apply(request_revision: int, expected_models: Array) -> bool:
    error = ""
    if request_revision != revision: return _reject("cancelled_or_stale_request")
    if _model == null or not is_instance_valid(_model): return _reject("owner_not_initialized")
    if not MaterialAdapter.supported_target(_target): return _reject("transparent_or_unproven_alpha_consumer_rejected")
    if expected_models != _closure.roles[str(role)].modelIds: return _reject("source_model_consensus_changed")
    if _applied: return true # Idempotent. One pair, never another layer of hats.
    var prepared: Array[MeshInstance3D] = []
    var resources: Array[Resource] = []
    for id in expected_models:
        var entry: Dictionary = _closure.parts[str(int(id))]
        var path := "res://" + str(entry.file)
        if FileAccess.get_sha256(path) != entry.sha256:
            _free_nodes(prepared)
            return _reject("part_hash_mismatch")
        var data: Dictionary = JSON.parse_string(FileAccess.get_file_as_string(path))
        if data.role != role or data.modelId != id or data.bones.size() != data.inverseBindMatrices.size():
            _free_nodes(prepared)
            return _reject("part_contract_mismatch")
        var material: Dictionary = MaterialAdapter.create(data.material, entry.material, _target)
        if material.has("error"):
            _free_nodes(prepared)
            return _reject(material.error)
        var built := _build(data, material.material)
        if built.has("error"):
            _free_nodes(prepared)
            return _reject(built.error)
        prepared.append(built.node)
        resources.append_array([built.mesh,built.skin,material.material,material.texture,material.shader])
    if request_revision != revision or not MaterialAdapter.supported_target(_target):
        _free_nodes(prepared)
        return _reject("cancelled_before_commit")
    # Commit only a complete pair. Neither canonical rig nor original resources move.
    for node in prepared:
        _model.add_child(node)
        node.skeleton = node.get_path_to(_skeleton)
    for original in _originals: original.visible = false
    _owned = prepared
    _resources = resources
    _applied = true
    return true

func _build(data: Dictionary, material: ShaderMaterial) -> Dictionary:
    var skin := Skin.new()
    for i in data.bones.size():
        var bone := _skeleton.find_bone(data.bones[i])
        if bone < 0: return {"error":"missing_canonical_bone:"+str(data.bones[i])}
        var m: Array = data.inverseBindMatrices[i]
        var pose := Transform3D(Basis(Vector3(m[0],m[4],m[8]),Vector3(m[1],m[5],m[9]),Vector3(m[2],m[6],m[10])),Vector3(m[3],m[7],m[11]))
        skin.add_bind(bone,pose)
        skin.set_bind_name(i,data.bones[i])
    var positions := PackedVector3Array()
    var normals := PackedVector3Array()
    var uv := PackedVector2Array()
    var joints := PackedInt32Array()
    var weights := PackedFloat32Array()
    for p in data.positions: positions.append(Vector3(p[0],p[1],p[2]))
    for p in data.normals: normals.append(Vector3(p[0],p[1],p[2]))
    for p in data.uv: uv.append(Vector2(p[0],p[1]))
    for values in data.joints:
        for value in values: joints.append(int(value))
    for values in data.weights:
        for value in values: weights.append(float(value))
    var arrays: Array = []
    arrays.resize(Mesh.ARRAY_MAX)
    arrays[Mesh.ARRAY_VERTEX] = positions
    arrays[Mesh.ARRAY_NORMAL] = normals
    arrays[Mesh.ARRAY_TEX_UV] = uv
    arrays[Mesh.ARRAY_BONES] = joints
    arrays[Mesh.ARRAY_WEIGHTS] = weights
    arrays[Mesh.ARRAY_INDEX] = PackedInt32Array(data.indices)
    var mesh := ArrayMesh.new()
    mesh.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES,arrays)
    mesh.surface_set_material(0,material)
    var node := MeshInstance3D.new()
    node.name = "SourceHeadgear_"+str(int(data.modelId))
    node.mesh = mesh
    node.skin = skin
    node.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
    # Source is a single combined mesh: explicit surface order avoids accidental
    # distance sorting between the two new parts in this bounded opaque fixture.
    material.render_priority = 1 if int(data.slot) == 2 else 0
    return {"node":node,"mesh":mesh,"skin":skin}

func remove(restore_originals := true) -> void:
    cancel_pending()
    if restore_originals:
        for i in _originals.size():
            if is_instance_valid(_originals[i]): _originals[i].visible = _original_visibility[i]
    _free_nodes(_owned, _exiting)
    _owned.clear()
    _resources.clear()
    _applied = false

static func _free_nodes(nodes: Array[MeshInstance3D], defer_tree_change := false) -> void:
    for node in nodes:
        if is_instance_valid(node):
            node.mesh = null
            node.skin = null
            node.visible = false
            if defer_tree_change:
                node.queue_free() # Parent may be in remove_child/_exit_tree. No reentrant mutation.
            else:
                if node.get_parent() != null: node.get_parent().remove_child(node)
                node.free()

func _process(_delta: float) -> void:
    if _applied and not MaterialAdapter.supported_target(_target):
        remove()
        error = "target_became_alpha_consuming_rejected"

func owned_nodes() -> Array[MeshInstance3D]: return _owned.duplicate()
func resource_refs() -> Array[WeakRef]:
    var refs: Array[WeakRef] = []
    for resource in _resources: refs.append(weakref(resource))
    return refs
static func _restore_surviving_host(model_ref: WeakRef, originals: Array[WeakRef], visibility: Array[bool]) -> void:
    var host = model_ref.get_ref()
    if host == null or not host.is_inside_tree() or host.is_queued_for_deletion(): return
    for i in originals.size():
        var original = originals[i].get_ref()
        if original != null and not original.is_queued_for_deletion(): original.visible = visibility[i]

func _exit_tree() -> void:
    _exiting = true
    var original_refs: Array[WeakRef] = []
    for original in _originals: original_refs.append(weakref(original))
    # Never restore parts while their owner is dying. After tree-exit completes,
    # restore only if the canonical host actually survived (component-only detach).
    if is_instance_valid(_model):
        _restore_surviving_host.bind(weakref(_model),original_refs,_original_visibility.duplicate()).call_deferred()
    remove(false)
