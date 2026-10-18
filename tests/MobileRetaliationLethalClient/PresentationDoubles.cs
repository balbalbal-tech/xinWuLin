using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Godot { public static class GD { public static void PushWarning(string text) => Console.WriteLine(text); } }
namespace Jianxia2.Client.Business
{
    internal sealed class RetaliationActorDouble
    {
        internal bool Dead;
        internal uint EntityId;
        internal int AttackCalls, HurtCalls;
        internal void PlayMobileRetaliationAction(bool attacker)
        { if (Dead) throw new InvalidDataException("double_dead_actor_action"); if (attacker) AttackCalls++; else HurtCalls++; }
    }
    internal sealed record RetaliationBindingDouble(long ScopeEpoch);
    internal sealed class RetaliationObjectsDouble
    {
        internal required New_OrdinaryRenderScope Scope;
        internal readonly RetaliationActorDouble Actor = new();
        internal RetaliationActorDouble? CurrentCombatActor(New_OrdinaryObject target,object creation) =>
            Scope.Current(target) && ReferenceEquals(target.CreationIdentity,creation) ? Actor : null;
    }
    internal partial class AdventureView
    {
        private bool HeroReady = true;
        private readonly RetaliationActorDouble _player = new();
        private readonly object _held = new();
        private RetaliationBindingDouble? _mobileBinding;
        private RetaliationObjectsDouble? ordinaryObjects;
        private bool MobileCurrent(RetaliationBindingDouble b) => ReferenceEquals(b,_mobileBinding);
        internal RetaliationActorDouble Hero => _player;
        internal RetaliationActorDouble Attacker => ordinaryObjects!.Actor;
        internal void Configure(MobileBootstrapClient owner,bool dead)
        { _player.Dead=dead;_player.EntityId=owner.HeroGuid.Uid;_mobileBinding=new(owner.ScopeEpoch);ordinaryObjects=new(){Scope=owner.OrdinaryScope!}; }
    }
    public partial class BusinessMain
    {
        private MobileBootstrapClient? _mobileRetaliationReceiptOwner, _mobileCombatReceiptOwner;
        private long _mobileRetaliationEventCursor, _mobileCombatEventCursor;
        private readonly AdventureView _adventure;
        internal BusinessMain(AdventureView view) => _adventure=view;
        private bool MobileCombatOwnerCurrent(MobileBootstrapClient owner) => owner.CanUseCombatPractice && owner.Connection.Connected;
        internal long Cursor => _mobileRetaliationEventCursor;
        internal void Discard(MobileBootstrapClient owner,bool present=false) => DiscardMobileDeadCombatReceipts(owner,present);
    }
}
