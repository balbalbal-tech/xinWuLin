global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
// Explicit DATA-ONLY outer boundary for the production HP merge helper and the
// two real receipt models. Not creation/item authentication or a root validator.
namespace Jianxia2.BusinessHost.Adventure {
 internal static class AdventureInitialPolicy { internal const int InitialHp=100; }
 internal sealed class StoredAdventurePlayer {
  public long Revision {get;set;} public int Hp {get;set;} public int MaxHp {get;set;}
  public OrdinarySparring.StoredOrdinarySparring? OrdinarySparring {get;set;}
  public OrdinaryBandageUse.StoredBandageUses? BandageUses {get;set;}
 }
 internal sealed record AdventurePosition(int Map,float X,float Y,float Z);
 internal sealed class StoredAdventureItem { }
}
namespace Jianxia2.BusinessScripts { internal sealed class LearningActor { public long Revision {get;set;} } }
