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
    var binding = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("camera-binding.json")))
    var spawn = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("scene-binding.json")))
    var c = binding.camera
    var viewport := SubViewport.new()
    viewport.size = Vector2i(1280,720)
    viewport.own_world_3d = true
    viewport.render_target_update_mode = SubViewport.UPDATE_DISABLED
    root.add_child(viewport)
    verify(FileAccess.get_sha256(OS.get_environment("JAILER_SCENE_GLTF")) == spawn.sceneGltfSha256, "pinned original scene identity")
    var document := GLTFDocument.new()
    var state := GLTFState.new()
    verify(document.append_from_file(OS.get_environment("JAILER_SCENE_GLTF"),state)==OK,"original scene import")
    var scene := document.generate_scene(state)
    viewport.add_child(scene)
    var assembly = load("res://assemble.gd").load_actor(folder)
    scene.add_child(assembly.actor)
    assembly.actor.position = Vector3(spawn.enginePosition[0],spawn.enginePosition[1],spawn.enginePosition[2])
    var camera := Camera3D.new()
    var m = c.rotationMatrix
    var unity_basis := Basis(Vector3(m[0],m[3],m[6]),Vector3(m[1],m[4],m[7]),Vector3(m[2],m[5],m[8]))
    var d := Basis(Vector3.RIGHT,Vector3.UP,Vector3(0,0,-1))
    camera.basis = d * unity_basis * d
    camera.position = Vector3(c.position[0],c.position[1],-c.position[2])
    camera.projection = Camera3D.PROJECTION_ORTHOGONAL
    camera.keep_aspect = Camera3D.KEEP_HEIGHT
    camera.size = c.size
    camera.near = c.near
    camera.far = c.far
    scene.add_child(camera)
    camera.make_current()
    await process_frame
    verify(viewport.size == Vector2i(1280,720) and viewport.get_camera_3d()==camera,"isolated logical viewport/camera")
    verify(camera.size==7 and binding.cameraSizeAlreadyFullHeight,"do not double converted orthographic height")
    verify(camera.global_basis.z.is_equal_approx(Vector3.UP),"source top-down camera forward points down")
    verify(scene.find_children("*","MeshInstance3D",true,false).size()==1733,"original scene and actor retained")
    var point: Vector3 = assembly.actor.global_position
    var local := camera.global_transform.affine_inverse() * point
    var depth := -local.z
    verify(depth > camera.near and depth < camera.far,"source spawn within clipping planes")
    verify(not camera.is_position_behind(point),"spawn in front of source camera")
    var pixel := camera.unproject_position(point)
    var expected := Vector2((local.x/(camera.size*1280.0/720.0)+0.5)*1280.0,(0.5-local.y/camera.size)*720.0)
    verify(pixel.distance_to(expected)<0.001,"independent orthographic projection")
    verify(Rect2(Vector2.ZERO,Vector2(1280,720)).has_point(pixel),"source spawn inside serialized camera frame")
    verify(camera.project_position(pixel,depth).distance_to(point)<0.00001,"projection roundtrip")
    verify(assembly.player.is_playing() and assembly.player.current_animation=="stand","source actor playback retained")
    verify(not spawn.headingApplied and not binding.runtimeCameraPoliciesApplied,"no inferred heading or runtime camera policy")
    var report := {"checks":checks,"pixel":[pixel.x,pixel.y],"depth":depth,"viewport":[1280,720],"orthographicFullHeight":camera.size,"mapOpened":false,"visualAccepted":false,"spawnHeadingApplied":false,"runtimeCameraPoliciesApplied":false}
    viewport.queue_free()
    await process_frame
    verify(root.get_child_count()==0,"cleanup")
    report.checks=checks
    var output:=FileAccess.open(folder.path_join("camera-validation.json"),FileAccess.WRITE)
    output.store_string(JSON.stringify(report,"  ")+"\n")
    print(JSON.stringify(report))
    quit(0)
