@tool
extends EditorScenePostImport

# glTF BLEND defaults to depth pre-pass in Godot. These source sprites need
# ordinary alpha blending; preserve all other imported material properties.
func _post_import(scene: Node) -> Object:
	adapt(scene)
	return scene

func adapt(node: Node) -> void:
	if node is MeshInstance3D:
		for surface in range(node.mesh.get_surface_count()):
			var material = node.get_active_material(surface)
			if material is BaseMaterial3D:
				material.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA
	for child in node.get_children():
		adapt(child)
