using Jianxia2.Server.GS.Maps;

namespace Jianxia2.Server.GS.MovementProbe;

// 0x6cf854..0x6cf9a7; SHA256 ebba08c1ee7ff23e31a4936af516d0dba1b65f8f60b1eb25f2e255d4b5a55520.
// Restricted internal leaf: called only with normalized, domain-checked coordinates and r9=1.
internal static class Recovered_DynamicBarrier
{
    internal static ProbeResult Query(ProbeTarget target, IReadOnlyMovementTerrain terrain)
    {
        int site = 0x6cf890;
        try
        {
            // 0x6cf890/0x6cf8b5 repeated raw loads collapse under the NEW stable snapshot contract.
            var raw = terrain.ReadStaticCell(target.RegionIndex, target.GridX, target.GridY);
            if (!raw.IsKnown) return Unknown(site, "Static cell +0x170 is unknown.", target);
            // 0x6cf8c1..0x6cf8c5: static nonzero skips BOTH overlays, including shape yields of zero.
            if ((raw.Value & 15) != 0)
                return Source(Recovered_RegionGrid.EvaluateStaticBarrier(raw.Value,
                    target.FixedX >> 10, target.FixedY >> 10), 0x6cf9a5, target);

            site = 0x6cf8ed;
            var first = terrain.ReadOverlay1570(target.RegionIndex, target.GridX, target.GridY);
            if (!first.IsKnown) return Unknown(site, "Overlay +0x1570 is unknown.", target);
            if (first.Value != 0) return Source(5, 0x6cf8f4, target);

            site = 0x6cf91e;
            var second = terrain.ReadOverlay1170(target.RegionIndex, target.GridX, target.GridY);
            if (!second.IsKnown) return Unknown(site, "Overlay +0x1170 is unknown.", target);
            return second.Value != 0 ? Source(4, 0x6cf925, target) : Source(0, 0x6cf92c, target);
        }
        catch (MovementTerrainUnavailableException)
        {
            return Unknown(site, "Terrain provider could not supply a stable observation.", target);
        }
    }

    private static ProbeResult Source(int code, int site, ProbeTarget target)
        => new(ProbeStatus.SourceReturn, code, site, "Source dynamic barrier return.", target);
    private static ProbeResult Unknown(int site, string reason, ProbeTarget target)
        => new(ProbeStatus.Unsupported, null, site, reason, target);
}
