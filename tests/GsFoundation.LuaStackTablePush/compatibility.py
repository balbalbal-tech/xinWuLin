"""Only exact reviewed one-file exact delta (four code edits and two comment corrections); reverse delta restores entire pinned original files."""
from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-stack-table-push/evidence/stack-table-push-compatibility.json'
MANIFEST_SHA='5f2b064a5f64d1b64855adfe937539197e5a3157ed7e97f0ae9ae68e24340cac'
def sha(data):return hashlib.sha256(data).hexdigest()
def contract(repo):
 data=(Path(repo)/MANIFEST).read_bytes()
 if sha(data)!=MANIFEST_SHA:raise ValueError('Unreviewed stack-push compatibility manifest')
 return json.loads(data)
def restored(data,row):
 if sha(data)!=row['afterSha256']:raise ValueError('Unreviewed changed production file '+row['path'])
 text=data.decode()
 for part in reversed(row['delta']):
  if text.count(part['after'])!=1:raise ValueError('Nonunique reviewed reverse delta')
  text=text.replace(part['after'],part['before'])
 before=text.encode()
 if sha(before)!=row['beforeSha256']:raise ValueError('Reverse delta did not restore exact whole baseline')
 return before
def validate_payload(repo,c):
 repo=Path(repo)
 for row in c['requiredNewSources']+c['requiredEvidence']:
  if sha((repo/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed reviewed companion '+row['path'])
 for row in c['changes']:
  before=restored((repo/row['path']).read_bytes(),row)
  if before!=(repo/row['beforeSnapshot']).read_bytes():raise ValueError('Whole original snapshot differs')
def validate_foundation(repo,c):
 repo=Path(repo);actual={str(p.relative_to(repo))for p in(repo/c['assemblyDirectory']).rglob('*.cs')};before={r['path']for r in c['baselineSources']};after=before|{r['path']for r in c['requiredNewSources']}
 if actual not in [before,after]:raise ValueError('Unreviewed assembly source set')
 modified={r['path']:r for r in c['changes']}
 for row in c['baselineSources']:
  data=(repo/row['path']).read_bytes()
  if actual==after and row['path']in modified:data=restored(data,modified[row['path']])
  if sha(data)!=row['sha256']:raise ValueError('Changed baseline source '+row['path'])
 for row in c['changes']:
  data=(repo/row['path']).read_bytes()
  if actual==after:data=restored(data,row)
  if sha(data)!=row['beforeSha256']:raise ValueError('Changed original shared file '+row['path'])
 if actual==after:
  if contract(repo)!=c:raise ValueError('Different reviewed contract')
  validate_payload(repo,c)
 return actual==after
def baseline_bytes(repo,path,c,after):
 data=(Path(repo)/path).read_bytes()
 change=next((r for r in c['changes']if r['path']==path),None)
 return restored(data,change)if after and change else data
