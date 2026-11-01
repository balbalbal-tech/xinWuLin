using Godot;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
namespace Jianxia2.Client.World;

// Exact immutable source-derived1009 closure. No arbitrary path, substitute art or gameplay side effect.
internal static class NewTrainingWeaponModel
{
 internal const string Resource="res://assets/characters/wea_stick_4.gltf";
 internal const string Texture="textures/81421336a796c008.png";
 internal static readonly (string Name,int Bytes,string Sha)[] Files=[
  ("wea_stick_4.gltf",3050,"e907543b45ad741edc719b77eca72a976020999beac7bd04b3c8f4813144b5c8"),
  ("wea_stick_4.bin",2408,"e7eb5c2469828f7d07bf4bcf201d914b5390f25452674116b4aa1a1555cf2019"),
  (Texture,20798,"81421336a796c0082ef313e0e87b51cfdf8e4978115b5ff074249d27d37a0b44")];
 internal static Node3D Create()
 {
  string directory=ProjectSettings.GlobalizePath("res://assets/characters");
  // Read once, validate exactly those bytes, and import those same bytes (not a shared cache or a second IO).
  var bytes=Files.Select(f=>{var b=AssetFile.Read(directory,f.Name,CancellationToken.None,1024*1024);if(b.Length!=f.Bytes||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=f.Sha)throw new InvalidDataException("training_weapon_source_pin:"+f.Name);return b;}).ToArray();
  var root=JsonNode.Parse(bytes[0])!.AsObject();
  root["buffers"]![0]!["uri"]="data:application/octet-stream;base64,"+Convert.ToBase64String(bytes[1]);
  root["images"]![0]!["uri"]="data:image/png;base64,"+Convert.ToBase64String(bytes[2]);
  using var document=new GltfDocument();using var state=new GltfState();
  var result=document.AppendFromBuffer(Encoding.UTF8.GetBytes(root.ToJsonString()),"",state);
  if(result!=Error.Ok)throw new InvalidDataException("training_weapon_gltf_import:"+result);
  var model=document.GenerateScene(state,30,false,false) as Node3D??throw new InvalidDataException("training_weapon_scene");
  model.SetMeta("new_training_weapon_source_model",4226);model.SetMeta("new_training_weapon_source_item",1009);model.SetMeta("new_training_weapon_texture_sha256",Files[2].Sha);
  return model;
 }
}
