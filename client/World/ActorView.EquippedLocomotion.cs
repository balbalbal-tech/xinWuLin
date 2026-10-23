using Godot;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private int _sourceEquipmentThirdClass;
    private bool _directSourceLocomotion;
    private bool _sourcePlayerWalkMode;
    private float? _remotePlayerRunAnimationSpeed;

    internal void SetRemotePlayerRunAnimationSpeed(float speed)
    {
        if (!_directSourceLocomotion || !float.IsFinite(speed))
            throw new InvalidOperationException("remote_player_run_animation_speed");
        _remotePlayerRunAnimationSpeed = speed;
    }

    private float SourceAnimationSpeed(string name) => name == "run" && !_sourcePlayerWalkMode
        ? _remotePlayerRunAnimationSpeed ?? 1f : 1f;

    internal void SetSourcePlayerWalkMode(bool enabled)
    {
        if (_sourcePlayerWalkMode == enabled) return;
        _sourcePlayerWalkMode = enabled;
        if (_playing is "idle" or "run") _playing = "";
    }

    // Animation selection only: mobile presentation already owns position.
    // Attaching a motion buffer here would introduce a second movement owner.
    internal void ConfigureDirectSourceLocomotion()
    {
        if (_directSourceLocomotion) return;
        if (!NativePresentation) throw new InvalidOperationException("Source locomotion requires native presentation");
        _directSourceLocomotion = true;
        // Invalidate only the cached locomotion alias, never a skill lease.
        if (_playing is "idle" or "run") _playing = "";
    }

    internal string SourceLocomotionDiagnostic { get; private set; } = "unselected";

    private void SetLocomotionEquipment(uint unityItem)
    {
        int thirdClass = SourceEquippedLocomotion.ThirdClass(unityItem);
        SetLocomotionSourceClass(thirdClass);
    }

    // Explicit presentation class only. Never changes source equipped type or skill eligibility.
    private void SetLocomotionSourceClass(int thirdClass)
    {
        if(thirdClass is < -1 or >15)throw new InvalidDataException("equipment_presentation_class");
        if (_sourceEquipmentThirdClass == thirdClass) return;
        _sourceEquipmentThirdClass = thirdClass;
        // Skill leases compare _playing with the owned clip. Never invalidate
        // that token, training playback, hurt/death, or the server motion buffer.
        if (_playing is "idle" or "run") _playing = "";
    }

    private string ResolveSourceLocomotion(string name)
    {
        if ((!UsesSourceLocomotion && !_directSourceLocomotion) || name is not ("idle" or "run")) return name;
        int body = SourceEquippedLocomotion.Body(ModelPath);
        if (body == 0) return name; // This finite source export is only for these two avatars.
        var selection = SourceEquippedLocomotion.Select(body, _sourceEquipmentThirdClass, name == "run", _sourcePlayerWalkMode);
        string lookup = selection.FallbackAlias;
        string diagnostic = selection.Diagnostic;
        // Original male class1/2 rows share the already embedded k_* stand/run.
        // Model absence does not change their real weapon class or authorize BasicAttack.
        bool embeddedBaseClip = _sourceEquipmentThirdClass == 0 || body == 1 &&
            (_sourceEquipmentThirdClass is 1 or 2) && (selection.SourceClip is "k_stand2_m1" or "k_walk_m1");
        if ((!embeddedBaseClip || name == "run" && _sourcePlayerWalkMode) && selection.SourceClip.Length > 0)
        {
            try
            {
                if (_anim is null) throw new InvalidDataException("animation_player_missing");
                lookup = EquippedLocomotionClips.Ensure(_anim, selection.SourceClip);
            }
            catch (Exception error)
            {
                diagnostic = $"source_locomotion_load_failed:{selection.Index}:{error.Message};new_fallback:{lookup}";
            }
        }
        if (SourceLocomotionDiagnostic != diagnostic)
        {
            SourceLocomotionDiagnostic = diagnostic;
            if (diagnostic.Contains("new_fallback:", StringComparison.Ordinal)) GD.PushWarning(diagnostic);
        }
        return lookup;
    }
}
