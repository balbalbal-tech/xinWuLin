using Jianxia2.BusinessHost;
int count=0;
void Check(bool b){if(!b)throw new Exception("diagnostic check");count++;}
var output=new StringWriter();var d=new MobilePeerDiagnostics();
d.Record(MobileCloseReason.ScopeExpired,MobilePeerPhase.Loading,new InvalidOperationException("password=do-not-print"));
d.Record(MobileCloseReason.TransportFailure,MobilePeerPhase.Ready,new IOException("token=do-not-print"));
Parallel.For(0,8,_=>d.ReportClose(42,MobilePeerPhase.Connected,output));
Check(output.ToString().Split('\n',StringSplitOptions.RemoveEmptyEntries).Length==1);
Check(output.ToString().Contains("peer=42 phase=Loading reason=ScopeExpired exception=InvalidOperationException"));
Check(!output.ToString().Contains("do-not-print"));
var admissions=new MobilePeerDiagnostics();var admissionsOutput=new StringWriter();
for(int i=0;i<20;i++)admissions.ReportAdmission(2,MobilePeerPhase.Authenticated,new InvalidDataException("secret"),admissionsOutput);
Check(admissionsOutput.ToString().Split('\n',StringSplitOptions.RemoveEmptyEntries).Length==3);
Check(!admissionsOutput.ToString().Contains("secret"));
var stop=new MobilePeerDiagnostics();var stopped=new StringWriter();
stop.Record(MobileCloseReason.ServiceStop,MobilePeerPhase.Ready);stop.Record(MobileCloseReason.InternalException,MobilePeerPhase.Ready,new Exception("private"));stop.ReportClose(3,MobilePeerPhase.Ready,stopped);
Check(stopped.ToString().Contains("reason=ServiceStop exception=none"));
var normal=new MobilePeerDiagnostics();var normalOut=new StringWriter();normal.ReportClose(4,MobilePeerPhase.Connected,normalOut);Check(normalOut.ToString().Contains("reason=PeerClosed"));
new MobilePeerDiagnostics().ReportClose(5,MobilePeerPhase.Ready,new FailingWriter());Check(true);
Console.WriteLine($"PASS {count} bounded diagnostic checks");
sealed class FailingWriter:StringWriter{public override void WriteLine(string? value)=>throw new IOException("not leaked");}
