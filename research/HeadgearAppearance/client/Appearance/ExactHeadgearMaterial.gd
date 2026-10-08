extends RefCounted
# Experimental capability boundary. Source RGB semantics are valid only where
# the completed target's alpha is not consumed. Transparent composition fails shut.
const SHADER_GUID = "2b1303af94f41064ea580a9919128ae8"
const SHADER_HASH = "15c7c69e113d3f455840f47ffd6c3999ac341f7ca2a20b8dfec5b0dd97a4cc6b"
const CODE = """shader_type spatial;
render_mode unshaded, cull_disabled, blend_mix, depth_draw_always, fog_disabled;
uniform sampler2D source_texture : source_color, filter_linear_mipmap, repeat_enable;
uniform float alpha_cut = 0.5;
void fragment() {
    vec4 c = texture(source_texture, UV);
    if (c.a < alpha_cut) discard;
    ALBEDO = c.rgb;
    ALPHA = c.a;
}
"""
static func supported_target(target: SubViewport) -> bool:
    return is_instance_valid(target) and not target.transparent_bg and target.own_world_3d and target.get_meta("opaque_final_rgb_only", false) == true

static func create(spec: Dictionary, expected: Dictionary, target: SubViewport) -> Dictionary:
    if not supported_target(target): return {"error":"transparent_or_unproven_alpha_consumer_rejected"}
    if spec != expected or spec.shaderGuid != SHADER_GUID or spec.shaderSha256 != SHADER_HASH:
        return {"error":"exact_material_identity_required"}
    if spec.alphaCut != 0.5 or spec.usesSerializedColor or not spec.zwrite or spec.ztest != "LEqual":
        return {"error":"source_material_semantics_changed"}
    var path := "res://assets/headgear/" + str(spec.texture)
    if FileAccess.get_sha256(path) != spec.textureSha256: return {"error":"texture_hash_mismatch"}
    var image := Image.load_from_file(path)
    if image == null: return {"error":"texture_decode_failed"}
    image.generate_mipmaps()
    var texture := ImageTexture.create_from_image(image)
    var shader := Shader.new()
    shader.code = CODE
    var material := ShaderMaterial.new()
    material.shader = shader
    material.set_shader_parameter("source_texture", texture)
    material.set_shader_parameter("alpha_cut", 0.5)
    return {"material":material,"texture":texture,"shader":shader}
