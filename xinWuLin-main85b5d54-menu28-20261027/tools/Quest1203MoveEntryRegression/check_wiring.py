from pathlib import Path
import json,hashlib
R=Path(__file__).resolve().parent.parent;T=Path(__file__).resolve().parent
paths={'main':'new-world-quest1203-client-20261026/overlay/client/Business/New_ConfiguredWorldMain.cs','coordinator':'new-world-quest1203-client-20261026/overlay/client/Business/New_ConfiguredGuide1203Client.cs','state':'new-world-quest1203-client-20261026/overlay/client/Business/New_ConfiguredGuide1203ClientState.cs'}
s={k:(R/p).read_text() for k,p in paths.items()};m=s['main'];c=s['coordinator'];state=s['state']
checks={
 'Move closes/cancels before queue': 'private void Move(double x,double z,bool preservePortal=false)\n    {\n        CloseNpc();' in m,
 'CloseNpc cancels guide': 'guide1203?.Cancel(true)' in m,
 'Cancel retains View': 'public void Retire(){pending=null;issuedContext=null;issuedNpc=null;promptSnapshot=null;}' in state,
 'Cancel hides entry requests refresh': 'entryEligible=false;entry?.Invalidate();refreshRequested=admitted;' in c,
 'Movement-in-flight gates interaction': 'commandRevision is null&&queuedMove is null' in m,
 'State clears movement fence': 'next.Revision>revision)commandRevision=null;' in m,
 'State updates actual position': 'position=next;noStateSeconds=0;' in m,
 'Process calls TryRead': '        TryRead();\n    }' in c,
 'TryRead uses current context readonly request': 'context?.Invoke() is not{} c' in c and 'refreshRequested=false;Send(state.Read(c));' in c,
 'Read response does not open TaskForm': 'return new("State",r.Code)' in state,
 'Every accepted delivery refreshes entry': '        RefreshEntry(c);\n        if(delivery.Snapshot is{} snapshot)' in c,
 'RefreshEntry enables only Active': 'entryEligible=active.Phase==NewQuest1203ViewPhase.Active' in c,
 'entry pending or modal hidden': 'entry.Visible=focused&&entryEligible&&!state.Pending&&!IsOpen&&interactionAllowed?.Invoke()==true' in c,
 'OpenExplore requires Active and current world': 'state.View?.Phase!="Active"' in c and 'intent.Scope.WorldRevision!=c.WorldRevision' in c,
}
for k,v in checks.items():print(('PASS ' if v else 'FAIL ')+k)
assert all(checks.values())
result={'checks':checks,'sourcePins':[{'path':p,'sha256':hashlib.sha256((R/p).read_bytes()).hexdigest()} for p in paths.values()],'frozenManifestSha256':hashlib.sha256((R/'new-world-quest1203-client-20261026/manifest.json').read_bytes()).hexdigest(),'productFilesEdited':False,'engineProof':False}
(T/'evidence/wiring-proof.json').write_text(json.dumps(result,indent=2)+'\n');print('RESULT',len(checks),'readonly source wiring checks PASS')
