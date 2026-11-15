using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.ConfiguredWorld;

public partial class NewConfiguredWorldPresentation
{
    // NEW configured NPC/monster display safety only; loader/player/motion/authority remain unchanged.
    private static IReadOnlyList<MobileBootstrapAssets.ModelClosure> CanonicalFallbackClosure(string project)
    {
        try { return MobileBootstrapAssets.VerifyActor(project, false, CancellationToken.None, combatHumanoid: true); }
        catch (Exception error) when (IsAssetFailure(error))
        { return Array.Empty<MobileBootstrapAssets.ModelClosure>(); }
    }
    private static NewConfiguredMeshChoice AssetFailureChoice(Exception error)
    {
        string kind = error is FileNotFoundException or DirectoryNotFoundException ? "missing" :
            error is UnauthorizedAccessException ? "access" : error is InvalidDataException or ArgumentException ? "invalid" : "read";
        // Full exception is diagnostic metadata only. Never render a path or arbitrary message.
        return NewConfiguredPresentationPolicy.Fallback("model_asset_failure:" + kind + "\n" + error);
    }
    private static string ConfiguredVisualName(string name, NewConfiguredMeshChoice choice)
    {
        if (!choice.IsFallback || !choice.Reason.StartsWith("model_asset_failure:", StringComparison.Ordinal)) return name;
        string detail = choice.Reason.StartsWith("model_asset_failure:missing\n", StringComparison.Ordinal) ? "模型文件缺失" :
            choice.Reason.StartsWith("model_asset_failure:access\n", StringComparison.Ordinal) ? "模型读取被拒绝" :
            choice.Reason.StartsWith("model_asset_failure:invalid\n", StringComparison.Ordinal) ? "模型内容或结构无效" : "模型读取失败";
        return name + "\n" + detail + "，使用替代外观";
    }

    private static void ValidateConfiguredBody(ActorView actor, NewConfiguredMeshChoice choice)
    {
        actor.RequireConfiguredBodyStructure(); // Before props/publication, never every frame.
        actor.SetMeta("configured_visual_reason", choice.Reason);
        actor.SetMeta("configured_visual_similarity", "unknown_not_inferred_from_structure");
    }
    private ActorView CreateActor(NewConfiguredEntityPresentation row, NewConfiguredMeshChoice choice,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure, Font font, Node? parent = null, bool prepareDetached = false)
    {
        try
        {
            if (closure.Count == 0) throw new InvalidDataException("canonical_wulai_closure_missing");
            return CreateActorWithSourceBody(row, choice, closure, font, parent, prepareDetached);
        }
        catch (Exception error) when (choice.IsFallback && IsAssetFailure(error))
        {
            // Failed source candidate is already retired by CreateActorWithSourceBody.
            // Canonical failure is terminal: same source identity, no recursion or synthetic Finished.
            var actor = new ActorView(); if(prepareDetached)actor.BeginDetachedPreparation(); (parent ?? this).AddChild(actor);
            try
            {
                actor.InitializeConfiguredMissingBody(row.EntityId, choice.ModelPath);
                actor.SetMeta("configured_visual_reason", "canonical_wulai_unavailable:" + error);
                actor.SetMeta("configured_visual_source_reason", choice.Reason);
                actor.SetMeta("configured_visual_similarity", "unknown_body_missing");
                var color = row.Role is "monster" or "Monster" or "CombatMonster" ? new Color("ffd29c") : new Color("b6f5b9");
                actor.AddChild(new Label3D { Name = "SourceIdentityName", Text = row.Name + "\n替代模型不可用，仅显示名称",
                    Font = font, FontSize = 25, PixelSize = ActorOverheadHealthBar.SourcePixelSize,
                    Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
                    RenderPriority = 110, OutlineRenderPriority = 109, OutlineSize = 2,
                    Modulate = color, Position = ActorOverheadHealthBar.NameAnchor });
                if(prepareDetached)_preparedBindings.Add(new(row,choice,closure,font,actor,parent??this));
                return actor;
            }
            catch { Release(actor); throw; }
        }
    }
}
