using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// QA-only, no-network fixture. Real native actors and production receipt/view
// methods are used on an empty coordinate stage. No map geometry is substituted
// and no original map/ground/routing acceptance is claimed by this fixture.
internal partial class AdventureView
{
    internal void QaBeginCombatVisual(AdventureMovementState movement, long authentication, string mapEpoch)
    {
        ClearCombatTestVisual(); Clear(false); SetProcess(false);
        _binding = new Binding(authentication, movement.CharacterId, movement.CharacterGeneration, movement.Session,
            1011, "male", movement.GsMap, movement.ClientMap, movement.PolicyId, movement.PolicyVersion, movement.NavigationSha256, mapEpoch);
        _latest = movement;
        _held = new Node3D { Name = "QaOriginalActorsNoMap" }; AddChild(_held); CreatedScenes++;
        _map = new MapLoader(); _held.AddChild(_map);
        _camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 5, Near = .001f, Far = 30,
            RotationDegrees = new(-90, 0, 0), Position = new(0, 14, 0), Current = true }; _held.AddChild(_camera);
        _player = new ActorView(); _held.AddChild(_player);
        _player.Initialize(movement.CharacterId, "", TrainingAssets.Model, Colors.White, nativePresentation: true);
        _player.UpdateState(_map.RenderActorPosition(movement.Position), false, false, snap: true);
        _player.SetProcess(false); Phase = "ready";
    }
    internal bool QaCombatVisualReply(CombatTestReply reply, CombatTestActionRequest? request,
        AdventureMovementState movement, long authentication, string mapEpoch, long viewEpoch)
    {
        ObserveCombatTestVisualReply(reply, request, movement, authentication, mapEpoch, viewEpoch);
        bool applied = reply.Saved && reply.State is { } state && ApplyCombatTest(state, movement, authentication, mapEpoch, viewEpoch);
        if (_combatTestVisual is not null) _combatTestVisual.AutomaticAdvance = false;
        foreach (var shown in _combatActors.Values) shown.Actor.SetProcess(false);
        return applied;
    }
    internal CombatTestVisualAdapter? QaVisualAdapter => _combatTestVisual;
    internal ActorView QaVisualTarget(long id) => _combatActors[id].Actor;
    internal string QaVisualLabel(long id) => _combatActors[id].Label.Text;
    internal long QaVisualWatermark => _combatVisualReceipts.Watermark;
    internal void QaClearCombatVisual() { ClearCombatTestVisual(); Clear(false); }
}
