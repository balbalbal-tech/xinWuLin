using Jianxia2.Shared;using Jianxia2.Client.UI;
static class Program {
static void Need(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine("PASS "+n);}
static OrdinaryStorageItem Item(long id,int slot,string name="窝头")=>new(id,1,name,slot,0){Quantity=1};
static void Main(){
var b=Item(9,63);var a=Item(3,4);var w=Item(7,20);var s=new OrdinaryStorageState(1,1,2,3,"policy","token",24,true,[w],[b with{},a with{}]){BagItems=[b,a]};
Need(OrdinaryStorageSearch.Find(s,"").Count==0&&OrdinaryStorageSearch.Find(s,"missing").Count==0,"empty and no match");
var m=OrdinaryStorageSearch.Find(s,"窝头");Need(m.Count==3&&ReferenceEquals(m[0].Item,a)&&ReferenceEquals(m[1].Item,b)&&ReferenceEquals(m[2].Item,w),"actual bag references and real slot order, warehouse after bag");
Need(OrdinaryStorageSearch.Find(s,"#9").Single().Item==b&&OrdinaryStorageSearch.Page(m[1])==1&&OrdinaryStorageSearch.Page(m[2])==0,"exact ID and page");
Need(OrdinaryStorageSearch.Find(s,"#9223372036854775808").Count==0&&OrdinaryStorageSearch.Find(s,"#-1").Count==0,"malformed or overflow ID");
Need(OrdinaryStorageSearch.Find(s with{Depositable=[]},"#9").Count==0&&OrdinaryStorageSearch.Find(s with{Unlocked=false},"窝头").Count==0,"no new admission");
Need(OrdinaryStorageSearch.Find(s with{Stored=[w with{InstanceId=9}]},"#9").Count==0,"cross-location duplicate rejected");
var chosen=OrdinaryStorageSelection.Capture(s,b,true,1,5)!;Need(!chosen.Matches(s with{},1,5)&&!chosen.Matches(s,1,6),"new state and render epoch retire selected result");
}
}
