using Godot;
using System.Text.Json;
namespace Jianxia2.Client.World;

/// <summary>Source blend/alpha handling. Renderer tint is a shared material variant,
/// never an instance uniform (GLES has a global hardware-limited instance buffer).
/// No alpha depth prepass is invented.</summary>
public static class SourceMaterials
{
    private static readonly Dictionary<string,Shader> Shaders=new();
    public static ShaderMaterial Create(Texture2D texture,string blend="alpha",bool zwrite=false,float alphaCut=0,Color? tint=null,bool vertexColor=true,Vector4? uvTransform=null,Color? rendererTint=null,bool textureRepeat=false)
    {
        string mode=blend switch {"alpha" or "opaque"=>"blend_mix","additive" or "additive-one"=>"blend_add","premultiplied"=>"blend_premul_alpha",_=>throw new InvalidDataException("Unsupported source blend: "+blend)};
        string key=mode+":"+zwrite+":"+textureRepeat;
        if(!Shaders.TryGetValue(key,out var shader))
        {
            shader=new Shader{Code=$$"""
                shader_type spatial;
                render_mode unshaded, cull_disabled, {{mode}}, {{(zwrite?"depth_draw_always":"depth_draw_never")}}, fog_disabled;
                uniform sampler2D source_texture : source_color, filter_linear, {{(textureRepeat?"repeat_enable":"repeat_disable")}};
                uniform vec4 material_tint : source_color = vec4(1.0);
                uniform float alpha_cut = 0.0;
                uniform bool use_vertex_color = true;
                uniform vec4 uv_transform = vec4(1.0, 1.0, 0.0, 0.0);
                uniform bool additive_one = false;
                uniform vec4 source_tint : source_color = vec4(1.0);
                void fragment() {
                    vec4 color = texture(source_texture, UV * uv_transform.xy + uv_transform.zw) * material_tint;
                    if (use_vertex_color) color *= COLOR * source_tint;
                    if (color.a < alpha_cut) discard;
                    ALBEDO = color.rgb;
                    ALPHA = additive_one ? 1.0 : color.a;
                }
                """};
            Shaders[key]=shader;
        }
        var material=new ShaderMaterial{Shader=shader,RenderPriority=0};
        material.SetShaderParameter("source_texture",texture);material.SetShaderParameter("material_tint",tint??Colors.White);
        material.SetShaderParameter("source_tint",rendererTint??Colors.White);
        material.SetShaderParameter("use_vertex_color",vertexColor);material.SetShaderParameter("uv_transform",uvTransform??new Vector4(1,1,0,0));
        material.SetShaderParameter("alpha_cut",alphaCut);material.SetShaderParameter("additive_one",blend=="additive-one");return material;
    }
    public static ShaderMaterial Create(Texture2D texture,JsonElement source,Color? rendererTint=null)
    {
        var c=source.GetProperty("tint");var uv=source.GetProperty("uvTransform");return Create(texture,source.GetProperty("blend").GetString()!,source.GetProperty("zwrite").GetBoolean(),source.GetProperty("alphaCut").GetSingle(),new Color(c[0].GetSingle(),c[1].GetSingle(),c[2].GetSingle(),c[3].GetSingle()),source.GetProperty("vertexColor").GetBoolean(),new Vector4(uv[0].GetSingle(),uv[1].GetSingle(),uv[2].GetSingle(),uv[3].GetSingle()),rendererTint);
    }
}
