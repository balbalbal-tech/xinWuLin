using Godot;
using Jianxia2.Client.World;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    private async Task VerifyIsolatedBilinearFilter(LuohanSourceData data, ActorView caster, ActorView target,
        string output, Action<bool,string> check, Func<Task> frame)
    {
        string folder=Path.Combine(output,"isolated-filter"); Directory.CreateDirectory(folder);
        var camera=GetViewport().GetCamera3D(); float originalSize=camera.Size;
        Vector3 originalCameraPosition=camera.Position,originalCameraRotation=camera.RotationDegrees;
        bool nativeReference=OS.GetEnvironment("LUOHAN_NATIVE_SAMPLER_REFERENCE")=="1";
        check(ProjectSettings.GetSetting("rendering/textures/default_filters/use_nearest_mipmap_filter").AsBool()==nativeReference,"isolated_reference_or_unchanged_production_global_sampler");
        target.SetSourceScale(1); caster.SetProcess(false); target.SetProcess(false);
        foreach(var player in Descendants(caster).Concat(Descendants(target)).OfType<AnimationPlayer>()) player.Pause();
        var results=new List<object>();
        async Task<Image> Pixels(Viewport viewport)
        { await frame(); await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw); return viewport.GetTexture().GetImage(); }
        string Hash(Image image)=>Convert.ToHexString(SHA256.HashData(image.GetData())).ToLowerInvariant();
        string? productionShader=null;
        foreach(float angle in new[]{-90f,-75f})
        foreach(float size in new[]{5.5f,11f})
        foreach(double age in new[]{.05,.10,.15,.25,.30,.45,.50,.55})
        {
            camera.Size=size; camera.RotationDegrees=new Vector3(angle,0,0);
            camera.Position=new Vector3(0,14,-.5f+14*Mathf.Tan(Mathf.DegToRad(angle+90)));
            var impact=new LuohanMeshImpact{AutomaticAdvance=false}; AddChild(impact); impact.Initialize(data,target); impact.Advance(age);
            var material=(ShaderMaterial)Descendants(impact).OfType<MeshInstance3D>().First().MaterialOverride;
            var shader=material.Shader; productionShader??=shader.Code;
            check(shader.Code==productionShader,"fixed_age_uses_production_filter_"+size+"_"+age);
            var samplesBefore=JsonSerializer.Serialize(impact.Samples());
            if(nativeReference) shader.Code=productionShader.Replace("textureLod(original_texture,atlas_uv,source_lod)","texture(original_texture,atlas_uv)",StringComparison.Ordinal);
            using var nearest=await Pixels(GetViewport());
            string prefix=$"angle-{angle:F0}-size-{size:F1}-age-{age:F2}";
            check(nearest.SavePng(Path.Combine(folder,prefix+"-nearest-mip.png"))==Error.Ok,"nearest_mip_capture_"+prefix);
            shader.Code=productionShader.Replace("textureLod(original_texture,atlas_uv,source_lod)","texture(original_texture,atlas_uv)",StringComparison.Ordinal);
            using var previous=await Pixels(GetViewport());
            check(previous.SavePng(Path.Combine(folder,prefix+"-previous-trilinear.png"))==Error.Ok,"previous_filter_capture_"+prefix);
            check(samplesBefore==JsonSerializer.Serialize(impact.Samples()),"filter_only_keeps_fixed_particle_geometry_"+prefix);
            byte[] a=nearest.GetData(),b=previous.GetData(); long changed=0,totalAbsolute=0; int maxAbsolute=0;
            for(int i=0;i<a.Length;i++){int delta=Math.Abs(a[i]-b[i]);if(delta!=0)changed++;totalAbsolute+=delta;maxAbsolute=Math.Max(maxAbsolute,delta);}
            results.Add(new{angle,size,age,width=nearest.GetWidth(),height=nearest.GetHeight(),nearestHash=Hash(nearest),previousHash=Hash(previous),changedBytes=changed,totalAbsolute,maxAbsolute});
            impact.Stop(); await frame();
        }
        camera.Size=originalSize; camera.Position=originalCameraPosition; camera.RotationDegrees=originalCameraRotation;
        // A diagnostic mip chain with solid R/G/B levels independently exposes mip blending.
        // Reuse the exact production fragment function; only adapt spatial output to a 2D probe.
        var bytes=new List<byte>();var levelColors=new[]{Colors.Red,Colors.Green,Colors.Blue,Colors.Yellow,Colors.Magenta,Colors.Cyan,Colors.Red,Colors.White};
        for(int level=0,n=128;n>0;level++,n/=2)
        {var c=levelColors[level];for(int i=0;i<n*n;i++)bytes.AddRange(new[]{(byte)(c.R*255),(byte)(c.G*255),(byte)(c.B*255),(byte)255});}
        using var mipImage=Image.CreateFromData(128,128,true,Image.Format.Rgba8,bytes.ToArray());
        using var mipTexture=ImageTexture.CreateFromImage(mipImage);
        var viewport=new SubViewport{Size=new Vector2I(240,160),RenderTargetUpdateMode=SubViewport.UpdateMode.Always,TransparentBg=false}; AddChild(viewport);
        string probeCode=productionShader!.Replace("shader_type spatial;","shader_type canvas_item;",StringComparison.Ordinal)
            .Replace("render_mode unshaded,cull_disabled,fog_disabled,blend_mix,depth_draw_never;","render_mode unshaded;",StringComparison.Ordinal)
            .Replace("void fragment()", "uniform vec2 qa_uv_scale=vec2(1.0);\nvoid fragment()",StringComparison.Ordinal)
            .Replace("vec2 atlas_uv=vec2(uv.x,1.0-uv.y);","vec2 atlas_uv=vec2(uv.x,1.0-uv.y)*qa_uv_scale;",StringComparison.Ordinal)
            .Replace("ALBEDO=c.rgb;","COLOR=c;",StringComparison.Ordinal).Replace("ALPHA=c.a;","",StringComparison.Ordinal);
        if(nativeReference)probeCode=probeCode.Replace("textureLod(original_texture,atlas_uv,source_lod)","texture(original_texture,atlas_uv)",StringComparison.Ordinal);
        using var probeShader=new Shader{Code=probeCode};
        var probes=new List<(TextureRect Node,Color Expected,double Lambda)>();
        foreach(double lambda in new[]{-1d,0,.49,.51,1.49,1.51,2.49,2.51,8})
        {
            var mat=new ShaderMaterial{Shader=probeShader};mat.SetShaderParameter("original_texture",mipTexture);
            float factor=(float)Math.Pow(2,lambda)/4;mat.SetShaderParameter("qa_uv_scale",new Vector2(4*factor,3*factor));
            var rect=new TextureRect{Position=new Vector2(8+(probes.Count%5)*44,8+(probes.Count/5)*60),Size=new Vector2(32,32),Texture=mipTexture,
                ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.Scale,Material=mat};viewport.AddChild(rect);probes.Add((rect,levelColors[Math.Clamp((int)Math.Floor(lambda+.5),0,7)],lambda));
        }
        using var observed=await Pixels(viewport);
        check(observed.SavePng(Path.Combine(folder,"synthetic-mip-selection.png"))==Error.Ok,"synthetic_mip_probe_saved");
        var probeResults=new List<object>();
        foreach(var item in probes)
        {
            var point=item.Node.Position+item.Node.Size/2;var color=observed.GetPixel((int)point.X,(int)point.Y);
            bool exact=Math.Abs(color.R-item.Expected.R)<.02&&Math.Abs(color.G-item.Expected.G)<.02&&Math.Abs(color.B-item.Expected.B)<.02;
            GD.Print("FILTER_MIP_PROBE "+JsonSerializer.Serialize(new{lambda=item.Lambda,pixel=new[]{color.R,color.G,color.B,color.A},nativeReference}));
            check(exact,"one_bilinear_mip_without_cross_level_blend_lambda_"+item.Lambda);
            probeResults.Add(new{lambda=item.Lambda,pixel=new[]{color.R,color.G,color.B,color.A},expected=new[]{item.Expected.R,item.Expected.G,item.Expected.B}});
        }
        viewport.QueueFree();await frame();caster.SetProcess(true);target.SetProcess(true);
        File.WriteAllText(Path.Combine(folder,"fixed-age-filter-report.json"),JsonSerializer.Serialize(new{success=true,nativeReference,display=DisplayServer.GetName(),globalNearestMipmapSetting=ProjectSettings.GetSetting("rendering/textures/default_filters/use_nearest_mipmap_filter").AsBool(),results,probeResults,
            scope="NEW isotropic derivative LOD fallback for isolated nearest mip with bilinear in-level filtering. Compared separately with the current Compatibility native nearest-mip sampler; no assertion of Unity native LOD parity. These are port before/after pixels, not native Unity pixel parity; alpha dilation, compression and generated mip bytes remain unverified."},new JsonSerializerOptions{WriteIndented=true})+"\n");
    }
}
