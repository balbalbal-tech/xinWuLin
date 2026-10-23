using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared;
internal static class CombatTestCosmeticAliasCases
{
 internal static void Run()
 {
  foreach(var alias in CombatTestEquipmentVisualAliases.Entries)
  {
   var item=new CombatTestItemSnapshot{Genre=alias.Genre,Detail=alias.Detail,Particular=alias.Particular,Name=alias.Name,Quantity=1,AllowedEquipmentSlot=2,WeaponType=alias.Detail,SourceCatalogSha256=alias.SourceSha256};
   var value=CombatTestEquipmentAppearance.Find(item)??throw new Exception("explicit CombatTest alias unavailable");
   if(value.UnityItem!=alias.PresentationType || value.Model!=alias.DonorModel || value.HandType!=alias.DonorHandType || value.Resource!=alias.DonorResource)throw new Exception("alias donor changed");
   if(CombatTestEquipmentAppearance.FindByUnity(alias.PresentationType) is not null)throw new Exception("CombatTest alias leaked into mobile lookup");
   if(!CombatTestEquipmentAppearance.Registered(value) || CombatTestEquipmentAppearance.Registered(value with{Resource="wea_forged"}))throw new Exception("alias registration forgery");
   if(CombatTestEquipmentAppearance.LocomotionItem(value)!=alias.DonorUnityItem || SourceEquippedLocomotion.ThirdClass(CombatTestEquipmentAppearance.LocomotionItem(value))!=alias.DonorThirdClass)throw new Exception("alias locomotion did not consume donor");
   foreach(int body in new[]{0,1,2})if(CombatTestEquipmentAppearance.SupportsCosmeticBody(value,body)!=alias.SupportedBodies.Contains(body))throw new Exception("alias body gate differs");
   if(CombatTestEquipmentAppearance.Find(item with{Name="wrong"}) is not null || CombatTestEquipmentAppearance.Find(item with{SourceCatalogSha256=new string('0',64)}) is not null)throw new Exception("alias snapshot boundary weakened");
   if(!CombatTestEquipmentAppearance.Description(item).StartsWith("NEW 外观测试武器"))throw new Exception("NEW distinction lost");
  }
 }
}
