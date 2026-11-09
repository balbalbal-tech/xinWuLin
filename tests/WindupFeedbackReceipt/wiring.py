from pathlib import Path
import hashlib,json
r=Path(__file__).resolve().parents[2]
paths=['server-business/Online/FieldAi/NewConfiguredMapScopedFieldCombatSession.cs','server-business/Online/New_ConfiguredWorldHost.cs','client/Business/New_ConfiguredWorldMain.cs','client/Business/New_ConfiguredWorldMain.PlayerHealth.cs','client/Business/New_ConfiguredWorldMain.All31.cs','scripts/Start-ConfiguredWorld.ps1']
s={p:(r/p).read_text() for p in paths}
assert 'target.PoseRevision,out var feedback)' in s[paths[0]] and 'return Result(outcome.Code) with{WindupFeedback=feedback};' in s[paths[0]]
assert s[paths[1]].count('FrameCodec.WriteJsonAsync(stream,NewConfiguredAll31CombatProtocol.Result,')==1
assert 'windupFeedbackNegotiated?result:result with{WindupFeedback=null}' in s[paths[1]]
assert 'WindupFeedbackMode=options.WindupFeedbackEnabled?NewFieldWindupFeedback.Mode:null' in s[paths[2]]
assert 'joined.WindupFeedbackMode!=(options?.WindupFeedbackEnabled==true?NewFieldWindupFeedback.Mode:null)' in s[paths[3]]
assert s[paths[3]].count('all31Client.RetireWindupFeedback();')==4
assert 'all31Client.TakeWindupFeedback(windupFeedbackNegotiated&&PlayerHealthAllowsAction?' in s[paths[4]]
assert 'if ($WindupFeedback)' in s[paths[5]] and 'NEW-field-windup-hit-feedback-v1' in s[paths[5]]
print(json.dumps({'kind':'static_source_contract_NOT_positive_damage_TCP_or_Main','checks':8,'files':{p:hashlib.sha256((r/p).read_bytes()).hexdigest() for p in paths}}))
