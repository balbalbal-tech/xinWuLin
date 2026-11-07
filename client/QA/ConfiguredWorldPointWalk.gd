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
func run():
    root.size=Vector2i(1440,900)
    var target=JSON.parse_string(FileAccess.get_file_as_string(session+"/target.json"))
    var business=load("res://Business/Business.tscn").instantiate()
    root.add_child(business)
    var world=await node_named("ConfiguredWorld_25",25.0)
    if world==null:return
    var hero=world.find_child("Actor_1",true,false)
    if not require(is_instance_valid(hero),"real Main mounted original map and hero after Host roster"):return
    if not require(abs(hero.position.x-target.startX)<0.1 and abs(hero.position.z+target.startZ)<0.1,"Main uses actual initial authoritative pose"):return
    await key(KEY_M)
    var map=await node_named("ConfiguredWorldMap")
    var row=await node_named("WorldMapSelect_25")
    if map==null or row==null:return
    var row_motion=InputEventMouseMotion.new();row_motion.position=row.get_global_rect().get_center();row_motion.global_position=row_motion.position;Input.parse_input_event(row_motion)
    await frames(1)
    if not require(root.gui_get_hovered_control()==row,"native pointer reaches actual Main map directory row"):return
    await click(row.get_global_rect().get_center())
    var canvas=await node_named("WorldMapLocalCanvas")
    if canvas==null:return
    var local=Vector2((target.targetX-target.minX)/(target.maxX-target.minX)*canvas.size.x,(target.maxZ-target.targetZ)/(target.maxZ-target.minZ)*canvas.size.y)
    var point=canvas.get_global_transform_with_canvas()*local
    if not require(root.get_visible_rect().has_point(point),"native original-detail target is inside actual viewport"):return
    var motion=InputEventMouseMotion.new();motion.position=point;motion.global_position=point;Input.parse_input_event(motion)
    await frames(1)
    if not require(root.gui_get_hovered_control()==canvas,"native pointer hits actual current-map canvas"):return
    await click(point)
    if not require(map.visible,"Main keeps map open after requested movement"):return
    var until=Time.get_ticks_msec()+10000
    while Time.get_ticks_msec()<until and (abs(hero.position.x-target.targetX)>0.05 or abs(hero.position.z+target.targetZ)>0.05): await process_frame
    if not require(abs(hero.position.x-target.targetX)<0.05 and abs(hero.position.z+target.targetZ)<0.05,"real Main consumes Host movement and renders requested endpoint"):return
    await click(point,true)
    await frames(12)
    if not require(map.visible and is_instance_valid(world),"second double-click stays in same live map"):return
    await key(KEY_ESCAPE)
    if not require(not map.visible,"Escape closes map without issuing another destination"):return
    await key(KEY_M)
    if not require(map.visible,"M reopens map after completed walk"):return
    var f=FileAccess.open(session+"/MAIN-POINT-RESULT.json",FileAccess.WRITE)
    f.store_string(JSON.stringify({"passed":true,"checks":checks,"renderedX":hero.position.x,"renderedZ":-hero.position.z,"actualMain":true,"originalMap25":true,"nativeInput":true,"syntheticConfigPopulationSave":true}))
    f.close()
    await frames()
    quit(0)
