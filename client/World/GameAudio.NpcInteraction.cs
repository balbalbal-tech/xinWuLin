using Godot;
namespace Jianxia2.Client.World;

public partial class GameAudio
{
    private const string NpcInteractionPath = "res://assets/audio/sound_i022.ogg";
    private AudioStreamPlayer? _npcEffect;
    private AudioStreamOggVorbis? _npcSource;
    private Func<bool>? _npcCurrent;
    private Node? _npcPlayerOwner, _npcTargetOwner;
    internal int NpcInteractionPlayCount { get; private set; }
    internal string NpcInteractionDiagnostic { get; private set; } = "idle";

    internal bool PlayNpcInteraction(Func<bool> current, Node player, Node target)
    {
        // Caller owns the fresh-send and authoritative life/identity checks. No
        // timer, reply or retained direction ever invokes this one-shot method.
        if (Muted || !IsInsideTree() || !Live(player) || !Live(target) || !current()) return false;
        try
        {
            if (_npcSource is null)
            {
                if (!Godot.FileAccess.FileExists(NpcInteractionPath))
                { NpcInteractionDiagnostic = "source_missing"; return false; }
                using var file = Godot.FileAccess.Open(NpcInteractionPath, Godot.FileAccess.ModeFlags.Read);
                if (file is null || file.GetLength() is 0 or > 1_048_576)
                { NpcInteractionDiagnostic = "source_size_invalid"; return false; }
                // Safe fixed path and bounded bytes; provenance hashes are offline
                // checks, never a runtime gate on player-supplied source assets.
                var bytes = file.GetBuffer((long)file.GetLength());
                if (bytes.Length < 58 || !bytes.AsSpan(0, 4).SequenceEqual("OggS"u8))
                { NpcInteractionDiagnostic = "source_format_invalid"; return false; }
                _npcSource = AudioStreamOggVorbis.LoadFromBuffer(bytes);
                if (_npcSource is null) { NpcInteractionDiagnostic = "source_decode_failed"; return false; }
                _npcSource.Loop = false;
            }
            if (!current() || !Live(player) || !Live(target)) return false;
            StopNpcInteraction();
            if (_npcEffect is null)
            {
                // Same effect gain as the existing GameAudio combat channel. This
                // listener-local Master output is a NEW Godot mixer adaptation.
                _npcEffect = new AudioStreamPlayer { Name = "SourceNpcClick", Bus = "Master", VolumeDb = -13, PitchScale = 1 };
                AddChild(_npcEffect);
                _npcEffect.Finished += StopNpcInteraction;
            }
            _npcCurrent = current; _npcPlayerOwner = player; _npcTargetOwner = target;
            player.TreeExiting += StopNpcInteraction;
            if (target != player) target.TreeExiting += StopNpcInteraction;
            _npcEffect.Stream = _npcSource; _npcEffect.Play();
            NpcInteractionPlayCount++; NpcInteractionDiagnostic = "playing_original_i022";
            return true;
        }
        catch (Exception error)
        {
            StopNpcInteraction(); NpcInteractionDiagnostic = "source_unavailable:" + error.GetType().Name;
            return false; // Missing presentation must not change the valid interaction.
        }
    }
    private static bool Live(Node? node) => node is not null && GodotObject.IsInstanceValid(node) && node.IsInsideTree() && !node.IsQueuedForDeletion();
    public override void _Process(double delta)
    {
        if (_npcCurrent is not null && (!Live(_npcPlayerOwner) || !Live(_npcTargetOwner) || !_npcCurrent())) StopNpcInteraction();
    }
    internal void StopNpcInteraction()
    {
        if (_npcPlayerOwner is { } player && GodotObject.IsInstanceValid(player)) player.TreeExiting -= StopNpcInteraction;
        if (_npcTargetOwner is { } target && target != _npcPlayerOwner && GodotObject.IsInstanceValid(target)) target.TreeExiting -= StopNpcInteraction;
        _npcPlayerOwner = _npcTargetOwner = null; _npcCurrent = null;
        if (_npcEffect is not null && GodotObject.IsInstanceValid(_npcEffect)) { _npcEffect.Stop(); _npcEffect.Stream = null; }
        if (NpcInteractionDiagnostic == "playing_original_i022") NpcInteractionDiagnostic = "idle";
    }
}
