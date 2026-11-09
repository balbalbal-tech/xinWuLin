extends RefCounted
# Original mobile client direction-vector presentation only, never spawn.o decoding.
static func convert_server_direction(direction: Vector3) -> Dictionary:
    if not direction.is_finite():
        return {"ok": false, "reason": "nonfinite_direction"}
    var forward := Vector3(direction.x, 0, direction.z)
    if forward.length_squared() <= 0.000000000001:
        return {"ok": false, "reason": "missing_horizontal_direction"}
    forward = forward.normalized()
    var right := Vector3.UP.cross(forward).normalized()
    var up := forward.cross(right)
    var unity_look := Basis(right, up, forward)
    var unity_amend := Basis(Vector3.RIGHT, deg_to_rad(60))
    var reflection := Basis(Vector3.RIGHT, Vector3.UP, Vector3(0, 0, -1))
    return {"ok": true, "basis": reflection * unity_amend * unity_look * reflection}
