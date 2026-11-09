extends SceneTree
var failures: Array[String] = []
var checks := 0
func check(ok: bool, label: String) -> void:
	checks += 1
	if not ok:
		failures.append(label)
func _init() -> void:
	call_deferred("run_probe")
func run_probe() -> void:
	check(float(1) != float(1.5), "index comparison rejects fractional corruption")
	check(float(1) != float(2), "index comparison rejects different index")
	var receipt: Dictionary = JSON.parse_string(FileAccess.get_file_as_string("res://navigation.manifest.json"))
	var nav = load("res://tianlao518.navigation.tres")
	check(nav is NavigationMesh, "NavigationMesh resource loads")
	if nav is NavigationMesh:
		var vertices: PackedVector3Array = nav.get_vertices()
		check(vertices.size() == receipt["vertices"].size(), "vertex count")
		for i in range(vertices.size()):
			var p: Array = receipt["vertices"][i]
			check(vertices[i].distance_to(Vector3(p[0],p[1],p[2])) < 0.00001, "reflected source vertex " + str(i))
		check(nav.get_polygon_count() == 301, "301 native polygons")
		for i in range(nav.get_polygon_count()):
			var actual: PackedInt32Array = nav.get_polygon(i)
			var expected: Array = receipt["polygons"][i]
			check(actual.size() == expected.size(), "polygon size " + str(i))
			if actual.size() == expected.size():
				for j in range(actual.size()):
					# JSON numbers are floats; compare exact numeric values, not
					# Array Variant element types. Non-integral values still fail.
					check(float(actual[j]) == float(expected[j]), "source polygon index " + str(i) + ":" + str(j))
		check(is_equal_approx(nav.agent_radius, receipt["agent"]["radius"]), "agent radius")
		check(is_equal_approx(nav.agent_height, receipt["agent"]["height"]), "agent height")
		var region := NavigationRegion3D.new()
		region.navigation_mesh = nav
		root.add_child(region)
		check(region.navigation_mesh == nav, "region accepts native resource")
		region.queue_free()
	var report := {"checks":checks,"errors":failures,"status":"PASS_RESOURCE_LOAD_NOT_OPEN" if failures.is_empty() else "FAIL","map_opened":false,"entry_point":null,"pathfinding_verified":false}
	var file := FileAccess.open("res://result.json",FileAccess.WRITE)
	file.store_string(JSON.stringify(report,"\t"))
	print(JSON.stringify(report))
	quit(0 if failures.is_empty() else 1)
