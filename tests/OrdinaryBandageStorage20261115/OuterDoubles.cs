using System;using System.Linq;using System.Collections.Generic;
// Structural containers only. Other item-family branches return false and are not tested.
internal sealed class StoredAdventureItem {public long InstanceId=11;public int Generation=1,Genre=1,Detail=0,Particular=1,Quantity=1,Weight=0,RequiredLevel=1,EquipmentSlot=0;public string Name="绷带",SourceCatalogSha256=OrdinaryCraftingPolicy.SourceSha256;}
internal sealed class StoredAdventurePlayer {public Inventory Inventory=new();public Craft? OrdinaryCrafting=new();public Novice? NoviceHunting=new();public HeadgearUse? HeadgearUse;public City? CityTour;}
internal sealed class Inventory {public Dictionary<long,StoredAdventureItem> Items=[];}
internal sealed class Craft {public List<CraftReceipt> Receipts=[];}
internal sealed class CraftReceipt {public string Status="completed";public int RecipeId=2;public long ItemInstanceId=11,TerminalPlayerRevision=10,TerminalActorRevision=20;}
internal sealed class Novice {public Dictionary<int,Completion> Completions=[];public List<Rabbit> Rabbits=[];}
internal sealed class Completion {public List<StoredAdventureItem> Consumed=[];public long Revision,ItemInstanceId,CompletedAtPlayerRevision;}
internal sealed class Rabbit {public long ItemInstance,PickupRevision;}
internal sealed class HeadgearUse {public long ExpectedPlayerRevision,ExpectedActorRevision;}
internal sealed class City {public Dictionary<int,Completion> Completions=[];}
internal sealed record StorageReceipt(long InstanceId,int ItemGeneration,long ExpectedPlayerRevision,long ExpectedActorRevision);
internal static class StarterStoryCatalog {internal const string SourceSha256="not-this-item-family";}
internal static class OrdinaryCraftingPolicy {internal const string SourceSha256="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812";}
internal static class CityTourPolicy {internal static object? ItemDefinition(StoredAdventureItem i)=>null;internal static bool IsPinnedItem(StoredAdventureItem i,object d)=>false;}
internal static class NovicePolicy {internal static bool IsTail(StoredAdventureItem i)=>false;internal static bool IsHeadgear(StoredAdventureItem i)=>false;}
namespace Headgear {internal static class HeadgearPolicy {internal static bool OwnedCap(StoredAdventurePlayer p,StoredAdventureItem i)=>false;internal static StoredAdventureItem? Consumed(StoredAdventurePlayer p,long id)=>null;}}
