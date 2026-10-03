"""Exact reviewed assembly source sets; no historical checker is relaxed."""
from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-stack-storage/evidence/stack-storage-compatibility.json'
MANIFEST_SHA='3ddd4c75b7e2c31a6cbe9f48a8a79c98f2f176495e155148ed64373d86f9a4c1'
def sha(data):return hashlib.sha256(data).hexdigest()
def contract(repo):
 data=(Path(repo)/MANIFEST).read_bytes()
 if sha(data)!=MANIFEST_SHA:raise ValueError('Unreviewed stack compatibility manifest')
 return json.loads(data)
def validate_payload(repo,c):
 for row in c['requiredNewSources']:
  if sha((Path(repo)/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed/missing reviewed stack source')
def validate_foundation(repo,c):
 repo=Path(repo);directory=repo/c['assemblyDirectory'];actual={str(p.relative_to(repo))for p in directory.rglob('*.cs')}
 before={r['path']for r in c['baselineSources']};after=before|{r['path']for r in c['requiredNewSources']}
 if actual not in [before,after]:raise ValueError('Unreviewed assembly source set')
 for row in c['baselineSources']:
  if sha((repo/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed existing source '+row['path'])
 if actual==after:
  if contract(repo)!=c:raise ValueError('Reviewed manifest differs')
  validate_payload(repo,c)
 return actual==after
