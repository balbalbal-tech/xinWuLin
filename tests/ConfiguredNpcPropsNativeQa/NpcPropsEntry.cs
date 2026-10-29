using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
public partial class NpcPropsEntry : Node
{
 static object ReadLoadedEvidence(Assembly assembly)
 {
  var name=assembly.GetName();string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+name.Name+".dll");
  using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();var def=md.GetAssemblyDefinition();var diskMvid=md.GetGuid(md.GetModuleDefinition().Mvid);
  if(md.GetString(def.Name)!=name.Name||def.Version!=name.Version||diskMvid!=assembly.ManifestModule.ModuleVersionId)throw new InvalidDataException("actual_loaded_disk_PE_identity_mismatch");
  using var pins=JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assembly-pins.json"));var pin=pins.RootElement.EnumerateArray().Single(p=>p.GetProperty("name").GetString()==name.Name);
  string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();if(hash!=pin.GetProperty("sha256").GetString())throw new InvalidDataException("actual_product_assembly_mismatch");
  return new{name=name.Name,loadedLocation=assembly.Location,diskPath=path,sha256=hash,mvid=diskMvid.ToString(),version=def.Version.ToString()};
 }

 public override void _Ready()
 {
  try
  {
   GD.Print("NPC_PROPS_ASSEMBLIES "+JsonSerializer.Serialize(new[]{ReadLoadedEvidence(typeof(ActorView).Assembly),ReadLoadedEvidence(typeof(NativeModelState).Assembly)}));
   int checks=NpcPropsOwnerProbe.Run(this);
   GD.Print(JsonSerializer.Serialize(new{status="PASS_NPC_PROPS_OWNER_ONLY",checks}));GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}
  finally{SourceModelLoader.Clear();}
 }
}
