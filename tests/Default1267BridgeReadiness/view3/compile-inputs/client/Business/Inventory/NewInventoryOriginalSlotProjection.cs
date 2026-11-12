using System.Collections.Generic;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;
// Original metadata only. Never an equip permission, current slot, or action authority.
public static class NewInventoryOriginalSlotProjection
{
 private static readonly IReadOnlyDictionary<uint,uint> Columns=new Dictionary<uint,uint>
 {
  [101001u]=11u,
  [101002u]=11u,
  [101003u]=11u,
  [101004u]=11u,
  [101005u]=11u,
  [101006u]=11u,
  [101007u]=11u,
  [101008u]=11u,
  [101009u]=11u,
  [101010u]=11u,
  [101011u]=11u,
  [101012u]=11u,
  [101013u]=11u,
  [101014u]=11u,
  [101015u]=11u,
  [101016u]=11u,
  [101017u]=11u,
  [101018u]=11u,
  [101019u]=11u,
  [101020u]=11u,
  [101021u]=11u,
  [102000u]=3u,
  [103000u]=5u,
  [104000u]=1u,
  [105000u]=7u,
  [106000u]=13u,
  [107000u]=15u,
  [108000u]=20u,
  [109000u]=22u,
  [110000u]=18u,
  [111000u]=19u,
  [112000u]=21u,
  [113000u]=17u,
  [114000u]=24u,
  [116001u]=14u,
  [116002u]=14u,
  [117000u]=16u,
  [118000u]=23u,
  [119000u]=25u,
  [120001u]=29u,
  [120002u]=30u,
  [120003u]=31u,
  [120004u]=32u,
  [120005u]=33u,
  [122001u]=26u,
  [122002u]=27u,
  [122003u]=28u,
  [123000u]=34u,
  [124000u]=2u,
  [124001u]=4u,
  [124002u]=6u,
  [124003u]=8u,
  [403000u]=12u,
  [403001u]=12u,
  [403003u]=12u,
  [403004u]=12u,
  [403005u]=12u,
 };
 public static string Describe(string? rawKey)
 {
  if(!NewMobileItemDirectory.TryResolve(rawKey,out var item)||item is not {SourcePrototypeAndIconJoinVerified:true,Metadata:{} m})
   return "原版槽位：暂无已核验资料，不推测。";
  uint exact=m.Class*100000u+m.SubClass*1000u+m.ThirdClass;
  if(!Columns.TryGetValue(exact,out uint slot)&&!Columns.TryGetValue(m.Class*100000u+m.SubClass*1000u,out slot))
   Columns.TryGetValue(m.Class*100000u,out slot);
  string? name=slot switch{11u=>"武器",12u=>"副武器",24u=>"坐骑",_=>null};
  return name is not null?$"原版槽位：{name}（仅来源元数据，不代表当前可装备）。":
   slot==0?"原版槽位：此来源分类未映射装备部位；不推断当前使用方式。":
   "原版槽位：已有来源编号，但名称尚未核验，不推测。";
 }
}
