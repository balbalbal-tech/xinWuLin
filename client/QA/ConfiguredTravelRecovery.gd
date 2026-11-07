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
func wait_file(name,seconds=10.0):
    var until=Time.get_ticks_msec()+int(seconds*1000)
    while Time.get_ticks_msec()<until:
        if FileAccess.file_exists(session+"/"+name):return true
        await process_frame
    return require(false,"timed out waiting for fixture "+name)
func request_count():
    var count=0
    for item in JSON.parse_string(FileAccess.get_file_as_string(session+"/transport-events.json")):
        if item.event=="travel-request":count+=1
    return count
func run():
    root.size=Vector2i(1440,900)
    var target=JSON.parse_string(FileAccess.get_file_as_string(session+"/target.json"))
    root.add_child(load("res://Business/Business.tscn").instantiate())
    var first=await node_named("ConfiguredWorld_25",25.0)
    if first==null:return
    var old_hero=first.find_child("Actor_1",true,false)
    var initial=saved_position()
    if not require(initial.clientMapId==25 and initial.mapEpoch==11 and initial.revision==21,"real initial Main is map25 before any transfer"):return
    var outgoing=await portal_button(25,3758096409)
    if outgoing==null:return
    await click(outgoing.get_global_rect().get_center())
    if not await wait_file("dropped-committed-state.json"):return
    var dropped=JSON.parse_string(FileAccess.get_file_as_string(session+"/dropped-committed-state.json"))
    if not require(dropped.forwarded==false and dropped.persistedPosition.clientMapId==8 and dropped.persistedPosition.mapEpoch==12 and dropped.persistedPosition.revision==22,"proxy withheld exact target State only after real Host committed map8"):return
    if not require(root.find_child("ConfiguredWorld_8",true,false)==null,"dropped target State has not mounted destination before reconnect"):return
    if not await wait_file("cold-host-ready.json"):return
    var cold=JSON.parse_string(FileAccess.get_file_as_string(session+"/host-phase-2-loaded.json"))
    if not require(cold.clientMapId==8 and cold.mapEpoch==12 and cold.revision==22,"fresh Host process loaded the committed target from disk before reconnect"):return
    var disconnected=false
    var lost_deadline=Time.get_ticks_msec()+5000
    while Time.get_ticks_msec()<lost_deadline and not disconnected:
        for label in root.find_children("*","Label",true,false):
            if label.is_visible_in_tree() and label.text.begins_with("NEW 世界未就绪：连接已断开"):disconnected=true
        await process_frame
    if not require(disconnected,"actual Main has consumed the expected disconnect before manual recovery"):return
    var until=Time.get_ticks_msec()+5000
    var reconnect=null
    while Time.get_ticks_msec()<until and reconnect==null:
        for button in root.find_children("*","Button",true,false):
            if button.is_visible_in_tree() and button.text=="重新连接" and not button.disabled:reconnect=button
        await process_frame
    if not require(reconnect!=null,"actual recovery button remains reachable after forced connection loss"):return
    await click(reconnect.get_global_rect().get_center())
    var second=await node_named("ConfiguredWorld_8",20.0)
    if second==null:return
    await frames(8)
    if not require(not is_instance_valid(first) and not is_instance_valid(old_hero) and not is_instance_valid(outgoing),"reconnect retires old world actor and portal UI"):return
    var hero=second.find_child("Actor_1",true,false)
    if not require(is_instance_valid(hero) and abs(hero.position.x-target.arrivalX)<0.05 and abs(hero.position.z+target.arrivalZ)<0.05,"actual recovered Main mounts persisted destination and authority pose"):return
    await create_timer(0.4).timeout
    var at=saved_position()
    if not require(at.clientMapId==8 and at.mapEpoch==13 and at.revision==23 and request_count()==1,"new connection owns destination without automatically repeating Travel"):return
    var mini=root.find_child("ConfiguredExplorerMinimap",true,false)
    if not require(mini!=null and not mini.is_visible_in_tree(),"missing map8 minimap cannot retain old map25 image after recovery"):return
    var returning=await portal_button(8,3758096392)
    if returning==null:return
    await click(returning.get_global_rect().get_center())
    var third=await node_named("ConfiguredWorld_25",20.0)
    if third==null:return
    await frames(8);at=saved_position()
    if not require(at.clientMapId==25 and at.mapEpoch==14 and at.revision==24 and request_count()==2,"one explicit return after recovery makes exactly the second Travel and persists map25"):return
    if not require(not is_instance_valid(second) and not is_instance_valid(returning),"explicit return retires recovered destination owner"):return
    hero=third.find_child("Actor_1",true,false)
    if not require(is_instance_valid(hero) and abs(hero.position.x-target.startX)<0.05 and abs(hero.position.z+target.startZ)<0.05,"returned original map renders final persisted pose"):return
    if not require(mini.is_visible_in_tree(),"new map25 owner restores its original minimap only after return"):return
    var f=FileAccess.open(session+"/MAIN-RECOVERY-RESULT.json",FileAccess.WRITE)
    f.store_string(JSON.stringify({"passed":true,"checks":checks,"actualMain":true,"explicitManualReconnect":true,"realColdHostProcess":true,"droppedCommittedTargetState":true,"syntheticConfigurationInitialSaveProductionNewGuides":true}));f.close();quit(0)
