using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
static class StaticHostAudit
{
 internal static void Run()
 {
  string target="tests/ConfiguredPreparedStrikeHost",dir="tests/ObservedPreparedHostDesign/initial-candidates";int files=0;
  foreach(var file in Directory.GetFiles(dir,"*.cs"))
  {
   var tree=CSharpSyntaxTree.ParseText(File.ReadAllText(file),new CSharpParseOptions(LanguageVersion.Latest));
   var errors=tree.GetDiagnostics().Where(d=>d.Severity==DiagnosticSeverity.Error).ToArray();if(errors.Length>0)throw new Exception(string.Join("\n",errors.Select(x=>x.ToString())));files++;
  }
  string host=File.ReadAllText(dir+"/New_ConfiguredWorldHost.cs");
  foreach(var file in new[]{"ordinary-publication-original.txt","ordinary-ai-body-original.txt"})if(!host.Contains(File.ReadAllText(target+"/"+file),StringComparison.Ordinal))throw new Exception("original_host_block_changed:"+file);
  var syntax=CSharpSyntaxTree.ParseText(host).GetRoot();
  string[] helpers={"ExecuteOwnedAttack","AdvancePreparedAfterOrdinaryAsync","AdvanceObservedPreparedAfterOrdinaryAsync"};
  foreach(string helper in helpers)if(syntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Count(i=>i.Expression.ToString()==helper)!=1)throw new Exception("real_helper_call_count:"+helper);
  var publications=syntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(i=>i.Expression.ToString()=="PublishOwnedAttackAsync").ToArray();
  if(publications.Length!=2)throw new Exception("real_publication_total_not_two_modes");
  ushort[] replyNumbers=[Jianxia2.Shared.ConfiguredWorld.NewConfiguredPreparedStrikeRouteProtocol.Reply,Jianxia2.Shared.ConfiguredWorld.NewConfiguredObservedPreparedStrikeRouteProtocol.Reply];
  if(replyNumbers[0]!=63072||replyNumbers[1]!=63074)throw new Exception("independent_reply_numbers_changed");
  foreach(var mode in new[]{(Event:"preparedEvent",Type:"NewPreparedStrikeRouteReply",Protocol:"NewConfiguredPreparedStrikeRouteProtocol"),(Event:"observedPreparedEvent",Type:"NewObservedPreparedStrikeRouteReply",Protocol:"NewConfiguredObservedPreparedStrikeRouteProtocol")})
  {
   var branch=syntax.DescendantNodes().OfType<IfStatementSyntax>().Single(i=>i.Condition.ToString()==mode.Event+" is not null");
   var body=branch.Statement as BlockSyntax??throw new Exception("publication_branch_block_missing");
   var declarations=body.Statements.OfType<LocalDeclarationStatementSyntax>().SelectMany(d=>d.Declaration.Variables).ToArray();
   var state=declarations.Single(v=>v.Identifier.ValueText=="state");
   if(state.Initializer?.Value.ToString()!=mode.Event+".State")throw new Exception("publication_wrong_state_owner");
   var reply=declarations.Single(v=>v.Identifier.ValueText=="reply").Initializer?.Value as ObjectCreationExpressionSyntax??throw new Exception("publication_typed_reply_missing");
   var replyArgs=reply.ArgumentList?.Arguments??throw new Exception("publication_reply_arguments_missing");
   if(reply.Type.ToString()!=mode.Type||replyArgs.Count!=5||replyArgs[3].Expression.ToString()!="state.Scope"||replyArgs[4].Expression.ToString()!="state")throw new Exception("publication_wrong_reply_state_type");
   var publish=body.DescendantNodes().OfType<InvocationExpressionSyntax>().Single(i=>i.Expression.ToString()=="PublishOwnedAttackAsync");
   if(publish.ArgumentList.Arguments[0].Expression.ToString()!="state.Phase")throw new Exception("publication_wrong_phase");
   var write=publish.DescendantNodes().OfType<InvocationExpressionSyntax>().Single(i=>i.Expression.ToString()=="FrameCodec.WriteJsonAsync");
   if(write.ArgumentList.Arguments.Count!=4||write.ArgumentList.Arguments[1].Expression.ToString()!=mode.Protocol+".Reply"||write.ArgumentList.Arguments[2].Expression.ToString()!="reply")throw new Exception("publication_wrong_typed_wire");
   if(publications.SelectMany(i=>i.DescendantNodes().OfType<InvocationExpressionSyntax>()).Count(i=>i.Expression.ToString()=="FrameCodec.WriteJsonAsync"&&i.ArgumentList.Arguments.Count==4&&i.ArgumentList.Arguments[1].Expression.ToString()==mode.Protocol+".Reply")!=1)throw new Exception("publication_protocol_not_single");
  }
  if(syntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Count(i=>i.Expression.ToString()=="TickOrdinaryOwner")!=1)throw new Exception("ordinary_ai_not_once");
  if(!host.Contains("manualSave.Aggregate.StorageSchemaVersion!=14"))throw new Exception("v2_schema14_join_gate_missing");
  if(!host.Contains("observedPreparedStrikeEnabled:observedPreparedStrikeEnabled")&&!host.Contains("selection,preparedStrikeEnabled,observedPreparedStrikeEnabled"))throw new Exception("v2_serve_forward_missing");
  if(host.Split("observedPreparedRoute?.Dispose();observedPreparedRoute=null;").Length!=3)throw new Exception("v2_owner_retirement_sites");
  string extracted=File.ReadAllText("tests/ObservedPreparedHost/ExtractedHostCalls.cs");
  var extractedSyntax=CSharpSyntaxTree.ParseText(extracted).GetRoot();
  foreach(string helper in new[]{"ExecuteOwnedAttack","PublishOwnedAttackAsync","AdvanceObservedPreparedAfterOrdinaryAsync"})
  {
   var actual=syntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(i=>i.Expression.ToString()==helper).ToArray();
   var copy=extractedSyntax.DescendantNodes().OfType<InvocationExpressionSyntax>().Single(i=>i.Expression.ToString()==helper);
   if(!actual.Any(a=>a.ToString()==copy.ToString()))throw new Exception("extracted_call_not_verbatim:"+helper);
  }
  var actualEffect=syntax.DescendantNodes().OfType<IfStatementSyntax>().Single(i=>i.Condition.ToString()=="observedPreparedEvent.RequiresCommittedReconciliation");
  var extractedEffect=extractedSyntax.DescendantNodes().OfType<IfStatementSyntax>().Single(i=>i.Condition.ToString()=="observedPreparedEvent.RequiresCommittedReconciliation");
  if(!actualEffect.DescendantTokens().Select(t=>t.Text).SequenceEqual(extractedEffect.DescendantTokens().Select(t=>t.Text)))throw new Exception("known_commit_effect_condition_body_tokens_changed");
  int roster=host.IndexOf("async Task Roster(",StringComparison.Ordinal),ack=host.IndexOf("if(ack.MapEpoch!=current.MapEpoch",roster,StringComparison.Ordinal),ready=host.IndexOf("preparedRosterReady=true",roster,StringComparison.Ordinal);
  if(ack<0||ready<ack)throw new Exception("prepared_before_actual_roster_ack");
  string entry=File.ReadAllText(dir+"/New_ConfiguredWorldEntry.cs"),lobby=File.ReadAllText(dir+"/NewOrdinaryCharacterLobbyHost.cs");
  if(!entry.Contains("observedPreparedStrikeEnabled:options.ObservedPreparedStrikeEnabled")||!lobby.Contains("observedPreparedStrikeEnabled:observedPreparedStrikeEnabled"))throw new Exception("explicit_flag_handoff_missing");
  foreach(var text in new[]{host,lobby})
  {
   var methods=CSharpSyntaxTree.ParseText(text).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>();
   foreach(var method in methods.Where(m=>m.Identifier.ValueText is "RunOwnedAsync" or "ServeSelected"))
   {var flag=method.ParameterList.Parameters.Single(p=>p.Identifier.ValueText=="observedPreparedStrikeEnabled");if(flag.Default?.Value.Kind()!=SyntaxKind.FalseLiteralExpression)throw new Exception("flag_not_default_false");}
  }
  string script=File.ReadAllText(dir+"/Start-ConfiguredWorld.ps1");if(!script.Contains("if ($PreparedStrike)")||!script.Contains("$Target -ne 'Server'")||!script.Contains("$arguments += $PreparedStrikeServerArguments"))throw new Exception("script_explicit_server_switch");
  Console.WriteLine($"PASS syntax of {files} complete C# candidates; actual helper calls, flag propagation, original publication/AI bytes and roster order; NOT full Host semantic build or PowerShell execution");
 }
}
