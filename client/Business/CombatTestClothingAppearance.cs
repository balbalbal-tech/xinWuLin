using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Exact full item_prototype (14,802 rows) tuple join, not an icon-name model guess.
// Source-only extraction of the previously supplied worlddb; no runtime DB dependency.
internal sealed record CombatTestClothingBinding(uint UnityItem,uint Model,string Resource,string BaseMesh)
{
    internal string Path=>"res://assets/characters/"+Resource+".gltf";
}
internal static class CombatTestClothingAppearance
{
    internal const string SourceSha256="250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6";
    internal static readonly CombatTestClothingBinding BlueWhale=new(7595,1197,"mod_m1_1030_2","mod_m1_1010_2_mesh");
    internal static CombatTestClothingBinding? Find(CombatTestItemSnapshot? item)=>
        item is {Genre:0,Detail:100,Particular:13,AllowedEquipmentSlot:1,Quantity:1,Name:"蓝鲸皮甲"} &&
        item.SourceCatalogSha256==SourceSha256 ? BlueWhale:null;
}
