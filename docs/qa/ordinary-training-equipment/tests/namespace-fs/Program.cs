using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
if(args.Length!=1)throw new ArgumentException("isolated nonexistent test work directory");
var work=Path.GetFullPath(args[0]);if(Directory.Exists(work)||File.Exists(work))throw new Exception("fresh test work required");Directory.CreateDirectory(work);
var checks=new List<string>();void Check(bool b,string label){if(!b)throw new Exception(label);checks.Add(label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or IOException or ArgumentException){rejected=true;}Check(rejected,label);}
var fresh=Path.Combine(work,"fresh-parent");var child=NewConfiguredWorldEntry.PrepareTrainingDirectory(fresh);
Check(Directory.Exists(fresh)&&child==Path.Combine(fresh,"ordinary-training-equipment-v1")&&!Directory.Exists(child),"actual production helper creates only durable container not bootstrap/character");
Check(!Directory.EnumerateFileSystemEntries(fresh).Any(),"fresh parent contains no credentials or invented character");
Check(NewConfiguredWorldEntry.PrepareTrainingDirectory(fresh)==child&&!Directory.EnumerateFileSystemEntries(fresh).Any(),"idempotent container admission");
var existing=Path.Combine(work,"existing");Directory.CreateDirectory(existing);var sentinel=Path.Combine(existing,"old-domain-sentinel.txt");File.WriteAllText(sentinel,"immutable historical domain sentinel");var before=File.ReadAllBytes(sentinel);
UnixFileMode? mode=OperatingSystem.IsLinux()?File.GetUnixFileMode(existing):null;
Check(NewConfiguredWorldEntry.PrepareTrainingDirectory(existing)==Path.Combine(existing,"ordinary-training-equipment-v1")&&File.ReadAllBytes(sentinel).SequenceEqual(before)&&Directory.GetFileSystemEntries(existing).Length==1,"existing old-domain files untouched no import/reset");
if(OperatingSystem.IsLinux()&&mode is{} permissions)Check(File.GetUnixFileMode(existing)==permissions,"existing parent permissions unchanged");
var file=Path.Combine(work,"regular-file");File.WriteAllText(file,"keep");Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory(file),"file cannot become namespace parent");Check(File.ReadAllText(file)=="keep","file unchanged after rejection");
var missing=Path.Combine(work,"missing-ancestor","parent");Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory(missing),"missing ancestor rejects instead of recursive implicit path creation");Check(!Directory.Exists(Path.GetDirectoryName(missing)),"missing ancestor still absent");
Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory("relative-test-path"),"relative path denied");
Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory(Path.GetPathRoot(work)!),"filesystem root denied");
if(OperatingSystem.IsLinux())
{
 var link=Path.Combine(work,"symlink-parent");Directory.CreateSymbolicLink(link,existing);Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory(link),"symlink parent rejected no fallback");
 var childLink=Path.Combine(existing,"ordinary-training-equipment-v1");Directory.CreateSymbolicLink(childLink,fresh);Reject(()=>NewConfiguredWorldEntry.PrepareTrainingDirectory(existing),"symlink child rejected before bootstrap");Check(!Directory.EnumerateFileSystemEntries(fresh).Any(),"symlink target not modified");
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,classification="compiled production Entry namespace helper on isolated real filesystem, no full server/Windows startup"}));
