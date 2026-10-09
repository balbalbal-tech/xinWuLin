extends Node

# Explicit programmatic window resize; the later clicks are actual CUA input.
# Reuses the same compiled C# pointer fixture and production client assembly.
func _ready():
    var scene = load("res://QA/Task273PointerProbe.tscn").instantiate()
    add_child(scene)
    for i in range(6):
        await get_tree().process_frame
    get_window().size = Vector2i(1100, 740)
    for i in range(6):
        await get_tree().process_frame
    var result = {"kind": "programmatic_window_resize", "width": get_window().size.x, "height": get_window().size.y, "real_pointer_required_after_resize": true}
    var path = OS.get_environment("TASK273_POINTER_OUTPUT") + "/resize.json"
    var output = FileAccess.open(path, FileAccess.WRITE)
    output.store_string(JSON.stringify(result))
    output.close()
    print("TASK273_PROGRAMMATIC_RESIZE ", JSON.stringify(result))
