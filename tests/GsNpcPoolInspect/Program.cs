using Jianxia2.Tools.GsNpcPoolInspect;using System.Text.Json;
using Cli=Jianxia2.Tools.GsNpcPoolInspect.Program;
class Tests
{
 static int checks;static void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
 sealed class BrokenWriter:System.IO.TextWriter
 {
  public bool CleanupWasComplete;public override System.Text.Encoding Encoding=>System.Text.Encoding.UTF8;
  public override void WriteLine(string? value){using var doc=JsonDocument.Parse(value!);CleanupWasComplete=doc.RootElement.GetProperty("CleanupVerified").GetBoolean()&&doc.RootElement.GetProperty("Cleanup").GetProperty("ReleasedActualRoots").GetInt32()==199;throw new IOException("test output stream closed");}
 }
 static void Main(string[] args)
 {
  string[] input=["--settings-pak",args[0],"--profile",args[1]];string pakHash=Cli.Sha(File.ReadAllBytes(args[0])),iniHash=Cli.Sha(File.ReadAllBytes(args[1]));var rows=new List<object>();
  foreach(var f in new[]{Fault.AfterConstruction,Fault.AfterFirstReservation}){
   var r=Cli.Execute([..input,"--capacity-check-full"],f);Check(r.ExitCode==70&&!r.Success,"injected operation failure not success");Check(r.CleanupAttempted&&r.CleanupVerified&&r.Cleanup!.ReleasedActualRoots==199&&r.Cleanup.ChildLiveBytesAfter==0,"real finally cleanup after error");Check(r.FinalHeldState!.State.ActualOwnedRoots==199,"actual held roots captured");Check(r.ActualReservations==(f==Fault.AfterFirstReservation?1:0),"actual reached reservation boundary");Check(r.OriginalConfiguration!.Value.SourceMaximum==60000&&r.EffectiveConfiguration!.Value.SourceMaximum==2000,"actual read observations retained on failure");rows.Add(new{fault=f.ToString(),r.ExitCode,r.ActualReservations,released=r.Cleanup!.ReleasedActualRoots,r.CleanupVerified});
  }
  var good=Cli.Execute(input);Check(good.Success&&good.ExitCode==0&&good.CleanupVerified,"normal success only after cleanup");Check(good.FirstBlock!.State.ActualOwnedRoots==199&&good.FirstBlock.State.WordAt14==1&&good.ActualReservations==0,"normal path constructs exact first block only");Check(!good.ServerReady&&!good.FullServerReady&&!good.ActorActivated&&!good.AiBodyExecuted&&!good.WorldRegistered&&!good.LiveOwnerReturned,"bounded report");Check(good.Cleanup!.ReleaseOrderCount==199&&good.Cleanup.ReleasedActualRoots==199,"cleanup digest input bounded counts");
  var originalWriter=Console.Out;var broken=new BrokenWriter();int writeExit;
  try{Console.SetOut(broken);writeExit=Cli.Main(input);}finally{Console.SetOut(originalWriter);}
  Check(writeExit==74&&broken.CleanupWasComplete,"broken output stream happens after actual cleanup and returns74");
  Check(pakHash==Cli.Sha(File.ReadAllBytes(args[0]))&&iniHash==Cli.Sha(File.ReadAllBytes(args[1])),"original explicit input bytes unchanged");
  using(var p=File.Open(args[0],FileMode.Open,FileAccess.Read,FileShare.None))Check(p.CanRead,"no lingering package stream");using(var p=File.Open(args[1],FileMode.Open,FileAccess.Read,FileShare.None))Check(p.CanRead,"no lingering profile stream");
  var none=Cli.Execute(["--settings-pak","/nonexistent/settings_s.pak","--profile","/nonexistent/game_setting.ini","--unknown"]);Check(none.ExitCode==64&&none.OriginalPackage is null&&none.OverrideFile is null,"validate whole option group before observing files");
  File.WriteAllText(args[2],JsonSerializer.Serialize(new{assertions=checks,rows,normalReleased=good.Cleanup.ReleasedActualRoots,firstBlockDigest=good.FirstBlock.ActualStorageDigest,inputUnchanged=true},new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine("NPC_POOL_CLI_UNIT_PASS assertions="+checks);
 }
}
