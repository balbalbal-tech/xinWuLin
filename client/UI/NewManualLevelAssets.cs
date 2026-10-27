using System.Security.Cryptography;
namespace Jianxia2.Client.UI;
public static class NewManualLevelAssets
{
 private static readonly (string Path,int Bytes,string Sha256)[] Pins=[
  ("res://assets/ui/source/LegacyManuallevelupForm.json",25910,"28c6ead12cc4d08dcf498391d70a0ae4ba352499a9488b1d68d1a13387b704fc"),
  ("res://assets/ui/source/UI_BG_1_389440ff29.png",209472,"389440ff29add23342494cb3dddca0d53343b608327def6a1c40bb89e4707d89"),
  ("res://assets/ui/source/UI_Button_f88be553bf.png",427602,"f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e"),
  ("res://assets/ui/source/UTM CAFETA_97_04d2424978.ttf",166836,"04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
  ("res://assets/ui/source/simhei_aa4560dd8f.ttf",9753388,"aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
 ];
 public static void Ensure(){foreach(var p in Pins){using var f=Godot.FileAccess.Open(p.Path,Godot.FileAccess.ModeFlags.Read);if(f is null||f.GetLength()!=(ulong)p.Bytes)throw new InvalidDataException("manual_level_source_asset_size:"+p.Path);var b=f.GetBuffer(p.Bytes);if(b.Length!=p.Bytes||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=p.Sha256)throw new InvalidDataException("manual_level_source_asset_hash:"+p.Path);}}
}
