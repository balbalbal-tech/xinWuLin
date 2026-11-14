using Jianxia2.Shared;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
static class Program
{
 static OrdinaryCraftingState Known()=>new(1,1,4,5,true,OrdinaryCraftingQueue.Policy,1,98,100,0,98,true,"",new(1,"窝头",1,"家传技艺",1,1,2,0,3000,54,"unknown",1,1,1,0,999),null,null);
 static void Hidden(OrdinaryCraftingState? s,bool busy,bool fresh)
 {if(GameUi.OrdinaryCraftingRecipeInfo(s,busy,fresh)!="配方详情待确认；不显示旧配方数值。")throw new Exception("stale detail");}
 public static void Main()
 {
  var s=Known();var text=GameUi.OrdinaryCraftingRecipeInfo(s,false,true);
  foreach(string expected in new[]{"已确认配方：窝头 · 家传技艺","已学等级 1 / 配方要求 1","每件消耗精力 2 · 经验增加 0","3000 毫秒（NEW规则）","MakeTime 54：单位未知","重量 0 · 原表最大叠加 999","不合并堆叠","材料明细未随当前合同提供"})
   if(!text.Contains(expected,StringComparison.Ordinal))throw new Exception(expected);
  Hidden(s,true,true);Hidden(s,false,false);Hidden(null,false,true);
  Hidden(s with {Recipe=s.Recipe with {OutputMaximumStack=998}},false,true);
  Hidden(s with {PolicyId="unknown"},false,true);
  Console.WriteLine("PASS 6 controlled recipe presentation cases; no native/server execution");
 }
}
