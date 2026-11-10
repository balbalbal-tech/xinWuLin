using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
using var records=JsonDocument.Parse(File.ReadAllText(args[0]));
Check(records.RootElement.GetArrayLength()==25,"records25");
foreach(var row in records.RootElement.EnumerateArray())
{
 uint id=row.GetProperty("native").GetProperty("itemTypeID").GetUInt32();var text=row.GetProperty("descriptionText");
 Check(text.GetProperty("stringID").GetUInt64()==((24UL<<32)+id),"source_key_"+id);
 string raw=NewMobileItemDirectory.Prefix+id;var shown=NewConfiguredInventoryItemProjection.FromConfirmedRow(raw,7);
 Check(NewMobileItemDirectory.TryResolve(raw,out var entry)&&entry!.SourcePrototypeAndIconJoinVerified,"verified_join_"+id);
 Check(entry!.Metadata!.OriginalDescription==text.GetProperty("stringCN").GetString(),"metadata_verbatim_"+id);
 Check(shown.OriginalDescription==entry.Metadata.OriginalDescription,"projection_verbatim_"+id);
 Check(shown.RawKey==raw&&shown.Quantity==7&&shown.DisplayName==entry.Metadata.Name&&shown.Icon==entry.Icon,"identity_unchanged_"+id);
}
foreach(string key in new[]{"unknown-key","1009","NEW-mobile-item-v1:01009","NEW-mobile-item-v1:999999","new-mobile-item-v1:1009"})
{
 var unknown=NewConfiguredInventoryItemProjection.FromConfirmedRow(key,3);
 Check(unknown.OriginalDescription is null&&!unknown.HasVerifiedDirectoryEntry&&unknown.DisplayName==key&&unknown.Quantity==3,"unknown_fallback_"+key);
}
foreach(var pair in new[]{("",1),("bad\nkey",1),("x",0),("x",-1),(new string('x',129),1)})
{
 bool rejected=false;try{_=NewConfiguredInventoryItemProjection.FromConfirmedRow(pair.Item1,pair.Item2);}catch(InvalidDataException){rejected=true;}
 Check(rejected,"invalid_confirmed_row_"+checks);
}
Check(NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:34925",1).OriginalDescription!.Contains("[FFFF00]"),"source_colour_marker_preserved_as_text");
Check(NewConfiguredInventoryItemProjection.FromConfirmedRow("NEW-mobile-item-v1:1005",1).OriginalDescription!.Length==39,"longest_actual_description_identity");
Console.WriteLine("INVENTORY_ORIGINAL_DESCRIPTION PURE PASS "+checks);
