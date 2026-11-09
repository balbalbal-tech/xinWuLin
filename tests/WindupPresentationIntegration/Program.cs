using System.Runtime.Loader;
static class Program
{
 static void Main(string[] args)
 {
  var root=Path.GetFullPath(".");var directory="/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0";
  AssemblyLoadContext.Default.Resolving+=(_,name)=>{var path=name.Name=="Jianxia2.Shared"?Path.Combine(root,"tests/WindupPresentationIntegration/shared-output/Jianxia2.Shared.dll"):Path.Combine(directory,name.Name+".dll");return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;};
  Closure.Run();if(args.Contains("enrage-config")){EnrageProfileProbe.Run();EnrageProfileProbe.Extra();return;}if(args.Contains("enrage-tcp")){EnrageTcpProbe.Run().GetAwaiter().GetResult();return;}if(args.Contains("enrage-core")){EnrageCoreProbe.Run();return;}if(args.Contains("dodge")){DodgeTcpProbe.Run().GetAwaiter().GetResult();return;}if(args.Contains("remaining")){ProjectionProbe.Remaining();FrameProbe.Run();PresentationLaunchProbe.Run();PresentationLegacyWireProbe.Run();}if(args.Contains("join"))NegotiationProbe.Run().GetAwaiter().GetResult();if(args.Contains("presentation-tcp"))PresentationTcpProbe.Run().GetAwaiter().GetResult();if(args.Contains("frames"))FrameProbe.Run();if(args.Contains("projection"))ProjectionProbe.Run();ReceiptProbe.Run();LegacyWireProbe.Run();LaunchProbe.Run();if(args.Contains("proactive-config"))ProactiveProfileProbe.Extra();if(args.Contains("proactive-lifecycle"))ProactiveTcpProbe.Run(true).GetAwaiter().GetResult();if(args.Contains("proactive")){ProactiveProfileProbe.Run();ProactiveTcpProbe.Run().GetAwaiter().GetResult();}if(args.Contains("core"))CoreFeedbackProbe.Run();if(args.Contains("positive"))PositiveTcpProbe.Run().GetAwaiter().GetResult();if(args.Contains("serve"))ServeProbe.Run().GetAwaiter().GetResult();
 }
}
