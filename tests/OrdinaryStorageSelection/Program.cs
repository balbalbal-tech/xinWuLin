using Jianxia2.Shared;using Jianxia2.Client.UI;
static class Program {
static void Need(bool ok,string n){if(!ok)throw new Exception(n);}
static OrdinaryStorageItem Item(long id,int slot)=>new(id,1,"窝头",slot,0){Genre=1,Detail=1,Particular=1,Quantity=1,SourceCatalogSha256="source"};
static OrdinaryStorageState State(OrdinaryStorageItem bag,OrdinaryStorageItem stored)=>new(1,1,2,3,"policy","token",24,true,new[]{stored},new[]{bag with{}}){BagItems=new[]{bag}};
static void Main(){
var bag=Item(10,63);var stored=Item(20,23);var state=State(bag,stored);
var dep=OrdinaryStorageSelection.Capture(state,bag,true,1,2);Need(dep is not null&&dep.Matches(state,1,2),"deposit whitelist equal distinct DTO");
Need(OrdinaryStorageSelection.Capture(state,stored,false,1,2) is not null,"withdraw existing");
Need(!dep!.Matches(state with{},1,2)&&!dep.Matches(state,0,2)&&!dep.Matches(state,1,3),"new context page epoch retire");
Need(OrdinaryStorageSelection.Capture(state,bag with{},true,1,2) is null,"old equal item not actual bag instance");
Need(OrdinaryStorageSelection.Capture(state with{Depositable=Array.Empty<OrdinaryStorageItem>()},bag,true,1,2) is null,"unsupported remains blocked");
var stack=bag with{Quantity=2};Need(OrdinaryStorageSelection.Capture(State(stack,stored),stack,true,1,2) is null,"no stacking");
var overflow=stored with{Slot=24};Need(OrdinaryStorageSelection.Capture(State(bag,overflow),overflow,false,1,2) is null,"no capacity expansion");
Need(OrdinaryStorageSelection.Capture(state with{BagItems=new[]{bag,bag with{Slot=62}}},bag,true,1,2) is null,"ambiguous instance");
Need(OrdinaryStorageSelection.Capture(state with{BagItems=new[]{bag,bag with{InstanceId=11}}},bag,true,1,2) is null,"ambiguous slot");
Need(state.BagItems[0]==bag&&state.Stored[0]==stored,"pure preview no transfer");
Console.WriteLine("PASS: exact current selection, deposit/withdraw, page/epoch/context invalidation, no stacking/capacity/ambiguous item");}}
