using System;
using System.IO;
// Exact production throw statements with a supplied missing-resource branch.
// No FileAccess, Godot, resource reads, scene or Main execution.
public static class ControlledMissingMapAssets
{
 public static void Throw(string name,string path)
 {
  string resourcePath=path,mapPath=path,nativePath=path,groundPath=path,renderingPath=path;
  switch(name)
  {
   case "asset": throw new FileNotFoundException("Configured-world asset is missing: "+resourcePath,resourcePath);
   case "map": throw new System.IO.FileNotFoundException("Converted map is missing: "+mapPath, mapPath);
   case "navigation": throw new FileNotFoundException("Source-native navigation is missing: "+nativePath,nativePath);
   case "ground": throw new FileNotFoundException("Source ground colliders are missing: "+groundPath,groundPath);
   case "rendering": throw new FileNotFoundException("Unflattened source renderer geometry is missing: "+renderingPath,renderingPath);
   default: throw new ArgumentException("fixture case");
  }
 }
}
