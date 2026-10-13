using Godot;
using Jianxia2.Client.World;
using NVector=System.Numerics.Vector3;

namespace Jianxia2.Client.SkillVisual.Wubu;

public sealed partial class WubuHitSourceData
{
    public static WubuHitSourceData Load()=>WubuEffectAssets.Load();
}

internal static class WubuEffectAssets
{
    internal static Vector3 V(NVector value)=>new(value.X,value.Y,value.Z);
    internal static Quaternion Q(System.Numerics.Quaternion value)=>new(value.X,value.Y,value.Z,value.W);
    internal static bool Valid(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&n.IsInsideTree()&&!n.IsQueuedForDeletion();
    internal const string ShaderCode="""
        shader_type spatial;
        render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;
        uniform sampler2D original_texture : source_color,filter_linear_mipmap,repeat_enable;
        uniform vec4 original_texture_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_sheet_st=vec4(1.0,1.0,0.0,0.0);
        uniform vec4 original_tint : source_color=vec4(1.0);
        uniform bool original_flip_long_axis=false;
        void fragment(){
            vec2 uv=UV;
            if(original_flip_long_axis){uv.y=1.0-uv.y;}
            uv=uv*original_sheet_st.xy+original_sheet_st.zw;
            uv=uv*original_texture_st.xy+original_texture_st.zw;
            vec4 c=texture(original_texture,vec2(uv.x,1.0-uv.y))*original_tint;
            // Source appdata has no COLOR. StartColor/ColorModule must not tint/fade pixels.
            ALBEDO=c.rgb;ALPHA=c.a;
        }
        """;
    internal static WubuHitSourceData Load()=>WubuHitSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
        WubuHitSourceData.Root+WubuHitSourceData.ProfileName,default,2_000_000));
    internal static ArrayMesh CreateMesh(WubuHitSourceData.MeshData source)=>Weituo.WeituoEffectAssets.CreateMesh(source.Vertices,source.Normals,source.Uvs,source.Indices);
    internal static ArrayMesh CreateQuad()
    {
        // NEW renderer-generated billboard primitive, not claimed to be source Sprite geometry.
        using var a=new Godot.Collections.Array();a.Resize((int)Mesh.ArrayType.Max);
        a[(int)Mesh.ArrayType.Vertex]=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)};
        a[(int)Mesh.ArrayType.Normal]=Enumerable.Repeat(Vector3.Back,4).ToArray();
        a[(int)Mesh.ArrayType.TexUV]=new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
        a[(int)Mesh.ArrayType.Index]=new[]{0,2,1,0,3,2};
        var mesh=new ArrayMesh();try{mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);return mesh;}catch{mesh.Dispose();throw;}
    }
    internal static ImageTexture LoadTexture(string name)
    {
        if(name is not ("yan_01_14.png" or "flashd_01_3.png" or "flashd_02_3.png" or "light_190_1.png"))throw new InvalidDataException("wubu_texture_filename");
        var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WubuHitSourceData.Root+name,default,1_500_000);
        using var image=new Image();if(image.LoadPngFromBuffer(bytes)!=Error.Ok||image.GetWidth() is <1 or >2048||image.GetHeight() is <1 or >2048||image.GenerateMipmaps()!=Error.Ok)
            throw new InvalidDataException("wubu_texture_decode");
        return ImageTexture.CreateFromImage(image);
    }
}
