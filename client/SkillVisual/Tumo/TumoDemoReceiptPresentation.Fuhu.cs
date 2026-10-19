using Godot;
using Jianxia2.Client.SkillVisual.Fuhu;
namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private FuhuSourceData? _fuhuSource;
    private FuhuSourceAnimation? _fuhuAnimation;
    private void StartFuhuChant()
    {
        _fuhuSource ??= FuhuSourceData.Load();
        if (!_caster!.TryReserveFuhuAnimationOwner(out long lease)) throw new InvalidOperationException("root_fuhu_actor_lease");
        _fuhuAnimation = new FuhuSourceAnimation { AutomaticAdvance = false }; _caster.AddChild(_fuhuAnimation);
        if (!_fuhuAnimation.Initialize(_caster, _fuhuSource, lease)) throw new InvalidDataException("root_fuhu_original123_binding");
        // Original Ready/Channel are empty. Missile-only fhqgA is not194.
        // The original1.0666667s key tail samples independently of the NEW633ms chant stage.
    }
    private void AdvanceFuhu(double delta)
    {
        if (_fuhuAnimation is { Finished: false } animation && Valid(animation)) animation.Advance(delta);
    }
    private void RetireFuhuChant()
    {
        if (_fuhuAnimation is { } animation && GodotObject.IsInstanceValid(animation)) animation.Stop();
        _fuhuAnimation = null;
    }
}
