using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Server-local config bytes are owned once. Bind only after loading the actual save registry,
// before any save directory/profile/token creation. No remote path or source binding is accepted.
internal sealed class NewFieldPrototypeStartup
{
 readonly byte[] bytes;private NewFieldPrototypeStartup(byte[] bytes){this.bytes=bytes;}
 internal static NewFieldPrototypeStartup LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path))throw new InvalidDataException("field_v2_config_absolute_path");
  for(string? q=Path.GetFullPath(path);q is not null;q=Path.GetDirectoryName(q))if((File.Exists(q)||Directory.Exists(q))&&(File.GetAttributes(q)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("field_v2_config_symlink");
  using var f=File.OpenRead(path);if(f.Length is <1 or >NewFieldPrototypePolicySet.MaximumBytes)throw new InvalidDataException("field_v2_config_budget");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("field_v2_config_changed");return new(b);
 }
 internal NewFieldPrototypePolicySet Bind(All31Registry registry)
 {
  // Retained original tables prove presentation relationships, NOT Monster skill ownership/level
  // or original damage/AI.1184 original act280 closure is absent: explicit NEW Wulai fallback.
  var trusted=new NewFieldSourceBinding[]{new(1183,4058,"monster_10019",11971,11989,"act","act_274",true),new(1184,4050,"monster_10011",11971,11989,"act","act_280",false)};
  var policy=NewFieldPrototypePolicySet.Parse(bytes,registry,trusted);if(!policy.Enabled||policy.MapId!=3)throw new InvalidDataException("field_v2_explicit_enabled_map3_policy_required");return policy;
 }
}
