// Explicit unused domain property types only; real player/receipt/initial policy/manifest compiled.
global using System.IO; global using System; global using System.IO; global using System.Linq; global using System.Collections.Generic;
namespace Jianxia2.BusinessHost.ActiveSkills { internal sealed class StoredActiveResources { } }
namespace Jianxia2.BusinessHost.OrdinaryGrowth { internal sealed class StoredOrdinaryGrowth { } }
namespace Jianxia2.BusinessHost.NoviceHunting { internal sealed class StoredNoviceHunting { } }

namespace Jianxia2.BusinessHost.OrdinaryProgression { internal sealed class StoredOrdinaryProgression { } }
namespace Jianxia2.BusinessHost.OrdinaryStorage { internal sealed class StoredOrdinaryStorage { } }
namespace Jianxia2.BusinessHost.Headgear { internal sealed class StoredHeadgearUse { } }
namespace Jianxia2.BusinessHost.Quest283Transactions { internal sealed class StoredQuest283 { } }
namespace Jianxia2.BusinessHost.FactionTravel { internal sealed class StoredFactionTravel { } }
namespace Jianxia2.BusinessHost.CityTour { internal sealed class StoredCityTourAdoption { } }
namespace Jianxia2.BusinessHost.StarterTraining { internal sealed class StoredStarterTraining { } }
namespace Jianxia2.BusinessHost.StarterTown { internal sealed class StoredStarterTown { } }
namespace Jianxia2.BusinessHost.Adventure { internal sealed class StoredMobileTaskFlow {} }
namespace Jianxia2.BusinessHost.CityTour { internal static class FemaleStoryCatalog { internal const string VisualSha256 = "b9a3440a07bde164424718784c1441ea7e74c4af951cfeec99828d7354d876dc"; } }

namespace Jianxia2.BusinessHost {internal sealed class OnlineState {public Dictionary<uint,Adventure.StoredAdventurePlayer> AdventurePlayers{get;set;}=[];public Dictionary<string,Adventure.StoredAdventureCreation> AdventureCreations{get;set;}=[];} internal static class BusinessStore {internal static readonly System.Text.Json.JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow};}}
namespace Jianxia2.BusinessHost.OrdinaryGrowth {internal static class OrdinaryGrowthPolicy {internal static bool RequestValid(string? id)=>throw new NotSupportedException("not part of pure projection scope");}}
namespace Jianxia2.Shared {public record Versioned {public string RequestId{get;init;}="";}}
