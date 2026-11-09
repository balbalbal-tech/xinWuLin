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
    var adapter = load("res://direction_presentation.gd")
    var folder := OS.get_environment("JAILER_RESOURCES")
    var fixture = JSON.parse_string(FileAccess.get_file_as_string(folder.path_join("direction-cases.json")))
    var assembly = load("res://assemble.gd").load_actor(folder)
    var parent := Node3D.new()
    parent.rotation.y = 0.35
    parent.position = Vector3(2, 0, 3)
    parent.add_child(assembly.actor)
    root.add_child(parent)
    await process_frame
    for row in fixture.cases:
        var d = row.serverDirection
        var result = adapter.convert_server_direction(Vector3(d[0], d[1], d[2]))
        verify(result.ok, "explicit valid direction accepted")
        var cols = row.expectedColumns
        var expected := Basis(Vector3(cols[0][0],cols[0][1],cols[0][2]), Vector3(cols[1][0],cols[1][1],cols[1][2]), Vector3(cols[2][0],cols[2][1],cols[2][2]))
        var actual: Basis = result.basis
        verify(actual.x.distance_to(expected.x) < 0.000001 and actual.y.distance_to(expected.y) < 0.000001 and actual.z.distance_to(expected.z) < 0.000001, "independent analytical world rotation")
        verify(abs(actual.determinant()-1) < 0.000001, "proper reflected rotation")
        assembly.actor.global_basis = actual
        verify(assembly.actor.global_basis.is_equal_approx(expected), "world rotation not local-parent yaw")
        verify(assembly.weapon.get_parent() == assembly.socket and assembly.player.is_playing(), "attachment and animation preserved")
    for invalid in [Vector3.ZERO, Vector3(0,3,0), Vector3(NAN,0,1), Vector3(INF,0,1)]:
        verify(not adapter.convert_server_direction(invalid).ok, "invalid direction fails closed")
    verify(not fixture.sourceSpawnOToDirectionEstablished and not fixture.spawnHeadingApplied, "no invented o-to-vector mapping")
    parent.queue_free()
    await process_frame
    verify(root.get_child_count() == 0, "preview cleanup")
    var report := {"checks":checks,"explicitDirectionCases":fixture.cases.size(),"sourceSpawnOToDirectionEstablished":false,"spawnHeadingApplied":false,"mapOpened":false,"visualAccepted":false}
    var output := FileAccess.open(folder.path_join("direction-validation.json"),FileAccess.WRITE)
    output.store_string(JSON.stringify(report,"  ")+"\n")
    print(JSON.stringify(report))
    quit(0)
