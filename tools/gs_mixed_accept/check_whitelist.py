#!/usr/bin/env python3
"""Read-only exact frozen whitelist; runtime products are never delivery inputs."""
import argparse,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept'
def files(root):
 return {str(p.relative_to(root)):p for p in root.rglob('*') if p.is_file() and not any(x in p.relative_to(root).parts for x in ['runtime','__pycache__']) and p.suffix!='.pyc'}
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path);a=p.parse_args();w=json.loads((DOC/'whitelist.json').read_text());known={r['path']:r for r in w['files']}
 extra={'docs/gs-foundation/mixed-accept/whitelist.json','docs/gs-foundation/mixed-accept/MANIFEST.sha256'};actual=files(ROOT)
 if set(actual)!=set(known)|extra:raise ValueError('unexpected or missing frozen file')
 for rel,row in known.items():
  data=actual[rel].read_bytes()
  if len(data)!=row['bytes'] or hashlib.sha256(data).hexdigest()!=row['sha256']:raise ValueError('frozen hash: '+rel)
 manifest={line.split('  ',1)[1]:line.split('  ',1)[0] for line in (DOC/'MANIFEST.sha256').read_text().splitlines()}
 if set(manifest)!=set(actual)-{'docs/gs-foundation/mixed-accept/MANIFEST.sha256'}:raise ValueError('manifest paths')
 for rel,h in manifest.items():
  if hashlib.sha256(actual[rel].read_bytes()).hexdigest()!=h:raise ValueError('manifest hash: '+rel)
 if a.published_root:
  for row in w['beforeChecks']:
   if hashlib.sha256((a.published_root/row['path']).read_bytes()).hexdigest()!=row['sha256']:raise ValueError('published before: '+row['path'])
 print(json.dumps({'frozenFiles':len(actual),'frozenBytes':sum(p.stat().st_size for p in actual.values()),'productionOverlay':len(w['productionOverlay']),'payload':len(w['payload'])+2,'unchangedDependencies':len(w['unchangedDependencies']),'beforeChecks':len(w['beforeChecks']),'manifestSha256':hashlib.sha256((DOC/'MANIFEST.sha256').read_bytes()).hexdigest()}))
if __name__=='__main__':main()
