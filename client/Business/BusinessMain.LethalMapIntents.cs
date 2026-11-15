using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Called only after the lethal controller validates and accepts this exact current-owner death state.
    // Pure local retirement: no UI callback, no Stop, no mutation/pending or movement authority removal.
    private void RetireLethalMapIntents(OrdinaryLethalTrainingState death)
    {
        if (!_authenticated || _leaving || !_inAdventure || death.PlayerHp != 0 || death.LifeSequence != 1 ||
            death.DeathId.Length == 0 || death.EncounterId.Length == 0 || !death.Saved ||
            death.CharacterId != _selected || _cachedBusinessState is not {} actor || actor.CharacterId != death.CharacterId ||
            actor.Generation != death.Generation || actor.Revision > death.ActorRevision ||
            _adventureMovement is not {} movement || movement.CharacterId != death.CharacterId ||
            movement.CharacterGeneration != death.Generation || movement.Session != death.MovementSession ||
            movement.GsMap != death.GsMap || movement.PositionRevision > death.PositionRevision) return;
        _adventureClick.Cancel();
        _starterNpcClick.Cancel();
        _starterPressedNpc = "";
        _npcApproach = null;
        CancelStaticTransferSelection();
    }
}
