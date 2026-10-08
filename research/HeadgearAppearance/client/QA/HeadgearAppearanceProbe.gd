extends Node
const Appearance = preload("res://Appearance/OwnedHeadgearAppearance.gd")
const MaterialAdapter = preload("res://Appearance/ExactHeadgearMaterial.gd")
const RigLoader = preload("res://Appearance/OriginalRigLoader.gd")
const Pins = preload("res://Appearance/SourcePins.gd")
var checks: Array[String] = []
var completed_roles: Array[int] = []
var output := ""
var target: SubViewport
var model: Node3D
var camera: Camera3D
var closure: Dictionary
var baseline_materials: Array[ShaderMaterial] = []
var shader_results: Array = []

func check(condition: bool, message: String) -> void:
    if not condition:
        push_error("HEADGEAR_APPEARANCE_FAIL " + message)
        get_tree().quit(1)
        assert(condition, message)
    checks.append(message)
    print("HEADGEAR_CHECK " + message)

func frames(count := 3) -> void:
    for i in count: await get_tree().process_frame

func capture(name: String) -> void:
    await RenderingServer.frame_post_draw
    var image := target.get_texture().get_image()
    check(not image.is_empty(), "rendered image " + name)
    check(image.get_pixel(0,0).a > .99, "opaque-only target " + name)
    if not output.is_empty(): check(image.save_png(output.path_join(name + ".png")) == OK, "capture " + name)

func load_role(role: int) -> Node3D:
    var result := RigLoader.create(role)
    check(result != null,"exact canonical import %d %s" % [role,RigLoader.error])
    check(RigLoader.verified(result,role),"instance-bound source proof %d" % role)
    return result

func baseline_adapter(role: int) -> void:
    baseline_materials.clear()
    # Same source RGB/clip/depth adapter already used by ActorView; this fixture
    # scopes it to the hash-verified two canonical glTF closures only.
    var prefix := "mod_m1_1010_" if role == 1011 else "mod_w1_1010_"
    var priorities := {"0_mesh":1,"1_mesh":0,"2_mesh":2,"3_mesh":3}
    for node in Appearance.walk(model):
        if node is MeshInstance3D:
            var suffix := str(node.name).trim_prefix(prefix)
            check(priorities.has(suffix),"exact canonical part " + str(node.name))
            var original := node.get_active_material(0) as StandardMaterial3D
            check(original != null and original.albedo_texture != null,"original canonical material " + suffix)
            var shader := Shader.new()
            shader.code = MaterialAdapter.CODE
            var material := ShaderMaterial.new()
            material.shader = shader
            material.set_shader_parameter("source_texture",original.albedo_texture)
            material.set_shader_parameter("alpha_cut",original.alpha_scissor_threshold)
            material.render_priority = priorities[suffix]
            node.set_surface_override_material(0,material)
            baseline_materials.append(material)

func skeleton() -> Skeleton3D:
    for node in Appearance.walk(model):
        if node is Skeleton3D: return node
    return null

func animation() -> AnimationPlayer:
    for node in Appearance.walk(model):
        if node is AnimationPlayer: return node
    return null

func pose_snapshot() -> Array:
    var result: Array = []
    var rig := skeleton()
    for bone in rig.get_bone_count(): result.append(rig.get_bone_pose(bone))
    return result

func rest_snapshot() -> Array:
    var result: Array = []
    var rig := skeleton()
    for bone in rig.get_bone_count(): result.append(rig.get_bone_rest(bone))
    return result

func clip(name: String, time: float) -> void:
    var player := animation()
    check(player != null,"original animation player")
    var found := ""
    for candidate in player.get_animation_list():
        if candidate == name or candidate.ends_with("/" + name): found = candidate
    check(not found.is_empty(),"original clip " + name)
    player.active = true
    player.play(found)
    player.seek(time,true)
    player.speed_scale = 0
    await frames()

func geometry(node: MeshInstance3D) -> PackedVector3Array:
    var baked := node.bake_mesh_from_current_skeleton_pose()
    return baked.surface_get_arrays(0)[Mesh.ARRAY_VERTEX]

func test_role(role: int) -> void:
    model = load_role(role)
    target.add_child(model)
    baseline_adapter(role)
    await clip("idle",.3)
    var owner := Appearance.new()
    model.add_child(owner)
    check(owner.initialize(model,role,target),"owner initialized " + str(role) + " " + owner.error)
    check(not owner.initialize(model,role,target),"repeat initialization rejected")
    var fake := Node3D.new()
    fake.set_meta("verified_source_role",role)
    var refused := Appearance.new()
    check(not refused.initialize(fake,role,target) and refused.error == "unverified_model","metadata cannot forge canonical source proof")
    fake.free()
    refused.free()
    var entry: Dictionary = closure.parts[str(int(closure.roles[str(role)].modelIds[0]))].material
    var tampered: Dictionary = entry.duplicate(true)
    tampered.guid = "00000000000000000000000000000000"
    check(MaterialAdapter.create(tampered,entry,target).has("error"),"wrong material GUID rejected before texture allocation")
    tampered = entry.duplicate(true)
    tampered.shaderSha256 = "wrong"
    check(MaterialAdapter.create(tampered,entry,target).has("error"),"wrong shader bytes rejected before texture allocation")
    var source_rest := rest_snapshot()
    var source_pose := pose_snapshot()
    var parts: Array = closure.roles[str(role)].modelIds
    var wrong := owner.begin_request()
    check(not owner.apply(wrong,[999,998]) and owner.error == "source_model_consensus_changed","no guessed resource consensus")
    var cancelled := owner.begin_request()
    owner.cancel_pending()
    check(not owner.apply(cancelled,parts),"cancelled request rejected before resource allocation")
    var request := owner.begin_request()
    check(owner.apply(request,parts),"source pair applied " + str(role) + " " + owner.error)
    check(owner.owned_nodes().size() == 2,"exactly two owned replacement parts")
    check(rest_snapshot() == source_rest and pose_snapshot() == source_pose,"canonical rest and current animation untouched by replacement")
    var original_meshes := []
    for node in Appearance.walk(model):
        if node is MeshInstance3D and str(node.name).begins_with("mod_"): original_meshes.append(node)
    check(original_meshes.size() == 4,"torso and legs nodes preserved")
    for original in original_meshes:
        var replaced: bool = str(original.name) in closure.roles[str(role)].defaultNodes
        check(original.visible != replaced,"only hair/face visibility replaced " + str(original.name))
    check(owner.apply(request,parts) and owner.owned_nodes().size() == 2,"repeat same request idempotent")
    for angle in [0,90,180]:
        model.rotation_degrees.y = angle
        await frames()
        await capture("%d-idle-%03d" % [role,angle])
    model.rotation_degrees.y = 0
    await clip("run",.15)
    var hair := owner.owned_nodes()[0]
    var run_a := geometry(hair)
    await clip("run",.38)
    var run_b := geometry(hair)
    check(run_a != run_b,"source body animation deforms headgear " + str(role))
    await capture("%d-run" % role)
    if role == 1011:
        await clip("attack",.3)
        await capture("%d-attack" % role)
    await clip("idle",.3)
    animation().active = false
    var rig := skeleton()
    var head := rig.find_bone("Bip001 Head")
    var before_head := geometry(hair)
    rig.set_bone_pose_rotation(head,rig.get_bone_pose_rotation(head)*Quaternion(Vector3.UP,.6))
    rig.force_update_all_bone_transforms()
    await frames()
    var after_head := geometry(hair)
    check(before_head != after_head,"head turn deforms head-weighted vertices " + str(role))
    if role == 10212:
        var spec: Dictionary = JSON.parse_string(FileAccess.get_file_as_string("res://assets/headgear/1287.json"))
        var fixed_spine := 0
        var moved_head := 0
        for i in spec.positions.size():
            var bone_name: String = spec.bones[int(spec.joints[i][0])]
            if bone_name in ["Bip001 Spine","Bip001 Spine1"]:
                check(before_head[i].distance_to(after_head[i]) < .00001,"female spine vertex remains independent of head turn " + str(i))
                fixed_spine += 1
            elif before_head[i].distance_to(after_head[i]) > .00001: moved_head += 1
        check(fixed_spine == 22 and moved_head > 70,"female drape uses 22 spine and 84 head vertices")
    await capture("%d-head-turn" % role)
    # A context change cannot quietly turn this into a transparent UI renderer.
    target.transparent_bg = true
    await frames()
    check(owner.owned_nodes().is_empty() and owner.error == "target_became_alpha_consuming_rejected","active appearance fails closed if target starts consuming alpha")
    check(not owner.apply(owner.begin_request(),parts),"transparent target rejected before attachment")
    target.transparent_bg = false
    for repetition in 6:
        var request2 := owner.begin_request()
        check(owner.apply(request2,parts),"repeat apply " + str(repetition))
        var weak_resources := owner.resource_refs()
        owner.remove()
        await frames()
        check(owner.owned_nodes().is_empty(),"remove clears owned nodes " + str(repetition))
        for resource in weak_resources: check(resource.get_ref() == null,"owned resource released")
        for original in original_meshes: check(original.visible,"original visibility restored")
    check(rest_snapshot() == source_rest,"canonical rest remains exact after repeats")
    check(owner.apply(owner.begin_request(),parts),"apply before owner removal")
    var final_refs := owner.resource_refs()
    model.remove_child(owner)
    owner.free()
    await frames()
    for resource in final_refs: check(resource.get_ref() == null,"owner exit frees resources")
    for original in original_meshes: check(original.visible,"owner exit restores default appearance")
    RigLoader.forget(model)
    target.remove_child(model)
    model.free()
    model = null
    baseline_materials.clear()
    await frames()
    model = load_role(role)
    target.add_child(model)
    var dying_owner := Appearance.new()
    model.add_child(dying_owner)
    check(dying_owner.initialize(model,role,target),"dying-host owner initialized")
    check(dying_owner.apply(dying_owner.begin_request(),parts),"dying-host pair attached")
    var dying_resources := dying_owner.resource_refs()
    var dying_nodes: Array[WeakRef] = []
    for node in dying_owner.owned_nodes(): dying_nodes.append(weakref(node))
    var model_ref: WeakRef = weakref(model)
    RigLoader.forget(model)
    model.queue_free()
    model = null
    await frames()
    check(model_ref.get_ref() == null,"dying host fully released")
    for resource in dying_resources: check(resource.get_ref() == null,"dying-host resource released")
    for node in dying_nodes: check(node.get_ref() == null,"dying-host node released")
    completed_roles.append(role)

func shader_probe() -> void:
    # Synthetic threshold, blend, depth and culling checks precede original-texture samples.
    var camera_probe := Camera3D.new()
    camera_probe.projection = Camera3D.PROJECTION_ORTHOGONAL
    camera_probe.size = 2
    camera_probe.position = Vector3(0,0,3)
    camera_probe.current = true
    target.add_child(camera_probe)
    var shader := Shader.new()
    shader.code = """shader_type spatial;
render_mode unshaded, cull_disabled, blend_mix, depth_draw_always, fog_disabled;
uniform vec4 source_rgba;
void fragment(){ if(source_rgba.a < 0.5) discard; ALBEDO=source_rgba.rgb; ALPHA=source_rgba.a; }
"""
    var quad := MeshInstance3D.new()
    quad.mesh = QuadMesh.new()
    var material := ShaderMaterial.new()
    material.shader = shader
    quad.material_override = material
    target.add_child(quad)
    for alpha in [.49,.5,.75,1.0]:
        material.set_shader_parameter("source_rgba",Vector4(1,0,0,alpha))
        target.transparent_bg = false
        await frames()
        await RenderingServer.frame_post_draw
        var sampled: Color = target.get_texture().get_image().get_pixel(320,360)
        # Clear background is fixed at RGB(.08,.1,.12); Compatibility is sRGB output.
        var expected := Color(.08,.1,.12,1) if alpha < .5 else Color(alpha+.08*(1-alpha),.1*(1-alpha),.12*(1-alpha),1)
        check(abs(sampled.r-expected.r)<.018 and abs(sampled.g-expected.g)<.018 and abs(sampled.b-expected.b)<.018,"source clip plus RGB blend alpha " + str(alpha))
        shader_results.append({"alpha":alpha,"actualOpaque":[sampled.r,sampled.g,sampled.b,sampled.a],"expectedFinalRgb":[expected.r,expected.g,expected.b]})
    target.transparent_bg = true
    material.set_shader_parameter("source_rgba",Vector4(1,0,0,.5))
    await frames()
    await RenderingServer.frame_post_draw
    var transparency: Color = target.get_texture().get_image().get_pixel(320,360)
    check(abs(transparency.a-.5)<.018 and abs(transparency.a-.25)>.2,"documented transparent RGBA mismatch; no transparent activation")
    shader_results.append({"alpha":.5,"godotTransparentAlpha":transparency.a,"sourceTransparentAlpha":.25,"parity":false})
    target.transparent_bg = false
    var back := MeshInstance3D.new()
    back.mesh = QuadMesh.new()
    var back_material := ShaderMaterial.new()
    back_material.shader = shader
    back_material.set_shader_parameter("source_rgba",Vector4(0,1,0,1))
    back.material_override = back_material
    back_material.render_priority = 1
    target.add_child(back)
    quad.position.z = .5
    material.render_priority = 0
    material.set_shader_parameter("source_rgba",Vector4(1,0,0,.5))
    await frames()
    await RenderingServer.frame_post_draw
    var depth_write: Color = target.get_texture().get_image().get_pixel(320,360)
    check(abs(depth_write.r-.54)<.018 and depth_write.g<.08,"source ZWrite blocks later farther geometry")
    material.set_shader_parameter("source_rgba",Vector4(1,0,0,.49))
    await frames()
    await RenderingServer.frame_post_draw
    var cutoff_depth: Color = target.get_texture().get_image().get_pixel(320,360)
    check(cutoff_depth.g>.98 and cutoff_depth.r<.02,"clipped fragment does not write depth")
    material.set_shader_parameter("source_rgba",Vector4(1,0,0,.5))
    back.position.z = .5
    await frames()
    await RenderingServer.frame_post_draw
    var equal_depth: Color = target.get_texture().get_image().get_pixel(320,360)
    check(equal_depth.g>.98 and equal_depth.r<.02,"source LEqual accepts later equal-depth geometry")
    back.position.z = 0
    back_material.render_priority = -1
    await frames()
    await RenderingServer.frame_post_draw
    var order: Color = target.get_texture().get_image().get_pixel(320,360)
    check(abs(order.r-.5)<.018 and abs(order.g-.5)<.018,"explicit draw order preserves alpha color accumulation")
    target.remove_child(back)
    back.free()
    quad.rotation_degrees.y = 180
    await frames()
    await RenderingServer.frame_post_draw
    var two_sided: Color = target.get_texture().get_image().get_pixel(320,360)
    check(abs(two_sided.r-.54)<.018,"source Cull Off retains back faces")
    quad.rotation_degrees.y = 0
    var source_shader := Shader.new()
    source_shader.code = """shader_type spatial;
render_mode unshaded, cull_disabled, blend_mix, depth_draw_always, fog_disabled;
uniform sampler2D source_texture : source_color, filter_linear, repeat_enable;
uniform vec2 source_uv;
void fragment(){ vec4 c=texture(source_texture,source_uv); if(c.a<0.5) discard; ALBEDO=c.rgb; ALPHA=c.a; }
"""
    material.shader = source_shader
    for id in [1151,1287]:
        var source_spec: Dictionary = closure.parts[str(id)].material
        var source_image := Image.load_from_file("res://assets/headgear/"+str(source_spec.texture))
        var tex := ImageTexture.create_from_image(source_image)
        var pixel := Vector2i(-1,-1)
        for y in source_image.get_height():
            for x in source_image.get_width():
                var color := source_image.get_pixel(x,y)
                if color.a >= .5 and color.a < .51:
                    pixel = Vector2i(x,y)
                    break
            if pixel.x >= 0: break
        check(pixel.x>=0,"original surviving semi-transparent texel exists " + str(id))
        var color := source_image.get_pixel(pixel.x,pixel.y)
        material.set_shader_parameter("source_texture",tex)
        material.set_shader_parameter("source_uv",(Vector2(pixel)+Vector2(.5,.5))/Vector2(source_image.get_size()))
        await frames()
        await RenderingServer.frame_post_draw
        var actual: Color = target.get_texture().get_image().get_pixel(320,360)
        var expected := Color(color.r*color.a+.08*(1-color.a),color.g*color.a+.1*(1-color.a),color.b*color.a+.12*(1-color.a),1)
        check(abs(actual.r-expected.r)<.018 and abs(actual.g-expected.g)<.018 and abs(actual.b-expected.b)<.018,"actual original texel clip and RGB blend " + str(id))
        shader_results.append({"modelId":id,"sourcePixel":[pixel.x,pixel.y],"rgba":[color.r,color.g,color.b,color.a],"actualOpaque":[actual.r,actual.g,actual.b,actual.a],"expectedRgb":[expected.r,expected.g,expected.b]})
    target.remove_child(quad)
    quad.free()
    target.remove_child(camera_probe)
    camera_probe.free()

func _ready() -> void:
    output = OS.get_environment("HEADGEAR_APPEARANCE_OUTPUT")
    if not output.is_empty(): DirAccess.make_dir_recursive_absolute(output)
    check(DisplayServer.get_name() != "headless","real rendered diagnostic required")
    check(FileAccess.get_sha256("res://assets/headgear/closure.json") == Pins.CLOSURE_SHA256,"pinned fixture closure")
    closure = JSON.parse_string(FileAccess.get_file_as_string("res://assets/headgear/closure.json"))
    target = SubViewport.new()
    target.size = Vector2i(640,720)
    target.own_world_3d = true
    target.transparent_bg = false
    target.set_meta("opaque_final_rgb_only",true)
    target.render_target_update_mode = SubViewport.UPDATE_ALWAYS
    add_child(target)
    var picture := TextureRect.new()
    picture.texture = target.get_texture()
    picture.position = Vector2(180,20)
    picture.size = Vector2(640,720)
    add_child(picture)
    # Texture is alpha=1 throughout. No destination alpha of source rendering is consumed.
    await shader_probe()
    camera = Camera3D.new()
    camera.projection = Camera3D.PROJECTION_ORTHOGONAL
    camera.size = 1.85
    camera.position = Vector3(0,.8,3)
    camera.current = true
    target.add_child(camera)
    for role_id in [1011,10212]: await test_role(role_id)
    check(completed_roles == [1011,10212],"both role coroutines completed every lifetime check")
    var report := {"passed":true,"scope":"isolated opaque final-RGB appearance only", "sourceRgbaParity":false,"transparentUiActivationAllowed":false,"productionActivated":false,"checks":checks,"shader":shader_results,"femaleAttack":"not present in canonical 10212; original idle/run tested"}
    if not output.is_empty():
        var file := FileAccess.open(output.path_join("report.json"),FileAccess.WRITE)
        file.store_string(JSON.stringify(report,"  "))
    print("HEADGEAR_APPEARANCE_PASS checks="+str(checks.size()))
    get_tree().quit()
