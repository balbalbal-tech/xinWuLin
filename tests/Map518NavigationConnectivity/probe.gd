extends SceneTree
var errors: Array[String] = []
func _init() -> void:
	call_deferred("run_probe")
func run_probe() -> void:
	var nav: NavigationMesh = load("res://tianlao518.navigation.tres")
	nav.cell_size = 0.001
	var map := NavigationServer3D.map_create()
	NavigationServer3D.map_set_cell_size(map, 0.001)
	NavigationServer3D.map_set_edge_connection_margin(map, 0.001)
	NavigationServer3D.map_set_up(map, Vector3.UP)
	NavigationServer3D.map_set_active(map, true)
	var region := NavigationServer3D.region_create()
	NavigationServer3D.region_set_navigation_mesh(region, nav)
	NavigationServer3D.region_set_map(region, map)
	# Official NavigationServer synchronization requires physics-frame processing.
	# Wait for a real iteration, bounded independently of the outer guard.
	var source: Dictionary = JSON.parse_string(FileAccess.get_file_as_string("res://navigation.manifest.json"))
	var centers: Array[Vector3] = []
	for polygon in source["polygons"]:
		var p := Vector3.ZERO
		for index in polygon:
			var v: Array = source["vertices"][int(index)]
			p += Vector3(v[0],v[1],v[2])
		centers.append(p / polygon.size())
	var start := centers[0]
	var waited_frames := 0
	while (NavigationServer3D.map_get_iteration_id(map) == 0 or NavigationServer3D.region_get_iteration_id(region) == 0 or NavigationServer3D.map_get_closest_point_owner(map, start) != region) and waited_frames < 120:
		await physics_frame
		waited_frames += 1
	if NavigationServer3D.map_get_closest_point_owner(map, start) != region:
		errors.append("navigation synchronization did not complete")
	var paths: Array = []
	for i in range(1, centers.size()):
		var path := NavigationServer3D.map_get_path(map, centers[0], centers[i], true)
		var reaches := path.size() > 1 and path[0].distance_to(centers[0]) < 0.0001 and path[path.size()-1].distance_to(centers[i]) < 0.0001
		if not reaches:
			errors.append("unreachable polygon " + str(i))
		var points: Array = []
		for p in path:
			points.append([p.x,p.y,p.z])
		paths.append({"from_polygon":0,"to_polygon":i,"reaches":reaches,"points":points})
	var report := {"status":"PASS_ENGINE_REACHABILITY_NOT_OPEN" if errors.is_empty() else "FAIL","errors":errors,"polygon_centers_tested":centers.size(),"paths":paths,"map_opened":false,"entry_point":null,"qa_points_only":true,"iteration":NavigationServer3D.map_get_iteration_id(map),"region_iteration":NavigationServer3D.region_get_iteration_id(region),"registered_regions":NavigationServer3D.map_get_regions(map).size(),"waited_frames":waited_frames,"cell_size":0.001,"edge_connection_margin":0.001}
	var file := FileAccess.open("res://paths.json",FileAccess.WRITE)
	file.store_string(JSON.stringify(report,"\t"))
	print(JSON.stringify({"errors":errors,"paths":paths.size(),"status":report["status"]}))
	NavigationServer3D.free_rid(region)
	NavigationServer3D.free_rid(map)
	quit(0 if errors.is_empty() else 1)
