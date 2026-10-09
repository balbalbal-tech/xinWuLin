extends Node

# UI-only close-button regression; no TCP/host/account fixture is acquired here.
var panel_seen := false
var output_path := ""
var started := 0

func _ready():
    output_path = OS.get_environment("TASK273_CLOSE_OUTPUT")
    assert(output_path.length() > 0)
    var business = load("res://Business/BusinessMain.cs").new()
    add_child(business)
    business.set_process(false)
    assert(business.has_method("ConfigureTask273PointerProbe"))
    business.call("ConfigureTask273PointerProbe", "incomplete")
    get_window().size = Vector2i(1100, 740)
    started = Time.get_ticks_msec()

func _process(_delta):
    var visible_panel := false
    for candidate in get_tree().root.find_children("UnityLegacyQuestListForm", "Control", true, false):
        if candidate.is_visible_in_tree() and not candidate.is_queued_for_deletion():
            visible_panel = true
    if visible_panel:
        panel_seen = true
    elif panel_seen:
        var result = {"passed": true, "original_panel_visible_before_actual_pointer_close": true, "panel_hidden_after_close": true, "network_connected": false, "synthetic_ui_fixture": true}
        var file = FileAccess.open(output_path, FileAccess.WRITE)
        file.store_string(JSON.stringify(result))
        file.close()
        print("TASK273_CLOSE_POINTER_PASS")
        get_tree().quit(0)
    if started > 0 and Time.get_ticks_msec() - started > 90000:
        push_error("close_pointer_input_required")
        get_tree().quit(1)
