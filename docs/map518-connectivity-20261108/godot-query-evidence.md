# Official Godot 4.6.3 query evidence

Source: https://github.com/godotengine/godot/blob/4.6.3-stable/modules/navigation_3d/3d/nav_mesh_queries_3d.cpp

Full source SHA256: 389b4d3acf88868952b6127590524a57ac9b8ca0b0b7f6bd4f7585250fabf264

MIT-licensed Godot source, copyright retained by Godot contributors. Relevant excerpts:

```cpp
			}

			// For each face check the distance between the origin/destination.
			for (uint32_t point_id = 2; point_id < p.vertices.size(); point_id++) {
				const Face3 face(p.vertices[0], p.vertices[point_id - 1], p.vertices[point_id]);

				Vector3 point = face.get_closest_point_to(p_query_task.start_position);
				real_t distance_to_point = point.distance_to(p_query_task.start_position);
				if (distance_to_point < begin_d) {
					begin_d = distance_to_point;
					p_query_task.begin_polygon = &p;
					p_query_task.begin_position = point;
				}

				point = face.get_closest_point_to(p_query_task.target_position);
				distance_to_point = point.distance_to(p_query_task.target_position);
				if (distance_to_point < end_d) {
					end_d = distance_to_point;
					p_query_task.end_polygon = &p;
					p_query_task.end_position = point;
				}
			}
		}
```

The start/end query fans each polygon from vertex 0. Splitting an edge can introduce a zero-area Face3 in that fan. The separate closest-point owner query also derives the plane normal from the first three vertices:

```cpp
	for (const Ref<NavRegionIteration3D> &region : regions) {
		for (const Polygon &polygon : region->get_navmesh_polygons()) {
			Vector3 plane_normal = (polygon.vertices[1] - polygon.vertices[0]).cross(polygon.vertices[2] - polygon.vertices[0]);
			Vector3 closest_on_polygon;
			real_t closest = FLT_MAX;
			bool inside = true;
			Vector3 previous = polygon.vertices[polygon.vertices.size() - 1];
			for (uint32_t point_id = 0; point_id < polygon.vertices.size(); ++point_id) {
				Vector3 edge = polygon.vertices[point_id] - previous;
				Vector3 to_point = p_point - previous;
				Vector3 edge_to_point_pormal = edge.cross(to_point);
				bool clockwise = edge_to_point_pormal.dot(plane_normal) > 0;
				// If we are not clockwise, the point will never be inside the polygon and so the closest point will be on an edge.
				if (!clockwise) {
```

The untriangulated repaired mesh has six zero-area first-vertex fan faces at (original polygon, fan position): (22,4), (23,2), (101,6), (138,2), (173,6), (202,2). The new engine resource has 1122 nondegenerate triangles with stable winding, preserving all boundary edges. No engine binary or funnel implementation is modified.
