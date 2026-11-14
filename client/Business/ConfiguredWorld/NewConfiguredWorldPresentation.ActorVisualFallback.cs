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
    private static NewConfiguredMeshChoice AssetFailureChoice(Exception error) =>
        NewConfiguredPresentationPolicy.Fallback(error.Message.StartsWith("configured_visual_structure:", StringComparison.Ordinal)
            ? error.Message : "missing_or_invalid_model_asset");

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
                actor.SetMeta("configured_visual_reason", "canonical_wulai_unavailable:" + error.Message);
                actor.SetMeta("configured_visual_similarity", "unknown_body_missing");
                var color = row.Role is "monster" or "Monster" or "CombatMonster" ? new Color("ffd29c") : new Color("b6f5b9");
                actor.AddChild(new Label3D { Name = "SourceIdentityName", Text = row.Name,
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
