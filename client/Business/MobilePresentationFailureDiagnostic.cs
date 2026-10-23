using System.IO;
using System.Text.Json;

namespace Jianxia2.Client.Business;

// Exact application-owned codes only. Never log Message/ToString/StackTrace,
// paths, aggregate siblings, or dynamically named exception types.
internal static class MobilePresentationFailureDiagnostic
{
    internal const int MaximumInnerDepth = 4;
    internal const int MaximumLength = 384;
    internal static string Describe(Exception error)
    {
        ArgumentNullException.ThrowIfNull(error);
        string kind = Kind(error), reason = Reason(error);
        string causeKind = "none", causeReason = "none";
        int causeDepth = 0, depth = 0;
        Exception current = error;
        while (depth < MaximumInnerDepth && current is not AggregateException && current.InnerException is { } inner)
        {
            current = inner; depth++;
            string nextReason = Reason(current);
            if (causeDepth == 0 || (causeReason == "redacted" && nextReason != "redacted"))
            { causeKind = Kind(current); causeReason = nextReason; causeDepth = depth; }
        }
        bool truncated = current.InnerException is not null;
        string result = $"kind={kind} reason={reason} causeKind={causeKind} cause={causeReason} causeDepth={causeDepth} innerTruncated={(truncated ? "true" : "false")}";
        return result.Length <= MaximumLength ? result : "kind=other reason=redacted causeKind=none cause=none causeDepth=0 innerTruncated=true";
    }
    private static string Kind(Exception error) => error switch
    {
        InvalidDataException => "InvalidDataException",
        FileNotFoundException => "FileNotFoundException",
        DirectoryNotFoundException => "DirectoryNotFoundException",
        UnauthorizedAccessException => "UnauthorizedAccessException",
        IOException => "IOException",
        JsonException => "JsonException",
        TypeInitializationException => "TypeInitializationException",
        AggregateException => "AggregateException",
        InvalidOperationException => "InvalidOperationException",
        FormatException => "FormatException",
        OverflowException => "OverflowException",
        OperationCanceledException => "OperationCanceledException",
        ArgumentException => "ArgumentException",
        _ => "other"
    };
    private static string Reason(Exception error)
    {
        // Exception.Message is virtual; diagnostics must not replace the failure
        // if a nonstandard exception throws while retrieving its message.
        string message;
        try { message = error.Message; } catch { return "redacted"; }
        if (message is null || message.Length > 96) return "redacted";
        return message switch
        {
            "mobile_navigation_identity" => "mobile_navigation_identity",
            "mobile_navigation_map_missing" => "mobile_navigation_map_missing",
            "navigation_payload_too_large" => "navigation_payload_too_large",
            "navigation_expansion_limit" => "navigation_expansion_limit",
            "invalid_navigation_vertices" => "invalid_navigation_vertices",
            "invalid_navigation_coordinate" => "invalid_navigation_coordinate",
            "navigation_polygon_limit" => "navigation_polygon_limit",
            "invalid_native_polygon" => "invalid_native_polygon",
            "navigation_index_limit" => "navigation_index_limit",
            "empty_navigation" => "empty_navigation",
            "degenerate_navigation_polygon" => "degenerate_navigation_polygon",
            "nonconvex_navigation_polygon" => "nonconvex_navigation_polygon",
            "navigation_spatial_limit" => "navigation_spatial_limit",
            "navigation_portal_limit" => "navigation_portal_limit",
            "invalid_navigation_portal" => "invalid_navigation_portal",
            "invalid_portal_index" => "invalid_portal_index",
            "portal_outside_polygons" => "portal_outside_polygons",
            "invalid_navigation_index" => "invalid_navigation_index",
            "nonmanifold_navigation_edge" => "nonmanifold_navigation_edge",
            "mobile_render_position_nonfinite" => "mobile_render_position_nonfinite",
            "mobile_map_texture_path" => "mobile_map_texture_path",
            "mobile_map_resource_budget" => "mobile_map_resource_budget",
            "mobile_map_resource_closure" => "mobile_map_resource_closure",
            "mobile_map_identity" => "mobile_map_identity",
            "mobile_model_contract" => "mobile_model_contract",
            "mobile_female_model_requires_hero" => "mobile_female_model_requires_hero",
            "new_npc_visual_presentation_mismatch" => "new_npc_visual_presentation_mismatch",
            "mobile_model_manifest_size" => "mobile_model_manifest_size",
            "mobile_model_manifest_identity" => "mobile_model_manifest_identity",
            "source_model_descriptor_path" => "source_model_descriptor_path",
            "mobile_model_path" => "mobile_model_path",
            "mobile_model_required_extension" => "mobile_model_required_extension",
            "mobile_model_buffer_identity" => "mobile_model_buffer_identity",
            "mobile_model_buffer_length" => "mobile_model_buffer_length",
            "mobile_model_texture_count" => "mobile_model_texture_count",
            "mobile_model_embedded_image" => "mobile_model_embedded_image",
            "mobile_model_texture_path" => "mobile_model_texture_path",
            "mobile_model_resource_budget" => "mobile_model_resource_budget",
            "mobile_actor_native_mesh_missing" => "mobile_actor_native_mesh_missing",
            "mobile_actor_loaded_closure" => "mobile_actor_loaded_closure",
            "source_actor_asset_structure" => "source_actor_asset_structure",
            _ => "redacted"
        };
    }
}
