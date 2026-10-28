using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Server-local config bytes are owned once. Bind only after loading the actual save registry,
// before any save directory/profile/token creation. No remote path or source binding is accepted.
internal sealed class NewMapScopedFieldStartup
{
 readonly byte[] bytes;private NewMapScopedFieldStartup(byte[] bytes){this.bytes=bytes;}
 internal static NewMapScopedFieldStartup LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("field_map_scoped_config_absolute_path");
  for(string? q=Path.GetFullPath(path);q is not null;q=Path.GetDirectoryName(q))if((File.Exists(q)||Directory.Exists(q))&&(File.GetAttributes(q)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_map_scoped_config_symlink");
  using var f=File.OpenRead(path);if(f.Length is <1 or >NewMapScopedFieldPolicyBundle.MaximumBytes)throw new InvalidDataException("field_map_scoped_config_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("field_map_scoped_config_changed");return new(b);
 }
 internal NewMapScopedFieldPolicyBundle Bind(All31Registry registry)
 {
  var bundle=NewMapScopedFieldPolicyBundle.Parse(bytes,registry);
  if(!bundle.Enabled)throw new InvalidDataException("field_map_bundle_explicit_enabled_required");return bundle;
 }
}
