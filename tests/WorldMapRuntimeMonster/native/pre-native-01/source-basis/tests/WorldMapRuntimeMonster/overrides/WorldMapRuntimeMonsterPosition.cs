namespace Jianxia2.Client.UI;
// Read-only last confirmed pose, not an action capability or a replacement source point.
public sealed record WorldMapRuntimeMonsterPosition(double X,double Z,long PoseRevision);
