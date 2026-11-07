extends SceneTree
var checks = []
var session = OS.get_environment("SCENE_SESSION")
func _initialize(): call_deferred("run")
func _process(_delta):
    if FileAccess.file_exists(session+"/abort.signal"):
        quit(1)
    return false
func require(value, label):
    if not value:
        push_error("POINT_QA_FAILED " + label)
        quit(1)
        return false
    checks.append(label)
    print("PASS ", label)
    return true
func frames(n=4):
    for i in range(n): await process_frame
func node_named(n, seconds=15.0):
    var until=Time.get_ticks_msec()+int(seconds*1000)
    while Time.get_ticks_msec()<until:
        var node=root.find_child(n,true,false)
        if is_instance_valid(node) and not node.is_queued_for_deletion() and (not node is CanvasItem or node.is_visible_in_tree()) and (not node is Node3D or node.is_visible_in_tree()): return node
        await process_frame
    for label in root.find_children("*","Label",true,false):
        if label.is_visible_in_tree(): print("VISIBLE_LABEL ",label.text)
    push_error("POINT_NODE_TIMEOUT " + n)
    quit(1)
    return null
func key(code):
    var e=InputEventKey.new();e.keycode=code;e.physical_keycode=code;e.pressed=true;Input.parse_input_event(e)
    await frames(1)
    e=InputEventKey.new();e.keycode=code;e.physical_keycode=code;e.pressed=false;Input.parse_input_event(e)
    await frames()
func click(at, doubled=false):
    var motion=InputEventMouseMotion.new();motion.position=at;motion.global_position=at;Input.parse_input_event(motion)
    await frames(1)
    var e=InputEventMouseButton.new();e.position=at;e.global_position=at;e.button_index=MOUSE_BUTTON_LEFT;e.button_mask=MOUSE_BUTTON_MASK_LEFT;e.pressed=true;e.double_click=doubled;Input.parse_input_event(e)
    await frames(1)
    e=InputEventMouseButton.new();e.position=at;e.global_position=at;e.button_index=MOUSE_BUTTON_LEFT;e.pressed=false;Input.parse_input_event(e)
    await frames()
func saved_position():
    return JSON.parse_string(FileAccess.get_file_as_string(session+"/save/new-configured-world.character.json")).position
func portal_button(map_id, spawn):
    await key(KEY_M)
    var row=await node_named("WorldMapSelect_"+str(map_id))
    if row==null:return null
    await click(row.get_global_rect().get_center())
    var button=await node_named("WorldMapPortal_"+str(spawn))
    if button==null:return null
    if not require(not button.disabled,"actual Main roster enables explicit portal "+str(spawn)):return null
    return button
func run():
    root.size=Vector2i(1440,900)
    var target=JSON.parse_string(FileAccess.get_file_as_string(session+"/target.json"))
    root.add_child(load("res://Business/Business.tscn").instantiate())
    var first=await node_named("ConfiguredWorld_25",25.0)
    if first==null:return
    await create_timer(0.4).timeout
    var initial=saved_position()
    if not require(initial.clientMapId==25 and initial.mapEpoch==11 and initial.revision==21,"standing at outgoing portal does not implicitly travel"):return
    var outgoing=await portal_button(25,3758096409)
    if outgoing==null:return
    await click(outgoing.get_global_rect().get_center())
    var second=await node_named("ConfiguredWorld_8",20.0)
    if second==null:return
    await frames()
    if not require(not is_instance_valid(first),"travel retires original source world"):return
    if not require(not is_instance_valid(outgoing),"travel retires outgoing map button"):return
    var hero=second.find_child("Actor_1",true,false)
    if not require(is_instance_valid(hero) and abs(hero.position.x-target.arrivalX)<0.05 and abs(hero.position.z+target.arrivalZ)<0.05,"actual Main renders original destination at authoritative arrival"):return
    await create_timer(0.4).timeout
    var arrived=saved_position()
    if not require(arrived.clientMapId==8 and arrived.mapEpoch==12 and arrived.revision==22,"arrival at return portal does not implicitly travel and is persisted"):return
    var returning=await portal_button(8,3758096392)
    if returning==null:return
    await click(returning.get_global_rect().get_center())
    var third=await node_named("ConfiguredWorld_25",20.0)
    if third==null:return
    await frames()
    if not require(not is_instance_valid(second) and not is_instance_valid(returning),"reverse travel retires destination world and button"):return
    hero=third.find_child("Actor_1",true,false)
    if not require(is_instance_valid(hero) and abs(hero.position.x-target.startX)<0.05 and abs(hero.position.z+target.startZ)<0.05,"actual Main mounts returned original map and authority pose"):return
    await key(KEY_M)
    var map=await node_named("ConfiguredWorldMap")
    if not require(map!=null and map.visible,"map can reopen after both roster transitions"):return
    await key(KEY_ESCAPE)
    if not require(not map.visible,"map closes normally after round trip"):return
    var f=FileAccess.open(session+"/MAIN-TRAVEL-RESULT.json",FileAccess.WRITE)
    f.store_string(JSON.stringify({"passed":true,"checks":checks,"actualMain":true,"originalMap25And8":true,"nativeInput":true,"syntheticConfigurationInitialSaveProductionNewGuides":true}));f.close()
    quit(0)
