using System;
using System.Collections.Generic;
using System.Globalization;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;
// Original prototype evidence only; never use/equip eligibility or actor state.
public sealed record NewOriginalItemRequirements(uint Level,uint Gender,uint Sect,uint Career,uint SizeId,uint QuestId);
public static class NewInventoryOriginalRequirementsProjection
{
 private static readonly IReadOnlyDictionary<uint,NewOriginalItemRequirements> Rows=new Dictionary<uint,NewOriginalItemRequirements>
 {
  [1001u]=new(1u,0u,0u,0u,0u,0u),
  [1002u]=new(1u,0u,0u,0u,0u,0u),
  [1003u]=new(1u,0u,0u,0u,0u,0u),
  [1004u]=new(1u,0u,0u,2097152u,0u,0u),
  [1005u]=new(1u,0u,0u,0u,0u,0u),
  [1006u]=new(1u,0u,0u,0u,0u,0u),
  [1007u]=new(1u,0u,0u,0u,0u,0u),
  [1008u]=new(1u,0u,0u,0u,0u,0u),
  [1009u]=new(1u,0u,0u,0u,0u,0u),
  [1010u]=new(1u,0u,0u,0u,0u,0u),
  [1011u]=new(1u,0u,0u,0u,0u,0u),
  [1012u]=new(1u,0u,0u,0u,0u,0u),
  [1013u]=new(1u,0u,0u,0u,0u,0u),
  [1014u]=new(1u,0u,0u,4194304u,0u,0u),
  [1015u]=new(1u,0u,0u,0u,0u,0u),
  [1084u]=new(1u,0u,0u,0u,0u,0u),
  [21001u]=new(1u,0u,0u,0u,0u,0u),
  [31509u]=new(0u,0u,0u,0u,0u,0u),
  [31570u]=new(0u,0u,0u,0u,0u,0u),
  [31827u]=new(0u,0u,0u,0u,0u,0u),
  [32056u]=new(0u,0u,0u,0u,0u,0u),
  [34546u]=new(0u,0u,0u,0u,0u,0u),
  [34801u]=new(0u,0u,0u,0u,0u,0u),
  [34901u]=new(0u,0u,0u,4194304u,0u,0u),
  [34925u]=new(0u,0u,0u,8192u,0u,0u),
 };
 private static readonly string[] Careers={"None","shaolinsujia","shaolinchanzong","shaolinwuzong","yangmenqiangqi","yangmengongqi","wudangdaojia","wudangsujia","wuduxiexia","wudugushi","emeifojia","emeisujia","kunluntianshi","kunlunjianzun","gaibangjingyi","gaibangwuyi","mingjiaoshengzhan","mingjiaozhenbing","mingjiaoxueren","tangmen","tangmenrenxia","cuiyanwuxian","cuiyanlingnv"};
 public static NewOriginalItemRequirements? Resolve(string? key)=>NewMobileItemDirectory.TryResolve(key,out var item)&&item is{SourcePrototypeAndIconJoinVerified:true,Metadata:not null}&&Rows.TryGetValue(item.ItemTypeId,out var row)?row:null;
 public static string SourceCareer(uint value)
 {
  if(value==0)return "职业字段未设（不表示当前无限制）";
  var names=new List<string>();for(int bit=0;bit<32;bit++)if((value&(1u<<bit))!=0)names.Add($"位{bit}="+(bit>0&&bit<Careers.Length?Careers[bit]:"未核验枚举"));
  return "职业原编码"+value.ToString(CultureInfo.InvariantCulture)+"；原使用检查按位："+string.Join("、",names);
 }
 public static string Describe(string? key)
 {
  var r=Resolve(key);if(r is null)return "原版要求资料：暂无已核验来源。";
  string level=r.Level==0?"等级字段未设":"等级字段"+r.Level.ToString(CultureInfo.InvariantCulture);
  return "原版要求资料："+level+"；"+SourceCareer(r.Career)+"。仅原型元数据，不判断当前使用或装备资格。";
 }
}
