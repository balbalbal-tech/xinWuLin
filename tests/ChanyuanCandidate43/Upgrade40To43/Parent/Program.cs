using System.Diagnostics;
using System.IO.Pipes;
using System.Security.Cryptography;
using System.Text.Json;
using UpgradeProcess.Tests;

string safePhase="parent_public_inputs";
try
{
// BCL-only parent. Args are public paths; it never references either Host assembly.
if(args.Length!=7)throw new ArgumentException("dotnet seed40-dll upgrade43-dll source40 source43 maps fresh-output");
string dotnet=Path.GetFullPath(args[0]),child40=Path.GetFullPath(args[1]),child43=Path.GetFullPath(args[2]),root40=Path.GetFullPath(args[3]),root43=Path.GetFullPath(args[4]),maps=Path.GetFullPath(args[5]),output=Path.GetFullPath(args[6]);
if(Directory.Exists(output)||child40==child43||root40==root43)throw new InvalidOperationException("fresh_distinct_process_inputs_required");
Directory.CreateDirectory(output);
string username="upgrade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N"),nonce=Guid.NewGuid().ToString("N");
string original=Path.Combine(output,"seed40","save"),clone=Path.Combine(output,"upgrade43","save");
Dictionary<string,byte[]>? originalBytes=null;bool success=false;int seedPid=0,newPid=0;long offlineMs=0;
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
Dictionary<string,byte[]> ReadFiles(string dir)
{
 if(!Directory.Exists(dir))throw new DirectoryNotFoundException("private_save_missing");var result=new Dictionary<string,byte[]>(StringComparer.Ordinal);
 foreach(var file in Directory.EnumerateFileSystemEntries(dir,"*",SearchOption.AllDirectories))
 {
  if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("private_save_reparse_forbidden");
  if(Directory.Exists(file))continue;var rel=Path.GetRelativePath(dir,file);if(Path.IsPathRooted(rel)||rel.StartsWith("..",StringComparison.Ordinal))throw new IOException("private_save_escape");result.Add(rel,File.ReadAllBytes(file));
 }
 if(!result.ContainsKey("business-world.json")||!result.ContainsKey("business-world.lock"))throw new InvalidDataException("private_save_required_files");return result;
}
bool Same(Dictionary<string,byte[]> before,string dir)
{var after=ReadFiles(dir);return before.Keys.Order().SequenceEqual(after.Keys.Order())&&before.All(x=>after[x.Key].SequenceEqual(x.Value));}
void VerifyLease(string dir)
{using var lease=new FileStream(Path.Combine(dir,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None);}
async Task<ChildReceipt> RunChild(string role,string dll,string root,string childOutput,uint character)
{
 using var toChild=new AnonymousPipeServerStream(PipeDirection.Out,HandleInheritability.Inheritable);
 using var fromChild=new AnonymousPipeServerStream(PipeDirection.In,HandleInheritability.Inheritable);
 using var limit=new CancellationTokenSource(TimeSpan.FromMinutes(4));
 var start=new ProcessStartInfo(dotnet){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
 foreach(var a in new[]{dll,root,maps,childOutput,toChild.GetClientHandleAsString(),fromChild.GetClientHandleAsString(),role})start.ArgumentList.Add(a);
 start.Environment["DOTNET_DbgEnableMiniDump"]="0"; // local child only; never write an auth-containing crash dump.
 using var process=Process.Start(start)??throw new InvalidOperationException("child_start_failed");
 toChild.DisposeLocalCopyOfClientHandle();fromChild.DisposeLocalCopyOfClientHandle();
 async Task Drain(StreamReader reader,string path){await using var log=File.CreateText(path);while(await reader.ReadLineAsync(limit.Token) is{} line){await log.WriteLineAsync(line);await log.FlushAsync();}}
 var stdout=Drain(process.StandardOutput,Path.Combine(output,role+".log"));var stderr=Drain(process.StandardError,Path.Combine(output,role+".stderr.log"));
 try
 {
  await PipeTransfer.WriteAsync(toChild,new SecretInput{Role=role,Nonce=nonce,Username=username,Password=password,Character=character},limit.Token);toChild.Dispose();
  var receipt=await PipeTransfer.ReadAsync<ChildReceipt>(fromChild,limit.Token);await process.WaitForExitAsync(limit.Token);await Task.WhenAll(stdout,stderr);
  File.WriteAllText(Path.Combine(output,role+".exit"),process.ExitCode+"\n");
  if(receipt.Version!=1||receipt.Role!=role||receipt.Nonce!=nonce||receipt.Pid!=process.Id||receipt.Character==0||receipt.WorldSha256.Length!=64||!receipt.WorldSha256.All(char.IsAsciiHexDigit)||process.ExitCode!=0||!receipt.Success||receipt.Code!="")throw new InvalidDataException("child_incomplete_or_failed");
  return receipt;
 }
 catch
 {
  // Only this exact process created by this invocation may be terminated.
  if(!process.HasExited){process.Kill(entireProcessTree:true);await process.WaitForExitAsync();}
  try{await Task.WhenAll(stdout,stderr);}catch(Exception e)when(e is OperationCanceledException or IOException){}
  File.WriteAllText(Path.Combine(output,role+".exit"),process.ExitCode+"\n");throw;
 }
}
try
{
 safePhase="seed40_child";
 var seed=await RunChild("seed40",child40,root40,Path.Combine(output,"seed40"),0);seedPid=seed.Pid;
 safePhase="seed40_exit_lease_clone";
 long oldExited=Stopwatch.GetTimestamp();VerifyLease(original);originalBytes=ReadFiles(original);
 if(Hash(originalBytes["business-world.json"])!=seed.WorldSha256)throw new InvalidDataException("seed_receipt_world_hash");
 Directory.CreateDirectory(clone);foreach(var p in originalBytes){string to=Path.Combine(clone,p.Key);Directory.CreateDirectory(Path.GetDirectoryName(to)!);File.WriteAllBytes(to,p.Value);}
 if(!Same(originalBytes,clone)||!Same(originalBytes,original))throw new InvalidDataException("clone_not_exact");
 while(Stopwatch.GetElapsedTime(oldExited).TotalMilliseconds<11000)await Task.Delay(100);
 offlineMs=(long)Stopwatch.GetElapsedTime(oldExited).TotalMilliseconds;VerifyLease(original);VerifyLease(clone);
 if(!Same(originalBytes,clone)||!Same(originalBytes,original))throw new InvalidDataException("offline_bytes_changed");
 safePhase="upgrade43_child";
 var upgraded=await RunChild("upgrade43",child43,root43,Path.Combine(output,"upgrade43"),seed.Character);newPid=upgraded.Pid;
 safePhase="upgrade43_exit_original_preservation";
 if(seedPid==newPid||upgraded.Character!=seed.Character)throw new InvalidDataException("two_process_same_character_required");
 VerifyLease(clone);VerifyLease(original);if(!Same(originalBytes,original))throw new InvalidDataException("original_changed_after_upgrade");
 if(Hash(ReadFiles(clone)["business-world.json"])!=upgraded.WorldSha256)throw new InvalidDataException("upgrade_receipt_world_hash");
 success=true;Console.WriteLine("UPGRADE40_TO43_TWO_PROCESS_FINALPASS");
}
catch(Exception error)
{
 // Never serialize secret input or arbitrary exception text/inner exceptions.
 File.WriteAllText(Path.Combine(output,"failure.json"),JsonSerializer.Serialize(new{stage="parent",safePhase,exceptionType=error.GetType().FullName,code="upgrade_pipeline_stopped"}));Environment.ExitCode=1;
}
finally
{
 bool? originalPreserved=null;string? checkError=null;object? sourcePostcheck=null;
 if(originalBytes is not null){try{originalPreserved=Same(originalBytes,original);}catch(Exception e){checkError=e.GetType().FullName;}}
 try{if(Directory.Exists(original)){VerifyLease(original);sourcePostcheck=ReadFiles(original).Select(p=>new{path=p.Key,bytes=p.Value.LongLength,sha256=Hash(p.Value)}).ToArray();}}catch(Exception e){checkError=e.GetType().FullName;}
 File.WriteAllText(Path.Combine(output,"parent-result.json"),JsonSerializer.Serialize(new{success,seedPid,newPid,offlineMs,originalPreserved,sourcePostcheck,baselineAvailable=originalBytes is not null,postcheckErrorType=checkError,twoIndependentOsProcesses=success&&seedPid!=newPid,sourceOriginalNeverRewritten=true,credentialsPersistedOrLogged=false},new JsonSerializerOptions{WriteIndented=true}));
 username="";password="";
 if(originalPreserved==false||checkError is not null)Environment.ExitCode=1;
}

}
catch(Exception earlyError)
{
 Console.Error.WriteLine("PARENT_EARLY_FAILURE "+JsonSerializer.Serialize(new{safePhase,exceptionType=earlyError.GetType().FullName,code="parent_public_boundary_stopped"}));
 Environment.ExitCode=1;
}
