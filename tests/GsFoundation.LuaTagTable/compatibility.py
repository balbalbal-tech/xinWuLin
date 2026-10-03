"""Exact, single declaration revision. This does not relax any historical verifier."""
from pathlib import Path
import hashlib,json
MANIFEST='docs/gs-foundation/lua-tag-table/evidence/fresh-table-compatibility.json'
MANIFEST_SHA='33d6ccb6f614fef29a157f160b14c69ed7f81125d0c3ff3b193e709f0805320d'
def sha(data):return hashlib.sha256(data).hexdigest()
def contract(repo):
 data=(Path(repo)/MANIFEST).read_bytes()
 if sha(data)!=MANIFEST_SHA:raise ValueError('Unreviewed or changed compatibility manifest')
 return json.loads(data)
def validate_after(repo,c):
 repo=Path(repo);data=(repo/c['path']).read_bytes()
 expected={Path(c['path']).name}|{Path(r['path']).name for r in c['requiredNewFiles']}
 actual={str(p.relative_to((repo/c['path']).parent)) for p in (repo/c['path']).parent.rglob('*.cs')}
 if actual!=expected:raise ValueError('Unreviewed additional or missing FreshTable assembly source')
 if sha(data)!=c['afterSha256']:raise ValueError('Unreviewed current FreshTable variant')
 before=bytes.fromhex(c['beforeFragmentHex']);after=bytes.fromhex(c['afterFragmentHex'])
 if data.count(after)!=1 or sha(data.replace(after,before,1))!=c['beforeSha256']:raise ValueError('Declaration inverse does not restore full original source')
 for row in c['requiredNewFiles']:
  if sha((repo/row['path']).read_bytes())!=row['sha256']:raise ValueError('Required exact new partial missing or changed')
 return data.replace(after,before,1)
def historical_bytes(foundation,row,c):
 foundation=Path(foundation);data=(foundation/row['path']).read_bytes()
 if sha(data)==row['sha256']:
  if row['path']==c['path']:
   actual={str(p.relative_to((foundation/c['path']).parent)) for p in (foundation/c['path']).parent.rglob('*.cs')}
   if actual!={Path(c['path']).name}:raise ValueError('Historical assembly source set changed')
  return data
 if row['path']!=c['path'] or row['sha256']!=c['beforeSha256']:raise ValueError('Changed historical dependency '+row['path'])
 if contract(foundation)!=c:raise ValueError('Foundation reviewed variant manifest mismatch')
 return validate_after(foundation,c)
