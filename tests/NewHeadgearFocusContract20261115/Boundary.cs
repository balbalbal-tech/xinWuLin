global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
global using System.Threading;
global using System.Threading.Tasks;
namespace Jianxia2.Client.World {
internal static class AssetFile { internal static byte[] Read(string root,string path,CancellationToken token)=>throw new InvalidOperationException("UNEXPECTED_ASSET_READ"); }
}
namespace Jianxia2.Client.Business {
internal static class CombatTestMapAssets { internal static string VerifyMap(string root,CancellationToken token)=>throw new InvalidOperationException("UNEXPECTED_MAP_VERIFY"); }
internal static class StationAssets { internal sealed record Result(string MapPath); internal static Result Verify(string root,CancellationToken token)=>throw new InvalidOperationException("UNEXPECTED_STATION_VERIFY"); }
}
