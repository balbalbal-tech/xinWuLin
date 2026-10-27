using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Server-local config bytes are owned once. Bind only after loading the actual save registry,
// before any save directory/profile/token creation. No remote path or source binding is accepted.
internal sealed class NewFieldV3Startup
{
 readonly byte[] bytes;private NewFieldV3Startup(byte[] bytes){this.bytes=bytes;}
 internal static NewFieldV3Startup LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("field_v3_config_absolute_path");
  for(string? q=Path.GetFullPath(path);q is not null;q=Path.GetDirectoryName(q))if((File.Exists(q)||Directory.Exists(q))&&(File.GetAttributes(q)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_v3_config_symlink");
  using var f=File.OpenRead(path);if(f.Length is <1 or >NewFieldV3PolicySet.MaximumBytes)throw new InvalidDataException("field_v3_config_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("field_v3_config_changed");return new(b);
 }
 internal NewFieldV3PolicySet Bind(All31Registry registry)
 {
  // Direct retained bindings classify the source stakes as static/no-attack; no original AI or assigned skill level is inferred.
  var trusted=NewFieldV3PolicySet.RetainedBindings();
  var policy=NewFieldV3PolicySet.Parse(bytes,registry,trusted);if(!policy.Enabled||policy.MapId!=3)throw new InvalidDataException("field_v3_explicit_enabled_map3_policy_required");return policy;
 }
}
