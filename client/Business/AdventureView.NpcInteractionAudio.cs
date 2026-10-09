using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    // At most one audio owner survives map changes; its mute setting is not reset.
    // The current business HUD has no music toggle. Master bus settings still apply.
    private GameAudio? _npcAudio;
    private void PlayDispatchedNpcAudio(Func<bool> current, ActorView player, ActorView target)
    {
        if (_npcAudio is null)
        {
            _npcAudio = new GameAudio { Name = "OriginalNpcAudio", EffectsOnly = true };
            AddChild(_npcAudio);
        }
        _npcAudio.PlayNpcInteraction(current, player, target);
    }
}
