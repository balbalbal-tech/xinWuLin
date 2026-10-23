using Jianxia2.Client.Business;
using System.Text.Json;
int count=0;
void Check(bool condition,string label){count++;if(!condition)throw new InvalidOperationException(label);}
string Describe(Exception error){string result=MobilePresentationFailureDiagnostic.Describe(error);Check(result.Length<=MobilePresentationFailureDiagnostic.MaximumLength,"bounded");Check(!result.Any(char.IsControl),"single line");return result;}
string[] codes = [
    "mobile_navigation_identity",
    "mobile_navigation_map_missing",
    "navigation_payload_too_large",
    "navigation_expansion_limit",
    "invalid_navigation_vertices",
    "invalid_navigation_coordinate",
    "navigation_polygon_limit",
    "invalid_native_polygon",
    "navigation_index_limit",
    "empty_navigation",
    "degenerate_navigation_polygon",
    "nonconvex_navigation_polygon",
    "navigation_spatial_limit",
    "navigation_portal_limit",
    "invalid_navigation_portal",
    "invalid_portal_index",
    "portal_outside_polygons",
    "invalid_navigation_index",
    "nonmanifold_navigation_edge",
    "mobile_render_position_nonfinite",
    "mobile_map_texture_path",
    "mobile_map_resource_budget",
    "mobile_map_resource_closure",
    "mobile_map_identity",
    "mobile_model_contract",
    "mobile_female_model_requires_hero",
    "new_npc_visual_presentation_mismatch",
    "mobile_model_manifest_size",
    "mobile_model_manifest_identity",
    "source_model_descriptor_path",
    "mobile_model_path",
    "mobile_model_required_extension",
    "mobile_model_buffer_identity",
    "mobile_model_buffer_length",
    "mobile_model_texture_count",
    "mobile_model_embedded_image",
    "mobile_model_texture_path",
    "mobile_model_resource_budget",
    "mobile_actor_native_mesh_missing",
    "mobile_actor_loaded_closure",
    "source_actor_asset_structure",
];
foreach(string code in codes)
{
 string direct=Describe(new InvalidDataException(code));Check(direct.Contains("reason="+code+" ",StringComparison.Ordinal),"exact "+code);
 string inner=Describe(new TypeInitializationException("PRIVATE_TYPE",new InvalidDataException(code)));Check(inner.Contains("cause="+code+" causeDepth=1",StringComparison.Ordinal),"inner "+code);Check(!inner.Contains("PRIVATE_TYPE",StringComparison.Ordinal),"wrapper name redacted");
 foreach(string wrong in new[]{code+":/private/secret",code+"\nprivate",code+" ",code.ToUpperInvariant()})
  Check(Describe(new InvalidDataException(wrong)).Contains("reason=redacted ",StringComparison.Ordinal),"no prefix alias");
}
foreach(string unsafeText in new[]{"D:\\private\\password.txt","/home/user/secret","payload=token-SECRET",new string('x',100000),"\r\nFORGED_LOG"})
{
 foreach(Exception e in new Exception[]{new IOException(unsafeText),new FileNotFoundException(unsafeText,unsafeText),new JsonException(unsafeText),new Exception(unsafeText)})
 {string text=Describe(e);Check(!text.Contains(unsafeText,StringComparison.Ordinal)&&text.Contains("reason=redacted ",StringComparison.Ordinal),"private text hidden");}
}
string chosen=Describe(new InvalidOperationException("private",new InvalidOperationException("private2",new InvalidDataException("mobile_map_identity"))));
Check(chosen.Contains("cause=mobile_map_identity causeDepth=2",StringComparison.Ordinal),"nearest known nested reason");
Exception boundary=new InvalidDataException("mobile_map_identity");for(int i=0;i<4;i++)boundary=new Exception("secret",boundary);
Check(Describe(boundary).Contains("cause=mobile_map_identity causeDepth=4",StringComparison.Ordinal),"four inner boundary");
Exception tooDeep=new Exception("secret",boundary);string deep=Describe(tooDeep);Check(!deep.Contains("mobile_map_identity",StringComparison.Ordinal)&&deep.Contains("innerTruncated=true",StringComparison.Ordinal),"depth five hidden");
string aggregate=Describe(new AggregateException("secret",new InvalidDataException("mobile_map_identity"),new InvalidDataException("mobile_model_path")));
Check(aggregate.Contains("kind=AggregateException",StringComparison.Ordinal)&&aggregate.Contains("cause=none",StringComparison.Ordinal)&&!aggregate.Contains("mobile_map_identity",StringComparison.Ordinal),"aggregate siblings not traversed");
Check(Describe(new MessageThrows()).Contains("kind=other reason=redacted",StringComparison.Ordinal),"throwing virtual message safe");
Check(Describe(new Exception("secret")).StartsWith("kind=other ",StringComparison.Ordinal),"unknown type fixed");
Console.WriteLine("PASS "+count+" pure diagnostic checks; no Godot or game");
sealed class MessageThrows:Exception{public override string Message=>throw new InvalidOperationException("private");}
