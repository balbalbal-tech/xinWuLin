using Godot;
using System.Security.Cryptography;
using Jianxia2.Client.SkillVisual.Unarmed;
namespace Jianxia2.Client.World;
internal static class NewWorldSourceMotionAssets
{
 public const string WulaiModel="res://assets/characters/monster_10019.gltf";
 public const string UnarmedResource="res://SkillVisual/NewWorldCombat/Source/unarmed-m1.json";
 private static readonly (string Name,int Bytes,string Hash)[] WulaiFiles={("monster_10019.gltf",190395,"2bd09ade9fa181e6cef96ebe289116dc10545b10"),("monster_10019.bin",301512,"29a2408245d1da02d75f1bb3d48f85a4e0403b18"),("textures/8de1104bbce1fa20.png",17560,"aae8d2c894284c75989a7bbc9ca8f125c8d0cd6f")};
 private static readonly (string Name,int Bytes,string Hash)[] HeroFiles={("player_unity_1011.gltf",736301,"e0d45a6df3641526eceddb525e9d51e01da0a9e7"),("player_unity_1011.bin",1460480,"9b1860b5301e1ed6beb0543c1b947c9ea1bd68c3"),("textures/af1faf2ca7b9174e.png",8323,"f804d3eadf55a398c89534fd117cbb0115fbc798"),("textures/4f4ab5e83064641f.png",10499,"56c1da50a75308a422663f7ec08309231f180bff"),("textures/4b84bbe1fba37b93.png",34050,"15c2d3f3e12b9b87cf98da49b2010d3f94ee3b04"),("textures/3ed8a31e4e6956c4.png",23511,"48b0a58e9a37b506fe0391d11ff3a20f54233902")};
 internal static bool ExactHero(Node3D model)=>SourceModelLoader.HasVerifiedLoadedSource(model,UnarmedSourceData.ModelPath,HeroFiles);
 internal static bool ExactWulai(Node3D model)=>SourceModelLoader.HasVerifiedLoadedSource(model,WulaiModel,WulaiFiles);
 internal static UnarmedSourceData LoadUnarmed()
 {
 var bytes=Godot.FileAccess.GetFileAsBytes(UnarmedResource);
 if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!="e571a696d2af0c81300a7b6a783cf36a8062ff69c53e9bfa08666a8f230a2d30")throw new InvalidDataException("new_motion_unarmed_exact_source_mismatch");
 return UnarmedSourceData.Parse(bytes);
 }
}
