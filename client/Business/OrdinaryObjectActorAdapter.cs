using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Packet = Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.Client.Business;

// Real reusable Godot adapter. No socket, replacement registry or AOI policy.
internal partial class OrdinaryObjectActorAdapter : Node3D
{
    private sealed record Pending(New_OrdinaryObject Entry, object Creation, OrdinaryAssetContract Asset, CancellationTokenSource Stop);
    private sealed record Shown(New_OrdinaryObject Entry, object Creation, OrdinaryAssetContract Asset, ActorView Actor, Label3D Label);
    private readonly Dictionary<ObjGuid, Pending> pending = [];
    private readonly Dictionary<ObjGuid, Shown> shown = [];
    private readonly Dictionary<ObjGuid, string> equipmentDiagnostics = [];
    private readonly SemaphoreSlim serial = new(1, 1);
    private New_OrdinaryRenderScope scope = null!;
    private Func<bool> bindingCurrent = null!;
    private Func<Vector3f, Vector3> renderPosition = null!;
    private string project = "";
    private bool active, serialDisposed;
    internal int ActiveLoads { get; private set; }
    internal int ActorCount => shown.Count;
    internal string? Failure { get; private set; }
    internal New_OrdinaryRenderScope Scope => scope;
    internal Func<ObjGuid, CancellationToken, Task>? BeforePublish { get; set; }
    internal ActorView? Actor(ObjGuid guid) => shown.GetValueOrDefault(guid)?.Actor;
    internal string? DisplayName(ObjGuid guid) => shown.GetValueOrDefault(guid)?.Label.Text;
    internal string? EquipmentDiagnostic(ObjGuid guid) => equipmentDiagnostics.GetValueOrDefault(guid);

    internal void Initialize(New_OrdinaryRenderScope value, Func<bool> current, Func<Vector3f, Vector3> position, string root)
    {
        if (active || scope is not null) throw new InvalidOperationException("ordinary_adapter_initialized");
        scope = value; bindingCurrent = current; renderPosition = position; project = root; active = true;
    }
    public override void _Process(double delta)
    {
        // Revocation is a teardown edge, not a pause. Otherwise a retired
        // registry/owner leaves old meshes, names and health children in-tree
        // forever when no later packet calls Reconcile (disconnect/map exit).
        if (!Current()) { Retire(); return; }
        try
        {
            // One presentation-frame advance, separate from packet receipt and
            // Reconcile. No Hero prediction, path ownership or server tick.
            scope.AdvanceStopCorrections((float)delta);
            Reconcile();
        }
        catch (Exception error)
        { Failure = error.GetType().Name; Retire(); }
    }
    internal void Receive(Packet packet)
    {
        if (!Current()) throw new InvalidOperationException("ordinary_adapter_inactive");
        scope.Receive(packet); Reconcile();
    }
    private bool Current() => active && IsInsideTree() && bindingCurrent() && scope.Registry.Active;
    private bool Current(Pending load) => Current() && scope.Current(load.Entry) &&
        ReferenceEquals(load.Entry.CreationIdentity, load.Creation) &&
        pending.TryGetValue(load.Entry.Guid, out var found) && ReferenceEquals(found, load);
    internal void Reconcile()
    {
        if (!Current()) { Retire(); return; }
        foreach (var pair in pending.ToArray())
            if (!scope.Current(pair.Value.Entry)) { pending.Remove(pair.Key); pair.Value.Stop.Cancel(); }
        foreach (var pair in shown.ToArray())
            if (!scope.Current(pair.Value.Entry)) { shown.Remove(pair.Key); equipmentDiagnostics.Remove(pair.Key); Release(pair.Value.Actor); }
        foreach (var entry in scope.Entries)
        {
            var projection = scope.Project(entry);
            if (shown.TryGetValue(entry.Guid, out var existing))
            {
                if (!ReferenceEquals(existing.Creation, entry.CreationIdentity) || existing.Asset != projection.Asset)
                    throw new InvalidOperationException("ordinary_actor_contract_changed");
                Apply(existing.Actor, existing.Label, projection); continue;
            }
            if (pending.ContainsKey(entry.Guid)) continue;
            var load = new Pending(entry, entry.CreationIdentity, projection.Asset, new());
            pending.Add(entry.Guid, load); ActiveLoads++; _ = Load(load);
        }
    }
    private async Task Load(Pending load)
    {
        ActorView? candidate = null; bool acquired = false;
        try
        {
            var stop = load.Stop.Token;
            await serial.WaitAsync(stop); acquired = true;
            bool female = load.Asset == OrdinaryAssetContract.Female10212;
            bool player = load.Asset is OrdinaryAssetContract.Male1011 or OrdinaryAssetContract.Female10212;
            bool westNpc = load.Asset == OrdinaryAssetContract.Creature1797;
            bool eastGuide = load.Asset == OrdinaryAssetContract.Creature1166;
            bool learningNpc = load.Asset == OrdinaryAssetContract.Creature1449;
            bool combatHumanoid = load.Asset == OrdinaryAssetContract.Creature1183;
            var closure = await Task.Run(() => MobileBootstrapAssets.VerifyActor(project, player, stop, westNpc, eastGuide, learningNpc, combatHumanoid, femaleHero:female), stop);
            stop.ThrowIfCancellationRequested(); if (!Current(load)) return;
            var projection = scope.Project(load.Entry);
            candidate = new ActorView { Visible = false }; AddChild(candidate);
            candidate.Initialize(load.Entry.Guid.Uid, projection.Name,
                female ? MobileBootstrapPresentation.FemaleHeroModelPath : player ? TrainingAssets.Model : combatHumanoid ? MobileBootstrapAssets.CombatHumanoidModel : learningNpc ? MobileBootstrapAssets.LearningNpcModel : eastGuide ? MobileBootstrapAssets.EastGuideModel : westNpc ? MobileBootstrapAssets.WestNpcModel : MobileBootstrapAssets.NpcModel,
                player ? Colors.White : Colors.LightGreen, nativePresentation: true);
            if (player) candidate.ConfigureDirectSourceLocomotion();
            if (!player && !westNpc && !eastGuide && !learningNpc && !combatHumanoid) candidate.SetSourceProps(null, new NativeModelState { ModelId = 3035,
                ResourceName = "wea_npc_10040_spear", ModelPath = MobileBootstrapAssets.SpearModel });
            candidate.Name = "OrdinaryActor_" + load.Entry.Guid.Raw.ToString("x16");
            var label = new Label3D { Name = "OrdinaryName", Font = Jianxia2.Client.UI.SourceFonts.Load(TrainingAssets.Font),
                FontSize = 25, PixelSize = ActorOverheadHealthBar.SourcePixelSize,
                Billboard = BaseMaterial3D.BillboardModeEnum.Enabled, NoDepthTest = true,
                RenderPriority = CombatTestWorldContract.NameRenderPriority, OutlineRenderPriority = CombatTestWorldContract.NameOutlineRenderPriority,
                Modulate = player ? Colors.White : Colors.LightGreen, OutlineSize = 2,
                VerticalAlignment = VerticalAlignment.Bottom, Position = ActorOverheadHealthBar.NameAnchor };
            candidate.AddChild(label);
            MobileBootstrapAssets.VerifyLoaded(candidate, closure);
            if (BeforePublish is { } gate) await gate(load.Entry.Guid, stop);
            if (!IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            stop.ThrowIfCancellationRequested(); if (!Current(load)) return;
            // Never publish the snapshot captured before asynchronous asset work.
            projection = scope.Project(load.Entry);
            if (projection.Asset != load.Asset) throw new InvalidDataException("ordinary_asset_changed_during_load");
            Apply(candidate, label, projection);
            shown.Add(load.Entry.Guid, new(load.Entry, load.Creation, load.Asset, candidate, label));
            candidate.Visible = true; candidate = null;
        }
        catch (OperationCanceledException) { }
        catch (Exception error)
        {
            // An obsolete operation cannot fail a replacement scope/creation.
            if (Current(load)) { Failure = error.GetType().Name; Retire(); }
        }
        finally
        {
            if (candidate is not null) Release(candidate);
            if (pending.TryGetValue(load.Entry.Guid, out var current) && ReferenceEquals(current, load)) pending.Remove(load.Entry.Guid);
            if (acquired) serial.Release();
            load.Stop.Dispose(); ActiveLoads--; DisposeSerialIfRetired();
        }
    }
    private void Apply(ActorView actor, Label3D label, New_OrdinaryRenderProjection value)
    {
        label.Text = OrdinaryOverheadName.Format(value.Name, value.Level, value.Asset == OrdinaryAssetContract.Creature1183);
        ApplyReceivedOverheadHealth(actor, value);
        if (scope.AdmissionPolicy == OrdinaryAdmissionPolicy.RemotePlayerV1 && value.RemotePlayerRunAnimationSpeed is { } rate)
            actor.SetRemotePlayerRunAnimationSpeed(rate);
        if (value.Asset is OrdinaryAssetContract.Male1011 or OrdinaryAssetContract.Female10212)
        {
            // Full82/417 replace the admitted visible list on this same entry.
            // Reuse the Hero's exact model/socket/skin bindings. A missing or
            // unmapped item clears the previous part; it never changes Actor identity.
            var equipment = OrdinaryPlayerEquipmentAppearance.Select(value.VisibleEquipment,
                walking: value.Moving && value.PlayerWalkMode);
            if (equipmentDiagnostics.GetValueOrDefault(value.Guid) != equipment.Diagnostic)
            {
                equipmentDiagnostics[value.Guid] = equipment.Diagnostic;
                if (equipment.Diagnostic.StartsWith("unsupported_", StringComparison.Ordinal) || equipment.UnmappedItems != 0)
                    GD.PushWarning("ordinary_equipment:" + value.Guid.Raw.ToString("x16") + ":" + equipment.Diagnostic);
            }
            actor.SetCombatTestEquipmentAppearance(equipment.Weapon);
            actor.SetCombatTestClothingAppearance(equipment.UpperBody);
            actor.SetSourcePlayerWalkMode(value.PlayerWalkMode);
        }
        actor.UpdateState(renderPosition(value.Position), moving: value.Moving, dead: value.Dead, snap: true);
        // Same NEW static display convention as the finite bootstrap profile.
        // Same atan2(sourceX, sourceZ) convention as ApplyMobileMotion. The
        // Actor applies the renderer reflection once in SetSourceHeading.
        actor.SetSourceHeading(RemoteCombatHeading(value) ?? value.HeadingDegrees ?? (value.Asset is OrdinaryAssetContract.Male1011 or OrdinaryAssetContract.Female10212 ? 0 : value.Asset is OrdinaryAssetContract.Creature1797 or OrdinaryAssetContract.Creature1166 ? 180 : 270));
        actor.SetSourceScale(1);
    }
    private void ApplyReceivedOverheadHealth(ActorView actor, New_OrdinaryRenderProjection value)
    {
        if (scope.AdmissionPolicy != OrdinaryAdmissionPolicy.RemotePlayerV1 &&
            value.Asset != OrdinaryAssetContract.Creature1183) return;
        // Exact admitted82/85 values. The combat creature uses its own received
        // absolute HP; remote players retain the existing proportional contract.
        // No absolute HP is reconstructed from the
        // server's explicitly proportional observer payload; no dead inference.
        if (value.Health64 is not { } hp || value.MaximumHealth64 is not { } maximum ||
            hp < 0 || hp > int.MaxValue || maximum <= 0 || maximum > int.MaxValue)
        {
            // MaxHP0 is unavailable, not an invented denominator. Reuse the
            // same child when valid data returns, without retaining a stale bar.
            if (actor.OverheadHealth is { } unavailable) { unavailable.Visible = false; unavailable.SetProcess(false); }
            return;
        }
        // Original UIProgressBar.value clamps to[0,1]. Preserve the received
        // value in the projection; clamp only this existing draw component.
        int drawHp = (int)Math.Min(hp, maximum), drawMaximum = (int)maximum;
        var state = actor.OverheadHealth?.State;
        long revision = state?.Revision ?? -1;
        if (state is null || state.Hp != drawHp || state.MaxHp != drawMaximum) revision = checked(revision + 1);
        // Local receipt1 belongs to this Actor instance, already fenced by
        // Current(entry)/CreationIdentity; it is not a fabricated wire generation.
        if (actor.SetOverheadHealth(1, revision, drawHp, drawMaximum)) actor.OverheadHealth!.SetProcess(true);
    }
    private static void Release(Node actor)
    { if (GodotObject.IsInstanceValid(actor)) { actor.GetParent()?.RemoveChild(actor); actor.QueueFree(); } }
    internal void Retire()
    {
        if (!active) return;
        active = false; scope.Retire();
        var retiring = pending.Values.ToArray(); pending.Clear();
        foreach (var load in retiring) load.Stop.Cancel();
        foreach (var value in shown.Values) Release(value.Actor);
        shown.Clear(); equipmentDiagnostics.Clear(); DisposeSerialIfRetired();
    }
    private void DisposeSerialIfRetired()
    { if (!active && ActiveLoads == 0 && !serialDisposed) { serialDisposed = true; serial.Dispose(); } }
    public override void _ExitTree() => Retire();
}
