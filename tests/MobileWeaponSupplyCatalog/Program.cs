using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool pass,string name){if(!pass)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
void Reject(Action action,string name){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
uint limit=MobileWeaponSupplyCatalog.CharacterLimitExclusive;
var bow=MobileWeaponSupplyCatalog.BambooBow;
Check(bow is {Ordinal:1,Type:1008,Genre:0,Detail:4,Particular:108,Name:"竹木弓"},"immutable_first_published_catalog_identity");
Check(MobileWeaponSupplyCatalog.Version==3&&MobileWeaponSupplyCatalog.StorageVersion==1&&MobileWeaponSupplyCatalog.Entries.Count==3,"explicit_wire_three_storage_one");
Check(MobileWeaponSupplyCatalog.FindType(1008)==bow&&MobileWeaponSupplyCatalog.FindOrdinal(1)==bow,"exact_type_ordinal_join");
Check(MobileWeaponSupplyCatalog.FindType(1006) is null&&MobileWeaponSupplyCatalog.FindType(1090) is null,"legacy_spear_and_unadmitted_alias_not_new_rows");
Check(MobileWeaponSupplyCatalog.WireGuid(1,1)==0x71000001&&MobileWeaponSupplyCatalog.WireGuid(limit-1,1)==0x71ffffff,"first_and_last_valid_owner");
Reject(()=>MobileWeaponSupplyCatalog.WireGuid(0,1),"zero_owner_rejected");
Reject(()=>MobileWeaponSupplyCatalog.WireGuid(limit,1),"first_invalid_owner_rejected_without_wrap");
Reject(()=>MobileWeaponSupplyCatalog.WireGuid(uint.MaxValue,1),"maximum_uint_owner_rejected_without_truncation");
foreach(int ordinal in new[]{0,4,15,16,-1})Reject(()=>MobileWeaponSupplyCatalog.WireGuid(1,ordinal),"unpublished_ordinal_"+ordinal);
foreach(int ordinal in new[]{0,16,-1,int.MaxValue})Reject(()=>MobileWeaponSupplyCatalog.ComposeGuid(1,ordinal),"partition_domain_"+ordinal);
foreach(int ordinal in Enumerable.Range(1,15))
foreach(uint id in new[]{1u,2u,limit-2,limit-1})
{
    uint value=MobileWeaponSupplyCatalog.ComposeGuid(id,ordinal);
    Check(value is >=0x71000001 and <=0x7fffffff&&(value&0xffffffu)==id&&((value>>24)&15u)==ordinal,"injective_partition_"+ordinal+"_"+id);
}
Check(checked((limit-1)*6)==0x05fffffa&&checked(0x40000000u|limit-1)==0x40ffffff&&checked(0x80000000u|limit-1)==0x80ffffff&&checked(0xc0000000u|limit-1)==0xc0ffffff,"published_family_maxima_disjoint_from_catalog");
MobileWeaponSupplyCatalog.RequireCharacterDomain([],1);MobileWeaponSupplyCatalog.RequireCharacterDomain([1,limit-1],limit);Check(true,"valid_whole_save_domain");
Reject(()=>MobileWeaponSupplyCatalog.RequireCharacterDomain([limit],limit),"out_of_domain_persisted_owner");
Reject(()=>MobileWeaponSupplyCatalog.RequireCharacterDomain([1],limit+1),"out_of_domain_next_character");
Reject(()=>MobileWeaponSupplyCatalog.RequireCharacterDomain([0],2),"zero_persisted_owner");
Reject(()=>MobileWeaponSupplyCatalog.RequireCharacterDomain([2],2),"owner_not_below_next");
var all=new[]{new MobileWeaponWireIdentity(1,1),new(0x40000001,0x40000001),new(0x71000001,0x71000001),new(0x80000001,0x80000001),new(0xc0000001,0xc0000001)};
MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(all);Check(true,"actual_global_families_unique");
foreach(var id in all)
{
    Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(all.Append(new(id.Guid,0x12345678))),"guid_collision_"+id.Guid);
    Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(all.Append(new(0x12345678,id.Serial))),"serial_collision_"+id.Serial);
    Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(all.Prepend(new(id.Guid,0x12345678))),"reverse_guid_collision_"+id.Guid);
    Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(all.Prepend(new(0x12345678,id.Serial))),"reverse_serial_collision_"+id.Serial);
}
Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers([new(0,1)]),"zero_guid");
Reject(()=>MobileWeaponSupplyCatalog.RequireUniqueIdentifiers([new(1,0)]),"zero_serial");
Check(!MobileWeaponSupplyLaunchOptions.Parse([],false),"independent_flag_default_false");
Check(!MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag,"false"],false),"explicit_false_without_parent");
Check(MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag,"true"],true),"explicit_flag_parent_pair");
Reject(()=>MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag,"true"],false),"parent_capability_required");
foreach(string value in new[]{"True","1","yes",""})Reject(()=>MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag,value],true),"strict_boolean_"+value);
Reject(()=>MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag],true),"missing_boolean");
Reject(()=>MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag,"true",MobileWeaponSupplyLaunchOptions.Flag,"true"],true),"duplicate_flag");
Reject(()=>MobileWeaponSupplyLaunchOptions.Parse([MobileWeaponSupplyLaunchOptions.Flag+"-unknown","true"],true),"unknown_prefixed_flag");
Console.WriteLine($"PASS {checks} bounded-catalog pure checks; no inventory issuance, protocol or runtime integration claim.");
