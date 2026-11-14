using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
    private sealed record PreparedBody(NewConfiguredEntityPresentation Row,NewConfiguredMeshChoice Choice,IReadOnlyList<MobileBootstrapAssets.ModelClosure> Closure,Font Font,ActorView Actor,Node Parent);
    private readonly List<PreparedBody> _preparedBindings=new();
    private bool _preparedComplete;
    internal IEnumerable<int> PrepareDetached(MapLoader map, uint clientMapId, long epoch,
        IEnumerable<NewConfiguredEntityPresentation> entities,
        IEnumerable<NewConfiguredPortalPresentation> portals, Func<long, bool> epochCurrent)
    {
        Clear();
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(epochCurrent);
        ArgumentNullException.ThrowIfNull(entities); ArgumentNullException.ThrowIfNull(portals);
        if (clientMapId == 0 || epoch <= 0 || IsInsideTree() || map.IsInsideTree() || !epochCurrent(epoch))
            throw new InvalidDataException("configured_presentation_owner");
        // Preflight all identities before creating any visible object.
        var rows = entities.Take(65537).ToArray(); var exits = portals.Take(4097).ToArray();
        if (rows.Length > 65536 || exits.Length > 4096) throw new InvalidDataException("configured_presentation_count_budget");
        var ids = new HashSet<uint>(); var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        { NewConfiguredPresentationPolicy.Validate(row, clientMapId); if (!ids.Add(row.EntityId)) throw new InvalidDataException("configured_entity_duplicate"); }
        foreach (var row in exits)
        { NewConfiguredPresentationPolicy.Validate(row, clientMapId); if (!keys.Add(row.Key)) throw new InvalidDataException("configured_portal_duplicate"); }
        Epoch = epoch; _ownerCurrent = epochCurrent; Visible = false;
        try
        {
            var font = Jianxia2.Client.UI.SourceFonts.Load("res://assets/fonts/simhei.ttf");
            string project = ProjectSettings.GlobalizePath("res://");
            // Verify the exact established fallback closure once. A missing
            // fallback is a real asset failure, never a synthetic human capsule.
            var fallbackClosure = CanonicalFallbackClosure(project);
            using var mountManifests = new MobileBootstrapAssets.MountManifestContext();
            var checkedModels = new Dictionary<string, IReadOnlyList<MobileBootstrapAssets.ModelClosure>>(StringComparer.Ordinal)
            { [NewConfiguredPresentationPolicy.WulaiModelPath] = fallbackClosure };
            foreach (var row in rows)
            {
                if (!epochCurrent(epoch)) throw new InvalidDataException("staged_actor_owner_retired");
                var choice = NewConfiguredPresentationPolicy.Resolve(row);
                ActorView? actor = null;
                if (!choice.IsFallback && choice.ModelPath.Length == 0 && NewConfiguredPresentationPolicy.IsOriginalNonRenderable(row))
                {
                    actor = new ActorView(); actor.BeginDetachedPreparation(); AddChild(actor);
                    actor.InitializeConfiguredMissingBody(row.EntityId, "");
                    actor.SetMeta("original_nonrenderable_source", choice.Reason);
                    actor.UpdateState(map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), false, !row.Alive, true);
                    actor.Visible = false;
                    _actors.Add(row.EntityId, (row, actor, choice));
                    yield return 1;
                    continue;
                }
                try
                {
                    if (!checkedModels.TryGetValue(choice.ModelPath, out var closure))
                    {
                        if (NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.StaticWoodstakeModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredStaticWoodstake(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredNpcIdle(project, row, CancellationToken.None, mountManifests);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredCatalogBody(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredCatalogBody(project, row, CancellationToken.None, mountManifests);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetainedRabbit(row))
                            closure = MobileBootstrapAssets.VerifyConfiguredRabbit(project, row.PrototypeId, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained1184(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained1184ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained1184(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained1185(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained1185ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained1185(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2009(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2009ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2009(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2008(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2008ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2008(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2006(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2006ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2006(project, CancellationToken.None);
                        else if (NewConfiguredPresentationPolicy.IsConfiguredRetained2007(row) &&
                            choice.ModelPath == NewConfiguredPresentationPolicy.Retained2007ModelPath)
                            closure = MobileBootstrapAssets.VerifyConfiguredRetained2007(project, CancellationToken.None);
                        else
                        {
                            var known = OrdinaryNpcPresentations.Find(row.PrototypeId, row.ModelId) ??
                                throw new InvalidDataException("configured_model_binding_unavailable");
                            closure = MobileBootstrapAssets.VerifyOrdinaryCreature(project,
                                known.Asset, CancellationToken.None);
                        }
                        checkedModels.Add(choice.ModelPath, closure);
                    }
                    actor = CreateActor(row, choice, closure, font, prepareDetached:true);
                }
                catch (Exception error) when (!choice.IsFallback && IsAssetFailure(error))
                {
                    // Destroy the failed candidate before constructing the fallback.
                    if (actor is not null) Release(actor);
                    choice = AssetFailureChoice(error);
                    actor = CreateActor(row, choice, fallbackClosure, font, prepareDetached:true);
                }
                actor.UpdateState(map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), false, !row.Alive, true);
                if (actor.ConfiguredBodyMissing) actor.Visible = row.Alive;
                actor.SetSourceHeading((float)row.Heading);
                _actors.Add(row.EntityId, (row, actor, choice));
                yield return 1;
            }
            foreach (var group in exits.GroupBy(x => x.SpawnId))
            {
                var row = group.First();
                if (group.Any(other => other.PrototypeId != row.PrototypeId || other.ClientMapId != row.ClientMapId ||
                    other.X != row.X || other.Y != row.Y || other.Z != row.Z || other.Heading != row.Heading || other.Name != row.Name))
                    throw new InvalidDataException("configured_portal_carrier_identity_conflict");
                if (!epochCurrent(epoch)) throw new InvalidDataException("staged_actor_owner_retired");
                // Original StaticObjectController loads no mesh for modelId0.
                // Do not run the NPC fallback over this intentionally empty carrier.
                var carrier = new NewConfiguredPortalCarrier { Name = "PortalNpc_" + row.SpawnId };
                AddChild(carrier);
                carrier.Initialize(row with { TravelAvailable = group.Any(x => x.TravelAvailable) },
                    map.RenderActorPosition(new Vec3((float)row.X, (float)row.Y, (float)row.Z)), font, group.Count() > 1,
                    NewConfiguredPortalFeedback.ReadGroup(true, group.Select(x => new NewConfiguredPortalFeedbackOption(x.Key, x.TravelAvailable, x.BlockedReason)), null, false), stagedResourceOwnership:true);
                // The supplementary guide is explicitly NEW, unlike source
                // model0 portals. One named guide offers many explicit choices.
                if (NewConfiguredPresentationPolicy.IsSyntheticGuide(row))
                {
                    var guide = new NewConfiguredEntityPresentation(row.SpawnId, clientMapId, 0, 0,
                        row.Name, "Npc", row.X, row.Y, row.Z, row.Heading, "", false);
                    var actor = CreateActor(guide, NewConfiguredPresentationPolicy.Fallback("NEW-guide-no-original-model"), fallbackClosure, font, carrier, prepareDetached:true);
                    actor.UpdateState(Vector3.Zero, false, false, true);
                    actor.SetSourceHeading((float)row.Heading);
                }
                foreach (var option in group) _portals.Add(option.Key, (option, carrier));
                yield return 1;
            }
            if (!epochCurrent(epoch)) throw new InvalidDataException("staged_actor_owner_retired");
            _preparedComplete = true;
        }
        finally { if(!_preparedComplete) _active=false; }
    }


    internal void ActivatePreparedActors()
    {
        if(!_preparedComplete||!IsInsideTree()||_ownerCurrent?.Invoke(Epoch)!=true)throw new InvalidDataException("staged_actor_activation_owner");
        foreach(var entry in _preparedBindings)
        {
            if(_ownerCurrent?.Invoke(Epoch)!=true)throw new InvalidDataException("staged_actor_activation_retired");
            var actor=entry.Actor;
            try { actor.ActivatePreparedSourceOrder(); BindPreparedSourceBody(actor,entry.Row,entry.Choice,entry.Closure); }
            catch(Exception error) when(!entry.Choice.IsFallback&&IsAssetFailure(error))
            {
                // Bind still requires insideTree. Failure uses the existing canonical fallback only now.
                var point=actor.Position;bool dead=actor.Dead;
                Release(actor);
                var choice=AssetFailureChoice(error);
                actor=CreateActor(entry.Row,choice,CanonicalFallbackClosure(ProjectSettings.GlobalizePath("res://")),entry.Font,entry.Parent);
                actor.UpdateState(point,false,dead,true);actor.SetSourceHeading((float)entry.Row.Heading);
                if(_actors.TryGetValue(entry.Row.EntityId,out var saved)&&ReferenceEquals(saved.Actor,entry.Actor))_actors[entry.Row.EntityId]=(entry.Row,actor,choice);
            }
        }
        // Intentional nonrenderable actors have no body binding but still finish their explicit preparation.
        foreach(var value in _actors.Values)if(value.Actor.DetachedPreparationPending)value.Actor.ActivatePreparedSourceOrder();
        _preparedBindings.Clear();_active=true;Visible=true;
    }
    internal static void ReleaseDetachedResources(Node node)
    {
        foreach(Node child in node.GetChildren())ReleaseDetachedResources(child);
        if(node is ActorView actor)actor.ReleaseDetachedPreparationResources();
        if(node is NewConfiguredPortalCarrier portal)portal.ReleaseStagedResources();
    }
}
