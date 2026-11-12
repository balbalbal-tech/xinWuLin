using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;

// Presentation of an already server-confirmed row only. Never constructs an
// inventory snapshot, grants an item, splits stacks or supplies action rights.
public sealed record NewInventoryItemPresentation(string RawKey,int Quantity,string DisplayName,uint? ItemTypeId,NewMobileItemIcon? Icon,string SourceDescription)
{
 public string? OriginalDescription {get;init;}
 public bool HasVerifiedDirectoryEntry=>ItemTypeId.HasValue&&Icon is not null;
 public string PlainLabel=>$"{DisplayName} × {Quantity}";
}
public static class NewConfiguredInventoryItemProjection
{
 public static NewInventoryItemPresentation FromConfirmedRow(string rawKey,int quantity)
 {
  if(string.IsNullOrEmpty(rawKey)||rawKey.Length>128||rawKey.Any(char.IsControl)||quantity<=0)
   throw new InvalidDataException("inventory_presentation_invalid_confirmed_row");
  if(NewMobileItemDirectory.TryResolve(rawKey,out var entry)&&entry is{SourcePrototypeAndIconJoinVerified:true,Metadata:{} metadata})
   return new(rawKey,quantity,metadata.Name,entry.ItemTypeId,entry.Icon,
    $"来源类型 {entry.ItemTypeId}；源分类 {metadata.Class}/{metadata.SubClass}/{metadata.ThirdClass}；源叠加字段 {metadata.Stack}（不是当前格子数或可操作权限）。库存键：{rawKey}"){OriginalDescription=metadata.OriginalDescription};
  return new(rawKey,quantity,rawKey,null,null,"未映射库存键；只显示服务器确认的原键与数量，不猜名称/图标/装备/用途。");
 }
}
