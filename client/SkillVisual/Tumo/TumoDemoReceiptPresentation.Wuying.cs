using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Wuying;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private static int _wuyingGoReported;
    private readonly List<WuyingThreeImpactCue> _wuyingImpactCues = new(3);

    private void PlayWuyingThreeImpactCue(ActorView target, int ordinal)
    {
        if (!WuyingThreeImpactCue.Enabled) return;
        var cue = new WuyingThreeImpactCue();
        if (cue.Initialize(target, ordinal)) _wuyingImpactCues.Add(cue);
    }

    private void ClearWuyingThreeImpactCues()
    {
        foreach (var cue in _wuyingImpactCues)
            if (GodotObject.IsInstanceValid(cue)) cue.Retire();
        _wuyingImpactCues.Clear();
    }

    // Call only from the already admitted actual195. This is a diagnostic for
    // verified original holes, never a factory or substitute geometric effect.
    private static void ReportWuyingGoGap()
    {
        if (System.Threading.Interlocked.Exchange(ref _wuyingGoReported, 1) != 0) return;
        GD.PushWarning("original_particle_unbound skill=42 display=11076 phase=195/Go " +
            "resources=sfx_sl_skr3013_2sf,sfx_sl_skr3013_1sf reason=Shape19_null_Sprite;" +
            "2sf_yun_mesh=0000000deadbeef15deadf00d0000000;no_substitute;original_Ready_Hit_empty");
    }
}
