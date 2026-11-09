extends SceneTree

var errors: Array[String] = []
var checks := 0
var failure_count := 0
var expected := {}
var gltf := {}
var manifest := {}
var instances := 0
var texture_hashes := {}

func check(ok: bool, label: String) -> void:
	checks += 1
	if not ok:
		failure_count += 1
		if errors.size() < 30:
			errors.append(label)

func _init() -> void:
	call_deferred("run_probe")

func finish() -> void:
	var report := {"status": "PASS_STATIC_GODOT_IMPORT_NOT_OPEN" if errors.is_empty() else "FAIL", "checks": checks, "failure_count": failure_count, "mesh_instances": instances, "unique_texture_checks": texture_hashes.size(), "errors": errors, "godot_version": Engine.get_version_info(), "visual_acceptance": false, "map_opened": false}
	var file := FileAccess.open("res://result.json", FileAccess.WRITE)
	if file:
		file.store_string(JSON.stringify(report, "\t") + "\n")
	print(JSON.stringify(report))
	quit(0 if errors.is_empty() else 1)

func run_probe() -> void:
	gltf = JSON.parse_string(FileAccess.get_file_as_string("res://resources/tianlao518.gltf"))
	manifest = JSON.parse_string(FileAccess.get_file_as_string("res://resources/manifest.json"))
	for row in gltf["nodes"]:
		var label: String = row["name"]
		expected[label.get_slice("_", label.get_slice_count("_") - 1)] = row
	var packed = load("res://resources/tianlao518.gltf")
	check(packed is PackedScene, "glTF imported as PackedScene")
	if not packed is PackedScene:
		finish()
		return
	var scene = packed.instantiate()
	root.add_child(scene)
	walk(scene)
	check(instances == 1731, "all 1731 instances imported")
	scene.queue_free()
	finish()

func walk(node: Node) -> void:
	if node is MeshInstance3D:
		inspect_mesh(node)
	for child in node.get_children():
		walk(child)

func inspect_mesh(node: MeshInstance3D) -> void:
	instances += 1
	var label := str(node.name)
	var ident := label.get_slice("_", label.get_slice_count("_") - 1)
	check(expected.has(ident), "source renderer identity " + label)
	if not expected.has(ident):
		return
	var row: Dictionary = expected[ident]
	var m: Array = row["matrix"]
	var basis := Basis(Vector3(m[0], m[1], m[2]), Vector3(m[4], m[5], m[6]), Vector3(m[8], m[9], m[10]))
	var origin := Vector3(m[12], m[13], m[14])
	check(node.global_transform.basis.is_equal_approx(basis), "basis " + ident)
	check(node.global_position.distance_to(origin) < 0.0001, "origin " + ident)
	check(node.mesh != null and node.mesh.get_surface_count() == 1, "mesh surface " + ident)
	if node.mesh == null or node.mesh.get_surface_count() != 1:
		return
	var arrays := node.mesh.surface_get_arrays(0)
	check(arrays[Mesh.ARRAY_VERTEX].size() > 0 and arrays[Mesh.ARRAY_TEX_UV].size() == arrays[Mesh.ARRAY_VERTEX].size(), "vertex UV arrays " + ident)
	var material = node.get_active_material(0)
	check(material is BaseMaterial3D, "material type " + ident)
	if not material is BaseMaterial3D:
		return
	check(material.shading_mode == BaseMaterial3D.SHADING_MODE_UNSHADED, "unlit " + ident)
	check(material.transparency == BaseMaterial3D.TRANSPARENCY_ALPHA, "alpha blend " + ident)
	check(material.cull_mode == BaseMaterial3D.CULL_DISABLED, "double sided " + ident)
	var primitive: Dictionary = gltf["meshes"][int(row["mesh"])]["primitives"][0]
	var positions: Dictionary = gltf["accessors"][int(primitive["attributes"]["POSITION"])]
	var low := Vector3(positions["min"][0], positions["min"][1], positions["min"][2])
	var high := Vector3(positions["max"][0], positions["max"][1], positions["max"][2])
	var actual_bounds := node.mesh.get_aabb()
	check(actual_bounds.position.distance_to(low) < 0.0001 and actual_bounds.end.distance_to(high) < 0.0001, "imported local mesh bounds " + ident)
	var index_count := int(gltf["accessors"][int(primitive["indices"])]["count"])
	check(arrays[Mesh.ARRAY_INDEX].size() == index_count, "triangle index count " + ident)
	var image_index := int(gltf["materials"][int(primitive["material"])]["pbrMetallicRoughness"]["baseColorTexture"]["index"])
	var image_uri: String = gltf["images"][image_index]["uri"]
	var receipt: Dictionary = manifest["textures"][image_index]
	check(material.albedo_texture != null, "texture " + ident)
	if material.albedo_texture == null or texture_hashes.has(image_uri):
		return
	var image: Image = material.albedo_texture.get_image()
	check(image != null, "decoded imported image " + image_uri)
	if image == null:
		return
	if image.is_compressed():
		check(image.decompress() == OK, "image decompress " + image_uri)
	image.clear_mipmaps()
	image.convert(Image.FORMAT_RGBA8)
	check(image.get_width() == int(receipt["width"]) and image.get_height() == int(receipt["height"]), "image dimensions " + image_uri)
	var hash := HashingContext.new()
	hash.start(HashingContext.HASH_SHA256)
	hash.update(image.get_data())
	var digest := hash.finish().hex_encode()
	texture_hashes[image_uri] = digest
	check(digest == receipt["rgbaSha256"], "original pixel equality " + image_uri)
