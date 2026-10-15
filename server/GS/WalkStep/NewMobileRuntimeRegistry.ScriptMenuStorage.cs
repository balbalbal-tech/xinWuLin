namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private void ConstructScriptMenuStorage()
        {
            Live();
            // The same-slot owner was constructed once, not once per wrapper.
            // Claim applies only the native saved-record reset before this view.
            Mark(Recovered_PlayerScriptMenuStorage.PlayerOffset,Recovered_PlayerScriptMenuStorage.KnownPrefixBytes,true);
            Mark(Recovered_PlayerScriptMenuStorage.PlayerOffset+Recovered_PlayerScriptMenuStorage.OwnerOffset,8,true);
        }
        private bool TryReadScriptMenuByte(int offset,out byte value)
        {
            Live();
            return ownedSlot!.ScriptMenu.TryReadByte(offset,out value);
        }
    }
}
