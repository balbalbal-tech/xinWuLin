namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // The separately reviewed NPC owner rechecks current native binding/life/path.
    // Dispatch, not replies or Commit, is the single original facing event.
    partial void Quest283OpenDispatched(string key) => FaceDispatchedNpc(key);
}
