from pathlib import Path
import json,hashlib
D=Path(__file__).resolve().parent;m=json.loads((D/'manifest.json').read_text())
for f in m['files']:
 p=D/f['path'];assert p.is_file() and not p.is_symlink();b=p.read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256'],f['path']
for name in ['final-fixed-tests.json','production-tests.json']:
 r=json.loads((D/'results'/name).read_text());assert r['passed']==71 and r['failed']==0
r=json.loads((D/'results/final-fixed-budget.json').read_text());assert r['status']=='PASS' and r['moves']==500 and r['hits']==84 and r['totalXp']==920 and r['bytes']<r['limit'] and r['payloadsBeforeMoves']==r['payloadsAfterMoves']
print('PASS',len(m['files']),'files; component71 + production71; same-save500pose/920 budget')
