using System;
using Jianxia2.Shared;
void Check(bool ok,string name){if(!ok)throw new Exception(name);}
var identity=new OrdinaryQuest293Identity("NEW-ordinary-quest293-fresh-v1",1,"aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0");
var warm=new OrdinaryQuest294State{Saved=true,CharacterId=7,Generation=1,Identity=identity};
AdventureWorldState World(string key,bool implemented)=>new(){Npcs=[new(key,"outer selector fixture","npc_10048",new(0,0,0),180,false,implemented)]};
const string h="huo-gong-tou",x="xuan-ming";
Check(!SelectorCuts.Before(h,null,7,1,World(h,true))&&SelectorCuts.After(h,null,7,1,World(h,true)),"cold exact advertised Huogong now eligible for remaining authority checks");
Check(!SelectorCuts.After(x,null,7,1,World(x,true)),"cold Xuanming remains293 path");
Check(SelectorCuts.Before(h,warm,7,1,World(h,true))&&SelectorCuts.After(h,warm,7,1,World(h,true)),"warm Huogong preserved");
Check(SelectorCuts.Before(x,warm,7,1,World(x,true))&&SelectorCuts.After(x,warm,7,1,World(x,true)),"warm Xuanming preserved");
Check(!SelectorCuts.After(h,null,7,1,World(h,false))&&!SelectorCuts.After(h,null,7,1,null),"unadvertised or absent declines");
Check(!SelectorCuts.After("unknown",warm,7,1,World("unknown",true)),"unknown key declines");
Check(!SelectorCuts.After(x,warm with{CharacterId=8},7,1,World(x,true))&&!SelectorCuts.After(x,warm with{Generation=2},7,1,World(x,true)),"foreign cache cannot take Xuanming");
Check(SelectorCuts.After(h,warm with{CharacterId=8},7,1,World(h,true)),"stale cache not used as authority, advertised Huogong still goes through unchanged owner guards");
Console.WriteLine("PASS before/after selector prefix regression; exact advertised Huogong cold read path only; warm and earlier Xuanming route preserved.");
Console.WriteLine("BOUNDARY selector eligibility is NOT a sent request or valid World. Remaining owner/contact/map/nativeReady/session/UI fences are source-identical, not executed. No Main/Host/native run.");
