namespace Jianxia2.Shared;
// Explicit launch support only. Neither client preference nor this parser grants an item or account access.
public static class ConfiguredWeaponCombatLaunch
{
 public const string ServerFlag="--configured-equipment-combat-admission";
 public const string ClientFlag="--configured-equipment-combat";
 private static string? Value(string[] args,string flag)
 {
  var matches=args.Where(a=>a.StartsWith(flag,StringComparison.Ordinal)).ToArray();
  if(matches.Length==0)return null;
  if(matches.Length!=1||matches[0]!=flag)throw new InvalidDataException("configured_combat_launch_duplicate_or_invalid_flag");
  int at=Array.IndexOf(args,flag);
  if(at+1>=args.Length||string.IsNullOrWhiteSpace(args[at+1])||args[at+1].StartsWith("--",StringComparison.Ordinal))throw new InvalidDataException("configured_combat_launch_value_required");
  return args[at+1];
 }
 public static string? ServerAdmission(string[] args,bool rootProfile)
 {
  string? path=Value(args,ServerFlag);if(path is null)return null;
  if(!rootProfile||!Path.IsPathFullyQualified(path)||args.Any(a=>a.StartsWith("--import-",StringComparison.Ordinal)))throw new InvalidDataException("configured_combat_launch_isolated_root_profile_required");
  return Path.GetFullPath(path);
 }
 public static bool ClientEnabled(string[] args,bool mobileWorld,bool rootProfile,bool exportedDefault=false)
 {
  string? value=Value(args,ClientFlag);bool enabled=value is null?exportedDefault:value switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("configured_combat_launch_boolean_required")};
  if(enabled&&(!mobileWorld||!rootProfile))throw new InvalidDataException("configured_combat_launch_root_profile_required");
  return enabled;
 }
}
