using System.Globalization;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;

// Display-only query over a confirmed row. Never derives an identity from opaque keys.
public static class NewInventoryLocalQuery
{
 public static bool Matches(string rawKey,int quantity,string query)
 {
  string text=query.Trim();int prefix=text.StartsWith('#')?1:
   text.StartsWith("物品:",StringComparison.Ordinal)||text.StartsWith("物品：",StringComparison.Ordinal)?3:
   text.StartsWith("id:",StringComparison.OrdinalIgnoreCase)?3:0;
  if(prefix==0)return rawKey.Contains(text,StringComparison.OrdinalIgnoreCase)||
   NewConfiguredInventoryItemProjection.FromConfirmedRow(rawKey,quantity).DisplayName.Contains(text,StringComparison.OrdinalIgnoreCase);
  var digits=text.AsSpan(prefix);
  if(digits.Length is <1 or >10)return false;
  foreach(char c in digits)if(c<'0'||c>'9')return false;
  if(!uint.TryParse(digits,NumberStyles.None,CultureInfo.InvariantCulture,out uint id)||id==0)return false;
  return NewMobileItemDirectory.TryResolve(rawKey,out var entry)&&entry is{SourcePrototypeAndIconJoinVerified:true,Metadata:not null}&&entry.ItemTypeId==id;
 }
}
