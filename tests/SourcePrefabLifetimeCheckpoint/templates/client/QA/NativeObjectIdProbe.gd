extends RefCounted

# Native utility reads ObjectDB and returns only bool. Never return the Object
# across the managed boundary: that would materialize a managed RefCounted peer.
func exists_id(instance_id: int) -> bool:
    return is_instance_id_valid(instance_id)

# Control owns the native Ref. This temporary GDScript reference is released
# when the scalar-returning call ends; no Object is marshalled back to C#.
func empty_theme_style_id(control: Control, style_name: String) -> int:
    if not control.has_theme_stylebox_override(style_name):
        return 0
    var style = control.get_theme_stylebox(style_name)
    if not style is StyleBoxEmpty:
        return 0
    return style.get_instance_id()
