using Jianxia2.Client.World;
namespace Jianxia2.Client.Business.StaticTransfer;

internal static class StaticTransferAssets
{
    internal static StaticTransferCatalog? Load(string project, int gsMap, int clientMap, CancellationToken stop)
    {
        stop.ThrowIfCancellationRequested();
        // Do not access the Quanzhou catalogue at all on Shaolin/unknown maps.
        if (!StaticTransferCatalog.MatchesMap(gsMap, clientMap)) return null;
        return StaticTransferCatalog.Parse(AssetFile.Read(Path.GetFullPath(project), StaticTransferCatalog.ResourcePath, stop, StaticTransferCatalog.MaxBytes));
    }
}
