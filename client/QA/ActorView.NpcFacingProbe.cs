namespace Jianxia2.Client.World;
public partial class ActorView
{
    internal float NpcHeadingForQa => _facing.Rotation.Y;
    internal bool NpcFacingHeldForQa => _npcFacingOwner is not null;
}
