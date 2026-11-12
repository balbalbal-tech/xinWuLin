extends Node
func _ready() -> void:
    call_deferred("run_leaf")
func fail(message: String) -> void:
    push_error(message)
    get_tree().quit(1)
func run_leaf() -> void:
    var before_orphans := int(Performance.get_monitor(Performance.OBJECT_ORPHAN_NODE_COUNT))
    var before_nodes := int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT))
    var script = load("res://CoordinateLeafProbe.cs")
    if script == null:
        fail("leaf_observer_script_missing")
        return
    var probe = script.new()
    if probe == null or not (probe is Node):
        fail("leaf_observer_creation_failed")
        return
    # Deferred on an already-ready tree: AddChild invokes child Ready before returning.
    # Gate the assumption below; never accept a deferred/not-ready observer.
    get_tree().root.add_child(probe)
    if not is_instance_valid(probe) or not probe.is_node_ready():
        fail("leaf_ready_not_returned")
        return
    probe.free()
    var invalid := not is_instance_valid(probe)
    var after_orphans := int(Performance.get_monitor(Performance.OBJECT_ORPHAN_NODE_COUNT))
    var after_nodes := int(Performance.get_monitor(Performance.OBJECT_NODE_COUNT))
    if not invalid or after_orphans != before_orphans or after_nodes != before_nodes:
        fail("leaf_node_cleanup_mismatch")
        return
    var report := {"scope":"LEAF_NODE_OBSERVATION_ONLY", "ready_returned":true, "observer_instance_invalid":invalid, "orphans_before":before_orphans, "orphans_after":after_orphans, "nodes_before":before_nodes, "nodes_after":after_nodes, "resource_release_proven":false}
    var path := OS.get_environment("LEAF_CLEANUP_REPORT")
    var file := FileAccess.open(path, FileAccess.WRITE)
    if file == null:
        fail("leaf_cleanup_report_open")
        return
    file.store_string(JSON.stringify(report) + "\n")
    file.close()
    print("CLEANUP LEAF nodes_balanced observer_invalid")
    # Do not override observer's queued exit code. Error logs and engine exit are independently required.
