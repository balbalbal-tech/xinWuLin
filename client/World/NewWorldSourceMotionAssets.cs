using Godot;
using Jianxia2.Client.SkillVisual.Unarmed;
namespace Jianxia2.Client.World;
internal static class NewWorldSourceMotionAssets
{
 public const string WulaiModel="res://assets/characters/monster_10019.gltf";
 public const string UnarmedResource="res://SkillVisual/NewWorldCombat/Source/unarmed-m1.json";
 private static readonly (string Name,int Bytes,string Hash)[] WulaiFiles={("monster_10019.gltf",0,""),("monster_10019.bin",0,""),("textures/8de1104bbce1fa20.png",0,"")};
 private static readonly (string Name,int Bytes,string Hash)[] HeroFiles={("player_unity_1011.gltf",0,""),("player_unity_1011.bin",0,""),("textures/af1faf2ca7b9174e.png",0,""),("textures/4f4ab5e83064641f.png",0,""),("textures/4b84bbe1fba37b93.png",0,""),("textures/3ed8a31e4e6956c4.png",0,"")};
 internal static bool ExactHero(Node3D model)=>SourceModelLoader.HasVerifiedLoadedSource(model,UnarmedSourceData.ModelPath,HeroFiles);
 internal static bool ExactWulai(Node3D model)=>SourceModelLoader.HasVerifiedLoadedSource(model,WulaiModel,WulaiFiles);
 internal static UnarmedSourceData LoadUnarmed()
 {
 using var input=Godot.FileAccess.Open(UnarmedResource,Godot.FileAccess.ModeFlags.Read);
 if(input is null||input.GetLength() is <1 or >1_500_000)throw new InvalidDataException("new_motion_unarmed_source_budget");
 var length=input.GetLength();var bytes=input.GetBuffer((long)length);if((ulong)bytes.Length!=length)throw new InvalidDataException("new_motion_unarmed_source_truncated");
 if(bytes.AsSpan().StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
 return UnarmedSourceData.Parse(bytes);
 }
}
