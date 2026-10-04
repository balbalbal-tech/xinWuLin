"""Only the reviewed new source and exact three-part shared variant are accepted; historical bytes are reconstructed strictly."""
from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-startup-closure/evidence/startup-closure-compatibility.json'
MANIFEST_SHA='efcda52caa7ffef70bb426ad7802bf049e938595f5a836a6003d3a149dd6bc62'
def sha(data):return hashlib.sha256(data).hexdigest()
def contract(repo):
 data=(Path(repo)/MANIFEST).read_bytes()
 if sha(data)!=MANIFEST_SHA:raise ValueError('Unreviewed startup-closure compatibility manifest')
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
 for row in c['baselineSources']+c['baselineFiles']:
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
