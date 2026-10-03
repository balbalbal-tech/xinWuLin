namespace Jianxia2.Tools.GsNpcPoolInspect;
internal sealed record Options(string SettingsPak,string Profile,bool Full,int MaximumOwnedRoots);
internal static class ExplicitInput
{
 internal const int MaximumPakBytes=32*1024*1024,MaximumProfileBytes=8192;
 internal static Options Parse(string[] args)
 {
  string? file=null,directory=null,profile=null;bool full=false;int? roots=null;var seen=new HashSet<string>(StringComparer.Ordinal);
  for(int i=0;i<args.Length;){var option=args[i++];if(!seen.Add(option))throw new ArgumentException("Duplicate option");if(option=="--capacity-check-full"){full=true;continue;}
   if(option is not("--settings-pak" or "--package-directory" or "--profile" or "--max-owned-roots")||i==args.Length)throw new ArgumentException("Unknown or incomplete option");var value=args[i++];
   switch(option){case "--settings-pak":file=ValidatePath(value,"settings_s.pak");break;case "--package-directory":directory=ValidatePath(value,null);break;case "--profile":profile=ValidatePath(value,"game_setting.ini");break;default:if(!int.TryParse(value,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out int n)||n is <0 or >1990)throw new ArgumentException("Owned-root budget must be decimal0..1990");roots=n;break;}
  }
  if((file is null)==(directory is null)||profile is null)throw new ArgumentException("Exactly one explicit settings PAK or package directory and the complete deployment profile are required");
  file??=Path.Combine(directory!,"settings_s.pak");return new(file,profile,full,roots??1990);
 }
 private static string ValidatePath(string path,string? leaf)
 {
  if(string.IsNullOrWhiteSpace(path)||path.Length>4096||path.Contains('\0')||!Path.IsPathFullyQualified(path))throw new ArgumentException("Supply a bounded explicit absolute host path; no CWD discovery");
  var full=Path.GetFullPath(path);if(leaf is not null&&Path.GetFileName(full)!=leaf)throw new ArgumentException("Only the fixed settings_s.pak and game_setting.ini file names are allowed");return full;
 }
 internal static byte[] Read(string absolutePath,int cap)
 {
  // Same sequential, non-atomic reparse/ordinary seekable-file contract as GsConfigInspect.
  // Callers provide ordinary files. Hostile concurrent replacement and special Unix file kinds
  // are unsupported; no virtual name or decoded configuration text reaches this host reader.
  for(string? p=absolutePath;p is not null;p=Path.GetDirectoryName(p)){
   if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new ArgumentException("Symlink/reparse-point inputs are unsupported");if(p==Path.GetPathRoot(p))break;
  }
  if((File.GetAttributes(absolutePath)&(FileAttributes.Directory|FileAttributes.Device))!=0)throw new ArgumentException("Expected an ordinary explicitly named input file");
  using var stream=new FileStream(absolutePath,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(!stream.CanSeek||stream.Length>cap)throw new ArgumentException("Input exceeds the bounded seekable-file contract");byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw new IOException("Input changed length during read");return bytes;
 }
}
