using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        // Source 4cb40b -> 4cb41b copies the exact newly paired NPC's +8.
        // NEW admission uses its already validated shared-pool root and keeps
        // the existing NEW runtime UID allocator, not the persisted character ID.
        internal void BindPairedNpcIdentity(Recovered_NpcFreshConstruction root)
        {
            ArgumentNullException.ThrowIfNull(root);Live();
            if(known![8] || known[0x178])
                throw new InvalidOperationException("NEW paired NPC identity must bind once before association.");
            uint identity=root.CurrentIdentityAt08;
            if(identity==0)throw new InvalidOperationException("NEW admitted paired NPC identity is unavailable.");
            Put32(8,identity);
        }
        // Source cleanup 4dbadd -> 4d4878(P,0). Lease revocation still follows;
        // callers never gain a readable zero-valued retired Player.
        private void ResetPairedNpcIdentity()=>Put32(8,0);
    }
}
