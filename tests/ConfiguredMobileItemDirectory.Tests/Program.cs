using System;
using System.Linq;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks++;}
Check(NewMobileItemDirectory.Entries.Count==25,"declared25");
Check(NewMobileItemDirectory.Entries.Values.Count(x=>x.SourcePrototypeAndIconJoinVerified&&x.Metadata is not null)==25,"full_source_join25");
foreach(var row in NewMobileItemDirectory.Entries)
 Check(NewMobileItemDirectory.TryResolve(NewMobileItemDirectory.Prefix+row.Key,out var value)&&ReferenceEquals(row.Value,value),"canonical_"+row.Key);
Check(NewMobileItemDirectory.Entries[31509].Metadata is {Name:"兔尾",Stack:999,Class:3,SubClass:3,ThirdClass:0}&&NewMobileItemDirectory.Entries[31509].SourcePrototypeAndIconJoinVerified,"rabbit_tail_original_metadata");
Check(NewMobileItemDirectory.Entries[34546].Metadata is {Name:"窝头",Stack:999,Class:4,SubClass:0,ThirdClass:5}&&NewMobileItemDirectory.Entries[34546].SourcePrototypeAndIconJoinVerified,"cornbread_original_metadata");
foreach(string? key in new string?[]{null,"","1001","0/3/53","new-mobile-item-v1:1001","NEW-mobile-item-v1:01001","NEW-mobile-item-v1:+1001","NEW-mobile-item-v1: 1001","NEW-mobile-item-v1:1001 ","NEW-mobile-item-v1:１００１","NEW-mobile-item-v1:4294967296","NEW-mobile-item-v1:0","NEW-mobile-item-v1:100000","NEW-mobile-item-v1:1001/../../x"})
 Check(!NewMobileItemDirectory.TryResolve(key,out var denied)&&denied is null,"noncanonical_or_unknown_"+checks);
Check(NewMobileItemDirectory.Entries[1011].ItemTypeId!=NewMobileItemDirectory.Entries[1084].ItemTypeId,"variants_not_collapsed_by_gs_key");
if(checks!=44)throw new InvalidOperationException("expected44");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_READONLY_DIRECTORY_PURE_NOT_INVENTORY_OR_HOST",checks}));
