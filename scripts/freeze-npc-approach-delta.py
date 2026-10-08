from pathlib import Path
import hashlib,json,difflib
root=Path(__file__).resolve().parents[1];base=root.parent/'candidate-storage-preview-20261008';deadline=root.parent/'candidate-original-npc-interactions-20261008'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest() if p.exists() else None
expected='d1338ac4d27db76ca235ee53a72e3692a9852b431dbfcbbbc95dc93013c4f34d'
assert sha(deadline/'NPC_DEADLINE_DELTA_MANIFEST.json')==expected
layer={r['path']:r for r in json.loads((deadline/'NPC_DEADLINE_DELTA_MANIFEST.json').read_text())['files']}
def source(f):
 p=(deadline if f in layer else base)/f
 if f in layer:assert sha(p)==layer[f]['outputSha256']
 return p
files=['client/Business/BusinessMain.NpcApproach.cs','client/Business/BusinessMain.StarterStory.cs','client/Business/AdventureMovementController.cs',
'client/QA/BusinessMain.NpcApproachAcceptance.cs','client/QA/NpcApproachProbe.cs','client/QA/NpcApproachProbe.tscn',
'client/QA/NpcApproachControllerLiveAcceptance.cs','client/QA/NpcApproachLiveAcceptance.cs','client/QA/NpcApproachLiveAcceptance.tscn','client/QA/run_npc_approach_live.py',
'docs/NpcApproach/README.md','docs/NpcApproach/source/manifest.json','scripts/freeze-npc-approach-delta.py','.gitattributes']
proof=json.loads((root/'docs/NpcApproach/source/manifest.json').read_text())
for row in proof['files']:
 b=(root/row['path']).read_bytes();assert sha(root/row['path'])==row['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['blob']
 assert '/'+row['path']+' -text' in (root/'.gitattributes').read_text();files.append(row['path'])
rows=[dict(path=f,baselineSha256=sha(source(f)),outputSha256=sha(root/f)) for f in files]
manifest=dict(baseline='candidate-storage-preview-20261008',prerequisiteDeltaManifestSha256=expected,candidate=root.name,
 scope='Distant world NPC click to authoritative saved arrival to fresh dialogue; no automatic task choice or economic mutation',files=rows,
 mergeNotes=['BusinessMain.StarterStory.cs includes required frozen NPC deadline input; preserve concurrent journal additions when merging.',
 'AdventureMovementController.cs inserts cancellation only; preserve journal destination callers and unrelated movement behavior.',
 '.gitattributes is additive; do not replace existing exact-byte protection lists.'])
(root/'NPC_APPROACH_DELTA_MANIFEST.json').write_text(json.dumps(manifest,indent=2)+'\n')
patch=''.join(''.join(difflib.unified_diff(source(f).read_bytes().decode('utf-8').splitlines(True) if source(f).exists() else [],(root/f).read_bytes().decode('utf-8').splitlines(True),fromfile='a/'+f if source(f).exists() else '/dev/null',tofile='b/'+f)) for f in files)
(root/'NPC_APPROACH_DELTA.patch').write_text(patch)
print('manifest',sha(root/'NPC_APPROACH_DELTA_MANIFEST.json'),'patch',sha(root/'NPC_APPROACH_DELTA.patch'))
