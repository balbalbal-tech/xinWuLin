from pathlib import Path
import hashlib,json
r=Path(__file__).resolve().parents[2];files={p:(r/p).read_text() for p in ['client/Business/New_ConfiguredWorldMain.FieldAiV4.cs','client/Business/New_ConfiguredWorldMain.PlayerHealth.cs','client/Business/New_ConfiguredWorldMain.cs','scripts/Start-ConfiguredWorld.ps1','server-business/Online/New_ConfiguredWorldHost.cs']}
f=files['client/Business/New_ConfiguredWorldMain.FieldAiV4.cs'];h=files['client/Business/New_ConfiguredWorldMain.PlayerHealth.cs'];host=files['server-business/Online/New_ConfiguredWorldHost.cs']
checks=[
 'if(windupPresentationNegotiated&&!PlayerHealthAllowsAction){ClearFieldAiV4Map();return;}' in f,
 'fieldWindupPlayerLife!=currentPlayerLife' in f,
 'fieldWindupPlayerLife!=(playerHealth.State?.LifeSequence??0)' in f,
 'if(windupPresentationNegotiated)actor.PlayNewFieldWindupStart' in f,
 'else actor.PlayNewFieldAiV4Attack' in f,
 'SuspendNewFieldWindupPresentation(scope,fieldWindupPlayerLife,now)' in f,
 'fieldWindupPlayerLife=0' in f,
 '(decoded.Windups is not null)!=windupPresentationNegotiated' in f,
 'if(update.Revived||update.Transferred){all31Client.RetireWindupFeedback();if(windupPresentationNegotiated)ClearFieldAiV4Map();}' in h,
 'all31Client.RetireWindupFeedback();if(windupPresentationNegotiated)ClearFieldAiV4Map();playerHealthEntryWaitAt=' in h,
 'if(windupPresentationNegotiated)ClearFieldAiV4Map();windupPresentationNegotiated=false;' in h,
 'windupPresentationEnabled:windupPresentationNegotiated' in host,
 'parts=mapScopedSession.Poll(request,windupPresentationNegotiated)' in host,
 'join.WindupPresentationMode==NewFieldWindupPresentation.Mode&&mapScopedEnabled&&playerHealthConfiguration?.HitInterruptEnabled==true' in host,
 "'--configured-world-windup-presentation','NEW-field-windup-presentation-v1'" in files['scripts/Start-ConfiguredWorld.ps1']]
assert all(checks),checks
out={'scope':'static text contracts only; no Main compile/input/TCP+Actor composition or PowerShell execution','checks':len(checks),'sha256':{p:hashlib.sha256((r/p).read_bytes()).hexdigest() for p in files}}
(Path(__file__).parent/'static-main-result.json').write_text(json.dumps(out,indent=2)+'\n');print('PASS_STATIC_MAIN',len(checks))
