using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private LuohanSourceAnimation? _sourceSkillAnimation;
    private JiayeSourceAnimation? _jiayeSkillAnimation;
    private bool SourceSkillHoldsAnimation => _sourceSkillAnimation is { Finished: false } && _playing == LuohanSourceData.ClipName || _jiayeSkillAnimation is { Finished: false } && _playing == JiayeSourceData.ClipName || WenshuHoldsAnimation || ZhanmoHoldsAnimation || WeituoHoldsAnimation || FuhuHoldsAnimation;
    internal bool BeginLuohanAnimation(LuohanSourceAnimation owner, LuohanSourceData data)
    {
        if (_anim is null || _model is null || _mounted || Dead || ModelPath != "res://assets/characters/player_unity_1011.gltf") return false;
        if (!TrainingAssets.IsExactLoadedAvatar(_model)) return false;
        owner.Bind(_anim, data); // Validate all 123 tracks before changing the existing animation.
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop();
        _sourceSkillAnimation = owner;
        // New Chant takes ownership from any older training replay, but keeps its own hold.
        // Later training playback may independently set _trainingPlayback; old Chant never clears it.
        _trainingPlayback = false; _actionTime = 0; _playing = LuohanSourceData.ClipName;
        _anim.Stop(); owner.Sample(0); return true;
    }
    internal void EndLuohanAnimation(LuohanSourceAnimation owner)
    {
        if (_sourceSkillAnimation != owner) return;
        _sourceSkillAnimation = null;
        if (_playing != LuohanSourceData.ClipName) return; // A newer death/hurt action owns the actor now.
        _playing = "";
        if (IsInsideTree()) Play(Dead ? "death" : _moving ? "run" : "idle");
    }
    internal bool BeginJiayeAnimation(JiayeSourceAnimation owner, JiayeSourceData data)
    {
        if (_anim is null || _model is null || _mounted || Dead || ModelPath != "res://assets/characters/player_unity_1011.gltf") return false;
        if (!TrainingAssets.IsExactLoadedAvatar(_model)) return false;
        owner.Bind(_anim, data); // Validate all 123 tracks before changing the existing animation.
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop();
        _jiayeSkillAnimation = owner;
        // New Chant takes ownership from any older training replay, but keeps its own hold.
        // Later training playback may independently set _trainingPlayback; old Chant never clears it.
        _trainingPlayback = false; _actionTime = 0; _playing = JiayeSourceData.ClipName;
        _anim.Stop(); owner.Sample(0); return true;
    }
    internal void EndJiayeAnimation(JiayeSourceAnimation owner)
    {
        if (_jiayeSkillAnimation != owner) return;
        _jiayeSkillAnimation = null;
        if (_playing != JiayeSourceData.ClipName) return; // A newer death/hurt action owns the actor now.
        _playing = "";
        if (IsInsideTree()) Play(Dead ? "death" : _moving ? "run" : "idle");
    }
}
