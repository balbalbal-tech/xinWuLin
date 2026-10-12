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
    // Historical synthetic fixtures now provide explicit, complete server-book
    // evidence. These three fixed fixture entries cannot authorize other IDs.
    private CombatTestState? _qaCombatVisualPrevious;
    private static readonly CombatTestLearnedExecutionSkill[] QaVisualSkills = [
        new(35,1,1,true,false,"test-proxy-single-impact",-1,11069),
        new(36,1,1,true,false,"test-proxy-single-impact",-1,11070),
        new(39,1,1,true,false,"test-proxy-single-impact",-1,11073) ];
    private static CombatTestState QaVisualBook(CombatTestState state) => state with {
        SkillCatalogSha256 = new string('a',64), LearnedSkillCount = QaVisualSkills.Length,
        LearnedSkillsSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes("35:1\n36:1\n39:1"))).ToLowerInvariant() };
    internal void QaBeginCombatVisual(AdventureMovementState movement, long authentication, string mapEpoch)
    {
        ClearCombatTestVisual(); Clear(false); SetProcess(false); _qaCombatVisualPrevious=null;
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
        var learned = request is null ? null : CombatTestLearnedExecutionContext.Capture(
            _qaCombatVisualPrevious,movement.Session,QaVisualSkills,request.SkillId);
        if (reply.State is {} fixtureState) reply=reply with {State=QaVisualBook(fixtureState)};
        bool applied = QaCombatVisualReplyLearned(reply,request,movement,authentication,mapEpoch,viewEpoch,learned);
        if (applied) _qaCombatVisualPrevious=reply.State;
        return applied;
    }
    internal bool QaCombatVisualReplyLearned(CombatTestReply reply, CombatTestActionRequest? request,
        AdventureMovementState movement, long authentication, string mapEpoch, long viewEpoch,
        CombatTestLearnedExecutionContext? learned, bool naturalProcess=false)
    {
        ObserveCombatTestVisualReply(reply, request, movement, authentication, mapEpoch, viewEpoch,learned);
        bool applied = reply.Saved && reply.State is { } state && ApplyCombatTest(state, movement, authentication, mapEpoch, viewEpoch);
        if (_combatTestVisual is not null) _combatTestVisual.AutomaticAdvance = naturalProcess;
        foreach (var shown in _combatActors.Values) shown.Actor.SetProcess(naturalProcess);
        if (_player is not null) _player.SetProcess(naturalProcess);
        return applied;
    }
    internal CombatTestVisualAdapter? QaVisualAdapter => _combatTestVisual;
    internal ActorView QaVisualTarget(long id) => _combatActors[id].Actor;
    internal string QaVisualLabel(long id) => _combatActors[id].Label.Text;
    internal Label3D QaVisualLabelNode(long id) => _combatActors[id].Label;
    internal long QaVisualWatermark => _combatVisualReceipts.Watermark;
    internal void QaClearCombatVisual() { ClearCombatTestVisual(); Clear(false); }
}
