"""Exact reviewed assembly source sets; no historical checker is relaxed."""
from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-bucket-storage/evidence/bucket-storage-compatibility.json'
MANIFEST_SHA='6bd78c02fad296f702d7353a8db30bf90abd1fca8ada2215779e14c04f707ef4'
def sha(data):return hashlib.sha256(data).hexdigest()
def contract(repo):
 data=(Path(repo)/MANIFEST).read_bytes()
 if sha(data)!=MANIFEST_SHA:raise ValueError('Unreviewed bucket compatibility manifest')
 return json.loads(data)
def validate_payload(repo,c):
 for row in c['requiredNewSources']:
  if sha((Path(repo)/row['path']).read_bytes())!=row['sha256']:raise ValueError('Changed/missing reviewed bucket source')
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
