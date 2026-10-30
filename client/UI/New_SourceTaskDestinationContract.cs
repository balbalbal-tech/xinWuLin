namespace Jianxia2.Client.UI;

// Optional NEW ordinary-movement intent. The renderer never supplies coordinates,
// a fake NPC, a server capability, or a completion/Visit assertion.
// Main must re-admit the exact current row/owner and derive its target from its
// currently owned Guide source binding. An admitted request synchronously makes
// CanGoToLocation false until its movement intent is terminal or retired.
public interface INewSourceTaskDestinationAdapter
{
    bool CanGoToLocation(NewSourceTaskTrackerSnapshot row);
    void RequestGoToLocation(NewSourceTaskTrackerSnapshot row);
}
