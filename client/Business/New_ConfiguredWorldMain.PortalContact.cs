using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // Proximity alone is insufficient across a native-navigation corner or gap.
    // Keep the existing conservative client radius; the Host still authorizes travel.
    private bool PortalContactReady(NewConfiguredPortal portal)
    {
        if(position is null||map is null||position.MapEpoch!=mountedEpoch||portal.SourceClientMapId!=position.ClientMapId)return false;
        double dx=position.X-portal.X,dz=position.Z-portal.Z;
        return dx*dx+dz*dz<=1.8*1.8&&map.HasConfiguredPortalContactSegment(position.X,position.Z,portal.X,portal.Z);
    }
}
