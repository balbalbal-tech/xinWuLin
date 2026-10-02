extends SceneTree
func _initialize():
    call_deferred('run_checks')
func all_nodes(node: Node) -> Array[Node]:
    var result: Array[Node] = [node]
    for child in node.get_children(): result.append_array(all_nodes(child))
    return result
func skin_bounds(model: Node3D) -> Dictionary:
    var low := Vector3(INF,INF,INF)
    var high := Vector3(-INF,-INF,-INF)
    var count := 0
    for n in all_nodes(model):
        if not n is MeshInstance3D: continue
        var mi := n as MeshInstance3D
        var sk := mi.get_node_or_null(mi.skeleton) as Skeleton3D
        for surface in mi.mesh.get_surface_count():
            var a = mi.mesh.surface_get_arrays(surface)
            var positions: PackedVector3Array = a[Mesh.ARRAY_VERTEX]
            var joints: PackedInt32Array = a[Mesh.ARRAY_BONES] if a[Mesh.ARRAY_BONES] != null else PackedInt32Array()
            var weights: PackedFloat32Array = a[Mesh.ARRAY_WEIGHTS] if a[Mesh.ARRAY_WEIGHTS] != null else PackedFloat32Array()
            for vi in positions.size():
                var pt := Vector3.ZERO
                if not sk or not mi.skin:
                    pt=mi.global_transform*positions[vi]
                    low=low.min(pt);high=high.max(pt);count+=1
                    continue
                for bi in range(4):
                    var bind_idx := joints[vi*4+bi]
                    var bone_idx := mi.skin.get_bind_bone(bind_idx)
                    if bone_idx < 0: bone_idx = sk.find_bone(mi.skin.get_bind_name(bind_idx))
                    pt += (sk.get_bone_global_pose(bone_idx) * mi.skin.get_bind_pose(bind_idx) * positions[vi]) * weights[vi*4+bi]
                pt = sk.global_transform * pt
                low = low.min(pt);high = high.max(pt);count += 1
    return {'vertices':count,'low':[low.x,low.y,low.z],'high':[high.x,high.y,high.z]}
func run_checks():
    var outputs := []
    var failed := false
    for name in ['player_m1','player_m2','player_w1','player_w2','monster_10001','monster_10005']:
        var base := OS.get_environment('JIANXIA_CHARACTER_ASSETS')
        if base.is_empty():base=ProjectSettings.globalize_path('res://assets/characters/')
        var data=JSON.parse_string(FileAccess.get_file_as_string(base+name+'.gltf'))
        for img in data.get('images',[]):img.uri='data:image/png;base64,'+Marshalls.raw_to_base64(FileAccess.get_file_as_bytes(base+img.uri))
        var document := GLTFDocument.new()
        var state := GLTFState.new()
        if document.append_from_buffer(JSON.stringify(data).to_utf8_buffer(),base,state)!=OK: failed=true;push_error('load failed '+name);continue
        var model := document.generate_scene(state) as Node3D
        root.add_child(model)
        var player: AnimationPlayer
        var skels := 0
        var bones := 0
        var meshes := 0
        for node in all_nodes(model):
            if node is AnimationPlayer: player=node
            if node is Skeleton3D: skels+=1;bones+=node.get_bone_count()
            if node is MeshInstance3D: meshes+=1
        var result := {'model':name,'skeletons':skels,'bones':bones,'meshes':meshes,'animations':[]}
        if not player or not skels: failed=true;push_error('No skeleton/animation '+name)
        else:
            var expected_aliases=['idle','run','attack','hurt','death']
            if name.begins_with('player_'):expected_aliases.append_array(['ride_idle','ride_run'])
            for alias in expected_aliases:
                if not player.has_animation(alias): failed=true;push_error('Missing alias '+name+' '+alias);continue
                var anim := player.get_animation(alias)
                player.play(alias);player.seek(0,true);player.advance(0)
                await process_frame
                var first = skin_bounds(model)
                player.seek(anim.length*0.5,true);player.advance(0)
                await process_frame
                var middle = skin_bounds(model)
                result['animations'].append({'alias':alias,'tracks':anim.get_track_count(),'duration':anim.length,'first_bounds':first,'middle_bounds':middle})
        outputs.append(result)
        model.queue_free()
        await process_frame
    var file := FileAccess.open('user://character-validation.json',FileAccess.WRITE)
    file.store_string(JSON.stringify(outputs,'  '));file.close()
    print('CHARACTER_VALIDATION '+JSON.stringify(outputs))
    quit(1 if failed else 0)
