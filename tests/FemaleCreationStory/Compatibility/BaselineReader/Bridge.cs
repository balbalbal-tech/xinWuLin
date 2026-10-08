using Jianxia2.Shared;
namespace Jianxia2.Compatibility;

// This assembly compiles the exact byte-pinned original reader unchanged.
public static class PinnedBaselineReader
{
    public static bool TryCatalog(Packet packet, out AdventureCreationCatalog catalog) =>
        Client.Business.AdventureEnvelope.TryCatalog(packet, out catalog);
}
