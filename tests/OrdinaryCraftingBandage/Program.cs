using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.Adventure;
static class Program
{
 static void Assert(bool ok,string text){if(!ok)throw new Exception(text);}
 static OrdinaryCraftingState State(int stamina=100,int recipe=1,OrdinaryCraftingPending? pending=null,OrdinaryCraftingReceipt? receipt=null,long revision=1)
 {
  OrdinaryCraftingOffer Offer(int id)=>new(OrdinaryCraftingDefinitions.Recipe(id),pending is null&&stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost,pending is not null?"craft_pending":stamina>=OrdinaryCraftingDefinitions.Recipe(id).StaminaCost?"":"craft_stamina_insufficient");
  var one=Offer(1);var state=new OrdinaryCraftingState(1,1,revision,revision,true,OrdinaryCraftingDefinitions.Policy,2,stamina,100,pending is null?0:OrdinaryCraftingPolicy.RecipeCost(pending.RecipeId),stamina,one.CanStart,one.Code,one.Recipe,pending,receipt,new[]{one,Offer(2)});
  return OrdinaryCraftingDefinitions.Select(state,recipe)!;
 }
 public static void Main(string[] args)
 {
  Assert(OrdinaryCraftingDefinitions.Recipe(1).StaminaCost==2&&OrdinaryCraftingDefinitions.Recipe(2).StaminaCost==10,"exact costs");
  Assert(OrdinaryCraftingDefinitions.Recipe(2) is {OutputGenre:1,OutputDetail:0,OutputParticular:1,DurationMs:3000,SourceMakeTime:54,SourceMakeTimeUnit:"unknown"},"bandage definition");
  Assert(OrdinaryCraftingPolicy.ExpectedStamina(new[]{new StoredCraftReceipt{RecipeId=1,Status="completed"},new StoredCraftReceipt{RecipeId=2,Status="pending"},new StoredCraftReceipt{RecipeId=2,Status="cancelled"}})==88,"mixed receipt stamina ledger");
  var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase};
  foreach(int recipe in new[]{1,2})
  {
   string pendingJson=JsonSerializer.Serialize(new OrdinaryCraftingPending("p",1,3001,recipe),options);
   string receiptJson=JsonSerializer.Serialize(new OrdinaryCraftingReceipt("p","completed","",4,recipe),options);
   Assert(JsonSerializer.Deserialize<OrdinaryCraftingPending>(pendingJson,options)!.RecipeId==recipe,"explicit pending identity");
   Assert(JsonSerializer.Deserialize<OrdinaryCraftingReceipt>(receiptJson,options)!.RecipeId==recipe,"explicit receipt identity");
   var pendingNode=System.Text.Json.Nodes.JsonNode.Parse(pendingJson)!.AsObject();pendingNode.Remove("recipeId");
   var receiptNode=System.Text.Json.Nodes.JsonNode.Parse(receiptJson)!.AsObject();receiptNode.Remove("recipeId");
   bool pendingRejected=false,receiptRejected=false;
   try{JsonSerializer.Deserialize<OrdinaryCraftingPending>(pendingNode.ToJsonString(),options);}catch(JsonException){pendingRejected=true;}
   try{JsonSerializer.Deserialize<OrdinaryCraftingReceipt>(receiptNode.ToJsonString(),options);}catch(JsonException){receiptRejected=true;}
   Assert(pendingRejected&&receiptRejected,"missing wire recipe identity rejected");
  }
  var sourceHashes=new Dictionary<string,string>{["recipe.txt"]="fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812",["usable.txt"]="3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7",["skills_compose.txt"]="9c846c5c9ba6836932f68b96fa81bd8a03a1444d874f92bbf1534bc77d56ea25"};
  foreach(var entry in sourceHashes)
  {
   var bytes=File.ReadAllBytes(Path.Combine(args[0],entry.Key));OrdinaryCraftingCatalog.ValidateSourceBytes(bytes,entry.Value);
   var changed=(byte[])bytes.Clone();changed[0]^=1;bool rejected=false;
   try{OrdinaryCraftingCatalog.ValidateSourceBytes(changed,entry.Value);}catch(InvalidDataException){rejected=true;}
   Assert(rejected,"one changed source byte rejected");
  }
  var s=State(recipe:2);var copy=JsonSerializer.Deserialize<OrdinaryCraftingState>(JsonSerializer.Serialize(s))!;
  Assert(OrdinaryCraftingQueue.Known(copy)&&copy.Offers!.Count==2&&copy.Recipe.Id==2,"serializer identity");
  Assert(!OrdinaryCraftingQueue.Known(s with{PolicyId="new-known-ordinary-recipe1-stamina100-reserved2-3000ms-singleton-v1",PolicyVersion=1}),"old policy closed");
  Assert(!OrdinaryCraftingQueue.Known(s with{Offers=new[]{s.Offers![0],s.Offers[0]}}),"duplicate offer closed");
  var q=new OrdinaryCraftingQueue();Assert(!q.Begin(2,State(9,2),0),"no insufficient bandage");
  Assert(q.Begin(2,s,0)&&q.Submitted("one",s,1),"bandage start");
  q.Observe(State(90,2,new("one",1,3001,2),new("one","pending","",0,2),2),true,true,2);Assert(q.Active&&q.Completed==0,"pending reserved10");
  q.Observe(State(90,2,null,new("one","completed","",1,2),3),true,true,3);Assert(q.Ready&&q.Completed==1,"one saved bandage");
  q.Observe(State(90,2,null,new("one","completed","",1,2),3),true,true,4);Assert(q.Completed==1,"duplicate no increment");
  Assert(q.Submitted("two",State(90,2,null,new("one","completed","",1,2),3),5),"second");
  q.Observe(State(80,2,null,new("two","completed","",2,1),5),true,true,6);Assert(!q.Active&&q.Completed==1,"wrong recipe receipt rejected");
  q.Reset();Assert(q.Begin(2,State(recipe:1),0),"loaf remains");Assert(!q.Submitted("cross",State(recipe:2),1)&&!q.Active,"cross recipe stops intent");
  var player=new StoredAdventurePlayer{OrdinaryCrafting=new()};player.OrdinaryCrafting.Receipts.Add(new(){RecipeId=2,Status="completed",ItemInstanceId=4});
  var item=new StoredAdventureItem{InstanceId=4,Generation=1,Name="绷带",Quantity=1,Genre=1,Detail=0,Particular=1,Weight=0,RequiredLevel=1,EquipmentSlot=0,SourceCatalogSha256=OrdinaryCraftingPolicy.SourceSha256};
  Assert(OrdinaryCraftingService.IsOwnedRecipeProduct(player,item)&&!OrdinaryCraftingService.IsOwnedProduct(player,item),"strict bandage identity; storage loaf-only");
  item.Name="fake";Assert(!OrdinaryCraftingService.IsOwnedRecipeProduct(player,item),"fake product rejected");
  Console.WriteLine("PASS finite recipe/serializer/queue and exact product-identity checks; no Store/Main/Auth/native execution");
 }
}
