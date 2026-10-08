using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual.QA;

public partial class LuohanUnityVisualAcceptance
{
    private void VerifyFixedImpactPlacement(ActorView target,Action<bool,string> check)
    {
        string json=File.ReadAllText(ProjectSettings.GlobalizePath("res://SkillVisual/Presentation/luohan-impact-placement-v1.json"));
        var placement=LuohanImpactPlacement.ParseConfiguration(json);
        var socket=target.ResolveSourceSocket(LuohanSourceData.HitSocket)!;
        bool Rejects(Action action){try{action();return false;}catch(InvalidDataException){return true;}}
        check(placement.Id==LuohanImpactPlacement.FixedId&&placement.Offset.DistanceTo(new Vector3(-.7100001f,-.042f,-.51811266f))<1e-7f,"placement_restored_explicit_new_fixed_translation");
        check(Rejects(()=>LuohanImpactPlacement.ParseConfiguration(json.Replace("-0.7100001","3.0"))),"placement_config_rejects_out_of_bounds_translation");
        check(Rejects(()=>new LuohanImpactPlacement(LuohanImpactPlacement.FixedId,new Vector3(float.NaN,0,0)).ValidateTarget(target,socket)),"placement_direct_constructor_rejects_nonfinite_translation");
        check(Rejects(()=>new LuohanImpactPlacement(LuohanImpactPlacement.RawId,Vector3.One).ValidateTarget(target,socket)),"placement_raw_source_mode_cannot_sneak_in_offset");
        target.UpdateState(target.Position,false,false);
        placement.ValidateTarget(target,socket);
        var impact=new LuohanMeshImpact{AutomaticAdvance=false,Placement=placement};AddChild(impact);
        impact.Initialize(LuohanSourceData.Load(),target,true);
        check(impact.GetParent()==socket&&impact.Position==placement.Offset&&impact.PlacementDiagnostic==LuohanImpactPlacement.FixedId,"placement_fixed_root_on_actual_original_target_socket");
        check((impact.GlobalPosition-socket.GlobalPosition).DistanceTo(placement.Offset)<1e-6f,"placement_world_aligned_fixed_root_has_no_double_projection");
        impact.Advance(.05);
        check(!impact.Finished&&impact.VisibleCount>0,"placement_supported_original_mesh_effect_advances");
        Vector3 oldScale=target.Scale;target.Scale=oldScale*2;
        impact.Advance(.01);
        check(impact.Finished&&impact.PlacementDiagnostic.StartsWith("retired:"),"placement_scale_change_retires_existing_effect");
        check(Rejects(()=>placement.ValidateTarget(target,socket)),"placement_scaled_target_cannot_admit_new_fixed_effect");
        LuohanImpactPlacement.Raw.ValidateTarget(target,socket);
        check(true,"placement_raw_source_remains_independently_available");
        target.Scale=oldScale;
    }
}
