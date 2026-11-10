using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
public static class NewAll31ClientSourceMatch
{
 public static bool Matches(NewConfiguredEntity e,MonsterRow r)=>e.IsMonster&&e.EntityId==r.EntityId&&e.SourceId==r.SpawnId&&e.ClientMapId==r.MapId&&e.PrototypeId==r.PrototypeId&&e.ModelId==r.ModelId&&e.SourceTable==r.SourceTable&&e.Role==r.Role&&e.SourceMapType==r.SourceMapType&&e.SourceElite==r.SourceCharElite&&e.SourceRace==r.SourceCharRace&&e.Respawn==r.Respawn&&e.Heading==r.Heading&&e.SourceRecordSha256==r.BinarySpawnRowSha256&&e.X==r.X&&e.Y==r.Y&&e.Z==r.Z;
}
