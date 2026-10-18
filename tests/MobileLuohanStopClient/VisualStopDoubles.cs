// The exact production owner197 visual method is compiled below against a
// resource/control double. This checks dispatch/identity/RetireChant selection,
// not rendered pixels or the already-tested Luohan tail resource implementation.
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Godot
{
    public static class GodotObject { public static bool IsInstanceValid(object value) => value is not null; }
}
namespace Jianxia2.Client.Business
{
    internal sealed class StopActorDouble { internal bool Dead; }
    internal sealed record StopBindingDouble(long ScopeEpoch);
    internal sealed class StopVisualDouble
    {
        internal int Stops;
        internal long StoppedCast;
        internal int ConfirmedTailCount = 1;
        internal bool IsQueuedForDeletion() => false;
        internal void RetireChant(object fence, long cast) => RetireChant(cast);
        internal void RetireChant(long cast) { Stops++; StoppedCast = cast; }
    }
    internal partial class AdventureView
    {
        private bool HeroReady = true;
        private StopActorDouble _player = new();
        private StopBindingDouble? _mobileBinding, _mobileCombatVisualBinding;
        private MobileBootstrapClient? _mobileCombatVisualOwner;
        private object? _mobileCombatVisualHero;
        private long _mobileCombatCastSequence;
        private uint _mobileCombatCastDisplayId, _mobileCombatCastSerial;
        private ulong _mobileCombatCastInstance;
        private New_OrdinaryObject? _mobileCombatCastTarget;
        private object? _mobileCombatCastTargetCreation;
        private StopVisualDouble? _mobileCombatVisual, _mobileCombatJiayeVisual, _mobileCombatFuhuVisual;
        private object _mobileCombatVisualFence = new();
        private string MobileCombatVisualDiagnostic = "";
        private bool MobileCurrent(StopBindingDouble value) => ReferenceEquals(value, _mobileBinding);
        internal StopVisualDouble Visual => _mobileCombatCastDisplayId switch { 11070 => _mobileCombatJiayeVisual!, 11046 => _mobileCombatFuhuVisual!, _ => _mobileCombatVisual! };
        internal StopVisualDouble Jiaye => _mobileCombatJiayeVisual!;
        internal StopVisualDouble Fuhu => _mobileCombatFuhuVisual!;
        internal long ActiveCast => _mobileCombatCastSequence;
        internal void Configure(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt)
        {
            _mobileBinding = _mobileCombatVisualBinding = new(receipt.ScopeEpoch);
            _mobileCombatVisualOwner = owner; _mobileCombatVisualHero = owner.Presentation.Hero;
            _mobileCombatCastSequence = 42; _mobileCombatCastDisplayId = receipt.SkillId;
            _mobileCombatCastSerial = receipt.CastSerial; _mobileCombatCastInstance = receipt.CastInstance;
            _mobileCombatCastTarget = receipt.Target; _mobileCombatCastTargetCreation = receipt.TargetCreation;
            _mobileCombatVisual = new(); _mobileCombatJiayeVisual = new(); _mobileCombatFuhuVisual = new(); _player.Dead = false;
        }
        internal void Observe(MobileBootstrapClient owner, MobileCombatPracticeEvent receipt) => ObserveMobileLuohanStop(owner, receipt);
    }
}
