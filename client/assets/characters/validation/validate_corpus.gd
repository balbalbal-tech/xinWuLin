extends SceneTree
func _initialize():
    call_deferred('run_checks')
func collect(node: Node) -> Array[Node]:
    var a: Array[Node]=[node]
    for child in node.get_children(): a.append_array(collect(child))
    return a
func run_checks():
    var base := OS.get_environment('JIANXIA_CHARACTER_ASSETS')
    if base.is_empty():base=ProjectSettings.globalize_path('res://assets/characters/')
    var manifest = JSON.parse_string(FileAccess.get_file_as_string(base+'manifest.json'))
    var report := {'engine':'Godot 4.6.3 .NET','method':'GLTFDocument.append_from_buffer with original PNG bytes embedded + generate_scene (headless, isolated from shared .import caches)','passed':[],'failed':[]}
    for expected in manifest.models:
        var state := GLTFState.new()
        var document := GLTFDocument.new()
        var data = JSON.parse_string(FileAccess.get_file_as_string(base+expected.id+'.gltf'))
        for source_image in data.get('images',[]):
            source_image.uri = 'data:image/png;base64,' + Marshalls.raw_to_base64(FileAccess.get_file_as_bytes(base+source_image.uri))
        var code := document.append_from_buffer(JSON.stringify(data).to_utf8_buffer(),base,state)
        if code!=OK:
            report.failed.append({'id':expected.id,'stage':'append_from_file','code':code});continue
        var node := document.generate_scene(state)
        if not node:
            report.failed.append({'id':expected.id,'stage':'generate_scene'});continue
        var skels := 0
        var meshes := 0
        var missing_textures := 0
        var bones := 0
        var aliases: Array[String] = []
        for n in collect(node):
            if n is Skeleton3D:skels+=1;bones+=n.get_bone_count()
            if n is MeshInstance3D:
                meshes+=1
                for surface in n.mesh.get_surface_count():
                    var material = n.mesh.surface_get_material(surface) as BaseMaterial3D
                    if not material or not material.albedo_texture or material.albedo_texture.get_width()<1: missing_textures+=1
            if n is AnimationPlayer:
                for alias in n.get_animation_list(): aliases.append(alias)
        var missing := []
        for alias in expected.animations:
            if not aliases.has(alias):missing.append(alias)
        var source_untextured := false
        for warning in expected.warnings:
            if warning.begins_with('No main texture:'):source_untextured=true
        if (expected.skin_count>0 and skels<1) or meshes<1 or (missing_textures>0 and not source_untextured) or not missing.is_empty():
            report.failed.append({'id':expected.id,'stage':'structure','skeletons':skels,'meshes':meshes,'missing_animations':missing,'missing_textures':missing_textures})
        else:report.passed.append({'id':expected.id,'skeletons':skels,'bones':bones,'meshes':meshes,'animations':aliases,'untextured_source_surfaces':missing_textures})
        node.free()
        if (report.passed.size()+report.failed.size())%100==0: print('CORPUS_PROGRESS ',report.passed.size(),' passed ',report.failed.size(),' failed')
    var out := FileAccess.open(base+'validation/full-corpus-validation.json',FileAccess.WRITE)
    out.store_string(JSON.stringify(report,'  '));out.close()
    print('CORPUS_RESULT ',report.passed.size(),' passed ',report.failed.size(),' failed')
    quit(0 if report.failed.is_empty() else 1)
