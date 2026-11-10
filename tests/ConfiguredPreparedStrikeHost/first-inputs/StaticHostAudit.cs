using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
static class StaticHostAudit
{
 internal static void Run()
 {
  string target="tests/ConfiguredPreparedStrikeHost",dir=target+"/Candidates";int files=0;
  foreach(var file in Directory.GetFiles(dir,"*.cs"))
  {
   var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file),new CSharpParseOptions(LanguageVersion.Latest));
   var errors=tree.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();if(errors.Length>0)throw new Exception(string.Join("\n",errors.Select(x=>x.ToString())));files++;
  }
  string host=File.ReadAllText(dir+"/New_ConfiguredWorldHost.cs");
  foreach(var file in new[]{"ordinary-publication-original.txt","ordinary-ai-body-original.txt"})if(!host.Contains(File.ReadAllText(target+"/"+file),StringComparison.Ordinal))throw new Exception("original_host_block_changed:"+file);
  var syntax=CSharpSyntaxTree.ParseText(host).GetRoot();
  string[] helpers={"ExecuteOwnedAttack","PublishOwnedAttackAsync","AdvancePreparedAfterOrdinaryAsync"};
  foreach(string helper in helpers)if(syntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Count(i=>i.Expression.ToString()==helper)!=1)throw new Exception("real_helper_call_count:"+helper);
  int roster=host.IndexOf("async Task Roster(",StringComparison.Ordinal),ack=host.IndexOf("if(ack.MapEpoch!=current.MapEpoch",roster,StringComparison.Ordinal),ready=host.IndexOf("preparedRosterReady=true",roster,StringComparison.Ordinal);
  if(ack<0||ready<ack)throw new Exception("prepared_before_actual_roster_ack");
  string entry=File.ReadAllText(dir+"/New_ConfiguredWorldEntry.cs"),lobby=File.ReadAllText(dir+"/NewOrdinaryCharacterLobbyHost.cs");
  if(!entry.Contains("preparedStrikeEnabled:options.PreparedStrikeEnabled")||!lobby.Contains("preparedStrikeEnabled:preparedStrikeEnabled"))throw new Exception("explicit_flag_handoff_missing");
  foreach(var text in new[]{host,lobby})
  {
   var methods=CSharpSyntaxTree.ParseText(text).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>();
   foreach(var method in methods.Where(m=>m.Identifier.ValueText is "RunOwnedAsync" or "ServeSelected"))
   {var flag=method.ParameterList.Parameters.Single(p=>p.Identifier.ValueText=="preparedStrikeEnabled");if(flag.Default?.Value.Kind()!=SyntaxKind.FalseLiteralExpression)throw new Exception("flag_not_default_false");}
  }
  string script=File.ReadAllText(dir+"/Start-ConfiguredWorld.ps1");if(!script.Contains("if ($PreparedStrike)")||!script.Contains("$Target -ne 'Server'")||!script.Contains("$arguments += $PreparedStrikeServerArguments"))throw new Exception("script_explicit_server_switch");
  Console.WriteLine($"PASS syntax of {files} complete C# candidates; actual helper calls, flag propagation, original publication/AI bytes and roster order; NOT full Host semantic build or PowerShell execution");
 }
}
