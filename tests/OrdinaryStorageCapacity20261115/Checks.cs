using System;using System.Linq;using System.Collections.Generic;using Jianxia2.Shared;using Jianxia2.Client.UI;
internal static class Checks {
static void Require(bool x,string c){if(!x)throw new Exception(c);}
static OrdinaryStorageItem Item(int slot,int quantity=1)=>new(slot+1,1,"绷带",slot,0){Genre=1,Detail=0,Particular=1,Quantity=quantity,SourceCatalogSha256=new string('a',64)};
static OrdinaryStorageState State(IReadOnlyList<OrdinaryStorageItem> items)=>new(1,1,1,1,"new-ordinary-storage279-24-singleton-v1",new string('b',32),24,true,[],[]){BagItems=items};
static void Main(){
Require(OrdinaryStorageCapacityText.Header(null,false,true).Contains("待确认"),"null unknown");
var empty=State([]);Require(OrdinaryStorageCapacityText.Header(empty,false,true).Contains("行囊空64/64"),"empty bag");
var stacked=State([Item(63,9)]);Require(OrdinaryStorageCapacityText.Header(stacked,false,true).Contains("行囊空63/64"),"one occupied slot despite quantity9");
Require(OrdinaryStorageCapacityText.Header(State([Item(2),Item(2)]),false,true).Contains("待确认"),"duplicate position unknown");
Require(OrdinaryStorageCapacityText.Header(State(Enumerable.Range(0,64).Select(i=>Item(i)).ToArray()),false,true).Contains("行囊空0/64"),"full bag");
Require(OrdinaryStorageCapacityText.Header(empty,true,true).StartsWith("上次记录"),"busy historic");
Require(OrdinaryStorageCapacityText.Header(empty,false,false).StartsWith("上次记录"),"stale historic");
Require(OrdinaryStorageCapacityText.Header(empty with{Stored=Enumerable.Range(0,24).Select(i=>Item(i)).ToArray()},false,true).Contains("箱内24/24"),"full store");
Console.WriteLine("PASS readonly slot-count summaries; no UI/Store execution");}}
