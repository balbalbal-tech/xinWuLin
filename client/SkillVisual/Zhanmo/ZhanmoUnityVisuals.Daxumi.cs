using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Zhanmo;

internal partial class ZhanmoUnityVisuals
{
    private AudioStreamPlayer? _daxumiDamageSound;
    private bool _daxumiActive, _daxumiDamageAttempted;
    internal int DaxumiHitSoundCount { get; private set; }
    internal bool DaxumiHitSoundPlaying => Valid(_daxumiDamageSound) && _daxumiDamageSound!.Playing;

    // Only the strict Saved-receipt adapter calls this, at its NEW default Cast
    // presentation point. A click, Chant, Miss, or mere HP snapshot cannot call it.
    // The original HealthComponent uses nonzero signed damage; this existing
    // single-impact proxy represents loss as positive Damage and validates Hurt.
    internal bool PlayDaxumiDamageSound(long owner, CombatTestVisualBatch batch, int generation)
    {
        if (!Active || !_daxumiActive || owner != _owner || !CastDue || _daxumiDamageAttempted ||
            !BindingValid || _caster!.Dead || _target!.Dead || batch.SkillId != 41 ||
            batch.SourceClientSkillId != 11075 || !CombatTestVisualReceipts.AdmittedSingleImpact(batch) ||
            batch.TargetId != _target.EntityId || batch.TargetGeneration != generation ||
            batch.Binding.CharacterId != _caster.EntityId || batch.Events.Any(e => e.Kind == "Miss")) return false;
        var damage = batch.Events.SingleOrDefault(e => e.Kind == "Damage");
        var hurt = batch.Events.SingleOrDefault(e => e.Kind == "Hurt");
        if (damage is not { Damage: > 0 } || hurt is null ||
            damage.OperationId != batch.OperationId || hurt.OperationId != damage.OperationId ||
            damage.SkillId != 41 || hurt.SkillId != 41 || damage.TargetId != batch.TargetId ||
            hurt.TargetId != damage.TargetId || damage.TargetGeneration != generation ||
            hurt.TargetGeneration != generation) return false;
        _daxumiDamageAttempted = true; // Failed resources cannot cause a later replay.
        try
        {
            byte[] bytes = AssetFile.Read(ProjectSettings.GlobalizePath("res://"), "assets/audio/lhq.ogg", default, 32_768);
            var stream = AudioStreamOggVorbis.LoadFromBuffer(bytes) ?? throw new InvalidDataException("daxumi_lhq_decode");
            var sound = new AudioStreamPlayer { Name = "DaxumiOriginalDamageLhq", Stream = stream, Bus = "Master" };
            _daxumiDamageSound = sound; AddChild(sound);
            sound.Finished += () => {
                if (ReferenceEquals(_daxumiDamageSound, sound)) _daxumiDamageSound = null;
                if (GodotObject.IsInstanceValid(sound) && !sound.IsQueuedForDeletion()) sound.QueueFree();
            };
            sound.Play(); DaxumiHitSoundCount++;
            Diagnostic += ";original_nonzero_damage_lhq_once_NEW_Master_mix";
            return true;
        }
        catch (Exception error)
        {
            StopDaxumiDamageSound(); Diagnostic += ";lhq_unavailable:" + error.GetType().Name; return false;
        }
    }

    private void StopDaxumiDamageSound()
    {
        if (_daxumiDamageSound is not null && GodotObject.IsInstanceValid(_daxumiDamageSound))
        { _daxumiDamageSound.Stop(); if (!_daxumiDamageSound.IsQueuedForDeletion()) _daxumiDamageSound.QueueFree(); }
        _daxumiDamageSound = null;
    }
}
