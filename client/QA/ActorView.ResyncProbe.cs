namespace Jianxia2.Client.World;
public partial class ActorView
{
 internal int ResyncMotionOwnersForQa()=>(_snapshotMotion is null?0:1)+(_predictedMotion is null?0:1);
}
