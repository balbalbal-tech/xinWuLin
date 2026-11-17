using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client;

public partial class Main
{
    private NewConfiguredCombatNumbers? _nativeCombatNumbers;
    private long _nativeCombatEventCursor;

    private void ObserveNativeCombatEvents(WorldSnapshot snapshot, bool entered)
    {
        if (!SourceActorBindings.IsNative(snapshot) || snapshot.NativeCombat is not { Enabled: true })
        {
            ClearNativeCombatNumbers();
            _nativeCombatEventCursor = 0;
            return;
        }

        var events = (snapshot.NativeCombatEvents ?? []).Where(e => e is not null && e.Sequence > 0)
            .OrderBy(e => e.Sequence).ToArray();
        long latest = events.Length == 0 ? _nativeCombatEventCursor : Math.Max(_nativeCombatEventCursor, events[^1].Sequence);
        if (entered)
        {
            // Snapshot history is reconciliation. Only receipts arriving after
            // this world entry may create a new transient visual.
            _nativeCombatEventCursor = latest;
            ClearNativeCombatNumbers();
            return;
        }

        long after = _nativeCombatEventCursor;
        _nativeCombatEventCursor = latest;
        foreach (var receipt in events)
        {
            uint actorGeneration = NativeActorGeneration(snapshot, receipt.ActorKind, receipt.ActorId);
            uint targetGeneration = NativeActorGeneration(snapshot, receipt.TargetKind, receipt.TargetId);
            if (receipt.Sequence > after && NativeCombatCastAnimationAdmission.CanPlay(receipt, after,
                    actorGeneration, targetGeneration, snapshot.ServerUnixMs, out double elapsedSeconds, out double remainingSeconds) &&
                _actors.TryGetValue(receipt.ActorId, out var caster) &&
                _actors.TryGetValue(receipt.TargetId, out var castTarget) &&
                GodotObject.IsInstanceValid(caster) && !caster.IsQueuedForDeletion() && caster.IsInsideTree() && !caster.Dead &&
                GodotObject.IsInstanceValid(castTarget) && !castTarget.IsQueuedForDeletion() && castTarget.IsInsideTree() && !castTarget.Dead)
            {
                caster.PlayNativeCombatCastAnimation(NativeCombatCastAnimationAdmission.SourceClip,
                    receipt.Sequence, elapsedSeconds, remainingSeconds);
                continue;
            }
            if (receipt.Sequence <= after ||
                !NativeCombatEventDisplayAdmission.CanDisplay(receipt, after, actorGeneration, targetGeneration) ||
                !_actors.TryGetValue(receipt.TargetId, out var target) ||
                !GodotObject.IsInstanceValid(target) || target.IsQueuedForDeletion() || !target.IsInsideTree())
                continue;

            var world = _world;
            if (world is null || !GodotObject.IsInstanceValid(world) || !world.IsInsideTree()) continue;
            if (_nativeCombatNumbers is not { } numbers || !GodotObject.IsInstanceValid(numbers) ||
                numbers.IsQueuedForDeletion() || !ReferenceEquals(numbers.GetParent(), world))
            {
                ClearNativeCombatNumbers();
                _nativeCombatNumbers = numbers = new NewConfiguredCombatNumbers { Name = "NativeCombatNumbers" };
                world.AddChild(numbers);
            }

            uint actorId = receipt.TargetId;
            uint lifeGeneration = receipt.TargetGeneration;
            string actorKind = receipt.TargetKind;
            string zone = _zoneId;
            uint map = snapshot.MapId, self = snapshot.SelfId;
            int presentation = _presentationGeneration;
            bool Current() => !_quitting && _selfId == self && _zoneId == zone && _presentationGeneration == presentation &&
                _snapshot is { } current && SourceActorBindings.IsNative(current) && current.MapId == map &&
                NativeActorGeneration(current, actorKind, actorId) == lifeGeneration &&
                _actors.TryGetValue(actorId, out var currentActor) && ReferenceEquals(currentActor, target) &&
                GodotObject.IsInstanceValid(target) && !target.IsQueuedForDeletion() && target.IsInsideTree();

            if (receipt.Kind == "hit")
                numbers.Show(target, receipt.Damage, receipt.TargetKind == "player", Current,
                    confirmedDefeat: NativeActorHp(snapshot, receipt.TargetKind, receipt.TargetId) == 0);
            else
                numbers.ShowMiss(target, Current);
        }
    }

    private static uint NativeActorGeneration(WorldSnapshot snapshot, string kind, uint id) => kind switch
    {
        "player" => snapshot.Players.SingleOrDefault(p => p.Id == id)?.NativeGeneration ?? 0,
        "monster" => snapshot.Monsters.SingleOrDefault(m => m.Id == id)?.Generation ?? 0,
        _ => 0
    };

    private static int NativeActorHp(WorldSnapshot snapshot, string kind, uint id) => kind switch
    {
        "player" => snapshot.Players.SingleOrDefault(p => p.Id == id)?.Hp ?? -1,
        "monster" => snapshot.Monsters.SingleOrDefault(m => m.Id == id)?.Hp ?? -1,
        _ => -1
    };

    private void ClearNativeCombatNumbers()
    {
        if (_nativeCombatNumbers is { } numbers && GodotObject.IsInstanceValid(numbers))
        {
            numbers.Clear();
            numbers.GetParent()?.RemoveChild(numbers);
            numbers.QueueFree();
        }
        _nativeCombatNumbers = null;
    }
}
