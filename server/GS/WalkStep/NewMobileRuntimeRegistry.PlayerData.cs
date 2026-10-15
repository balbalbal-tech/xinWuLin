using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Actual child objects belong to the persistent data allocation. Scope-bound
    // task callbacks and the connection registration remain on its live wrapper.
    private sealed class PlayerData
    {
        internal int KnownByteCount;
        internal Recovered_PlayerTaskStorage? TaskStorage;
        internal Recovered_DualSentinelList? LocalEvents;
        internal Recovered_KNode? SaveEventNode;
        internal int[]? MissionCells;
        internal byte[]? EventSwitches;
        internal INewPlayerEventSwitchDefinitions? EventDefinitions;
        internal NewPlayerEventSwitchDefinition[]? EventDefinitionSnapshot;
        internal bool CheckerConstructed,CheckerOwnerBound,SaveOwnerBound,TaskOwnerBound;
    }
    private sealed partial class Player
    {
        // Bounded owner-core view replacement only. No Registry/Host API calls
        // this constructor and it does not migrate root or region membership.
        private Player(Player previous)
        {
            previous.Live();
            if(previous.ConnectionRegistration is not null)
                throw new InvalidOperationException("NEW Player connection must be retired before detaching data");
            legacyIndex=previous.legacyIndex;Address=previous.Address;
            ownedSlot=previous.ownedSlot!;data=previous.data!;
            previous.retired=true; // old child views lose authority before any handoff
            previous.taskReadBridge=null; // never retain a previous scope callback
            ownedSlot.Detach(previous);
            dataLease=ownedSlot.Attach(this);
            bytes=dataLease.Bytes(this);known=dataLease.Known(this);
            // No constructors, checker reset, save-frame binding or known resets.
        }
    }

}
