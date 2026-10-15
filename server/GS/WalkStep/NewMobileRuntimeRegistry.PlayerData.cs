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
        // A staged wrapper owns no capability until CommitReplacement. Child
        // references and bytes are shared, never copied or reconstructed.
        internal Player(Player previous):this(previous,true){CommitReplacement(previous);}
        internal Player(Player previous,bool prepareOnly)
        {
            previous.Live();
            legacyIndex=previous.legacyIndex;Address=previous.Address;
            ownedSlot=previous.ownedSlot!;data=previous.data!;
            bytes=previous.bytes;known=previous.known;
            dataLease=ownedSlot.PrepareReplacement(previous,this);
        }
        internal void ValidateReplacement(Player previous,bool requireUnbound)
        {
            previous.Live();
            if(retired||ownedSlot is null||dataLease is null||!ReferenceEquals(ownedSlot,previous.ownedSlot)||
               !ReferenceEquals(data,previous.data)||(requireUnbound&&previous.ConnectionRegistration is not null))
                throw new InvalidOperationException("Exact source Player replacement required");
            ownedSlot.ValidateReplacement(previous,this,dataLease);
        }
        internal void CommitReplacement(Player previous)
        {
            ValidateReplacement(previous,true);
            ownedSlot!.Replace(previous,this,dataLease!);
            previous.retired=true;previous.taskReadBridge=null;
            // All old wrapper and child capabilities are now revoked. The new
            // wrapper has no connection or task callback until Host binds it.
        }
    }
}
