using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
static class Program
{
 static void Check(int storage,uint slot,uint type,string name,string position,string category,string action)
 {
  var item=new MobileEquipmentItem(storage,slot,4,5,type,6,6);
  string text=GameUi.MobileEquipmentItemInfo(item,"图标诊断原文");
  foreach(string expected in new[]{name,position,"类别："+category,"当前数量：1（单件）","耐久 / 装备要求：未提供",action,"以服务器确认结果为准","图标诊断原文"})
   if(!text.Contains(expected,StringComparison.Ordinal))throw new Exception(expected);
  if(item.Storage!=storage||item.Slot!=slot||item.TypeId!=type)throw new Exception("mutation");
 }
 public static void Main()
 {
  Check(1,0,1001,"戒刀","背包第 1 格","武器","单击请求装备");
  Check(1,63,2177,"传经法师之禅静杖","背包第 64 格","武器","单击请求装备");
  Check(0,10,1006,"铁枪","已装备 · 武器位","武器","单击请求卸下");
  Check(0,2,7595,"蓝鲸皮甲","已装备 · 护甲位","护甲","单击请求卸下");
  Console.WriteLine("PASS 4 controlled item presentation cases; no Godot scene or server executed");
 }
}
